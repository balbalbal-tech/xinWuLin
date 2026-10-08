# Final same-binary server and native acceptance

Verified server DLL:
`6f334c1b820a30794dc697abe8b1cb7ce94459dd672ecfe6bc6bc787cf5c8647`.

The final serial matrix in `validation/final-full-matrix-r1` passed all nine
suites, and checked every copied host DLL against that exact hash:
- LiveRabbitHost: 4,095 assertions / 74 movement intents, fresh complete journey
- OrdinaryCombatHost: 1,062 assertions
- ActiveSkillHost: 106 assertions
- LuohanWholeHost: 643 assertions
- OrdinaryCombatPolicy: 229 assertions
- OrdinaryGrowth: 302 assertions
- OrdinaryProgression: 411 assertions
- OrdinaryCrafting: 192 assertions
- NoviceHuntingHost: 5,470 assertions, including genuine male/female 279–282

The full live journey includes genuine registration, creation, 261–279, lesson,
mixed practice/rabbit combat, explicit pickup/turn-in, two separately earned
owners, and the final basic-failure/identity/lifecycle probes. It ran with the
targeted-fixture and fixture-export environment variables unset. The earlier R7
4,074-assertion run predates final identity guards and remains historical only.

The same final host also passed the earlier final-gates-r1 checks:
- LiveRabbitHost scoped exact-earned-fixture reuse: 105 assertions
- AtomicWholeTransition: 5,675 assertions / 232 cases
- WholeLifecycleTransition: 4,567 assertions / 224 cases

Pinned frozen legacy active-request/event byte equality passed 7 checks.
Production parser suites passed 100 typed rabbit/recovery and 112 legacy ordinary
checks; their source-linked scope is distinct from native rendering.

## Corrected native acceptance

All native gates have now passed on client
`fc4f789a3b6ad0b6c85e4d4a27cfa0e738022fbd212113bd847ab3e64c545658`:
- Genuine original-UI gameplay and corrected placement: 98 checks
- Focused rabbit renderer: 346 checks and 48 viewport images
- Existing Luohan/practice rendering: 630 checks and 7 viewport images
- Existing whole-cast parser: 68 checks

The continuous delivered gameplay video contains 237 original 30fps frames,
7.9 seconds at 1180×738. Its SHA256 is
`286687598f95662c33c6417e661f5befd8bc9eba3b08ccc676da29185f90a0ae`.
Decoded-frame review verified the corrected star at the actual rabbit socket.
Original effects and rabbit asset bytes remain unchanged. The NEW separately
named rabbit root-offset configuration preserves later authored burst offsets;
it does not claim every burst follows a skinned corpse's body centroid.
The earlier raw-placement r2 is historical diagnostic evidence only.

Public source/evidence verification uses the adjacent `verify_release.py` and
`FILES.json`, `INPUTS.json`, `ASSETS.json` manifests. It needs no retained private
fixture, old candidate tree, internal checkpoint manifest, binary or capture log.
The sanitized `validation/server.json` and `validation/client.json` summaries
bind historical execution results and describe their narrower scopes. They do
not launch the game or silently convert a source hash check into execution proof.

Original GS executable execution and original fully completed skills remain
outside this reconstructed NEW temporary slice. Pre-promotion live practice-
fetter overlap is supported by replay but was not positively observed by the
full TCP journey. Linux acceptance is not a new Windows-rendering proof or a
standalone game-distribution claim.

## Reproduction and boundary

Run `scripts/check-live-rabbit-final-matrix.sh MAPS_FILE FRESH_REPORT_DIRECTORY`
after putting the .NET SDK on PATH. MAPS_FILE must name the original
maps_s.pak file; pass its location from your local setup. Set LD_LIBRARY_PATH to
the directory containing your rebuilt libbusiness_lua.so with the ordinary-
growth API before running server tests. Neither executable nor native-library
locations are supplied by this repository. The portable native harness accepts
explicit --godot, --dotnet, --native-library, --maps and expected SHA256 arguments;
see tests/LiveRabbitClientWire/NATIVE_HARNESS.md.

The script serially builds with `-m:1 -p:UseSharedCompilation=false -nodeReuse:false`,
checks the host before and after every build, and checks each copied test DLL.
Do not run native capture concurrently with this matrix.

Tests use real loopback TCP and actual file replacement with bounded fault hooks,
plus an injected clock. Cold reopen is in the same OS process; these checks do
not claim process-kill, power-loss, directory-fsync or native wall-clock behavior.
Valid-capacity full-bag rejection uses a clearly labeled temporary validated inert
inventory, not fabricated earned acquisition. Account-bearing private fixtures
and credentials are excluded from all review/publication packages and footage.
