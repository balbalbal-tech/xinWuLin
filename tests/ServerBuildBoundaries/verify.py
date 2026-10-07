#!/usr/bin/env python3
"""Verify the default-server compilation boundary in this isolated candidate."""
from pathlib import Path
import argparse
import hashlib
import json
import os
import select
import signal
import subprocess
import time

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
PROJECT = ROOT / "server/Jianxia2.Server.csproj"
SETTINGS = json.loads((ROOT.parent / "analysis-inputs/player-onboarding-20261006/ADVENTURE_TOOLS.json").read_text())
DOTNET = SETTINGS["dotnet"]
ENV = os.environ.copy()
ENV.update(SETTINGS["environment"])
ENV.update({"DOTNET_NOLOGO": "1", "DOTNET_CLI_TELEMETRY_OPTOUT": "1"})
MAPS = Path(SETTINGS["maps"])
assert hashlib.sha256(Path(SETTINGS["native"]).read_bytes()).hexdigest() == SETTINGS["nativeSha256"]
assert hashlib.sha256(MAPS.read_bytes()).hexdigest() == SETTINGS["mapsSha256"]


def run(label, args, timeout=180):
    start = time.monotonic()
    result = subprocess.run([DOTNET, *map(str, args)], cwd=ROOT, env=ENV,
                            stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
                            text=True, timeout=timeout)
    (HERE / f"{label}.log").write_text(result.stdout)
    (HERE / f"{label}.command.json").write_text(json.dumps({
        "command": [DOTNET, *map(str, args)], "cwd": str(ROOT),
        "exitCode": result.returncode, "seconds": round(time.monotonic() - start, 3)
    }, indent=2) + "\n")
    print(f"{label}: exit={result.returncode}", flush=True)
    if result.returncode:
        print(result.stdout[-12000:], flush=True)
        raise RuntimeError(f"{label} failed; see {label}.log")
    return result.stdout


def items(label):
    return json.loads(run(label, ["msbuild", PROJECT, "-nologo",
                                 "-getItem:Compile,ProjectReference,None"]))["Items"]


def boundary():
    patched = PROJECT.read_text()
    probes = [ROOT / "server/GS/DefaultServerBoundaryProbe/IndependentSource.cs",
              ROOT / "server/BoundaryProbe/obj/Debug/Probe.AssemblyInfo.cs",
              ROOT / "server/BoundaryProbe/bin/Debug/Probe.cs"]
    for probe in probes:
        assert not probe.exists(), probe
        probe.parent.mkdir(parents=True, exist_ok=True)
        probe.write_text("#error A separate module or nested build output entered the default server\n")
    try:
        PROJECT.write_text((HERE / "Jianxia2.Server.csproj.before").read_text())
        before = items("compile-items-before")
        PROJECT.write_text(patched)
        after = items("compile-items-after")
        old = {x["Identity"].replace("\\", "/") for x in before["Compile"]}
        new = {x["Identity"].replace("\\", "/") for x in after["Compile"]}
        expected = {p.name for p in (ROOT / "server").glob("*.cs")}
        assert new == expected, (sorted(new - expected), sorted(expected - new))
        assert all(str(p.relative_to(ROOT / "server")) in old for p in probes)
        assert all(str(p.relative_to(ROOT / "server")) not in new for p in probes)
        assert before["ProjectReference"] == after["ProjectReference"]
        assert before["None"] == after["None"]
        run("default-server-build", ["build", PROJECT, "-m:1", "--disable-build-servers",
                                     "-p:UseSharedCompilation=false", "--nologo"])
        (HERE / "boundary-result.json").write_text(json.dumps({
            "passed": True, "baselineCompileCount": len(old), "fixedCompileCount": len(new),
            "defaultSources": sorted(new), "excludedCount": len(old - new),
            "projectReferencesUnchanged": True, "contentItemsUnchanged": True,
            "negativeCompileProbes": [str(p.relative_to(ROOT)) for p in probes],
            "buildWithNegativeProbesPassed": True
        }, indent=2) + "\n")
    finally:
        PROJECT.write_text(patched)
        for probe in probes:
            probe.unlink(missing_ok=True)


def regression():
    test = ROOT / "tests/BusinessHost/Jianxia2.BusinessHost.Tests.csproj"
    run("business-host-test-build", ["build", test, "-m:1", "--disable-build-servers",
                                     "-p:UseSharedCompilation=false", "--nologo"])
    run("business-host-tests", [test.parent / "bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll",
        ROOT / "server-business/ModernLua/data/npc-learning", MAPS, HERE / "business-host-results"], 240)


def entry():
    dll = ROOT / "server/bin/Debug/net8.0/Jianxia2.Server.dll"
    demo = run("demo-help", [dll, "--help"])
    business = run("business-help", [dll, "--business-runtime", "--help"])
    direct = run("business-direct-help", [
        ROOT / "server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll", "--help"])
    assert "legacy demo server v1" in demo and "loopback only" in demo
    assert business == direct and "Business profile:" in business
    save = HERE / "cli-demo-state"
    assert not save.exists(), "fresh CLI save required"
    cmd = [DOTNET, str(dll), "--listen", "127.0.0.1", "--port", "0", "--data-dir", str(save)]
    lines = []
    process = subprocess.Popen(cmd, cwd=ROOT, env=ENV, stdout=subprocess.PIPE,
                               stderr=subprocess.STDOUT, text=True, bufsize=1)
    try:
        deadline = time.monotonic() + 25
        ready = False
        while time.monotonic() < deadline and process.poll() is None:
            if select.select([process.stdout], [], [], 0.2)[0]:
                line = process.stdout.readline()
                lines.append(line)
                if "Jianxia2 legacy demo v1 ready: 127.0.0.1:" in line:
                    ready = True
                    break
        assert ready, "CLI did not report loopback readiness"
        process.send_signal(signal.SIGTERM)
        rest, _ = process.communicate(timeout=20)
        lines.append(rest)
        assert process.returncode == 0, process.returncode
        assert "Server stopped; state saved. (legacy demo)" in "".join(lines)
        state = json.loads((save / "state.json").read_text())
        assert state["runtimeMode"] == "demo-fixture"
        assert not (save / "business-world.json").exists()
    finally:
        if process.poll() is None:
            process.kill()
            rest, _ = process.communicate(timeout=10)
            lines.append(rest)
        (HERE / "cli-demo-smoke.log").write_text("".join(lines))
        (HERE / "cli-demo-smoke.command.json").write_text(json.dumps({
            "command": cmd, "exitCode": process.returncode
        }, indent=2) + "\n")
    (HERE / "entry-result.json").write_text(json.dumps({
        "passed": True, "demoHelpPassed": True, "businessHelpMatchesDirectHost": True,
        "demoStartedOnEphemeralLoopbackPort": True, "gracefulSigtermSavedDemoState": True,
        "defaultDllSha256": hashlib.sha256(dll.read_bytes()).hexdigest()
    }, indent=2) + "\n")


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("step", choices=["boundary", "regression", "entry"])
    args = parser.parse_args()
    {"boundary": boundary, "regression": regression, "entry": entry}[args.step]()
