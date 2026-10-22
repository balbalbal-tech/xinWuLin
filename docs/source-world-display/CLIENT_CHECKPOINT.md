# Source NPC client checkpoint

This small checkpoint preserves 11 client production files and the original two-file networking test project from source package v2. All 13 files retain their measured bytes. It depends on server checkpoint `bcbdc4c84ab1f262e07f5d823cc4302f752a4a0f`; it is not a main-branch rollout or a new server/protocol definition.

- Package SHA256: `53d271a0fe32bb7c4b928af4a7cfba22e00bc06b545eb15e9eec97f97efc8e0f`.
- Exact 13-file source inventory SHA256: `c82a2ed2b2fc1f77651d3cfae135c222c1f3600f2d61f988751356dd3aa2a929`.
- Existing shared wire source SHA256: `21a751c9aad8cf2fcadbfd1016cdbe36515b6fd5fec21af1bb9e60a6ba414790`.

## Behavior and boundaries

The isolated, default-off `NEW-GS105-source-display-v1` client path consumes the server's committed actual roster through the real connection/facade, source roster, ordinary projection and actor adapter. Its visible label is “原GS地图展示验证，战斗未启用”. It does not authorize attacks, skills, AI, loot or respawn and does not replace ordinary gameplay or the legacy fixed-24-object rules.

A local public contract identifies source templates and exact visual descriptors, not authorized runtime UIDs. Admission requires accepted source authentication, the current map owner, complete ordered begin/chunk/commit controls and the complete roster digest. Partial, oversized, malformed, duplicate, stale or mismatching input fails closed. Source-mode AuthResult uses strict raw JSON decoding before identity comparison. Leaving, logout, map retirement and disconnect revoke ownership; async actor work rechecks binding/creation identity before publication and disposes cancelled candidates.

The source loader proves the exact original glTF/bin/PNG bytes actually consumed, including cache hits. It does not silently substitute the legacy bandit model. This commit adds no art, PAK/ELF, terrain data or resource payload. The source-facing convention is an explicit NEW mapping for the supported native direction, not proof of every original direction or original terrain behavior.

Old native opcode 82 carries no epoch/generation. A byte-identical delayed message after a new current commit cannot independently reveal its old provenance. The implementation depends on the server's ordered map/roster/publication fence; it does not claim an unsupported wire guarantee.

## What was actually verified

1. The frozen Program source passed 290 protocol/projection assertions using an executed sparse source-linked networking harness with zero build warnings/errors. It used a controlled loopback TCP peer, plus the original run's separately generated server public contract and private raw AuthResult. This is not a whole real-host/client session proof.
2. A separate review reported 63 checks against the frozen client code. Earlier package notes mention 50 probes; those are an earlier review stage, not an additional current total.
3. Two separate full Client integrations containing these unchanged production files built with zero warnings/errors and passed DLL/PDB source-identity checks. They also included distinct QA scenes and verified resource staging outside these 13 files. This source-only checkpoint does not include those scenes, binaries, resource copies or their full runtime environment.
4. Separate native run2 reported 104 assertions and zero engine ERROR lines. Visual framing/cropped-feet validation was still being corrected. This does not certify complete visual acceptance, an entire live map, mouse-driven GUI interaction or an exported EXE. Later QA-v3 source/build attempts are outside this checkpoint.

Historical failures and corrections remain in their original evidence: a test syntax error, console-thread-affinity misuse, wrong leave message shape, wrong empty-string expectation, and a real malformed-number decode escape corrected before this frozen v2. No old failure or uncompiled QA version is relabeled as this checkpoint's pass.

## Reproduction scope

The repository-relative `tests/SourceWorldClient/SourceWorldClient.csproj` is preserved exactly as authored, including its three ProjectReferences. The measured 290 run used a separate sparse harness, **not a newly verified execution of this default project layout**. This release preparation made no code/project change and ran no additional full build. A caller using the default project must build its referenced dependencies and record that new run rather than reuse the old result.

Intended default-layout invocation from a matching complete source checkout:

```sh
dotnet run --project tests/SourceWorldClient/SourceWorldClient.csproj -- /absolute/path/to/checkout
```

The first argument supplies the two existing source visual JSON configurations. This basic mode omits five optional assertions from the original 290 run. A separately generated matching server public contract adds four checks; an isolated private real AuthResult adds one. Do not call the one-argument command a reproduced 290 result. No optional private input or captured session payload is distributed here.

The literal `test-only` and `controlled-loopback-not-real-login` strings are deliberately public synthetic fixture values for the in-process loopback peer, never real account credentials. The test listener binds loopback. Actual account files, tokens, authentication replies, saves, logs containing private values and deployment directories are excluded. Generate fresh isolated inputs when running the optional integration checks, and do not commit them.

The new explanation in this file is post-validation documentation only. It does not change the 13 validated source files or extend their claimed acceptance scope. No old-save compatibility is promised.
