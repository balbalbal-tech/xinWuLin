using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed record RootWeaponSupplySnapshot(MobileRootWeaponSupplyState? Value,bool Pending,string Error);
public sealed partial class MobileBootstrapClient
{
    private sealed class RootWeaponOperation(MobileRootWeaponSupplyRequest request,ushort opcode,object hero,long connection,long epoch)
    {
        internal readonly MobileRootWeaponSupplyRequest Request=request;internal readonly ushort Opcode=opcode;
        internal readonly object Hero=hero;internal readonly long Connection=connection,Epoch=epoch;
        internal readonly MobileRootWeaponPairBuffer Pair=new(request);
    }
    private bool _rootWeaponSupplyAccepted,_rootWeaponSending,_rootWeaponOpenAfterState;
    private RootWeaponOperation? _rootWeaponOperation,_rootWeaponRetired;
    private MobileRootWeaponSupplyState? _rootWeaponState;
    private string _rootWeaponError="";
    private CancellationTokenSource _rootWeaponCancellation=new();
    public bool CanUseRootWeaponSupply=>BladeRootMode&&_rootWeaponSupplyAccepted&&CanUseBladeRootPresentation&&_tumoState?.MapId==25;
    public RootWeaponSupplySnapshot RootWeaponSupply=>new(_rootWeaponState,_rootWeaponOperation is not null,_rootWeaponError);
    private bool RootWeaponIdle=>CanUseRootWeaponSupply&&TumoIdle&&!TumoPending&&_rootMedicineOperation is null&&EquipmentState is{Active:true,Busy:false};
    public bool TryRequestRootWeaponSupplyState()=>SubmitRootWeaponSupply(MobileRootWeaponSupplyContract.State);
    public bool TryOpenRootWeaponSupply(uint target)
    {
        if(target!=MobileRootWeaponSupplyContract.Supplier||!RootWeaponIdle||_rootWeaponOperation is not null)return false;
        _rootWeaponOpenAfterState=true;
        if(SubmitRootWeaponSupply(MobileRootWeaponSupplyContract.State))return true;
        _rootWeaponOpenAfterState=false;return false;
    }
    public bool TryGrantRootWeapons()=>RootWeaponIdle&&_rootWeaponState is{CanGrant:true,HasExtension:false,Busy:false}&&SubmitRootWeaponSupply(MobileRootWeaponSupplyContract.Grant);
    private bool SubmitRootWeaponSupply(ushort op)
    {
        if(!CanUseRootWeaponSupply||_rootWeaponOperation is not null||_tumoState is not{Weapon:{}} owner||Presentation.Hero is not{} hero||
            op!=MobileRootWeaponSupplyContract.State&&!RootWeaponIdle)return false;
        var request=new MobileRootWeaponSupplyRequest{RequestId=Guid.NewGuid().ToString("N"),Action=MobileRootWeaponSupplyContract.Action(op),CharacterId=owner.CharacterId,
            Generation=owner.Generation,MovementSession=owner.MovementSession,MapId=owner.MapId,
            ExpectedOwnerRevision=Math.Max(owner.Weapon.InventoryRevision,_rootWeaponState?.OwnerRevision??0),
            ExpectedPlayerRevision=Math.Max(owner.PlayerRevision,_rootWeaponState?.PlayerRevision??0),ExpectedActorRevision=Math.Max(owner.PositionRevision,_rootWeaponState?.ActorRevision??0),
            ExpectedStateSequence=_rootWeaponState?.Sequence??0,
            ContactToken=op==MobileRootWeaponSupplyContract.Grant?_rootWeaponState?.ContactToken??"":""};
        if(!MobileRootWeaponSupplyContract.ValidRequest(op,request))return false;
        _rootWeaponSending=true;
        try{SendControl(op,request);_rootWeaponOperation=new(request,op,hero,ConnectionGeneration,ScopeEpoch);_rootWeaponError="";return true;}
        finally{_rootWeaponSending=false;}
    }
    private bool AdmitRootWeaponControl(ushort op,Versioned value)=>MobileRootWeaponSupplyContract.IsRequestOpcode(op)&&_rootWeaponSending&&
        CanUseRootWeaponSupply&&_rootWeaponOperation is null&&value is MobileRootWeaponSupplyRequest r&&MobileRootWeaponSupplyContract.ValidRequest(op,r);
    private Versioned PrepareRootWeaponAuthentication(ushort op,Versioned value)
    {
        if(op is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a)
        {if(a.RootWeaponSupplySha256 is not null&&(!BladeRootMode||a.RootWeaponSupplySha256!=MobileRootWeaponSupplyContract.Sha256))throw new InvalidOperationException("root_weapon_supply_auth_request");
            _rootWeaponSupplyAccepted=false;return a with{RootWeaponSupplySha256=BladeRootMode?MobileRootWeaponSupplyContract.Sha256:null};}
        if(op==Op.AuthResume&&value is ResumeRequest r)
        {if(r.RootWeaponSupplySha256 is not null&&(!BladeRootMode||r.RootWeaponSupplySha256!=MobileRootWeaponSupplyContract.Sha256))throw new InvalidOperationException("root_weapon_supply_auth_request");
            _rootWeaponSupplyAccepted=false;return r with{RootWeaponSupplySha256=BladeRootMode?MobileRootWeaponSupplyContract.Sha256:null};}
        if(op==Op.Logout)_rootWeaponSupplyAccepted=false;return value;
    }
    private void AcceptRootWeaponAuthentication(AuthResult a)
    {
        if(a.RootWeaponSupplySha256 is not null&&(!BladeRootMode||a.RootWeaponSupplySha256!=MobileRootWeaponSupplyContract.Sha256))throw new InvalidDataException("root_weapon_supply_auth_reply");
        _rootWeaponSupplyAccepted=BladeRootMode&&a.RootWeaponSupplySha256==MobileRootWeaponSupplyContract.Sha256;
    }
    private bool CurrentRootWeaponOperation(RootWeaponOperation p)=>CanUseRootWeaponSupply&&p.Connection==ConnectionGeneration&&p.Epoch==ScopeEpoch&&
        ReferenceEquals(p.Hero,Presentation.Hero)&&_tumoState is{} s&&s.CharacterId==p.Request.CharacterId&&s.Generation==p.Request.Generation&&s.MovementSession==p.Request.MovementSession&&s.MapId==p.Request.MapId;
    private bool TryReceiveRootWeaponWorld(Jianxia2.MobileWorldProtocol.Packet packet)
    {
        if(packet.Opcode!=102||!BladeRootMode)return false;
        var added=MobileWorldCodec.DecodeInventoryCreate(packet);
        if(!MobileRootWeaponPairBuffer.Namespace(added.Item.Item.Guid,_selectingCharacter)&&MobileRootWeaponInventoryCatalog.Find(added.Item.Item.TypeId) is null)return false;
        if(!_rootWeaponSupplyAccepted||_rootWeaponOperation is not{} p||p.Opcode!=MobileRootWeaponSupplyContract.Grant||!CurrentRootWeaponOperation(p))
            throw new InvalidDataException("root_weapon_supply_unsolicited_102");
        p.Pair.Add(added);return true;
    }
    private void ReceiveRootWeaponControl(Jianxia2.Shared.Packet packet)
    {
        if(!_rootWeaponSupplyAccepted||_rootWeaponOperation is not{} p||!CurrentRootWeaponOperation(p))throw new InvalidDataException("root_weapon_supply_unsolicited_reply");
        var r=ReadControl<MobileRootWeaponSupplyReply>(packet);MobileRootWeaponPairBuffer.ValidateReply(p.Request,p.Opcode,r);
        if(!Correlate(r.RequestId,p.Opcode))throw new InvalidDataException("root_weapon_supply_reply_correlation");
        if(p.Opcode==MobileRootWeaponSupplyContract.Grant)
        {
            var pair=p.Pair.Finish(r);
            if(pair.Count!=0)(EquipmentState??throw new InvalidDataException("root_weapon_supply_inventory_missing")).ApplyRootWeaponPair(pair);
            else if(r.Accepted&&EquipmentState?.Items.Count!=5)throw new InvalidDataException("root_weapon_supply_replay_inventory_missing");
        }
        if(r.State is{} next)
        {
            if(_rootWeaponState is{} previous&&next.Sequence<=previous.Sequence)throw new InvalidDataException("root_weapon_supply_state_sequence");
            _rootWeaponState=next;
        }
        _rootWeaponError=r.Accepted?"":r.Code;_rootWeaponOperation=null;
        bool open=_rootWeaponOpenAfterState&&p.Opcode==MobileRootWeaponSupplyContract.State&&r.Accepted;_rootWeaponOpenAfterState=false;
        if(open&&!SubmitRootWeaponSupply(MobileRootWeaponSupplyContract.Open))_rootWeaponError="root_weapon_supply_contact_not_idle";
        if(r.Accepted&&p.Opcode==MobileRootWeaponSupplyContract.Grant)RequestTumoState();
    }
    private RootWeaponOperation? CaptureRootWeaponLeavingPrefix()=>_rootWeaponOperation is{} p&&CurrentRootWeaponOperation(p)?p:null;
    private bool TryDrainRootWeaponPacket(Jianxia2.Shared.Packet packet)
    {
        if(Phase!=MobileBootstrapPhase.Leaving||_rootWeaponRetired is not{} p||p.Connection!=ConnectionGeneration||p.Epoch+1!=ScopeEpoch)return false;
        if(packet.Opcode==102)
        {
            var added=MobileWorldCodec.DecodeInventoryCreate(new(packet.Opcode,packet.Payload));
            if(!MobileRootWeaponPairBuffer.Namespace(added.Item.Item.Guid,p.Request.CharacterId))return false;
            p.Pair.Add(added);return true;
        }
        if(packet.Opcode!=MobileRootWeaponSupplyContract.Reply)return false;
        var r=ReadControl<MobileRootWeaponSupplyReply>(packet);MobileRootWeaponPairBuffer.ValidateReply(p.Request,p.Opcode,r);
        if(p.Opcode==MobileRootWeaponSupplyContract.Grant)_=p.Pair.Finish(r);
        _rootWeaponRetired=null;return true;
    }
    private void RetireRootWeapons()
    {
        if(_rootWeaponOperation is{} p){_pending.Remove(p.Request.RequestId);_controlDeadline.Complete(p.Request.RequestId);}
        _rootWeaponOperation=null;_rootWeaponRetired=null;_rootWeaponState=null;_rootWeaponError="";_rootWeaponOpenAfterState=false;
        _rootWeaponCancellation.Cancel();_rootWeaponCancellation.Dispose();_rootWeaponCancellation=new();
    }
}
