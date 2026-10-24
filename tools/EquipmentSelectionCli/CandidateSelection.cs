using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.SourceEvidence;
namespace Jianxia2.Tools.EquipmentCandidates;

internal static class CandidateSelection
{
    private static readonly JsonSerializerOptions Json=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,WriteIndented=true,Encoder=JavaScriptEncoder.UnsafeRelaxedJsonEscaping};
    private sealed record Selection(int SchemaVersion,int Revision,string Authority,ConfiguredCombatTestItemCatalog.Entry[] Entries);
    private static byte[] Encode(int revision,ConfiguredCombatTestItemCatalog.Entry[] entries)=>JsonSerializer.SerializeToUtf8Bytes(new Selection(1,revision,"source-bound-new-test-capabilities-not-original-full-behavior",entries),Json);
    internal static IReadOnlyDictionary<string,byte[]> Sources(string root)
    {
        var sources=new Dictionary<string,byte[]>(StringComparer.Ordinal);
        foreach(string file in new[]{"cap","cloth","ring","shoe","usable","weapon"})
        {
            string path="settings/item/"+file+".txt";sources.Add(path,LinuxSafeFiles.Read(root+"/original/"+path,4194304));
        }
        return sources;
    }
    internal static GsItemTuple[] Tuples(string text)
    {
        if(text.Length is <1 or >4096)throw new ArgumentException("tuple_input_budget");
        var values=text.Split(',');if(values.Length is <1 or >32)throw new ArgumentException("tuple_count_1_to_32_required");
        int Number(string s)=>int.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out int n)&&n>=0&&n.ToString(CultureInfo.InvariantCulture)==s?n:throw new ArgumentException("canonical_tuple_required");
        var tuples=values.Select(value=>{var c=value.Split('/');if(c.Length!=3)throw new ArgumentException("canonical_tuple_required");return new GsItemTuple(Number(c[0]),Number(c[1]),Number(c[2]));}).ToArray();
        if(tuples.Distinct().Count()!=tuples.Length)throw new ArgumentException("duplicate_tuple");return tuples;
    }
    internal static byte[] Generate(string root,int revision,GsItemTuple[] tuples)
    {
        if(revision<1||tuples.Length is <1 or >32||tuples.Distinct().Count()!=tuples.Length)throw new ArgumentException("selection_request_domain");
        var sources=Sources(root);var manifest=ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables");
        var catalog=GsFullItemCatalog.Load(manifest,ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,sources);
        var entries=new List<ConfiguredCombatTestItemCatalog.Entry>();
        foreach(var tuple in tuples)
        {
            var row=catalog.RequireUnique(tuple);
            var entry=new ConfiguredCombatTestItemCatalog.Entry(ConfiguredCombatTestItemCatalog.Profile,tuple.Genre,tuple.Detail,tuple.Particular,row.Origin.SourcePath,row.Origin.PhysicalLine,row.Origin.FileSha256,row.Origin.RawRowSha256,row.Cells);
            try{_ = ConfiguredCombatTestItemCatalog.ParseSelection(Encode(revision,[entry]));}
            catch(InvalidDataException e)when(e.Message=="configured_equipment_model_unproven")
            {
                entry=entry with{Profile=ConfiguredCombatTestItemCatalog.UnmappedProfile};
                _ = ConfiguredCombatTestItemCatalog.ParseSelection(Encode(revision,[entry]));
            }
            entries.Add(entry);
        }
        byte[] bytes=Encode(revision,entries.ToArray());var registry=ConfiguredCombatTestItemCatalog.ParseSelection(bytes);
        _ = ConfiguredCombatTestItemCatalog.VerifySources(registry,manifest,sources);return bytes;
    }
    internal static object Verify(string root,byte[] selection)
    {
        var registry=ConfiguredCombatTestItemCatalog.ParseSelection(selection);
        var actual=ConfiguredCombatTestItemCatalog.VerifySources(registry,ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables"),Sources(root));
        return new{verified=true,count=actual.Count,identity=registry.Identity,revision=registry.Revision};
    }
}
