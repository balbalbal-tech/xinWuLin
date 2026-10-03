using Jianxia2.Server.GS.Actors;

int checks=0;
void Check(bool value,string description)
{checks++;if(!value)throw new InvalidOperationException(description);}
var initialized=Recovered_ColdNpcPool.Recovered_InitializeColdAt4baeaa(6,3);
Check(initialized.Status==New_NpcColdInitializationStatus.ReadyNormalColdPath,"Actual cold pool");
var pool=initialized.State??throw new InvalidOperationException("Missing held pool");
try
{
    var first=pool.Recovered_ReserveLocalIndexAt4d5f80();
    var root=first.BorrowedActualRoot??throw new InvalidOperationException("Missing actual NPC");
    Check(first.LocalHandle.RawIndex==1,"Source first local reservation");
    Check(ReferenceEquals(root,pool.Recovered_InspectRawStorageIndex(1).BorrowedActualRoot),"Same held instance");
    Check(!first.SourceIdentityAssigned&&root.CurrentIdentityAt08==0,"Pool does not assign identity");
    root.Recovered_SetupIndexAt5ae3ee(first.LocalHandle.RawIndex);
    var before=pool.ReadCurrentState();
    var history=root.CopyInitializationFacts();
    var childBacking=root.CopyCurrentIndexBacking();
    // An explicit raw helper argument, NOT a global seed observation or allocated identity.
    root.Recovered_StoreIdentityAt4d4878(0x89abcdefu);
    Check(root.CurrentIdentityAt08==0x89abcdefu&&root.ReadKnownDword(8)==0x89abcdefu,"Same authoritative identity bytes");
    Check(root.CurrentIndexAt0c==1&&root.ReadKnownDword(0x14d8)==1,"Identity does not alter index");
    Check(ReferenceEquals(root.CurrentOwnerAt118,root),"Self owner survives");
    Check(pool.ReadCurrentState()==before,"Identity write cannot advance pool bookkeeping");
    var heartbeat=root.Recovered_EnterHeartbeatAt5aa094(1);
    Check(heartbeat.Outcome==Recovered_HeldNpcHeartbeatOutcome.UnsupportedPositiveIndexBody&&heartbeat.StampWritten,
        "Actual heartbeat prefix still stops before unsupported body");
    Check(root.CurrentIdentityAt08==0x89abcdefu,"Heartbeat retains identity");
    Check(history.SequenceEqual(root.CopyInitializationFacts()),"Construction history immutable");
    Check(childBacking.SequenceEqual(root.CopyCurrentIndexBacking()),"Actual child storage unchanged");
    var second=pool.Recovered_ReserveLocalIndexAt4d5f80();
    var other=second.BorrowedActualRoot??throw new InvalidOperationException("Missing second root");
    Check(!ReferenceEquals(root,other)&&other.CurrentIdentityAt08==0,"Independent real roots");
    other.Recovered_StoreIdentityAt4d4878(0x89abcdefu);
    Check(other.CurrentIdentityAt08==root.CurrentIdentityAt08,"Scalar helper does not invent uniqueness/registry admission");
    Check(pool.Recovered_ReleaseLocalIndexAt4d5000(first.LocalHandle).ReleasedLocalIndex,"Local release succeeds");
    Check(root.CurrentIdentityAt08==0x89abcdefu,"Local release does not fabricate source cleanup");
    var again=pool.Recovered_ReserveLocalIndexAt4d5f80();
    Check(ReferenceEquals(again.BorrowedActualRoot,root),"Same storage reused");
    Check(!pool.New_IsCurrentLocalHandle(first.LocalHandle)&&pool.New_IsCurrentLocalHandle(again.LocalHandle),"Generation separates recycled handle");
    Check(root.CurrentIdentityAt08==0x89abcdefu,"Generation is not source identity");
    root.Recovered_StoreIdentityAt4d4878(0);
    Check(root.CurrentIdentityAt08==0&&root.CopyLastIdentityStoreObservation()?.SourceIdentityBits==0,
        "Explicit zero differs from absent operation");
    Check(other.CurrentIdentityAt08==0x89abcdefu,"Mutation remains per instance");
    var receipt=pool.New_DisposeOwnedRoots();
    Check(receipt.ReleasedActualRoots==2&&receipt.ChildLiveBytesAfter==0,"Owner releases real storage");
    try{root.Recovered_StoreIdentityAt4d4878(1);throw new InvalidOperationException("Expected disposed guard");}
    catch(ObjectDisposedException){checks++;}
    Check(root.CopyLastIdentityStoreObservation()?.SourceIdentityBits==0,"Disposed rejection preserves bounded history");
    Console.WriteLine($"PASS {checks} public-API checks: cold pool, same-root index/identity/heartbeat prefix, reuse and disposal; no counter allocation, registry, template or world admission");
}
catch
{
    try{pool.New_DisposeOwnedRoots();}catch(ObjectDisposedException){}
    throw;
}
