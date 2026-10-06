#!/usr/bin/env python3
"""Rebuild and run affected legacy suites serially, retaining no private saves."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import tempfile


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("dotnet", "native-directory", "maps", "nuget", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    parser.add_argument("--suites", nargs="+", choices=("WantedTurnIn", "BusinessHost", "WantedDialogue", "WantedHost", "WantedTurnInHost"))
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[2]
    output = args.output.resolve()
    output.mkdir(parents=True, exist_ok=False)
    native = args.native_directory.resolve() / "libbusiness_lua.so"
    suites = (
        ("WantedTurnIn", "WantedTurnIn.Tests.csproj", (str(root),)),
        ("BusinessHost", "Jianxia2.BusinessHost.Tests.csproj", ("NPC", "MAP", "OUT")),
        ("WantedDialogue", "WantedDialogue.Tests.csproj", (str(root), "SOURCE")),
        ("WantedHost", "WantedHost.Tests.csproj", ("NPC", "MAP", "SOURCE", "CATALOG", "OUT")),
        ("WantedTurnInHost", "WantedTurnInHost.Tests.csproj", ("NPC", "MAP", "SOURCE", "CATALOG", "DATA", "OUT")),
    )
    if args.suites:
        suites = tuple(suite for suite in suites if suite[0] in args.suites)
    results = []
    with tempfile.TemporaryDirectory(prefix="wanted-regressions-private-") as temporary:
        private = Path(temporary)
        env = os.environ.copy()
        env.update({"DOTNET_ROOT": str(args.dotnet.resolve().parent), "DOTNET_CLI_HOME": str(private / "dotnet-cli"),
            "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1", "DOTNET_GENERATE_ASPNET_CERTIFICATE": "false", "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
            "NUGET_PACKAGES": str(args.nuget.resolve()), "LD_LIBRARY_PATH": str(args.native_directory.resolve())})
        for name, project, arguments in suites:
            row = {"suite": name, "success": False}
            result_dir = private / name
            values = {"NPC": str(root / "server-business/ModernLua/data/npc-learning"), "MAP": str(args.maps.resolve()),
                "OUT": str(result_dir), "SOURCE": str(root / "server-business/Online/WantedQuest/Sources"),
                "CATALOG": str(root / "server-business/Online/MonsterConfiguration/Sources"),
                "DATA": str(root / "server-business/Online/WantedQuest")}
            build = subprocess.run([str(args.dotnet.resolve()), "build", str(root / "tests" / name / project),
                "--ignore-failed-sources", "-m:1", "-p:UseSharedCompilation=false"], cwd=root, env=env,
                stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, timeout=180)
            row["buildExitCode"] = build.returncode
            if build.returncode:
                print(build.stdout, flush=True)
                results.append(row)
                break
            assembly = root / "tests" / name / "bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll"
            row["hashes"] = {"testAssembly": hashlib.sha256(assembly.read_bytes()).hexdigest(),
                "businessHost": hashlib.sha256((assembly.parent / "Jianxia2.BusinessHost.dll").read_bytes()).hexdigest(),
                "nativeBridge": hashlib.sha256(native.read_bytes()).hexdigest()}
            run = subprocess.run([str(args.dotnet.resolve()), str(assembly), *[values.get(item, item) for item in arguments]],
                cwd=root, env=env, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, timeout=240)
            row["exitCode"] = run.returncode
            if run.returncode:
                # Test messages contain assertion names, never credentials or saves.
                print(run.stdout[-12000:], flush=True)
                results.append(row)
                break
            report_file = result_dir / "report.json"
            if report_file.is_file():
                report = json.loads(report_file.read_text())
                row.update({"assertions": report["assertions"], "scenarios": report["scenarios"]})
                (output / (name + ".json")).write_text(json.dumps(report, indent=2) + "\n")
            else:
                matches = re.findall(r"(\d+) assertions passed", run.stdout)
                if len(matches) == 1:
                    row["assertions"] = int(matches[0])
                else:
                    unit = json.loads(run.stdout.strip().splitlines()[-1])
                    if unit.get("success") is not True or not isinstance(unit.get("assertions"), int):
                        raise RuntimeError("unrecognized_success_report")
                    row["assertions"] = unit["assertions"]
                    (output / (name + ".json")).write_text(json.dumps(unit, indent=2) + "\n")
            row["success"] = True
            results.append(row)
            (output / "progress.json").write_text(json.dumps(results, indent=2) + "\n")
            print(json.dumps(row, sort_keys=True), flush=True)
    report = {"success": len(results) == len(suites) and all(row["success"] for row in results),
        "privateDirectoryRemoved": not private.exists(), "suites": results}
    (output / "report.json").write_text(json.dumps(report, indent=2) + "\n")
    return 0 if report["success"] and report["privateDirectoryRemoved"] else 1


if __name__ == "__main__":
    raise SystemExit(main())
