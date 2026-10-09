# Path-owned NPC approach (default off)

Base: `29ae16fc4dfe3f273ab0358a4a9c85e299a81fe1`. This slice changes three client files only: NPC action ownership, three existing World request/response hooks, and immutable session receipt metadata. It does not change shared messages, Host behavior, movement speed, or the production path opt-in. Travel-client work is not part of these inputs.

## Original source and reconstructed policy

Source: [MoveToAction.cs at jian2Code 28a9d045](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/MoveToAction.cs), Git blob `9de527bc63b6ea2541f76405f606379c3adc196e`, exact fetched UTF-8 SHA-256 `be0d51b872618fcc94027bea73750183baa6a26982d6c4c3a8697560f54ccc3b`. `OnMoveFinished` returns when `allReached` is false; successful locatable/spawn-point actions invoke the target's `OnClick`. `IsStageReached` verifies target/map identity and its keep-distance margin. This supports successful-arrival-only interaction, not a claim that the rebuilt protocol or contact geometry is original. No staticobject282 click, FX, or unverified transfer callback is inferred from it.

The original client starts navigation locally and sends its movement operation afterwards. Our previously published local prediction/correction layer remains opt-in. This slice adapts the existing rebuilt NPC action to that layer. The original source does not define the NEW server sequence bridge below.

## Causal service mapping

A path input number is not a legacy movement service sequence. The old controller looked for a pending legacy Move after sending a click, so path-owned clicks walked but lost their arrival action.

1. Capture the current session object, complete binding, input number, character/generation/map/UI lifecycle, destination, pre-submit World sequence and service sequence.
2. Wait for that input's validated `PathAccepted` receipt, preserving route ID/generation, destination and authority revision.
3. Issue a fresh existing `WorldRequest` GUID after acceptance. A previously pending query, broadcast World, wrong GUID or previous target's query cannot establish service ownership.
4. Adopt the actual World `LastSequence` only after strict World validation and matching current input/route, post-submit World sequence, accepted revision floor, saved state, map/character/session and destination. No `+1` or equality-to-input guess is used.
5. Open only after a saved stopped cursor belongs to that input, the saved World agrees on actual service sequence/revision/position, and its current NPC contact is valid. The ordinary State→Open flow still checks the server's rules. No quest acceptance/completion, purchase, or travel choice is selected automatically.

A failed confirmation cancels its action. Five seconds is the timeout of one outstanding confirmation query, not a total path duration; inadmissible replies may lead to a new query, throttled to the existing 500 ms World cadence. Changed target/input/route/identity, cancellation, rejection, newer service command, ordinary resync or fatal recovery cannot resurrect an older action. Physical-connection fatal recovery and the published ordinary pose hold remain intact.

## Test scope

See `evidence/RESULT.json` for final counts and exact DLL/input hashes. Raw logs distinguish real Main/TCP and explicitly injected controller boundaries.

- Red: on the unmodified 29ae production client, real Main sends a path Intent but fails `path_click_retains_auto_talk_intent`.
- Live green: a fresh ordinary level-one male character, actual Main `_Process` as sole incoming owner, normal controller calls and the published Host bytes with test-only path opt-in. A prior legacy Move/Stop deliberately makes service numbers differ from path input numbers. It checks pending-target deduplication, replacement before arrival, Stop/late replies, and every advertised NPC capability.
- The Host advertises 17 visible NPCs. It determines which are implemented. Available menus are visited by actual movement; unavailable interactions stay disabled. Actual task offers and accept/finish rejection codes are recorded without modifying player state to force eligibility.
- The first green attempt opened all 14 implemented menus but failed a test-only assumption that all 17 visible NPCs were implemented. Its log is retained. Production code did not change to satisfy that assumption.
- Boundary tests use labeled controller/session injection plus a real outgoing loopback. They cover stale/empty/wrong query IDs, accepted revision, wrong endpoint, actual service 99 versus input 1, noncurrent ACK, rejection, Stop replay, cancellation, recovery and identity changes. They are not claimed as live Host adversarial ingress tests.
- Headless engine testing covers controller behavior, not pointer interaction or visual acceptance. Travel/map activation and normal gameplay activation remain separate gates. Path remains disabled by default.

## Reproduction

Use .NET 8, Godot 4.6.3 mono, and the original maps archive. Build `client/Jianxia2.Client.csproj` with default analyzers, `-m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false`, and sufficient compiler memory (the evidence run used MSBuild 128 MiB and Csc 2 GiB). Build `tests/PathNpcApproachHost/PathNpcApproachHost.csproj`.

Run the client scenes `res://QA/NpcPathOwnershipProbe.tscn` and `res://QA/NpcApproachProbe.tscn` headless. For live testing, choose an empty output directory and unused TCP port, start `Jianxia2.BusinessHost.Tests.dll <repo-root> <maps_s.pak> <output-directory> <port>`, wait for its `ready` file, then run `res://QA/PathNpcApproachLiveProbe.tscn` with `PATH_NPC_OUTPUT=<output-directory>` and Godot user arguments `--business-port <port>`. The test signals Host completion through `stop`. Do not reuse a completed output directory or publish its private save directory. This separate test Host adds no production network fault hook.

Regression scenes and projects remain the previously published PathMovementClient, PathMovementTcpProbe, MovementTcpCadenceProbe, PathResyncPoseProbe/PathResyncHost and PathMainColdProbe/PathMainColdHost. Their new logs use this slice's actual DLLs; old test evidence is not counted as a new pass.
