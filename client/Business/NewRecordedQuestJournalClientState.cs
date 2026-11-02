using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public sealed record NewRecordedQuestJournalContext(object Transport,long LocalGeneration,long ReceiveGeneration,NewRecordedQuestLogOwner Owner);
public sealed record NewRecordedQuestJournalIngress(object Transport,long LocalGeneration,long ReceiveGeneration);
public sealed record NewRecordedQuestJournalDefinition(uint QuestId,string Title,string SourceSha256);
// Pure readonly state. Neither a task capability nor a cached eligibility decision.
public sealed class NewRecordedQuestJournalClientState(TimeProvider? time=null)
{
 readonly TimeProvider clock=time??TimeProvider.System;
 NewRecordedQuestJournalContext? opened,floorOwner,faultOwner;
 NewRecordedQuestLogRequest? pending;
 NewRecordedQuestLogReply? snapshot,floor;
 IReadOnlyDictionary<uint,NewRecordedQuestJournalDefinition> definitions=new Dictionary<uint,NewRecordedQuestJournalDefinition>();
 string deployment="";long sequence,view,sentAt,lastNow=-1;
 bool visible;
 public bool IsOpen=>visible&&opened is not null;
 public bool HasContext=>opened is not null;
 public bool Pending=>pending is not null;
 public long ViewGeneration=>view;
 public long? PendingRequestId=>pending?.RequestId;
 public string Status{get;private set;}="Unknown";
 public string Code{get;private set;}="";
 public static bool SameEntry(NewRecordedQuestJournalContext a,NewRecordedQuestJournalContext b)=>ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.ReceiveGeneration==b.ReceiveGeneration&&NewRecordedQuestLogProtocol.SameEntry(a.Owner,b.Owner);
 static bool Valid(NewRecordedQuestJournalContext? c)=>c is not null&&c.Transport is not null&&c.LocalGeneration>0&&c.ReceiveGeneration>0&&NewRecordedQuestLogProtocol.OwnerShape(c.Owner);
 long Now(){long n=clock.GetTimestamp();if(n<0||lastNow>=0&&n<lastNow)throw new InvalidDataException("journal_clock_regression");lastNow=n;return n;}
 public void Close(){visible=false;opened=null;pending=null;snapshot=null;view=checked(view+1);Status="Unknown";Code="";}
 public void Invalidate(){Close();floor=null;floorOwner=null;faultOwner=null;definitions=new Dictionary<uint,NewRecordedQuestJournalDefinition>();deployment="";}
 public void Activate(NewRecordedQuestJournalContext owner,string? mode,string deploymentSha,IEnumerable<NewRecordedQuestJournalDefinition> source,bool show=true)
 {
  if(faultOwner is{} failed&&SameEntry(failed,owner))throw new InvalidDataException("journal_faulted_entry_requires_retirement");
  Close();if(!Valid(owner)||mode!=NewRecordedQuestLogProtocol.Mode||!NewRecordedQuestLogProtocol.Hex(deploymentSha))throw new InvalidDataException("journal_activation_scope");
  var rows=source.ToArray();if(rows.Length!=6||rows.Select(x=>x.QuestId).Order().SequenceEqual(new uint[]{1204,1205,1206,1207,1208,1209})!=true||rows.Any(x=>!NewRecordedQuestLogProtocol.Hex(x.SourceSha256)||string.IsNullOrWhiteSpace(x.Title)||x.Title.Length>200||x.Title.Any(char.IsControl)))throw new InvalidDataException("journal_source_definitions");
  if(floorOwner is null||!SameEntry(floorOwner,owner)||deployment!=deploymentSha){floor=null;floorOwner=owner;}
  definitions=rows.ToDictionary(x=>x.QuestId);deployment=deploymentSha;opened=owner;visible=show;_=Now();
 }
 public string Title(uint quest)=>definitions.TryGetValue(quest,out var row)?row.Title:"来源未知";
 public bool Observe(NewRecordedQuestJournalContext? current)
 {
  if(opened is null)return false;
  if(!Valid(current)||!SameEntry(opened,current!)||current!.Owner.WorldRevision<opened.Owner.WorldRevision){Invalidate();return false;}
  opened=current;return true;
 }
 public NewRecordedQuestLogReply? Display(NewRecordedQuestJournalContext? current)=>Observe(current)&&Status=="Confirmed"&&snapshot?.Scope is{} scope&&scope.Owner.WorldRevision<=current!.Owner.WorldRevision?snapshot:null;
 public NewRecordedQuestLogRequest? Read(NewRecordedQuestJournalContext current)
 {
  if(!Observe(current)||pending is not null||Status=="Faulted")return null;
  pending=new(1,NewRecordedQuestLogProtocol.Mode,checked(++sequence),view,current.Owner);sentAt=Now();snapshot=null;Status="Loading";Code="";return pending;
 }
 bool Expire()
 {
  if(pending is null)return false;double age=clock.GetElapsedTime(sentAt,Now()).TotalMilliseconds;
  if(!double.IsFinite(age)||age<0)throw new InvalidDataException("journal_clock_elapsed");
  if(age<NewRecordedQuestLogProtocol.LifetimeMilliseconds)return false;pending=null;snapshot=null;Status="TimedOut";Code="read_timeout";return true;
 }
 public void Tick(NewRecordedQuestJournalContext? current){if(Observe(current))_=Expire();}
 public void Failed(long request){if(pending?.RequestId!=request)return;pending=null;snapshot=null;Status="Unavailable";Code="read_not_confirmed";}
 public bool Receive(NewRecordedQuestJournalIngress ingress,NewRecordedQuestJournalContext? current,bool leaseCurrent,ReadOnlyMemory<byte> bytes)
 {
  if(!Observe(current)||!leaseCurrent||!ReferenceEquals(ingress.Transport,current!.Transport)||ingress.LocalGeneration!=current.LocalGeneration||ingress.ReceiveGeneration!=current.ReceiveGeneration)return false;
  try
  {
   if(Expire()||pending is not{} request)return false;
   var reply=NewRecordedQuestLogProtocol.DecodeReply(bytes);
   if(reply.RequestId!=request.RequestId||reply.ViewGeneration!=request.ViewGeneration)return false;
   pending=null;
   if(!reply.Accepted){snapshot=null;Status="Unavailable";Code=reply.Code;return true;}
   var scope=reply.Scope!;
   if(reply.Code!="observed-recorded-quests"||!NewRecordedQuestLogProtocol.SameEntry(scope.Owner,request.Owner)||!NewRecordedQuestLogProtocol.SameEntry(scope.Owner,current.Owner)||scope.Owner.WorldRevision<request.Owner.WorldRevision||scope.Owner.WorldRevision>current.Owner.WorldRevision||scope.DeploymentSha256!=deployment||reply.Rows.Any(x=>!definitions.TryGetValue(x.QuestId,out var source)||source.SourceSha256!=x.DefinitionSourceSha256))throw new InvalidDataException("journal_reply_authority");
   if(floor?.Scope is{} prior&&(scope.StoreRevision<prior.StoreRevision||scope.StoreRevision==prior.StoreRevision&&(scope.AggregateSha256!=prior.AggregateSha256||!reply.Rows.SequenceEqual(floor.Rows))||scope.StoreRevision>prior.StoreRevision&&scope.AggregateSha256==prior.AggregateSha256))throw new InvalidDataException("journal_root_regression_or_equivocation");
   snapshot=reply with{Rows=reply.Rows.ToArray()};floor=snapshot;floorOwner=current;Status="Confirmed";Code=reply.Code;return true;
  }
  catch(Exception e)when(e is InvalidDataException or System.Text.Json.JsonException or ArgumentException or OverflowException)
  {faultOwner=current;Close();Status="Faulted";throw;}
 }
}
