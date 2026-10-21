using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed record ChanyuanLearningSnapshot(MobileChanyuanLearningState? Value,bool Pending,string Error);
public sealed partial class MobileBootstrapClient
{
    public bool EnableChanyuanRecovery {get;init;}=true;
    private sealed record ChanyuanOperation(MobileChanyuanLearningRequest Request,ushort Opcode,object Hero,long Connection,long Epoch);
    private bool _chanyuanAccepted,_chanyuanSending,_chanyuanOpenAfterState;
    private ChanyuanOperation? _chanyuanPending,_chanyuanRetired;
    private MobileChanyuanLearningState? _chanyuanState;
    private string _chanyuanError="";
    private CancellationTokenSource _chanyuanCancellation=new();
    public bool CanUseChanyuanRecovery=>EnableChanyuanRecovery&&_chanyuanAccepted&&BladeRootMode&&CanUseBladeRootPresentation;
    public ChanyuanLearningSnapshot ChanyuanLearning=>new(_chanyuanState,_chanyuanPending is not null,_chanyuanError);
    private bool ChanyuanLearningIdle=>CanUseChanyuanRecovery&&_tumoState?.MapId==25&&TumoIdle&&!TumoPending&&
        _rootWeaponOperation is null&&_rootMedicineOperation is null&&EquipmentState is{Active:true,Busy:false};
    public bool CanRequestChanyuanLearning=>ChanyuanLearningIdle&&_tumoState?.Weapon is{Approved:true,Type:1010}&&_chanyuanState is{Learned:false,Status:not "capacity"};
    public bool TryRequestChanyuanState()=>SubmitChanyuan("state");
    public bool TryOpenChanyuan(uint teacher)
    {
        if(teacher!=MobileChanyuanContract.TeacherSourceUid||!CanRequestChanyuanLearning)return false;
        _chanyuanOpenAfterState=true;if(SubmitChanyuan("state"))return true;
        _chanyuanOpenAfterState=false;return false;
    }
    public bool TryLearnChanyuan()=>ChanyuanLearningIdle&&_chanyuanState is{Learned:false,CanLearn:true,Busy:false}&&SubmitChanyuan("learn");
    private bool SubmitChanyuan(string action)
    {
        if(!CanUseChanyuanRecovery||_chanyuanPending is not null||_tumoState is not{MapId:25,Weapon:{}} owner||
            Presentation.Hero is not{} hero||action!="state"&&!ChanyuanLearningIdle)return false;
        var state=_chanyuanState;
        var request=new MobileChanyuanLearningRequest{RequestId=Guid.NewGuid().ToString("N"),Action=action,
            CharacterId=owner.CharacterId,Generation=owner.Generation,MovementSession=owner.MovementSession,MapId=owner.MapId,
            ExpectedEquipmentRevision=state?.EquipmentRevision??owner.Weapon.InventoryRevision,
            ExpectedPlayerRevision=state?.PlayerRevision??owner.PlayerRevision,ExpectedActorRevision=state?.ActorRevision??owner.PositionRevision,
            ExpectedStateSequence=state?.Sequence??0,ContactToken=action=="learn"?state?.ContactToken??"":""};
        ushort op=action=="learn"?MobileChanyuanLearningContract.Learn:MobileChanyuanLearningContract.Open;
        if(!MobileChanyuanLearningContract.Request(op,request))return false;
        _chanyuanSending=true;
        try{SendControl(op,request);_chanyuanPending=new(request,op,hero,ConnectionGeneration,ScopeEpoch);_chanyuanError="";return true;}
        finally{_chanyuanSending=false;}
    }
    private bool AdmitChanyuanControl(ushort op,Versioned value)=>_chanyuanSending&&CanUseChanyuanRecovery&&_chanyuanPending is null&&
        value is MobileChanyuanLearningRequest r&&MobileChanyuanLearningContract.Request(op,r);
    private Versioned PrepareChanyuanAuthentication(ushort op,Versioned value)
    {
        bool enable=BladeRootMode&&EnableChanyuanRecovery;
        void Check(string? id,int version,string? sha)
        {if((id is not null||version!=0||sha is not null)&&(!enable||!MobileChanyuanLearningContract.Capability(id,version,sha)))throw new InvalidOperationException("chanyuan_auth_request");}
        if(op is Op.AuthLogin or Op.AuthRegister&&value is AuthRequest a)
        {
            Check(a.ChanyuanPolicyId,a.ChanyuanVersion,a.ChanyuanSha256);_chanyuanAccepted=false;
            return a with{ChanyuanPolicyId=enable?MobileChanyuanContract.PolicyId:null,ChanyuanVersion=enable?MobileChanyuanLearningContract.Version:0,ChanyuanSha256=enable?MobileChanyuanLearningContract.CapabilitySha256:null};
        }
        if(op==Op.AuthResume&&value is ResumeRequest r)
        {
            Check(r.ChanyuanPolicyId,r.ChanyuanVersion,r.ChanyuanSha256);_chanyuanAccepted=false;
            return r with{ChanyuanPolicyId=enable?MobileChanyuanContract.PolicyId:null,ChanyuanVersion=enable?MobileChanyuanLearningContract.Version:0,ChanyuanSha256=enable?MobileChanyuanLearningContract.CapabilitySha256:null};
        }
        if(op==Op.Logout)_chanyuanAccepted=false;return value;
    }
    private void AcceptChanyuanAuthentication(AuthResult a)
    {
        bool advertised=a.ChanyuanPolicyId is not null||a.ChanyuanVersion!=0||a.ChanyuanSha256 is not null;
        bool exact=MobileChanyuanLearningContract.Capability(a.ChanyuanPolicyId,a.ChanyuanVersion,a.ChanyuanSha256);
        if(advertised&&(!exact||!BladeRootMode||!EnableChanyuanRecovery))throw new InvalidDataException("chanyuan_auth_reply");
        _chanyuanAccepted=exact&&BladeRootMode&&EnableChanyuanRecovery;
    }
    private bool CurrentChanyuanOperation(ChanyuanOperation p)=>CanUseChanyuanRecovery&&p.Connection==ConnectionGeneration&&p.Epoch==ScopeEpoch&&
        ReferenceEquals(p.Hero,Presentation.Hero)&&_tumoState is{} s&&s.CharacterId==p.Request.CharacterId&&s.Generation==p.Request.Generation&&
        s.MovementSession==p.Request.MovementSession&&s.MapId==p.Request.MapId;
    private static void MatchChanyuanReply(ChanyuanOperation p,MobileChanyuanLearningReply r)
    {
        var q=p.Request;
        if(!MobileChanyuanLearningContract.ValidReply(r)||r.RequestId!=q.RequestId||r.RequestOpcode!=p.Opcode||r.Action!=q.Action||
            r.CharacterId!=q.CharacterId||r.Generation!=q.Generation||r.MovementSession!=q.MovementSession||r.MapId!=q.MapId)
            throw new InvalidDataException("chanyuan_reply_identity");
    }
    private bool TryReceiveChanyuanControl(Jianxia2.Shared.Packet packet)
    {
        if(packet.Opcode!=MobileChanyuanLearningContract.Reply)return false;
        using var json=JsonDocument.Parse(packet.Payload);
        if(!json.RootElement.TryGetProperty("policyId",out _))return false;
        var r=ReadControl<MobileChanyuanLearningReply>(packet);
        if(Phase==MobileBootstrapPhase.Leaving&&_chanyuanRetired is{} retired&&retired.Connection==ConnectionGeneration&&retired.Epoch+1==ScopeEpoch)
        {MatchChanyuanReply(retired,r);_chanyuanRetired=null;return true;}
        if(!_chanyuanAccepted||_chanyuanPending is not{} p||!CurrentChanyuanOperation(p))throw new InvalidDataException("chanyuan_unsolicited_reply");
        MatchChanyuanReply(p,r);
        if(!Correlate(r.RequestId,p.Opcode))throw new InvalidDataException("chanyuan_reply_correlation");
        AcceptChanyuanState(r.State!);_chanyuanError=r.Accepted?"":r.Code;_chanyuanPending=null;
        bool open=_chanyuanOpenAfterState&&p.Request.Action=="state"&&r.Accepted;_chanyuanOpenAfterState=false;
        if(open&&!SubmitChanyuan("open"))_chanyuanError="chanyuan_contact_not_idle";
        return true;
    }
    private void AcceptChanyuanState(MobileChanyuanLearningState next)
    {
        if(!_chanyuanAccepted||!MobileChanyuanLearningContract.ValidState(next))throw new InvalidDataException("chanyuan_state_shape");
        if(_chanyuanState is{} prior&&next.Sequence<=prior.Sequence)throw new InvalidDataException("chanyuan_state_sequence");
        _chanyuanState=next;
    }
    private void AcceptChanyuanTumoState(MobileTumoDemoState state)
    {
        if(state.Chanyuan is{} next)AcceptChanyuanState(next);
        else if(_chanyuanAccepted&&state.Saved&&state.Status!="loading")throw new InvalidDataException("chanyuan_negotiated_state_missing");
    }
    private ChanyuanOperation? CaptureChanyuanLeavingPrefix()=>_chanyuanPending is{} p&&CurrentChanyuanOperation(p)?p:null;
    private void RetireChanyuan()
    {
        if(_chanyuanPending is{} p){_pending.Remove(p.Request.RequestId);_controlDeadline.Complete(p.Request.RequestId);}
        _chanyuanPending=null;_chanyuanRetired=null;_chanyuanState=null;_chanyuanError="";_chanyuanOpenAfterState=false;
        _chanyuanCancellation.Cancel();_chanyuanCancellation.Dispose();_chanyuanCancellation=new();
    }
}
