using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.Shared.SourceWorld;

/// <summary>Explicit NEW display-only negotiation. Null means the old profile, never a wildcard.</summary>
public sealed record SourceWorldIdentity(int Version, string Profile, string SourceInventorySha256,
    string PlanSha256, string VisualCatalogSha256, string PlacementPolicySha256, string DisplayPolicySha256);
public sealed record SourceNpcWireTemplate(int Ordinal, string SourceIdentitySha256, string BoundTemplateSha256,
    uint NativeTemplateLookupHash, string VisualDescriptorId, uint PrototypeId, uint ModelId,
    string DisplayName, int Level, int InitialHp);
public sealed record SourceNpcWireInstance(uint RuntimeUid, int TemplateOrdinal, long Generation,
    string AttemptIdentitySha256, int NativeX, int NativeY, float X, float Y, float Z, byte NativeDirection64);
public sealed record SourceWorldPublicContract(SourceWorldIdentity Identity, SourceNpcWireTemplate[] Templates);
public sealed record SourceNpcRosterBegin(int Version, SourceWorldIdentity Identity, string WorldEpoch,
    long SelectionEpoch, ulong InstanceRaw, int InstanceCount, int ChunkCount, string RosterSha256,
    SourceNpcWireTemplate[] Templates);
public sealed record SourceNpcRosterChunk(int Version, string WorldEpoch, long SelectionEpoch,
    ulong InstanceRaw, int Sequence, SourceNpcWireInstance[] Instances);
public sealed record SourceNpcRosterCommit(int Version, string WorldEpoch, long SelectionEpoch,
    ulong InstanceRaw, int InstanceCount, int ChunkCount, string RosterSha256);

/// <summary>Bounded v1 wire schema, separate from health/combat and old configured-population digests.</summary>
public static class SourceWorldWire
{
    public const int Version = 1;
    public const string Profile = "NEW-GS105-source-display-v1";
    public const ushort RosterBegin = 2970, RosterChunk = 2971, RosterCommit = 2972;
    public const int MaximumTemplates = 32, MaximumInstances = 1800, InstancesPerChunk = 16;
    public const int MaximumChunkCount = (MaximumInstances + InstancesPerChunk - 1) / InstancesPerChunk;
    public const int MaximumFramePayloadBytes = 32768, MaximumRosterPayloadBytes = 1024 * 1024;
    public const string Notice = "仅源地图展示验证模式：普通攻击、技能伤害、AI、掉落和复活均未启用。";

    public static void ValidateIdentity(SourceWorldIdentity value)
    {
        if(value is null || value.Version != Version || value.Profile != Profile) throw Bad("profile");
        Hash(value.SourceInventorySha256); Hash(value.PlanSha256); Hash(value.VisualCatalogSha256);
        Hash(value.PlacementPolicySha256); Hash(value.DisplayPolicySha256);
    }
    public static void ValidateBegin(SourceNpcRosterBegin value, SourceWorldIdentity expected, ulong instanceRaw)
    {
        ValidateIdentity(expected); ValidateIdentity(value.Identity); Scope(value.Version,value.WorldEpoch,value.SelectionEpoch,value.InstanceRaw);
        if(value.Identity != expected || value.InstanceRaw != instanceRaw || value.InstanceCount is < 0 or > MaximumInstances ||
            value.ChunkCount != (value.InstanceCount + InstancesPerChunk - 1) / InstancesPerChunk ||
            value.Templates is null || value.Templates.Length > MaximumTemplates) throw Bad("begin");
        Hash(value.RosterSha256);
        if(value.InstanceCount > 0 && value.Templates.Length == 0) throw Bad("empty_templates");
        var sources = new HashSet<string>(StringComparer.Ordinal); var bindings = new HashSet<string>(StringComparer.Ordinal);
        for(int i=0;i<value.Templates.Length;i++)
        {
            var t=value.Templates[i];
            if(t is null || t.Ordinal!=i || t.NativeTemplateLookupHash==0 || t.PrototypeId==0 || t.ModelId==0 ||
                t.Level is <1 or >65535 || t.InitialHp is <1 or >1000000 ||
                !sources.Add(t.SourceIdentitySha256) || !bindings.Add(t.BoundTemplateSha256)) throw Bad("template");
            Hash(t.SourceIdentitySha256); Hash(t.BoundTemplateSha256); Text(t.VisualDescriptorId,160); Text(t.DisplayName,32);
        }
        PayloadBudget(value);
    }
    public static void ValidateChunk(SourceNpcRosterChunk value, SourceNpcRosterBegin begin, int expectedSequence)
    {
        Scope(value.Version,value.WorldEpoch,value.SelectionEpoch,value.InstanceRaw);
        if(value.WorldEpoch != begin.WorldEpoch || value.SelectionEpoch != begin.SelectionEpoch || value.InstanceRaw != begin.InstanceRaw ||
            value.Sequence != expectedSequence || value.Sequence < 0 || value.Sequence >= begin.ChunkCount || value.Instances is null ||
            value.Instances.Length != Math.Min(InstancesPerChunk,begin.InstanceCount-value.Sequence*InstancesPerChunk)) throw Bad("chunk_order_or_count");
        foreach(var v in value.Instances)
        {
            if(v is null || v.RuntimeUid==0 || v.TemplateOrdinal<0 || v.TemplateOrdinal>=begin.Templates.Length || v.Generation<1 ||
                v.NativeX<0 || v.NativeY<0 || !float.IsFinite(v.X) || !float.IsFinite(v.Y) || !float.IsFinite(v.Z) || v.Y!=0 || v.NativeDirection64>63)
                throw Bad("instance");
            Hash(v.AttemptIdentitySha256);
        }
        PayloadBudget(value);
    }
    public static void ValidateCommit(SourceNpcRosterCommit value, SourceNpcRosterBegin begin, int receivedChunks,
        IReadOnlyList<SourceNpcWireInstance> instances)
    {
        Scope(value.Version,value.WorldEpoch,value.SelectionEpoch,value.InstanceRaw);
        if(value.WorldEpoch!=begin.WorldEpoch || value.SelectionEpoch!=begin.SelectionEpoch || value.InstanceRaw!=begin.InstanceRaw ||
            value.InstanceCount!=begin.InstanceCount || value.ChunkCount!=begin.ChunkCount || receivedChunks!=begin.ChunkCount ||
            instances.Count!=begin.InstanceCount || value.RosterSha256!=begin.RosterSha256 ||
            instances.Select(x=>x.RuntimeUid).Distinct().Count()!=instances.Count ||
            instances.Select(x=>x.AttemptIdentitySha256).Distinct().Count()!=instances.Count ||
            Digest(begin.Identity,begin.WorldEpoch,begin.SelectionEpoch,begin.InstanceRaw,begin.Templates,instances)!=begin.RosterSha256) throw Bad("commit");
        PayloadBudget(value);
    }
    public static string Digest(SourceWorldIdentity identity,string worldEpoch,long selectionEpoch,ulong instanceRaw,
        IReadOnlyList<SourceNpcWireTemplate> templates,IReadOnlyList<SourceNpcWireInstance> instances)
    {
        ValidateIdentity(identity); Scope(Version,worldEpoch,selectionEpoch,instanceRaw);
        if(templates.Count>MaximumTemplates || instances.Count>MaximumInstances) throw Bad("digest_budget");
        using var stream=new MemoryStream();using var w=new BinaryWriter(stream,new UTF8Encoding(false,true),true);
        w.Write("NEW-source-npc-roster-v1");w.Write(identity.Version);w.Write(identity.Profile);
        w.Write(identity.SourceInventorySha256);w.Write(identity.PlanSha256);w.Write(identity.VisualCatalogSha256);
        w.Write(identity.PlacementPolicySha256);w.Write(identity.DisplayPolicySha256);
        w.Write(worldEpoch);w.Write(selectionEpoch);w.Write(instanceRaw);w.Write(templates.Count);w.Write(instances.Count);
        foreach(var t in templates){w.Write(t.Ordinal);w.Write(t.SourceIdentitySha256);w.Write(t.BoundTemplateSha256);w.Write(t.NativeTemplateLookupHash);w.Write(t.VisualDescriptorId);w.Write(t.PrototypeId);w.Write(t.ModelId);w.Write(t.DisplayName);w.Write(t.Level);w.Write(t.InitialHp);}
        foreach(var v in instances){w.Write(v.RuntimeUid);w.Write(v.TemplateOrdinal);w.Write(v.Generation);w.Write(v.AttemptIdentitySha256);w.Write(v.NativeX);w.Write(v.NativeY);w.Write(v.X);w.Write(v.Y);w.Write(v.Z);w.Write(v.NativeDirection64);}
        w.Flush();if(stream.Length>MaximumRosterPayloadBytes)throw Bad("digest_bytes");
        return Convert.ToHexString(SHA256.HashData(stream.GetBuffer().AsSpan(0,checked((int)stream.Length)))).ToLowerInvariant();
    }
    public static int PayloadBudget<T>(T value)
    {int length=WireJson.Encode(value).Length;if(length>MaximumFramePayloadBytes)throw Bad("frame_bytes");return length;}
    private static void Scope(int version,string epoch,long selection,ulong instance)
    {if(version!=Version || selection<0 || instance==0 || !Guid.TryParseExact(epoch,"N",out _))throw Bad("scope");}
    private static void Hash(string value)
    {if(value is not {Length:64} || value.Any(c=>!(c is >= '0' and <= '9' or >= 'a' and <= 'f')))throw Bad("digest");}
    private static void Text(string value,int max)
    {
        if(string.IsNullOrWhiteSpace(value)||value.Length>max||value.Any(char.IsControl))throw Bad("text");
        for(int i=0;i<value.Length;i++)
        {
            if(char.IsHighSurrogate(value[i]))
            {if(++i>=value.Length||!char.IsLowSurrogate(value[i]))throw Bad("unicode");}
            else if(char.IsLowSurrogate(value[i]))throw Bad("unicode");
        }
    }
    private static InvalidDataException Bad(string reason)=>new("source_world_wire_"+reason);
}
