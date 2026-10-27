using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// Isolated candidate: no Join/options/Main/Host route references this mode yet.
public static class NewConfiguredFieldPresentationV3
{
 public const string Mode="NEW-map3-full-roster-field-presentation-v3";
 public const int Version=3,RequiredActors=164,MaximumActors=164,RequiredStaticActors=8,MaximumStrikeActors=156,ActorsPerPart=32,MaximumParts=6,MaximumPartBytes=32768,MaximumFrameBytes=196608,MaximumRoundTripMilliseconds=500,MaximumCueAgeMilliseconds=250;
 // Reuse only after future explicit mutually exclusive negotiation; never switch from packet Version.
 public const ushort PollOpcode=63039,FrameOpcode=63040;
 public static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=12};
 public static bool Hex(string? s,int n)=>s is not null&&s.Length==n&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public static bool Point(double n)=>double.IsFinite(n)&&Math.Abs(n)<=1_000_000;
 public static bool Presentation(string? k)=>k is "SourceBoundOriginal" or "NEW-Wulai-placeholder";
 public static bool Motion(string? k)=>k is "Static" or "NEW-Chase";
 public static void Validate(NewFieldV3Scope s){if(s is null||s.ConnectionGeneration<1||s.MapId!=3||s.RuntimeMapId!=1000003||s.MapEpoch<1||!Hex(s.InstanceId,32)||!Hex(s.PolicyIdentity,64))throw new InvalidDataException("field_v3_scope");}
 public static void Validate(NewFieldV3AttackReference a){if(a is null||a.DisplaySpellId==0||a.SourceLevelRecordId==0||a.SourceAnimation!="act"||a.OriginalConvertedAttack is not{Length:>0 and <=64}||!a.OriginalConvertedAttack.All(c=>char.IsAsciiLetterOrDigit(c)||c=='_'))throw new InvalidDataException("field_v3_attack_reference");}
 public static void Validate(NewFieldV3Actor a)
 {if(a is null||a.EntityId==0||a.PrototypeId==0||a.SourceModelId==0||!Point(a.SourceX)||!Point(a.SourceZ)||!Motion(a.MotionKind)||!Presentation(a.PresentationKind)||a.MotionKind=="Static"&&a.Attack is not null||a.MotionKind=="NEW-Chase"&&a.Attack is null)throw new InvalidDataException("field_v3_source_actor");if(a.Attack is not null)Validate(a.Attack);}
 public static void Validate(NewFieldV3Poll p){if(p is null||p.Version!=Version||p.Mode!=Mode||p.RequestId<1||p.WorldRevision<1||p.AfterCueSequence<0)throw new InvalidDataException("field_v3_poll");Validate(p.Scope);}
 public static void Validate(NewFieldV3FramePart f)
 {
  if(f is null||f.Version!=Version||f.Mode!=Mode||f.RequestId<1||f.WorldRevision<1||f.FrameSequence<1||f.TotalActors!=RequiredActors||f.PartCount!=MaximumParts||f.PartIndex<0||f.PartIndex>=MaximumParts||f.Poses is null||f.Cues is null||f.Poses.Length!=Math.Min(ActorsPerPart,RequiredActors-f.PartIndex*ActorsPerPart)||f.Cues.Length>f.Poses.Length)throw new InvalidDataException("field_v3_part_budget");Validate(f.Scope);
  uint previous=0;var rows=new Dictionary<uint,NewFieldV3Pose>();foreach(var p in f.Poses){if(p is null||p.EntityId<=previous||p.PrototypeId==0||p.SourceModelId==0||p.Generation<1||p.TargetRevision<1||p.PoseRevision<1||!Point(p.X)||!Point(p.Z)||!Motion(p.MotionKind)||!Presentation(p.PresentationKind)||p.MotionKind=="Static"&&(p.Moving||p.PoseRevision!=1))throw new InvalidDataException("field_v3_pose");previous=p.EntityId;rows.Add(p.EntityId,p);}
  long sequence=0;var entities=new HashSet<uint>();foreach(var c in f.Cues){if(c is null||c.Sequence<=sequence||!entities.Add(c.EntityId)||!rows.TryGetValue(c.EntityId,out var p)||p.MotionKind!="NEW-Chase"||c.Generation!=p.Generation||c.TargetRevision!=p.TargetRevision||c.PoseRevision!=p.PoseRevision||c.DisplaySpellId==0||c.SourceLevelRecordId==0||c.SourceAnimation!="act"||c.PresentationKind!=p.PresentationKind||c.ServerAgeMilliseconds is <0 or >MaximumCueAgeMilliseconds||c.WindupMilliseconds is <0 or >10000||c.RecoveryMilliseconds is <0 or >10000)throw new InvalidDataException("field_v3_cue");sequence=c.Sequence;}
 }
 public static byte[] Encode(NewFieldV3FramePart p){Validate(p);var b=JsonSerializer.SerializeToUtf8Bytes(p,Json);if(b.Length>MaximumPartBytes)throw new InvalidDataException("field_v3_serialized_part_budget");return b;}
 public static NewFieldV3Poll DecodePoll(ReadOnlyMemory<byte> b){if(b.Length is <1 or >2048)throw new InvalidDataException("field_v3_poll_raw_budget");using var d=JsonDocument.Parse(b,new JsonDocumentOptions{MaxDepth=12});Unique(d.RootElement);var p=d.RootElement.Deserialize<NewFieldV3Poll>(Json)??throw new InvalidDataException("field_v3_poll_null");Validate(p);return p;}
 public static NewFieldV3FramePart Decode(ReadOnlyMemory<byte> b){if(b.Length is <1 or >MaximumPartBytes)throw new InvalidDataException("field_v3_raw_budget");using var d=JsonDocument.Parse(b,new JsonDocumentOptions{MaxDepth=12});Unique(d.RootElement);var p=d.RootElement.Deserialize<NewFieldV3FramePart>(Json)??throw new InvalidDataException("field_v3_null");Validate(p);return p;}
 private static void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!seen.Add(p.Name))throw new InvalidDataException("field_v3_duplicate_key");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var x in e.EnumerateArray())Unique(x);}
 public static NewFieldV3FramePart[] Split(NewFieldV3Poll request,long frameSequence,IReadOnlyCollection<NewFieldV3Pose> poses,IReadOnlyCollection<NewFieldV3Cue> cues)
 {
  Validate(request);if(poses.Count!=RequiredActors||cues.Count>MaximumStrikeActors)throw new InvalidDataException("field_v3_frame_budget");var sorted=poses.OrderBy(p=>p.EntityId).ToArray();var ids=sorted.Select(p=>p.EntityId).ToHashSet();if(ids.Count!=RequiredActors||cues.Any(c=>!ids.Contains(c.EntityId))||cues.Select(c=>c.EntityId).Distinct().Count()!=cues.Count||cues.Select(c=>c.Sequence).Distinct().Count()!=cues.Count)throw new InvalidDataException("field_v3_split_identity");
  var result=new NewFieldV3FramePart[MaximumParts];int total=0;for(int i=0;i<MaximumParts;i++){var rows=sorted.Skip(i*ActorsPerPart).Take(ActorsPerPart).ToArray();var partIds=rows.Select(p=>p.EntityId).ToHashSet();var part=new NewFieldV3FramePart(Version,Mode,request.RequestId,request.Scope,request.WorldRevision,frameSequence,i,MaximumParts,RequiredActors,rows,cues.Where(c=>partIds.Contains(c.EntityId)).OrderBy(c=>c.Sequence).ToArray());total=checked(total+Encode(part).Length);result[i]=part;}if(total>MaximumFrameBytes)throw new InvalidDataException("field_v3_total_byte_budget");return result;
 }
}
public sealed record NewFieldV3Scope(long ConnectionGeneration,uint MapId,int RuntimeMapId,long MapEpoch,string InstanceId,string PolicyIdentity);
public sealed record NewFieldV3Poll(int Version,string Mode,long RequestId,NewFieldV3Scope Scope,long WorldRevision,long AfterCueSequence);
public sealed record NewFieldV3AttackReference(uint DisplaySpellId,uint SourceLevelRecordId,string SourceAnimation,string OriginalConvertedAttack);
public sealed record NewFieldV3Actor(uint EntityId,uint PrototypeId,uint SourceModelId,double SourceX,double SourceZ,bool SourceRespawn,string MotionKind,string PresentationKind,NewFieldV3AttackReference? Attack);
public sealed record NewFieldV3Life(uint EntityId,long Generation,long TargetRevision,bool Alive);
public sealed record NewFieldV3Pose(uint EntityId,uint PrototypeId,uint SourceModelId,long Generation,long TargetRevision,long PoseRevision,double X,double Z,bool Moving,string MotionKind,string PresentationKind);
public sealed record NewFieldV3Cue(long Sequence,uint EntityId,long Generation,long TargetRevision,long PoseRevision,uint DisplaySpellId,uint SourceLevelRecordId,string SourceAnimation,string PresentationKind,int ServerAgeMilliseconds,int WindupMilliseconds,int RecoveryMilliseconds);
public sealed record NewFieldV3FramePart(int Version,string Mode,long RequestId,NewFieldV3Scope Scope,long WorldRevision,long FrameSequence,int PartIndex,int PartCount,int TotalActors,NewFieldV3Pose[] Poses,NewFieldV3Cue[] Cues);
public sealed record NewFieldV3Batch(NewFieldV3Scope Scope,NewFieldV3Pose[] Poses,NewFieldV3Cue[] Cues);
