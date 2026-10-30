# Ordinary Guide 1206 same-root store integration

This candidate adds the already source-bound Career 2 Guide 1206 to the ordinary GenericRoot partition. It is an explicit reconstructed server rule, not recovered original GS completion code. The guide target comes from the new reviewed deployment; no caller-provided location, quest source hash, reward, or accepted-instance string is accepted as proof.

## Ownership and persistence

- `PrepareGenericGuideVisit` requires the current authenticated aggregate lease, current full snapshot, living character and attached actual map owner.
- The generic session implements `IGuideRootProofAuthority`. Its observation is built from the actual immutable root, including full aggregate hash, store revision, connection, map, epoch, world revision and three-dimensional position.
- Active-instance validation checks the exact accepted quest instance, source identity, target binding, prior source-bound prerequisite receipt, and absence of any earlier visit receipt.
- The opaque Store capability wraps the Core capability and exact full-root CAS. It is retired before confirmation, on ordinary root publication, on another generic preparation and on owner rebinding. Expiry and three-dimensional 1.5 contact remain enforced by the Core.
- A successful visit performs one existing complete aggregate publication: progress becomes Ready/1 and GuideVisits appends one receipt, while XP and rewards remain unchanged. Submission remains the source NPC capability path and awards the source 650 once.
- Cold recovery validates every generic transition against its directly preceding fully hash-validated root. A matching observation in an arbitrary older root is insufficient. The historical authority checks the previous root's actual active instance and prerequisite, not current convenience state.
- Outer schema 12 is retained because the new deployment identity pins the new five-task serialization. Existing roots are not migrated or patched. New deployment versus prior-root rejection is an explicit test, not an old-save compatibility promise.

## Files

Four production files: GenericRootTransactions.cs, new GenericGuideRootTransactions.cs, and capability retirement additions in FreshCombatQuestStore.cs and CombatTransactions.cs. No separate journal, no independent XP store, no startup flag change in this package.

## Verification scope

The prepared Store test runs the existing actual durable 1204/1205 sequence and cold recovery before adding 1206 prerequisite refusal, exact preceding-root proof, movement-invalidated capability, cancellation, duplicate visit rejection, zero-XP visit, cold Ready recovery, source650 single submission and cold Completed recovery. Contact/geometry/clock are explicit test fakes. It does not establish real NPC contact, navigation, TCP or Main behavior. Test execution results will be recorded separately after the bounded build finishes.
