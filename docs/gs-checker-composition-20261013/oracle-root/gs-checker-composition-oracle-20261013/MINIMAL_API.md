# Minimal compatible API and assembly ownership

This is a proposed interface contract, not compiled or implemented production.

Namespace: Jianxia2.Server.GS.CheckerComposition
Class: public sealed Recovered_CheckerComposition

Constructor arguments:
- New_CheckerRelationBinding checker
- IRecovered_CheckerRawMemory memory
- Recovered_RecordStore records
- Recovered_RelationState relation
- IExternal_CheckerRoutingBoundaries boundaries
- ReportCheckerExcessPending reportExcessPending
- INew_Slot7Observer? relationObserver = null

Properties: Memory<byte> CheckerBytes and the existing relation Binding may be exposed read-only as references, provided the documented serialized borrowing/lifetime rules remain explicit. Do not allocate authoritative mirrored fields.

Methods:
- CheckerTickOutcome Recovered_RunOnce()
- void Recovered_FullReset(ulong opaqueOwnerWord)
- void Recovered_ResetNotify0eCache()

Suggested private wiring:
1. Own Recovered_CheckerRoutingSource(memory,boundaries), Recovered_Slot0RawMemoryAdapter(memory), and a narrow raw slot7 route adapter implementing IExternal_BoundSlot7Route.
2. Own Recovered_CheckerDrain<Recovered_CheckerNpc> using routing.Recovered_ReadCheckerOwnerLink, routing.Recovered_ResolveCheckerNpc, private ExecuteSlot, routing.Recovered_Dispatch34FromChecker, reportExcessPending.
3. RunOnce calls drain.Recovered_RunOnce(checker.CheckerBytes.Span).
4. ExecuteSlot receives borrowed span from the drain. Switch:
   -0 Recovered_Slot0AttributeCaller.Recovered_Run(span,npc.Address,slot0Adapter)
   -1..6 Recovered_InplaceAttributeCallers.Recovered_RunSlotN(span,npc.Address,memory)
   -7 Recovered_BoundSlot7RelationCaller.CheckSlot7(checker,records,relation,slot7RawRoute,relationObserver)
   -8 empty, source5317c6
   -9 routing.Recovered_RunSlot9(span,npc)
5. FullReset and Notify0e call the exact existing reset methods on the same checker memory.

The API must NOT accept ExecuteSlot callbacks, precomputed getters, externally resolved NPC/player, supplied relation values or packet generators. External raw read storage, actual final send/AOI and diagnostic sink are boundaries. Actual source algorithms are internal fixed dependencies.

## Assembly ownership, not just namespace spelling

Minimum dependency graph in topological order:

1. GsFoundation.AttributePackets: Recovered_RawAttributePair, real Recovered_S2C34Encoder, LATEST byte-count-overloaded Recovered_ThreePairAttributeHelper.
2. GsFoundation.ScalarPairAttributeHelpers: LATEST byte-count-overloaded Recovered_ScalarPairAttributeHelpers; references AttributePackets.
3. GsFoundation.IndexedAttributeHelpers: existing independent byte-view/default helper type.
4. GsFoundation.CheckerDrain: existing Recovered_CheckerDrain and its types/delegates.
5. GsFoundation.Slot0AttributeCaller: existing slot0 and its own legacy IRecovered_Slot0Memory port; references Indexed.
6. GsFoundation.Slot9AttributeCaller: existing slot9 and its existing external port; references Indexed.
7. GsFoundation.InplaceAttributeCallers: Recovered_InplaceAttributeCallers AND the ONLY IRecovered_CheckerRawMemory declaration; references AttributePackets and Scalar.
8. GsFoundation.RelationVectorBinding: New_RelationArena, New_CheckerRelationBinding, IExternal_BoundSlot7Route, BoundSlot7RelationCaller AND source-linked old Slot7RelationCaller/types AND source-linked CacheReset type.
9. GsFoundation.CheckerRouting: actual source routing/NPC/boundaries/slot0 bridge; references AttributePackets, CheckerDrain, Inplace, Slot0, Slot9.
10. GsFoundation.CheckerComposition: only new composition/route glue; references the appropriate above assemblies.

DO NOT also reference GsFoundation.Slot7RelationCaller.dll or GsFoundation.CacheReset.dll from the new composition/harness when using RelationVectorBinding, because Binding already owns those namespace/type definitions through Compile source links. A namespace-qualified type from two assemblies is NOT the same assembly-qualified identity. No duplicate copies of IRecovered_CheckerRawMemory outside Inplace.

TypeOwner assertions should check Type.Assembly.GetName().Name in the final actual build for:
- IRecovered_CheckerRawMemory -> GsFoundation.InplaceAttributeCallers
- Recovered_RecordStore / Recovered_RelationState / Recovered_Slot7RelationCaller / INew_Slot7Observer -> GsFoundation.RelationVectorBinding
- Recovered_CheckerDataReset -> GsFoundation.RelationVectorBinding
- Recovered_ThreePairAttributeHelper -> GsFoundation.AttributePackets

ProjectReference dependencies are authoritative; do not automatically reference every earlier produced assembly. In particular, compile-only legacy reset regression may use a separate legacy build, but must not leak both type owners into composition.

## Source overlay precedence

SOURCE_IDENTITY.json lists exact physical sources and SHA256. Start from existing foundation dependencies; apply the byte-count helper pair LAST over any older AttributePackets/Scalar payload; then preserve Inplace and Binding exact sources; finally use the reviewed Routing source. After staging, verify every hash and that no older helper source overwrote the overloads. Avoid implicit path resolution to a stale checkout.

At this freeze these are local verified candidates/payloads. They are not asserted to be in Git main. A later publisher must verify remote commit and payload independently; this contract supplies no publication claim or permission.
