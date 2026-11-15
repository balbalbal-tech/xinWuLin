using Jianxia2.Shared;
using Jianxia2.Client.Business;
// Pure DTO/state-machine checks only; no server, Store, game API, sockets or Godot.
internal static class AttemptChecks
{
    private static void Check(bool condition,string code){if(!condition)throw new Exception(code);}
    public static void Main()
    {
        var identity=new OrdinaryHeadgearFocusIdentity(OrdinaryHeadgearFocusDefinitions.Policy,1,OrdinaryHeadgearFocusDefinitions.DefinitionSha256);
        var view=new OrdinaryHeadgearFocusView(1,1,4,7,identity,12,1,false,null,null,true,"");
        var a=new HeadgearFocusAttempt();Check(a.Prepare("owner",view,true),"prepare");var command=a.Command!;
        Check(!a.Prepare("owner",view,false),"unknown cannot replace");a.Retire();Check(a.Command==command&&a.Unknown,"retire retains");
        var later=view with{ActorRevision=10,PlayerRevision=13,Equipped=false,LastOperationId=new string('b',32),LastReceiptSha256=new string('c',64)};
        var ack=new OrdinaryHeadgearFocusReply(command,OrdinaryHeadgearFocusOutcome.Committed,"",new string('a',64),later);
        Check(!a.Settle("other",ack),"foreign account");Check(!a.Settle("owner",ack with{Request=command with{Equip=false}}),"exact immutable command");
        Check(a.Settle("owner",ack)&&a.Command is null,"old exact receipt independent of last operation");
        Check(a.Prepare("owner",view,true),"prepare second");command=a.Command!;
        Check(!a.Settle("owner",new(command,OrdinaryHeadgearFocusOutcome.Committed,"",new string('a',64),later with{Saved=false})),"unsaved unknown");
        Check(a.Settle("owner",new(command,OrdinaryHeadgearFocusOutcome.NotCommitted,"revision_changed",null,later)),"definitive absence");
        var creation=new OrdinaryHeadgearFocusCreationAttempt();
        var req=new OrdinaryHeadgearFocusCreateRequest{CreationId=new string('d',32),Name="tester",Gender="male",AppearanceId=1011,PolicyId="p",PolicyVersion=1,Intent=new(identity,null),RequestId=new string('e',32)};
        Check(creation.Prepare("owner",req)&&creation.Track("owner",req,1,2,3),"finite creation");creation.Retire();
        var retry=creation.Retry("owner",new string('f',32));Check(retry is not null&&retry.CreationId==req.CreationId&&retry.Intent==req.Intent,"creation same nonce finite set");
        Check(!creation.Prepare("owner",req with{CreationId=new string('a',32)}),"unknown cannot new birth");
        Check(!OrdinaryHeadgearFocusDefinitions.Known(new OrdinaryHeadgearFocusIntent(identity,new("wrong",1,new string('0',64)))),"reject unknown finite set");
        Console.WriteLine("PASS pure headgear attempt: exact prior ACK, foreign/stale/unknown, finite creation nonce");
    }
}
