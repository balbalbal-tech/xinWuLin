using Godot;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private Action<Exception>? _connectionKeepaliveProbeFailure;
    internal void WriteConnectionKeepaliveProbeFailure(Exception error)=>_connectionKeepaliveProbeFailure?.Invoke(error);
    internal async Task RunConnectionKeepaliveProbe()
    {
        string output=OS.GetEnvironment("CONNECTION_KEEPALIVE_OUTPUT");
        if(output.Length==0)throw new InvalidOperationException("isolated_output_required");Directory.CreateDirectory(output);
        var checks=new List<string>();
        void Report(bool passed,string error="")=>File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed,checks=checks.Count,labels=checks,error,
            productionReadyAndProcess=true,featureEnabledByQa=false,actualHostTcp=true,headless=true,gpuVisual=false,connectionDiagnostic=_lastConnectionDiagnostic},new JsonSerializerOptions{WriteIndented=true}));
        _connectionKeepaliveProbeFailure=e=>Report(false,e.GetType().Name+":"+e.Message);
        void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);checks.Add(label);GD.Print("PASS BUSINESS_KEEPALIVE "+label);}
        async Task Until(Func<bool> done,string label,int seconds=40)
        {
            long until=System.Environment.TickCount64+seconds*1000;
            while(!done()) { if(System.Environment.TickCount64>=until)throw new TimeoutException(label+";view="+_adventure.Phase+";travel="+_travelState?.Phase+";notice="+_ui.AdventureNotice);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame); }
        }
        using var info=JsonDocument.Parse(File.ReadAllText(OS.GetEnvironment("CONNECTION_KEEPALIVE_INFO")));
        _port=info.RootElement.GetProperty("port").GetInt32();uint cityId=info.RootElement.GetProperty("cityId").GetUInt32(),fieldId=info.RootElement.GetProperty("fieldId").GetUInt32();
        string control=OS.GetEnvironment("CONNECTION_KEEPALIVE_CONTROL");
        const string password="KeepaliveLocalFixtureOnly";
        Check(!_connection.Connected&&_keepalive.Pending is null,"normal_ready_disconnected_no_ping");
        Authenticate("keepalivecity","deliberatelywrong",false);
        await Until(()=>_connection.Connected&&!_authPending,"failed_login_connected");await Until(()=>_keepalive.AckCount>=2,"pre_auth_independent_pongs");
        Check(!_authenticated&&_pending.Count==0,"pre_auth_keepalive_no_business_pending");
        var retired=_connection;long oldGeneration=_connectionGeneration;
        Authenticate("keepalivecity",password,false);await Until(()=>_authenticated&&_keepalive.AckCount>=2,"normal_auth_list_pongs");
        Check(!ReferenceEquals(retired,_connection)&&_connectionGeneration>oldGeneration&&_selected==0,"reauthentication_new_connection_owner");
        Check(_ui.FindChild("EnterSelectedCharacter",true,false) is Button{Disabled:false},"normal_character_ui_remains_enabled");
        OnRequest(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=cityId});
        await Until(()=>_inAdventure&&_adventureMovement?.GsMap==100&&_keepalive.AckCount>=3,"normal_city_connection");
        await Until(()=>AdventureGameplayReady,"normal_city_loaded_ready",120);
        Check(_adventure.Map?.MapId==10025&&_travelState is{Phase:"ready"},"actual_city_loading_and_ready_preserved");
        long before=_keepalive.AckCount;await Until(()=>_keepalive.AckCount>=before+2,"city_stable_pongs");
        Check(_authenticated&&_selected==cityId&&AdventureGameplayReady,"city_pongs_do_not_change_gameplay_owner");
        LeaveCharacter();await Until(()=>_selected==0&&!_leaving,"leave_character");before=_keepalive.AckCount;await Until(()=>_keepalive.AckCount>before,"list_after_leave");
        Check(_authenticated&&_ui.FindChild("EnterSelectedCharacter",true,false) is Button{Disabled:false},"leave_list_controls_stay_enabled");
        Logout();await Until(()=>!_authenticated&&!_logoutPending&&!_connection.Connected,"logout");
        Check(_keepalive.Pending is null,"logout_retires_ping");
        Authenticate("keepalivefield",password,false);await Until(()=>_authenticated,"field_login");
        OnRequest(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=fieldId});
        await Until(()=>_inAdventure&&_adventureMovement?.GsMap==105,"normal_field_select");await Until(()=>AdventureGameplayReady,"normal_field_loaded_ready",120);
        before=_keepalive.AckCount;await Until(()=>_keepalive.AckCount>=before+2,"field_independent_pongs");
        Check(_adventure.Map?.MapId==10008&&!FactionTravelAllowsOpcode(Op.Ping),"field_business_gate_still_blocks_general_ping");
        Check(_selected==fieldId&&AdventureGameplayReady&&CanSendAdventureMovement(AdventureMovementOp.Move),"field_normal_move_command_still_allowed");
        File.WriteAllText(control,"drop_pong");await Until(()=>_keepalive.Pending is not null,"drop_first_ping");
        string staleId=_keepalive.Pending!.RequestId;long start=System.Environment.TickCount64;long worldSequence=_adventureWorld!.Sequence;
        await Until(()=>_keepalive.Attempts==2,"single_bounded_retry",8);
        Check(_keepalive.Pending?.RequestId==staleId&&_keepalive.Attempts==2,"retry_same_id_one_inflight");
        Check(_adventureWorld!.Sequence>worldSequence&&_authenticated,"business_traffic_continues_but_cannot_ack_ping");
        Check(!_pending.Values.Any(p=>p.Opcode==Op.Ping)&&CanSendAdventureMovement(AdventureMovementOp.Move),"pending_ping_does_not_disable_normal_commands");
        var lost=_connection;await Until(()=>!_connection.Connected&&!_authenticated,"dropped_ack_timeout",8);
        Check(System.Environment.TickCount64-start<12000&&_lastConnectionDiagnostic.Contains("reason=keepalive_ack_timeout",StringComparison.Ordinal),"bounded_timeout_has_safe_diagnostic");
        File.WriteAllText(control,"pass");Authenticate("keepalivecity",password,false);await Until(()=>_authenticated&&_keepalive.AckCount>=1,"reconnect_after_timeout");
        File.WriteAllText(control,"drop_pong");await Until(()=>_keepalive.Pending is not null,"new_ping_owner");var current=_keepalive.Pending!;
        var oldPacket=new Packet(Op.Pong,WireJson.Encode(new ActionResult{RequestId=staleId,RequestOpcode=Op.Ping,Success=true}));
        lost.Incoming.Enqueue(oldPacket);_connection.Incoming.Enqueue(oldPacket);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        Check(_keepalive.Pending==current&&_authenticated,"late_old_socket_and_id_cannot_release_new_ping");
        File.WriteAllText(control,"pass");await Until(()=>_keepalive.Pending is null,"retry_restores_current_ack",8);
        Logout();await Until(()=>!_authenticated&&!_logoutPending,"final_logout");Check(_keepalive.Pending is null,"final_logout_clean");
        Report(true);GD.Print("BUSINESS_KEEPALIVE_PASS checks="+checks.Count);
    }
}
