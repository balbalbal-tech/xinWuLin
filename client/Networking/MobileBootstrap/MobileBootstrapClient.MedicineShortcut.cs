using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public enum MobileMedicineShortcutLoadState { Unknown,Loading,Ready,Error }
public sealed record MobileMedicineShortcutSnapshot(MobileMedicineShortcutLoadState State,IReadOnlyList<uint?> Slots,long Sequence,bool UseIntentPending,string Error);
public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatMedicineShortcut{get;}
    public bool EnableCombatHpMedicineShortcut{get;}
    private bool _medicineShortcutAccepted,_hpMedicineShortcutAccepted;
    private IReadOnlyList<uint?>? _medicineShortcutSlots;
    private IReadOnlyList<uint?>? _medicineShortcutExpected;
    private object? _medicineShortcutIdentity;
    private MobileMedicineShortcutLoadState _medicineShortcutState;
    private long _medicineShortcutSequence,_medicineShortcutSentAt;
    private string _medicineShortcutError="";
    private bool _hpMedicineShortcutAutoClearAttempted;
    private sealed record MedicineShortcutUseIntent(object Hero,long Scope,object Configuration,MobileMedicineItem Item,MobileMedicineState? PriorState,long Started,bool HpMedicine);
    private MedicineShortcutUseIntent? _medicineShortcutUse;
    private static readonly IReadOnlyList<uint?> UnknownMedicineShortcuts=Array.AsReadOnly(new uint?[33]);
    public bool CanUseCombatMedicineShortcut=>EnableCombatMedicineShortcut&&_medicineShortcutAccepted&&CanUseCombatMedicine;
    public bool CanUseCombatHpMedicineShortcut=>EnableCombatHpMedicineShortcut&&_hpMedicineShortcutAccepted&&CanUseCombatHpMedicine&&CanUseCombatMedicineShortcut;
    public MobileMedicineShortcutSnapshot MedicineShortcut=>new(_medicineShortcutState,_medicineShortcutSlots??UnknownMedicineShortcuts,_medicineShortcutSequence,_medicineShortcutUse is not null,_medicineShortcutError);
    private bool MedicineShortcutOperationIdle=>_medicineShortcutExpected is null&&_medicineShortcutUse is null;
    public bool CanBindMedicineShortcut=>CanBindMedicineShortcutKind(false);
    public bool CanBindHpMedicineShortcut=>CanBindMedicineShortcutKind(true);
    private bool CanBindMedicineShortcutKind(bool hp)=>_medicinePending is null&&!_medicineUsePending&&(hp?CanUseCombatHpMedicineShortcut:CanUseCombatMedicineShortcut)&&CanMutateLivingHero&&_medicineShortcutState==MobileMedicineShortcutLoadState.Ready&&_medicineShortcutSlots is not null&&MedicineShortcutOperationIdle&&(hp?Medicine.HpItem:Medicine.Item) is not null;
    public bool TryBindMedicineShortcut()=>SetMedicineShortcut(34511);
    public bool TryClearMedicineShortcut()=>SetMedicineShortcut(null);
    public bool TryBindHpMedicineShortcut()=>SetMedicineShortcut(34501,true);
    public bool TryClearHpMedicineShortcut()=>SetMedicineShortcut(null,true);
    private bool SetMedicineShortcut(uint? value,bool hp=false)
    {
        if(_medicinePending is not null||_medicineUsePending||!(hp?CanUseCombatHpMedicineShortcut:CanUseCombatMedicineShortcut)||!CanMutateLivingHero||_medicineShortcutState!=MobileMedicineShortcutLoadState.Ready||_medicineShortcutSlots is not {} slots||!MedicineShortcutOperationIdle||value.HasValue&&!CanBindMedicineShortcutKind(hp))return false;
        int slot=hp?31:30;uint type=hp?34501u:34511u;
        if(value.HasValue&&value!=type||slots[slot]==value||slots.Where((_,i)=>i!=slot).Any(t=>t==type))return false;
        if(slots[slot] is {} previous&&previous!=type)return false;
        // Original433 carries all33 slots. Change exactly one; the other medicine is preserved.
        var next=slots.ToArray();next[slot]=value;
        _medicineShortcutExpected=Array.AsReadOnly(next);_medicineShortcutSentAt=_milliseconds();_medicineShortcutState=MobileMedicineShortcutLoadState.Loading;_medicineShortcutError="";
        var packet=MobileWorldCodec.EncodeClientDataSet(new(0,MobileItemShortcutCodec.Format(next)));
        _=Connection.SendPacketAsync(new(packet.Opcode,packet.Payload),_medicineCancellation.Token);return true;
    }
    public bool TryUseMedicineShortcut()=>TryUseMedicineShortcutKind(false);
    public bool TryUseHpMedicineShortcut()=>TryUseMedicineShortcutKind(true);
    private bool TryUseMedicineShortcutKind(bool hp)
    {
        if(!(hp?CanUseCombatHpMedicineShortcut:CanUseCombatMedicineShortcut)||!CanMutateLivingHero||_medicineShortcutState!=MobileMedicineShortcutLoadState.Ready||!MedicineShortcutOperationIdle||_medicineShortcutSlots?[hp?31:30]!=(hp?34501u:34511u)||_medicineShortcutIdentity is not {} identity||Presentation.Hero is not {} hero||(hp?Medicine.HpItem:Medicine.Item) is not {Count:>0} item)return false;
        if(!TryRequestMedicineState())return false;
        _medicineShortcutUse=new(hero,ScopeEpoch,identity,item,Medicine.Value,_milliseconds(),hp);_medicineShortcutError="";return true;
    }
    private void TickMedicineShortcut()
    {
        if(_medicineShortcutExpected is not null&&_milliseconds()-_medicineShortcutSentAt>=5000){_medicineShortcutState=MobileMedicineShortcutLoadState.Error;_medicineShortcutError="shortcut_save_waiting_for_completion";}
        TickMedicineShortcutUse();
        // Original exhaustion clearing, limited to NEW HP31. No guessed empty inventory,
        // optimistic local binding, background poll, retry loop, or change to existing MP30 policy.
        if(!_hpMedicineShortcutAutoClearAttempted&&CanUseCombatHpMedicineShortcut&&CanMutateLivingHero&&
            _medicineShortcutState==MobileMedicineShortcutLoadState.Ready&&MedicineShortcutOperationIdle&&
            _medicineShortcutSlots?[31]==34501&&_medicinePending is null&&!_medicineUsePending&&
            Medicine is {State:MobileMedicineLoadState.Ready,HpItem:null,Value:{Enabled:true,Saved:true,HpClaimed:true,HpItem:null}}&&
            TryClearHpMedicineShortcut())_hpMedicineShortcutAutoClearAttempted=true;
    }
    private void TickMedicineShortcutUse()
    {
        if(_medicineShortcutUse is not {} intent)return;
        bool hp=intent.HpMedicine;
        if(!(hp?CanUseCombatHpMedicineShortcut:CanUseCombatMedicineShortcut)||!CanMutateLivingHero||ScopeEpoch!=intent.Scope||!ReferenceEquals(Presentation.Hero,intent.Hero)||!ReferenceEquals(_medicineShortcutIdentity,intent.Configuration)||_medicineShortcutSlots?[hp?31:30]!=(hp?34501u:34511u)||_milliseconds()-intent.Started>=5000)
        {_medicineShortcutUse=null;_medicineShortcutError="shortcut_use_intent_retired";return;}
        if(Medicine.State==MobileMedicineLoadState.Loading)return;
        if(ReferenceEquals(Medicine.Value,intent.PriorState))return;
        _medicineShortcutUse=null;
        if(Medicine.State!=MobileMedicineLoadState.Ready||(hp?Medicine.HpItem:Medicine.Item)!=intent.Item||!(hp?CanUseHpMedicine:CanUseMedicine)||!(hp?TryUseHpMedicine():TryUseMedicine()))_medicineShortcutError="shortcut_medicine_unavailable";
    }
    private Versioned PrepareMedicineShortcutAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a)
        {
            if(a.CombatMedicineShortcut&&!EnableCombatMedicineShortcut)throw new InvalidOperationException("medicine_shortcut_not_enabled");
            if(a.CombatHpMedicineShortcut&&!EnableCombatHpMedicineShortcut)throw new InvalidOperationException("hp_medicine_shortcut_not_enabled");
            _medicineShortcutAccepted=_hpMedicineShortcutAccepted=false;
            return a with{CombatMedicineShortcut=EnableCombatMedicineShortcut,CombatHpMedicineShortcut=EnableCombatHpMedicineShortcut};
        }
        if(opcode==Op.AuthResume&&value is ResumeRequest r)
        {
            if(r.CombatMedicineShortcut&&!EnableCombatMedicineShortcut)throw new InvalidOperationException("medicine_shortcut_not_enabled");
            if(r.CombatHpMedicineShortcut&&!EnableCombatHpMedicineShortcut)throw new InvalidOperationException("hp_medicine_shortcut_not_enabled");
            _medicineShortcutAccepted=_hpMedicineShortcutAccepted=false;
            return r with{CombatMedicineShortcut=EnableCombatMedicineShortcut,CombatHpMedicineShortcut=EnableCombatHpMedicineShortcut};
        }
        return value;
    }
    private void ValidateMedicineShortcutSlots(IReadOnlyList<uint?> slots)
    {
        if(slots.Count!=33)throw new InvalidDataException("medicine_shortcut_slot_count");
        if(!EnableCombatHpMedicineShortcut||!_hpMedicineShortcutAccepted)
        {
            if(slots.Any(type=>type==34501))throw new InvalidDataException("hp_medicine_shortcut_capability");
            return;
        }
        for(int i=0;i<33;i++)
            if(slots[i] is {} value&&(i==30?value!=34511:i==31?value!=34501:true))
                throw new InvalidDataException("hp_medicine_shortcut_finite_slots");
    }
    private bool TryReceiveMedicineShortcutWorld(MobilePacket packet)
    {
        if(packet.Opcode!=434)return false;
        if(!EnableCombatMedicineShortcut||!_medicineShortcutAccepted)throw new InvalidDataException("medicine_shortcut_capability");
        if(Phase==MobileBootstrapPhase.Leaving)return true;
        if(!WorldOwnerCurrent||Presentation.Hero is null||Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingEnter))throw new InvalidDataException("medicine_shortcut_scope");
        var entries=MobileWorldCodec.DecodeClientDataSync(packet);var itemEntries=entries.Where(e=>e.Kind==0).ToArray();
        if(itemEntries.Length>1)throw new InvalidDataException("medicine_shortcut_duplicate_kind");
        // Kind1 is original tutorial data and is not this owner's state.
        if(itemEntries.Length==0)return true;
        var slots=MobileItemShortcutCodec.Parse(itemEntries[0].Value);
        ValidateMedicineShortcutSlots(slots);
        if(_medicineShortcutExpected is {} expected&&!slots.SequenceEqual(expected))throw new InvalidDataException("medicine_shortcut_save_mismatch");
        if(_medicineShortcutSlots is null||!slots.SequenceEqual(_medicineShortcutSlots))_medicineShortcutIdentity=new();
        _medicineShortcutSlots=slots;_medicineShortcutExpected=null;_medicineShortcutState=MobileMedicineShortcutLoadState.Ready;_medicineShortcutError="";_medicineShortcutSequence=checked(_medicineShortcutSequence+1);
        if(slots[31] is null)_hpMedicineShortcutAutoClearAttempted=false;
        return true;
    }
    private void RetireMedicineShortcut()
    {
        _medicineShortcutSlots=null;_medicineShortcutExpected=null;_medicineShortcutIdentity=null;_medicineShortcutUse=null;_medicineShortcutState=MobileMedicineShortcutLoadState.Unknown;_medicineShortcutError="";_hpMedicineShortcutAutoClearAttempted=false;
    }
}
