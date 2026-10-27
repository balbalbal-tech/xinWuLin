using System.Text.Json;
namespace Jianxia2.Shared.ConfiguredWorld;

// NEW opt-in, presentation only. Neither this packet nor an animation is a damage receipt.
public static class NewConfiguredFieldAiProtocol
{
    public const string ModeOption="--configured-world-field-ai";
    public const string Mode="NEW-map3-wulai-presentation-v1";
    public const int Version=1,MaximumActors=40,MaximumBytes=49152,MaximumRoundTripMilliseconds=500,MaximumCueAgeMilliseconds=250;
    public const ushort Poll=63039,Frame=63040; // 63037/38 belong to the independent NPC status proposal.
    public static bool InstanceValid(string? s)=>s is{Length:32}&&s.All(c=>char.IsAsciiHexDigit(c));
    public static void Validate(NewFieldAiPoll p)
    {
        if(p is null||p.Version!=Version||p.RequestId<1||p.ConnectionGeneration<1||p.MapId!=3||p.RuntimeMapId!=1_000_003||p.MapEpoch<1||p.WorldRevision<1||!InstanceValid(p.InstanceId)||p.AfterCueSequence<0)
            throw new InvalidDataException("field_ai_poll_scope");
    }
    public static void Validate(NewFieldAiFrame f)
    {
        if(f is null||f.Version!=Version||f.RequestId<1||f.ConnectionGeneration<1||f.MapId!=3||f.RuntimeMapId!=1_000_003||f.MapEpoch<1||f.WorldRevision<1||!InstanceValid(f.InstanceId)||f.FrameSequence<1||f.Poses is null||f.Poses.Length is <1 or >MaximumActors||f.Cues is null||f.Cues.Length>MaximumActors)
            throw new InvalidDataException("field_ai_frame_scope_budget");
        var rows=new Dictionary<uint,NewFieldAiPose>();
        foreach(var p in f.Poses)
            if(p is null||p.EntityId==0||p.PrototypeId!=1183||p.Generation<1||p.TargetRevision<1||p.PoseRevision<1||!NewConfiguredWorldContract.Finite(p.X)||!NewConfiguredWorldContract.Finite(p.Z)||!rows.TryAdd(p.EntityId,p))
                throw new InvalidDataException("field_ai_pose_domain_or_duplicate");
        long sequence=0;
        foreach(var c in f.Cues)
        {
            if(c is null||c.Sequence<=sequence||!rows.TryGetValue(c.EntityId,out var p)||c.Generation!=p.Generation||c.TargetRevision!=p.TargetRevision||c.PoseRevision!=p.PoseRevision||c.DisplaySpellId!=11971||c.SourceLevelRecordId!=11989||c.Animation!="act"||c.ServerAgeMilliseconds is <0 or >MaximumCueAgeMilliseconds||c.WindupMilliseconds is <0 or >10000||c.RecoveryMilliseconds is <0 or >10000)
                throw new InvalidDataException("field_ai_cue_source_scope_order");
            sequence=c.Sequence;
        }
    }
    public static T Decode<T>(ReadOnlyMemory<byte> bytes)
    {
        if(typeof(T)!=typeof(NewFieldAiPoll)&&typeof(T)!=typeof(NewFieldAiFrame))throw new InvalidDataException("field_ai_packet_type");
        if(bytes.Length is <1 or >MaximumBytes)throw new InvalidDataException("field_ai_packet_budget");
        using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=12});
        RejectDuplicates(doc.RootElement);
        var value=JsonSerializer.Deserialize<T>(bytes.Span,NewConfiguredWorldContract.Json)??throw new InvalidDataException("field_ai_packet_null");
        if(value is NewFieldAiPoll p)Validate(p);else if(value is NewFieldAiFrame f)Validate(f);
        return value;
    }
    private static void RejectDuplicates(JsonElement e)
    {
        if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("field_ai_duplicate_property");RejectDuplicates(p.Value);}}
        else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())RejectDuplicates(v);
    }
}
public sealed record NewFieldAiPoll(int Version,long RequestId,long ConnectionGeneration,uint MapId,int RuntimeMapId,long MapEpoch,long WorldRevision,string InstanceId,long AfterCueSequence);
public sealed record NewFieldAiPose(uint EntityId,uint PrototypeId,long Generation,long TargetRevision,long PoseRevision,double X,double Z,bool Moving);
// SourceLevelRecordId is retained display-table provenance, NOT original skill level. No level/damage/HP fields.
public sealed record NewFieldAiAttackCue(long Sequence,uint EntityId,long Generation,long TargetRevision,long PoseRevision,uint DisplaySpellId,uint SourceLevelRecordId,string Animation,int ServerAgeMilliseconds,int WindupMilliseconds,int RecoveryMilliseconds);
public sealed record NewFieldAiFrame(int Version,long RequestId,long ConnectionGeneration,uint MapId,int RuntimeMapId,long MapEpoch,long WorldRevision,string InstanceId,long FrameSequence,NewFieldAiPose[] Poses,NewFieldAiAttackCue[] Cues);
