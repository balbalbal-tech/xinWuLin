using System.Text.Json.Nodes;
using Jianxia2.Server;
using Jianxia2.Shared;

static class NativeQuestTests
{
    private static Fixture NewFixture(string root)=>new(){ConfigureOptions=o=>o with{UnityRuntime=true,UnityDataDirectory=Path.Combine(root,"server/data"),CatalogPath=Path.Combine(root,"client/assets/maps/catalog.json")}};
    private static QuestRequest Request(uint quest,string action,uint npc,string token="")=>new(){QuestId=quest.ToString(),Action=action,NpcId=npc,DialogueToken=token};
    private static PlayerState Own(WorldSnapshot s)=>s.Players.Single(p=>p.Id==s.SelfId);
    private static async Task Walk(TcpPeer peer,uint npc)
    {
        var snapshot=await peer.Fresh();var position=snapshot.Npcs.Single(n=>n.Id==npc).Position;
        Check.Success(await peer.Action(Op.Move,new MoveRequest{Target=position}),"walk to original NPC"+npc);
        await peer.Fresh(s=>Own(s).Position==position&&!Own(s).Moving,8000);
    }
    private static async Task<NpcDialogue> Interact(TcpPeer peer,uint npc)
    {
        var reply=await peer.Request(Op.Interact,new InteractRequest{NpcId=npc});Check.Equal(Op.NpcDialogue,reply.Opcode,"source NPC dialogue opcode");return reply.Json<NpcDialogue>();
    }
    private static async Task Login(TcpPeer peer,string account)
    {
        var result=(await peer.Request(Op.AuthLogin,new AuthRequest{Username=account,Password=Fixture.Password})).Json<AuthResult>();Check.True(result.Success,"quest login");
    }
    private static async Task<uint> Create(TcpPeer peer,string account,string character)
    {await peer.Register(account);uint id=await peer.Create(character);await peer.Select(id);return id;}
    public static async Task DialogueAndClaims(string root)
    {
        await using var fixture=NewFixture(root);await fixture.Start();uint id;string staleToken;
        await using(var peer=await fixture.Peer())
        {
            id=await Create(peer,"native_quests","OriginalQuests");var initial=Own(await peer.Fresh());
            Check.Equal(3,initial.Quests.Count,"three source quests visible");
            foreach(var quest in initial.Quests){var roundtrip=WireJson.Decode<QuestState>(WireJson.Encode(quest));Check.Equal(quest,roundtrip,"native nested quest record value equality");Check.Equal(quest.GetHashCode(),roundtrip.GetHashCode(),"native nested quest record hash contract");}
            var first=initial.Quests.Single(q=>q.NativeQuestId==1201);Check.Equal((uint)13154,first.PublisherNpcId,"source publisher spawn");Check.Equal((uint)13420,first.VerifierNpcId,"source verifier spawn");Check.Equal((uint)1002,first.Conditions.Single().TargetIds.Single(),"TalkNPC uses prototype id");Check.Equal(70,first.RewardExperience,"original Exp70");Check.Equal(0,first.RewardGold,"no invented gold");
            var second=initial.Quests.Single(q=>q.NativeQuestId==1202);Check.Equal((uint)1087,second.Conditions.Single().TargetIds.Single(),"kill source entry1087");Check.Equal(3,second.Required,"kill source count3");Check.Equal(200,second.RewardExperience,"original Exp200");Check.Equal("native_combat_host_unavailable",second.BlockedReason,"combat blocker visible");
            var third=initial.Quests.Single(q=>q.NativeQuestId==1203);Check.Equal((uint)8,third.Conditions.Single().Type,"condition8 preserved");Check.Equal((uint)2,third.Conditions.Single().TargetIds.Single(),"condition8 target2 preserved");Check.Equal("native_condition_8_unresolved",third.BlockedReason,"unknown condition visible");Check.True(!third.CanAccept&&!third.CanClaim,"unknown condition disabled");
            Check.Error(await peer.Action(Op.Quest,Request(1201,"accept",13154)),"out_of_range","distant acceptance blocked");
            Check.Error(await peer.Action(Op.Quest,Request(1202,"accept",13420)),"quest_prerequisite_required","original prerequisite enforced");
            Check.Error(await peer.Action(Op.Quest,Request(1203,"accept",13420)),"native_condition_8_unresolved","unsupported quest cannot accept");
            await Walk(peer,13154);var opening=await Interact(peer,13154);
            Check.Equal(4,opening.Lines.Count,"source1201100 dialogue all four lines");Check.Equal((uint)1201100,opening.Lines[0].Id,"source dialogue ID");Check.Equal("[00fc00]NpcName[-]：又来了一位生力军，我们现在正急需你这样的帮手。",opening.Lines[0].Text,"unchanged original source text");Check.Equal("",opening.DialogueToken,"publisher dialogue cannot finish TalkNPC");
            Check.Success(await peer.Action(Op.Quest,Request(1201,"accept",13154)),"accept1201 from original publisher");
            Check.Error(await peer.Action(Op.Quest,Request(1201,"accept",13154)),"quest_already_accepted","accept replay no reset");
            Check.Error(await peer.Action(Op.Quest,Request(1201,"talk",13154,"invented")),"wrong_quest_talk_target","publisher is not TalkNPC target1002");
            Check.Error(await peer.Action(Op.Quest,Request(1201,"claim",13154)),"wrong_quest_verifier","wrong verifier denied");
            await Walk(peer,13420);
            Check.Error(await peer.Action(Op.Quest,Request(1201,"claim",13420)),"quest_not_ready","uncompleted talk cannot claim");
            Check.Error(await peer.Action(Op.Quest,Request(1201,"talk",13420,"invented")),"invalid_dialogue_token","forged finish rejected");
            var dialogue=await Interact(peer,13420);staleToken=dialogue.DialogueToken;
            Check.Equal((uint)1201,dialogue.TalkQuestId,"dialogue binds quest");Check.Equal(1,dialogue.Lines.Count,"source1201200 one line");Check.Equal((uint)1201200,dialogue.Lines.Single().Id,"original finished-dialogue group");Check.Equal(32,staleToken.Length,"server issued random token");
            Check.Equal(0,Own(await peer.Fresh()).Quests.Single(q=>q.NativeQuestId==1201).Progress,"click does not finish dialogue");
            // A different player cannot submit another player's token, even while at the same original NPC.
            await using(var other=await fixture.Peer())
            {
                await Create(other,"native_quest_other","OtherQuest");await Walk(other,13154);Check.Success(await other.Action(Op.Quest,Request(1201,"accept",13154)),"other accepts own quest");await Walk(other,13420);
                Check.Error(await other.Action(Op.Quest,Request(1201,"talk",13420,staleToken)),"invalid_dialogue_token","cross-player token rejected");
            }
            Check.Success(await peer.Action(Op.Logout,new EmptyRequest()),"logout with unfinished dialogue");await Login(peer,"native_quests");await peer.Select(id);
            Check.Error(await peer.Action(Op.Quest,Request(1201,"talk",13420,staleToken)),"invalid_dialogue_token","relogin invalidates unsent callback");
            dialogue=await Interact(peer,13420);
            Check.Success(await peer.Action(Op.Quest,Request(1201,"talk",13420,dialogue.DialogueToken)),"source OnFinished callback advances talk");
            Check.Error(await peer.Action(Op.Quest,Request(1201,"talk",13420,dialogue.DialogueToken)),"invalid_dialogue_token","dialogue token consumed once");
            var ready=Own(await peer.Fresh());Check.Equal(1,ready.Quests.Single(q=>q.NativeQuestId==1201).Progress,"authoritative talk progress1");Check.Equal(0L,ready.NativeExperience,"talk does not pre-award Exp");
            var claim=Request(1201,"claim",13420) with{RequestId="native-once-claim"};
            await FrameCodec.WriteJsonAsync(peer.Stream,Op.Quest,claim);Check.Success((await peer.Wait(p=>p.Opcode==Op.Result&&p.Json<ActionResult>().RequestId==claim.RequestId)).Json<ActionResult>(),"first atomic claim");
            await FrameCodec.WriteJsonAsync(peer.Stream,Op.Quest,claim);Check.Success((await peer.Wait(p=>p.Opcode==Op.Result&&p.Json<ActionResult>().RequestId==claim.RequestId)).Json<ActionResult>(),"same request response replay");
            Check.Error(await peer.Action(Op.Quest,Request(1201,"claim",13420)),"quest_already_claimed","new request cannot duplicate reward");
            var rewarded=Own(await peer.Fresh());Check.Equal(70L,rewarded.NativeExperience,"exact original cheque Exp70 once");Check.Equal(1,rewarded.Level,"no invented levelup curve");Check.Equal(0,rewarded.Experience,"no demo XP side effect");Check.Equal(0,rewarded.Gold,"no fabricated money");Check.Equal(1,rewarded.Inventory.Count,"no fabricated reward loot");
            Check.Success(await peer.Action(Op.Quest,Request(1202,"accept",13420)),"1202 accepts at original publisher after1201");
            var active=Own(await peer.Fresh()).Quests.Single(q=>q.NativeQuestId==1202);Check.True(active.Accepted,"kill quest accepted");Check.Equal("blocked",active.Status,"kill quest explicitly blocked");
            Check.Error(await peer.Action(Op.Quest,new ForgedQuestRequest{QuestId="1202",Action="claim",NpcId=13420,Progress=3,KillCount=3}),"native_combat_host_unavailable","client counts cannot fabricate kills");
            Check.Error(await peer.Action(Op.Quest,Request(1202,"kill",13420)),"unknown_quest_action","no client kill-event API");
            Check.Error(await peer.Action(Op.Quest,Request(1202,"talk",13420,dialogue.DialogueToken)),"native_combat_host_unavailable","talk cannot substitute kill event");
            Check.Error(await peer.Action(Op.Quest,Request(1203,"claim",13548)),"native_condition_8_unresolved","condition8 no completion shortcut");
            Check.Equal(0,Own(await peer.Fresh()).Quests.Single(q=>q.NativeQuestId==1202).Progress,"kill progress remains server0");
        }
        await fixture.Restart();
        await using(var peer=await fixture.Peer())
        {
            await Login(peer,"native_quests");var own=Own(await peer.Select(id));Check.Equal(70L,own.NativeExperience,"reward balance durable restart");Check.True(own.Quests.Single(q=>q.NativeQuestId==1201).Claimed,"claim marker durable same save");Check.True(own.Quests.Single(q=>q.NativeQuestId==1202).Accepted,"blocked1202 acceptance persists");
            Check.Error(await peer.Action(Op.Quest,Request(1201,"claim",13420)),"quest_already_claimed","restart repeated claim blocked");Check.Equal(70L,Own(await peer.Fresh()).NativeExperience,"restart no duplicate cheque");
        }
    }
    private static async Task<uint> PrepareReady(TcpPeer peer,string account,string name)
    {
        uint id=await Create(peer,account,name);await Walk(peer,13154);Check.Success(await peer.Action(Op.Quest,Request(1201,"accept",13154)),"prepare accept");await Walk(peer,13420);var d=await Interact(peer,13420);Check.Success(await peer.Action(Op.Quest,Request(1201,"talk",13420,d.DialogueToken)),"prepare source talk");return id;
    }
    public static async Task StorageRollback(string root)
    {
        await using var f=NewFixture(root);await f.Start();uint id;
        await using(var p=await f.Peer())
        {
            id=await PrepareReady(p,"native_rollback","AtomicQuest");string temp=Path.Combine(f.Root,"data/state.json.tmp");
            // Deliberate filesystem failure fixture. This does not inject any game result.
            Directory.CreateDirectory(temp);
            try
            {
                Check.Error(await p.Action(Op.Quest,Request(1201,"claim",13420)),"storage_failed","failed durable write reported");
                await Task.Delay(1250); // Exercise the real periodic-save failure too, not only the command path.
                Check.True(!p.Ended,"storage failure keeps the real TCP session open");
                var c=Own(await p.Fresh());Check.Equal(0L,c.NativeExperience,"reward rolled back");Check.True(!c.Quests.Single(q=>q.NativeQuestId==1201).Claimed,"claim rolled back");
                var durable=JsonNode.Parse(File.ReadAllText(Path.Combine(f.Root,"data/state.json")))!["characters"]![id.ToString()]!;
                Check.Equal(0L,durable["nativeExperience"]!.GetValue<long>(),"failed claim left durable balance untouched");Check.True(!durable["quests"]!["unity:1201"]!["claimed"]!.GetValue<bool>(),"failed claim left durable marker untouched");
            }
            finally{Directory.Delete(temp);}
            Check.Success(await p.Action(Op.Quest,Request(1201,"claim",13420)),"retry after storage repair");Check.Equal(70L,Own(await p.Fresh()).NativeExperience,"retry reward exactly once");
        }
        await f.Restart();await using(var p=await f.Peer()){await Login(p,"native_rollback");Check.Equal(70L,Own(await p.Select(id)).NativeExperience,"repaired commit durable");}
    }
    public static async Task ExperienceOverflow(string root)
    {
        await using var f=NewFixture(root);await f.Start();uint id;
        await using(var p=await f.Peer())id=await PrepareReady(p,"native_overflow","OverflowQuest");
        // Offline persistence boundary fixture only; quest completion was earned via real TCP callback.
        await f.Restart(state=>state["characters"]![id.ToString()]!["nativeExperience"]=long.MaxValue-69);
        await using(var p=await f.Peer())
        {
            await Login(p,"native_overflow");await p.Select(id);Check.Error(await p.Action(Op.Quest,Request(1201,"claim",13420)),"native_experience_overflow","Exp checked before state mutation");
            var own=Own(await p.Fresh());Check.Equal(long.MaxValue-69,own.NativeExperience,"overflow balance unchanged");Check.True(!own.Quests.Single(q=>q.NativeQuestId==1201).Claimed,"overflow no claimed marker");
        }
    }
    private sealed record ForgedQuestRequest:Versioned { public string QuestId {get;init;}=""; public string Action {get;init;}=""; public uint NpcId {get;init;} public int Progress {get;init;} public int KillCount {get;init;} }
}
