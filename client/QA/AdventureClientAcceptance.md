# Normal Adventure client entry and verification

This is the NEW server-owned onboarding and movement slice in the existing business account/save host. It keeps the retained original login, selector, creator, HUD, Quanzhou map, five original NPC models and player 1011. The GS100 to Unity10025 projection and fresh-player defaults are explicit NEW policies; original GS movement equivalence is not claimed.

Launch the production host with its verified source inputs and the exact Quanzhou navigation sidecar:

```sh
dotnet server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll \
  --business-data server-business/ModernLua/data/npc-learning \
  --maps /absolute/path/to/verified/maps_s.pak \
  --data-dir /absolute/path/to/save \
  --adventure-navigation client/assets/maps/10025_quanzhou/navigation.json.gz \
  --port 9001
```

Then run the ordinary business scene, without a test character import:

```sh
godot-mono --path client res://Business/Business.tscn -- --business-port 9001
```

Register or log in, choose “新建人物”, enter a name, create the server-supported male 1011 appearance, and select the persisted character. Click unobstructed ground to send a destination. WASD and arrow keys do not move the player. Space stops, Esc returns to the character list, and the original menu's settings controls provide return/logout. Directional-key movement has also been removed from the default legacy Main scene; its other UI shortcuts and click-skill approach remain.

The source creator's old school choices are disabled: creating this appearance does not join a school. The player starts with the server's typed known HP/EXP; MP, next-level progress and unprovided quantities remain unavailable. NPC quest/shop callbacks and school/combat are separate work. Missing source assets fail the view rather than substituting art. The unavailable loading image is not used by this slice; loading status appears in the retained HUD and supports Esc cancellation.

Focused tests:

- `tests/AdventureClientWire`: complete mandatory movement wire validation, wrong policy/projection and missing fields
- `res://QA/AdventureEnvelopeAcceptance.tscn`: actual production controller with a scripted loopback peer and stale request/session/generation cases
- `res://QA/AdventureLiveAcceptance.tscn`: actual production host, fresh registered empty account, original creator and selector, rendered Quanzhou, engine-injected ground clicks, strict 0.01-unit click arrival, ignored WASD/arrow keys, Space/manual stop, server-run/idle, logout/relogin saved position
- The live negative checks hold each physical W/A/S/D/Up/Left/Down/Right key for at least 0.45 seconds and multiple process frames, exceeding the former 0.15-second movement throttle. They require the real scene to be ready, the window focused, and text/modal input gates open; they verify the key is actually pressed, no production Move request is submitted, and position, destination, movement sequence and position revision remain unchanged during hold and after release. These are distinct from scripted-peer envelope fixtures, which do not establish a ready rendered scene.
- Legacy `Main.Qa.cs` likewise checks all eight held/released keys and a production Move observer, then exercises a complete right-click press/release gesture. Its legacy `PlayerState` has no position revision; it checks unchanged authoritative position/destination and absence of Move requests/results instead. Existing chat, menu, mount, target, combat and other unrelated shortcut coverage remains.

For live QA, use a fresh disposable production save and `ADVENTURE_LIVE_QA_OUTPUT=/absolute/output`; pass the real host port through `--business-port`. After acquiring the shared build/run lease, launch `run_adventure_live.py` from the existing authorized graphical desktop terminal with the verified tools profile and a new output directory. Do not create a new display or change display/security settings. Headless mode is rejected for pixel evidence. The report distinguishes scripted engine input from manual UI testing.

## Validation status after the click-only correction

The corrected onboarding client passed a fresh build with 0 warnings and 0 errors, all 42 movement-wire assertions and all 10 headless production-controller assertions in `adventure-results-20261006/click-only-checks-r1/`. The actual production-host rendered flow passed 102 assertions with 7 captures in `render-click-only-r1/`; both processes exited 0 and client/host/shared/native binary hashes remained unchanged. The current native component SHA256 is `90bdb6295f36c7107eaa3ef2bc1566df860bd815473f570cabfc70348dea91c0`. All 7 images were visually reviewed; known original UI binding limitations below remain.

The eight held keys ran for 0.455–0.476 seconds and 19–21 process frames each, with actual physical-key state, window focus and movement input gates checked throughout. They produced no Move request and no position, destination, sequence or revision change. A real engine-injected ground click arrived within the unchanged 0.01 Unity-unit tolerance (preselected-point error 0.0013580322); a second actual ground click established the path stopped by Space. Scene exit, cancellation during loading, registry cleanup, and persisted same-character relogin passed.

The default legacy `Main.tscn` rendered movement check is explicitly **NOT_RUN**, because this candidate lacks the required `10001_wulingmeng/map.json`, map catalog and `player_m2.gltf` source assets. Its directional polling removal is covered by source review and compilation, not by a claimed runtime pass. An opt-in `--qa-suite --qa-phase=click-only` setup now follows the current retained registration/creator/selector UI and requires a focused rendered window, but remains unexecuted until those original assets are restored. `legacy-click-only-r1/preflight.NOT_RUN.json` records this boundary. The existing unrelated legacy UI suites were not rerun. Reports were generated in the onboarding candidate; the starter-story candidate carries the mirrored source changes only.

`click-only-checks-r1/final-manifest.json` binds the current code, binaries and evidence. Earlier passing reports do not validate this correction and remain unchanged as historical evidence.

Historical pre-correction validation: the client build passed with 0 warnings and 0 errors. The pure movement-wire suite passed 42 assertions; the headless production-controller suite passed 10 assertions. Evidence is in `adventure-results-20261006/`. The rendered production-host flow then passed in `adventure-results-20261006/render-final-r3/`: 32 assertions and 7 pixel captures, with unchanged binary hashes before/after and both processes exiting 0. It includes fresh account creation, click and WASD movement, release-to-stop, scene-registry cleanup, cancellation during loading, and persisted same-character reentry. All 7 screenshots were visually inspected. The later `render-current-native-r4/` report also predates the click-only correction. Their WASD expectations are superseded, and neither report is evidence for the corrected controls. These are scripted engine-input passes, not manual UI passes or claims that every original UI binding is restored.

The first rendered run failed its click-arrival assertion. The unchanged diagnostic rerun proved a QA coordinate-domain error: viewport (977.1429, 449.9999) was injected as window input and transformed a second time. The server arrived exactly at the incorrectly injected target, with a clear code and saved position. The final QA converts the camera viewport point with GetFinalTransform before the same Input.ParseInputEvent route. Production picking, server movement and the original 0.01 Unity-unit tolerance were unchanged. Final request, server destination and arrival agree; the preselected point differs by only 0.001358 Unity units. Full traces remain alongside both failed and final reports.

Visible UI limitations remain: the creator has no bound character preview, several HUD Image bindings show green placeholders, selector/detail labels overlap, and original source labels include Vietnamese text. Using retained source layouts and assets is not a claim that the complete original UI has been restored. These bindings are separate follow-up work; no replacement artwork was added in this slice.
