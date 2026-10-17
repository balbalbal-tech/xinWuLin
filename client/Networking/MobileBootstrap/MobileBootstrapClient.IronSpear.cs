using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileIronSpearLoadState { Unknown,Loading,Ready,Error }
public sealed record MobileIronSpearSnapshot(MobileIronSpearLoadState State,MobileIronSpearState? Value,string Error);
public sealed partial class MobileBootstrapClient
{
    public bool EnableIronSpear{get;}
    private bool _ironSpearAccepted,_ironSpearSending;
    private string? _ironSpearPending;
    private ushort _ironSpearOpcode;
    private MobileIronSpearState? _ironSpearValue;
    private MobileIronSpearLoadState _ironSpearState;
    private string _ironSpearError="";
    private CancellationTokenSource _ironSpearCancellation=new();
    private bool IronSpearAdmitted=>EnableIronSpear&&_ironSpearAccepted;
    public bool CanUseIronSpear=>IronSpearAdmitted&&CanUseCombatPractice;
    public MobileIronSpearSnapshot IronSpear=>new(_ironSpearState,_ironSpearValue,_ironSpearError);
    public bool TryRequestIronSpearState()=>SubmitIronSpear(MobileIronSpearOp.StateRequest,new EmptyRequest());
    public bool TryOpenIronSpear()=>CanMutateLivingHero&&_ironSpearValue is {} s&&SubmitIronSpear(MobileIronSpearOp.Open,new MobileIronSpearOpenRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision});
    public bool TryClaimIronSpear()=>CanMutateLivingHero&&_ironSpearValue is {CanClaim:true,ContactToken.Length:>0} s&&SubmitIronSpear(MobileIronSpearOp.Claim,new MobileIronSpearClaimRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,ContactToken=s.ContactToken,ExpectedPreviewRevision=s.PreviewRevision});
    private bool SubmitIronSpear(ushort opcode,Versioned value)
    {
        if(!CanUseIronSpear||!CanMutateLivingHero||_ironSpearPending is not null||EquipmentState is not {Active:true,Busy:false})return false;
        _ironSpearSending=true;
        try{_ironSpearPending=SendControl(opcode,value);_ironSpearOpcode=opcode;_ironSpearState=MobileIronSpearLoadState.Loading;_ironSpearError="";return true;}
        finally{_ironSpearSending=false;}
    }
    private static bool IsIronSpearRequest(ushort opcode)=>opcode is MobileIronSpearOp.StateRequest or MobileIronSpearOp.Open or MobileIronSpearOp.Claim;
    private bool AdmitIronSpearControl(ushort opcode,Versioned value)=>_ironSpearSending&&CanUseIronSpear&&(opcode switch{MobileIronSpearOp.StateRequest=>value is EmptyRequest,MobileIronSpearOp.Open=>value is MobileIronSpearOpenRequest and not MobileIronSpearClaimRequest,MobileIronSpearOp.Claim=>value is MobileIronSpearClaimRequest,_=>false});
    private Versioned PrepareIronSpearAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a){if(a.IronSpear&&!EnableIronSpear)throw new InvalidOperationException("mobile_iron_spear_not_enabled");_ironSpearAccepted=false;return a with{IronSpear=EnableIronSpear};}
        if(opcode==Op.AuthResume&&value is ResumeRequest r){if(r.IronSpear&&!EnableIronSpear)throw new InvalidOperationException("mobile_iron_spear_not_enabled");_ironSpearAccepted=false;return r with{IronSpear=EnableIronSpear};}return value;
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
        _ironSpearValue=state;_ironSpearState=accepted?MobileIronSpearLoadState.Ready:MobileIronSpearLoadState.Error;_ironSpearError=code;
    }
    private void RetireIronSpear()
    {
        if(_ironSpearPending is {} id){_pending.Remove(id);_controlDeadline.Complete(id);}
        _ironSpearCancellation.Cancel();_ironSpearCancellation.Dispose();_ironSpearCancellation=new();
        _ironSpearPending=null;_ironSpearValue=null;_ironSpearState=MobileIronSpearLoadState.Unknown;_ironSpearError="";
    }
}
