using System.Text.Json;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.SourceEvidence;

namespace Jianxia2.Tools.EquipmentCandidates;

internal static class Program
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy=JsonNamingPolicy.CamelCase,WriteIndented=true };
    private static readonly string[] Files=["cap","cloth","ring","shoe","usable","weapon"];
    internal static int Main(string[] args)
    {
        try
        {
            if(args.Length!=2)throw new ArgumentException("Usage: EquipmentCandidates <complete-GS-root> <new-output-directory>");
            Export(Path.GetFullPath(args[0]),Path.GetFullPath(args[1]));
            return 0;
        }
        catch(Exception e) when(e is InvalidDataException or IOException or UnauthorizedAccessException or ArgumentException or JsonException or InvalidOperationException or TypeInitializationException)
        {
            Console.Error.WriteLine("Equipment candidate export failed: "+e.Message);
            return 1;
        }
    }
    private static byte[] ReadBounded(string path,int maximum)
    {
        using var input=File.OpenRead(path);
        if(input.Length is <1||input.Length>maximum)throw new InvalidDataException("equipment_candidate_input_budget");
        byte[] bytes=new byte[checked((int)input.Length)];input.ReadExactly(bytes);
        if(input.ReadByte()!=-1)throw new InvalidDataException("equipment_candidate_input_changed");
        return bytes;
    }
    private static byte[] Selection(IReadOnlyList<ConfiguredCombatTestItemCatalog.Entry> entries) => JsonSerializer.SerializeToUtf8Bytes(new
    {
        schemaVersion=1,revision=checked(ConfiguredCombatTestItemCatalog.Registry.Revision+1),
        authority="source-bound-new-test-capabilities-not-original-full-behavior",entries
    },Json);
    private static void Export(string root,string output)
    {
        if(!Directory.Exists(root))throw new DirectoryNotFoundException(root);
        if(File.Exists(output)||Directory.Exists(output))throw new IOException("Output already exists; nothing overwritten.");
        var sourceBytes=new Dictionary<string,byte[]>(StringComparer.Ordinal);
        foreach(string file in Files)
        {
            string relative="settings/item/"+file+".txt";
            sourceBytes.Add(relative,ReadBounded(Path.Combine(root,"settings","item",file+".txt"),4*1024*1024));
        }
        var manifest=ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables");
        var catalog=GsFullItemCatalog.Load(manifest,ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,sourceBytes);
        var current=ConfiguredCombatTestItemCatalog.Registry;
        List<Assessment> assessments=[];
        List<(ConfiguredCombatTestItemCatalog.Entry Entry,int Weight)> eligible=[];
        foreach(var row in catalog.Rows)
        {
            string status;ConfiguredCombatTestItemCatalog.Entry? entry=null;
            if(row.Tuple is not{} tuple)status="source_tuple_not_numeric";
            else if(catalog.FindAll(tuple).Count!=1)status="source_tuple_not_unique";
            else if(row.Origin.SourcePath!="settings/item/weapon.txt"||tuple.Genre!=0||tuple.Detail is <0 or >14)status="outside_static_base_weapon_profile";
            else if(CombatTestItemPins.Items.Concat(CombatTestAppearanceWeaponCatalog.Pins).Any(x=>x.Key==$"{tuple.Genre}/{tuple.Detail}/{tuple.Particular}"))status="already_in_legacy_or_appearance_group";
            else if(current.Definitions.Any(x=>x.Key==$"{tuple.Genre}/{tuple.Detail}/{tuple.Particular}"))status="already_configured";
            else
            {
                // The exact shared verifier checks uniqueness and source identity first.
                GsPinnedItemSourceVerifier.Verify(catalog,new(tuple,row.Origin.SourcePath,row.Origin.FileSha256,row.Origin.PhysicalLine,row.Cells));
                entry=new(ConfiguredCombatTestItemCatalog.Profile,tuple.Genre,tuple.Detail,tuple.Particular,row.Origin.SourcePath,row.Origin.PhysicalLine,row.Origin.FileSha256,row.Origin.RawRowSha256,row.Cells);
                try
                {
                    // Actual production admission, including unsupported fields, bounds and proven appearance.
                    var admitted=ConfiguredCombatTestItemCatalog.ParseSelection(Selection([entry]));
                    eligible.Add((entry,admitted.Definitions.Single().Weight));
                    status="candidate_only_not_enabled";
                }
                catch(InvalidDataException e)
                {
                    status=e.Message;
                    entry=null;
                }
            }
            var unsupported=status=="configured_equipment_unsupported_field"
                ?new[]{6,13,15,16,17,23,27}.Where(i=>i==6?row.Cells[i] is not("" or "0"):row.Cells[i].Length!=0)
                    .Select(i=>new UnsupportedColumn(i,row.Headers[i])).ToArray():[];
            assessments.Add(new(row.Origin.SourcePath,row.Origin.PhysicalLine,row.Tuple,row.Origin.RawRowSha256,status,unsupported));
        }
        // Pages are inert alternatives, NOT an append instruction and NOT active runtime configuration.
        List<byte[]> pages=[];List<ConfiguredCombatTestItemCatalog.Entry> page=[];int weight=0;
        void Flush()
        {
            if(page.Count==0)return;
            byte[] bytes=Selection(page);
            ConfiguredCombatTestItemCatalog.ParseSelection(bytes); // full page duplicate/count/byte budget gate
            pages.Add(bytes);page.Clear();weight=0;
        }
        foreach(var candidate in eligible)
        {
            if(page.Count>=32||checked(weight+candidate.Weight)>CombatTestItemPolicy.MaximumWeight)Flush();
            if(page.Count>0&&Selection(page.Append(candidate.Entry).ToArray()).Length>1048576)Flush();
            page.Add(candidate.Entry);weight=checked(weight+candidate.Weight);
        }
        Flush();
        var report=JsonSerializer.SerializeToUtf8Bytes(new
        {
            schemaVersion=1,mode="offline-candidates-only-no-grants-no-runtime-activation",sourceManifestSha256=catalog.ManifestSha256,
            currentSelectionSha256=current.Identity,hostBuild=typeof(ConfiguredCombatTestItemCatalog).Assembly.ManifestModule.ModuleVersionId,
            exporterBuild=typeof(Program).Assembly.ManifestModule.ModuleVersionId,
            sourceRows=catalog.Rows.Count,candidateCount=eligible.Count,candidatePages=pages.Count,
            reasons=assessments.GroupBy(x=>x.Status).ToDictionary(g=>g.Key,g=>g.Count(),StringComparer.Ordinal),assessments
        },Json);
        if(report.Length>32*1024*1024)throw new InvalidDataException("equipment_candidate_report_budget");
        string parent=Path.GetDirectoryName(output)??throw new ArgumentException("Output needs a parent directory.");
        if(!Directory.Exists(parent))throw new DirectoryNotFoundException(parent);
        string staging=Path.Combine(parent,".equipment-candidates-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(staging);
        // Own fresh directory; individual files are no-overwrite. On failure leave staging for diagnosis.
        void Write(string name,byte[] bytes)
        {
            using var file=new FileStream(Path.Combine(staging,name),FileMode.CreateNew,FileAccess.Write,FileShare.None);
            file.Write(bytes);file.Flush(true);
        }
        Write("assessment.json",report);
        for(int i=0;i<pages.Count;i++)Write($"candidate-page-{i+1:D4}.json",pages[i]);
        Directory.Move(staging,output); // same parent, final directory never overwritten
        Console.WriteLine($"Wrote {eligible.Count} inert candidates in {pages.Count} pages. Runtime configuration and inventory unchanged.");
    }
    private sealed record UnsupportedColumn(int Index,string SourceHeader);
    private sealed record Assessment(string SourcePath,int PhysicalLine,GsItemTuple? Tuple,string RawRowSha256,string Status,IReadOnlyList<UnsupportedColumn> UnsupportedColumns);
}
