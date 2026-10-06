#!/usr/bin/env python3
"""Run already-built test host and production Godot controller against real TCP.

Only sanitized reports are retained. Passwords, private configuration and save files
remain in temporary storage and are removed when the fixture shuts down.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path
import selectors
import stat
import subprocess
import tempfile
import time


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--dotnet", required=True, type=Path)
    parser.add_argument("--godot", required=True, type=Path)
    parser.add_argument("--native-directory", required=True, type=Path)
    parser.add_argument("--maps", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args()
    root = Path(__file__).resolve().parents[2]
    output = args.output.resolve()
    output.mkdir(parents=True, exist_ok=False)
    source_paths = set()
    for directory in ("server-business/Online", "server-business/ModernLua", "shared", "client/Business", "client/UI", "tests/WantedTurnInHost"):
        for path in (root / directory).rglob("*"):
            if path.is_file() and path.suffix in (".cs", ".csproj", ".lua", ".py", ".txt") and not {"bin", "obj", "results", "__pycache__"}.intersection(path.relative_to(root).parts):
                source_paths.add(path)
    source_paths.update((root / "client/QA").glob("*Wanted*.cs"))
    source_paths.update((root / "client/QA").glob("*Wanted*.tscn"))
    source_hashes = {str(path.relative_to(root)): hashlib.sha256(path.read_bytes()).hexdigest() for path in sorted(source_paths)}
    for relative in ("tests/WantedTurnInHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll", "tests/WantedTurnInHost/bin/Debug/net8.0/Jianxia2.BusinessHost.dll", "tests/WantedTurnInHost/bin/Debug/net8.0/Jianxia2.Shared.dll", "client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll", "client/.godot/mono/temp/bin/Debug/Jianxia2.Shared.dll"):
        source_hashes[relative] = hashlib.sha256((root / relative).read_bytes()).hexdigest()
    source_hashes["native/libbusiness_lua.so"] = hashlib.sha256((args.native_directory / "libbusiness_lua.so").read_bytes()).hexdigest()
    (output / "source-hashes.json").write_text(json.dumps(source_hashes, indent=2, sort_keys=True) + "\n")
    report = {"success": False, "stage": "startup", "uiRendered": False, "sourceAssetsTested": False}
    host = None
    with tempfile.TemporaryDirectory(prefix="wanted-turnin-live-private-") as temporary:
        private = Path(temporary)
        config = private / "connection.json"
        environment = os.environ.copy()
        environment.update({
            "DOTNET_ROOT": str(args.dotnet.resolve().parent),
            "DOTNET_CLI_HOME": str(private / "dotnet-cli"),
            "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
            "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
            "LD_LIBRARY_PATH": str(args.native_directory.resolve()),
            "XDG_CONFIG_HOME": str(private / "xdg-config"),
            "XDG_CACHE_HOME": str(private / "xdg-cache"),
            "XDG_DATA_HOME": str(private / "xdg-data"),
        })
        try:
            host = subprocess.Popen([
                str(args.dotnet.resolve()),
                str(root / "tests/WantedTurnInHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll"),
                "--serve", str(root / "server-business/ModernLua/data/npc-learning"),
                str(args.maps.resolve()), str(root / "server-business/Online/WantedQuest/Sources"),
                str(root / "server-business/Online/MonsterConfiguration/Sources"),
                str(root / "server-business/Online/WantedQuest"), str(config),
            ], cwd=root, env=environment, stdin=subprocess.PIPE, stdout=subprocess.PIPE,
                stderr=subprocess.PIPE, text=True)
            with selectors.DefaultSelector() as selector:
                selector.register(host.stdout, selectors.EVENT_READ)
                deadline = time.monotonic() + 60
                ready = None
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
            environment.update({"WANTED_TURNIN_LIVE_CONFIG": str(config), "WANTED_TURNIN_LIVE_REPORT": str(output / "controller.json")})
            client = subprocess.run([
                str(args.godot.resolve()), "--headless", "--path", str(root / "client"),
                "res://QA/WantedTurnInLiveEnvelopeAcceptance.tscn",
            ], cwd=root, env=environment, stdout=subprocess.PIPE, stderr=subprocess.PIPE,
                text=True, timeout=180)
            report["clientExitCode"] = client.returncode
            controller = json.loads((output / "controller.json").read_text())
            report["controllerAssertions"] = controller.get("assertions")
            report["controllerStage"] = controller.get("stage")
            if client.returncode != 0 or controller.get("success") is not True:
                raise RuntimeError("controller_did_not_complete")
            if controller.get("uiRendered") is not False or controller.get("sourceAssetsTested") is not False:
                raise RuntimeError("controller_scope_not_explicit")
            report.update({"success": True, "stage": "complete"})
        except BaseException as error:
            # Child output is deliberately not copied into reports, even on error.
            report.update({"success": False, "errorType": type(error).__name__})
        finally:
            if host is not None:
                try:
                    if host.poll() is None:
                        host.stdin.write("stop\n")
                        host.stdin.flush()
                    host.communicate(timeout=15)
                    report["fixtureShutdown"] = "stdin"
                except (BrokenPipeError, subprocess.TimeoutExpired):
                    host.terminate()
                    try:
                        host.communicate(timeout=15)
                        report["fixtureShutdown"] = "SIGTERM"
                    except subprocess.TimeoutExpired:
                        host.kill()
                        host.communicate(timeout=15)
                        report.update({"success": False, "fixtureShutdown": "forced-kill"})
                report["fixtureExitCode"] = host.returncode
                if host.returncode != 0:
                    report["success"] = False
            report["privateConfigRemoved"] = not config.exists()
            if config.exists():
                report["success"] = False
            (output / "runner.json").write_text(json.dumps(report, indent=2) + "\n")
    print(json.dumps(report, sort_keys=True))
    return 0 if report["success"] else 1


if __name__ == "__main__":
    raise SystemExit(main())
