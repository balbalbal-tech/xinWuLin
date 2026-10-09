using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;

// Test-only driver of normal controller entry points. It never drains the main
// connection, injects an incoming packet, calls Handle/ReceiveFailure or latches
// recovery directly. Production _Process owns every incoming response.
public partial class BusinessMain
{
    internal async Task RunPathMainColdAcceptance()
    {
        string output=OS.GetEnvironment("PATH_MAIN_COLD_OUTPUT");Directory.CreateDirectory(output);
        var checks=new List<string>();var frames=new List<object>();int mismatchedFatalFrames=0;
        void Check(bool value,string label){if(!value)throw new Exception(label);checks.Add(label);GD.Print("PASS PATH_MAIN_COLD "+label);}
        async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        async Task Until(Func<bool> predicate,string label,double seconds=40)
        {double end=Time.GetTicksMsec()/1000d+seconds;while(!predicate()){if(Time.GetTicksMsec()/1000d>=end)throw new TimeoutException(label+" phase="+_pathClient?.Phase+" reason="+_pathClient?.Reason+" page="+_ui.Page+" notice="+_ui.AdventureNotice);await Frame();}Check(true,label);}
        async Task Seconds(double seconds){double end=Time.GetTicksMsec()/1000d+seconds;do{await Frame();}while(Time.GetTicksMsec()/1000d<end);}
        void Press(string name)
        {var b=_ui.FindChild(name,true,false) as Button??throw new Exception("missing_button_"+name);Check(!b.Disabled,"button_ready_"+name);b.EmitSignal(Button.SignalName.Pressed);}
        int Generation(){using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(output,"ready.json")));return d.RootElement.GetProperty("generation").GetInt32();}
        int Requests(ushort opcode)
        {using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(output,"host-trace.json")));return d.RootElement.GetProperty("events").EnumerateArray().Count(e=>e.GetProperty("kind").GetString()=="request"&&e.GetProperty("opcode").GetUInt16()==opcode);}
        string user="maincold"+Guid.NewGuid().ToString("N")[..12],password=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24));
        Authenticate(user,password,true);
        await Until(()=>_authenticated&&_adventureCatalog is{CanCreate:true},"actual_registered_catalog");
        CreateAdventureCharacter("路径"+Guid.NewGuid().ToString("N")[..6],1011,"male");
        await Until(()=>_pendingAdventureCreate is null&&_adventureCreationIntent is null&&_ui.FindChild("EnterSelectedCharacter",true,false) is Button{Disabled:false},"actual_created_character");
        Press("EnterSelectedCharacter");
        await Until(()=>_inAdventure&&_adventure.IsReady&&_pathClient?.Phase==PathClientPhase.Active,"main_negotiated_path",120);
        uint character=_selected;
        var observer=new MainColdFrameObserver{ProcessPriority=50,Observe=()=>
        {
            if(_pathClient?.Recovery==PathClientRecovery.ConnectionRequired&&!PathConnectionFaulted)mismatchedFatalFrames++;
            var p=_adventure.Player?.Position;
            frames.Add(new{frame=Engine.GetProcessFrames(),phase=_pathClient?.Phase.ToString(),reason=_pathClient?.Reason,faulted=PathConnectionFaulted,connected=_connection.Connected,selected=_selected,
                x=p?.X,z=p?.Z,clip=_adventure.Player?.CurrentClip});
        }};AddChild(observer);
        foreach(string mode in new[]{"heartbeat","command"})
        {
            await Until(()=>_pathClient is{Phase:PathClientPhase.Active,LastServerSequence:>0},mode+"_successful_prior_heartbeat_ack");
            var priorSession=_pathClient!;var socket=_connection;long inputBefore=priorSession.LastInputSequence;
            using var control=new GameConnection();Check(await control.ConnectAsync("127.0.0.1",_port),mode+"_control_connected");
            async Task<Packet> Control(ushort opcode,Versioned value,string? id=null)
            {
                id??=Guid.NewGuid().ToString("N");await control.SendAsync(opcode,value with{RequestId=id});Packet? result=null;
                await Until(()=>{while(control.Incoming.TryDequeue(out var packet))if(packet.Json<Versioned>().RequestId==id)result=packet;return result is not null;},mode+"_control_reply_"+opcode);return result!;
            }
            Check((await Control(Op.AuthLogin,new AuthRequest{Username=user,Password=password})).Json<AuthResult>().Success,mode+"_control_authenticated");
            var target=_adventureWorld!.Npcs.First(n=>n.Key=="weapons").Position;
            if(mode=="heartbeat")await Control(Op.Ping,new EmptyRequest(),"main_cold_fault_heartbeat");
            else
            {
                await Control(Op.Ping,new EmptyRequest(),"main_cold_arm_intent");
                MoveAdventure(target);Check(priorSession.LastInputSequence==inputBefore+1,mode+"_normal_move_entry_sent_intent");
            }
            await Until(()=>PathConnectionFaulted&&priorSession.Recovery==PathClientRecovery.ConnectionRequired,mode+"_real_main_inbound_cold_latched",5);
            Check(priorSession.Reason=="business_cold_reload_required"&&ReferenceEquals(socket,_connection),mode+"_new_error_bound_to_same_physical_connection");
            var held=_adventure.Player!.Position;int moves=Requests(AdventureMovementOp.Move),intents=Requests(PathMovementOp.Intent),heartbeats=Requests(PathMovementOp.Heartbeat);
            MoveAdventure(target);StopAdventureMovement();await Seconds(1.2);
            Check(_adventure.Player.Position.DistanceTo(held)<1e-6&&_adventure.Player.CurrentClip=="idle",mode+"_rendered_pose_and_idle_frozen");
            Check(Requests(AdventureMovementOp.Move)==moves&&Requests(PathMovementOp.Intent)==intents&&Requests(PathMovementOp.Heartbeat)==heartbeats,mode+"_no_legacy_or_path_resend_after_fatal");
            Check(!CanSendAdventureMovement(AdventureMovementOp.Move)&&!priorSession.Begin(_adventureMovement!),mode+"_old_authority_cannot_resume");
            LeaveCharacter();Check(PathConnectionFaulted&&ReferenceEquals(socket,_connection),mode+"_leave_retains_connection_fence");
            await Until(()=>!_leaving&&_selected==0,mode+"_real_safe_leave_reply");
            Check(_pathClient is null&&_adventure.Player is null&&PathConnectionFaulted,mode+"_role_reset_cannot_unlock");
            OnRequest(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});
            await Until(()=>_pendingSelection is null,mode+"_faulted_role_reselect_rejected");
            Check(_selected==0&&PathConnectionFaulted&&ReferenceEquals(socket,_connection),mode+"_same_socket_reselect_stays_locked");
            Logout();Check(PathConnectionFaulted&&ReferenceEquals(socket,_connection),mode+"_logout_pending_does_not_unlock");
            await Until(()=>!_authenticated&&!_logoutPending&&!ReferenceEquals(socket,_connection),mode+"_logout_reply_physically_retires_connection");
            Check(!PathConnectionFaulted&&!_connection.Connected,mode+"_new_disconnected_object_is_not_authenticated_recovery");
            int generation=Generation();File.WriteAllText(Path.Combine(output,"restart.request"),"cold-load");
            await Until(()=>Generation()>generation,mode+"_actual_host_cold_restart");
            Authenticate(user,password,false);
            await Until(()=>_authenticated&&_ui.Page=="characters",mode+"_new_socket_authenticated_again");
            OnRequest(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});
            await Until(()=>_inAdventure&&_adventure.IsReady&&_pathClient?.Phase==PathClientPhase.Active,mode+"_fresh_world_and_new_path_session",120);
            Check(!PathConnectionFaulted&&!ReferenceEquals(socket,_connection)&&!ReferenceEquals(priorSession,_pathClient),mode+"_only_new_physical_connection_and_authority_restore");
        }
        Check(mismatchedFatalFrames==0,"same_frame_recovery_never_visible_without_connection_latch");
        Logout();await Until(()=>!_authenticated&&!_logoutPending,"final_normal_logout");
        File.WriteAllText(Path.Combine(output,"client-result.json"),JsonSerializer.Serialize(new{passed=true,checks=checks.Count,labels=checks,mismatchedFatalFrames,frames,
            scope="actual Godot BusinessMain production receive loop and strict Op.Result dispatch over real TCP, normal controller register/create/select/move/leave/logout/login entrypoints; no reflected fields, no injected inbound packets, no direct Handle/ReceiveFailure/latch calls; headless, not pointer-driven UI or rendered visual acceptance"},new JsonSerializerOptions{WriteIndented=true}));
        File.WriteAllText(Path.Combine(output,"stop.request"),"complete");GD.Print("PATH_MAIN_COLD_PASS checks="+checks.Count);
    }
}
internal sealed partial class MainColdFrameObserver:Node
{
    internal Action? Observe;
    public override void _Process(double delta)=>Observe?.Invoke();
}
