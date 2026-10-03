using Jianxia2.Server.GS.Actors;

int checks = 0;
void Check(bool condition, string name)
{
    checks++;
    if (!condition) throw new InvalidOperationException(name);
}
void Disposed(Action action)
{
    try { action(); } catch (ObjectDisposedException) { checks++; return; }
    throw new InvalidOperationException("Expected disposed borrowed-root guard");
}

// This test uses only public, concrete module APIs. One caller serializes the pool,
// borrowed root operations and final owner disposal. It does not create a world.
var pool = new New_OwnedNpcBlockPool(10, 5);
try
{
    Check(pool.New_ReserveLocalIndex().Status == New_OwnedNpcLocalIndexStatus.NeedsOwnedBlockMaterialization,
        "No synthetic object from an unmaterialized block");
    Check(pool.ReadAccounting().ReservedLocalIndices == 0, "Unavailable storage consumes no index");
    var made = pool.New_MaterializeBlockAt4bc7c8(0);
    Check(made.Status == New_NpcBlockMaterializationStatus.PublishedActualRoots, "Actual block published");
    Check(made.SourceElementCount == 4 && made.PublishedSlots == 4, "Reserved zero is not constructed");
    Check(!made.SourceIndexSetupPerformed && !made.IdentityAssigned && !made.ActorActivated && !made.WorldRegistered,
        "Materialization does not imply later admission");
    var reservation = pool.New_ReserveLocalIndex();
    var root = reservation.BorrowedActualRoot ?? throw new InvalidOperationException("Missing actual root");
    Check(reservation.Status == New_OwnedNpcLocalIndexStatus.ReservedLocalIndex && reservation.Handle.RawIndex == 1,
        "First real local reservation");
    Check(ReferenceEquals(root, pool.New_InspectRawStorageIndex(1).BorrowedActualRoot), "Same registered root");
    Check(root.CurrentIndexAt0c == 0 && root.CurrentIdentityAt08 == 0, "No source assignment from reservation");
    var facts = root.CopyInitializationFacts();
    var backing = root.CopyCurrentIndexBacking();

    var beforeIndex = root.Recovered_EnterHeartbeatAt5aa094(1);
    Check(beforeIndex.Outcome == Recovered_HeldNpcHeartbeatOutcome.NonPositiveIndexReturned &&
        beforeIndex.ReachedSourceReturn && beforeIndex.StampWritten, "Fresh inactive root reaches proved return");
    root.Recovered_SetupIndexAt5ae3ee(reservation.Handle.RawIndex);
    Check(root.CurrentIndexAt0c == 1 && root.ReadKnownDword(0x108) == 1 && root.ReadKnownDword(0x14d8) == 1,
        "Source index writes on held root");
    Check(ReferenceEquals(root.CurrentOwnerAt118, root), "Actual self owner");
    Check(root.CurrentIdentityAt08 == 0, "Source identity still unassigned");
    var sameFrame = root.Recovered_EnterHeartbeatAt5aa094(1);
    Check(sameFrame.Outcome == Recovered_HeldNpcHeartbeatOutcome.SameFrameReturned && !sameFrame.StampWritten,
        "Index change does not reset the source frame gate");
    var pending = root.Recovered_EnterHeartbeatAt5aa094(2);
    Check(pending.Outcome == Recovered_HeldNpcHeartbeatOutcome.UnsupportedPositiveIndexBody &&
        pending.BoundaryPc == 0x5aa8be && pending.StampWritten && !pending.ReachedSourceReturn,
        "Positive index stops before the unimplemented body after its actual stamp write");
    Check(root.CurrentFrameStampAt18e8 == 2, "Pending body retains source prefix effect");
    Check(root.Recovered_EnterHeartbeatAt5aa094(2).Outcome == Recovered_HeldNpcHeartbeatOutcome.SameFrameReturned,
        "A second entry returns without retroactively completing the previous pending body");
    Check(facts.SequenceEqual(root.CopyInitializationFacts()), "Constructor history unchanged");
    Check(backing.SequenceEqual(root.CopyCurrentIndexBacking()), "Owned index backing unchanged");
    Check(root.CopyLastIndexSetupTrace().Length == 10 && root.CopyLastHeartbeatEntryTrace().Length <= 14,
        "Separate bounded traces");
    Check(pool.New_ReleaseLocalIndexOnly(reservation.Handle), "Release local index only");
    Check(root.CurrentIndexAt0c == 1 && root.CurrentFrameStampAt18e8 == 2, "No hidden actor reset on local release");
    var again = pool.New_ReserveLocalIndex();
    Check(again.Handle.RawIndex == 1 && ReferenceEquals(again.BorrowedActualRoot, root), "Reuse actual storage");
    Check(!pool.New_IsCurrentLocalHandle(reservation.Handle) && pool.New_IsCurrentLocalHandle(again.Handle),
        "NEW generation is distinct from source identity");
    var receipt = pool.New_DisposeOwnedRoots();
    Check(receipt.ReleasedActualRoots == 4 && receipt.UnlinkedRoots == 4 && receipt.PreviouslyReleasedRoots == 0 &&
        receipt.ChildLiveBytesAfter == 0 && !receipt.OwnershipViolationObserved, "Actual owner disposal of all roots");
    Disposed(() => { _ = root.CurrentIndexAt0c; });
    Console.WriteLine($"PASS: {checks} public-API integration checks; actual block/reservation/index/heartbeat prefix/reuse/disposal; no world, identity allocation, AI body or original GS execution");
}
catch
{
    // Only an unexpected test failure reaches this best-effort local cleanup.
    try { pool.New_DisposeOwnedRoots(); } catch (ObjectDisposedException) { }
    throw;
}
