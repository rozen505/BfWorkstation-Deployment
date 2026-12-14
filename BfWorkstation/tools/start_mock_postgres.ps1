param(
    [string]$ArchivePath = (Join-Path $PSScriptRoot '../.local-db/postgresql.zip'),
    [int]$Port = 55432
)
$ErrorActionPreference = 'Stop'
$databaseRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../.local-db'))
$binaryRoot = Join-Path $databaseRoot 'native'
$clusterPath = Join-Path $databaseRoot 'data-postgres'
if (-not (Test-Path (Join-Path $binaryRoot 'pgsql/bin/pg_ctl.exe'))) {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = [IO.Compression.ZipFile]::OpenRead($ArchivePath)
    try {
        foreach ($entry in $archive.Entries) {
            # Only PostgreSQL runtime; omit pgAdmin, documentation and debug symbols.
            if ($entry.FullName -notmatch '^pgsql/(bin|lib|share)/' -or $entry.FullName.EndsWith('/')) { continue }
            $destination = [IO.Path]::GetFullPath((Join-Path $binaryRoot $entry.FullName))
            if (-not $destination.StartsWith($binaryRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
                throw 'Archive entry outside the intended runtime directory.'
            }
            [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($destination)) | Out-Null
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, $destination, $false)
        }
    } finally { $archive.Dispose() }
}
# initdb on Windows can misdecode a Cyrillic installation path during bootstrap.
# Use the existing NTFS short path for native tool arguments, keeping files in the workspace.
Add-Type @'
using System;
using System.Runtime.InteropServices;
using System.Text;
public static class NirShortPath {
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    public static extern uint GetShortPathName(string path, StringBuilder buffer, uint size);
}
'@
$buffer = [Text.StringBuilder]::new(2048)
if ([NirShortPath]::GetShortPathName($databaseRoot, $buffer, 2048) -eq 0) { throw 'Cannot resolve NTFS short path.' }
$databaseRoot = $buffer.ToString()
$clusterPath = Join-Path $databaseRoot 'data-postgres'
$bin = Join-Path $databaseRoot 'native/pgsql/bin'
if (-not (Test-Path (Join-Path $clusterPath 'global/pg_control'))) {
    if (Test-Path $clusterPath) { throw 'Incomplete cluster exists. Preserve it and choose a fresh cluster directory.' }
    & (Join-Path $bin 'initdb.exe') -D $clusterPath -U postgres -A trust --locale=C --encoding=UTF8
    if ($LASTEXITCODE -ne 0) { throw 'initdb failed' }
}
# An isolated development instance: bind only to the loopback interface.
& (Join-Path $bin 'pg_ctl.exe') -D $clusterPath status *> $null
if ($LASTEXITCODE -ne 0) {
    $arguments = @('-D', ('"' + $clusterPath + '"'), '-l', ('"' + (Join-Path $databaseRoot 'native.log') + '"'),
        '-o', ('"-h 127.0.0.1 -p ' + $Port + '"'), '-w', 'start')
    $process = Start-Process -FilePath (Join-Path $bin 'pg_ctl.exe') -ArgumentList $arguments -WindowStyle Hidden -PassThru
    $process.WaitForExit()
    if ($process.ExitCode -ne 0) { throw 'pg_ctl failed; see .local-db/native.log' }
}
Write-Host "Test PostgreSQL: 127.0.0.1:$Port; user postgres; database postgres."
