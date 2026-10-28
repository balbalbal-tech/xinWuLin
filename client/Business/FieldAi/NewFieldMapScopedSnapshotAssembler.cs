using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.FieldAi;

// Isolated cue-only map93 assembler. Main still enforces negotiated transport/entry scope; HP is forbidden.
// Complete source closure precedes current-life filtering; partial packets never move actors.
internal sealed class NewFieldMapScopedSnapshotAssembler
{
 private NewFieldMapScopedScope? scope,remembered;private long local,nextRequest,lastFrame,lastCue;private double lastTime=-1,sentAt;private int pendingBytes;private NewFieldMapScopedPoll? pending;
 private readonly Dictionary<uint,NewFieldMapScopedActor> actors=new();private readonly Dictionary<uint,NewFieldMapScopedLife> lives=new();private readonly Dictionary<uint,NewFieldMapScopedPose> current=new();private readonly Dictionary<uint,double> times=new();private readonly Dictionary<int,NewFieldMapScopedFramePart> parts=new();
 internal void Bind(long generation,NewFieldMapScopedScope value,IReadOnlyCollection<NewFieldMapScopedActor> sourceActors)
 {
  NewConfiguredMapScopedFieldPresentation.Validate(value);if(generation<1||sourceActors.Count!=55||sourceActors.Any(x=>x is null)||sourceActors.Select(x=>x.EntityId).Distinct().Count()!=55)throw new InvalidDataException("field_map_scoped_client_bind");foreach(var a in sourceActors)NewConfiguredMapScopedFieldPresentation.Validate(a);if(sourceActors.Count(x=>x.MotionKind=="Static")!=0||sourceActors.Count(x=>x.Attack is not null)!=55)throw new InvalidDataException("field_map_scoped_classification_closure");
  Clear();if(remembered!=value||local!=generation){lastFrame=lastCue=0;remembered=value;}local=generation;scope=value;foreach(var a in sourceActors)actors.Add(a.EntityId,a);
 }
 internal void ObserveHealth(long generation,NewFieldMapScopedScope value,IReadOnlyCollection<NewFieldMapScopedLife> admitted)
 {
  if(generation!=local||scope!=value)return;
  // Existing API consumes a full published health snapshot, not wire deltas. Own the batch and
  // validate all rows first: a late regression/foreign/duplicate must not update an earlier row.
  ArgumentNullException.ThrowIfNull(admitted);if(admitted.Count!=55)throw new InvalidDataException("field_map_scoped_health_closure");var selected=admitted.ToArray();
  if(selected.Length!=55||selected.Any(x=>x is null)||selected.Select(x=>x.EntityId).Distinct().Count()!=55||!actors.Keys.ToHashSet().SetEquals(selected.Select(x=>x.EntityId))||selected.Any(x=>x.Generation<1||x.TargetRevision<1))throw new InvalidDataException("field_map_scoped_health_closure");
  foreach(var row in selected)if(lives.TryGetValue(row.EntityId,out var old)&&(row.Generation<old.Generation||row.Generation==old.Generation&&row.TargetRevision<old.TargetRevision))throw new InvalidDataException("field_map_scoped_health_regression");
  foreach(var row in selected){lives.TryGetValue(row.EntityId,out var old);if(old!=row){current.Remove(row.EntityId);times.Remove(row.EntityId);}lives[row.EntityId]=row;}
 }
 private bool Clock(double now){if(!double.IsFinite(now)||now<0||now<lastTime){Clear();return false;}lastTime=now;return true;}
 private void RetirePending(){pending=null;parts.Clear();pendingBytes=0;}
 internal NewFieldMapScopedPoll? BeginPoll(long generation,NewFieldMapScopedScope value,long worldRevision,double now)
 {
  if(generation!=local||scope!=value||!Clock(now)||worldRevision<1||lives.Count!=55)return null;if(pending is not null&&now-sentAt<=500)return null;if(nextRequest==long.MaxValue){Clear();return null;}RetirePending();pending=new(4,NewConfiguredMapScopedFieldPresentation.Mode,++nextRequest,value,worldRevision,lastCue);sentAt=now;return pending;
 }
 internal NewFieldMapScopedBatch? Accept(long generation,NewFieldMapScopedScope value,long worldRevision,ReadOnlyMemory<byte> raw,double now)
 {
  // Decode owns strings/arrays and enforces the actual raw length, not a caller supplied estimate.
  var part=NewConfiguredMapScopedFieldPresentation.Decode(raw);if(generation!=local||scope!=value||!Clock(now)||pending is not{} request)return null;if(part.RequestId!=request.RequestId||part.Scope!=value)return null;
  if(now-sentAt>500||part.WorldRevision!=worldRevision||part.WorldRevision!=request.WorldRevision||part.FrameSequence<=lastFrame){RetirePending();return null;}
  if(parts.ContainsKey(part.PartIndex)||parts.Values.Any(x=>x.FrameSequence!=part.FrameSequence||x.PartCount!=part.PartCount||x.TotalActors!=part.TotalActors))throw new InvalidDataException("field_map_scoped_part_alias_or_duplicate");pendingBytes=checked(pendingBytes+raw.Length);if(pendingBytes>NewConfiguredMapScopedFieldPresentation.MaximumFrameBytes){RetirePending();throw new InvalidDataException("field_map_scoped_assembled_raw_budget");}
  parts.Add(part.PartIndex,part);if(parts.Count!=2)return null;var all=parts.OrderBy(x=>x.Key).SelectMany(x=>x.Value.Poses).ToArray();var cues=parts.Values.SelectMany(x=>x.Cues).OrderBy(x=>x.Sequence).ToArray();RetirePending();
  if(all.Length!=55||all.Select(x=>x.EntityId).Distinct().Count()!=55||!actors.Keys.ToHashSet().SetEquals(all.Select(x=>x.EntityId))||cues.Length>55||cues.Select(x=>x.Sequence).Distinct().Count()!=cues.Length)throw new InvalidDataException("field_map_scoped_complete_source_closure");
  var accepted=new Dictionary<uint,NewFieldMapScopedPose>();foreach(var p in all)
  {
   var source=actors[p.EntityId];if(p.PrototypeId!=source.PrototypeId||p.SourceModelId!=source.SourceModelId||p.MotionKind!=source.MotionKind||p.PresentationKind!=source.PresentationKind)throw new InvalidDataException("field_map_scoped_source_presentation_alias");
   if(source.MotionKind=="Static"&&(p.X!=source.SourceX||p.Z!=source.SourceZ||p.Moving||p.PoseRevision!=1))throw new InvalidDataException("field_map_scoped_static_cannot_move");
   var life=lives[p.EntityId];if(!life.Alive||p.Generation!=life.Generation||p.TargetRevision!=life.TargetRevision)continue;
   if(current.TryGetValue(p.EntityId,out var old)){if(p.Generation==old.Generation&&p.PoseRevision<old.PoseRevision)continue;if(p.Generation==old.Generation&&p.PoseRevision==old.PoseRevision&&(p with{Moving=old.Moving})!=old)throw new InvalidDataException("field_map_scoped_pose_alias");}accepted.Add(p.EntityId,p);
  }
  var admittedCues=new List<NewFieldMapScopedCue>();foreach(var c in cues)
  {var source=actors[c.EntityId];var binding=source.Attack;if(binding is null||source.MotionKind!="NEW-Chase"||c.DisplaySpellId!=binding.DisplaySpellId||c.SourceLevelRecordId!=binding.SourceLevelRecordId||c.SourceAnimation!=binding.SourceAnimation||c.PresentationKind!=source.PresentationKind)throw new InvalidDataException("field_map_scoped_cue_source_binding");if(c.Sequence<=lastCue||c.ServerAgeMilliseconds+now-sentAt>250||!accepted.ContainsKey(c.EntityId))continue;admittedCues.Add(c);}
  foreach(var p in accepted.Values){current[p.EntityId]=p;times[p.EntityId]=now;}lastFrame=part.FrameSequence;if(cues.Length>0)lastCue=Math.Max(lastCue,cues[^1].Sequence);return new(value,accepted.Values.ToArray(),admittedCues.ToArray());
 }
 internal bool TryPose(long generation,NewFieldMapScopedScope value,uint entity,long life,long targetRevision,double now,out long revision)
 {revision=0;if(generation!=local||scope!=value||!Clock(now)||!current.TryGetValue(entity,out var p)||!times.TryGetValue(entity,out var at)||now-at>500||p.Generation!=life||p.TargetRevision!=targetRevision||!lives.TryGetValue(entity,out var h)||!h.Alive)return false;revision=p.PoseRevision;return true;}
 internal void Clear(){scope=null;RetirePending();actors.Clear();lives.Clear();current.Clear();times.Clear();lastTime=-1;sentAt=0;}
}
