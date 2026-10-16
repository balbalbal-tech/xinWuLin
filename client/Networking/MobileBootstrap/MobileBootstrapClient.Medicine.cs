using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileMedicineLoadState { Unknown,Loading,Ready,Error }
public sealed record MobileMedicineItem(long SourceInstanceId,int SourceGeneration,uint WireGuid,uint SerialNumber,int Storage,uint Slot,uint Count,uint DisplayTypeId)
{
    public string Name=>"无常散（练习映射）";
    public bool CanEquip=>false;
}
public sealed record MobileMedicineSnapshot(MobileMedicineLoadState State,MobileMedicineState? Value,MobileMedicineItem? Item,bool UsePending,string Error);
public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatMedicine{get;}
    private bool _medicineAccepted,_medicineSending,_medicineUsePending;
    private string? _medicinePending;
    private ushort _medicineOpcode;
    private MobileMedicineState? _medicineValue;
    private MobileMedicineItem? _medicineItem;
    private uint? _medicineWireCount;
    private MobileMedicineLoadState _medicineState;
    private string _medicineError="";
    private long _medicineUseRevision,_medicineUseSequence,_medicineExpectedAttempt,_medicineUseAt;
    private CancellationTokenSource _medicineCancellation=new();
    public bool CanUseCombatMedicine=>EnableCombatMedicine&&_medicineAccepted&&CanUseCombatPractice;
    public MobileMedicineSnapshot Medicine=>new(_medicineState,_medicineValue,_medicineItem,_medicineUsePending,_medicineError);
    public bool CanUseMedicine=>MedicineShortcutOperationIdle&&CanUseCombatMedicine&&CanMutateLivingHero&&_medicineState==MobileMedicineLoadState.Ready&&_medicinePending is null&&!_medicineUsePending&&_medicineValue is {Enabled:true,Saved:true,CanUse:true}&&_medicineItem is {Count:>0}&&Presentation.CurrentMp is {} mp&&Presentation.CurrentMaxMp is {} max&&mp<max;
    public bool TryRequestMedicineState()=>SubmitMedicine(MobileMedicineOp.StateRequest,new EmptyRequest());
    public bool TryOpenMedicine()=>CanMutateLivingHero&&_medicineValue is {} s&&SubmitMedicine(MobileMedicineOp.Open,new MobileMedicineOpenRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision});
    public bool TryClaimMedicine()=>CanMutateLivingHero&&_medicineValue is {CanClaim:true,LearningToken.Length:>0} s&&SubmitMedicine(MobileMedicineOp.Claim,new MobileMedicineClaimRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision});
    public bool TryUseMedicine()
    {
        if(!CanUseMedicine||_medicineValue is not {} s)return false;
        _medicineExpectedAttempt=checked(s.UseAttemptSequence+1);_medicineUsePending=true;_medicineUseAt=_milliseconds();_medicineUseRevision=s.Revision;_medicineUseSequence=s.LastUseSequence;
        var packet=MobileWorldCodec.EncodeItemUse(new(1,6,1));
        _=Connection.SendPacketAsync(new(packet.Opcode,packet.Payload),_medicineCancellation.Token);return true;
    }
    private void TickMedicine()
    {
        if(_medicineUsePending&&_milliseconds()-_medicineUseAt>=5000){_medicineState=MobileMedicineLoadState.Error;_medicineError="medicine_response_waiting_for_completion";}
    }
    private bool SubmitMedicine(ushort opcode,Versioned value)
    {
        if(!MedicineShortcutOperationIdle||!CanUseCombatMedicine||_medicinePending is not null||_medicineUsePending)return false;
        _medicineSending=true;
        try{_medicinePending=SendControl(opcode,value);_medicineOpcode=opcode;_medicineState=MobileMedicineLoadState.Loading;_medicineError="";return true;}
        finally{_medicineSending=false;}
    }
    private static bool IsMedicineRequest(ushort opcode)=>opcode is MobileMedicineOp.StateRequest or MobileMedicineOp.Open or MobileMedicineOp.Claim;
    private bool AdmitMedicineControl(ushort opcode,Versioned value)=>_medicineSending&&CanUseCombatMedicine&&(opcode switch{MobileMedicineOp.StateRequest=>value is EmptyRequest,MobileMedicineOp.Open=>value is MobileMedicineOpenRequest and not MobileMedicineClaimRequest,MobileMedicineOp.Claim=>value is MobileMedicineClaimRequest,_=>false});
    private Versioned PrepareMedicineAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a){if(a.CombatMedicine&&!EnableCombatMedicine)throw new InvalidOperationException("mobile_medicine_not_enabled");_medicineAccepted=false;return a with{CombatMedicine=EnableCombatMedicine};}
        if(opcode==Op.AuthResume&&value is ResumeRequest r){if(r.CombatMedicine&&!EnableCombatMedicine)throw new InvalidOperationException("mobile_medicine_not_enabled");_medicineAccepted=false;return r with{CombatMedicine=EnableCombatMedicine};}return value;
    }
    private uint MedicineGuid=>0x80000000u|_selectingCharacter;
    private void CheckMedicineWire(ItemInSlot item)
    {
        var p=item.Item;
        if(_selectingCharacter is 0 or >=0x80000000u||item.Slot!=6||p.Guid!=MedicineGuid||p.SerialNumber!=MedicineGuid||p.TypeId!=34511||p.Count is <1 or >99||p.Owner!=_selectingCharacter||p.Creator!=_selectingCharacter||p.Status!=0)throw new InvalidDataException("mobile_medicine_item_identity");
    }
    private IReadOnlyList<ItemInSlot>? ExtractMedicineInventory(ObjGuid hero,HeroCreateBody body)
    {
        if(!EnableCombatMedicine||!_medicineAccepted)return null;
        if(hero.Uid!=_selectingCharacter)throw new InvalidDataException("mobile_medicine_hero_identity");
        var bag=body.Hero.Inventory.Bag;var candidates=bag.Where(x=>x.Item.Guid==MedicineGuid).ToArray();
        if(candidates.Length>1)throw new InvalidDataException("mobile_medicine_duplicate_item");
        _medicineWireCount=null;_medicineItem=null;
        if(candidates.Length==1){CheckMedicineWire(candidates[0]);_medicineWireCount=candidates[0].Item.Count;}
        var remaining=bag.Where(x=>!candidates.Contains(x)).ToArray();
        if(remaining.Concat(body.Hero.Inventory.Equipment).Any(x=>x.Item.Guid>=0x80000000u||x.Item.SerialNumber>=0x80000000u))throw new InvalidDataException("mobile_medicine_legacy_namespace");
        return remaining;
    }
    private bool TryReceiveMedicineWorld(MobilePacket packet)
    {
        if(!EnableCombatMedicine||!_medicineAccepted)return false;
        if(packet.Opcode is not (89 or 102 or 103 or 109))return false;
        if(Phase==MobileBootstrapPhase.Leaving)return true;
        if(!WorldOwnerCurrent||Presentation.Hero is null)throw new InvalidDataException("mobile_medicine_world_owner");
        if(packet.Opcode==89)return true; // Original handler ignores payload; never releases the use fence.
        if(packet.Opcode==102)
        {
            var added=MobileWorldCodec.DecodeInventoryCreate(packet);
            if(added.Item.Item.Guid!=MedicineGuid)return false;
            if(added.Storage!=1)throw new InvalidDataException("mobile_medicine_create_storage");
            CheckMedicineWire(added.Item);
            if(_medicineWireCount is not null)throw new InvalidDataException("mobile_medicine_duplicate_create");
            _medicineWireCount=added.Item.Item.Count;_medicineItem=null;return true;
        }
        if(packet.Opcode==103)
        {
            var deleted=MobileWorldCodec.DecodeInventoryDelete(packet);
            if(deleted.Storage!=1||deleted.Slot!=6||_medicineWireCount is null)throw new InvalidDataException("mobile_medicine_delete_identity");
            _medicineWireCount=null;_medicineItem=null;return true;
        }
        var count=MobileWorldCodec.DecodeInventoryCount(packet);
        if(count.Storage!=1||count.Slot!=6||_medicineWireCount is not {} old||count.Count is <1 or >99||count.Count>=old)throw new InvalidDataException("mobile_medicine_count_identity");
        _medicineWireCount=count.Count;_medicineItem=null;return true;
    }
    private void ValidateMedicineState(MobileMedicineState state)
    {
        if(state.CharacterId!=_selectingCharacter||state.Generation<=0||string.IsNullOrEmpty(state.MovementSession)||state.Revision<0||state.LastUseSequence<0||state.UseAttemptSequence<0||state.ActorRevision<0||state.PlayerRevision<0)throw new InvalidDataException("mobile_medicine_state_owner");
        if(_medicineValue is {} previous&&(state.Generation!=previous.Generation||state.MovementSession!=previous.MovementSession||state.Revision<previous.Revision||state.LastUseSequence<previous.LastUseSequence||state.UseAttemptSequence<previous.UseAttemptSequence))throw new InvalidDataException("mobile_medicine_state_stale");
        if(state.Item is {} i)
        {
            if(!state.Claimed||i.SourceInstanceId!=1||i.SourceGeneration!=1||i.WireGuid!=MedicineGuid||i.SerialNumber!=MedicineGuid||i.Storage!=1||i.Slot!=6||i.Count is <1 or >99||i.DisplayTypeId!=34511||_medicineWireCount!=i.Count)throw new InvalidDataException("mobile_medicine_state_inventory");
        }
        else if(_medicineWireCount is not null)throw new InvalidDataException("mobile_medicine_missing_inventory_state");
    }
    private void ReceiveMedicineControl(Jianxia2.Shared.Packet packet)
    {
        if(!EnableCombatMedicine||!_medicineAccepted)throw new InvalidDataException("mobile_medicine_capability");
        if(!CanUseCombatMedicine)return;
        MobileMedicineState? state;string id,code;ushort opcode;bool accepted;long attempt=0;
        if(packet.Opcode==MobileMedicineOp.State){state=ReadControl<MobileMedicineState>(packet);id=state.RequestId;code=state.Code;opcode=MobileMedicineOp.StateRequest;accepted=state.Enabled&&string.IsNullOrEmpty(code);}
        else{var reply=ReadControl<MobileMedicineReply>(packet);state=reply.State;id=reply.RequestId;code=reply.Code;opcode=reply.RequestOpcode;accepted=reply.Accepted;attempt=reply.UseAttemptSequence;}
        bool useReply=opcode==88&&_medicineUsePending;
        if(!useReply){if(id!=_medicinePending)return;if(opcode!=_medicineOpcode||!Correlate(id,opcode))throw new InvalidDataException("mobile_medicine_correlation");_medicinePending=null;}
        if(state is null)throw new InvalidDataException("mobile_medicine_missing_state");
        if(accepted&&(!state.Enabled||!state.Saved))throw new InvalidDataException("mobile_medicine_unsaved_result");
        ValidateMedicineState(state);
        if(useReply)
        {
            if(attempt!=_medicineExpectedAttempt||state.UseAttemptSequence!=attempt||state.LastUseSequence!=(accepted?checked(_medicineUseSequence+1):_medicineUseSequence)||state.Revision<_medicineUseRevision||accepted&&state.Revision==_medicineUseRevision)throw new InvalidDataException("mobile_medicine_use_completion");
            _medicineUsePending=false;
        }
        _medicineValue=state;_medicineItem=state.Item is {} i?new(i.SourceInstanceId,i.SourceGeneration,i.WireGuid,i.SerialNumber,i.Storage,i.Slot,i.Count,i.DisplayTypeId):null;
        _medicineState=accepted?MobileMedicineLoadState.Ready:MobileMedicineLoadState.Error;_medicineError=code;
    }
    private void InvalidateMedicineSession()
    {
        if(_medicinePending is {} id){_pending.Remove(id);_controlDeadline.Complete(id);}
        _medicineCancellation.Cancel();_medicineCancellation.Dispose();_medicineCancellation=new();
        _medicinePending=null;_medicineUsePending=false;_medicineValue=null;_medicineItem=null;_medicineState=MobileMedicineLoadState.Unknown;_medicineError="";
    }
    private void RetireMedicine()
    {
        if(_medicinePending is {} id){_pending.Remove(id);_controlDeadline.Complete(id);}
        _medicineCancellation.Cancel();_medicineCancellation.Dispose();_medicineCancellation=new();
        _medicinePending=null;_medicineUsePending=false;_medicineValue=null;_medicineItem=null;_medicineWireCount=null;_medicineState=MobileMedicineLoadState.Unknown;_medicineError="";
    }
}
