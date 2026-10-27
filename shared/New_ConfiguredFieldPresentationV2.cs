using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// INACTIVE candidate. No existing Join, options, dispatcher or v1 validator references this.
public static class NewConfiguredFieldPresentationV2
{
 public const string PolicyOption="--configured-world-field-ai-policy";
 public const string Mode="NEW-configured-field-presentation-v2";
 public const int Version=2,ActorsPerPart=32,MaximumActors=96,MaximumParts=3,MaximumPartBytes=32768,MaximumFrameBytes=98304,MaximumRoundTripMilliseconds=500,MaximumCueAgeMilliseconds=250;
 // Same NEW opcode pair only after future explicit mutually exclusive mode negotiation.
 public const ushort PollOpcode=63039,FrameOpcode=63040;
 public static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=12};
 public static bool Hex(string? s,int length)=>s is not null&&s.Length==length&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public static void Validate(NewFieldV2Scope s){if(s is null||s.ConnectionGeneration<1||s.MapId==0||(long)s.RuntimeMapId!=1_000_000L+s.MapId||s.MapEpoch<1||!Hex(s.InstanceId,32)||!Hex(s.PolicyIdentity,64))throw new InvalidDataException("field_v2_scope");}
 public static void Validate(NewFieldV2Poll p){if(p is null||p.Version!=Version||p.Mode!=Mode||p.RequestId<1||p.WorldRevision<1||p.AfterCueSequence<0)throw new InvalidDataException("field_v2_poll");Validate(p.Scope);}
 public static void Validate(NewFieldV2FramePart f)
 {
  if(f is null||f.Version!=Version||f.Mode!=Mode||f.RequestId<1||f.WorldRevision<1||f.FrameSequence<1||f.TotalActors is <1 or >MaximumActors||f.PartCount!=(f.TotalActors+ActorsPerPart-1)/ActorsPerPart||f.PartIndex<0||f.PartIndex>=f.PartCount||f.Poses is null||f.Cues is null||f.Poses.Length!=Math.Min(ActorsPerPart,f.TotalActors-f.PartIndex*ActorsPerPart)||f.Cues.Length>f.Poses.Length)throw new InvalidDataException("field_v2_part_budget");Validate(f.Scope);
  uint previous=0;var rows=new Dictionary<uint,NewFieldV2Pose>();foreach(var p in f.Poses){if(p is null||p.EntityId<=previous||p.PrototypeId==0||p.SourceModelId==0||p.Generation<1||p.TargetRevision<1||p.PoseRevision<1||!Point(p.X)||!Point(p.Z)||!Kind(p.PresentationKind))throw new InvalidDataException("field_v2_pose");previous=p.EntityId;rows.Add(p.EntityId,p);}
  long sequence=0;var actors=new HashSet<uint>();foreach(var c in f.Cues){if(c is null||c.Sequence<=sequence||!actors.Add(c.EntityId)||!rows.TryGetValue(c.EntityId,out var p)||c.Generation!=p.Generation||c.TargetRevision!=p.TargetRevision||c.PoseRevision!=p.PoseRevision||c.DisplaySpellId==0||c.SourceLevelRecordId==0||c.SourceAnimation!="act"||c.PresentationKind!=p.PresentationKind||c.ServerAgeMilliseconds is <0 or >MaximumCueAgeMilliseconds||c.WindupMilliseconds is <0 or >10000||c.RecoveryMilliseconds is <0 or >10000)throw new InvalidDataException("field_v2_cue");sequence=c.Sequence;}
 }
 private static bool Point(double n)=>double.IsFinite(n)&&Math.Abs(n)<=1_000_000;
 public static bool Kind(string? k)=>k is "SourceBoundOriginal" or "NEW-Wulai-placeholder";
 public static byte[] Encode(NewFieldV2FramePart p){Validate(p);var bytes=JsonSerializer.SerializeToUtf8Bytes(p,Json);if(bytes.Length>MaximumPartBytes)throw new InvalidDataException("field_v2_serialized_budget");return bytes;}
 public static NewFieldV2Poll DecodePoll(ReadOnlyMemory<byte> bytes)
 {if(bytes.Length is <1 or >2048)throw new InvalidDataException("field_v2_poll_raw_budget");using var d=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});Unique(d.RootElement);var p=d.RootElement.Deserialize<NewFieldV2Poll>(Json)??throw new InvalidDataException("field_v2_poll_null");Validate(p);return p;}
 public static NewFieldV2FramePart Decode(ReadOnlyMemory<byte> bytes)
 {if(bytes.Length is <1 or >MaximumPartBytes)throw new InvalidDataException("field_v2_raw_budget");using var d=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});Unique(d.RootElement);var p=d.RootElement.Deserialize<NewFieldV2FramePart>(Json)??throw new InvalidDataException("field_v2_null");Validate(p);return p;}
 private static void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("field_v2_duplicate_key");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var x in e.EnumerateArray())Unique(x);}
 public static NewFieldV2FramePart[] Split(NewFieldV2Poll request,long frameSequence,IReadOnlyCollection<NewFieldV2Pose> poses,IReadOnlyCollection<NewFieldV2Cue> cues)
 {
  Validate(request);if(poses.Count is <1 or >MaximumActors||cues.Count>poses.Count)throw new InvalidDataException("field_v2_frame_budget");var sorted=poses.OrderBy(x=>x.EntityId).ToArray();var ids=sorted.Select(x=>x.EntityId).ToHashSet();if(ids.Count!=sorted.Length||cues.Any(x=>!ids.Contains(x.EntityId))||cues.Select(x=>x.EntityId).Distinct().Count()!=cues.Count||cues.Select(x=>x.Sequence).Distinct().Count()!=cues.Count)throw new InvalidDataException("field_v2_split_identity");
  int parts=(sorted.Length+ActorsPerPart-1)/ActorsPerPart,totalBytes=0;var result=new NewFieldV2FramePart[parts];for(int i=0;i<parts;i++){var rows=sorted.Skip(i*ActorsPerPart).Take(ActorsPerPart).ToArray();var partIds=rows.Select(x=>x.EntityId).ToHashSet();var part=new NewFieldV2FramePart(Version,Mode,request.RequestId,request.Scope,request.WorldRevision,frameSequence,i,parts,sorted.Length,rows,cues.Where(x=>partIds.Contains(x.EntityId)).OrderBy(x=>x.Sequence).ToArray());totalBytes=checked(totalBytes+Encode(part).Length);result[i]=part;}if(totalBytes>MaximumFrameBytes)throw new InvalidDataException("field_v2_total_byte_budget");return result;
 }
}
public sealed record NewFieldV2Scope(long ConnectionGeneration,uint MapId,int RuntimeMapId,long MapEpoch,string InstanceId,string PolicyIdentity);
public sealed record NewFieldV2Poll(int Version,string Mode,long RequestId,NewFieldV2Scope Scope,long WorldRevision,long AfterCueSequence);
public sealed record NewFieldV2Actor(uint EntityId,uint PrototypeId,uint SourceModelId,uint DisplaySpellId,uint SourceLevelRecordId,string SourceAnimation,string PresentationKind);
public sealed record NewFieldV2Life(uint EntityId,long Generation,long TargetRevision,bool Alive);
public sealed record NewFieldV2Pose(uint EntityId,uint PrototypeId,uint SourceModelId,long Generation,long TargetRevision,long PoseRevision,double X,double Z,bool Moving,string PresentationKind);
public sealed record NewFieldV2Cue(long Sequence,uint EntityId,long Generation,long TargetRevision,long PoseRevision,uint DisplaySpellId,uint SourceLevelRecordId,string SourceAnimation,string PresentationKind,int ServerAgeMilliseconds,int WindupMilliseconds,int RecoveryMilliseconds);
public sealed record NewFieldV2FramePart(int Version,string Mode,long RequestId,NewFieldV2Scope Scope,long WorldRevision,long FrameSequence,int PartIndex,int PartCount,int TotalActors,NewFieldV2Pose[] Poses,NewFieldV2Cue[] Cues);
public sealed record NewFieldV2Batch(NewFieldV2Scope Scope,NewFieldV2Pose[] Poses,NewFieldV2Cue[] Cues);
