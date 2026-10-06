#!/usr/bin/env python3
"""Run real TCP downed recovery workflow through the production Godot controller.

Fresh, restricted temporary files hold every credential, save and raw controller
report. Only sanitized reports, source hashes, and optional rendered captures survive each run.
"""
import argparse
import hashlib
import json
import os
import re
from pathlib import Path
import selectors
import stat
import subprocess
import tempfile
import time


def sanitized(value):
    if isinstance(value, dict):
        hidden = {"token", "session", "option", "requestid", "username", "password",
                  "hostsignalpath", "configpath", "operationid", "registrationid", "dispatchoperationid", "canceloperationid", "acceptanceoperationid", "regionregistrationid", "encounterid", "receiptid"}
        return {key: sanitized(item) for key, item in value.items() if key.lower() not in hidden}
    if isinstance(value, list):
        return [sanitized(item) for item in value]
    return value


def file_sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


def fingerprints(root, native):
    paths = set()
    for directory in ("server-business/Online", "server-business/ModernLua", "shared", "client/Business", "client/UI", "tests/WantedCombatHost", "tests/WantedRecoveryHost", "tests/WantedWarrantHost", "tests/WantedExperienceHost", "config"):
        for path in (root / directory).rglob("*"):
            if path.is_file() and path.suffix in (".cs", ".csproj", ".lua", ".py", ".txt", ".json", ".c", ".h") and path.name != "baseline-existing-files.json" and not {"bin", "obj", "results", "__pycache__"}.intersection(path.relative_to(root).parts):
                paths.add(path)
    paths.update((root / "client/QA").glob("*WantedCombat*.cs"))
    paths.update((root / "client/QA").glob("*WantedCombat*.tscn"))
    paths.update((root / "client/QA").glob("*wanted_combat*.sh"))
    paths.update((root / "client/QA").glob("*WantedRecovery*.cs"))
    paths.update((root / "client/QA").glob("*WantedWarrant*.cs"))
    paths.update((root / "client/QA").glob("*WantedRecovery*.tscn"))
    paths.update((root / "client/QA").glob("*WantedWarrant*.tscn"))
    paths.update((root / "client/QA").glob("*WantedOriginalUiPrerequisites*.cs"))
    result = {str(path.relative_to(root)): hashlib.sha256(path.read_bytes()).hexdigest() for path in sorted(paths)}
    for relative in ("tests/WantedRecoveryHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll",
                     "tests/WantedRecoveryHost/bin/Debug/net8.0/Jianxia2.BusinessHost.dll",
                     "tests/WantedRecoveryHost/bin/Debug/net8.0/Jianxia2.Shared.dll",
                     "client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll",
                     "client/.godot/mono/temp/bin/Debug/Jianxia2.Shared.dll"):
        result[relative] = hashlib.sha256((root / relative).read_bytes()).hexdigest()
    result["native/libbusiness_lua.so"] = hashlib.sha256((native / "libbusiness_lua.so").read_bytes()).hexdigest()
    return result


def run_mode(args, root, output, mode):
    output.mkdir(exist_ok=False)
    report = {"success": False, "mode": mode, "stage": "startup", "uiRendered": False, "originalUiRendered": False,
              "sourceAssetsTested": False, "targetNpcCreated": False, "combatOrKillTested": False}
    host = None
    with tempfile.TemporaryDirectory(prefix="wanted-recovery-live-private-") as temporary:
        private = Path(temporary)
        config, raw_report = private / "connection.json", private / "controller-private.json"
        environment = os.environ.copy()
        environment.update({"TMPDIR": str(private), "DOTNET_ROOT": str(args.dotnet.resolve().parent),
            "DOTNET_CLI_HOME": str(private / "dotnet-cli"), "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
            "DOTNET_CLI_TELEMETRY_OPTOUT": "1", "LD_LIBRARY_PATH": str(args.native_directory.resolve()),
            "XDG_CONFIG_HOME": str(private / "xdg-config"), "XDG_CACHE_HOME": str(private / "xdg-cache"),
            "XDG_DATA_HOME": str(private / "xdg-data")})
        try:
            host = subprocess.Popen([str(args.dotnet.resolve()),
                str(root / "tests/WantedRecoveryHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll"),
                "--serve", str(root), str(args.maps.resolve()), mode, str(config)],
                cwd=root, env=environment, stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True)
            with selectors.DefaultSelector() as selector:
                selector.register(host.stdout, selectors.EVENT_READ)
                deadline, ready = time.monotonic() + 60, None
                while time.monotonic() < deadline:
                    if host.poll() is not None:
                        raise RuntimeError("fixture_start_failed")
                    if selector.select(timeout=min(1, max(0, deadline - time.monotonic()))):
                        line = host.stdout.readline()
                        if not line:
                            raise RuntimeError("fixture_no_health_signal")
                        value = json.loads(line)
                        if value.get("event") == "ready":
                            ready = value
                            break
                if ready is None or not isinstance(ready.get("port"), int) or not 0 < ready["port"] <= 65535:
                    raise RuntimeError("fixture_health_timeout")
            if not config.is_file() or stat.S_IMODE(config.stat().st_mode) != 0o600:
                raise RuntimeError("fixture_config_permissions")
            report.update({"fixtureReady": True, "privateConfigMode": "0600", "stage": "controller"})
            environment.update({"WANTED_RECOVERY_LIVE_CONFIG": str(config), "WANTED_RECOVERY_LIVE_REPORT": str(raw_report),
                "WANTED_RECOVERY_RENDER": "1" if args.render else "0", "GODOT_BIN": str(args.godot.resolve())})
            if args.render:
                captures = output / "captures"
                captures.mkdir()
                environment["WANTED_RECOVERY_CAPTURE_DIRECTORY"] = str(captures)
            command = [str(args.godot.resolve())]
            if not args.render:
                command.append("--headless")
            command.extend(["--path", str(root / "client"), "res://QA/WantedRecoveryLiveAcceptance.tscn"])
            client = subprocess.run(command, cwd=root, env=environment,
                stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True, timeout=300)
            report["clientExitCode"] = client.returncode
            controller = json.loads(raw_report.read_text())
            report.update({"controllerAssertions": controller.get("assertions"), "controllerStage": controller.get("stage")})
            if client.returncode != 0 or controller.get("success") is not True:
                raise RuntimeError("controller_did_not_complete")
            if controller.get("rendering") is not bool(args.render) or controller.get("originalUiRendered") is not False:
                raise RuntimeError("controller_scope_not_explicit")
            if args.render and mode == "downed" and not controller.get("captures"):
                raise RuntimeError("actual_host_warrant_captures_missing")
            report.update({"success": True, "stage": "controller-complete", "uiRendered": bool(args.render),
                "sourceAssetsTested": bool(args.render), "targetNpcCreated": mode == "downed", "combatOrKillTested": mode == "downed",
                "actualSourceTravel": controller.get("actualSourceTravel") is True, "actualNpcDowned": controller.get("actualHpDamageDowned") is True, "testHostArrivalUsed": False})
        except BaseException as error:
            # Neither child output nor arbitrary exception text is exported.
            report.update({"success": False, "errorType": type(error).__name__})
        finally:
            if raw_report.is_file():
                try:
                    controller = sanitized(json.loads(raw_report.read_text()))
                    (output / "controller.json").write_text(json.dumps(controller, ensure_ascii=False, indent=2) + "\n")
                except (OSError, ValueError):
                    report.update({"success": False, "reportSanitizationFailed": True})
            if host is not None:
                shutdown_output = ""
                shutdown_error = ""
                try:
                    if host.poll() is None:
                        host.stdin.write("stop\n")
                        host.stdin.flush()
                    shutdown_output, shutdown_error = host.communicate(timeout=50)
                    report["fixtureShutdown"] = "stdin"
                except (BrokenPipeError, subprocess.TimeoutExpired):
                    host.terminate()
                    try:
                        shutdown_output, shutdown_error = host.communicate(timeout=50)
                        report["fixtureShutdown"] = "SIGTERM"
                    except subprocess.TimeoutExpired:
                        host.kill()
                        host.communicate(timeout=50)
                        report.update({"success": False, "fixtureShutdown": "forced-kill"})
                report["fixtureExitCode"] = host.returncode
                safe_errors = sorted(set(re.findall(r"\bfixture_[a-z_]+\b", shutdown_error)))
                if safe_errors:
                    report["fixtureErrorCodes"] = safe_errors
                verified = False
                for line in shutdown_output.splitlines():
                    try:
                        event = json.loads(line)
                        if event.get("event") == "persisted-reload-verified" and event.get("mode") == mode:
                            verified = True
                            report["persistedRecovery"] = sanitized(event)
                    except (TypeError, ValueError):
                        pass
                report["terminalDiskReloadVerified"] = verified
                if host.returncode != 0 or not verified:
                    report["success"] = False
            report["privateConfigRemoved"] = not config.exists()
            report["privateSaveRemoved"] = not (private / "fixture-save").exists()
            if not all(report[key] for key in ("privateConfigRemoved", "privateSaveRemoved")):
                report["success"] = False
            if report["success"]:
                report["stage"] = "complete"
    report["privateDirectoryRemoved"] = not private.exists()
    if not report["privateDirectoryRemoved"]:
        report["success"] = False
    (output / "runner.json").write_text(json.dumps(report, indent=2) + "\n")
    print(json.dumps(report, sort_keys=True), flush=True)
    return report


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for option in ("dotnet", "godot", "native-directory", "maps", "output"):
        parser.add_argument("--" + option, required=True, type=Path)
    parser.add_argument("--mode", choices=("downed",), default="downed")
    parser.set_defaults(render=False)
    args = parser.parse_args()
    root, output = Path(__file__).resolve().parents[2], args.output.resolve()
    output.mkdir(parents=True, exist_ok=False)
    before = fingerprints(root, args.native_directory.resolve())
    before["input/maps_s.pak"] = file_sha256(args.maps.resolve())
    (output / "source-hashes.json").write_text(json.dumps(before, indent=2, sort_keys=True) + "\n")
    results = [run_mode(args, root, output / mode, mode) for mode in (args.mode,)]
    stable = before == (fingerprints(root, args.native_directory.resolve()) | {"input/maps_s.pak": file_sha256(args.maps.resolve())})
    report = {"success": stable and all(result["success"] for result in results), "sourceAndBinariesStable": stable,
              "modes": [result["mode"] for result in results], "assertions": sum(result.get("controllerAssertions", 0) or 0 for result in results),
              "uiRendered": any(result["uiRendered"] for result in results), "originalUiRendered": False,
              "sourceAssetsTested": any(result["sourceAssetsTested"] for result in results),
              "targetNpcCreated": any(result["targetNpcCreated"] for result in results),
              "actualSourceTravel": any(result.get("actualSourceTravel", False) for result in results), "actualNpcDowned": all(result.get("actualNpcDowned", False) for result in results), "testHostArrivalUsed": False,
              "combatOrKillTested": any(result["combatOrKillTested"] for result in results)}
    (output / "runner.json").write_text(json.dumps(report, indent=2) + "\n")
    print(json.dumps(report, sort_keys=True))
    return 0 if report["success"] else 1


if __name__ == "__main__":
    raise SystemExit(main())
