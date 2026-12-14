param(
    [Parameter(Mandatory = $true)][string]$SubsetExport,
    [string]$ImportDirectory = (Join-Path $PSScriptRoot '../.local-db/import-v3'),
    [int]$Port = 55432
)
$ErrorActionPreference = 'Stop'
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../.local-db'))
Add-Type @'
using System.Runtime.InteropServices;
using System.Text;
public static class NirImportShortPath {
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    public static extern uint GetShortPathName(string path, StringBuilder buffer, uint size);
}
'@
function Get-NirShortPath([string]$Path) {
    $buffer = [Text.StringBuilder]::new(2048)
    if ([NirImportShortPath]::GetShortPathName([IO.Path]::GetFullPath($Path), $buffer, 2048) -eq 0) { throw "Cannot resolve short path: $Path" }
    $buffer.ToString()
}
$root = Get-NirShortPath $root
$ImportDirectory = Get-NirShortPath $ImportDirectory
$psql = Join-Path $root 'native/pgsql/bin/psql.exe'
$env:PGCLIENTENCODING = 'UTF8'
$manifest = Get-Content -LiteralPath (Join-Path $ImportDirectory 'manifest.json') -Raw -Encoding utf8 | ConvertFrom-Json
$subset = Get-Content -LiteralPath $SubsetExport -Raw -Encoding utf8 | ConvertFrom-Json
if ($subset.format -ne 'nir-postgresql-subset-v1') { throw 'Unexpected subset format.' }
$connection = @('-h', '127.0.0.1', '-p', "$Port", '-U', 'postgres', '-v', 'ON_ERROR_STOP=1')
$exists = & $psql @connection -d postgres -Atc "SELECT 1 FROM pg_database WHERE datname='nir_slag_test'"
if ($LASTEXITCODE -ne 0) { throw 'PostgreSQL connection failed.' }
if ($exists -eq '1') {
    $tableCount = & $psql @connection -d nir_slag_test -Atc "SELECT count(*) FROM information_schema.tables WHERE table_schema='public'"
    if ($LASTEXITCODE -ne 0 -or [long]$tableCount -ne 0) { throw 'nir_slag_test already contains tables; refusing to overwrite.' }
} else {
    & $psql @connection -d postgres -c 'CREATE DATABASE nir_slag_test'
    if ($LASTEXITCODE -ne 0) { throw 'CREATE DATABASE failed.' }
}
$script = Join-Path $root 'import-native.sql'
$writer = [IO.StreamWriter]::new($script, $false, [Text.UTF8Encoding]::new($false))
try {
    $writer.WriteLine('BEGIN;')
    foreach ($file in $manifest.files) {
        $path = (Get-NirShortPath (Join-Path $ImportDirectory $file)).Replace('\', '/').Replace("'", "''")
        $writer.WriteLine("\i '$path'")
    }
    foreach ($table in $subset.tables) {
        if ($table.status -ne 'ok') { continue }
        if ($table.name -notin @('Charges', 'AsutpPredictions', 'AsutpPredictionV2s', 'AsutpPredictionV3s')) { throw 'Unexpected subset table.' }
        if ($table.row_count -ne $table.rows.Count) { throw 'Subset row count mismatch.' }
        $quoteName = { param($name) '"' + $name.Replace('"', '""') + '"' }
        foreach ($column in $table.columns) {
            if ($column.type -notmatch '^(integer|bigint|smallint|double precision|real|boolean|text|timestamp without time zone|timestamp with time zone|numeric(\(\d+,\d+\))?|character varying(\(\d+\))?)$') { throw 'Unsupported column type.' }
        }
        $name = & $quoteName $table.name
        $definitions = ($table.columns | ForEach-Object { (& $quoteName $_.name) + ' ' + $_.type }) -join ','
        $writer.WriteLine("CREATE TABLE $name ($definitions);")
        $columns = ($table.columns | ForEach-Object { & $quoteName $_.name }) -join ','
        $csvPath = Join-Path $root ($table.name + '.csv')
        $csv = [IO.StreamWriter]::new($csvPath, $false, [Text.UTF8Encoding]::new($false))
        try {
            foreach ($row in $table.rows) {
                $cells = foreach ($column in $table.columns) {
                    $value = $row.($column.name)
                    if ($null -eq $value) { '\N'; continue }
                    if ($value -is [DateTime]) { $value = $value.ToString('yyyy-MM-ddTHH:mm:ss.ffffff', [Globalization.CultureInfo]::InvariantCulture) }
                    elseif ($value -is [IFormattable]) { $value = $value.ToString($null, [Globalization.CultureInfo]::InvariantCulture) }
                    '"' + ([string]$value).Replace('"', '""') + '"'
                }
                $csv.WriteLine($cells -join ',')
            }
        } finally { $csv.Dispose() }
        $csvSqlPath = (Get-NirShortPath $csvPath).Replace('\', '/').Replace("'", "''")
        $writer.WriteLine("\copy $name ($columns) FROM '$csvSqlPath' WITH (FORMAT csv, NULL '\N')")
        if ($table.primary_key.Count -gt 0) {
            $key = ($table.primary_key | ForEach-Object { & $quoteName $_ }) -join ','
            $writer.WriteLine("ALTER TABLE $name ADD PRIMARY KEY ($key);")
        }
    }
    $writer.WriteLine('COMMIT; ANALYZE;')
} finally { $writer.Dispose() }
& $psql @connection -d nir_slag_test -q -f $script
if ($LASTEXITCODE -ne 0) { throw 'Import failed. Imported transaction was rolled back; preserve diagnostics.' }
foreach ($table in @($manifest.tables) + @($subset.tables | Where-Object status -eq 'ok')) {
    $expected = if ($null -ne $table.row_count) { $table.row_count } else { $table.rows }
    $name = $table.name.Replace('"', '""')
    $actual = & $psql @connection -d nir_slag_test -Atc ('SELECT count(*) FROM "' + $name + '"')
    if ($LASTEXITCODE -ne 0 -or [long]$actual -ne [long]$expected) { throw "Count mismatch: $name" }
    Write-Host "$name : $actual"
}
Write-Host "Mock DB verified: nir_slag_test on 127.0.0.1:$Port"
