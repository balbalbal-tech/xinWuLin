using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Runs in the real Godot controller with authenticated scripted TCP fixtures.
    // Every negative is a coherent opposite-branch envelope, not malformed JSON.
    internal async Task RunFemaleStoryControllerAcceptance()
    {
        var cases=new List<string>();
        void Check(bool value,string name){if(!value)throw new InvalidDataException(name);cases.Add(name);GD.Print("PASS FEMALE_STORY_CONTROLLER "+name);}
        async Task Until(Func<bool> predicate)
        {var end=DateTime.UtcNow.AddSeconds(10);while(!predicate()){if(DateTime.UtcNow>=end)throw new TimeoutException("female_story_controller_timeout");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}}
        StarterStoryState Story(string gender,long revision,bool common=false)
        {
            var route=new (int Id,string From,string To)[]{(261,"yesou","yesou"),(262,"yesou","weapons"),(263,"weapons","weapons"),
                (gender=="female"?265:264,"weapons",gender=="female"?"womens-clothing":"mens-clothing"),
                (gender=="female"?267:266,gender=="female"?"womens-clothing":"mens-clothing","accessories"),
                (268,"accessories","medicine"),(269,"medicine","general-store"),(270,"general-store","yesou"),(271,"yesou","city-guard"),(272,"city-guard","martial-teacher")};
            var tasks=(common?route.Take(3):route).Select(t=>new StarterStoryTaskState(t.Id,"源任务"+t.Id,t.From,t.To,false,false,true,true,false,"","not_accepted",["原任务测试页"],[])).ToArray();
            return new(1,1,revision,1,0,0,64,0,1000,0,0,tasks,[],0,
                common?StarterStoryEnvelope.Catalog:gender=="female"?StarterStoryEnvelope.FemaleCityCatalog:StarterStoryEnvelope.CityCatalog,
                common?"new-original-starter261-263-atomic-v1":gender=="female"?"new-original-female-citytour265-272-unopened-rewards-v2":"new-original-citytour264-272-unopened-rewards-v1");
        }
        StarterStoryReply Reply(string id,ushort opcode,string gender,long revision,string view="",string npc="weapons",bool common=false)
        {
            var state=Story(gender,revision,common);
            return new(){RequestId=id,RequestOpcode=opcode,Enabled=true,Accepted=true,Saved=true,State=state,
                SwitchPolicy=common?"new-explicit-starter261-263-enable-v1":"new-explicit-starter261-272-enable-v1",
                Menu=view=="npc"?new(new string('c',64),1,1,revision,npc,npc=="yesou"?"野叟":"武器店老板",npc=="yesou"?24849u:24834u,npc=="yesou"?1116u:1438u,DateTimeOffset.UtcNow.AddMinutes(2).ToUnixTimeMilliseconds(),state.Tasks):null,
                InventoryContext=view=="inventory"?new(new string('d',64),1,1,revision,DateTimeOffset.UtcNow.AddMinutes(2).ToUnixTimeMilliseconds()):null};
        }
        void Inject(StarterStoryReply reply,bool changed=false)
        {_connection.Incoming.Enqueue(new(changed?StarterStoryOp.Changed:StarterStoryOp.Reply,WireJson.Encode(reply)));_Process(0);}
        foreach(string gender in new[]{"male","female"})
        {
            string opposite=gender=="male"?"female":"male";
            var player=new AdventurePlayerSummary{CharacterId=1,CharacterGeneration=1,Revision=1,AppearanceId=gender=="female"?10212u:1011u,Gender=gender,Hp=100,MaxHp=100,
                PolicyId=gender=="female"?AdventureEnvelope.FemaleCreationPolicy:AdventureEnvelope.CreationPolicy,PolicyVersion=gender=="female"?2:1,PolicySha256=new string('a',64)};
            var actor=new BusinessActorState{CharacterId=1,Generation=1,Revision=1,Name="剧情分支控制器",Level=1,GsMap=100,X=1450,Y=2805,Adventure=player};
            var movement=new AdventureMovementState{CharacterId=1,CharacterGeneration=1,PositionRevision=1,Session=new string('b',32),PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash,
                GsMap=100,ClientMap=10025,XQ16=1450*65536L,YQ16=2805*65536L,Position=new(75.316f,0,78.8006f),Destination=new(75.316f,0,78.8006f),Saved=true,Speed=4};
            using var peer=new UiScriptedPeer();_port=peer.Port;
            Authenticate("branchfixture"+gender,"explicit-local-fixture",false);await peer.Accept();var auth=(await peer.Read(Op.AuthLogin)).Json<AuthRequest>();
            await peer.Send(Op.AuthResult,new AuthResult{RequestId=auth.RequestId,RuntimeMode="gs-business-lua55-online-v1",Success=true,Username="branchfixture"+gender,
                Characters=[new(){Id=1,Name=actor.Name,Archetype="adventure",MapId=100,Gender=gender,AppearanceId=player.AppearanceId}]});
            var catalog=(await peer.Read(AdventureOp.CreationCatalogRequest)).Json<EmptyRequest>();
            await peer.Send(AdventureOp.CreationCatalog,new AdventureCreationCatalog{RequestId=catalog.RequestId,Enabled=true,CanCreate=true,MaximumCharacters=4,OwnedCharacters=1,
                PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new string('a',64),Choices=[new(1011,"male","男侠"),new(10212,"female","女侠",AdventureEnvelope.FemaleCreationPolicy,2,new string('f',64))]});
            await Until(()=>_adventureCatalog is not null);
            OnRequest(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=1});var select=(await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
            await peer.Send(Op.Result,new ActionResult{RequestId=select.RequestId,RequestOpcode=Op.CharacterSelect,Success=true});await peer.Send(BusinessOp.State,actor);
            var move=(await peer.Read(AdventureMovementOp.StateRequest)).Json<EmptyRequest>();
            var events=(await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>();await peer.Send(BusinessOp.EventsPage,new BusinessEventsPage{RequestId=events.RequestId,CharacterId=1});
            await peer.Send(AdventureMovementOp.Reply,new AdventureMovementReply{RequestId=move.RequestId,RequestOpcode=AdventureMovementOp.StateRequest,Accepted=true,State=movement});
            var world=(await peer.Read(AdventureOp.WorldRequest)).Json<EmptyRequest>();var initial=(await peer.Read(StarterStoryOp.StateRequest)).Json<EmptyRequest>();
            await peer.Send(AdventureOp.World,new AdventureWorldState{RequestId=world.RequestId,CharacterId=1,CharacterGeneration=1,Sequence=1,PolicyId=movement.PolicyId,PolicyVersion=1,NavigationSha256=movement.NavigationSha256,
                GsMap=100,ClientMap=10025,MapName="泉州",Saved=true,Self=player,Movement=movement,Npcs=[new("weapons","武器店老板","npc_10069",new(54.6072998046875f,0,47.74769973754883f),180,true,true),new("yesou","野叟","npc_10045",new(74.41600036621094f,0,79.4822998046875f),270,true,true)]});
            await Until(()=>_adventureWorld is not null);
            Inject(Reply(initial.RequestId,StarterStoryOp.StateRequest,gender,1,common:true));
            Check(_pendingStarterStory is null&&_starterStoryReply?.State?.SourceCatalogSha256==StarterStoryEnvelope.Catalog,gender+" accepts common261-263 source");
            foreach(string npc in new[]{"weapons","yesou"})
            {
                OpenStarterNpc(npc);var stateRequest=(await peer.Read(StarterStoryOp.StateRequest)).Json<EmptyRequest>();
                var held=_starterStoryReply;var bad=Reply(stateRequest.RequestId,StarterStoryOp.StateRequest,opposite,2);
                Check(StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,WireJson.Encode(bad)),out _),gender+" coherent opposite state passes standalone schema at "+npc);
                Inject(bad);Check(_pendingStarterStory?.Id==stateRequest.RequestId&&_pending.ContainsKey(stateRequest.RequestId)&&ReferenceEquals(_starterStoryReply,held),gender+" rejects opposite state without retiring pending at "+npc);
                Inject(Reply(stateRequest.RequestId,StarterStoryOp.StateRequest,gender,2));var open=(await peer.Read(StarterStoryOp.Open)).Json<StarterStoryOpenRequest>();
                held=_starterStoryReply;bad=Reply(open.RequestId,StarterStoryOp.Open,opposite,3,"npc",npc);
                Check(StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,WireJson.Encode(bad)),out _),gender+" coherent opposite menu passes standalone schema at "+npc);
                Inject(bad);Check(_pendingStarterStory?.Id==open.RequestId&&_pending.ContainsKey(open.RequestId)&&ReferenceEquals(_starterStoryReply,held),gender+" rejects opposite menu without UI acquisition at "+npc);
                Inject(Reply(open.RequestId,StarterStoryOp.Open,gender,2,"npc",npc));Check(_pendingStarterStory is null&&_starterStoryReply?.Menu?.NpcKey==npc,gender+" matching menu accepted at "+npc);
                CloseStarterStory(false);
            }
            OpenStarterInventory();var inventory=(await peer.Read(StarterStoryOp.StateRequest)).Json<EmptyRequest>();var prior=_starterStoryReply;
            var wrong=Reply(inventory.RequestId,StarterStoryOp.StateRequest,opposite,3,"inventory");
            Check(StarterStoryEnvelope.TryReply(new(StarterStoryOp.Reply,WireJson.Encode(wrong)),out _),gender+" coherent opposite inventory passes standalone schema");
            Inject(wrong);Check(_pendingStarterStory?.Id==inventory.RequestId&&ReferenceEquals(prior,_starterStoryReply),gender+" rejects opposite inventory while keeping owner pending");
            Inject(Reply(inventory.RequestId,StarterStoryOp.StateRequest,gender,2,"inventory"));Check(_pendingStarterStory is null&&_starterStoryReply?.InventoryContext is not null,gender+" matching inventory accepted");
            prior=_starterStoryReply;wrong=Reply("",StarterStoryOp.Changed,opposite,3,"inventory");
            Check(StarterStoryEnvelope.TryReply(new(StarterStoryOp.Changed,WireJson.Encode(wrong)),out _),gender+" coherent opposite unsolicited update passes standalone schema");
            Inject(wrong,true);Check(ReferenceEquals(prior,_starterStoryReply)&&_pendingStarterStory is null,gender+" rejects opposite unsolicited inventory update");
            Inject(Reply("",StarterStoryOp.Changed,gender,3,"inventory"),true);Check(_starterStoryReply?.State?.Revision==3,gender+" matching unsolicited update accepted");
            ConnectionLost("boundary fixture complete");
        }
        var report=JsonSerializer.Serialize(new{success=true,count=cases.Count,cases,scope="Godot production controller, authenticated scripted TCP fixtures and coherent opposite-branch inbound queue cases; no real gameplay execution claim"},new JsonSerializerOptions{WriteIndented=true});
        string output=OS.GetEnvironment("FEMALE_STORY_CONTROLLER_REPORT");if(output.Length>0)File.WriteAllText(output,report+"\n");GD.Print(report);
    }
}
