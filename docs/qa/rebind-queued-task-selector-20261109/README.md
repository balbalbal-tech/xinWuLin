# Actual queued root to native readonly task selector

## Scope

The existing authenticated queued session root can now explicitly opt into its real three-task selector with `SelectAsync(..., showTaskSelector: true)`. The default remains false. After actual selected-character Ready, its sole `_Process`/Pump mounts exactly one selector while the root is in-tree, live, and not queued for deletion. No async mount callback can outlive the root. Before-Ready exit, owner failure, and explicit retirement do not remount it; retirement hides and frees its owned selector.

`INewRebindTaskPresentation` is intentionally only Tasks plus ShowTasksAsync. The original guide session implements it by forwarding to the unchanged real dialogue-close/serial-read method. The queued coordinator implements a separate actual readonly serial method over its existing single adapter/source, checking presentation validity on entry and after awaiting a pre-existing Pending, and rechecking retirement before issuing Inspect. It does not fabricate dialogue, accept/submit/reward, transport, or save-writing capabilities. The same selector renders the explicit readonly labels and uses whichever real presentation owner it was given.

This is a working opt-in dedicated session-root UI composition. It is NOT default Main login integration, a normal equipment client, full guide support, or a publicly deployed service. Its authenticated lobby and public identities must still come from the explicit TLS mode. The outer scene must retire this fixed-map/epoch root before replacing character/map scope; the default ordinary protocol is not attached to this stream.

## Verification domains

### Native mouse interaction: 26 checks

`native-r3.log` executes the actual production CLI RunAsync listener, reads a separate test-only launch/deployment/certificate, authenticates the real lobby, selects the existing isolated character, and mounts the real queued Godot root with the new explicit flag. No fake exchange is used.

At 1280×720, native mouse events select 1267, 1268, and 1269, mount the original TaskForm, and preserve the aggregate top-level `*.json` hashes across Inspect. These hashes do not imply every directory file is unchanged or all Host methods are readonly. Duplicate pressed signals cannot create another simultaneous request. Actual RemoveChild retires the display, an old button callback cannot create a request after exit, and reattachment does not revive the selector. Directory ownership releases at completion.

This is not narrow-screen, complete gameplay, or queued guide-dialogue testing. The old lifetime's real method body is unchanged; its full dialogue regression was not repeated for this interface-only forwarding change.

### Lifecycle boundaries: 5 + 5 + 7 checks

`runtime-boundaries.log` uses the same final production source hashes and a separate native fixture, with three sequential Godot runs and three fresh TLS/store roots:
- `before-ready`: actual AddChild/RemoveChild before Pump, observes faulted Ready, reattaches without mounting UI (5).
- `default`: omitted opt-in UI remains absent while the existing readonly task API still works (5).
- `owner-loss`: real mounted selector starts an Inspect; the actual lobby owner predicate then becomes false. The pending display retires, selector disappears, old Ready is invalid, and directory releases (7).

Each runtime uses actual network/TLS and Godot lifecycle rather than a controlled exchange. No claims are made about formal stress/concurrent thread execution or every possible queued presentation interleaving.

## Resources and evidence

Original shared lock and unchanged guard: 120s, 1024 MiB group, 768 MiB process, 2.25 GiB preflight. Main interaction r3 exited 0 in 13.54s, group749828/process747888 KiB. Boundaries exited 0 in 29.85s, group711184/process707380 KiB. No guard failure. Stage grew 1559177 bytes from217358656 to218917833, below8 MiB. Existing assets, reference DLLs and old logs were verified unchanged; no old evidence was removed.

82 actual source hashes are recorded per final fixture. The interaction Probe is retained as `r3-Probe.cs.saved`; the boundary Probe is the stage's current source. Production/dependency hashes agree across both. The test project builds the narrow actual UI dependency closure (Ui, SourceFonts, SourceIcons, SourceScrollRegion and original TaskForm/SourcePrefab source), not a whole Client package or UI substitute.

Two ordinary compile failures are retained: initial Client.dll reference duplicated All31Registry types from Host dependencies; the next narrow-source closure omitted SourceIcons required by Ui. Neither ran native/TLS or created its intended runtime root. The correction compiled the actual missing production helpers without changing access permissions, friend assembly, production protocol, or guard. The initial/r2 project and manifest snapshots plus logs are preserved. `IsQueuedForDeletion` was added to the mount gate before both successful runtime fixtures.

`tests/RebindQueuedTaskSelector/prepare.py` describes the corrected one-time interaction preparation from the prior listener-r3 stage and `--boundary` preparation after interaction. Both preserve the previous source/project/manifest. Use fresh roots/log names with the original guarded runner; `run-boundaries.sh` sequences the three new native cases. Synthetic credential/certificate/key and saved character data remain isolated uncommitted runtime inputs. No real credential, PEM, private key, DLL, or save directory is included in this evidence set.
