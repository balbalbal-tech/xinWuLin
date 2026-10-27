using System.Collections.Immutable;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.NewQuest1201.Authority;

static class FilesystemScenarios
{
    private static void Assert(bool ok,string message="filesystem seam assertion failed") {if(!ok)throw new Exception(message);}
    public static void Run(PinnedPolicy policy,string fixturesRoot,Action<string,Action> test)
    {
        Directory.CreateDirectory(fixturesRoot);
        test("real_FS_fresh_accept_talk_submit_reopen_70_once",()=>
        {
            using var h=new RealHarness(policy,Path.Combine(fixturesRoot,"happy"));
            var genesis=h.Store.Read();Assert(genesis.Quest.Experience==0&&genesis.Quest.Phase==QuestPhase.NotAccepted);
            h.Accept();h.MoveVerifier();var beforePage=h.Store.ReadCommittedBytes();var page=h.Begin();
            Assert(beforePage.SequenceEqual(h.Store.ReadCommittedBytes())&&page.SourceText==policy.TalkDialogue[0]&&page.SourceTextSha256==QuestAuthority.TalkTextSha256);
            Assert(h.Ack(page).Status==AuthorityStatus.Committed);Assert(h.Store.Read().Quest.Phase==QuestPhase.Ready);
            var submit=h.Intent(QuestAction.Submit,"submit_once");var result=h.Service.ApplyIntent(h.Handle,submit);
            Assert(result.Status==AuthorityStatus.Committed&&result.Commit!.PersistenceAcknowledged&&result.Commit.Experience==70);
            var committed=h.Store.Read();Assert(committed.Inventory.Count==0&&committed.Name==genesis.Name&&committed.Quest.Receipts.Count(r=>r.ExperienceDelta==70)==1);
            h.Reopen();var recovered=h.Store.Read();Assert(recovered.Quest.CheckpointSha256==committed.Quest.CheckpointSha256&&recovered.Quest.Experience==70&&recovered.Quest.Phase==QuestPhase.Completed);
            var beforeRetry=h.Store.ReadCommittedBytes();var replay=h.Service.ApplyIntent(h.Handle,submit);
            Assert(replay.Status==AuthorityStatus.Rejected&&replay.Denial==AuthorityDenial.StaleJournal&&beforeRetry.SequenceEqual(h.Store.ReadCommittedBytes()));
            Assert(h.Service.AcknowledgeLastPage(h.Handle,h.AckIntent(page)).Status==AuthorityStatus.Rejected);
            h.Store.VerifyHistoryBytes();
        });
        test("real_FS_cross_session_cancel_world_invalidate_are_no_quest_mutation",()=>
        {
            using var h=new RealHarness(policy,Path.Combine(fixturesRoot,"rejects"));h.Accept();h.MoveVerifier();var page=h.Begin();
            var originalSession=h.Boundary.Session;h.Boundary.Session=originalSession with{SessionId="other_session"};var raw=h.Store.ReadCommittedBytes();
            var denied=h.Ack(page);Assert(denied.Status==AuthorityStatus.Rejected&&denied.Denial==AuthorityDenial.WrongSession&&raw.SequenceEqual(h.Store.ReadCommittedBytes()));
            h.Boundary.Session=originalSession;
            Assert(h.Service.CancelDelivery(h.Handle,new(){SchemaVersion=1,DeliveryId=page.DeliveryId}).Status==AuthorityStatus.Cancelled);
            Assert(h.Ack(page).Status==AuthorityStatus.Rejected&&raw.SequenceEqual(h.Store.ReadCommittedBytes()));
            var second=h.Begin();h.UpdateWorld(new(168,10,h.Boundary.Position.Revision+1,0,0,0),h.Store.Read().Inventory);
            h.Service.OnWorldInvalidated(originalSession.SessionId,originalSession.ConnectionGeneration);
            var afterMove=h.Store.ReadCommittedBytes();Assert(h.Ack(second).Status==AuthorityStatus.Rejected&&afterMove.SequenceEqual(h.Store.ReadCommittedBytes()));
            Assert(h.Store.Read().Quest.Phase==QuestPhase.Active&&h.Store.Read().Quest.Experience==0);
        });
        test("real_FS_after_commit_publish_fault_unknown_then_reopen_receipt_no_second70",()=>
        {
            using var h=new RealHarness(policy,Path.Combine(fixturesRoot,"commit-fault"));h.Accept();h.MoveVerifier();Assert(h.Ack(h.Begin()).Status==AuthorityStatus.Committed);
            h.Reopen(new ThrowOnce(QuestStoreFaultPoint.AfterCommitPublish));
            var submit=h.Intent(QuestAction.Submit,"submit_after_publish_fault");var result=h.Service.ApplyIntent(h.Handle,submit);
            Assert(result.Status==AuthorityStatus.CommitOutcomeUnknown&&result.Commit is null&&h.Store.IsFaulted);
            try{h.Store.Read();throw new Exception("faulted store exposed state");}catch(QuestStoreFaultedException){}
            h.Reopen();var recovered=h.Store.Read();Assert(recovered.Quest.Phase==QuestPhase.Completed&&recovered.Quest.Experience==70);
            Assert(recovered.Quest.Receipts.Count(r=>r.ExperienceDelta==70)==1&&recovered.Quest.Receipts[^1].Request.OperationId=="submit_after_publish_fault");
            var bytes=h.Store.ReadCommittedBytes();var old=h.Service.ApplyIntent(h.Handle,submit);
            Assert(old.Status==AuthorityStatus.Rejected&&old.Denial==AuthorityDenial.StaleJournal);
            var newIntent=h.Service.ApplyIntent(h.Handle,h.Intent(QuestAction.Submit,"another_submit_after_recovery"));
            Assert(newIntent.Status==AuthorityStatus.Rejected&&bytes.SequenceEqual(h.Store.ReadCommittedBytes())&&h.Store.Read().Quest.Experience==70);
            h.Store.VerifyHistoryBytes();
        });
        test("real_FS_full_current_inventory_blocks_submit_after_valid_Talk",()=>
        {
            using var h=new RealHarness(policy,Path.Combine(fixturesRoot,"full-inventory"));h.Accept();h.MoveVerifier();Assert(h.Ack(h.Begin()).Status==AuthorityStatus.Committed);
            var inventory=Enumerable.Range(0,4096).ToImmutableSortedDictionary(i=>"item_"+i.ToString("D4"),_=>1,StringComparer.Ordinal);
            h.UpdateWorld(h.Boundary.Position,inventory);var bytes=h.Store.ReadCommittedBytes();
            var result=h.Service.ApplyIntent(h.Handle,h.Intent(QuestAction.Submit,"blocked_submit"));
            Assert(result.Status==AuthorityStatus.Rejected&&result.ModelFailure==Failure.InventoryFull&&bytes.SequenceEqual(h.Store.ReadCommittedBytes()));
            h.Reopen();Assert(h.Store.Read().Quest.Experience==0&&h.Store.Read().Inventory.Count==4096&&h.Store.Read().Quest.Phase==QuestPhase.Ready);
        });
    }
    private sealed class ThrowOnce(QuestStoreFaultPoint point):IQuestStoreFaultInjector
    {
        private bool fired;
        public void Hit(QuestStoreFaultPoint actual){if(actual==point&&!fired){fired=true;throw new IOException("test-only injected after canonical commit publication");}}
    }
    private sealed class RealBoundary:ITrustedAuthorityBoundary
    {
        public readonly object Gate=new();
        public AuthenticatedSession Session;
        public QuestWorldPosition Position;
        public NpcIdentity Npc;
        public long EntityGeneration=5;
        public RealBoundary(QuestStoreSnapshot snapshot,NpcIdentity npc){Session=new("real_fs_test_session",snapshot.CharacterId,1,true,true);Position=snapshot.Position;Npc=npc;}
        public AuthorityReply WithCurrent(TransportHandle handle,long targetEntityId,Func<TrustedAuthorityContext,AuthorityReply> body)
        {lock(Gate){if(handle.OpaqueServerConnectionHandle!="fs_transport"||!Session.IsAuthenticated||!Session.IsConnected)return AuthorityReply.Reject(AuthorityDenial.SessionUnavailable);if(targetEntityId!=Npc.EntityId)return AuthorityReply.Reject(AuthorityDenial.WrongNpc);return body(new(Session,Position,EntityGeneration,Npc));}}
    }
    private sealed class RealHarness:IDisposable
    {
        public FreshQuestStateStore Store;
        public RealBoundary Boundary;
        public QuestAuthority Service;
        public readonly TransportHandle Handle=new("fs_transport");
        private readonly PinnedPolicy policy;private readonly string directory;private int request;
        public RealHarness(PinnedPolicy policy,string directory)
        {this.policy=policy;this.directory=directory;var p=policy.Publisher.Position;Store=FreshQuestStateStore.Create(directory,policy,new(1,9,0,p.X,p.Y,p.Z));Boundary=new(Store.Read(),policy.Publisher);Service=new(policy,Store,Boundary);}
        private IntentFence Fence(){var s=Store.Read();return new(){RequestId="fs_request_"+Interlocked.Increment(ref request),SchemaVersion=1,PolicySha256=policy.Sha256,QuestId=1201,ExpectedQuestRevision=s.Quest.Revision,ExpectedQuestCheckpoint=s.Quest.CheckpointSha256,MapId=Boundary.Position.MapId,MapEpoch=Boundary.Position.MapEpoch,EntityGeneration=Boundary.EntityGeneration,TargetEntityId=Boundary.Npc.EntityId};}
        public QuestIntent Intent(QuestAction action,string id)=>new(){Action=action,OperationId=id,Fence=Fence()};
        public void Accept(){Assert(Service.ApplyIntent(Handle,Intent(QuestAction.Accept,"accept")).Status==AuthorityStatus.Committed);}
        public void MoveVerifier(){Boundary.Npc=policy.Verifier;var p=policy.Verifier.Position;UpdateWorld(new(1,9,Boundary.Position.Revision+1,p.X,p.Y,p.Z),Store.Read().Inventory);}
        public void UpdateWorld(QuestWorldPosition p,ImmutableSortedDictionary<string,int> inventory)
        {lock(Boundary.Gate){var updated=Store.TrustedUpdateWorld(Store.Read(),p,inventory);Boundary.Position=updated.Position;}}
        public DialoguePage Begin(){var r=Service.BeginTalk(Handle,Fence());Assert(r.Status==AuthorityStatus.PageIssued);return r.Page!;}
        public LastPageAck AckIntent(DialoguePage page)=>new(){SchemaVersion=1,DeliveryId=page.DeliveryId,PageIndex=0,CompletionNonce=page.CompletionNonce};
        public AuthorityReply Ack(DialoguePage page)=>Service.AcknowledgeLastPage(Handle,AckIntent(page));
        public void Reopen(IQuestStoreFaultInjector? fault=null){Store.Dispose();Store=FreshQuestStateStore.Open(directory,policy,fault);Boundary.Position=Store.Read().Position;Service=new(policy,Store,Boundary);}
        public void Dispose()=>Store.Dispose();
    }
}
