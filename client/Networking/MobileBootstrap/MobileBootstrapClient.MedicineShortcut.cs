using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public enum MobileMedicineShortcutLoadState { Unknown,Loading,Ready,Error }
public sealed record MobileMedicineShortcutSnapshot(MobileMedicineShortcutLoadState State,IReadOnlyList<uint?> Slots,long Sequence,bool UseIntentPending,string Error);
public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatMedicineShortcut{get;}
    private bool _medicineShortcutAccepted;
    private IReadOnlyList<uint?>? _medicineShortcutSlots;
    private IReadOnlyList<uint?>? _medicineShortcutExpected;
    private object? _medicineShortcutIdentity;
    private MobileMedicineShortcutLoadState _medicineShortcutState;
    private long _medicineShortcutSequence,_medicineShortcutSentAt;
    private string _medicineShortcutError="";
    private sealed record MedicineShortcutUseIntent(object Hero,long Scope,object Configuration,MobileMedicineItem Item,MobileMedicineState? PriorState,long Started);
    private MedicineShortcutUseIntent? _medicineShortcutUse;
    private static readonly IReadOnlyList<uint?> UnknownMedicineShortcuts=Array.AsReadOnly(new uint?[33]);
    public bool CanUseCombatMedicineShortcut=>EnableCombatMedicineShortcut&&_medicineShortcutAccepted&&CanUseCombatMedicine;
    public MobileMedicineShortcutSnapshot MedicineShortcut=>new(_medicineShortcutState,_medicineShortcutSlots??UnknownMedicineShortcuts,_medicineShortcutSequence,_medicineShortcutUse is not null,_medicineShortcutError);
    private bool MedicineShortcutOperationIdle=>_medicineShortcutExpected is null&&_medicineShortcutUse is null;
    public bool CanBindMedicineShortcut=>_medicinePending is null&&!_medicineUsePending&&CanUseCombatMedicineShortcut&&CanMutateLivingHero&&_medicineShortcutState==MobileMedicineShortcutLoadState.Ready&&_medicineShortcutSlots is not null&&_medicineShortcutExpected is null&&_medicineShortcutUse is null&&Medicine.Item is not null;
    public bool TryBindMedicineShortcut()=>SetMedicineShortcut(34511);
    public bool TryClearMedicineShortcut()=>SetMedicineShortcut(null);
    private bool SetMedicineShortcut(uint? value)
    {
        if(_medicinePending is not null||_medicineUsePending||!CanUseCombatMedicineShortcut||!CanMutateLivingHero||_medicineShortcutState!=MobileMedicineShortcutLoadState.Ready||_medicineShortcutSlots is not {} slots||_medicineShortcutExpected is not null||_medicineShortcutUse is not null||value.HasValue&&!CanBindMedicineShortcut)return false;
        if(slots[30]==value||slots.Where((_,i)=>i!=30).Any(t=>t==34511))return false;
        if(slots[30] is not (null or 34511))return false;
        var next=slots.ToArray();next[30]=value;
        _medicineShortcutExpected=Array.AsReadOnly(next);_medicineShortcutSentAt=_milliseconds();_medicineShortcutState=MobileMedicineShortcutLoadState.Loading;_medicineShortcutError="";
        var packet=MobileWorldCodec.EncodeClientDataSet(new(0,MobileItemShortcutCodec.Format(next)));
        _=Connection.SendPacketAsync(new(packet.Opcode,packet.Payload),_medicineCancellation.Token);return true;
    }
    public bool TryUseMedicineShortcut()
    {
        if(!CanUseCombatMedicineShortcut||!CanMutateLivingHero||_medicineShortcutState!=MobileMedicineShortcutLoadState.Ready||_medicineShortcutExpected is not null||_medicineShortcutUse is not null||_medicineShortcutSlots?[30]!=34511||_medicineShortcutIdentity is not {} identity||Presentation.Hero is not {} hero||Medicine.Item is not {Count:>0} item)return false;
        if(!TryRequestMedicineState())return false;
        _medicineShortcutUse=new(hero,ScopeEpoch,identity,item,Medicine.Value,_milliseconds());_medicineShortcutError="";return true;
    }
    private void TickMedicineShortcut()
    {
        if(_medicineShortcutExpected is not null&&_milliseconds()-_medicineShortcutSentAt>=5000){_medicineShortcutState=MobileMedicineShortcutLoadState.Error;_medicineShortcutError="shortcut_save_waiting_for_completion";}
        if(_medicineShortcutUse is not {} intent)return;
        if(!CanUseCombatMedicineShortcut||!CanMutateLivingHero||ScopeEpoch!=intent.Scope||!ReferenceEquals(Presentation.Hero,intent.Hero)||!ReferenceEquals(_medicineShortcutIdentity,intent.Configuration)||_medicineShortcutSlots?[30]!=34511||_milliseconds()-intent.Started>=5000)
        {_medicineShortcutUse=null;_medicineShortcutError="shortcut_use_intent_retired";return;}
        if(Medicine.State==MobileMedicineLoadState.Loading)return;
        if(ReferenceEquals(Medicine.Value,intent.PriorState))return;
        _medicineShortcutUse=null;
        if(Medicine.State!=MobileMedicineLoadState.Ready||Medicine.Item!=intent.Item||!CanUseMedicine||!TryUseMedicine())_medicineShortcutError="shortcut_medicine_unavailable";
    }
    private Versioned PrepareMedicineShortcutAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a){if(a.CombatMedicineShortcut&&!EnableCombatMedicineShortcut)throw new InvalidOperationException("medicine_shortcut_not_enabled");_medicineShortcutAccepted=false;return a with{CombatMedicineShortcut=EnableCombatMedicineShortcut};}
        if(opcode==Op.AuthResume&&value is ResumeRequest r){if(r.CombatMedicineShortcut&&!EnableCombatMedicineShortcut)throw new InvalidOperationException("medicine_shortcut_not_enabled");_medicineShortcutAccepted=false;return r with{CombatMedicineShortcut=EnableCombatMedicineShortcut};}return value;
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
        if(_medicineShortcutExpected is {} expected&&!slots.SequenceEqual(expected))throw new InvalidDataException("medicine_shortcut_save_mismatch");
        if(_medicineShortcutSlots is null||!slots.SequenceEqual(_medicineShortcutSlots))_medicineShortcutIdentity=new();
        _medicineShortcutSlots=slots;_medicineShortcutExpected=null;_medicineShortcutState=MobileMedicineShortcutLoadState.Ready;_medicineShortcutError="";_medicineShortcutSequence=checked(_medicineShortcutSequence+1);return true;
    }
    private void RetireMedicineShortcut()
    {
        _medicineShortcutSlots=null;_medicineShortcutExpected=null;_medicineShortcutIdentity=null;_medicineShortcutUse=null;_medicineShortcutState=MobileMedicineShortcutLoadState.Unknown;_medicineShortcutError="";
    }
}
