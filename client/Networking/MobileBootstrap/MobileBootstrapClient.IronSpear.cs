using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileIronSpearLoadState { Unknown,Loading,Ready,Error }
public sealed record MobileIronSpearSnapshot(MobileIronSpearLoadState State,MobileIronSpearState? Value,string Error);
public sealed partial class MobileBootstrapClient
{
    public bool EnableIronSpear{get;}
    public bool EnableWeaponSupply{get;}
    public bool EnableWeaponInstance{get;}
    public bool EnableEquipmentCombat{get;}
    private int _weaponSupplyAcceptedVersion;
    private bool WeaponSupplyAdmitted=>EnableWeaponSupply&&_weaponSupplyAcceptedVersion==MobileWeaponSupplyCatalog.Version;
    private bool _ironSpearAccepted,_ironSpearSending;
    private string? _ironSpearPending;
    private ushort _ironSpearOpcode;
    private MobileIronSpearState? _ironSpearValue;
    private MobileIronSpearLoadState _ironSpearState;
    private string _ironSpearError="";
    private CancellationTokenSource _ironSpearCancellation=new();
    private bool IronSpearAdmitted=>EnableIronSpear&&_ironSpearAccepted;
    public bool CanUseWeaponSupply=>WeaponSupplyAdmitted&&CanUseIronSpear;
    public bool CanUseIronSpear=>IronSpearAdmitted&&CanUseCombatPractice;
    public MobileIronSpearSnapshot IronSpear
    {get{TickIronSpearContact();return new(_ironSpearState,_ironSpearValue,_ironSpearError);}}
    private void TickIronSpearContact()=>_ironSpearValue=MobileIronSpearContactLifetime.Expire(
        _ironSpearValue,_ironSpearPending is not null,_unixMilliseconds());
    public bool TryRequestIronSpearState()=>SubmitIronSpear(MobileIronSpearOp.StateRequest,new EmptyRequest());
    public bool TryOpenIronSpear()=>CanMutateLivingHero&&_ironSpearValue is {} s&&SubmitIronSpear(MobileIronSpearOp.Open,new MobileIronSpearOpenRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision});
    public bool TryClaimIronSpear()=>TryClaimWeaponSupply(0);
    public bool TryClaimWeaponSupply(uint type)
    {
        TickIronSpearContact();
        if(!CanMutateLivingHero||_ironSpearValue is not {ContactToken.Length:>0} s)return false;
        bool legacy=type is 0 or 1006;
        if(legacy?!s.CanClaim:!WeaponSupplyAdmitted||s.Supplies?.SingleOrDefault(x=>x.Type==type) is not {CanClaim:true})return false;
        return SubmitIronSpear(MobileIronSpearOp.Claim,new MobileIronSpearClaimRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,ContactToken=s.ContactToken,ExpectedPreviewRevision=s.PreviewRevision,RequestedType=type,ExpectedSupplyRevision=WeaponSupplyAdmitted?s.SupplyRevision:0});
    }

    private bool SubmitIronSpear(ushort opcode,Versioned value)
    {
        TickIronSpearContact();
        if(!CanUseIronSpear||!CanMutateLivingHero||_ironSpearPending is not null||EquipmentState is not {Active:true,Busy:false})return false;
        // Recheck after the caller constructed its intent: a later Tick may have
        // revoked that lease. State/Open deliberately do not require old contact.
        if(opcode==MobileIronSpearOp.Claim&&!MobileIronSpearContactLifetime.HasCurrentContact(
            _ironSpearValue,(value as MobileIronSpearClaimRequest)?.ContactToken,_unixMilliseconds()))return false;
        _ironSpearSending=true;
        try{_ironSpearPending=SendControl(opcode,value);_ironSpearOpcode=opcode;_ironSpearState=MobileIronSpearLoadState.Loading;_ironSpearError="";return true;}
        finally{_ironSpearSending=false;}
    }
    private static bool IsIronSpearRequest(ushort opcode)=>opcode is MobileIronSpearOp.StateRequest or MobileIronSpearOp.Open or MobileIronSpearOp.Claim;
    private bool AdmitIronSpearControl(ushort opcode,Versioned value)=>_ironSpearSending&&CanUseIronSpear&&(opcode switch{MobileIronSpearOp.StateRequest=>value is EmptyRequest,MobileIronSpearOp.Open=>value is MobileIronSpearOpenRequest and not MobileIronSpearClaimRequest,MobileIronSpearOp.Claim=>value is MobileIronSpearClaimRequest,_=>false});
    private Versioned PrepareIronSpearAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a){if(a.EquipmentCombat&&!EnableEquipmentCombat)throw new InvalidOperationException("mobile_equipment_combat_not_enabled");if(a.WeaponInstance&&!EnableWeaponInstance)throw new InvalidOperationException("mobile_weapon_instance_not_enabled");if(a.IronSpear&&!EnableIronSpear)throw new InvalidOperationException("mobile_iron_spear_not_enabled");if(a.WeaponSupplyVersion!=0&&a.WeaponSupplyVersion!=(EnableWeaponSupply?MobileWeaponSupplyCatalog.Version:0))throw new InvalidOperationException("mobile_weapon_supply_not_enabled");_ironSpearAccepted=false;_weaponSupplyAcceptedVersion=0;return a with{EquipmentCombat=EnableEquipmentCombat,WeaponInstance=EnableWeaponInstance,IronSpear=EnableIronSpear,WeaponSupplyVersion=EnableWeaponSupply?MobileWeaponSupplyCatalog.Version:0};}
        if(opcode==Op.AuthResume&&value is ResumeRequest r){if(r.EquipmentCombat&&!EnableEquipmentCombat)throw new InvalidOperationException("mobile_equipment_combat_not_enabled");if(r.WeaponInstance&&!EnableWeaponInstance)throw new InvalidOperationException("mobile_weapon_instance_not_enabled");if(r.IronSpear&&!EnableIronSpear)throw new InvalidOperationException("mobile_iron_spear_not_enabled");if(r.WeaponSupplyVersion!=0&&r.WeaponSupplyVersion!=(EnableWeaponSupply?MobileWeaponSupplyCatalog.Version:0))throw new InvalidOperationException("mobile_weapon_supply_not_enabled");_ironSpearAccepted=false;_weaponSupplyAcceptedVersion=0;return r with{EquipmentCombat=EnableEquipmentCombat,WeaponInstance=EnableWeaponInstance,IronSpear=EnableIronSpear,WeaponSupplyVersion=EnableWeaponSupply?MobileWeaponSupplyCatalog.Version:0};}return value;
    }
    private void ReceiveIronSpearControl(Jianxia2.Shared.Packet packet)
    {
        if(!IronSpearAdmitted)throw new InvalidDataException("mobile_iron_spear_capability");
        if(!CanUseIronSpear)return;
        MobileIronSpearState? state;string id,code;ushort opcode;bool accepted;
        if(packet.Opcode==MobileIronSpearOp.State){state=ReadControl<MobileIronSpearState>(packet);id=state.RequestId;code=state.Code;opcode=MobileIronSpearOp.StateRequest;accepted=state.Enabled&&string.IsNullOrEmpty(code);}
        else{var reply=ReadControl<MobileIronSpearReply>(packet);state=reply.State;id=reply.RequestId;code=reply.Code;opcode=reply.RequestOpcode;accepted=reply.Accepted;if(accepted&&!reply.Saved)throw new InvalidDataException("mobile_iron_spear_unsaved_reply");}
        if(id!=_ironSpearPending)return;
        if(opcode!=_ironSpearOpcode||!Correlate(id,opcode))throw new InvalidDataException("mobile_iron_spear_correlation");_ironSpearPending=null;
        if(state is null||state.CharacterId!=_selectingCharacter||state.Generation<=0||string.IsNullOrEmpty(state.MovementSession)||state.PositionRevision<1||state.PreviewRevision<1||state.SpearRevision<0||accepted&&(!state.Enabled||!state.Saved))throw new InvalidDataException("mobile_iron_spear_state_owner");
        if(_ironSpearValue is {} previous&&(state.Generation!=previous.Generation||state.MovementSession!=previous.MovementSession||state.PositionRevision<previous.PositionRevision||state.PreviewRevision<previous.PreviewRevision||state.SpearRevision<previous.SpearRevision||previous.Claimed&&!state.Claimed))throw new InvalidDataException("mobile_iron_spear_state_stale");
        var actual=EquipmentState?.Items.SingleOrDefault(x=>x.TypeId==1006);
        if(state.Claimed)
        {
            if(_selectingCharacter is 0 or >=0x40000000u||state.WireGuid!=(0x40000000u|_selectingCharacter)||state.SpearRevision<1||state.BagSlot is <-1 or >=64 or 6 or 7||actual is null||actual.Guid!=state.WireGuid||actual.Storage!=(state.BagSlot<0?0:1)||actual.Slot!=(state.BagSlot<0?10u:(uint)state.BagSlot))throw new InvalidDataException("mobile_iron_spear_state_inventory");
        }
        else if(state.WireGuid!=0||state.SpearRevision!=0||state.BagSlot!=-2||actual is not null)throw new InvalidDataException("mobile_iron_spear_unclaimed_inventory");
        ValidateWeaponSupplyState(state);
        _ironSpearValue=state;_ironSpearState=accepted?MobileIronSpearLoadState.Ready:MobileIronSpearLoadState.Error;_ironSpearError=code;
        ObserveTestSupplyReply(id,opcode,accepted,state,code);
    }
    private void ValidateWeaponSupplyState(MobileIronSpearState state)
    {
        if(!WeaponSupplyAdmitted)
        {if(state.SupplyCatalogVersion!=0||state.SupplyRevision!=0||state.Supplies is not null)throw new InvalidDataException("mobile_weapon_supply_unadmitted_state");return;}
        if(state.SupplyCatalogVersion!=MobileWeaponSupplyCatalog.Version||state.SupplyRevision<0||state.Supplies is null||
            state.Supplies.Count!=MobileWeaponSupplyCatalog.Entries.Count||state.Supplies.Any(x=>x is null)||
            state.Supplies.Select(x=>x.Ordinal).Distinct().Count()!=state.Supplies.Count)
            throw new InvalidDataException("mobile_weapon_supply_state_domain");
        if(_ironSpearValue is {} previous&&state.SupplyRevision<previous.SupplyRevision)throw new InvalidDataException("mobile_weapon_supply_state_stale");
        bool claimed=false;
        foreach(var row in state.Supplies)
        {
            var entry=MobileWeaponSupplyCatalog.FindOrdinal(row.Ordinal);
            if(entry is null||entry.Type!=row.Type)throw new InvalidDataException("mobile_weapon_supply_state_identity");
            var actual=EquipmentState?.Items.SingleOrDefault(x=>x.TypeId==row.Type);
            if(row.Claimed)
            {
                claimed=true;
                if(row.CanClaim||state.SupplyRevision<1||row.WireGuid!=MobileWeaponSupplyCatalog.WireGuid(_selectingCharacter,row.Ordinal)||row.BagSlot is <-1 or >=64 or 6 or 7||actual is null||
                    actual.Guid!=row.WireGuid||actual.Storage!=(row.BagSlot<0?0:1)||actual.Slot!=(row.BagSlot<0?10u:(uint)row.BagSlot))throw new InvalidDataException("mobile_weapon_supply_state_inventory");
            }
            else if(row.WireGuid!=0||row.BagSlot!=-2||actual is not null)throw new InvalidDataException("mobile_weapon_supply_unclaimed_inventory");
            if(_ironSpearValue?.Supplies?.SingleOrDefault(x=>x.Ordinal==row.Ordinal) is {Claimed:true}&&!row.Claimed)throw new InvalidDataException("mobile_weapon_supply_claim_regression");
        }
        if(claimed!=(state.SupplyRevision>0))throw new InvalidDataException("mobile_weapon_supply_revision_balance");
    }
    private void RetireIronSpear()
    {
        if(_ironSpearPending is {} id){_pending.Remove(id);_controlDeadline.Complete(id);}
        _ironSpearCancellation.Cancel();_ironSpearCancellation.Dispose();_ironSpearCancellation=new();
        _ironSpearPending=null;_ironSpearValue=null;_ironSpearState=MobileIronSpearLoadState.Unknown;_ironSpearError="";
    }
}
