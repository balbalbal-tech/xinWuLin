# Rendered native-world recovery acceptance

This opt-in harness exercises the actual Godot client against a separately started .NET TCP server. It does not inject snapshots, characters, NPCs, positions, damage, or quest rewards. Use a disposable development account and save; never reuse a real password.

After building the current server and client with the approved .NET8/Godot4.6.3 tools, run from a real desktop terminal:

```sh
export DOTNET=/path/to/dotnet
export GODOT_BIN=/path/to/Godot_mono
QA_BUILD=0 bash client/QA/run_native_world_qa.sh
```

The default script builds serially; `QA_BUILD=0` only skips compilation when it has already been verified. It pins server assemblies in the output directory, creates local ephemeral credentials in environment variables, starts a loopback-only native-data server, and terminates only its own recorded server process. A missing display is an error, not a silent headless substitution. No global asset import is required.

## Checked paths

- Original LoginForm registration, original role-creation/selection forms, and EnterGame use real `Input.ParseInputEvent` mouse press/release through Godot's GUI dispatch
- LineEdit input is explicitly assigned by the automated fixture and emits TextChanged; this is not claimed as manual keyboard entry
- Actual TCP auth/creation selects source role1011 and verifies its four body IDs and original birth point
- Native click path tests require release before movement and reject a17-physical-pixel drag (source uses >16)
- Original1201 UI: four source introduction lines, accept, close/reopen verifier dialogue without early progress, final talk callback, separate claim and exact Exp70 through real TCP
- The existing development inspection travel service visits Quanzhou; travel is not claimed to restore original portals
- All65 source Quanzhou NPCs must have unique IDs/keys and actual mesh nodes
- Elder24849, weapon merchant24834 and traveler24883 must use live original idle animations with changing actual skeleton poses; near/far interactions must be validated by the real server
- The harness captures actual viewport PNGs and short idle frame sequences, then records their monotonic timestamps and server ticks

Setup travel and long walking destinations are ordinary production TCP commands. They are deliberately distinguished from the local press/release path test. This checkpoint does not test later quests, active-skill rules, hurt/death networking, projectiles, effects, role previews, or all29 maps. Those require their own integration acceptance.

## Evidence and video

Each run is ignored under `client/QA/runs/` by default. Inspect `client.log`, `server.log`, `results-native-world.json`, `native-npc-evidence.json`, the actual PNGs, and the before/after assembly hashes. Engine errors, failed assertions, timeouts or an absent success marker fail the run. A passing JSON alone is not a visual review.

```sh
python3 client/QA/encode_native_idle_video.py client/QA/runs/<run>
```

The encoder preserves observed frame intervals within each NPC sequence and cuts travel between NPCs. The source timestamps remain alongside it. It does not interpolate missing frames or manufacture effects. Deliver this as an **automated rendered test recording**, not a manual-play recording, production benchmark, or proof of untested systems. The MP4 must remain below19MB for delivery.

This file describes the harness. Fresh measured results and visual review must be recorded separately before declaring a restored stage accepted.
