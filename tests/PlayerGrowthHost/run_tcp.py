#!/usr/bin/env python3
"""Run an already-built private real TCP/source growth suite and close its hashes."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import tempfile


def file_sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


def fingerprints(root, native):
    paths = set()
    for directory in ("server-business/Online", "server-business/ModernLua", "shared", "server/GS/Pak", "tests/PlayerGrowthHost", "tests/WantedCombatHost", "tests/WantedWarrantHost", "tests/WantedExperienceHost", "config"):
        for path in (root / directory).rglob("*"):
            if path.is_file() and path.suffix in (".cs", ".csproj", ".lua", ".py", ".txt", ".json", ".c", ".h") and path.name != "baseline-existing-files.json" and not {"bin", "obj", "results", "__pycache__"}.intersection(path.relative_to(root).parts):
                paths.add(path)
    result = {str(path.relative_to(root)): hashlib.sha256(path.read_bytes()).hexdigest() for path in sorted(paths)}
    for path in sorted((root / "tests/PlayerGrowthHost/bin/Debug/net8.0").glob("*")):
        if path.is_file() and (path.suffix == ".dll" or path.name.endswith((".deps.json", ".runtimeconfig.json"))):
            result[str(path.relative_to(root))] = hashlib.sha256(path.read_bytes()).hexdigest()
    result["native/libbusiness_lua.so"] = hashlib.sha256((native / "libbusiness_lua.so").read_bytes()).hexdigest()
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("dotnet", "native-directory", "maps", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    parser.add_argument("--warrant-only", action="store_true", help="Run only real growth plus source warrant travel composition")
    args = parser.parse_args()
    root, output = Path(__file__).resolve().parents[2], args.output.resolve()
    if output.exists():
        raise RuntimeError("fresh_report_output_required")
    before = fingerprints(root, args.native_directory.resolve())
    before["input/maps_s.pak"] = file_sha256(args.maps.resolve())
    with tempfile.TemporaryDirectory(prefix="player-growth-runner-private-") as temporary:
        private = Path(temporary)
        environment = os.environ.copy()
        environment.update({"TMPDIR": str(private), "DOTNET_ROOT": str(args.dotnet.resolve().parent), "DOTNET_CLI_HOME": str(private / "dotnet-cli"),
            "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1", "DOTNET_CLI_TELEMETRY_OPTOUT": "1", "LD_LIBRARY_PATH": str(args.native_directory.resolve())})
        command = [str(args.dotnet.resolve()), str(root / "tests/PlayerGrowthHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll")]
        completed = subprocess.run(command + (["--warrant"] if args.warrant_only else []) + [str(root), str(args.maps.resolve()), str(output)], cwd=root, env=environment, capture_output=True, text=True, timeout=900)
        stable = before == (fingerprints(root, args.native_directory.resolve()) | {"input/maps_s.pak": file_sha256(args.maps.resolve())})
        output.mkdir(parents=True, exist_ok=True)
        (output / "source-binary-hashes.json").write_text(json.dumps(before, sort_keys=True, indent=2) + "\n")
        suite = json.loads((output / "report.json").read_text()) if (output / "report.json").is_file() else {}
        report = {"success": completed.returncode == 0 and suite.get("success") is True and stable,
            "exitCode": completed.returncode, "sourceAndBinariesStable": stable,
            "scenarios": suite.get("scenarios", 0), "assertions": suite.get("assertions", 0),
            "completedScenarios": re.findall(r"^PASS ([^\r\n]+)", completed.stdout, re.MULTILINE),
            "assertionFailures": re.findall(r"growth_assertion:([^\r\n]+)", completed.stderr),
            "errorCodes": sorted(set(re.findall(r"\b(?:fixture|player_growth|growth|wanted_lifecycle|growth_assertion)[a-z_]*\b", completed.stderr)))}
    report["privateRunnerDirectoryRemoved"] = not private.exists()
    report["success"] &= report["privateRunnerDirectoryRemoved"]
    (output / "runner.json").write_text(json.dumps(report, indent=2) + "\n")
    print(json.dumps(report, sort_keys=True))
    return 0 if report["success"] else 1


if __name__ == "__main__":
    raise SystemExit(main())
