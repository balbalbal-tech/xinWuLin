# Verification evidence

Final restored-source Debug and Release builds each pass 83 named tests, with zero compiler warnings/errors. `logs/run-Debug.log` and `logs/run-Release.log` enumerate every case. These are isolated managed tests, not original-GS executions or proof of unrecovered provider internals.

Coverage includes:

- Empty list still queries First and entry flags. Entry flag 10 short-circuits flag 40. Exact 29/30, positive maximum, signed-negative and wrapping low32 differences are tested; +1c is never sampled by this consumer.
- Captured initial empty/head values survive later flags callbacks. Timeout captures a diagnostic tag, reads flag 40 then 10, and preserves printf argument order. A diagnostic callback can change the fresh dispatch tag.
- Every tag's exact reached read/call ordering and its state outcome are checked. Dequeue precedes index/NPC reads. The save wrapper remains reused; dequeue node and re-resolved Player +5fa0 may differ or coincide.
- Both distinct wrappers use PLAYER pool lookup, preserve signed Player indexes without invented range checks, reject null/already-linked results normally, and freshly select their separate global queues after resolution. Null NPC skips index/helper/effects. Successful effects retain the saved NPC and original Player identities.
- Callback insertion, removal, reorder, same-node reinsertion, source-global replacement, live index/tag/counter changes, and effect-set flag 10 are covered. The entry gate is not rerun mid-loop. The post-branch First result is captured before timestamp callbacks; fresh raw sampling follows First.
- Unknown tags -1, 4, minimum and maximum signed values raise the explicitly NEW unsupported exception before consumption or timestamp. A completed prefix is retained. Native early gating still precedes this managed rejection.
- Explicit NEW budgets cover zero, negative input, exact exhaustion on an empty queue, repeated reinsertion and partial-prefix retention.
- Reached failures cover initial binding, timeout diagnostic, Player index, NPC index/pool/lookup, PLAYER pool/lookup, whole-function removal, each ordered side effect, fresh First binding, raw read, and timestamp write. Missing payload/resolved-node mappings and list-capacity failures are also covered.
- Local resolver identity replacement is a NEW binding error. The First-failure test injects binding failure before the unchanged primitive; it does not assert that valid managed First can throw.

Fourteen one-at-a-time production mutations each compile successfully, then fail the required semantic test:

1. Unsigned rather than signed entry gate.
2. Strict less-than at 29 instead of less-than-or-equal.
3. Eager flag evaluation instead of short circuit.
4. Tag 3 routed into tag 1's global queue.
5. NPC pool incorrectly used for PLAYER lookup.
6. Tag 0 unlink omitted.
7. Raw-counter read moved before fresh First.
8. Saved Next substituted for fresh First.
9. Flag gate rechecked per iteration.
10. Saved NPC replaced by a second lookup.
11. NPC/Player side-effect order reversed.
12. Unknown tag unlinked before refusal.
13. Budget permits one extra iteration.
14. List-identity replacement accepted.

`logs/negatives.json` records each mutated SHA256, build exit 0, failing run exit 1, required failure and all observed failures. The source is restored in a finally block, verified against its original hash, and rebuilt in both configurations afterward. Source files are sealed before final builds and compared afterward.

`PDB_CLOSURE.json` audits eight actual DLL/PDB pairs, including the reused dependency assemblies in each configuration. It verifies PE CodeView binding, embedded PDB SHA256 and every portable-PDB source-document SHA256. All named documents, including generated build sources, remain in the candidate. `BUILD_INPUTS.json` seals the nine non-generated source/config/project inputs; `FIXED_MAIN_DEPENDENCIES.json` compares four byte-identical dependencies with fixed-main Git blobs. `ARTIFACTS.json` gives retained binary/runtime identities, while `OVERLAY_MANIFEST.json` at candidate root is the exact source/evidence overlay.

The SDK is used serially with MSBuild node reuse and shared compilation disabled. No external NuGet package is used. Shutdown logs are retained. Static ELF/source verification checks six files, 1,540 instruction bytes and 41 call sites without executing original GS code.
