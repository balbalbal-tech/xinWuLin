#!/usr/bin/env python3
"""Build frozen server sources, compile synthetic CSV edits, exercise real TCP.

Requires an installed .NET 8 SDK. Does not install tools, run Godot, change CSVs,
change the original JSON, or reuse any player save. All fixtures are temporary.
"""
import argparse
import csv
import io
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tarfile
import tempfile

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT / "tools"))
import compile_config_tables as config


def edit(directory, name, identity, changes):
    path = directory / (name + ".csv")
    with path.open(encoding="utf-8", newline="") as f:
        reader = csv.DictReader(f)
        header, rows = reader.fieldnames, list(reader)
    row = next(r for r in rows if r[header[0]] == str(identity))
    row.update(changes, origin="NEW", reason="Synthetic isolated TCP edit-impact proof; not shipped balance")
    with path.open("w", encoding="utf-8", newline="") as f:
        writer = csv.DictWriter(f, fieldnames=header, lineterminator="\n")
        writer.writeheader()
        writer.writerows(rows)


def run(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--dotnet", default=os.environ.get("DOTNET", "dotnet"))
    parser.add_argument("--server-revision", default="7e2c1690e09476d501c7a54bc15f8082ba59d6be")
    parser.add_argument("--report", type=Path)
    parser.add_argument("--retain-server-bin", type=Path,
                        help="After a passing test, retain this exact archived server build in a new directory")
    args = parser.parse_args(argv)
    revision = subprocess.check_output(["git", "rev-parse", "--verify", args.server_revision + "^{commit}"], cwd=ROOT, text=True).strip()
    archive = subprocess.check_output(["git", "archive", revision, "server", "shared", "tests/ProtocolServerTests/TestSupport.cs"], cwd=ROOT)
    before = {name: config.digest((ROOT / "server/data" / name).read_bytes()) for name in config.FILES}
    authored_before = {p.name: config.digest(p.read_bytes()) for p in (ROOT / "server/config").iterdir()}
    navigation_paths = [ROOT / "client/assets/maps/catalog.json"]
    map_ids = {r["clientMapId"] for r in json.loads((ROOT / "server/data/unity_npcs.json").read_bytes())["maps"]}
    catalog = json.loads(navigation_paths[0].read_bytes())
    for row in catalog["maps"]:
        if row["id"] in map_ids:
            asset = row["path"]
            if not asset.startswith("res://assets/maps/"):
                raise ValueError("unrecognized navigation asset prefix")
            navigation_paths.append(ROOT / "client" / asset[len("res://"):])
    navigation_before = {str(p.relative_to(ROOT)): config.digest(p.read_bytes()) for p in navigation_paths}
    work_root = ROOT / "runtime/config-tests"
    work_root.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(prefix="tcp-", dir=work_root) as temp:
        work = Path(temp)
        frozen = work / "frozen"
        frozen.mkdir()
        with tarfile.open(fileobj=io.BytesIO(archive), mode="r:") as tar:
            tar.extractall(frozen, filter="data")
        test_dir = frozen / "tests/EditableConfig"
        test_dir.mkdir()
        for name in ("EditableConfig.csproj", "Program.cs"):
            shutil.copyfile(Path(__file__).parent / name, test_dir / name)
        source_hashes = {str(p.relative_to(frozen)): config.digest(p.read_bytes())
                         for p in sorted(frozen.rglob("*")) if p.is_file() and p.suffix in (".cs", ".csproj")}
        authored = work / "authoring"
        shutil.copytree(ROOT / "server/config", authored)
        edit(authored, "npcs", 1001, {"name": "配置验证方丈", "interactiveBestDist": "8"})
        edit(authored, "spawns", 13154, {"x": "-23.25", "o": "91.5"})
        edit(authored, "quests", 1201, {"name": "配置验证任务", "rewardExp": "77"})
        edit(authored, "items", 1001, {"name": "配置验证戒刀", "itemReqLevel": "2"})
        edit(authored, "skills", 1027, {"name": "配置验证轻功"})
        output, manifest = config.compile_tables(ROOT / "server/data", authored)
        compiled = work / "compiled"
        config.publish_new_directory(compiled, output, [ROOT / "server/data", authored])
        env = {**os.environ, "DOTNET_PROCESSOR_COUNT": "2", "DOTNET_CLI_TELEMETRY_OPTOUT": "1"}
        project = test_dir / "EditableConfig.csproj"
        build = subprocess.run([args.dotnet, "build", str(project), "--disable-build-servers", "-m:1", "--nologo", "--verbosity", "quiet"],
                               env=env, cwd=ROOT, capture_output=True, text=True, timeout=180)
        print(build.stdout + build.stderr, end="")
        if build.returncode:
            return build.returncode
        assembly = test_dir / "bin/Debug/net8.0/EditableConfig.dll"
        result = subprocess.run([args.dotnet, str(assembly), str(ROOT), str(ROOT / "server/data"), str(compiled)],
                                env=env, cwd=ROOT, capture_output=True, text=True, timeout=90)
        print(result.stdout + result.stderr, end="")
        after = {name: config.digest((ROOT / "server/data" / name).read_bytes()) for name in config.FILES}
        authored_after = {p.name: config.digest(p.read_bytes()) for p in (ROOT / "server/config").iterdir()}
        navigation_after = {str(p.relative_to(ROOT)): config.digest(p.read_bytes()) for p in navigation_paths}
        unchanged = before == after and authored_before == authored_after and navigation_before == navigation_after
        report = {"serverRevision": revision, "frozenSourceSha256": source_hashes,
                  "currentCompilerSha256": config.digest((ROOT / "tools/compile_config_tables.py").read_bytes()),
                  "currentRunnerSha256": config.digest(Path(__file__).read_bytes()),
                  "baselineSha256": before, "checkedInAuthoringSha256": authored_before,
                  "navigationInputsSha256": navigation_before,
                  "buildExitCode": build.returncode, "testExitCode": result.returncode,
                  "inputsUnchanged": unchanged, "compiledConfigSha256": manifest["configSha256"],
                  "newChanges": manifest["changes"], "runtimeOutput": result.stdout,
                  "limitations": ["Only archived Stage B native host tested; no claim about future combat host",
                                  "Skills remain compile-only data; their execution is not tested",
                                  "No Godot/client GUI or original GS binary execution in this test"]}
        if result.returncode == 0 and unchanged and args.retain_server_bin:
            server_bin = frozen / "server/bin/Debug/net8.0"
            for name in ("Jianxia2.Server.dll", "Jianxia2.Shared.dll"):
                if (server_bin / name).read_bytes() != (assembly.parent / name).read_bytes():
                    raise ValueError("retained server differs from the assembly actually tested")
            report["retainedBinarySha256"] = {p.name: config.digest(p.read_bytes())
                                               for p in sorted(server_bin.iterdir()) if p.is_file()}
            shutil.copytree(server_bin, args.retain_server_bin)  # Refuses existing destinations.
            (args.retain_server_bin / "verified-build.json").write_bytes(config.encoded(report))
        if args.report:
            args.report.parent.mkdir(parents=True, exist_ok=True)
            args.report.write_bytes(config.encoded(report))
        return result.returncode if unchanged else 3


if __name__ == "__main__":
    raise SystemExit(run())
