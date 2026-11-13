using Jianxia2.Client.Business;
using Jianxia2.Shared;
using Godot;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
CombatTestSkillSyncReply Snapshot(BusinessMain m,string id)=>new(){
    RequestId=id,RequestOpcode=CombatTestSkillSyncOp.Query,Accepted=true,Saved=true,
    CharacterId=m.Character,Generation=m.Generation,SkillSession=new string('a',32),
    Revision=1,CatalogSha256=CombatTestStaticSkillCatalog.Sha256,ContentSha256=CombatTestSkillSyncCodec.Hash([]),
    Count=0,Data=[]};
CombatTestSkillSyncReply Busy(BusinessMain m,string id)=>Snapshot(m,id)with{Accepted=false,Saved=false,Code="save_pending"};
BusinessMain Ready()
{
    var m=new BusinessMain();m.Tick(1000);
    if(m.Sends.Count!=1||m.PendingId is null)throw new Exception("setup request");
    m.Feed(CombatTestSkillSyncOp.Reply,Snapshot(m,m.PendingId));
    if(!m.Ready||!m.Saved||!m.Negotiated||m.PendingId is not null)throw new Exception("setup snapshot");
    return m;
}
BusinessMain Resync()
{
    var m=Ready();
    // Valid Changed envelope; real buffer rejects the delta base, scheduling one full resync.
    m.Feed(CombatTestSkillSyncOp.Changed,Snapshot(m,"")with{
        Mode="delta",Revision=2,BaseRevision=99,BaseHash=new string('b',64),Data=new byte[16]});
    if(m.RetryAt!=2000||m.Ready||m.Saved||!m.ResyncUsed)throw new Exception("setup resync");
    return m;
}
BusinessMain Transient()
{
    var m=Ready();
    m.Feed(CombatTestSkillSyncOp.Changed,Busy(m,""));
    if(m.RetryAt!=2000||m.RetryCount!=1||m.Ready||m.Saved)throw new Exception("setup save pending");
    return m;
}
if(args is ["before"])
{
    var a=Resync();a.InjectUnrelated(32);a.Tick(2000);a.ReleaseUnrelated();a.Tick(2001);
    Check(a.RetryAt==0&&a.Sends.Count==1&&a.PendingId is null&&!a.Ready&&a.Negotiated,"before_resync_capacity_discards_retry");
    var b=Transient();b.InjectUnrelated(32);b.Tick(2000);b.ReleaseUnrelated();b.Tick(2001);
    Check(b.RetryAt==0&&b.Sends.Count==1&&b.PendingId is null&&!b.Ready&&b.RetryCount==1,"before_save_pending_capacity_discards_retry");
    if(checks!=2)throw new Exception("before count");
}
else
{
    var a=Resync();a.InjectUnrelated(32);string held=a.Snapshot();a.Tick(1999);
    Check(a.Snapshot()==held,"before_deadline_no_state_change");
    a.Tick(2000);a.Tick(2000);
    Check(a.Snapshot()==held&&a.RetryAt==2000&&a.PendingCount==32,"full_capacity_retains_entire_retry_state");
    a.ReleaseUnrelated();bool registered=false;
    a.OnSend=r=>registered=a.Registered(r.RequestId)&&a.RetryAt==0&&a.SentAt==2001;
    a.Tick(2001);string newId=a.PendingId!;object identity=a.PendingIdentity!;a.Tick(2002);
    Check(registered&&a.Sends.Count==2&&a.Queries==2&&a.PendingCount==32&&a.PendingId==newId&&ReferenceEquals(identity,a.PendingIdentity)
        &&a.Sends[^1].Request.KnownSession==""&&a.Sends[^1].Request.KnownRevision==0&&a.Sends[^1].Request.KnownHash=="",
        "released_slot_registers_exactly_one_full_query_before_send");
    a.Feed(CombatTestSkillSyncOp.Reply,Snapshot(a,newId));a.Tick(9000);
    Check(a.Ready&&a.Saved&&a.RetryAt==0&&a.PendingId is null&&a.Sends.Count==2&&a.RetryCount==0,
        "accepted_snapshot_finishes_without_extra_query");

    var t=Transient();t.InjectUnrelated(32);
    for(ulong now=2000;now<=9000;now+=1000)t.Tick(now);
    Check(t.RetryAt==2000&&t.RetryCount==1&&t.Sends.Count==1&&!t.Failed,
        "local_backpressure_does_not_spend_server_retry_budget");
    t.ReleaseUnrelated();t.Tick(9001);
    t.Feed(CombatTestSkillSyncOp.Reply,Busy(t,t.PendingId!));
    Check(t.RetryCount==2&&t.RetryAt==10001&&t.PendingId is null&&!t.Failed,"second_server_busy_keeps_one_second_delay");
    t.Tick(10000);int prior=t.Sends.Count;t.Tick(10001);
    t.Feed(CombatTestSkillSyncOp.Reply,Busy(t,t.PendingId!));
    bool third=t.RetryCount==3&&t.RetryAt==11001&&!t.Failed&&t.Sends.Count==prior+1;
    t.Tick(11001);t.Feed(CombatTestSkillSyncOp.Reply,Busy(t,t.PendingId!));int finalSends=t.Sends.Count;t.Tick(12001);
    Check(third&&t.RetryCount==4&&t.Failed&&t.PendingId is null&&t.Sends.Count==finalSends
        &&t.Notices[^1].Text.EndsWith("save_pending"),"fourth_server_busy_still_fails_closed");

    var w=Resync();w.Tick(2000);w.Tick(6999);
    bool notExpired=!w.Failed&&w.PendingId is not null&&w.SentAt==2000;
    w.Tick(7000);
    Check(notExpired&&w.Failed&&w.PendingId is null&&w.Notices[^1].Text.EndsWith("skill_sync_timeout")&&w.Sends.Count==2,
        "registered_request_five_second_timeout_unchanged");

    var s=Resync();bool scheduleConsumed=false;
    s.OnSend=r=>{scheduleConsumed=s.RetryAt==0&&s.Registered(r.RequestId);s.Feed(CombatTestSkillSyncOp.Reply,Snapshot(s,r.RequestId));};
    s.Tick(2000);s.Tick(3000);
    Check(scheduleConsumed&&s.Ready&&s.RetryAt==0&&s.PendingId is null&&s.Sends.Count==2,"synchronous_success_does_not_resurrect_retry");

    var b=Resync();
    b.OnSend=r=>b.Feed(CombatTestSkillSyncOp.Reply,Busy(b,r.RequestId));
    b.Tick(2000);b.Tick(2999);
    Check(b.RetryAt==3000&&b.RetryCount==1&&b.PendingId is null&&b.Sends.Count==2&&!b.Failed,
        "synchronous_busy_keeps_new_deadline_after_request_returns");

    var r=Resync();string? innerId=null;object? innerIdentity=null;int depth=0;
    r.OnSend=req=>{
        if(depth++==0){
            r.Feed(CombatTestSkillSyncOp.Reply,Busy(r,req.RequestId));
            r.Tick(3000);innerId=r.PendingId;innerIdentity=r.PendingIdentity;
        }
    };
    r.Tick(2000);
    Check(r.Sends.Count==3&&innerId is not null&&innerId!=r.Sends[1].Request.RequestId
        &&r.PendingId==innerId&&ReferenceEquals(innerIdentity,r.PendingIdentity)&&r.SentAt==3000&&r.RetryAt==0&&r.RetryCount==1,
        "reentrant_new_registration_survives_outer_request_return");

    var o=Resync();o.InjectUnrelated(32);o.ChangeOwner(8,2);o.Tick(2000);
    bool retired=o.Owner==""&&o.RetryAt==0&&!o.Negotiated&&o.PendingId is null;
    o.ReleaseUnrelated();o.Tick(2001);
    Check(retired&&o.Owner=="1:2:8:2"&&o.PendingId is not null&&o.Sends.Count==2&&!o.Ready&&o.UiResets>=2,
        "changed_actor_retires_old_retry_then_new_owner_registers");

    var initial=new BusinessMain();initial.InjectUnrelated(32);initial.Tick(1000);initial.ReleaseUnrelated();initial.Tick(1001);
    Check(initial.Sends.Count==1&&initial.PendingId is not null&&initial.RetryAt==0&&!initial.Negotiated,
        "unnegotiated_first_query_capacity_recovery_unchanged");

    var l=Resync();l.SetLegacy();string legacy=l.Snapshot();l.Tick(2000);
    Check(l.Snapshot()==legacy,"explicit_legacy_gate_unchanged");
    if(checks!=14)throw new Exception("candidate count");
}
Console.WriteLine("RESULT "+System.Text.Json.JsonSerializer.Serialize(new{status="PASS",checks,mode=args is ["before"]?"before":"candidate"}));
