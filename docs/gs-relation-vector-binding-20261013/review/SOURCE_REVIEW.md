# Independent relation-vector binding source review

Status at first review: source-path normal-domain review passes; actual compilation, fixture execution, semantic mutants and final identities remain pending. No SDK used by reviewer.

## Freeze and independence

ORACLE_FREEZE.json commits a source-first independent model and 234 cases / 458 operations before new production was read. The model includes 219 source-derived original cases (401 slot epochs), plus 15 persistent binding/reset/shared-state scenarios. Inputs contain real record fields and name indexes, never expected relation values. Existing source-only frozen oracle cross-checks all original epoch traces/packets/cache results/override erasures. Slot7 asm+ELF byte verification and reset source-range bytes were rerun separately.

## Production inspected

- New_RelationVectorBinding.cs: a single byte[] per canonical arena, only constructor copy; immutable begin/capacity; stable 132B Memory slices. No list rebuilding, no cache snapshot/copyback and no Clear. Binding borrows exact 448B Memory and reads raw header +150/+158/+160 and owner +1a0. Full reset is not reimplemented here; existing raw reset naturally makes active range empty. EntryAt permits inactive capacity access deliberately for explicit upstream/test state ownership, while caller traversal uses finish.
- Recovered_BoundSlot7RelationCaller.cs: three gates in source logical order; begin after gates; finish reread on each iteration; signed cache eligibility; real old exact-name lookup twice even left miss; real evaluator with shared mutable override state; normalization only for raw zero; compare then canonical cache commit; immediate 13B construction; sender/owner/link reread; ignored normal sender return; advance only after normal send. No pending or slot writes.
- The reused old caller and raw reset are source-linked; their hashes match prior manifests. The old List API is unchanged. Packet fields are constructed inline to keep cache/hash/read/send interleaving, while lookup/evaluator/hash are exactly the original recovered shared implementation.

## Representation and safety boundaries

All tokens are unsigned labels, not native or GC addresses. NEW validation checks generation nonzero, exact 448B length, capacity multiple132, nonempty begin nonzero, no token arithmetic wrap, begin/capacity identity, active-prefix bounds/alignment and entry token alignment/range. These guards are not original source safety behavior. Constructor validates when creating a NEW binding; original caller gates precede validation of an already-bound header. Source normal empty begin=finish=capacity=0 is supported.

Arena.Generation and CheckerGeneration are independent creator-supplied identity labels; they do not have to match and do not form a lifetime registry. External backing reuse/reissue cannot be detected automatically; no claim of universal stale-binding/use-after-reuse prevention is warranted. The caller's stated domain excludes concurrent/reentrant mutation, foreign aliases, malformed backing and abnormal external returns. Mutable views exist for authorized caller-owned fixture/upstream state changes between invocations. Logical equivalent results/read boundaries do not claim exact original CPU loads, map node topology, stack allocator or JIT store sequences. Additional header validation reads capacity although source slot7 does not need it.

## Evidence required before final PASS

1. Actual JSON must independently match frozen expectations including all inactive arena bytes and immediate send snapshots.
2. Old List API all fixtures, evaluator/hash/key vectors and reset regression must actually run on the final assembly/source identity.
3. Actual bound sender and old drain+encoder composition must show 0x88 while slot=7,count=5, then 0x34 at slot=8,count=5, then count-only clear. Stub events cannot substitute.
4. Mutants must compile successfully and fail for semantic target reasons, not a missing fixture, wrong path, stale symlink or build error. A final restored rerun is mandatory.
5. Fixture fail-closed tests must resolve the file the executable really opens; altering an unconsumed source-side symlink is not evidence.

No Host/NEW protocol integration, actual GS execution/emulation, Git or Library activity is part of this review.
