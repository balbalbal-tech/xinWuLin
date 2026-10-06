# Wanted dialogue TCP acceptance

This standalone .NET 8 executable references the online business host and uses its
existing test friend assembly name. It does not compile or execute the original GS
server project. All client operations use actual loopback TCP framing, authentication,
character selection, and wanted protocol requests.

The scenarios register two isolated accounts over TCP, stop the host, explicitly
import level-70 characters at map 100, and import a verified catalog assignment:
KillerID 1036, PosID 1001, map 204, raw coordinates 1453/3468, raw source arguments
`[204,1453,3468,-1,1,1,450]`. This is a NEW logical audited target context, not a
spawned world monster or evidence of original combat attributes. Tasks 1100/1105,
timer 500's handle and active state, the talk script, target generation, lifetime,
and the source-derived player address are explicit fixture values.

Build and run with the official Lua 5.5.1 bridge on the native library search path:

```sh
dotnet build tests/WantedHost/WantedHost.Tests.csproj -m:1
LD_LIBRARY_PATH=/absolute/path/to/wanted-native-r2 \
  dotnet tests/WantedHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll \
  server-business/ModernLua/data/npc-learning \
  /absolute/path/to/maps_s.pak \
  server-business/Online/WantedQuest/Sources \
  server-business/Online/MonsterConfiguration/Sources \
  /absolute/path/to/fresh-report-output
```

When the default CLI home is read-only, set `DOTNET_CLI_HOME` to a writable,
task-specific temporary directory. The output directory must not already exist.

Coverage includes:

- Exclusive store ownership and atomic imports with exact source identity and tuple validation
- Authentication, selected-character ownership, cross-account capabilities, null fields,
  quoted integers, injected identities/entry names, and duplicate JSON keys
- Exact source GBK dialogue and 64-hex assignment/session/option capabilities
- Original draws 91 and 100, ordered surrender effects, and complete persisted task,
  timer, script-binding, lifetime, and event state
- Original draw 90, preserved script prefix, and explicit refusal at unsupported combat
- Exact request replay, payload conflicts, stale/expired sessions, actor/target generation,
  assignment revision, actor revision, close/leave/logout, and selection replacement
- Save failure before invocation, after the random draw, after subsequent recovery,
  and through shutdown/reload, proving an interrupted reservation cannot reroll
- Password relog and exact whole-store reload, unchanged business and training state,
  and backward compatibility with older snapshots that lack the wanted field

Fixture passwords are generated in memory for each run. Disposable account stores
are written only in a random temporary fixture directory, then removed in `finally`.
The report contains scenario names, assertion counts, source identity, and scope
boundaries; it never exports credentials, hashes, session tokens, or saved accounts.

## Live production controller

`--serve` replaces the normal report argument with a new private configuration path.
It starts a separate, disposable real BusinessServer using the same TCP registration
and stopped-server import sequence. Only this test executable fixes the source random
draw to 91. It creates the connection file with permissions 0600 and prints only a
JSON readiness event and the loopback port. Send `stop` on stdin, close stdin, or send
SIGTERM/SIGINT to stop it and remove the configuration and fixture account saves.

With the test host and Godot client already built, the coordinator owns both processes:

```sh
python tests/WantedHost/run_godot_live.py \
  --dotnet /absolute/path/to/dotnet \
  --godot /absolute/path/to/Godot_mono \
  --native-directory /absolute/path/to/wanted-native-r2 \
  --maps /absolute/path/to/maps_s.pak \
  --output /absolute/path/to/fresh-live-report-output
```

This runs `res://QA/WantedLiveEnvelopeAcceptance.tscn` with the production
GameConnection and BusinessMain controller. The test suppresses UI presentation;
passing it establishes authenticated TCP/controller/source persistence behavior,
not original UI rendering, fonts, models, screenshots, mouse operation or combat.
The coordinator retains only sanitized `controller.json` and `runner.json` reports.
