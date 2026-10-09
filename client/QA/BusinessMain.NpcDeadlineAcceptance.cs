using Godot;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal async Task RunNpcDeadlineAcceptance()
    {
        int checks=0;
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks++;GD.Print("PASS NPC_DEADLINE "+name);}
        void Setup(ushort op,string id="old")
        {
            CloseStarterStory(false);_pending.Clear();_selected=7;_authenticated=true;_inAdventure=true;_leaving=false;
            _cachedBusinessState=new(){CharacterId=7,Generation=1,Revision=9,Level=1};_ui.ShowAdventureWorld(_cachedBusinessState);
            _adventureMovement=new(){CharacterId=7,CharacterGeneration=1,Session="movement",PositionRevision=8,Moving=false,Saved=true,
                GsMap=100,ClientMap=10025,PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash};
            // The published travel gate requires a current descriptor even when
            // travel is disabled. This legacy deadline fixture omitted it.
            _travelState=new(){CharacterId=7,Generation=1,PlayerRevision=9,ActorRevision=9,Enabled=false,Saved=true,Phase="disabled",GsMap=100,ClientMap=10025,
                ProfileId=AdventureEnvelope.MovementPolicy,ProfileRevision=1,ProfileSemanticSha256=FactionTravelContract.QuanzhouSemanticSha256,
                NavigationSha256=AdventureEnvelope.NavigationHash,MovementSession="movement",MapEpoch="initial"};
            _adventureWorld=new(){Npcs=[new("yesou","野叟","",new Vec3(0,0,0),0,true,true)]};
            _starterStoryView="npc";
            _pendingStarterStory=new(id,op,_starterStoryEpoch,7,1,"movement",8,9,"","yesou",Time.GetTicksMsec());
            _pending[id]=new(op,_connectionGeneration,_authenticationGeneration,7);_ui.SetStarterStoryBusy(true);
        }
        void Late(ushort op,string id="old") => HandleStarterStoryPacket(new(StarterStoryOp.Reply,WireJson.Encode(new StarterStoryReply{RequestId=id,RequestOpcode=op,Code="starter_session_stale",Saved=true})));
        foreach(ushort op in new[]{StarterStoryOp.StateRequest,StarterStoryOp.Open,StarterStoryOp.Accept,StarterStoryOp.Finish,StarterStoryOp.TeacherOther,StarterStoryOp.TeamCreate})
        {
            Setup(op);var held=_pendingStarterStory;
            ProcessStarterStory();Check(ReferenceEquals(held,_pendingStarterStory),"before_deadline_keeps_owner_"+op);
            _pendingStarterStory=_pendingStarterStory! with{Sent=unchecked(Time.GetTicksMsec()-5000)};
            ProcessStarterStory();Check(_pendingStarterStory is null&&_pending.Count==0&&_starterStoryView=="","deadline_retires_without_result_"+op);
            Late(op);Check(_pendingStarterStory is null&&_starterStoryView=="","late_reply_cannot_reopen_"+op);
            Setup(StarterStoryOp.StateRequest,"new");var newer=_pendingStarterStory;long epoch=_starterStoryEpoch;
            Late(op);Check(ReferenceEquals(newer,_pendingStarterStory)&&_starterStoryEpoch==epoch&&_pending.ContainsKey("new"),"old_serial_cannot_close_new_request_"+op);
        }
        Setup(StarterStoryOp.StateRequest,"journal");_starterStoryView="journal";CloseStarterStory(false);
        Setup(StarterStoryOp.Open,"new-npc");var npcAfterJournal=_pendingStarterStory;Late(StarterStoryOp.StateRequest,"journal");
        Check(ReferenceEquals(npcAfterJournal,_pendingStarterStory)&&_starterStoryView=="npc","retired_journal_state_cannot_replace_new_npc_owner");
        Setup(StarterStoryOp.Open);CloseStarterStory(false);Late(StarterStoryOp.Open);Check(_starterStoryView==""&&_pendingStarterStory is null,"explicit_close_stays_closed");
        Setup(StarterStoryOp.Open);_adventureMovement=_adventureMovement! with{Moving=true};StarterStoryMovementObserved();Late(StarterStoryOp.Open);Check(_starterStoryView==""&&_pendingStarterStory is null,"walkaway_stays_closed");
        Setup(StarterStoryOp.Finish);var original=_pendingStarterStory;OpenStarterNpc("yesou");OpenStarterNpc("yesou");Check(ReferenceEquals(original,_pendingStarterStory)&&_pending.Count==1,"duplicate_click_does_not_replace_inflight_choice");
        using(var listener=new TcpListener(IPAddress.Loopback,0))
        {
            listener.Start();var accept=listener.AcceptTcpClientAsync();Check(await _connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"real_tcp_connected");
            using var peer=await accept;Setup(StarterStoryOp.Finish);
            _pendingStarterStory=_pendingStarterStory! with{Sent=unchecked(Time.GetTicksMsec()-5000)};ProcessStarterStory();
            await Task.Delay(150);Check(peer.Available==0,"deadline_never_resends_choice_on_real_tcp");
            OpenStarterNpc("yesou");using var limit=new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var packet=await FrameCodec.ReadAsync(peer.GetStream(),limit.Token);
            Check(packet?.Opcode==StarterStoryOp.StateRequest,"reopen_fetches_authoritative_state_first");
            var newOwner=_pendingStarterStory;Late(StarterStoryOp.Finish);
            Check(ReferenceEquals(newOwner,_pendingStarterStory),"late_mutation_reply_preserves_reopened_tcp_request");
            CloseStarterStory(false);_connection.Disconnect(false);
        }
        GD.Print("NPC_DEADLINE_PASS checks="+checks);
    }
}
