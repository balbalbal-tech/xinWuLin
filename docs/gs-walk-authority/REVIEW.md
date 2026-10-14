# Finite walk authority independent static review

Review date: 2026-10-14. Outcome: **no blocking defect found in the inspected managed public path; conditional on independent build/runtime validation**. This is a read-only code/source review, not a test pass. No SDK, Git, original GS execution or emulation was used. Implementation and tests are concurrently owned; the hashes below bound this review. Final delta review includes the added stale-observation tests, structured primary Apply output, and corrected native-reachability wording.

## Findings

1. **Atomic Apply:** `FiniteWalkAuthority.ApplyCore` checks retained provenance, complete current state and FIFO, then calls `WalkEffectValidation.TryValidate` before any commit. The validator simulates all typed effects on scratch records/planes; checks closed field/type/PC/order, each before value, selected speed, normalization, occupancy saturation/skip, status/count, terminal root/cache/all planes; and preallocates intermediate records. Root/world revision exhaustion is checked before commit. The gated loop only assigns prepared records, bounded occupancy bytes and cache. `WalkState.ApplyPreparedRootEffects` preserves non-step fields and the current Attributes object; every prepared record is derived from that current root, so its narrow guard cannot ordinarily fail midway. World byte bounds follow from the strict 16x32 mode0 validator. There is no rollback/replay of live occupancy.
2. **Provenance/immutability:** sealed internally constructed ticket; private owner identity and exact pending ticket/plan/visit/capture references; separate exact boundary root/world checks. Public record-with copies do not replace pending evidence. World arrays copy in/out; seed and root snapshots do not leak ordinary mutable Attributes. Pure planner expected/final/trace Attributes are defensively copied, including caller-created snapshots. The pure planner's record-equality boundary check alone is not authentication, but cannot issue an authority ticket and is supplemented by exact owner checks.
3. **ABA/serialization:** root dispatch and Apply use the FIFO's same gate; all FIFO reads and mutators lock it. Successful store/pop and every explicit reset advance a nonwrapping version, including empty reset. Failed full/empty operations do not. Root revision invalidates previous visits conservatively; world revision and all metadata/planes are compared. Root/world/supplemental state has no ordinary external mutation seam. Reflection/unsafe mutation is expressly outside security guarantees. A fresh preparation supersedes older tickets even on unsupported return; successful Apply consumes only its own ticket, without inventing frame-number deduplication.
4. **Source effects:** context/direction precede X/Y offsets, old occupancy removal, X/Y normalization/projections, new occupancy and trigger cache, then final flags. Only occupancy Write accesses become byte effects. Base projections are explicitly managed bookkeeping. Supported near return0 retains the successful substep prefix and applies stop without invoking idle. A later unsupported branch returns no ticket/effects and preserves only the dispatch prefix; this is documented managed discard, not claimed native rollback. Reserved StoppedSourceFailure is rejected by validation.
5. **Fresh command path:** owned resolver actually invokes frozen Quantize/components and MovementProbe with component x10 on the same captured world, under its private dispatch lease. It does not run the step planner or mutate occupancy. Request is captured after pop/reset/mode/EFC prefix; dispatcher binds response by exact request and unchanged root/FIFO. Action installation and pre-step notification occur afterward; step planning captures a new exact final boundary. Null resolver stays unsupported. Unknown/nonzero/nonlocal probes stop before resolver-derived writes. Near path records unconditional same-value direction store. Numeric source return is deliberately not used as an establishment success boolean.

## Nonblocking verification gaps / cautions

- Reviewed authority test source contains 27 named cases, with actual existing Breathe acceptance, same-WalkState position and owned-world post-Apply assertions, ABA, replay, source prefix, exhaustion, invalid effects, serialization and defensive-copy checks. **These cases were not executed by this reviewer.** Independent validation must supply real counts and baseline results.
- Suggested stale-observation coverage is now present in `tests/GsWalkAuthority/Program.cs`, `StaleObservations`: modes7/8 modify private world revision/origin metadata and expect StaleWorld; modes9/10 replace private root-seed pool/context identity and expect StaleRoot. All use the existing unchanged-state fingerprint assertion after refusal. This closes the identified test-source gap; execution remains independently gated. Private immutable ownership already prevents ordinary API changes to these values.
- The corrected `docs/gs-walk-authority/WALK_AUTHORITY_CONTRACT.md` explicitly assigns recovered NPC frame-stamp enforcement to upstream traversal and states repeated lower-boundary tests do not prove native reachability. This resolves the wording concern without changing code.
- Primary fixture now emits structured PRIMARY_ACTUAL_APPLY diagnostics from the actual pre/post owner snapshots. This is useful execution evidence when run; the output statement alone is not a test result.
- Most authoritative movement fixtures run east/+X. Negative/Y/diagonal normalization can receive more owner-level regression coverage; source math/planner baseline coverage is a separate gate, not established here.
- Commit methods contain narrow guards; the no-recoverable-failure claim relies on validated records and exclusive gate, not exception rollback. Catastrophic failures and hostile reflection are excluded.
- Public custom standalone resolver responses are caller attestations; the actual terrain-backed proof comes from the private owned resolver, not synthetic numeric-return seam tests.
- The owner lease checks presence/single use and current prefix under the gate rather than exposing a cryptographically authenticated native token. Neither seed strings nor AcceptedCoreFrame plus caller boundary attestation prove a live original-process traversal.

## Static source evidence inspected

- Dispatch contract section 5 and `asm/5b63e0.asm` at 5b698e→5b699f: establishment calls resolver with10, then unconditionally stores output direction without branching on return.
- Step `asm/5e9ea4.asm` at 5e9f00 and 5e9f98→5e9fa8: near context reset versus direct-clear Word14 reset / return1.
- Step `asm/5ffd94.asm` at 5ffe9d→5ffeb6 and 5fff3d/5fff56: direction stored before testing movement success, X then Y offset writes; continuation removes occupancy then normalizes and adds new occupancy.
- Step `asm/5bbd96.asm` at 5bbe04→5bbe21 and 5bbe6f→5bbed4: >32 finite speed31 selection, substep structure and source-return handling.

## Remaining boundaries

One managed root and one owned region; explicit synthetic/host observations. No admission, original native-memory bridge, full heartbeat, real mobile protocol, obstacle search, region transition, terrain-update API, multi-root world sharing, or idle regeneration. Full runtime acceptance remains the independent owner's responsibility.

## Reviewed project files and exact SHA256

Paths below are relative to the restored project root. These pins identify inspected content, not runtime test results. `REVIEWED_SHA256.json` contains the same project pins and separately identifies external static review inputs. The latter use logical corpus identifiers, not claims that those files exist at project-relative paths.

- `server/GS/WalkStep/FiniteWalkAuthority.cs`: `5e378a3dfb9c0ffbd5259947bd244d13e0665ec309f8453b65b52bd20f60ef3b`
- `server/GS/WalkStep/FiniteWalkStep.cs`: `5ffde905a0cd65714215682053cded9303103feb1fa20242c3ebe9fa75a39e55`
- `server/GS/WalkStep/OwnedSnapshotTerrain.cs`: `3c75805fd0fe0cbbe19792f4eff8c5a9aff95cab3edee37f21104abb7aaf96b7`
- `server/GS/WalkStep/OwnedWalkEstablishmentResolver.cs`: `a3648f8a88fced0b1aaf63cae7eff8d16b5e9abb64ac3ba685e0d8d56d3ad2d3`
- `server/GS/WalkStep/OwnedWalkWorld.cs`: `c2cea99ef66b01a0f3c58054553b8c7df8d4614024c788c330702983fa617727`
- `server/GS/WalkStep/WalkAuthorityContracts.cs`: `be70ad55e6b9a5a4114bfc7efcf8405c23a99985439494fa215da8dc6566652a`
- `server/GS/WalkStep/WalkStepContracts.cs`: `cc1ebc0a2ee2502c7d985797dc9c049696a469f99fc4f940a905d67cc1189e68`
- `server/GS/WalkStep/WalkStepEffects.cs`: `562facdb8fad44299d1ea16fe941d4497603092b5ad9cd5e89d5d43ecea073a3`
- `server/GS/ActorCommands/AssemblyInfo.cs`: `11ca9c93b1a2d16103893a5deb97eebbc8b27eb6f37ef07b4261a168c4e6e9d2`
- `server/GS/ActorCommands/Recovered_RawNpcCommandQueue.cs`: `540117bf5bd04d58820ec2b04f310feb429d9787dbf992626ffcc47c10f30813`
- `server/GS/WalkDispatch/AssemblyInfo.cs`: `83ae1c815d884afe3892da40bbdad14c512a3c87d5c7d737a533ef682e4c8501`
- `server/GS/WalkDispatch/WalkDispatcher.cs`: `497b53ba8a472bb538301c670d645e32beba7651c5d081ce9b8eba30b10cd959`
- `server/GS/WalkDispatch/WalkEstablishmentContracts.cs`: `27609f7f44e2bc31d7a04e6683238a80c4d1cd1e124c59f09c2a791ee766b51a`
- `server/GS/WalkDispatch/WalkState.cs`: `3ce82e4ed7635025e5703f2a358f8003354076a9a0825188b64c488b754863e8`
- `tests/GsWalkAuthority/Program.cs`: `de5bb53cb82f70460eae47acc76ff9ac85abb4de74ee33c524dcac5c712744c1`
- `tests/GsWalkAuthority/fixtures.json`: `db4915c41790c05530ac354fc1e60a45e2d5f0df72c3ed134d0937e946705a47`
- `tests/GsWalkAuthority/README.md`: `a79bb7f08c6f9f8e2b06a979c5aaf6d32245bf6c59045649d892dd5707628747`
- `docs/gs-walk-authority/WALK_AUTHORITY_CONTRACT.md`: `030e9d879b21e9d63f8147bfaae4a7fefd216b51a4f75a91d86599734e353c26`

### Static-source/design inputs (logical corpus identifiers)

- `walk-authority-apply-plan/PLAN.md`: `4e1c713c65ca55987e55fbced273221fa575eb1f4e4d5e0bcee2467f7797bf18`
- `walk-dispatch-contract/WALK_DISPATCH_CONTRACT.md`: `24089a6dd3f1de0ad604e4ec03ebbbf4ac6e050239a2ec4244f2e4bf60ae4497`
- `walk-step-contract/asm/5ffd94.asm`: `a0a6abed2072f78ece897dafcf9ff1e6033959b09cb00c22719a36c28612b92a`
- `walk-step-contract/asm/5e9ea4.asm`: `78fc48c64d3a26889f7be187e9b8383502177841289ca409466b666a8f6fe5fb`
- `walk-step-contract/asm/5bbd96.asm`: `25a8b1fd2d96face7dd4e8260747ce3215e35e7a4c7e15e7c7702efa372270bc`
- `walk-dispatch-contract/asm/5b63e0.asm`: `6df6d2e7bcfe5e733af9b634f503e24fc4500430f8b27187cc24caa0e180781b`
