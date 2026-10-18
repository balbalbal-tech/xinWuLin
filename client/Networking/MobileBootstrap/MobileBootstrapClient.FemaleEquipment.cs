using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileFemaleEquipmentLoadState { Unknown,Loading,Ready,Error }
public sealed record MobileFemaleEquipmentSnapshot(MobileFemaleEquipmentLoadState State,MobileFemaleEquipmentState? Value,string Error);
public sealed partial class MobileBootstrapClient
{
    public bool EnableFemaleEquipment{get;}
    private bool _femaleEquipmentAccepted,_femaleEquipmentSending;
    private string? _femaleEquipmentPending;
    private ushort _femaleEquipmentOpcode;
    private New_OrdinaryObject? _femaleEquipmentContactNpc;
    private object? _femaleEquipmentContactCreation;
    private New_OrdinaryRenderScope? _femaleEquipmentContactScope;
    private MobileFemaleEquipmentState? _femaleEquipmentValue;
    private MobileFemaleEquipmentLoadState _femaleEquipmentState;
    private string _femaleEquipmentError="";
    private CancellationTokenSource _femaleEquipmentCancellation=new();
    public bool FemaleEquipmentAccepted=>EnableFemaleEquipment&&FemaleProfileAccepted&&_femaleEquipmentAccepted;
    public bool EquipmentInventoryEnabled=>EnableEquipmentPreview||FemaleEquipmentAccepted;
    public bool HasOrdinaryNpcPresentation=>EnableOrdinaryCreature||FemaleEquipmentAccepted;
    public bool CanUseFemaleEquipment=>FemaleEquipmentAccepted&&WorldOwnerCurrent&&Phase==MobileBootstrapPhase.InMap&&
        Connection.Connected&&Presentation.Hero is {AppearanceId:10212,Gender:"female",IsDead:false,Hp:>0}&&EquipmentState is {Active:true,FemaleDomain:true};
    private bool FemaleEquipmentIdle=>CanMutateLivingHero&&Presentation.Hero is {IsDead:false,Hp:>0}&&RepeatedPath is {ActiveOperation:null,Motion.Moving:false}&&MovementWritesCompleted&&!MovementWritesFailed;
    public MobileFemaleEquipmentSnapshot FemaleEquipment=>new(_femaleEquipmentState,_femaleEquipmentValue,_femaleEquipmentError);
    // Only the old admitted connection/scope prefix before its lifecycle reply.
    // Keep one correlated control identity, not a live inventory or contact capability.
    private sealed record FemaleEquipmentRetiredPrefix(long Connection,long Epoch,ObjGuid Hero,string? RequestId,ushort RequestOpcode,ObjGuid Remote);
    private FemaleEquipmentRetiredPrefix? _femaleEquipmentRetiredPrefix;
    private FemaleEquipmentRetiredPrefix? CaptureFemaleEquipmentLeavingPrefix()
    {
        if(FemaleRetiredPrefixCurrent&&_femaleEquipmentRetiredPrefix is {} held)return held with{Epoch=ScopeEpoch};
        return FemaleEquipmentAccepted&&WorldOwnerCurrent&&Phase==MobileBootstrapPhase.InMap&&
            EquipmentState is {Active:true,FemaleDomain:true} equipment&&equipment.Hero==_worldOwner!.Hero
            ?new(ConnectionGeneration,ScopeEpoch,equipment.Hero,_femaleEquipmentPending,_femaleEquipmentOpcode,
                FemaleTwoPlayer&&RemotePlayerScope is {Registry.Active:true,AllowFemalePlayer:true} remote&&remote.Hero==equipment.Hero&&remote.Instance==EnteredMap?.InstanceGuid
                    ?remote.Entries.SingleOrDefault(e=>remote.Current(e))?.Guid??default:default):null;
    }
    private bool FemaleRetiredPrefixCurrent=>_femaleEquipmentRetiredPrefix is {} held&&Phase==MobileBootstrapPhase.Leaving&&
        held.Connection==ConnectionGeneration&&held.Epoch+1==ScopeEpoch&&_worldOwner is null&&EquipmentState is null;
    private bool TryDrainRetiredFemaleEquipmentPacket(Jianxia2.Shared.Packet packet)
    {
        if(!FemaleRetiredPrefixCurrent||_femaleEquipmentRetiredPrefix is not {} held)return false;
        switch(packet.Opcode)
        {
            case MobileFemaleEquipmentOp.State:
                var state=ReadControl<MobileFemaleEquipmentState>(packet);
                // Empty ID is only the optional initial state for this retired owner.
                return state.CharacterId==held.Hero.Uid&&(state.RequestId.Length==0||
                    state.RequestId==held.RequestId&&held.RequestOpcode==MobileFemaleEquipmentOp.StateRequest);
            case MobileFemaleEquipmentOp.Reply:
                var reply=ReadControl<MobileFemaleEquipmentReply>(packet);
                return held.RequestId is not null&&reply.RequestId==held.RequestId&&reply.RequestOpcode==held.RequestOpcode&&
                    reply.State is {} value&&value.CharacterId==held.Hero.Uid;
            case 47 or 48 or 51:
                if(held.Remote==default||new PacketReader(packet.Payload).Guid()!=held.Remote)return false;
                // Same bounded original Player decoders; no registry or renderer is created.
                if(packet.Opcode==51)_=MobileWorldCodec.DecodePlayerTurn(new(packet.Opcode,packet.Payload));
                else _=New_OrdinaryRenderScope.DecodeRemotePath(new(packet.Opcode,packet.Payload));
                return true;
            case 85:
                if(new PacketReader(packet.Payload).Guid()==held.Remote&&held.Remote!=default)
                {
                    var health=AttributeCodec.Decode(new(packet.Opcode,packet.Payload),ObjectPropertyType.Player);
                    if(health.Values.Count!=2||health.Values[0].Index!=3||health.Values[1].Index!=4||health.Values.Any(x=>x.RawBits>int.MaxValue))
                        throw new InvalidDataException("mobile_female_remote_retired_health_payload");
                    return true;
                }
                _=DecodeFemaleSupplierHealth(new(packet.Opcode,packet.Payload));return true;
            case 99 or 101:
                new PacketReader(packet.Payload).EnsureEnd();return true;
            case 102:
                var created=MobileWorldCodec.DecodeInventoryCreate(new(packet.Opcode,packet.Payload));
                return created.Storage==1&&created.Item.Slot<64&&RetiredFemaleItem(created.Item.Item,held.Hero.Uid);
            case 106:
                var swap=MobileWorldCodec.DecodeInventorySwap(new(packet.Opcode,packet.Payload));
                return swap.SourceStorage!=swap.TargetStorage&&RetiredFemaleSlot(swap.SourceStorage,swap.SourceSlot)&&RetiredFemaleSlot(swap.TargetStorage,swap.TargetSlot);
            case 417:
                var visible=MobileWorldCodec.DecodeEquipmentReload(new(packet.Opcode,packet.Payload));
                return (visible.Guid==held.Hero||held.Remote!=default&&visible.Guid==held.Remote)&&visible.Equipment.Count<=1&&visible.Equipment.All(x=>x.Slot==10&&RetiredFemaleItem(x.Item,visible.Guid.Uid));
            default:return false;
        }
    }
    private static bool RetiredFemaleSlot(int storage,uint slot)=>storage==0?slot==10:storage==1&&slot<64;
    private static bool RetiredFemaleItem(ItemProp item,uint character)=>MobileFemaleEquipmentCatalog.FindType(item.TypeId) is {} entry&&
        item.Count==1&&item.Status==0&&item.Owner==character&&item.Creator==character&&
        item.Guid==MobileFemaleEquipmentCatalog.WireGuid(character,entry.Ordinal)&&item.SerialNumber==item.Guid;
    // The canonical elder's actual known-object sampler sends only masked85 HP/MaxHP.
    // This female profile does not enable ordinary NPC movement, death, or other attributes.
    private static AttributeUpdate DecodeFemaleSupplierHealth(Jianxia2.MobileWorldProtocol.Packet packet)
    {
        var update=AttributeCodec.Decode(packet,ObjectPropertyType.Creature);
        if(packet.Opcode!=85||update.Guid!=ObjGuid.Create(MobileFemaleEquipmentCatalog.Supplier,10)||
            update.Values.Count!=2||update.Values[0].Index!=3||update.Values[1].Index!=4||update.Values.Any(x=>x.RawBits>int.MaxValue))
            throw new InvalidDataException("mobile_female_supplier_health_payload");
        return update;
    }
    private void ReceiveFemaleSupplierHealth(Jianxia2.MobileWorldProtocol.Packet packet)
    {
        if(!FemaleEquipmentAccepted||!WorldOwnerCurrent||Phase!=MobileBootstrapPhase.InMap||
            EnteredMap is not {} entered||entered.InstanceGuid.MapId!=25||OrdinaryScope is not {Registry.Active:true} scope||
            scope.Hero!=_worldOwner!.Hero||scope.Instance!=entered.InstanceGuid)
            throw new InvalidDataException("mobile_female_supplier_health_scope");
        var update=DecodeFemaleSupplierHealth(packet);
        if(scope.Registry.FindController(update.Guid) is not {} npc||!scope.Current(npc))
            throw new InvalidDataException("mobile_female_supplier_health_unknown_creation");
        scope.ApplyHealth64(update.Guid,(long)update.Values[0].RawBits,(long)update.Values[1].RawBits);
    }
    private bool FemaleSupplierCurrent()
    {
        if(!CanUseFemaleEquipment||!FemaleEquipmentIdle||OrdinaryScope is not {Registry.Active:true} scope||scope.Instance!=EnteredMap?.InstanceGuid||
            scope.Registry.FindController(ObjGuid.Create(MobileFemaleEquipmentCatalog.Supplier,10)) is not {} npc||!scope.Current(npc)||npc.Snapshot().Body.Unit.IsDead||RepeatedPath is not {} path)return false;
        var p=npc.Snapshot().Body.Locatable.Position;var h=path.Motion.Position;
        return float.IsFinite(h.X)&&float.IsFinite(h.Z)&&Math.Pow((double)h.X-p.X,2)+Math.Pow((double)h.Z-p.Z,2)<=4d;
    }
    private bool FemaleContactCurrent()=>FemaleSupplierCurrent()&&ReferenceEquals(_femaleEquipmentContactScope,OrdinaryScope)&&
        _femaleEquipmentContactNpc is {} npc&&OrdinaryScope!.Current(npc)&&ReferenceEquals(npc.CreationIdentity,_femaleEquipmentContactCreation);
    public bool TryRequestFemaleEquipmentState()
    {
        bool queued=SubmitFemaleEquipment(MobileFemaleEquipmentOp.StateRequest,new EmptyRequest());
        if(queued){_femaleEquipmentContactNpc=null;_femaleEquipmentContactCreation=null;_femaleEquipmentContactScope=null;}
        return queued;
    }
    public bool TryOpenFemaleEquipment()
    {
        if(!FemaleSupplierCurrent()||_femaleEquipmentValue is not {} s)return false;
        var scope=OrdinaryScope!;var npc=scope.Registry.FindController(ObjGuid.Create(MobileFemaleEquipmentCatalog.Supplier,10))!;
        bool queued=SubmitFemaleEquipment(MobileFemaleEquipmentOp.Open,new MobileFemaleEquipmentOpenRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,TargetNpc=MobileFemaleEquipmentCatalog.Supplier});
        if(queued){_femaleEquipmentContactNpc=npc;_femaleEquipmentContactCreation=npc.CreationIdentity;_femaleEquipmentContactScope=scope;}
        return queued;
    }
    public bool TryClaimFemaleEquipment(uint type)
    {
        if(!FemaleContactCurrent()||_femaleEquipmentValue is not {ContactToken.Length:>0} s||
            MobileFemaleEquipmentCatalog.FindType(type) is null||s.Items.SingleOrDefault(x=>x.Type==type) is not {Claimed:false,CanClaim:true})return false;
        return SubmitFemaleEquipment(MobileFemaleEquipmentOp.Claim,new MobileFemaleEquipmentClaimRequest{Generation=s.Generation,MovementSession=s.MovementSession,
            PositionRevision=s.PositionRevision,TargetNpc=MobileFemaleEquipmentCatalog.Supplier,RequestedType=type,ExpectedInventoryRevision=s.InventoryRevision,ContactToken=s.ContactToken});
    }
    private bool SubmitFemaleEquipment(ushort opcode,Versioned value)
    {
        if(!CanUseFemaleEquipment||!FemaleEquipmentIdle||_femaleEquipmentPending is not null||EquipmentState is not {Active:true,Busy:false})return false;
        _femaleEquipmentSending=true;
        try{_femaleEquipmentPending=SendControl(opcode,value);_femaleEquipmentOpcode=opcode;_femaleEquipmentState=MobileFemaleEquipmentLoadState.Loading;_femaleEquipmentError="";return true;}
        finally{_femaleEquipmentSending=false;}
    }
    private static bool IsFemaleEquipmentRequest(ushort opcode)=>opcode is MobileFemaleEquipmentOp.StateRequest or MobileFemaleEquipmentOp.Open or MobileFemaleEquipmentOp.Claim;
    private bool AdmitFemaleEquipmentControl(ushort opcode,Versioned value)=>_femaleEquipmentSending&&CanUseFemaleEquipment&&(opcode switch
    {MobileFemaleEquipmentOp.StateRequest=>value is EmptyRequest,MobileFemaleEquipmentOp.Open=>value is MobileFemaleEquipmentOpenRequest and not MobileFemaleEquipmentClaimRequest,MobileFemaleEquipmentOp.Claim=>value is MobileFemaleEquipmentClaimRequest,_=>false});
    private Versioned PrepareFemaleEquipmentAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a)
        {if(a.FemaleEquipment&&!EnableFemaleEquipment)throw new InvalidOperationException("mobile_female_equipment_not_enabled");_femaleEquipmentAccepted=false;return a with{FemaleEquipment=EnableFemaleEquipment};}
        if(opcode==Op.AuthResume&&value is ResumeRequest r)
        {if(r.FemaleEquipment&&!EnableFemaleEquipment)throw new InvalidOperationException("mobile_female_equipment_not_enabled");_femaleEquipmentAccepted=false;return r with{FemaleEquipment=EnableFemaleEquipment};}
        if(opcode==Op.Logout)_femaleEquipmentAccepted=false;return value;
    }
    private void AcceptFemaleEquipmentAuthentication(AuthResult auth)
    {
        if(auth.FemaleEquipmentAccepted!=EnableFemaleEquipment)throw new InvalidDataException("mobile_female_equipment_capability_not_accepted");
        _femaleEquipmentAccepted=auth.FemaleEquipmentAccepted;
    }
    private void ReceiveFemaleEquipmentControl(Jianxia2.Shared.Packet packet)
    {
        if(!FemaleEquipmentAccepted)throw new InvalidDataException("mobile_female_equipment_unadmitted");
        if(Phase==MobileBootstrapPhase.Leaving)throw new InvalidDataException("mobile_female_equipment_retired_packet_mismatch");
        if(!CanUseFemaleEquipment)return;
        MobileFemaleEquipmentState? state;string id,code;ushort opcode;bool accepted;
        if(packet.Opcode==MobileFemaleEquipmentOp.State)
        {state=ReadControl<MobileFemaleEquipmentState>(packet);id=state.RequestId;code=state.Code;opcode=MobileFemaleEquipmentOp.StateRequest;accepted=state.Enabled&&string.IsNullOrEmpty(code);}
        else
        {var reply=ReadControl<MobileFemaleEquipmentReply>(packet);state=reply.State;id=reply.RequestId;code=reply.Code;opcode=reply.RequestOpcode;accepted=reply.Accepted;if(accepted&&!reply.Saved)throw new InvalidDataException("mobile_female_equipment_unsaved_reply");}
        // An optional initial unsolicited state cannot authorize a contact or replace a pending operation.
        if(_femaleEquipmentPending is null||id!=_femaleEquipmentPending)return;
        if(opcode!=_femaleEquipmentOpcode||!Correlate(id,opcode))throw new InvalidDataException("mobile_female_equipment_correlation");
        _femaleEquipmentPending=null;
        if(state is null||state.CatalogVersion!=MobileFemaleEquipmentCatalog.Version||state.CharacterId!=_selectingCharacter||state.Generation<=0||
            string.IsNullOrEmpty(state.MovementSession)||state.PositionRevision<1||state.PlayerRevision<1||state.InventoryRevision<0||
            accepted&&(!state.Enabled||!state.Saved)||state.Items is null||state.Items.Count!=3||state.Items.Any(x=>x is null)||
            state.Items.Select(x=>x.Ordinal).Distinct().Count()!=3||state.ContactToken.Length>128||
            (state.ContactToken.Length==0?state.ContactExpiresUnixMs!=0:state.ContactExpiresUnixMs<=0))throw new InvalidDataException("mobile_female_equipment_state_owner");
        if(_femaleEquipmentValue is {} previous&&(state.Generation!=previous.Generation||state.MovementSession!=previous.MovementSession||
            state.PositionRevision<previous.PositionRevision||state.PlayerRevision<previous.PlayerRevision||state.InventoryRevision<previous.InventoryRevision))throw new InvalidDataException("mobile_female_equipment_state_stale");
        var instances=new HashSet<long>();
        foreach(var row in state.Items)
        {
            var entry=MobileFemaleEquipmentCatalog.FindOrdinal(row.Ordinal);
            if(entry is null||entry.Type!=row.Type)throw new InvalidDataException("mobile_female_equipment_state_type");
            var actual=EquipmentState!.Items.SingleOrDefault(x=>x.TypeId==row.Type);
            var prior=_femaleEquipmentValue?.Items.SingleOrDefault(x=>x.Type==row.Type);
            if(row.Claimed)
            {
                uint guid=MobileFemaleEquipmentCatalog.WireGuid(_selectingCharacter,row.Ordinal);
                if(row.CanClaim||state.InventoryRevision<1||row.WireGuid!=guid||row.Serial!=guid||row.SourceInstanceId is <1 or >3||row.SourceGeneration!=1||!instances.Add(row.SourceInstanceId)||
                    row.BagSlot is <-1 or >=64||actual is null||actual.Guid!=guid||actual.SerialNumber!=guid||actual.Storage!=(row.BagSlot<0?0:1)||actual.Slot!=(row.BagSlot<0?10u:(uint)row.BagSlot)||
                    prior is {Claimed:true}&&(prior.SourceInstanceId!=row.SourceInstanceId||prior.SourceGeneration!=row.SourceGeneration))throw new InvalidDataException("mobile_female_equipment_state_inventory");
            }
            else if(row.WireGuid!=0||row.Serial!=0||row.SourceInstanceId!=0||row.SourceGeneration!=0||row.BagSlot!=-2||actual is not null||prior is {Claimed:true})throw new InvalidDataException("mobile_female_equipment_unclaimed_inventory");
        }
        if(!instances.Order().SequenceEqual(Enumerable.Range(1,instances.Count).Select(x=>(long)x)))
            throw new InvalidDataException("mobile_female_equipment_instance_sequence");
        if(state.ContactToken.Length>0&&!FemaleContactCurrent())
        {_femaleEquipmentValue=null;_femaleEquipmentState=MobileFemaleEquipmentLoadState.Error;_femaleEquipmentError="female_equipment_contact_retired";return;}
        _femaleEquipmentValue=state;_femaleEquipmentState=accepted?MobileFemaleEquipmentLoadState.Ready:MobileFemaleEquipmentLoadState.Error;_femaleEquipmentError=code;
    }
    // Called only after the normal request-ID/opcode correlation succeeded.
    // Generic session/auth rejection does not carry the normal2944 state envelope.
    private bool ReceiveFemaleEquipmentFailure(ActionResult result)
    {
        if(!IsFemaleEquipmentRequest(result.RequestOpcode))return false;
        if(result.RequestId!=_femaleEquipmentPending||result.RequestOpcode!=_femaleEquipmentOpcode||result.Success)
            throw new InvalidDataException("mobile_female_equipment_result_correlation");
        _femaleEquipmentPending=null;_femaleEquipmentValue=null;
        _femaleEquipmentContactNpc=null;_femaleEquipmentContactCreation=null;_femaleEquipmentContactScope=null;
        _femaleEquipmentState=MobileFemaleEquipmentLoadState.Error;
        _femaleEquipmentError=string.IsNullOrEmpty(result.Error)?"mobile_female_equipment_request_rejected":result.Error;
        return true;
    }
    private void RetireFemaleEquipment()
    {
        _femaleEquipmentRetiredPrefix=null;
        if(_femaleEquipmentPending is {} id){_pending.Remove(id);_controlDeadline.Complete(id);}
        _femaleEquipmentCancellation.Cancel();_femaleEquipmentCancellation.Dispose();_femaleEquipmentCancellation=new();
        _femaleEquipmentContactNpc=null;_femaleEquipmentContactCreation=null;_femaleEquipmentContactScope=null;
        _femaleEquipmentPending=null;_femaleEquipmentValue=null;_femaleEquipmentState=MobileFemaleEquipmentLoadState.Unknown;_femaleEquipmentError="";
    }
}
