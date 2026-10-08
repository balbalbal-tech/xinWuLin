#!/usr/bin/env python3
"""One build or TCP suite run; invoke only with the lead's serial lease."""
from pathlib import Path
from datetime import datetime, timezone
import hashlib
import json
import os
import resource
import subprocess
import sys
import tempfile
import time

ROOT = Path(__file__).resolve().parents[2]
if len(sys.argv) not in {3, 4} or sys.argv[1] not in {"build", "test", "legacy-build", "legacy"} or (len(sys.argv) == 4 and sys.argv[1] != "legacy"):
    raise SystemExit("usage: run.py build|test|legacy-build|legacy fresh-result-directory [legacy-filter]")
mode = sys.argv[1]
out = Path(sys.argv[2]).resolve()
out.mkdir(parents=True, exist_ok=False)
tools = json.loads((ROOT.parent / "analysis-inputs/player-onboarding-20261006/ADVENTURE_TOOLS.json").read_text())
for field in ("native", "maps"):
    path = Path(tools[field])
    with path.open("rb") as source:
        digest = hashlib.file_digest(source, "sha256").hexdigest()
    if digest != tools[field + "Sha256"]:
        raise SystemExit(field + " identity mismatch")

def sources():
    entries = []
    for folder in ("server-business/Online", "server-business/ModernLua", "shared", "tests/StarterTrainingHost", "tests/BusinessHost"):
        for path in (ROOT / folder).rglob("*"):
            if not path.is_file() or any(part in {"bin", "obj", "__pycache__"} for part in path.relative_to(ROOT).parts):
                continue
            data = path.read_bytes()
            entries.append({"path": str(path.relative_to(ROOT)), "bytes": len(data), "sha256": hashlib.sha256(data).hexdigest()})
    return sorted(entries, key=lambda value: value["path"])

before = sources()
(out / "source-before.json").write_text(json.dumps(before, indent=2) + "\n")
project = "tests/StarterTrainingHost/LegacyCacheCompatibility/LegacyCacheCompatibility.csproj" if mode == "legacy-build" else "tests/StarterTrainingHost/StarterTrainingHost.Tests.csproj"
command = ([tools["dotnet"], "build", project, "-m:1", "-p:BuildInParallel=false", "-p:UseSharedCompilation=false", "-nodeReuse:false", "--verbosity", "minimal"]
           if mode in {"build", "legacy-build"} else
           [tools["dotnet"], str(ROOT / "tests/StarterTrainingHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll"), str(ROOT), tools["maps"], str(out / "suite")])
environment = dict(os.environ)
environment.update(tools["environment"])
environment.update(DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_SKIP_FIRST_TIME_EXPERIENCE="1")
started = datetime.now(timezone.utc).isoformat()
monotonic = time.monotonic()
resource.setrlimit(resource.RLIMIT_CORE, (0, 0))
with tempfile.TemporaryDirectory(prefix="starter-training-private-") as private:
    os.chmod(private, 0o700)
    environment["TMPDIR"] = private
    if mode == "legacy":
        if len(sys.argv) == 4:
            environment["BUSINESS_TEST_FILTER"] = sys.argv[3]
        command = [tools["dotnet"], str(ROOT / "tests/StarterTrainingHost/LegacyCacheCompatibility/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll"),
                   str(ROOT / "server-business/ModernLua/data/npc-learning"), tools["maps"], str(Path(private) / "legacy")]
    with (out / "run.log").open("w") as log:
        result = subprocess.run(command, cwd=ROOT, env=environment, stdout=log, stderr=subprocess.STDOUT, umask=0o077)
    if mode == "legacy" and (Path(private) / "legacy/report.json").is_file():
        legacy = json.loads((Path(private) / "legacy/report.json").read_text())
        sanitized = {key: legacy[key] for key in ("scenarios", "assertions", "passed", "transport", "initialState")}
        (out / "legacy-report.json").write_text(json.dumps(sanitized, indent=2) + "\n")
after = sources()
(out / "source-after.json").write_text(json.dumps(after, indent=2) + "\n")
metadata = {"mode": mode, "startedUtc": started, "elapsedSeconds": round(time.monotonic() - monotonic, 3), "exitCode": result.returncode,
            "sourceUnchanged": before == after, "sourceFiles": len(before), "mapsSha256": tools["mapsSha256"], "nativeSha256": tools["nativeSha256"],
            "originalGsExecuted": False, "originalSkillCompleted": False, "godotExecuted": False, "privateTemporaryRemoved": True}
(out / "result.json").write_text(json.dumps(metadata, indent=2) + "\n")
print(json.dumps(metadata))
print("\n".join((out / "run.log").read_text().splitlines()[-45:]))
raise SystemExit(result.returncode if before == after else 99)
