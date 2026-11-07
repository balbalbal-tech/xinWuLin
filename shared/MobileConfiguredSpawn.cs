using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

public enum MobileConfiguredSpawnRole { NonCombatNpc, CombatMonster }
// Immutable admission capability. No caller can fabricate a descriptor by assigning
// a UID or model. Only the exact pinned current configuration creates instances.
public sealed class MobileConfiguredSpawnDescriptor
{
    internal MobileConfiguredSpawnDescriptor(MobileConfiguredSpawnCatalog.Row r,string? profile=null,string? digest=null)
    { profileId=profile??MobileConfiguredSpawnCatalog.Profile;populationDigest=digest??MobileConfiguredSpawnCatalog.Digest;SlotKey=r.SlotKey;RuntimeUid=r.RuntimeUid;Role=Enum.Parse<MobileConfiguredSpawnRole>(r.Role);MapId=r.MapId;ResourceMapId=r.ResourceMapId;GsMapId=r.GsMapId;PrototypeId=r.PrototypeId;ModelId=r.ModelId;Name=r.Name;SourceTemplateKey=r.SourceTemplateKey;X=r.X;Y=r.Y;Z=r.Z;Heading=r.Heading;SourceRegion=r.SourceRegion;CellX=r.CellX;CellY=r.CellY;NativeX=r.NativeX;NativeY=r.NativeY;SourceSha256=r.SourceSha256;DisplaySha256=r.DisplaySha256; }
    public MobileOrdinaryDefinition Definition=>new(MapId,RuntimeUid,PrototypeId,ModelId,Name,X,Y,Z,Heading,0,0);
    private readonly string profileId,populationDigest;
    public string ProfileId=>profileId;
    public string PopulationDigest=>populationDigest;
    public string SlotKey {get;} public uint RuntimeUid {get;} public MobileConfiguredSpawnRole Role {get;}
    public uint MapId {get;} public uint ResourceMapId {get;} public int GsMapId {get;}
    public uint PrototypeId {get;} public uint ModelId {get;} public string Name {get;}
    public string SourceTemplateKey {get;} public float X {get;} public float Y {get;} public float Z {get;} public float Heading {get;}
    public int SourceRegion {get;} public int CellX {get;} public int CellY {get;} public int NativeX {get;} public int NativeY {get;}
    public string SourceSha256 {get;} public string DisplaySha256 {get;}
}
public static class MobileConfiguredSpawnCatalog
{
    public const string Profile="NEW-west-configured-pool-v1";
    public const string Digest="98a328d9bf625b3e45d1f8cbbb3b13edd4ea9cca4d72c8bd8c0b3915094637b4";
    public const int Population=24;
    public const uint UidRangeBase=630100;
    public const string ProjectionPolicy="NEW-map8-portal115-selected-gs105-arrival-pair-v1";
    internal sealed record Row(string SlotKey,uint RuntimeUid,string Role,uint MapId,uint ResourceMapId,int GsMapId,uint PrototypeId,uint ModelId,string Name,string SourceTemplateKey,float X,float Y,float Z,float Heading,int SourceRegion,int CellX,int CellY,int NativeX,int NativeY,string SourceSha256,string DisplaySha256);
    private sealed record Config(string Schema,string ProfileId,int Revision,string ProjectionPolicy,string UnitPolicy,string LayoutDigest,int Population,uint UidRangeBase,double? MinimumSpacing,double? MaximumNearestNeighbor,double FootprintRadius,double ClearanceMargin,Row[] Spawns);
    private static readonly IReadOnlyList<MobileConfiguredSpawnDescriptor> all=Read();
    public static IReadOnlyList<MobileConfiguredSpawnDescriptor> Monsters {get;}=Array.AsReadOnly(all.Where(x=>x.Role==MobileConfiguredSpawnRole.CombatMonster).ToArray());
    public static IReadOnlyList<MobileConfiguredSpawnDescriptor> NonCombatNpcs {get;}=Array.AsReadOnly(all.Where(x=>x.Role==MobileConfiguredSpawnRole.NonCombatNpc).ToArray());
    // Old west population and default merchant list are unchanged. Extra task contacts require explicit role selection.
    public static IReadOnlyList<MobileConfiguredSpawnDescriptor> TaskNonCombatNpcs=>Array.AsReadOnly(NonCombatNpcs.Concat(MobileTaskClothingNpcCatalog.All).Concat(MobileTaskAccessoriesNpcCatalog.All).ToArray());
    public static MobileConfiguredSpawnDescriptor? Find(uint uid)=>all.FirstOrDefault(x=>x.RuntimeUid==uid)??MobileTaskClothingNpcCatalog.Find(uid)??MobileTaskAccessoriesNpcCatalog.Find(uid);
    public static bool IsMonster(uint uid)=>Find(uid)?.Role==MobileConfiguredSpawnRole.CombatMonster;
    public static void RequireCanonical(MobileConfiguredSpawnDescriptor value)
    {if(value is null||!ReferenceEquals(Find(value.RuntimeUid),value))throw new InvalidDataException("configured_spawn_unregistered_descriptor");}
    private static IReadOnlyList<MobileConfiguredSpawnDescriptor> Read()
    {using var stream=typeof(MobileConfiguredSpawnCatalog).Assembly.GetManifestResourceStream("Jianxia2.ConfiguredOrdinarySpawns")??throw new InvalidDataException("configured_spawns_resource");using var bytes=new MemoryStream();stream.CopyTo(bytes);return ValidateConfiguration(bytes.ToArray());}
    public static IReadOnlyList<MobileConfiguredSpawnDescriptor> ValidateConfiguration(byte[] bytes)
    {
        if(bytes.Length is <1 or >65536)throw new InvalidDataException("configured_spawn_budget");
        using var document=JsonDocument.Parse(bytes);
        void Unique(JsonElement node) {if(node.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in node.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("configured_spawn_duplicate_field");Unique(p.Value);}}else if(node.ValueKind==JsonValueKind.Array)foreach(var item in node.EnumerateArray())Unique(item);}
        Unique(document.RootElement);
        var c=JsonSerializer.Deserialize<Config>(bytes,new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,PropertyNameCaseInsensitive=false,NumberHandling=JsonNumberHandling.Strict,MaxDepth=5})??throw new InvalidDataException("configured_spawn_missing");
        if(c.Schema!="NEW-configured-ordinary-spawns-v1"||c.ProfileId!=Profile||c.Revision!=1||c.ProjectionPolicy!=ProjectionPolicy||c.UnitPolicy!="NEW-one-unity-xz-unit-per-test-meter-v1"||c.LayoutDigest!="8a001715ff0adfc5b65a97324e9f04e229bd0ea89b49e0bbc749d12a71506848"||c.Population!=Population||c.UidRangeBase!=UidRangeBase||c.FootprintRadius!=0.4||c.ClearanceMargin!=0.02||c.Spawns is null||c.Spawns.Length!=Population+1)throw new InvalidDataException("configured_spawn_header");
        var ids=new HashSet<uint>();var slots=new HashSet<string>();var cells=new HashSet<(int,int,int)>();int ordinal=0;
        foreach(var r in c.Spawns)
        {
            if(r is null||!ids.Add(r.RuntimeUid)||r.RuntimeUid==0||string.IsNullOrEmpty(r.SlotKey)||!slots.Add(r.SlotKey)||!float.IsFinite(r.X)||!float.IsFinite(r.Z)||r.Y!=0||r.Heading is not(0 or 90 or 180 or 270))throw new InvalidDataException("configured_spawn_identity");
            if(r.Role=="CombatMonster")
            {if(r.RuntimeUid!=checked(UidRangeBase+(uint)ordinal++)||r.MapId!=8||r.ResourceMapId!=10008||r.GsMapId!=105||r.PrototypeId!=1183||r.ModelId!=4058||r.Name!="无赖"||r.SourceTemplateKey!="无赖"||r.SourceRegion<0||r.CellX is <0 or >15||r.CellY is <0 or >31||r.NativeX<0||r.NativeY<0||!cells.Add((r.SourceRegion,r.CellX,r.CellY)))throw new InvalidDataException("configured_monster_binding");}
            else if(r.Role!="NonCombatNpc"||r.RuntimeUid!=24834||r.MapId!=25||r.ResourceMapId!=10025||r.GsMapId!=100||r.PrototypeId!=1438||r.ModelId!=4115||r.SourceTemplateKey!=""||r.Name!="武器店老板")throw new InvalidDataException("configured_noncombat_binding");
        }
        if(ordinal!=Population)throw new InvalidDataException("configured_monster_count");
        // Legacy optional spacing metadata is not a gameplay constraint.
        // The source-world population path uses its own original source descriptors.
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=Digest)throw new InvalidDataException("configured_spawn_digest");
        return Array.AsReadOnly(c.Spawns.Select(r=>new MobileConfiguredSpawnDescriptor(r)).ToArray());
    }
}
