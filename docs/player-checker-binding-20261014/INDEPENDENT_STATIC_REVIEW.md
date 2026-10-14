# Player checker binding: independent static/API review

Snapshot: player-attribute-mutation-candidate/review-snapshot-v1 MANIFEST6cf78f1c8ad46f541eeea8c3c9900dd2274a97b4b51abf6933f283d321b2440d. Scope: read-only source/API/ELF review. No SDK, old GS execution/loading/emulation, Host changes, or Git/Library action.

## Current result

PASS_STATIC_API after the documented dependency correction. Production source/API semantics pass the bounded static inspection, and the missing explicit Compile inputs have now been supplied and independently verified. This is not final candidate/runtime PASS.

All18 frozen snapshot entries match; all50 inventoried dependency originals and local copies match. Independently regenerated all11 claimed disassembly windows from original ELF and compared every decoded byte to PT_LOAD-backed source. Total4168B and declared machine hashes match. Additional frozen review-evidence-v1 MANIFEST081c94c538632a9b4baf5dde6fbbd477cb39c4e1534ec75fccde9bc379666332 has25 verified entries and supplies the four ASM files omitted from the small source snapshot. Original binary SHA ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf verified independently.

## Source/API findings

- New binding owns no invented Player or checker initialization. It borrows exactly448bytes and initially remains unqualified, even if the owner word already equals the supplied Player. Constructor binds the unchanged composition/relation arena and does not execute reset.
- ApplyReachedOwnerResetAt4dafa4 correctly names the source call with C=P+5cf0, owner=P. It invokes the existing DATA-reset subset on identical storage, so owner/slot/cache/count/active relation finish change together. It does not claim full enclosing Player initialization or constructor/native dispatch-table recovery. NEW one-shot/reset qualification is explicit.
- CallChecker52f74e admits only exact member address, bound owner and supplied reset event. The same persistent CheckerComposition runs real routing/drain/default slot code. No forced slot1, HP getter, immediate packet or scheduler is invented. LastNormalOutcome is documented as last normal return; it need not be cleared on a later exception.
- Canonical range[P+5cf0,P+5eb0) is served from that borrowed storage for8/16/32/64 reads and8/32/64 writes. Cross-range accesses fail. Outside reads/writes forward to the same supplied authoritative object, including explicit Write64 interface; no second shadow dictionary. Offset overflow, retirement, no active alias writes and no reentry are labeled NEW policy.
- Finally clears only the NEW running guard. It does not clear source pending state, slot, caches, external counter or sender failure. Caller-owned direct aliases and cross-binding uniqueness are still caller obligations, not enforced native lifetime claims.
- Complete66B setter4e7c5a writes P+92978 first, then reuses real4e3452 (including its two fresh P+178 reads and pool chain), and only nonnull result writes N+19d8. No normalization or equality coalescing. The194B wrapper4e7c9c separately normalizes task state, invokes task side effects and builds native34 field71; the new setter correctly does not claim that wrapper or loading event is implemented.
- Current Host report preserves the missing N+19d8 producer/value issue, missing live Player fields/registration/event state and missing actual Region Player opportunity. It does not use constructor facts as live state, inject unknown0, or label isolated checker composition as user-visible HP synchronization.

## Required closure correction

RelationVectorBinding/GsFoundation.RelationVectorBinding.csproj explicitly includes:
1. ../Slot7RelationCaller/Recovered_Slot7RelationCaller.cs
2. ../CacheReset/Recovered_CheckerDataReset.cs

Both were absent from candidate/source and DEPENDENCY_INPUTS50 when reviewed. ProjectReference-only closure collection misses explicit Compile items. The author was notified to copy and pin the original frozen bytes and add them to the verified input inventory before SDK validation. Existing original ownerHP source copies were readable and semantically consistent with the binding; this review does not silently treat those unlisted files as already in the candidate build.

## Tests/readiness

Frozen test source has29 named cases: borrowed-byte identity, reset qualification, address/owner gating, real slot8 tail bridge, negative-link exits, shared facade writes, failure prefixes, retirement/reentry, and setter trace/raw values/fresh resolution. They are synthetic isolated tests, not a real Host path. No SDK was run by this reviewer. Final dual-build/negative-control/PDB evidence is separate and must be reviewed when available. The current result is static/API approval with a concrete build-input correction, not end-to-end runtime certification.

## Closure correction verified

Author supplied the two exact original files and a new52-entry dependency inventory SHA2560cca77e7ba9b2a5754a7e23438b52c670a4a9878603a9e25421ee31fb8258445. This reviewer verified all52 source/copy hashes and all40 explicit Compile/ProjectReference targets across the current projects exist. VERIFIED_DEPENDENCIES_V2.json preserves that inventory. New production/test source remains the frozen18-entry snapshot unchanged. The prior missing-input finding is resolved; no remaining static/API blocker. The original v1 snapshot remains untouched, and final build/PDB evidence must bind to the corrected52-file inventory.

This final static report supersedes its preliminary text SHA256a8bdfca5928204f5215580b131eb2b4f33e7078391c5c81932c8380a076720e9 only for the dependency-closure status. No SDK or candidate write was performed by the reviewer.
