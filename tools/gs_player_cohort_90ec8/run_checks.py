#!/usr/bin/env python3
"""Six finite serial checks; invoke only when the managed validation window is granted."""
import argparse
import json
import os
import subprocess
import sys
from pathlib import Path

sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[2]
PROJECT = "tests/GsFoundation.PlayerCohort90ec8/GsFoundation.PlayerCohort90ec8.Tests.csproj"


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--elf", required=True, type=Path)
    p.add_argument("--bootstrap-golden", action="store_true",
                   help="create an absent original-result.json once from successful Debug; Release must compare")
    args = p.parse_args()
    dotnet = os.environ.get("DOTNET")
    if not dotnet:
        p.error("DOTNET must identify the approved managed host")
    golden = ROOT / "docs/gs-foundation/player-cohort-90ec8/evidence/original-result.json"
    if args.bootstrap_golden and golden.exists():
        p.error("--bootstrap-golden requires an absent golden; existing evidence is never replaced")
    if not args.bootstrap_golden and not golden.is_file():
        p.error("original-result.json is absent; explicit --bootstrap-golden is required for first validation")
    output = ROOT / "runtime/checks"
    output.mkdir(parents=True, exist_ok=True)
    rows = []
    def run(command, label):
        result = subprocess.run([str(s) for s in command], cwd=ROOT, text=True, capture_output=True)
        diagnostic = (result.stdout + result.stderr).replace(str(ROOT), "<candidate>")
        (output / (label + ".txt")).write_text(diagnostic)
        tail = "\n".join(diagnostic.rstrip().splitlines()[-4:])
        rows.append(dict(check=label, exit=result.returncode, tail=tail))
        (output / "results.json").write_text(json.dumps(rows, indent=2) + "\n")
        print(label + ":\n" + tail, flush=True)
        if result.returncode:
            raise ValueError("check failed: " + label)
    for flags in ([], ["--negative"]):
        run([sys.executable, "-B", "tools/gs_player_cohort_90ec8/verify_elf.py", "--elf", args.elf.resolve(), *flags],
            "static-negative" if flags else "static")
    for configuration in ("Debug", "Release"):
        run([dotnet, "build", PROJECT, "-c", configuration, "-m:1"], "PlayerCohort90ec8-build-" + configuration)
        result_path = output / ("managed-" + configuration.lower() + ".json")
        if result_path.exists():
            raise ValueError("fresh per-configuration result required: " + str(result_path))
        run([dotnet, f"runtime/gs-foundation/player-cohort-90ec8/bin/tests/{configuration}/net8.0/GsFoundation.PlayerCohort90ec8.Tests.dll",
             result_path], "PlayerCohort90ec8-" + configuration)
        if not result_path.is_file():
            raise ValueError("successful test did not write its explicit result: " + configuration)
        actual = json.loads(result_path.read_text())
        if args.bootstrap_golden and configuration == "Debug":
            with golden.open("x") as stream:
                stream.write(json.dumps(actual, indent=2) + "\n")
        if actual != json.loads(golden.read_text()):
            raise ValueError("managed result differs from frozen golden: " + configuration)
        rows[-1]["goldenMatch"] = True
        (output / "results.json").write_text(json.dumps(rows, indent=2) + "\n")
    print("PASS: six finite serial checks; standalone new cohort; zero shared code changes or old-suite dependency")


if __name__ == "__main__":
    main()
