# Wanted source-dialogue client acceptance

The Wanted page is a trusted-import source-dialogue audit. It does not enable formal monster combat, HP, movement, kill attribution, drops, or rewards. The production client sends only State/Open/Choose/Close and copies opaque assignment/session/option tokens from server replies.

## Separate evidence levels

- `WantedEnvelopeAcceptance.tscn`: actual production `BusinessMain` and `GameConnection` in Godot, scripted loopback peer, deterministic injected malformed/foreign/late replies. The internal init-only `WantedEnvelopeProbeOnly` flag suppresses presentation; no UI/font/model is replaced or loaded. The report must say `uiRendered: false`, `sourceAssetsTested: false`, and `mode: engine-injected-envelope-tests`.
- `WantedLiveEnvelopeAcceptance.tscn`: the same production controller and connection communicate with a separately launched real BusinessServer. No injected packets. This verifies authentication, owned character selection, trusted imported state, source menu, opaque choice, source surrender effects, state refresh, business return, logout/relogin and restored completed state. Presentation remains suppressed. The report must say `mode: real-server-headless-production-controller`; this is not original UI acceptance.
- `WantedAcceptance.tscn`: original login/character/NPC UI and the same boundary suite. `WantedOriginalUiPrerequisites.Verify()` first checks the exact known recovery resource closure by size and Git blob identity. Missing originals fail before UI construction. It checks the retained `Assets/Resources/NpcMainWindow.prefab` renderer, actual target/player text substitution and disabled source options. It does not establish mouse or screenshot/pixel acceptance.
- `WantedPlayerAssetAcceptance.tscn`: independent original player asset inspection. Its outcome does not establish Wanted UI, a wanted NPC, combat, or the real server flow.

The presentation suppression flag is internal, default false, and set only by the two explicit QA scenes. Neither a CLI flag nor a network request enables it. Authentication, connection ownership, pending-request handling, state/revision checks, and source option selection are unchanged.

## Run

Use the official Godot .NET 4.6.3 executable, not a non-.NET Godot binary. Serialize all .NET/Godot builds and runs with the task's existing build lease.

Build `client/Jianxia2.Client.csproj` with the installed .NET 8 SDK and `-m:1`. Set the workspace toolchain's `DOTNET_CLI_HOME`, `NUGET_PACKAGES` and official Godot NuGet source as needed; do not change system configuration.

For the isolated controller suite, run the .NET executable with `--headless --path client res://QA/WantedEnvelopeAcceptance.tscn`. Set `WANTED_UI_QA_REPORT` to the desired report filename.

For the real server suite, use `tests/WantedHost/run_godot_live.py`. The coordinator supplies:

- `WANTED_LIVE_CONFIG`: private 0600 JSON containing the loopback host, port, fixture username/password and character ID
- `WANTED_LIVE_REPORT`: output report filename

The client checks the configured character against the real authenticated owned-character list. Credentials and opaque menu tokens are excluded from reports. The deterministic surrender draw belongs only to the test host; production client and server CLI have no forced-draw option.

For original UI acceptance, restore the exact source resources requested in the recovery manifest, including their font/login aliases, then run `res://QA/WantedAcceptance.tscn`. Do not substitute fonts, atlases, layouts, or NPC/player models and do not count the two presentation-suppressed scenes as an original UI pass.
