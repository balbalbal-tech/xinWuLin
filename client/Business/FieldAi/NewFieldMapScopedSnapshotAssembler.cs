using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.FieldAi;

// Current owned-member assembler. Main enforces negotiated transport/entry scope and HP travel containment.
// Complete source closure precedes current-life filtering; partial packets never move actors.
internal sealed class NewFieldMapScopedSnapshotAssembler
{
 private bool windupPresentation;private long playerLife;
 private NewFieldMapScopedScope? scope,remembered;private long local,nextRequest,lastFrame,lastCue;private double lastTime=-1,sentAt;private int pendingBytes;private NewFieldMapScopedPoll? pending;
 private readonly Dictionary<uint,NewFieldMapScopedActor> actors=new();private readonly Dictionary<uint,NewFieldMapScopedLife> lives=new();private readonly Dictionary<uint,NewFieldMapScopedPose> current=new();private readonly Dictionary<uint,double> times=new();private readonly Dictionary<int,NewFieldMapScopedFramePart> parts=new();
 internal void Bind(long generation,NewFieldMapScopedScope value,NewMapScopedFieldPolicySet member,bool windupPresentation=false,long playerLife=0)
 {
  ArgumentNullException.ThrowIfNull(member);NewConfiguredMapScopedFieldPresentation.Validate(value);
  if(generation<1||!member.Enabled||member.MapId!=value.MapId||member.Identity!=value.PolicyIdentity||member.Actors.Count is <1 or >NewConfiguredMapScopedFieldPresentation.MaximumActors)throw new InvalidDataException("field_map_scoped_client_bind");
  var sourceActors=member.Actors.Values.OrderBy(x=>x.Identity.EntityId).Select(x=>{var s=x.Presentation;var a=s.Attack;return new NewFieldMapScopedActor(s.EntityId,s.PrototypeId,s.SourceModelId,s.SourceX,s.SourceZ,s.SourceRespawn,s.MotionKind,s.PresentationKind,a is null?null:new(a.DisplaySpellId,a.SourceLevelRecordId,a.AnimationKey,a.SourceAnimation));}).ToArray();
  if(sourceActors.Length!=member.Actors.Count||sourceActors.Select(x=>x.EntityId).Distinct().Count()!=sourceActors.Length||sourceActors.Count(x=>x.MotionKind=="Static")!=member.StaticActors||sourceActors.Count(x=>x.Attack is not null)!=member.DynamicActors)throw new InvalidDataException("field_map_scoped_classification_closure");foreach(var a in sourceActors)NewConfiguredMapScopedFieldPresentation.Validate(a);
  if(windupPresentation&&playerLife<1)throw new InvalidDataException("windup_presentation_player_life");
  Clear();this.windupPresentation=windupPresentation;this.playerLife=playerLife;if(remembered!=value||local!=generation){lastFrame=lastCue=0;remembered=value;}local=generation;scope=value;foreach(var a in sourceActors)actors.Add(a.EntityId,a);
 }
 internal void ObserveHealth(long generation,NewFieldMapScopedScope value,IReadOnlyCollection<NewFieldMapScopedLife> admitted)
 {
  if(generation!=local||scope!=value)return;
  // Existing API consumes a full published health snapshot, not wire deltas. Own the batch and
  // validate all rows first: a late regression/foreign/duplicate must not update an earlier row.
  ArgumentNullException.ThrowIfNull(admitted);if(admitted.Count!=actors.Count||actors.Count==0)throw new InvalidDataException("field_map_scoped_health_closure");var selected=admitted.ToArray();
  if(selected.Length!=actors.Count||selected.Any(x=>x is null)||selected.Select(x=>x.EntityId).Distinct().Count()!=actors.Count||!actors.Keys.ToHashSet().SetEquals(selected.Select(x=>x.EntityId))||selected.Any(x=>x.Generation<1||x.TargetRevision<1))throw new InvalidDataException("field_map_scoped_health_closure");
  foreach(var row in selected)if(lives.TryGetValue(row.EntityId,out var old)&&(row.Generation<old.Generation||row.Generation==old.Generation&&row.TargetRevision<old.TargetRevision))throw new InvalidDataException("field_map_scoped_health_regression");
  foreach(var row in selected){lives.TryGetValue(row.EntityId,out var old);if(old!=row){current.Remove(row.EntityId);times.Remove(row.EntityId);}lives[row.EntityId]=row;}
 }
 private bool Clock(double now){if(!double.IsFinite(now)||now<0||now<lastTime){Clear();return false;}lastTime=now;return true;}
 private void RetirePending(){pending=null;parts.Clear();pendingBytes=0;}
 internal NewFieldMapScopedPoll? BeginPoll(long generation,NewFieldMapScopedScope value,long worldRevision,double now)
 {
  // The same owned Main scope may advance authority while an older poll is in flight.
  // Retire only that superseded request/partial batch; keep accepted frame/cue floors.
  if(generation!=local||scope!=value||!Clock(now)||worldRevision<1||actors.Count==0||lives.Count!=actors.Count)return null;if(pending is{} held&&worldRevision<=held.WorldRevision&&now-sentAt<=500)return null;if(nextRequest==long.MaxValue){Clear();return null;}RetirePending();pending=new(4,NewConfiguredMapScopedFieldPresentation.Mode,++nextRequest,value,worldRevision,lastCue);sentAt=now;return pending;
 }
 internal NewFieldMapScopedBatch? Accept(long generation,NewFieldMapScopedScope value,long worldRevision,ReadOnlyMemory<byte> raw,double now)
 {
  // Decode owns strings/arrays and enforces the actual raw length, not a caller supplied estimate.
  var part=NewConfiguredMapScopedFieldPresentation.Decode(raw);if(generation!=local||scope!=value||!Clock(now)||pending is not{} request)return null;if(part.RequestId!=request.RequestId||part.Scope!=value)return null;
  if(now-sentAt>500||part.WorldRevision!=worldRevision||part.WorldRevision!=request.WorldRevision||part.FrameSequence<=lastFrame){RetirePending();return null;}
  if((part.Windups is not null)!=windupPresentation)throw new InvalidDataException("windup_presentation_not_mutual");
  if(part.TotalActors!=actors.Count||part.PartCount!=NewConfiguredMapScopedFieldPresentation.PartsFor(actors.Count))throw new InvalidDataException("field_map_scoped_member_count_not_wire_grant");
  if(parts.ContainsKey(part.PartIndex)||parts.Values.Any(x=>x.FrameSequence!=part.FrameSequence||x.PartCount!=part.PartCount||x.TotalActors!=part.TotalActors))throw new InvalidDataException("field_map_scoped_part_alias_or_duplicate");pendingBytes=checked(pendingBytes+raw.Length);if(pendingBytes>NewConfiguredMapScopedFieldPresentation.MaximumFrameBytes){RetirePending();throw new InvalidDataException("field_map_scoped_assembled_raw_budget");}
  parts.Add(part.PartIndex,part);if(parts.Count!=NewConfiguredMapScopedFieldPresentation.PartsFor(actors.Count))return null;var all=parts.OrderBy(x=>x.Key).SelectMany(x=>x.Value.Poses).ToArray();var cues=parts.Values.SelectMany(x=>x.Cues).OrderBy(x=>x.Sequence).ToArray();var windups=windupPresentation?parts.Values.SelectMany(x=>x.Windups!).ToArray():null;RetirePending();
  if(windups is not null&&(windups.Length>actors.Count||windups.Select(x=>x.EntityId).Distinct().Count()!=windups.Length||windups.Select(x=>x.IntentId).Distinct().Count()!=windups.Length||windups.Select(x=>x.StartCueSequence).Distinct().Count()!=windups.Length||windups.Any(x=>x.PlayerLife!=playerLife)))throw new InvalidDataException("windup_presentation_frame_identity");
  if(all.Length!=actors.Count||all.Select(x=>x.EntityId).Distinct().Count()!=actors.Count||!actors.Keys.Order().SequenceEqual(all.Select(x=>x.EntityId))||cues.Length>actors.Count||cues.Select(x=>x.Sequence).Distinct().Count()!=cues.Length)throw new InvalidDataException("field_map_scoped_complete_source_closure");
  var accepted=new Dictionary<uint,NewFieldMapScopedPose>();foreach(var p in all)
  {
   var source=actors[p.EntityId];if(p.PrototypeId!=source.PrototypeId||p.SourceModelId!=source.SourceModelId||p.MotionKind!=source.MotionKind||p.PresentationKind!=source.PresentationKind)throw new InvalidDataException("field_map_scoped_source_presentation_alias");
   if(source.MotionKind=="Static"&&(p.X!=source.SourceX||p.Z!=source.SourceZ||p.Moving||p.PoseRevision!=1))throw new InvalidDataException("field_map_scoped_static_cannot_move");
   var life=lives[p.EntityId];if(!life.Alive||p.Generation!=life.Generation||p.TargetRevision!=life.TargetRevision)continue;
   if(current.TryGetValue(p.EntityId,out var old)){if(p.Generation==old.Generation&&p.PoseRevision<old.PoseRevision)continue;if(p.Generation==old.Generation&&p.PoseRevision==old.PoseRevision&&(p with{Moving=old.Moving})!=old)throw new InvalidDataException("field_map_scoped_pose_alias");}accepted.Add(p.EntityId,p);
  }
  var admittedCues=new List<NewFieldMapScopedCue>();foreach(var c in cues)
  {var source=actors[c.EntityId];var binding=source.Attack;if(binding is null||source.MotionKind!="NEW-Chase"||c.DisplaySpellId!=binding.DisplaySpellId||c.SourceLevelRecordId!=binding.SourceLevelRecordId||c.SourceAnimation!=binding.SourceAnimation||c.PresentationKind!=source.PresentationKind)throw new InvalidDataException("field_map_scoped_cue_source_binding");if(c.Sequence<=lastCue||c.ServerAgeMilliseconds+now-sentAt>250||!accepted.ContainsKey(c.EntityId))continue;admittedCues.Add(c);}
  foreach(var p in accepted.Values){current[p.EntityId]=p;times[p.EntityId]=now;}lastFrame=part.FrameSequence;if(cues.Length>0)lastCue=Math.Max(lastCue,cues[^1].Sequence);int age=checked((int)Math.Ceiling(now-sentAt));var usable=windups?.Where(w=>accepted.ContainsKey(w.EntityId)&&w.RemainingMilliseconds>age).Select(w=>w with{ElapsedMilliseconds=w.ElapsedMilliseconds+age,RemainingMilliseconds=w.RemainingMilliseconds-age}).ToArray();return new(value,accepted.Values.ToArray(),admittedCues.ToArray()){Windups=usable};
 }
 internal bool TryPose(long generation,NewFieldMapScopedScope value,uint entity,long life,long targetRevision,double now,out long revision)
 {revision=0;if(generation!=local||scope!=value||!Clock(now)||!current.TryGetValue(entity,out var p)||!times.TryGetValue(entity,out var at)||now-at>500||p.Generation!=life||p.TargetRevision!=targetRevision||!lives.TryGetValue(entity,out var h)||!h.Alive)return false;revision=p.PoseRevision;return true;}
 internal bool TryPosition(long generation,NewFieldMapScopedScope value,uint entity,long life,long targetRevision,double now,out double x,out double z)
 {x=z=0;if(!TryPose(generation,value,entity,life,targetRevision,now,out _))return false;var p=current[entity];x=p.X;z=p.Z;return true;}
 // Reuse exactly the existing pose freshness and life admission; no new authority.
 internal bool TryMotion(long generation,NewFieldMapScopedScope value,uint entity,long life,long targetRevision,double now,out string? kind,out bool moving)
 {kind=null;moving=false;if(!TryPose(generation,value,entity,life,targetRevision,now,out _))return false;var p=current[entity];kind=p.MotionKind;moving=p.Moving;return true;}
 internal void Clear(){windupPresentation=false;playerLife=0;scope=null;RetirePending();actors.Clear();lives.Clear();current.Clear();times.Clear();lastTime=-1;sentAt=0;}
}
