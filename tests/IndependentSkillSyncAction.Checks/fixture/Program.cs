using Jianxia2.Client.Business;
using Jianxia2.Shared;
using Godot;
int checks=0,groups=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
ActionResult Busy(string id)=>new(){RequestId=id,RequestOpcode=CombatTestSkillSyncOp.Query,Success=false,Error="save_pending"};
CombatTestSkillSyncReply Snapshot(BusinessMain m,string id)=>new(){
    RequestId=id,RequestOpcode=CombatTestSkillSyncOp.Query,Accepted=true,Saved=true,
    CharacterId=m.Character,Generation=m.Generation,SkillSession=new string('a',32),
    Revision=1,CatalogSha256=CombatTestStaticSkillCatalog.Sha256,ContentSha256=CombatTestSkillSyncCodec.Hash([]),
    Count=0,Data=[]};
BusinessMain AwaitingResync()
{
    var m=new BusinessMain();m.Tick(1000);
    if(m.PendingId is null||m.Sends.Count!=1)throw new Exception("setup first query");
    m.Feed(CombatTestSkillSyncOp.Reply,Snapshot(m,m.PendingId));
    if(!m.Ready)throw new Exception("setup valid reply");
    m.Feed(CombatTestSkillSyncOp.Changed,Snapshot(m,"")with{
        Mode="delta",Revision=2,BaseRevision=99,BaseHash=new string('b',64),Data=new byte[16]});
    m.Tick(2000);
    if(m.PendingId is null||m.Sends.Count!=2||!m.Negotiated||m.Ready)throw new Exception("setup real resync");
    return m;
}
// Group 1: full real HandleAction consumes the current Query's generic transient rejection,
// then a separate matched generic action frees one capacity slot.
{
    var m=AwaitingResync();string id=m.PendingId!;m.Action(Busy(id));
    Check(m.PendingId is null&&!m.ContainsPending(id)&&m.RetryAt==3000&&m.RetryCount==1
        &&!m.Failed&&!m.Ready&&!m.Saved&&m.Negotiated&&m.TailCalls.Count==0,
        "current_generic_failure_retires_own_nonce_and_schedules_retry");
    m.InjectUnrelated(32);string held=m.Snapshot();m.Tick(2999);
    Check(m.Snapshot()==held,"generic_retry_waits_full_one_second");
    m.Tick(3000);m.Tick(3000);
    Check(m.Snapshot()==held&&m.PendingCount==32,"capacity_full_preserves_generic_retry_snapshot");
    var blockers=m.PendingRows();m.Action(new(){RequestId="unrelated-0",RequestOpcode=999,Success=true});
    Check(m.PendingCount==31&&!m.ContainsPending("unrelated-0")&&m.PendingRows().SequenceEqual(blockers.Skip(1))
        &&m.RetryAt==3000&&m.RetryCount==1&&m.TailCalls.Count==21&&m.Notices.Count==0,
        "matched_other_action_releases_only_its_slot");
    bool registered=false;m.OnSend=r=>registered=m.Registered(r.RequestId)&&m.RetryAt==0&&m.SentAt==3001;
    m.Tick(3001);string newId=m.PendingId!;
    Check(registered&&newId!=id&&m.Sends.Count==3&&m.PendingCount==32&&m.Queries==3
        &&m.Sends[^1].Request.KnownSession==""&&m.Sends[^1].Request.KnownRevision==0&&m.Sends[^1].Request.KnownHash=="",
        "freed_slot_sends_one_full_query_after_registration");
    string sent=m.Snapshot();m.Tick(3002);
    Check(m.Snapshot()==sent,"registered_query_not_sent_twice");
    groups++;
}
// Group 2: stale generic receipts cannot consume a newly registered query.
{
    var m=AwaitingResync();string old=m.PendingId!;m.Action(Busy(old));m.Tick(3000);
    string current=m.PendingId!;object identity=m.PendingIdentity!;string held=m.Snapshot();
    m.Action(Busy(old));
    Check(m.Snapshot()==held&&ReferenceEquals(identity,m.PendingIdentity),"old_generic_receipt_preserves_new_query_snapshot");
    m.Action(Busy(old));m.Action(Busy(old));
    Check(m.Snapshot()==held,"duplicate_old_generic_receipts_preserve_snapshot");
    m.Action(new(){RequestId=current,RequestOpcode=999,Success=false,Error="save_pending"});
    Check(m.Snapshot()==held,"same_nonce_wrong_opcode_does_not_consume_pending");
    m.Action(Busy(current));string retired=m.Snapshot();m.Action(Busy(current));
    Check(m.RetryAt==4000&&m.RetryCount==2&&m.PendingId is null&&m.Snapshot()==retired&&m.TailCalls.Count==0,
        "current_failure_once_duplicate_does_not_spend_retry_budget");
    groups++;
}
// Group 3: direct real reset, then manually changed facade identities. No reconnect/login is called.
{
    var m=AwaitingResync();m.Action(Busy(m.PendingId!));m.Tick(3000);
    string old=m.PendingId!;var oldReply=Snapshot(m,old);m.InjectUnrelated(1);int resets=m.UiResets;
    m.ResetForTest();
    Check(m.PendingId is null&&!m.ContainsPending(old)&&m.ContainsPending("unrelated-0")
        &&m.Owner==""&&m.RetryAt==0&&m.RetryCount==0&&!m.Negotiated&&!m.Failed&&!m.ResyncUsed&&!m.Ready
        &&m.BufferEmpty&&m.UiResets==resets+1,
        "real_reset_clears_owned_sync_state_not_unrelated_pending");
    m.ReplaceConnectionAuthentication(3,4);m.Tick(3001);
    string current=m.PendingId!;object identity=m.PendingIdentity!;string held=m.Snapshot();
    Check(current!=old&&m.Owner=="3:4:7:1"&&m.Registered(current)&&m.RetryAt==0&&m.Sends.Count==4,
        "new_facade_connection_authentication_registers_distinct_request");
    m.Feed(CombatTestSkillSyncOp.Reply,oldReply);
    Check(m.Snapshot()==held&&ReferenceEquals(identity,m.PendingIdentity),"old_valid_reply_cannot_consume_new_identity_request");
    m.Action(Busy(old));
    Check(m.Snapshot()==held,"old_generic_failure_cannot_consume_new_identity_request");
    m.Feed(CombatTestSkillSyncOp.Reply,Snapshot(m,current));
    Check(m.Ready&&m.Saved&&m.Negotiated&&m.PendingId is null&&m.PendingCount==1&&m.ContainsPending("unrelated-0")
        &&m.RetryAt==0&&m.RetryCount==0&&m.TailCalls.Count==0,
        "current_valid_reply_remains_eligible_after_reset");
    groups++;
}
if(groups!=3||checks!=15)throw new Exception("group/check count");
Console.WriteLine("RESULT "+System.Text.Json.JsonSerializer.Serialize(new{status="PASS",groups,checks}));
