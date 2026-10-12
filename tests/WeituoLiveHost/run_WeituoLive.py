"""Run prebuilt Host + explicit normal UI/TCP GS38 acceptance; never build or alter RNG.

The caller supplies verified binaries and owns the project execution lease.
Fresh per-run output contains a private, normally earned Host save. Do not publish it.
"""
import argparse
import json
import os
from pathlib import Path
import subprocess
import time


def stop(process):
    if process is not None and process.poll() is None:
        process.terminate()
        try:
            process.wait(timeout=10)
        except subprocess.TimeoutExpired:
            process.kill()
            process.wait(timeout=5)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source-root", required=True, type=Path)
    parser.add_argument("--maps", required=True, type=Path)
    parser.add_argument("--dotnet", required=True, type=Path)
    parser.add_argument("--host-dll", required=True, type=Path)
    parser.add_argument("--godot", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    parser.add_argument("--headless", action="store_true")
    parser.add_argument("--lease-granted", action="store_true")
    args = parser.parse_args()
    if not args.lease_granted:
        parser.error("the caller must hold the exclusive project execution lease")
    for field in ("source_root", "maps", "dotnet", "host_dll", "godot", "output"):
        value = getattr(args, field)
        if not value.is_absolute():
            parser.error(field + " must be absolute")
    for field in ("maps", "dotnet", "host_dll", "godot"):
        if not getattr(args, field).is_file():
            parser.error(field + " is missing")
    if not (args.source_root / "client/QA/WeituoLiveProbe.tscn").is_file():
        parser.error("source-root has no WeituoLiveProbe scene")
    args.output.mkdir(mode=0o700, parents=False, exist_ok=False)
    host_output = args.output / "host"
    client_output = args.output / "client"
    env = os.environ.copy()
    env.update(WEITUO_LIVE_OUTPUT=str(client_output), COMBAT_TEST_LIVE_HOST_OUTPUT=str(host_output))
    env.setdefault("DOTNET_PROCESSOR_COUNT", "2")
    # Honor caller-provided engine/native library paths and display settings.
    host = client = None
    phase = "host-start"
    summary = {"status": "FAIL", "actualHostTcp": True, "defaultRandomHit": True,
               "manualSourceClock": False, "forcedHit": False, "syntheticSaved": False,
               "pixelsReviewed": False, "audibilityTested": False}
    try:
        with (args.output / "host.log").open("w") as host_log, (args.output / "client.log").open("w") as client_log:
            host = subprocess.Popen([str(args.dotnet), str(args.host_dll), "--source-root", str(args.source_root),
                                     "--maps", str(args.maps), "--output", str(host_output)], env=env,
                                    cwd=args.source_root, stdout=host_log, stderr=subprocess.STDOUT)
            deadline = time.monotonic() + 480
            ready_file = host_output / "ready.json"
            while not ready_file.is_file():
                if host.poll() is not None:
                    raise RuntimeError("host_exited_before_ready")
                if time.monotonic() >= deadline:
                    raise TimeoutError("host_ready_timeout")
                time.sleep(0.05)
            ready = json.loads(ready_file.read_text())
            if ready.get("schema") != "weituo-live-host-v1" or not 1 <= ready.get("port", 0) <= 65535:
                raise RuntimeError("unexpected_host_ready")
            summary["policy"] = ready["policy"]
            phase = "normal-client-ui"
            command = [str(args.godot), "--path", str(args.source_root / "client"), "--audio-driver", "Dummy"]
            if args.headless:
                command.append("--headless")
            command += ["res://QA/WeituoLiveProbe.tscn", "--", "--business-port", str(ready["port"])]
            client = subprocess.Popen(command, env=env, cwd=args.source_root, stdout=client_log, stderr=subprocess.STDOUT)
            while client.poll() is None:
                if host.poll() is not None:
                    stopped = host_output / "stop.request"
                    if host.returncode != 0 or not stopped.is_file() or stopped.read_text() != "complete\n":
                        raise RuntimeError("host_exited_during_client")
                if time.monotonic() >= deadline:
                    raise TimeoutError("normal_client_ui_timeout480s")
                time.sleep(0.1)
            report = json.loads((client_output / "RESULT.json").read_text())
            if client.returncode != 0 or report.get("status") not in ("PASS", "PASS_MISS_ONLY") or not report.get("cleanupComplete"):
                raise RuntimeError("client_acceptance_failed")
            phase = "host-cold-save-validation"
            host.wait(timeout=max(1, deadline - time.monotonic()))
            completed = json.loads((host_output / "completed.json").read_text())
            if host.returncode != 0 or not completed.get("coldConstructorValidated") or not completed.get("coldBytesUnchanged"):
                raise RuntimeError("cold_save_validation_failed")
            counts = completed["counts"]
            casts = report["hitCasts"] + report["missCasts"]
            if counts["gs38CastResolutions"] != casts or counts["gs38RetainedCompleted"] != casts or \
                    counts["gs38RetainedDamage"] != report["hitCasts"] or counts["gs38RetainedMiss"] != report["missCasts"]:
                raise RuntimeError("cold_save_gs38_count_mismatch")
            summary.update(status=report["status"], hitCasts=report["hitCasts"], missCasts=report["missCasts"],
                           hitBranch=report["hitBranch"], missBranch=report["missBranch"],
                           clientResult="client/RESULT.json", coldSaveValidated=True, counts=counts)
    except Exception as error:
        summary.update(error=type(error).__name__, phase=phase)
    finally:
        stop(client)
        stop(host)
        (args.output / "RESULT.json").write_text(json.dumps(summary, indent=2) + "\n")
    print("WEITUO_LIVE_RUNNER " + summary["status"])
    return 0 if summary["status"] in ("PASS", "PASS_MISS_ONLY") else 1


if __name__ == "__main__":
    raise SystemExit(main())
