"""Prepare an isolated, limited PostgreSQL copy; never execute archive views/functions."""
from __future__ import annotations

import argparse
import gzip
import hashlib
import json
import re
import tarfile
from pathlib import Path

TABLES = {"Furnances", "CastIronOutputs", "SlagOutputs", "SiPredictions", "Materials", "MaterialQualities", "ChargeQualities"}


def prepare(backup: Path, output: Path) -> None:
    if output.exists():
        raise ValueError("Choose a new output directory; existing imports are never overwritten.")
    output.mkdir(parents=True)
    manifest: dict = {"backup": backup.name, "sha256": hashlib.sha256(backup.read_bytes()).hexdigest(), "tables": [], "files": []}
    with tarfile.open(backup, "r:") as archive:
        root = json.load(archive.extractfile("meta.json"))
        if root.get("DatabaseType") != "PGSQL" or root.get("Encryption") != "None":
            raise ValueError("Expected an unencrypted PostgreSQL Navicat backup.")
        objects = {item["Name"]: item for item in root["Objects"] if item["Type"] == "Table"}
        for name in sorted(TABLES):
            item = objects[name]
            metadata = json.loads(gzip.decompress(archive.extractfile(item["Metadata"]["Filename"]).read()))
            ddl = metadata["DDL"].split(";", 1)[0].strip()
            if not ddl.startswith(f'CREATE TABLE "{name}" (') or re.search(r"\b(DROP|INSERT|UPDATE|DELETE)\b", ddl, re.I):
                raise ValueError(f"Unexpected table definition: {name}")
            schema_file = f"{len(manifest['files']):04d}-{name}-schema.sql"
            (output / schema_file).write_text(ddl + ";\n", encoding="utf-8")
            manifest["files"].append(schema_file)
            count = 0
            columns = ",".join('"' + field.replace('"', '""') + '"' for field in metadata["Fields"])
            for part in metadata["Data"]:
                raw = gzip.decompress(archive.extractfile(part["Filename"]).read()).decode("utf-8")
                rows = [row.strip() for row in raw.split("\x1e") if row.strip()]
                if any(not row.startswith("(") or not row.endswith(")") for row in rows):
                    raise ValueError(f"Unsupported row encoding: {name}")
                for start in range(0, len(rows), 100):
                    selected = rows[start:start+100]
                    filename = f"{len(manifest['files']):04d}-{name}-data.sql"
                    (output / filename).write_text(f'INSERT INTO "{name}" ({columns}) VALUES\n' + ",\n".join(selected) + ";\n", encoding="utf-8")
                    manifest["files"].append(filename)
                    count += len(selected)
            if count != int(item["Rows"]):
                raise ValueError(f"Row count mismatch in {name}: {count}")
            manifest["tables"].append({"name": name, "rows": count})
            print(f"{name}: {count} rows", flush=True)
    indexes = 'CREATE INDEX ON "CastIronOutputs" ("FurnanceNumber", "StartedAt");\nCREATE INDEX ON "SlagOutputs" ("FurnanceNumber", "StartedAt", "OutputNumber");\nCREATE INDEX ON "SiPredictions" ("FurnaceId", "DateBeg");\n'
    (output / "indexes.sql").write_text(indexes, encoding="utf-8")
    manifest["files"].append("indexes.sql")
    (output / "manifest.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--backup", required=True, type=Path)
    parser.add_argument("--out", required=True, type=Path)
    args = parser.parse_args()
    prepare(args.backup, args.out)
