"""Serial production-controller QA on an unchanged copy of a genuinely earned save.

No builds, network downloads, save edits, original GS execution or account output.
Caller must hold the exclusive project execution lease and supply verified tools.
"""
from pathlib import Path
import argparse
import hashlib
import json
import os
import re
import shutil
import subprocess
import tempfile
import time
import threading
import signal
from datetime import datetime, timezone


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    parser.add_argument("tools", type=Path)
    parser.add_argument("fixture", type=Path)
    parser.add_argument("--headless", action="store_true")
    parser.add_argument("--lease-granted", action="store_true")
    args = parser.parse_args()
    if not args.lease_granted:
        raise SystemExit("exclusive execution lease required")
    root = Path(__file__).resolve().parents[2]
    output = args.output.resolve()
    output.mkdir(parents=True, exist_ok=False)
    fixture = args.fixture.resolve()
    tools = json.loads(args.tools.read_text())
    digest = lambda path: hashlib.sha256(path.read_bytes()).hexdigest()
    if digest(Path(tools["native"])) != tools["nativeSha256"]:
        raise SystemExit("verified reconstructed native library hash changed")
    env = os.environ.copy()
    env.update(tools["environment"])
    env.update({"DOTNET_PROCESSOR_COUNT": "2", "DOTNET_GCHeapHardLimit": "0x30000000", "DOTNET_GCConserveMemory": "9"})
    if not args.headless and not (env.get("DISPLAY") or env.get("WAYLAND_DISPLAY")):
        raise SystemExit("an existing native display is required")
    report = {"passed": False, "rendered": not args.headless, "originalGsExecuted": False,
              "fixtureSaveSha256": digest(fixture / "save/business-world.json"), "audibleOutputVerified": False,
              "audioScope": "Dummy audio; original jyt resource/runtime playback binding only, no audible-output claim"}
    host = client = capture = None
    capture_thread = None
    capture_stop = threading.Event()
    capture_errors = []

    def stop(process):
        if process is not None and process.poll() is None:
            process.terminate()
            try:
                process.wait(timeout=12)
            except subprocess.TimeoutExpired:
                process.kill()
                process.wait(timeout=5)

    try:
        with tempfile.TemporaryDirectory(prefix="jiaye-live-private-") as folder:
            private = Path(folder)
            os.chmod(private, 0o700)
            shutil.copytree(fixture / "save", private / "save")
            shutil.copyfile(fixture / "profile.json", private / "profile.json")
            os.chmod(private / "profile.json", 0o600)
            for name in ("data", "config", "cache"):
                (private / name).mkdir()
            env.update({"JIAYE_LIVE_PROFILE": str(private / "profile.json"), "JIAYE_LIVE_OUTPUT": str(output),
                        "XDG_DATA_HOME": str(private / "data"), "XDG_CONFIG_HOME": str(private / "config"), "XDG_CACHE_HOME": str(private / "cache")})
            if not args.headless:
                env["JIAYE_LIVE_NATIVE_VIDEO"] = "1"

            def record_viewport():
                nonlocal capture
                try:
                    deadline = time.monotonic() + 500
                    while not (output / "capture-ready.json").exists() and not capture_stop.is_set() and time.monotonic() < deadline:
                        time.sleep(.025)
                    if capture_stop.is_set():
                        return
                    if not (output / "capture-ready.json").exists():
                        raise RuntimeError("viewport_capture_ready_timeout")
                    region = json.loads((output / "capture-region.json").read_text())
                    if not (region["viewportOnly"] and region["x"] >= 0 and region["y"] >= 0 and 100 <= region["width"] <= 3840 and 100 <= region["height"] <= 2160):
                        raise RuntimeError("invalid_viewport_capture_region")
                    display = env.get("DISPLAY")
                    if not display:
                        raise RuntimeError("native_capture_requires_verified_x11_display")
                    ffmpeg = shutil.which("ffmpeg")
                    if not ffmpeg:
                        raise RuntimeError("verified_ffmpeg_not_installed")
                    command = [ffmpeg, "-nostdin", "-y", "-hide_banner", "-f", "x11grab", "-framerate", "30", "-video_size",
                               str(region["width"]) + "x" + str(region["height"]), "-i", display + "+" + str(region["x"]) + "," + str(region["y"]),
                               "-an", "-c:v", "libx264", "-threads", "2", "-preset", "ultrafast", "-crf", "20", "-fps_mode", "passthrough",
                               str(output / "jiaye-native-viewport.mp4")]
                    started = datetime.now(timezone.utc).isoformat()
                    with (private / "capture.log").open("w") as log:
                        capture = subprocess.Popen(command, env=env, stdout=log, stderr=subprocess.STDOUT)
                        deadline = time.monotonic() + 15
                        while time.monotonic() < deadline and capture.poll() is None:
                            if "frame=" in (private / "capture.log").read_text():
                                break
                            time.sleep(.025)
                        if capture.poll() is not None or "frame=" not in (private / "capture.log").read_text():
                            raise RuntimeError("viewport_capture_first_frame_failed")
                        (output / "capture-started.json").write_text(json.dumps({"startedUtc": started, "region": region, "requestedSamplingFps": 30,
                            "method": "Actual continuous X11 viewport capture; passthrough timestamps, no synthetic frames or audio overlay"}))
                        while not (output / "capture-complete.json").exists() and not capture_stop.is_set() and capture.poll() is None:
                            time.sleep(.025)
                        if capture.poll() is None:
                            capture.send_signal(signal.SIGINT)
                        capture.wait(timeout=15)
                    if capture.returncode not in (0, 255):
                        raise RuntimeError("viewport_capture_encoder_failed")
                    (output / "capture-stopped.json").write_text(json.dumps({"stoppedUtc": datetime.now(timezone.utc).isoformat(), "exitCode": capture.returncode}))
                except Exception as error:
                    capture_errors.append(str(error) if isinstance(error, RuntimeError) else type(error).__name__)
                    stop(capture)
                    (output / "capture-stopped.json").write_text(json.dumps({"failed": True, "error": capture_errors[-1]}))
            client_dll = root / "client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll"
            host_dll = root / "server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll"
            for binary, directories in ((client_dll, ["client", "shared"]), (host_dll, ["server-business/Online", "server-business/ModernLua", "shared"])):
                sources = [p for directory in directories for p in (root / directory).rglob("*.cs") if not {".godot", "bin", "obj"} & set(p.parts)]
                if not all(p.stat().st_mtime_ns <= binary.stat().st_mtime_ns for p in sources):
                    raise RuntimeError("source_is_newer_than_built_binary")
            report["binaries"] = {p.relative_to(root).as_posix(): digest(p) for p in (client_dll, host_dll, client_dll.parent / "Jianxia2.Shared.dll", host_dll.parent / "Jianxia2.Shared.dll")}
            options = {
                "--business-data": "server-business/ModernLua/data/npc-learning",
                "--adventure-navigation": "server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz",
                "--starter-story-data": "server-business/Online/StarterStory/Resources",
                "--city-tour-data": "server-business/Online/CityTour/Resources",
                "--starter-training-data": "server-business/Online/StarterTraining/Resources",
                "--starter-town-data": "server-business/Online/StarterTown/Resources",
                "--novice-hunting-data": "server-business/Online/NoviceHunting/Resources",
                "--ordinary-crafting-data": "server-business/Online/OrdinaryCrafting/Resources",
                "--ordinary-growth-data": "server-business/ModernLua/data/player-growth",
                "--ordinary-growth-experience-data": "server-business/Online/WantedCombat/ExperienceSources",
            }
            command = [tools["dotnet"], str(host_dll), "--maps", tools["maps"], "--data-dir", str(private / "save"), "--port", "0",
                       "--starter-town-teacher-policy", "new-local-teacher-anti-enthrallment0-v1", "--enable-starter-story", "--enable-ordinary-combat", "--enable-ordinary-storage"]
            for key, value in options.items():
                command += [key, str(root / value)]
            try:
                with (private / "host.log").open("w") as host_log, (private / "client.log").open("w") as client_log:
                    host = subprocess.Popen(command, cwd=root, env=env, stdout=host_log, stderr=subprocess.STDOUT)
                    deadline = time.monotonic() + 60
                    port = None
                    while time.monotonic() < deadline:
                        if host.poll() is not None:
                            raise RuntimeError("host_startup_failed")
                        match = re.search(r"business-ui listening 127\.0\.0\.1:(\d+)", (private / "host.log").read_text())
                        if match:
                            port = match[1]
                            break
                        time.sleep(.1)
                    if port is None:
                        raise RuntimeError("host_startup_timeout")
                    command = [tools["godot"], "--audio-driver", "Dummy", "--path", str(root / "client"), "res://QA/JiayeSecondLessonLiveAcceptance.tscn", "--", "--business-port", port]
                    if args.headless:
                        command.insert(1, "--headless")
                    else:
                        capture_thread = threading.Thread(target=record_viewport, name="jiaye-native-viewport")
                        capture_thread.start()
                    client = subprocess.Popen(command, cwd=root, env=env, stdout=client_log, stderr=subprocess.STDOUT)
                    report["clientExitCode"] = client.wait(timeout=600)
                    capture_stop.set()
                    if capture_thread is not None:
                        capture_thread.join(timeout=20)
                        if capture_thread.is_alive() or capture_errors:
                            raise RuntimeError("viewport_capture_failed")
                    if report["clientExitCode"] != 0:
                        raise RuntimeError("production_client_acceptance_failed")
                    result = json.loads((output / "report.json").read_text())
                    if not result["passed"]:
                        raise RuntimeError("production_client_report_failed")
                    report["checks"] = result["count"]
                if not args.headless:
                    ffprobe = shutil.which("ffprobe")
                    if not ffprobe:
                        raise RuntimeError("verified_ffprobe_not_installed")
                    probe = subprocess.run([ffprobe, "-v", "error", "-select_streams", "v:0", "-show_entries",
                        "stream=codec_name,width,height,nb_frames,avg_frame_rate,duration:frame=best_effort_timestamp_time,pkt_duration_time,key_frame",
                        "-show_frames", "-of", "json", "jiaye-native-viewport.mp4"], cwd=output, capture_output=True, text=True, timeout=60, check=True)
                    proof = json.loads(probe.stdout)
                    frames = proof["frames"]
                    times = [float(frame["best_effort_timestamp_time"]) for frame in frames]
                    if len(times) < 30 or any(b <= a for a, b in zip(times, times[1:])):
                        raise RuntimeError("native_video_frame_pts_invalid")
                    video = output / "jiaye-native-viewport.mp4"
                    proof.update({"file": video.name, "sha256": digest(video), "frameCount": len(frames), "firstPts": times[0], "lastPts": times[-1],
                                  "source": "Actual continuous viewport capture", "syntheticInterpolation": False, "audioOverlay": False, "audibleOutputVerified": False})
                    (output / "native-video-pts.json").write_text(json.dumps(proof, indent=2) + "\n")
                    report["nativeVideo"] = {key: proof[key] for key in ("file", "sha256", "frameCount", "firstPts", "lastPts", "syntheticInterpolation", "audioOverlay", "audibleOutputVerified")}
                stop(client)
                stop(host)
                capture_stop.set()
                stop(capture)
                if capture_thread is not None:
                    capture_thread.join(timeout=20)
                before = json.loads((fixture / "save/business-world.json").read_text())
                after = json.loads((private / "save/business-world.json").read_text())
                if len(before["AdventurePlayers"]) != 1:
                    raise RuntimeError("single_disposable_character_fixture_required")
                identity = next(iter(before["AdventurePlayers"]))
                old_player, player = before["AdventurePlayers"][identity], after["AdventurePlayers"][identity]
                for field in ("Hp", "MaxHp", "Inventory"):
                    if player[field] != old_player[field]:
                        raise RuntimeError("unexpected_noncombat_player_mutation_" + field)
                old_actor, actor = before["Gameplay"]["Actors"][identity], after["Gameplay"]["Actors"][identity]
                for field in ("Skills", "Economy", "Potential"):
                    if actor.get(field) != old_actor.get(field):
                        raise RuntimeError("unexpected_noncombat_actor_mutation_" + field)
                owner = after["ActiveSkills"][identity]
                if set(owner["Learned"]) != {"35", "36"} or not owner.get("SecondLesson"):
                    raise RuntimeError("durable_second_lesson_receipt_missing")
                casts = sum(event["Kind"] == "Cast" for event in result["events"])
                gas = player["CombatResources"]["Gas"]
                if gas != old_player["CombatResources"]["Gas"] - casts:
                    raise RuntimeError("durable_shared_gas_debit_mismatch")
                old_rabbits = {rabbit["Id"]: rabbit for rabbit in old_player["NoviceHunting"]["Rabbits"]}
                new_deaths = sorted((rabbit for rabbit in player["NoviceHunting"]["Rabbits"] if old_rabbits[rabbit["Id"]]["DeathRevision"] == 0 and rabbit["DeathRevision"] > 0), key=lambda rabbit: rabbit["DeathRevision"])
                experience = old_player["Experience"]
                receipts = player["NoviceHunting"]["Combat"]["Receipts"]
                for rabbit in new_deaths:
                    matching = [receipt for receipt in receipts if receipt["Target"]["LocalId"] == rabbit["Id"] and receipt.get("Death") is not None and receipt["Death"]["Revision"] == rabbit["DeathRevision"]]
                    # StarterStoryPolicy.ExperienceCap and canonical RabbitDeathProposal.
                    next_experience = min(2_000_000_000, experience + 2)
                    if len(matching) != 1 or rabbit["Hp"] != 0 or rabbit["ExperienceBefore"] != experience or rabbit["ExperienceAfter"] != next_experience:
                        raise RuntimeError("canonical_new_rabbit_death_experience_mismatch")
                    death = matching[0]["Death"]
                    if death["ExperienceBefore"] != experience or death["ExperienceAfter"] != next_experience:
                        raise RuntimeError("canonical_death_receipt_experience_mismatch")
                    experience = next_experience
                if player["Experience"] != experience:
                    raise RuntimeError("unexpected_experience_outside_canonical_deaths")
                report["durableAudit"] = {"newSecondLessonReceipt": True, "only35And36Learned": True, "unrelatedPlayerAndActorStateUnchanged": True,
                    "gas": gas, "acceptedCasts": casts, "newCanonicalRabbitDeaths": len(new_deaths), "experienceBefore": old_player["Experience"],
                    "experienceAfter": experience, "exactCappedDeathRewardsVerified": True}
                report["finalSaveSha256"] = digest(private / "save/business-world.json")
                report["passed"] = True
            finally:
                stop(client)
                stop(host)
                capture_stop.set()
                stop(capture)
                if capture_thread is not None:
                    capture_thread.join(timeout=20)
                replacements = [(str(private), "<private-fixture>"), (str(root), "<project>"), (str(output), "<output>"),
                                (str(args.tools.resolve()), "<verified-tools>"), (tools["maps"], "<verified-map-package>"),
                                (str(Path(tools["native"]).parent), "<verified-native-directory>")]
                for name in ("host.log", "client.log"):
                    if (private / name).exists():
                        text = (private / name).read_text()
                        for old, new in sorted(replacements, key=lambda p: len(p[0]), reverse=True):
                            text = text.replace(old, new)
                        (output / name).write_text(text)
    except Exception as error:
        report["errorType"] = type(error).__name__
        # Known fixed labels only; exception strings can contain private paths.
        if isinstance(error, RuntimeError):
            report["error"] = str(error)
    finally:
        stop(client)
        stop(host)
        capture_stop.set()
        stop(capture)
        if capture_thread is not None:
            capture_thread.join(timeout=20)
        report["ownedProcessesTerminal"] = all(p is None or p.poll() is not None for p in (client, host, capture)) and (capture_thread is None or not capture_thread.is_alive())
        (output / "runner-report.json").write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps(report, ensure_ascii=False))
    return 0 if report["passed"] else 1


if __name__ == "__main__":
    raise SystemExit(main())
