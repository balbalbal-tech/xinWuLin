using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public sealed record NewRecordedKillSource(uint EntityId,uint SpawnId,uint MapId,uint PrototypeId,string SourceSha256);
public sealed record NewRecordedKillCandidate(NewRecordedKillSource Source,long Generation,long TargetRevision,string LifeId,int Hp,double X,double Y,double Z);
// NEW bounded user navigation, never an attack/quest capability or recovered GS AI.
public sealed class NewRecordedKillNavigationIntent(TimeProvider? time=null)
{
 readonly TimeProvider clock=time??TimeProvider.System;
 public const int MaximumCandidates=4,TimeoutSeconds=45;
 NewRecordedQuestJournalContext? owner;NewConfiguredWorldPosition? start;NewRecordedKillCandidate[] candidates=[];long began,last;int next;bool moving;
 double goalX,goalZ;
 public bool Active=>owner is not null;
 public bool Moving=>Active&&moving;
 public int Attempts=>next;
 public NewRecordedKillCandidate? Selected{get;private set;}
 public static NewRecordedKillSource[] Sources(ReadOnlyMemory<byte> compiled,uint questId,string definitionSha)
 {
  if(questId is not(1205 or 1208))throw new InvalidDataException("kill_nav_quest");
  using var document=JsonDocument.Parse(compiled);var rows=document.RootElement.GetProperty("quests").EnumerateArray().Where(r=>{using var q=JsonDocument.Parse(r.GetProperty("sourceJson").GetString()!);return q.RootElement.GetProperty("questTypeID").GetUInt32()==questId;}).ToArray();
  if(rows.Length!=1||rows[0].GetProperty("sourceSha256").GetString()!=definitionSha)throw new InvalidDataException("kill_nav_definition");
  var values=rows[0].GetProperty("killTargets").EnumerateArray().Select(r=>new NewRecordedKillSource(r.GetProperty("EntityId").GetUInt32(),r.GetProperty("SpawnId").GetUInt32(),r.GetProperty("MapId").GetUInt32(),r.GetProperty("PrototypeId").GetUInt32(),r.GetProperty("SourceSha256").GetString()!)).ToArray();
  if(values.Length!=210||values.Select(x=>x.EntityId).Distinct().Count()!=210||values.Any(x=>!ValidSource(x)))throw new InvalidDataException("kill_nav_exact_source_set");return values;
 }
 static bool ValidSource(NewRecordedKillSource s)=>s.EntityId>0&&s.SpawnId>0&&s.MapId==1&&s.PrototypeId==1087&&s.SourceSha256 is{Length:64}&&s.SourceSha256.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 // Compiled identity is canonical decoded source; live roster identity is binary source.
 // Do not collapse these domains. Main additionally applies the original full source matcher.
 public static bool SourceHashesMatch(NewRecordedKillSource source,string registryCanonical,string registryBinary,string rosterBinary)=>
  ValidSource(source)&&registryBinary is{Length:64}&&registryBinary.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')&&source.SourceSha256==registryCanonical&&rosterBinary==registryBinary;
 public static bool Valid(NewRecordedKillCandidate c)=>ValidSource(c.Source)&&c.Generation>0&&c.TargetRevision>=0&&!string.IsNullOrEmpty(c.LifeId)&&c.Hp>0&&double.IsFinite(c.X)&&double.IsFinite(c.Y)&&double.IsFinite(c.Z);
 public void Cancel(){owner=null;start=null;candidates=[];Selected=null;moving=false;next=0;}
 public bool Begin(NewRecordedQuestJournalContext context,NewConfiguredWorldPosition position,IReadOnlyList<NewRecordedKillSource> sources,IReadOnlyList<NewRecordedKillCandidate> current)
 {
  Cancel();if(context.Transport is null||context.LocalGeneration<=0||context.ReceiveGeneration<=0||string.IsNullOrWhiteSpace(context.Owner.CharacterId)||context.Owner.LifeSequence<=0||context.Owner.MapEpoch<=0||context.Owner.WorldRevision<0||!double.IsFinite(position.X)||!double.IsFinite(position.Z)||context.Owner.MapId!=1||position.ClientMapId!=1||position.MapEpoch!=context.Owner.MapEpoch||position.Revision!=context.Owner.WorldRevision||sources.Count!=210||sources.Select(x=>x.EntityId).Distinct().Count()!=210||sources.Any(x=>!ValidSource(x))||current.Count>210||current.Select(x=>x.Source.EntityId).Distinct().Count()!=current.Count||current.Any(c=>!Valid(c)||!sources.Contains(c.Source)))return false;
  candidates=current.OrderBy(c=>(c.X-position.X)*(c.X-position.X)+(c.Z-position.Z)*(c.Z-position.Z)).ThenBy(c=>c.Source.EntityId).Take(MaximumCandidates).ToArray();
  if(candidates.Length==0)return false;owner=context;start=position;began=last=clock.GetTimestamp();return true;
 }
 bool Current(NewRecordedQuestJournalContext context)
 {
  if(owner is not{} held)return false;long now=clock.GetTimestamp();if(now<last){Cancel();return false;}last=now;double elapsed=clock.GetElapsedTime(began,now).TotalSeconds;
  if(!double.IsFinite(elapsed)||elapsed<0||elapsed>=TimeoutSeconds||!NewRecordedQuestJournalClientState.SameEntry(held,context)||context.Owner.WorldRevision<held.Owner.WorldRevision){Cancel();return false;}return true;
 }
 public bool TryNext(NewRecordedQuestJournalContext context,NewConfiguredWorldPosition position,out NewRecordedKillCandidate? candidate)
 {
  candidate=null;if(!Current(context)||moving||start!=position||next>=candidates.Length){Cancel();return false;}candidate=candidates[next++];return true;
 }
 public bool BindMove(NewRecordedQuestJournalContext context,NewConfiguredWorldPosition position,NewRecordedKillCandidate candidate,double x,double z)
 {
  if(!Current(context)||moving||start!=position||next<1||candidates[next-1]!=candidate||!double.IsFinite(x)||!double.IsFinite(z)||x==position.X&&z==position.Z){Cancel();return false;}
  Selected=candidate;goalX=x;goalZ=z;moving=true;return true;
 }
 public bool Observe(NewRecordedQuestJournalContext context,NewConfiguredWorldPosition position,NewRecordedKillCandidate? current,bool mayContinue,bool ownMovePending,bool settled)
 {
  if(!Current(context)||!moving||start is not{} from)return false;
  if(!mayContinue||current is null||current!=Selected||position.ClientMapId!=from.ClientMapId||position.RuntimeMapId!=from.RuntimeMapId||position.MapEpoch!=from.MapEpoch||position.Revision<from.Revision||position.Revision>from.Revision+1){Cancel();return false;}
  if(position.Revision!=from.Revision+1||ownMovePending||!settled||position.X!=goalX||position.Z!=goalZ)return false;Cancel();return true;
 }
}
