using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.FieldAi;

// Pure candidate. The future Main adapter must still enforce HP/entry ACK/transport authority.
// Complete source closure precedes current-life filtering; partial packets never move actors.
internal sealed class NewFieldV3SnapshotAssembler
{
 private NewFieldV3Scope? scope,remembered;private long local,nextRequest,lastFrame,lastCue;private double lastTime=-1,sentAt;private int pendingBytes;private NewFieldV3Poll? pending;
 private readonly Dictionary<uint,NewFieldV3Actor> actors=new();private readonly Dictionary<uint,NewFieldV3Life> lives=new();private readonly Dictionary<uint,NewFieldV3Pose> current=new();private readonly Dictionary<uint,double> times=new();private readonly Dictionary<int,NewFieldV3FramePart> parts=new();
 internal void Bind(long generation,NewFieldV3Scope value,IReadOnlyCollection<NewFieldV3Actor> sourceActors)
 {
  NewConfiguredFieldPresentationV3.Validate(value);if(generation<1||sourceActors.Count!=164||sourceActors.Any(x=>x is null)||sourceActors.Select(x=>x.EntityId).Distinct().Count()!=164)throw new InvalidDataException("field_v3_client_bind");foreach(var a in sourceActors)NewConfiguredFieldPresentationV3.Validate(a);if(sourceActors.Count(x=>x.MotionKind=="Static")!=8||sourceActors.Count(x=>x.Attack is not null)!=156)throw new InvalidDataException("field_v3_classification_closure");
  Clear();if(remembered!=value||local!=generation){lastFrame=lastCue=0;remembered=value;}local=generation;scope=value;foreach(var a in sourceActors)actors.Add(a.EntityId,a);
 }
 internal void ObserveHealth(long generation,NewFieldV3Scope value,IReadOnlyCollection<NewFieldV3Life> admitted)
 {
  if(generation!=local||scope!=value)return;
  // Existing API consumes a full published health snapshot, not wire deltas. Own the batch and
  // validate all rows first: a late regression/foreign/duplicate must not update an earlier row.
  ArgumentNullException.ThrowIfNull(admitted);if(admitted.Count!=164)throw new InvalidDataException("field_v3_health_closure");var selected=admitted.ToArray();
  if(selected.Length!=164||selected.Any(x=>x is null)||selected.Select(x=>x.EntityId).Distinct().Count()!=164||!actors.Keys.ToHashSet().SetEquals(selected.Select(x=>x.EntityId))||selected.Any(x=>x.Generation<1||x.TargetRevision<1))throw new InvalidDataException("field_v3_health_closure");
  foreach(var row in selected)if(lives.TryGetValue(row.EntityId,out var old)&&(row.Generation<old.Generation||row.Generation==old.Generation&&row.TargetRevision<old.TargetRevision))throw new InvalidDataException("field_v3_health_regression");
  foreach(var row in selected){lives.TryGetValue(row.EntityId,out var old);if(old!=row){current.Remove(row.EntityId);times.Remove(row.EntityId);}lives[row.EntityId]=row;}
 }
 private bool Clock(double now){if(!double.IsFinite(now)||now<0||now<lastTime){Clear();return false;}lastTime=now;return true;}
 private void RetirePending(){pending=null;parts.Clear();pendingBytes=0;}
 internal NewFieldV3Poll? BeginPoll(long generation,NewFieldV3Scope value,long worldRevision,double now)
 {
  if(generation!=local||scope!=value||!Clock(now)||worldRevision<1||lives.Count!=164)return null;if(pending is not null&&now-sentAt<=500)return null;if(nextRequest==long.MaxValue){Clear();return null;}RetirePending();pending=new(3,NewConfiguredFieldPresentationV3.Mode,++nextRequest,value,worldRevision,lastCue);sentAt=now;return pending;
 }
 internal NewFieldV3Batch? Accept(long generation,NewFieldV3Scope value,long worldRevision,ReadOnlyMemory<byte> raw,double now)
 {
  // Decode owns strings/arrays and enforces the actual raw length, not a caller supplied estimate.
  var part=NewConfiguredFieldPresentationV3.Decode(raw);if(generation!=local||scope!=value||!Clock(now)||pending is not{} request)return null;if(part.RequestId!=request.RequestId||part.Scope!=value)return null;
  if(now-sentAt>500||part.WorldRevision!=worldRevision||part.WorldRevision!=request.WorldRevision||part.FrameSequence<=lastFrame){RetirePending();return null;}
  if(parts.ContainsKey(part.PartIndex)||parts.Values.Any(x=>x.FrameSequence!=part.FrameSequence||x.PartCount!=part.PartCount||x.TotalActors!=part.TotalActors))throw new InvalidDataException("field_v3_part_alias_or_duplicate");pendingBytes=checked(pendingBytes+raw.Length);if(pendingBytes>NewConfiguredFieldPresentationV3.MaximumFrameBytes){RetirePending();throw new InvalidDataException("field_v3_assembled_raw_budget");}
  parts.Add(part.PartIndex,part);if(parts.Count!=6)return null;var all=parts.OrderBy(x=>x.Key).SelectMany(x=>x.Value.Poses).ToArray();var cues=parts.Values.SelectMany(x=>x.Cues).OrderBy(x=>x.Sequence).ToArray();RetirePending();
  if(all.Length!=164||all.Select(x=>x.EntityId).Distinct().Count()!=164||!actors.Keys.ToHashSet().SetEquals(all.Select(x=>x.EntityId))||cues.Length>156||cues.Select(x=>x.Sequence).Distinct().Count()!=cues.Length)throw new InvalidDataException("field_v3_complete_source_closure");
  var accepted=new Dictionary<uint,NewFieldV3Pose>();foreach(var p in all)
  {
   var source=actors[p.EntityId];if(p.PrototypeId!=source.PrototypeId||p.SourceModelId!=source.SourceModelId||p.MotionKind!=source.MotionKind||p.PresentationKind!=source.PresentationKind)throw new InvalidDataException("field_v3_source_presentation_alias");
   if(source.MotionKind=="Static"&&(p.X!=source.SourceX||p.Z!=source.SourceZ||p.Moving||p.PoseRevision!=1))throw new InvalidDataException("field_v3_static_cannot_move");
   var life=lives[p.EntityId];if(!life.Alive||p.Generation!=life.Generation||p.TargetRevision!=life.TargetRevision)continue;
   if(current.TryGetValue(p.EntityId,out var old)){if(p.Generation==old.Generation&&p.PoseRevision<old.PoseRevision)continue;if(p.Generation==old.Generation&&p.PoseRevision==old.PoseRevision&&(p with{Moving=old.Moving})!=old)throw new InvalidDataException("field_v3_pose_alias");}accepted.Add(p.EntityId,p);
  }
  var admittedCues=new List<NewFieldV3Cue>();foreach(var c in cues)
  {var source=actors[c.EntityId];var binding=source.Attack;if(binding is null||source.MotionKind!="NEW-Chase"||c.DisplaySpellId!=binding.DisplaySpellId||c.SourceLevelRecordId!=binding.SourceLevelRecordId||c.SourceAnimation!=binding.SourceAnimation||c.PresentationKind!=source.PresentationKind)throw new InvalidDataException("field_v3_cue_source_binding");if(c.Sequence<=lastCue||c.ServerAgeMilliseconds+now-sentAt>250||!accepted.ContainsKey(c.EntityId))continue;admittedCues.Add(c);}
  foreach(var p in accepted.Values){current[p.EntityId]=p;times[p.EntityId]=now;}lastFrame=part.FrameSequence;if(cues.Length>0)lastCue=Math.Max(lastCue,cues[^1].Sequence);return new(value,accepted.Values.ToArray(),admittedCues.ToArray());
 }
 internal bool TryPose(long generation,NewFieldV3Scope value,uint entity,long life,long targetRevision,double now,out long revision)
 {revision=0;if(generation!=local||scope!=value||!Clock(now)||!current.TryGetValue(entity,out var p)||!times.TryGetValue(entity,out var at)||now-at>500||p.Generation!=life||p.TargetRevision!=targetRevision||!lives.TryGetValue(entity,out var h)||!h.Alive)return false;revision=p.PoseRevision;return true;}
 internal bool TryPosition(long generation,NewFieldV3Scope value,uint entity,long life,long targetRevision,double now,out double x,out double z)
 {x=z=0;if(!TryPose(generation,value,entity,life,targetRevision,now,out _))return false;var p=current[entity];x=p.X;z=p.Z;return true;}
 internal void Clear(){scope=null;RetirePending();actors.Clear();lives.Clear();current.Clear();times.Clear();lastTime=-1;sentAt=0;}
}
