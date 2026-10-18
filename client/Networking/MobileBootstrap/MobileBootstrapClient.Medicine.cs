using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileMedicineLoadState { Unknown,Loading,Ready,Error }
public sealed record MobileMedicineItem(long SourceInstanceId,int SourceGeneration,uint WireGuid,uint SerialNumber,int Storage,uint Slot,uint Count,uint DisplayTypeId)
{
    public bool IsHpMedicine=>Storage==1&&Slot==7&&DisplayTypeId==34501;
    public string Name=>IsHpMedicine?"续命丹（练习映射）":"无常散（练习映射）";
    public bool CanEquip=>false;
}
public sealed record MobileMedicineSnapshot(MobileMedicineLoadState State,MobileMedicineState? Value,MobileMedicineItem? Item,bool UsePending,string Error,MobileMedicineItem? HpItem=null);
public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatMedicine{get;}
    public bool EnableCombatHpMedicine{get;}
    private bool _medicineAccepted,_hpMedicineAccepted,_medicineSending,_medicineUsePending,_medicineUseHp;
    private string? _medicinePending;
    private ushort _medicineOpcode;
    private MobileMedicineState? _medicineValue;
    private MobileMedicineItem? _medicineItem,_hpMedicineItem;
    private uint? _medicineWireCount,_hpMedicineWireCount;
    private MobileMedicineLoadState _medicineState;
    private string _medicineError="";
    private long _medicineUseRevision,_medicineUseSequence,_medicineExpectedAttempt,_medicineUseAt;
    private CancellationTokenSource _medicineCancellation=new();
    public bool CanUseCombatMedicine=>EnableCombatMedicine&&_medicineAccepted&&CanUseCombatPractice;
    public bool CanUseCombatHpMedicine=>EnableCombatHpMedicine&&_hpMedicineAccepted&&CanUseCombatMedicine;
    public MobileMedicineSnapshot Medicine=>new(_medicineState,_medicineValue,_medicineItem,_medicineUsePending,_medicineError,_hpMedicineItem);
    public bool CanUseMedicine=>MedicineShortcutOperationIdle&&CanUseCombatMedicine&&CanMutateLivingHero&&_medicineState==MobileMedicineLoadState.Ready&&_medicinePending is null&&!_medicineUsePending&&_medicineValue is {Enabled:true,Saved:true,CanUse:true}&&_medicineItem is {Count:>0}&&Presentation.CurrentMp is {} mp&&Presentation.CurrentMaxMp is {} max&&mp<max;
    public bool CanUseHpMedicine=>MedicineShortcutOperationIdle&&CanUseCombatHpMedicine&&CanMutateLivingHero&&_medicineState==MobileMedicineLoadState.Ready&&_medicinePending is null&&!_medicineUsePending&&_medicineValue is {Enabled:true,Saved:true,CanUseHp:true}&&_hpMedicineItem is {Count:>0}&&Presentation.CurrentHp is {} hp&&hp>0&&Presentation.CurrentMaxHp is {} max&&hp<max;
    public bool TryRequestMedicineState()=>SubmitMedicine(MobileMedicineOp.StateRequest,new EmptyRequest());
    public bool TryOpenMedicine()=>CanMutateLivingHero&&_medicineValue is {} s&&SubmitMedicine(MobileMedicineOp.Open,new MobileMedicineOpenRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision});
    public bool TryClaimMedicine()=>CanMutateLivingHero&&_medicineValue is {CanClaim:true,LearningToken.Length:>0} s&&SubmitMedicine(MobileMedicineOp.Claim,new MobileMedicineClaimRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision});
    public bool TryClaimHpMedicine()=>CanUseCombatHpMedicine&&CanMutateLivingHero&&_medicineValue is {CanClaimHp:true,LearningToken.Length:>0} s&&SubmitMedicine(MobileMedicineOp.Claim,new MobileMedicineClaimRequest{HpMedicine=true,Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision});
    public bool TryUseMedicine()=>TryUseMedicineKind(false);
    public bool TryUseHpMedicine()=>TryUseMedicineKind(true);
    private bool TryUseMedicineKind(bool hp)
    {
        if(!(hp?CanUseHpMedicine:CanUseMedicine)||_medicineValue is not {} s)return false;
        _medicineExpectedAttempt=checked(s.UseAttemptSequence+1);_medicineUsePending=true;_medicineUseHp=hp;_medicineUseAt=_milliseconds();_medicineUseRevision=s.Revision;_medicineUseSequence=hp?s.HpLastUseSequence:s.LastUseSequence;
        var packet=MobileWorldCodec.EncodeItemUse(new(1,hp?7u:6u,1));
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
    private bool AdmitMedicineControl(ushort opcode,Versioned value)=>_medicineSending&&CanUseCombatMedicine&&(opcode switch{MobileMedicineOp.StateRequest=>value is EmptyRequest,MobileMedicineOp.Open=>value is MobileMedicineOpenRequest and not MobileMedicineClaimRequest,MobileMedicineOp.Claim=>value is MobileMedicineClaimRequest claim&&(!claim.HpMedicine||CanUseCombatHpMedicine),_=>false});
    private Versioned PrepareMedicineAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a){if(a.CombatHpMedicine&&!EnableCombatHpMedicine)throw new InvalidOperationException("mobile_hp_medicine_not_enabled");if(a.CombatMedicine&&!EnableCombatMedicine)throw new InvalidOperationException("mobile_medicine_not_enabled");_medicineAccepted=_hpMedicineAccepted=false;return a with{CombatMedicine=EnableCombatMedicine,CombatHpMedicine=EnableCombatHpMedicine};}
        if(opcode==Op.AuthResume&&value is ResumeRequest r){if(r.CombatHpMedicine&&!EnableCombatHpMedicine)throw new InvalidOperationException("mobile_hp_medicine_not_enabled");if(r.CombatMedicine&&!EnableCombatMedicine)throw new InvalidOperationException("mobile_medicine_not_enabled");_medicineAccepted=_hpMedicineAccepted=false;return r with{CombatMedicine=EnableCombatMedicine,CombatHpMedicine=EnableCombatHpMedicine};}return value;
    }
    private uint MedicineGuid=>0x80000000u|_selectingCharacter;
    private uint HpMedicineGuid=>0xc0000000u|_selectingCharacter;
    private bool HpMedicineAdmitted=>EnableCombatHpMedicine&&_hpMedicineAccepted;
    private void CheckMedicineWire(ItemInSlot item,bool hp=false)
    {
        var p=item.Item;uint guid=hp?HpMedicineGuid:MedicineGuid;
        if(_selectingCharacter==0||_selectingCharacter>=(hp?0x40000000u:0x80000000u)||hp&&!HpMedicineAdmitted||item.Slot!=(hp?7u:6u)||p.Guid!=guid||p.SerialNumber!=guid||p.TypeId!=(hp?34501u:34511u)||p.Count is <1 or >99||p.Owner!=_selectingCharacter||p.Creator!=_selectingCharacter||p.Status!=0)throw new InvalidDataException("mobile_medicine_item_identity");
    }
    private IReadOnlyList<ItemInSlot>? ExtractMedicineInventory(ObjGuid hero,HeroCreateBody body)
    {
        if(!EnableCombatMedicine||!_medicineAccepted)return null;
        if(hero.Uid!=_selectingCharacter)throw new InvalidDataException("mobile_medicine_hero_identity");
        var bag=body.Hero.Inventory.Bag;var mp=bag.Where(x=>x.Item.Guid==MedicineGuid).ToArray();
        var hp=HpMedicineAdmitted&&_selectingCharacter<0x40000000u?bag.Where(x=>x.Item.Guid==HpMedicineGuid).ToArray():Array.Empty<ItemInSlot>();
        if(mp.Length>1||hp.Length>1||mp.Intersect(hp).Any())throw new InvalidDataException("mobile_medicine_duplicate_item");
        _medicineWireCount=_hpMedicineWireCount=null;_medicineItem=_hpMedicineItem=null;
        if(mp.Length==1){CheckMedicineWire(mp[0]);_medicineWireCount=mp[0].Item.Count;}
        if(hp.Length==1){CheckMedicineWire(hp[0],true);_hpMedicineWireCount=hp[0].Item.Count;}
        var remaining=bag.Where(x=>!mp.Contains(x)&&!hp.Contains(x)).ToArray();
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
            bool hp=HpMedicineAdmitted&&_selectingCharacter<0x40000000u&&added.Item.Item.Guid==HpMedicineGuid;
            if(!hp&&added.Item.Item.Guid!=MedicineGuid)return false;
            if(added.Storage!=1)throw new InvalidDataException("mobile_medicine_create_storage");
            CheckMedicineWire(added.Item,hp);
            if((hp?_hpMedicineWireCount:_medicineWireCount) is not null)throw new InvalidDataException("mobile_medicine_duplicate_create");
            if(hp){_hpMedicineWireCount=added.Item.Item.Count;_hpMedicineItem=null;}else{_medicineWireCount=added.Item.Item.Count;_medicineItem=null;}return true;
        }
        if(packet.Opcode==103)
        {
            var deleted=MobileWorldCodec.DecodeInventoryDelete(packet);bool hp=deleted.Slot==7;
            if(deleted.Storage!=1||deleted.Slot is not (6 or 7)||hp&&!HpMedicineAdmitted||(hp?_hpMedicineWireCount:_medicineWireCount) is null)throw new InvalidDataException("mobile_medicine_delete_identity");
            if(hp){_hpMedicineWireCount=null;_hpMedicineItem=null;}else{_medicineWireCount=null;_medicineItem=null;}return true;
        }
        var count=MobileWorldCodec.DecodeInventoryCount(packet);bool hpCount=count.Slot==7;
        if(count.Storage!=1||count.Slot is not (6 or 7)||hpCount&&!HpMedicineAdmitted||(hpCount?_hpMedicineWireCount:_medicineWireCount) is not {} old||count.Count is <1 or >99||count.Count>=old)throw new InvalidDataException("mobile_medicine_count_identity");
        if(hpCount){_hpMedicineWireCount=count.Count;_hpMedicineItem=null;}else{_medicineWireCount=count.Count;_medicineItem=null;}return true;
    }
    private void ValidateMedicineState(MobileMedicineState state)
    {
        if(state.CharacterId!=_selectingCharacter||state.Generation<=0||string.IsNullOrEmpty(state.MovementSession)||state.Revision<0||state.LastUseSequence<0||state.HpLastUseSequence<0||state.UseAttemptSequence<0||state.ActorRevision<0||state.PlayerRevision<0)throw new InvalidDataException("mobile_medicine_state_owner");
        if(!HpMedicineAdmitted&&(state.HpClaimed||state.CanClaimHp||state.CanUseHp||state.HpLastUseSequence!=0||state.HpItem is not null))throw new InvalidDataException("mobile_hp_medicine_state_not_negotiated");
        if(_medicineValue is {} previous&&(state.Generation!=previous.Generation||state.MovementSession!=previous.MovementSession||state.Revision<previous.Revision||state.LastUseSequence<previous.LastUseSequence||state.HpLastUseSequence<previous.HpLastUseSequence||state.UseAttemptSequence<previous.UseAttemptSequence||previous.Claimed&&!state.Claimed||previous.HpClaimed&&!state.HpClaimed))throw new InvalidDataException("mobile_medicine_state_stale");
        if((state.HpClaimed||state.CanClaimHp||state.CanUseHp||state.HpLastUseSequence!=0||state.HpItem is not null)&&_selectingCharacter is 0 or >=0x40000000u)throw new InvalidDataException("mobile_hp_medicine_character_domain");
        Check(state.Item,false);Check(state.HpItem,true);
        if(state.Item is {} mp&&state.HpItem is {} hp&&mp.SourceInstanceId==hp.SourceInstanceId)throw new InvalidDataException("mobile_medicine_duplicate_source_identity");
        void Check(MobileMedicineInventoryItem? item,bool hp)
        {
            uint? wireCount=hp?_hpMedicineWireCount:_medicineWireCount;
            if(item is {} i)
            {
                uint guid=hp?HpMedicineGuid:MedicineGuid;var prior=hp?_medicineValue?.HpItem:_medicineValue?.Item;
                if(!(hp?state.HpClaimed:state.Claimed)||i.SourceInstanceId is <1 or >2||i.SourceInstanceId==2&&!(hp?state.Claimed:state.HpClaimed)||!HpMedicineAdmitted&&i.SourceInstanceId!=1||i.SourceGeneration!=1||i.WireGuid!=guid||i.SerialNumber!=guid||i.Storage!=1||i.Slot!=(hp?7u:6u)||i.Count is <1 or >99||i.DisplayTypeId!=(hp?34501u:34511u)||wireCount!=i.Count||prior is not null&&(prior.SourceInstanceId!=i.SourceInstanceId||prior.SourceGeneration!=i.SourceGeneration))throw new InvalidDataException("mobile_medicine_state_inventory");
            }
            else if(wireCount is not null)throw new InvalidDataException("mobile_medicine_missing_inventory_state");
        }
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
            if(attempt!=_medicineExpectedAttempt||state.UseAttemptSequence!=attempt||( _medicineUseHp?state.HpLastUseSequence:state.LastUseSequence)!=(accepted?checked(_medicineUseSequence+1):_medicineUseSequence)||state.Revision<_medicineUseRevision||accepted&&state.Revision==_medicineUseRevision)throw new InvalidDataException("mobile_medicine_use_completion");
            if(_medicineValue is {} prior&&(_medicineUseHp?state.LastUseSequence!=prior.LastUseSequence:state.HpLastUseSequence!=prior.HpLastUseSequence))throw new InvalidDataException("mobile_medicine_other_use_sequence");
            var beforeItem=_medicineUseHp?_medicineValue?.HpItem:_medicineValue?.Item;
            var afterItem=_medicineUseHp?state.HpItem:state.Item;
            if(beforeItem is null||accepted&&(afterItem?.Count??0)!=beforeItem.Count-1||!accepted&&(afterItem?.Count??0)!=beforeItem.Count)throw new InvalidDataException("mobile_medicine_use_inventory_completion");
            _medicineUsePending=false;
        }
        _medicineValue=state;_medicineItem=state.Item is {} i?new(i.SourceInstanceId,i.SourceGeneration,i.WireGuid,i.SerialNumber,i.Storage,i.Slot,i.Count,i.DisplayTypeId):null;
        _hpMedicineItem=state.HpItem is {} hp?new(hp.SourceInstanceId,hp.SourceGeneration,hp.WireGuid,hp.SerialNumber,hp.Storage,hp.Slot,hp.Count,hp.DisplayTypeId):null;
        _medicineState=accepted?MobileMedicineLoadState.Ready:MobileMedicineLoadState.Error;_medicineError=code;
        if(!useReply)ObserveTestSupplyReply(id,opcode,accepted,state,code);
    }
    private void InvalidateMedicineSession()
    {
        if(_medicinePending is {} id){_pending.Remove(id);_controlDeadline.Complete(id);}
        _medicineCancellation.Cancel();_medicineCancellation.Dispose();_medicineCancellation=new();
        _medicinePending=null;_medicineUsePending=false;_medicineUseHp=false;_medicineValue=null;_medicineItem=_hpMedicineItem=null;_medicineState=MobileMedicineLoadState.Unknown;_medicineError="";
    }
    private void RetireMedicine()
    {
        if(_medicinePending is {} id){_pending.Remove(id);_controlDeadline.Complete(id);}
        _medicineCancellation.Cancel();_medicineCancellation.Dispose();_medicineCancellation=new();
        _medicinePending=null;_medicineUsePending=false;_medicineUseHp=false;_medicineValue=null;_medicineItem=_hpMedicineItem=null;_medicineWireCount=_hpMedicineWireCount=null;_medicineState=MobileMedicineLoadState.Unknown;_medicineError="";
    }
}
