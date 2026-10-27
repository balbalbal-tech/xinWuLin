using System.Text.Json;
using System.Text.Json.Serialization;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

/// <summary>Source display binding only. A cover row is not proof of AI selection, skill ownership,
/// original skill level, original damage or actor MP. Never pass this to Player skill dispatch.</summary>
internal sealed record FieldMonsterSourcePresentation(uint PrototypeId,uint DisplaySpellId,uint LevelRecordId,
    string Animation,uint ChantRaw,uint ChannelRaw,uint CastRaw,uint CleanupRaw,
    double SourceCastDistanceMin,double SourceCastDistanceMax,uint SourceMpFlat,uint SourceCooldownRaw,
    uint EffectRecordId,string LevelScript,int? OriginalSkillLevel);

/// <summary>Explicit NEW scheduling values; not recovered server timing, formula or cost policy.
/// This first slice can emit one validated presentation cue. It cannot mutate health, MP, XP or saves.</summary>
internal sealed record NewFieldMonsterSkillRule(uint MapId,uint PrototypeId,double ContactRange,
    int WindupMilliseconds,int RecoveryMilliseconds,int CooldownMilliseconds,FieldMonsterSourcePresentation Source);

internal sealed class NewFieldMonsterSkillConfiguration
{
    public const string Profile="NEW-map3-prototype1183-contact-cue-v1";
    public const int MaximumBytes=64*1024;
    public bool Enabled{get;}
    public NewFieldMonsterSkillRule Rule{get;}
    public bool OriginalExecutionRecovered=>false;
    public bool MutatesHealthOrMp=>false;
    private NewFieldMonsterSkillConfiguration(bool enabled,NewFieldMonsterSkillRule rule){Enabled=enabled;Rule=rule;}
    private sealed record Document(int Version,string Profile,bool Enabled,string Authority,NewFieldMonsterSkillRule Rule);
    private static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web)
    {PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=8};
    public static NewFieldMonsterSkillConfiguration LoadFile(string path)
    {
        if(!Path.IsPathFullyQualified(path)||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("monster_skill_absolute_regular_file");
        using var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(f.Length is <1 or >MaximumBytes)throw new InvalidDataException("monster_skill_budget");
        byte[] bytes=new byte[(int)f.Length];f.ReadExactly(bytes);if(f.ReadByte()!=-1)throw new InvalidDataException("monster_skill_changed");return Parse(bytes);
    }
    public static NewFieldMonsterSkillConfiguration Parse(ReadOnlyMemory<byte> bytes)
    {
        if(bytes.Length is <1 or >MaximumBytes)throw new InvalidDataException("monster_skill_budget");
        if(bytes.Span.StartsWith(new byte[]{239,187,191}))bytes=bytes[3..];
        using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=8});Unique(doc.RootElement);
        var d=doc.RootElement.Deserialize<Document>(Json)??throw new InvalidDataException("monster_skill_document");
        if(d.Version!=1||d.Profile!=Profile||d.Authority!="NEW-server-permit-presentation-only-no-health-no-mp"||d.Rule is null||d.Rule.Source is null)throw new InvalidDataException("monster_skill_profile");
        var r=d.Rule;var s=r.Source;
        if(r.MapId!=3||r.PrototypeId!=1183||!double.IsFinite(r.ContactRange)||r.ContactRange is <0.1 or >1.5||r.WindupMilliseconds is <0 or >10000||r.RecoveryMilliseconds is <0 or >10000||r.CooldownMilliseconds is <100 or >60000||r.CooldownMilliseconds<r.WindupMilliseconds+r.RecoveryMilliseconds)throw new InvalidDataException("monster_skill_new_policy");
        // Typed source relationship for this deliberately single prototype pilot, NOT raw resource pins.
        // Native actor level/AI selection remains unknown even though one client level record exists.
        if(s.PrototypeId!=1183||s.DisplaySpellId!=11971||s.LevelRecordId!=11989||s.Animation!="act"||s.ChantRaw!=0||s.ChannelRaw!=500||s.CastRaw!=500||s.CleanupRaw!=0||s.SourceCastDistanceMin!=0||s.SourceCastDistanceMax!=1.5||s.SourceMpFlat!=0||s.SourceCooldownRaw!=500||s.EffectRecordId!=1832||s.LevelScript!="skills/NPC/NpcPuGong1.lua"||s.OriginalSkillLevel is not null)throw new InvalidDataException("monster_skill_source_relationship");
        return new(d.Enabled,r);
    }
    // Identity is supplied by the authenticated combat core, never chosen from a client skill packet.
    // This selector is NOT a cast capability. Runtime generation/pose/owner must be rechecked by AI permit owner.
    public NewFieldMonsterSkillRule? Select(MonsterRow identity)
    {
        ArgumentNullException.ThrowIfNull(identity);
        return Enabled&&identity.MapId==Rule.MapId&&identity.RuntimeMapId==1_000_003&&identity.SourceMapType==1&&identity.PrototypeId==Rule.PrototypeId&&identity.ModelId==4058&&identity.Role=="Monster"&&identity.SourceTable=="creature_spawn"&&identity.SourceJoinCombat&&!identity.SourceUndead?Rule:null;
    }
    private static void Unique(JsonElement v)
    {
        if(v.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in v.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("monster_skill_duplicate_key");Unique(p.Value);}}
        else if(v.ValueKind==JsonValueKind.Array)foreach(var e in v.EnumerateArray())Unique(e);
    }
}
