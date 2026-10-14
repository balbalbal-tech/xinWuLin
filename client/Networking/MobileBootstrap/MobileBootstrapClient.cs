using System.Collections.Concurrent;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
using LegacyPacket = Jianxia2.Shared.Packet;

namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileBootstrapPhase { Disconnected,Connected,Authenticated,Selecting,Loading,AwaitingEnter,InMap,Leaving,Failed }

/// <summary>Production, Godot-free owner for the explicit NEW decompressed
/// mobile-bootstrap profile. Its profile never changes on a live connection.
/// It does not simulate map rendering, authentication, a Host or source GS.</summary>
public sealed class MobileBootstrapClient : IDisposable
{
    public const string ExpectedRuntimeMode="gs-business-lua55-mobile-decompressed-bootstrap-v1";
    public GameConnection Connection { get; }=new();
    public MobileBootstrapPhase Phase { get; private set; }=MobileBootstrapPhase.Disconnected;
    public string Failure { get; private set; }="";
    public long ScopeEpoch { get; private set; }
    public PlayerLoadMap? LoadingMap { get; private set; }
    public PlayerEnterMap? EnteredMap { get; private set; }
    public ObjGuid HeroGuid=>EnteredMap?.HeroGuid??default;
    public IReadOnlyDictionary<ObjGuid,CreateObjectMessage> Objects=>_objects;
    public readonly ConcurrentQueue<LegacyPacket> ControlReplies=new();
    public IReadOnlyList<ushort> ObservedOpcodes=>_observed;
    public long CreateCount { get; private set; }
    public long RemoveCount { get; private set; }
    public long LoadCount { get; private set; }
    private readonly Dictionary<ObjGuid,CreateObjectMessage> _objects=[];
    private readonly Dictionary<string,ushort> _pending=[];
    private readonly List<ushort> _observed=[];
    private uint _selectingCharacter;
    private bool _selectionAccepted;
    public async Task<bool> ConnectAsync(string host,int port)
    {
        RetireScope();_pending.Clear();ClearControlReplies();Failure="";
        bool result=await Connection.ConnectAsync(host,port);
        Phase=result?MobileBootstrapPhase.Connected:MobileBootstrapPhase.Disconnected;return result;
    }
    public string SendControl(ushort opcode,Versioned value)
    {
        if(!Connection.Connected||Phase==MobileBootstrapPhase.Failed)throw new InvalidOperationException("mobile_client_not_connected");
        if(!ControlInboundRequest(opcode))throw new InvalidOperationException("mobile_client_profile_forbids_request");
        if(_pending.Count>=32)throw new InvalidOperationException("mobile_client_pending_capacity");
        string id=value.RequestId.Length==0?Guid.NewGuid().ToString("N"):value.RequestId;
        if(!_pending.TryAdd(id,opcode))throw new InvalidOperationException("mobile_client_duplicate_pending_id");
        if(opcode==Op.CharacterSelect)
        {
            if(value is not CharacterSelectRequest select||Phase!=MobileBootstrapPhase.Authenticated)
            {_pending.Remove(id);throw new InvalidOperationException("mobile_client_selection_phase");}
            RetireScope();_selectingCharacter=select.CharacterId;_selectionAccepted=false;Phase=MobileBootstrapPhase.Selecting;
        }
        else if(opcode is Op.CharacterLeave or Op.Logout)
        {RetireScope();Phase=MobileBootstrapPhase.Leaving;}
        _=Connection.SendAsync(opcode,value with{RequestId=id});return id;
    }
    public void Pump()
    {
        if(Connection.Notices.TryDequeue(out _))
        {RetireScope();_pending.Clear();ClearControlReplies();Phase=MobileBootstrapPhase.Disconnected;return;}
        while(Phase!=MobileBootstrapPhase.Failed&&Connection.Incoming.TryDequeue(out var packet))
        {
            if(_observed.Count==4096)_observed.RemoveAt(0);_observed.Add(packet.Opcode);
            try
            {
                if(ControlOutboundReply(packet.Opcode)){HandleControl(packet);continue;}
                if(Phase==MobileBootstrapPhase.Leaving)continue; // Locally retired scope, no resurrection.
                HandleWorld(new(packet.Opcode,packet.Payload));
            }
            catch(Exception e)when(e is ProtocolException or System.Text.Json.JsonException or InvalidDataException or InvalidOperationException)
            {Fail(e is ProtocolException?"mobile_world_invalid_payload":e.Message);}
        }
    }
    private static T ReadControl<T>(LegacyPacket packet) where T:Versioned
    {
        var value=packet.Json<T>();
        // Nullable annotations do not validate JSON. Reject malformed envelope
        // metadata before dictionary lookup or any field dereference.
        if(value.Version!=1||value.RequestId is null||value.RequestId.Length>64||
            value.RequestId.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c is not('_' or '-' or '.')))
            throw new InvalidDataException("mobile_control_metadata_invalid");
        return value;
    }
    private void HandleControl(LegacyPacket packet)
    {
        switch(packet.Opcode)
        {
            case Op.AuthResult:
                var auth=ReadControl<AuthResult>(packet);
                if(!_pending.Remove(auth.RequestId,out var authOp)||authOp is not(Op.AuthLogin or Op.AuthRegister or Op.AuthResume))return;
                if(auth.RuntimeMode!=ExpectedRuntimeMode){Fail("mobile_runtime_profile_mismatch");return;}
                if(auth.Success){RetireScope();ClearControlReplies();Phase=MobileBootstrapPhase.Authenticated;}
                break;
            case Op.Result:
            case Op.Pong:
                var result=ReadControl<ActionResult>(packet);
                if(result.RequestId.Length==0&&result.Error=="session_replaced"){Fail("mobile_session_replaced");return;}
                if(!_pending.Remove(result.RequestId,out var requestOp)||requestOp!=result.RequestOpcode)return;
                if(requestOp==Op.CharacterSelect)
                {
                    if(Phase!=MobileBootstrapPhase.Selecting)return;
                    _selectionAccepted=result.Success;
                    if(!result.Success){RetireScope();Phase=MobileBootstrapPhase.Authenticated;}
                }
                if(requestOp==Op.CharacterLeave&&result.Success){RetireScope();Phase=MobileBootstrapPhase.Authenticated;}
                if(requestOp==Op.Logout&&result.Success){RetireScope();ClearControlReplies();Phase=MobileBootstrapPhase.Connected;}
                break;
            case Op.CharacterListResult:
                var list=ReadControl<CharacterListResult>(packet);if(!_pending.Remove(list.RequestId,out var listOp)||listOp!=Op.CharacterList)return;break;
            case AdventureOp.CreationCatalog:
                var catalog=ReadControl<AdventureCreationCatalog>(packet);if(!_pending.Remove(catalog.RequestId,out var catOp)||catOp!=AdventureOp.CreationCatalogRequest)return;break;
            case AdventureOp.CreateResult:
                var created=ReadControl<AdventureCreateResult>(packet);if(!_pending.Remove(created.RequestId,out var createOp)||createOp!=AdventureOp.Create)return;break;
            default:throw new InvalidDataException("mobile_control_opcode_unavailable");
        }
        if(ControlReplies.Count>=64)throw new InvalidOperationException("mobile_control_reply_capacity");
        ControlReplies.Enqueue(packet);
    }
    private void HandleWorld(MobilePacket packet)
    {
        switch(packet.Opcode)
        {
            case 44:
                var load=MobileWorldCodec.DecodeLoadMap(packet);
                if(Phase!=MobileBootstrapPhase.Selecting||!_selectionAccepted||load.HeroGuid.TypeId!=11||
                    load.HeroGuid.Uid!=_selectingCharacter||load.InstanceGuid.MapId!=25)
                    throw new InvalidDataException("mobile_load_owner_or_phase");
                LoadingMap=load;Phase=MobileBootstrapPhase.Loading;LoadCount++;return;
            case 42:
                var enter=MobileWorldCodec.DecodeEnterMap(packet);
                if(Phase!=MobileBootstrapPhase.AwaitingEnter||LoadingMap is not{} expected||
                    enter.HeroGuid!=expected.HeroGuid||enter.InstanceGuid!=expected.InstanceGuid)
                    throw new InvalidDataException("mobile_enter_owner_or_phase");
                EnteredMap=enter;Phase=MobileBootstrapPhase.InMap;return;
            case 82:
                if(Phase!=MobileBootstrapPhase.InMap||EnteredMap is null)throw new InvalidDataException("mobile_create_before_enter");
                var obj=MobileWorldCodec.DecodeCreateObject(packet,HeroGuid);
                if(obj.Body is PlayerCreateBody&&obj.Guid!=HeroGuid)throw new InvalidDataException("mobile_dynamic_player_membership_unsupported");
                if(_objects.ContainsKey(obj.Guid))throw new InvalidDataException("mobile_duplicate_create");
                if(_objects.Count>=2)throw new InvalidDataException("mobile_bootstrap_entity_capacity");
                if(obj.Body.Locatable.InstanceGuidConsumedDiscarded!=EnteredMap.InstanceGuid)
                    throw new InvalidDataException("mobile_object_instance_scope");
                _objects.Add(obj.Guid,obj);CreateCount++;return;
            case 83:
                if(Phase!=MobileBootstrapPhase.InMap)throw new InvalidDataException("mobile_remove_outside_map");
                var removed=MobileWorldCodec.DecodeRemoveObject(packet);
                if(_objects.Remove(removed))RemoveCount++;return;
            case 43:
                var leave=MobileWorldCodec.DecodeLeaveMap(packet);
                if(EnteredMap is null||leave.HeroGuid!=HeroGuid||leave.InstanceGuid!=EnteredMap.InstanceGuid)
                    throw new InvalidDataException("mobile_leave_scope");
                RetireScope();Phase=MobileBootstrapPhase.Authenticated;return;
            default:throw new InvalidDataException("mobile_profile_forbids_world_opcode");
        }
    }
    // Called by a real renderer after load, or explicitly by the headless asset-
    // ready test adapter. The captured epoch prevents an old loader callback.
    public bool CompleteMapLoad(long expectedScopeEpoch)
    {
        if(Phase!=MobileBootstrapPhase.Loading||LoadingMap is null||expectedScopeEpoch!=ScopeEpoch)return false;
        var ready=MobileWorldCodec.EncodeLoadMapFinish();Phase=MobileBootstrapPhase.AwaitingEnter;
        _=Connection.SendPacketAsync(new(ready.Opcode,ready.Payload));return true;
    }
    private void RetireScope()
    {ScopeEpoch++;LoadingMap=null;EnteredMap=null;_objects.Clear();_selectionAccepted=false;_selectingCharacter=0;}
    private void Fail(string reason)
    {Failure=reason;RetireScope();_pending.Clear();ClearControlReplies();Phase=MobileBootstrapPhase.Failed;Connection.Disconnect(false);}
    private void ClearControlReplies(){while(ControlReplies.TryDequeue(out _)){} }
    private static bool ControlInboundRequest(ushort op)=>op is Op.AuthRegister or Op.AuthLogin or Op.AuthResume or Op.Logout or
        Op.CharacterList or Op.CharacterSelect or Op.CharacterLeave or Op.Ping or AdventureOp.CreationCatalogRequest or AdventureOp.Create;
    private static bool ControlOutboundReply(ushort op)=>op is Op.AuthResult or Op.Result or Op.Pong or Op.CharacterListResult or
        AdventureOp.CreationCatalog or AdventureOp.CreateResult;
    public void Dispose(){RetireScope();_pending.Clear();ClearControlReplies();Connection.Dispose();Phase=MobileBootstrapPhase.Disconnected;}
}
