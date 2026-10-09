using Jianxia2.BusinessHost;
using Jianxia2.Shared;
internal sealed partial class CompatSuite
{
    private async Task OtherMenuRetirement()
    {
        List<bool> protectedCases=[];
        foreach(bool cached in new[]{false,true})
        {
            await using var f=New("other-menu-"+cached);await f.Host.StartAsync();await using var w=await f.Login();await Ready(w);await f.WalkNpc(w,"yesou");
            var q=await QuestState(w);var other=new StarterStoryOpenRequest{RequestId=Guid.NewGuid().ToString("N"),NpcKey="yesou",ExpectedRevision=q.PlayerRevision};
            if(cached)Check((await w.Call(StarterStoryOp.Open,other)).Json<StarterStoryReply>().Accepted,"real prior story menu for cached-open test");
            var intent=await OpenIntent(f,w);byte[] before=f.Disk;
            Check((await w.Call(StarterStoryOp.Open,other)).Json<StarterStoryReply>().Accepted,"another real yesou conversation accepted "+cached);
            var reply=(await w.Call(Quest283Op.Commit,intent)).Json<Quest283Reply>();
            bool retired=!reply.Accepted&&reply.Code=="quest283_menu_stale"&&f.Disk.SequenceEqual(before);protectedCases.Add(retired);
            Console.WriteLine("OTHER_MENU cached="+cached+" oldQuestAccepted="+reply.Accepted+" code="+reply.Code);
        }
        Check(protectedCases.All(x=>x),"new and cached other NPC menu retire prior quest capability");
    }
    private async Task RealContactAdmission()
    {
        await using var f=New("real-contact-admission");await f.Host.StartAsync();await using var w=await f.Login();await Ready(w);await f.WalkNpc(w,"yesou");
        async Task<Quest283Reply> Open(string key)
        {
            var s=await QuestState(w);return(await w.Call(Quest283Op.Open,new Quest283OpenRequest{NpcKey=key,Generation=s.Generation,
                ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,ExpectedPositionRevision=s.PositionRevision,MovementSession=s.MovementSession,MapEpoch=s.MapEpoch})).Json<Quest283Reply>();
        }
        byte[] before=f.Disk;var wrong=await Open("xuan-ci");
        Check(!wrong.Accepted&&wrong.Code=="quest283_xuanci_contact_required"&&f.Disk.SequenceEqual(before),"real100 cannot substitute玄慈 for野叟");
        var world=(await w.Call(AdventureOp.WorldRequest,new EmptyRequest())).Json<AdventureWorldState>();var target=world.Npcs.Single(n=>n.Key=="martial-teacher").Position;
        var state=(await w.Call(AdventureMovementOp.StateRequest,new EmptyRequest())).Json<AdventureMovementReply>().State!;
        var moved=(await w.Call(AdventureMovementOp.Move,new AdventureMoveRequest{CharacterId=id,CharacterGeneration=state.CharacterGeneration,Session=state.Session,
            Sequence=state.LastSequence+1,PolicyId=state.PolicyId,PolicyVersion=state.PolicyVersion,TargetX=target.X,TargetZ=target.Z})).Json<AdventureMovementReply>();
        Check(moved.Accepted&&moved.State?.Moving==true,"real authority movement has a nonempty route");before=f.Disk;
        var moving=await Open("yesou");Check(!moving.Accepted&&moving.Code=="quest283_moving"&&f.Disk.SequenceEqual(before),"even actual nearby NPC cannot open while route is moving");
        await f.WalkNpc(w,"martial-teacher");before=f.Disk;var remote=await Open("yesou");
        Check(!remote.Accepted&&remote.Code=="quest283_yesou_contact_required"&&f.Disk.SequenceEqual(before),"real stopped remote NPC cannot replace navigation contact");
        await f.WalkNpc(w,"yesou");var final=await OpenIntent(f,w);Check((await w.Call(Quest283Op.Commit,final)).Json<Quest283Reply>().Accepted,"actual return to yesou allows fresh menu and commit");
    }
}
