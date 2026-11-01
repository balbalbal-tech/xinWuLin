using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// User navigation only; these facts never grant a task operation or NPC capability.
public sealed class NewRecordedTaskNavigationIntent(TimeProvider? time=null)
{
 readonly TimeProvider clock=time??TimeProvider.System;
 public const int DeadlineMilliseconds=60000;
 public enum Phase { None, GuideApproach, TravelStarted, TravelAttempted, AwaitEntry, FreshRead, NpcApproach }
 public Phase Stage{get;private set;}
 public NewRecordedQuestJournalContext? Owner{get;private set;}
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
 public static bool Row(NewRecordedQuestLogRow row,string source)=>row.QuestId==1204&&row.Primitive=="Talk"&&row.Category=="Accepted"&&row.Progress==0&&row.TargetCount==1&&!row.RewardReceiptVerified&&!row.ExecutionEnabled&&row.DefinitionSourceSha256==source;
 public void Cancel(){Stage=Phase.None;Owner=null;PortalKey="";ReadId=ReadView=0;Generation=checked(Generation+1);}
 public bool Start(NewRecordedQuestJournalContext owner,NewRecordedQuestLogReply reply,string source,string deployment,string portal)
 {
  Cancel();if(!reply.Accepted||reply.ExecutionEnabled||reply.Scope is not{} scope||!NewRecordedQuestJournalClientState.SameEntry(owner,owner with{Owner=scope.Owner})||scope.Owner.WorldRevision>owner.Owner.WorldRevision||scope.DeploymentSha256!=deployment||reply.Rows.Count(x=>Row(x,source))!=1||owner.Owner.MapId!=1&&string.IsNullOrEmpty(portal))return false;
  Owner=owner;DefinitionSha=source;DeploymentSha=deployment;PortalKey=portal;started=clock.GetTimestamp();Stage=owner.Owner.MapId==1?Phase.AwaitEntry:Phase.GuideApproach;return true;
 }
 public bool Tick(NewRecordedQuestJournalContext current)
 {
  if(!Active||Owner is not{} owner)return false;double age=clock.GetElapsedTime(started,clock.GetTimestamp()).TotalMilliseconds;
  if(!double.IsFinite(age)||age<0||age>=DeadlineMilliseconds||!Stable(owner,current)||owner.Owner.MapId!=current.Owner.MapId||owner.Owner.MapEpoch!=current.Owner.MapEpoch||current.Owner.WorldRevision<owner.Owner.WorldRevision){Cancel();return false;}return true;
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
  if(Stage!=Phase.FreshRead||Owner is not{} owner||reply.RequestId!=ReadId||reply.ViewGeneration!=ReadView||!reply.Accepted||reply.ExecutionEnabled||reply.Scope is not{} scope||!NewRecordedQuestLogProtocol.SameEntry(owner.Owner,scope.Owner)||scope.DeploymentSha256!=DeploymentSha||reply.Rows.Count(x=>Row(x,DefinitionSha))!=1){Cancel();return false;}
  Stage=Phase.NpcApproach;return true;
 }
}
