#!/usr/bin/env python3
"""Run an already-built private real TCP/source warrant suite and close its hashes."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import tempfile


def fingerprints(root, native):
    paths = set()
    for directory in ("server-business/Online", "server-business/ModernLua", "shared", "tests/WantedWarrantExperienceHost", "tests/WantedCombatHost", "tests/WantedWarrantHost", "tests/WantedExperienceHost", "config"):
        for path in (root / directory).rglob("*"):
            if path.is_file() and path.suffix in (".cs", ".csproj", ".lua", ".py", ".txt", ".json", ".c", ".h") and path.name != "baseline-existing-files.json" and not {"bin", "obj", "results", "__pycache__"}.intersection(path.relative_to(root).parts):
                paths.add(path)
    result = {str(path.relative_to(root)): hashlib.sha256(path.read_bytes()).hexdigest() for path in sorted(paths)}
    for name in ("Jianxia2.BusinessHost.Tests.dll", "Jianxia2.BusinessHost.dll", "Jianxia2.Shared.dll"):
        relative = "tests/WantedWarrantExperienceHost/bin/Debug/net8.0/" + name
        result[relative] = hashlib.sha256((root / relative).read_bytes()).hexdigest()
    result["native/libbusiness_lua.so"] = hashlib.sha256((native / "libbusiness_lua.so").read_bytes()).hexdigest()
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("dotnet", "native-directory", "maps", "output"):
        parser.add_argument("--" + name, type=Path, required=True)
    args = parser.parse_args()
    root, output = Path(__file__).resolve().parents[2], args.output.resolve()
    if output.exists():
        raise RuntimeError("fresh_report_output_required")
    before = fingerprints(root, args.native_directory.resolve())
    with tempfile.TemporaryDirectory(prefix="wanted-composition-runner-private-") as temporary:
        private = Path(temporary)
        environment = os.environ.copy()
        environment.update({"TMPDIR": str(private), "DOTNET_ROOT": str(args.dotnet.resolve().parent), "DOTNET_CLI_HOME": str(private / "dotnet-cli"),
            "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1", "DOTNET_CLI_TELEMETRY_OPTOUT": "1", "LD_LIBRARY_PATH": str(args.native_directory.resolve())})
        command = [str(args.dotnet.resolve()), str(root / "tests/WantedWarrantExperienceHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll")]
        completed = subprocess.run(command + [str(root), str(args.maps.resolve()), str(output)], cwd=root, env=environment, capture_output=True, text=True, timeout=420)
        stable = before == fingerprints(root, args.native_directory.resolve())
        original = json.loads((root / "tests/WantedWarrantExperienceHost/baseline-existing-files.json").read_text())
        changed = [name for name, digest in original.items() if not (root / name).is_file() or hashlib.sha256((root / name).read_bytes()).hexdigest() != digest]
        unchanged = not changed
        output.mkdir(parents=True, exist_ok=True)
        (output / "source-binary-hashes.json").write_text(json.dumps(before, sort_keys=True, indent=2) + "\n")
        suite = json.loads((output / "report.json").read_text()) if (output / "report.json").is_file() else {}
        report = {"success": completed.returncode == 0 and suite.get("success") is True and stable and unchanged,
            "exitCode": completed.returncode, "sourceAndBinariesStable": stable, "allExistingSourceAndPriorReportsUnchanged": unchanged, "existingFilesVerified": len(original), "changedExistingFiles": changed,
            "scenarios": suite.get("scenarios", 0), "assertions": suite.get("assertions", 0),
            "completedScenarios": re.findall(r"^PASS ([^\r\n]+)", completed.stdout, re.MULTILINE),
            "assertionFailures": re.findall(r"composition_assertion:([^\r\n]+)", completed.stderr),
            "errorCodes": sorted(set(re.findall(r"\b(?:fixture|wanted_warrant|composition_assertion)[a-z_]*\b", completed.stderr)))}
    report["privateRunnerDirectoryRemoved"] = not private.exists()
    report["success"] &= report["privateRunnerDirectoryRemoved"]
    (output / "runner.json").write_text(json.dumps(report, indent=2) + "\n")
    print(json.dumps(report, sort_keys=True))
    return 0 if report["success"] else 1


if __name__ == "__main__":
    raise SystemExit(main())
