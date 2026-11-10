using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
SourceIdentity.Verify();int count=0;void Check(bool yes,string name){if(!yes)throw new Exception(name);Console.WriteLine($"PASS {++count} {name}");}
string[] ordinary=["owner_scope","request_replay","player_dead","root_or_pose_stale","prepare_changed","pose_stale","ticket_stale_or_expired","confirm_changed","root_conflict","not_ready_or_ineligible"];
(NewTrainingEquipmentClientState State,NewTrainingEquipmentClientContext Context,NewTrainingEquipmentRequest Request,Clock Clock) Prepare()
{
 var clock=new Clock();var s=new NewTrainingEquipmentClientState(clock);var c=new NewTrainingEquipmentClientContext(new object(),1,1,new("fixture",1,25,1,1,1));s.Authenticate(c,NewTrainingEquipmentProtocol.PolicySha256);
 var read=s.Open(c)??throw new Exception("read");var snapshot=new NewTrainingEquipmentSnapshot(c.Owner,14,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.PolicySha256,1,new('a',64),new('b',64),NewTrainingEquipmentProtocol.RawKey,1009,0,false,false,"","",NewTrainingEquipmentProtocol.DamagePolicySha256,25,25,25);
 if(!s.Receive(new(1,NewTrainingEquipmentProtocol.Mode,read.RequestId,true,"state",snapshot),c))throw new Exception("seed");
 var request=s.Prepare(c,NewTrainingEquipmentAction.Claim,true,NewTrainingEquipmentProtocol.TrainingNpcEntity)??throw new Exception("prepare");return(s,c,request,clock);
}
foreach(string code in ordinary.Concat(new[]{"UNRECOGNIZED_PRIVATE_SENTINEL",new string('敏',100)}))foreach(bool late in new[]{false,true})
{
 var x=Prepare();var old=x.State.Last;long view=x.State.ViewGeneration;if(late)x.Clock.Advance(30000);
 var reply=new NewTrainingEquipmentReply(1,NewTrainingEquipmentProtocol.Mode,x.Request.RequestId,false,"Rejected:"+code);
 var actual=NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(reply));
 Check(x.State.Receive(actual,x.Context),"actual client receives synthetic normal reject "+code.Length+late);
 Check(x.State.Status==NewTrainingRejectionGuidance.Describe(reply.Code,late),"fixed guidance selected from actual unknown state "+code.Length+late);
 Check(!x.State.Status.Contains(code,StringComparison.Ordinal),"no raw rejected code echo "+code.Length+late);
 Check(x.State.OutcomeUnknown==late&&x.State.Pending==false&&x.State.IsOpen&&x.State.ViewGeneration==view&&ReferenceEquals(old,x.State.Last),"original rejection state and snapshot retained "+code.Length+late);
 Check(x.State.CanPrepare(x.Context,NewTrainingEquipmentAction.Claim,true)==!late,"guidance does not alter existing mutation gate "+code.Length+late);
 if(late)Check(x.State.Read(x.Context)is null&&x.State.Open(x.Context)is null,"late unknown does not suggest permitted same-session retry");
}
foreach(string code in new[]{"outcome_unknown","closed_or_unknown"})
{
 var x=Prepare();x.State.Receive(new(1,NewTrainingEquipmentProtocol.Mode,x.Request.RequestId,false,"Rejected:"+code),x.Context);
 Check(x.State.OutcomeUnknown&&x.State.Last is null&&x.State.Status=="服务端提交结果未知；请重新连接读取，禁止重发领取或装备","existing special unknown branch unchanged "+code);
}
{
 var x=Prepare();string status=x.State.Status;var other=x.Context with{LocalGeneration=2};
 Check(!x.State.Receive(new(1,NewTrainingEquipmentProtocol.Mode,x.Request.RequestId,false,"Rejected:owner_scope"),other)&&x.State.Status==status,"obsolete session reject cannot write notice");
 Check(!x.State.Receive(new(1,NewTrainingEquipmentProtocol.Mode,x.Request.RequestId+100,false,"Rejected:owner_scope"),x.Context)&&x.State.Status==status,"untracked request reject cannot write notice");
}
Check(NewTrainingRejectionGuidance.Describe("Rejected:Owner_scope",false)==NewTrainingRejectionGuidance.Describe("Rejected:unmapped",false),"whitelist exact ordinal case generic fallback");
Console.WriteLine($"TRAINING_REJECTION_GUIDANCE_PASS {count}; actual client state/protocol with synthetic replies, not actual service rejection or native layout");
sealed class Clock:TimeProvider{long now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;internal void Advance(long ms)=>now+=ms;}
