using Jianxia2.Shared;
using System.Text.Json.Serialization;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

public sealed record SourceExcludedIniSort([property: JsonRequired] int IniSortIndex,[property: JsonRequired] int IniNameLine,[property: JsonRequired] string SourceName,[property: JsonRequired] string Reason);
public sealed record SourceExcludedDatRecord([property: JsonRequired] int DatRecordIndex,[property: JsonRequired] string RecordSha256,[property: JsonRequired] string Reason);
public sealed record SourceJoinExclusionConfiguration([property: JsonRequired] int Version,[property: JsonRequired] string Profile,[property: JsonRequired] int SourceGsMapId,[property: JsonRequired] string SourceInventorySha256,
    [property: JsonRequired] string IniSourceSha256,[property: JsonRequired] string DatSourceSha256,[property: JsonRequired] SourceExcludedIniSort[] ExcludedIni,[property: JsonRequired] SourceExcludedDatRecord[] ExcludedDat);

/// <summary>Explicit NEW source selection, not original GS equivalence or authority to create an entity.</summary>
public sealed class SourceJoinExclusionPolicy
{
    public const string Profile="NEW-source-join-exclusions-v1";
    public const int MaximumEntries=256;
    public int SourceGsMapId {get;}
    public string SourceInventorySha256 {get;}
    public string IniSourceSha256 {get;}
    public string DatSourceSha256 {get;}
    public string IdentitySha256 {get;}
    public IReadOnlyList<SourceExcludedIniSort> ExcludedIni {get;}
    public IReadOnlyList<SourceExcludedDatRecord> ExcludedDat {get;}
    private readonly HashSet<int> iniIndices,datIndices;
    private SourceJoinExclusionPolicy(SourceJoinExclusionConfiguration c,SourceExcludedIniSort[] ini,SourceExcludedDatRecord[] dat)
    {
        SourceGsMapId=c.SourceGsMapId;SourceInventorySha256=c.SourceInventorySha256;
        IniSourceSha256=c.IniSourceSha256;DatSourceSha256=c.DatSourceSha256;
        ExcludedIni=Array.AsReadOnly(ini);ExcludedDat=Array.AsReadOnly(dat);
        iniIndices=ini.Select(x=>x.IniSortIndex).ToHashSet();datIndices=dat.Select(x=>x.DatRecordIndex).ToHashSet();
        IdentitySha256=SourceWorldPlanningIdentity.Digest(w=>{
            w.Write(Profile);w.Write(c.Version);w.Write(SourceGsMapId);w.Write(SourceInventorySha256);w.Write(IniSourceSha256);w.Write(DatSourceSha256);
            w.Write(ini.Length);foreach(var x in ini){w.Write(x.IniSortIndex);w.Write(x.IniNameLine);w.Write(x.SourceName);w.Write(x.Reason);}
            w.Write(dat.Length);foreach(var x in dat){w.Write(x.DatRecordIndex);w.Write(x.RecordSha256);w.Write(x.Reason);}
        });
    }
    public bool ExcludesIni(int index)=>iniIndices.Contains(index);
    public bool ExcludesDat(int index)=>datIndices.Contains(index);
    internal static SourceJoinExclusionPolicy Compile(SourceJoinExclusionConfiguration c,New_GsSpawnCatalog catalog,SourceSpawnMapIdentity map)
    {
        ArgumentNullException.ThrowIfNull(c);ArgumentNullException.ThrowIfNull(catalog);ArgumentNullException.ThrowIfNull(map);
        if(c.Version!=1||c.Profile!=Profile||c.SourceGsMapId!=map.SourceGsMapId||catalog.MapId!=map.SourceGsMapId||
            catalog.MapStem!=map.MapStem||catalog.RevisionLabel!=map.RevisionSha1||c.SourceInventorySha256!=map.IdentitySha256||
            c.ExcludedIni is null||c.ExcludedDat is null||(long)c.ExcludedIni.Length+c.ExcludedDat.Length is <1 or >MaximumEntries||
            c.ExcludedIni.Any(x=>x is null)||c.ExcludedDat.Any(x=>x is null))throw Bad("configuration");
        string prefix="\\maps\\"+catalog.MapStem;
        void Pin(string path,string expected)
        {
            if(expected!=SourceWorldPlanningIdentity.Hex(expected))throw Bad("noncanonical_sha");
            var file=map.Files.SingleOrDefault(f=>f.VirtualPath==path);var source=catalog.Sources.SingleOrDefault(s=>s.VirtualPath==path);
            if(file is null||source is null||file.Sha256!=expected||source.ContentSha256!=expected||source.ByteCount!=file.ByteCount)throw Bad("source_pin");
        }
        Pin(prefix+".ini",c.IniSourceSha256);Pin(prefix+"Npc_S.dat",c.DatSourceSha256);
        if(catalog.Sorts.Select(s=>s.IniIndex).Distinct().Count()!=catalog.Sorts.Count||catalog.DynamicRecords.Select(r=>r.Index).Distinct().Count()!=catalog.DynamicRecords.Count)throw Bad("source_duplicate");
        var ini=c.ExcludedIni.OrderBy(x=>x.IniSortIndex).ToArray();var dat=c.ExcludedDat.OrderBy(x=>x.DatRecordIndex).ToArray();
        if(ini.Select(x=>x.IniSortIndex).Distinct().Count()!=ini.Length||dat.Select(x=>x.DatRecordIndex).Distinct().Count()!=dat.Length)throw Bad("duplicate_exclusion");
        void Reason(string value)
        {if(string.IsNullOrWhiteSpace(value)||value.Length>256||value.Any(char.IsControl))throw Bad("reason");}
        foreach(var x in ini)
        {
            Reason(x.Reason);var s=catalog.Sorts.SingleOrDefault(s=>s.IniIndex==x.IniSortIndex);
            if(s is null||x.IniNameLine!=s.IniNameLine||x.SourceName!=s.Name)throw Bad("ini_source_mismatch");
            if(s.NativeJoinedDatIndex is not null&&s.NativeAnchorNumberOperand is not null)throw Bad("cannot_exclude_resolved_ini");
        }
        var excludedIni=ini.Select(x=>x.IniSortIndex).ToHashSet();
        foreach(var x in dat)
        {
            Reason(x.Reason);var r=catalog.DynamicRecords.SingleOrDefault(r=>r.Index==x.DatRecordIndex);
            if(r is null||x.RecordSha256!=r.RecordSha256)throw Bad("dat_source_mismatch");
            if(catalog.Sorts.Any(s=>!excludedIni.Contains(s.IniIndex)&&s.NativeJoinedDatIndex==x.DatRecordIndex))throw Bad("cannot_exclude_referenced_dat");
        }
        return new(c,ini,dat);
    }
    internal void RequireCatalog(New_GsSpawnCatalog catalog,SourceSpawnMapIdentity map)
    {
        var copy=new SourceJoinExclusionConfiguration(1,Profile,SourceGsMapId,SourceInventorySha256,IniSourceSha256,DatSourceSha256,ExcludedIni.ToArray(),ExcludedDat.ToArray());
        if(Compile(copy,catalog,map).IdentitySha256!=IdentitySha256)throw Bad("policy_changed");
    }
    private static InvalidDataException Bad(string code)=>new("source_join_exclusion_"+code);
}
