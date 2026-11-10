using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// User navigation only; these facts never grant a task operation or NPC capability.
public sealed class NewRecordedTaskNavigationIntent(TimeProvider? time=null)
{
 readonly TimeProvider clock=time??TimeProvider.System;
 public const int DeadlineMilliseconds=60000;
 public enum Phase { None, GuideApproach, TravelStarted, TravelAttempted, AwaitEntry, FreshRead, NpcApproach, LandmarkApproach, ArrivalRead, KillApproach }
 public Phase Stage{get;private set;}
 public NewRecordedQuestJournalContext? Owner{get;private set;}
 public NewRecordedQuestLogRow? SelectedFact{get;private set;}
 public string DefinitionSha{get;private set;}="";
 public string DeploymentSha{get;private set;}="";
 public string PortalKey{get;private set;}="";
 public long Generation{get;private set;}
 public long ReadId{get;private set;}
 public long ReadView{get;private set;}
 public long TravelRevision{get;private set;}
 long started;
 public bool Active=>Stage!=Phase.None;
 public static bool Stable(NewRecordedQuestJournalContext a,NewRecordedQuestJournalContext b)=>ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.ReceiveGeneration==b.ReceiveGeneration&&a.Owner.CharacterId==b.Owner.CharacterId&&a.Owner.ConnectionGeneration==b.Owner.ConnectionGeneration&&a.Owner.LifeSequence==b.Owner.LifeSequence;
 public static bool Row(NewRecordedQuestLogRow row,string source)
 {
  string primitive=row.QuestId switch{1204 or 1207=>"Talk",1205 or 1208=>"Kill",1206 or 1209=>"Guide",_=>""};
  int target=primitive=="Kill"?3:1;
  return primitive!=""&&row.Primitive==primitive&&row.TargetCount==target&&!row.RewardReceiptVerified&&!row.ExecutionEnabled&&row.DefinitionSourceSha256==source&&
   ((row.QuestId is 1204 or 1207 or 1206 or 1209)&&row.Category=="Accepted"&&row.Progress==0||(row.QuestId is 1205 or 1208)&&row.Category=="Accepted"&&row.Progress is >=0 and <3||row.Category=="AwaitingSubmit"&&row.Progress==target);
 }
 static bool SameFact(NewRecordedQuestLogRow actual,NewRecordedQuestLogRow held)=>Row(actual,held.DefinitionSourceSha256)&&actual.QuestId==held.QuestId&&actual.Primitive==held.Primitive&&actual.Category==held.Category&&actual.Progress==held.Progress&&actual.TargetCount==held.TargetCount;
 public void Cancel(){Stage=Phase.None;Owner=null;SelectedFact=null;PortalKey="";ReadId=ReadView=0;Generation=checked(Generation+1);}
 public bool Start(NewRecordedQuestJournalContext owner,NewRecordedQuestLogReply reply,string source,string deployment,string portal,uint selectedQuestId=1204)
 {
  Cancel();if(!reply.Accepted||reply.ExecutionEnabled||reply.Scope is not{} scope||!NewRecordedQuestJournalClientState.SameEntry(owner,owner with{Owner=scope.Owner})||scope.Owner.WorldRevision>owner.Owner.WorldRevision||scope.DeploymentSha256!=deployment||reply.Rows.Count(x=>x.QuestId==selectedQuestId)!=1||reply.Rows.Count(x=>x.QuestId==selectedQuestId&&Row(x,source))!=1||owner.Owner.MapId!=1&&string.IsNullOrEmpty(portal))return false;
  SelectedFact=reply.Rows.Single(x=>x.QuestId==selectedQuestId);Owner=owner;DefinitionSha=source;DeploymentSha=deployment;PortalKey=portal;started=clock.GetTimestamp();Stage=owner.Owner.MapId==1?Phase.AwaitEntry:Phase.GuideApproach;return true;
 }
 // Feedback only. The order matches the original stop predicate; no new
 // continuation capability or remembered authority is created by this reason.
 public enum StopReason { None, NotActive, ClockUnconfirmed, DeadlineExpired, ScopeChanged }
 public bool Tick(NewRecordedQuestJournalContext current)=>Tick(current,out _);
 public bool Tick(NewRecordedQuestJournalContext current,out StopReason reason)
 {
  reason=StopReason.NotActive;
  if(!Active||Owner is not{} owner)return false;double age=clock.GetElapsedTime(started,clock.GetTimestamp()).TotalMilliseconds;
  reason=!double.IsFinite(age)||age<0?StopReason.ClockUnconfirmed:
   age>=DeadlineMilliseconds?StopReason.DeadlineExpired:
   !Stable(owner,current)||owner.Owner.MapId!=current.Owner.MapId||owner.Owner.MapEpoch!=current.Owner.MapEpoch||current.Owner.WorldRevision<owner.Owner.WorldRevision?StopReason.ScopeChanged:StopReason.None;
  if(reason!=StopReason.None){Cancel();return false;}return true;
 }
 public bool BeginTravel(NewConfiguredWorldTravelRequest request)
 {
  if(Stage!=Phase.GuideApproach||Owner is not{} owner||request.MapEpoch!=owner.Owner.MapEpoch||request.Revision<owner.Owner.WorldRevision||request.PortalKey!=PortalKey)return false;
  TravelRevision=request.Revision;Stage=Phase.TravelStarted;return true;
 }
 public bool Dispatch(NewConfiguredWorldTravelRequest request)
 {
  if(Stage!=Phase.TravelStarted||Owner is not{} owner||request.MapEpoch!=owner.Owner.MapEpoch||request.Revision!=TravelRevision||request.PortalKey!=PortalKey)return false;
  Stage=Phase.TravelAttempted;return true;
 }
 public bool Arrive(NewRecordedQuestJournalContext next)
 {
  if(Stage!=Phase.TravelAttempted||Owner is not{} old||!Stable(old,next)||next.Owner.MapId!=1||next.Owner.MapEpoch!=old.Owner.MapEpoch+1||next.Owner.WorldRevision<=TravelRevision){Cancel();return false;}
  Owner=next;Stage=Phase.AwaitEntry;return true;
 }
 public bool BindRead(NewRecordedQuestLogRequest request)
 {
  if(Stage!=Phase.AwaitEntry||Owner is not{} owner||!NewRecordedQuestLogProtocol.SameEntry(owner.Owner,request.Owner)||request.Owner.WorldRevision<owner.Owner.WorldRevision)return false;
  ReadId=request.RequestId;ReadView=request.ViewGeneration;Stage=Phase.FreshRead;return true;
 }
 public bool AcceptRead(NewRecordedQuestLogReply reply)
 {
  if(Stage!=Phase.FreshRead||Owner is not{} owner||reply.RequestId!=ReadId||reply.ViewGeneration!=ReadView||!reply.Accepted||reply.ExecutionEnabled||reply.Scope is not{} scope||!NewRecordedQuestLogProtocol.SameEntry(owner.Owner,scope.Owner)||scope.DeploymentSha256!=DeploymentSha||SelectedFact is not{} held||reply.Rows.Count(x=>SameFact(x,held))!=1){Cancel();return false;}
  Stage=Phase.NpcApproach;return true;
 }
 public bool KillTarget=>SelectedFact is{QuestId:1205 or 1208,Primitive:"Kill",Category:"Accepted",Progress:>=0 and <3,TargetCount:3};
 public bool BeginKill(){if(Stage!=Phase.NpcApproach||!KillTarget)return false;Stage=Phase.KillApproach;return true;}
 public bool GuideLandmark=>SelectedFact is{QuestId:1206 or 1209,Primitive:"Guide",Category:"Accepted",Progress:0,TargetCount:1};
 public bool BeginLandmark()
 {if(Stage!=Phase.NpcApproach||!GuideLandmark)return false;Stage=Phase.LandmarkApproach;return true;}
 public bool BindArrivalRead(NewRecordedQuestLogRequest request)
 {
  if(Stage!=Phase.LandmarkApproach||!GuideLandmark||Owner is not{} owner||!NewRecordedQuestLogProtocol.SameEntry(owner.Owner,request.Owner)||request.Owner.WorldRevision<owner.Owner.WorldRevision)return false;
  ReadId=request.RequestId;ReadView=request.ViewGeneration;Stage=Phase.ArrivalRead;return true;
 }
 // Terminal observation only. A natural Visit may change Active0 to Ready1;
 // this result grants no continuation, Submit or other task operation.
 public string? ObserveGuideArrival(NewRecordedQuestLogReply reply)
 {
  if(Stage is not(Phase.FreshRead or Phase.ArrivalRead)||!GuideLandmark||Owner is not{} owner||reply.RequestId!=ReadId||reply.ViewGeneration!=ReadView||!reply.Accepted||reply.ExecutionEnabled||reply.Scope is not{} scope||!NewRecordedQuestLogProtocol.SameEntry(owner.Owner,scope.Owner)||scope.DeploymentSha256!=DeploymentSha)return null;
  var rows=reply.Rows.Where(x=>x.QuestId==SelectedFact!.QuestId).ToArray();if(rows.Length!=1)return null;var row=rows[0];
  if(row.Primitive!="Guide"||row.TargetCount!=1||row.DefinitionSourceSha256!=DefinitionSha||row.RewardReceiptVerified||row.ExecutionEnabled)return null;
  return row.Category=="AwaitingSubmit"&&row.Progress==1?"Ready":row.Category=="Accepted"&&row.Progress==0?"Active":null;
 }

}
