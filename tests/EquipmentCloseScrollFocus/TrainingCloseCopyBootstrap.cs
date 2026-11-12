using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
public partial class TrainingCloseCopyBootstrap : Node
{
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private async System.Threading.Tasks.Task StartProbe()
    { var probe = new TrainingCloseCopyProbe(); AddChild(probe); await probe.RunVerified(); probe.Free(); }
    public override async void _Ready()
    {
        try
        {
            var args=OS.GetCmdlineUserArgs();if(args.Length!=4||args[0]!="--loaded-contract"||args[2]!="--loaded-contract-sha256")throw new InvalidDataException("loaded_contract_argument");
            byte[] contractBytes=System.IO.File.ReadAllBytes(args[1]);if(contractBytes.Length>65536||Convert.ToHexString(SHA256.HashData(contractBytes)).ToLowerInvariant()!=args[3])throw new InvalidDataException("contract_sha256_or_budget");
            using var doc=JsonDocument.Parse(contractBytes);var contract=doc.RootElement;
            if(contract.GetProperty("state").GetString()!="BOUND_TO_ACTUAL_NEW_CLOSE_COPY_FIXTURE")throw new InvalidDataException("contract_unbound");
            if(contract.GetProperty("scope").GetString()!="REAL_NEW_VIEW_STATE_CONTROLLED_BINDING")throw new InvalidDataException("loaded_scope");
            if (!ReferenceEquals(typeof(NewTrainingEquipmentView).Assembly, typeof(TrainingCloseCopyProbe).Assembly) ||
                !ReferenceEquals(typeof(NewTrainingEquipmentClientState).Assembly, typeof(TrainingCloseCopyProbe).Assembly) ||
                !ReferenceEquals(Assembly.GetExecutingAssembly(), typeof(TrainingCloseCopyProbe).Assembly)) throw new InvalidDataException("fixture_type_assembly");
            var assemblies=new[]{typeof(TrainingCloseCopyProbe).Assembly,typeof(Jianxia2.Shared.ConfiguredWorld.NewTrainingEquipmentProtocol).Assembly,typeof(Godot.Node).Assembly,typeof(object).Assembly,AppDomain.CurrentDomain.GetAssemblies().Single(x=>x.GetName().Name=="GodotPlugins")};
            var rows=contract.GetProperty("assemblies");if(rows.GetArrayLength()!=assemblies.Length)throw new InvalidDataException("loaded_assembly_count");
            var observed=new System.Collections.Generic.List<object>();
            foreach(var assembly in assemblies)
            {
                var row=rows.EnumerateArray().Single(x=>x.GetProperty("name").GetString()==assembly.GetName().Name);
                string location=assembly.Location;string expected=row.GetProperty("path").GetString()!;
                if(expected.StartsWith("res://",StringComparison.Ordinal))expected=ProjectSettings.GlobalizePath(expected);
                string context=AssemblyLoadContext.GetLoadContext(assembly)?.GetType().FullName??"";
                string evidence=row.GetProperty("evidence").GetString()!;
                if(evidence=="actual-location")
                {if(string.IsNullOrEmpty(location)||Path.GetFullPath(location)!=Path.GetFullPath(expected))throw new InvalidDataException("loaded_location");}
                else if(evidence=="controlled-deployment-map")
                {if(location!=""||context!="GodotPlugins.PluginLoadContext")throw new InvalidDataException("loaded_context");}
                else throw new InvalidDataException("loaded_evidence_mode");
                if(context!=row.GetProperty("context_type").GetString()||new FileInfo(expected).LinkTarget is not null)throw new InvalidDataException("loaded_context_or_link");
                byte[] bytes=System.IO.File.ReadAllBytes(expected);string sha=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
                if(bytes.Length!=row.GetProperty("bytes").GetInt64()||sha!=row.GetProperty("sha256").GetString()||assembly.ManifestModule.ModuleVersionId.ToString()!=row.GetProperty("mvid").GetString()||assembly.FullName!=row.GetProperty("full_name").GetString())throw new InvalidDataException("loaded_assembly_identity");
                observed.Add(new{name=assembly.GetName().Name,assembly.FullName,mvid=assembly.ManifestModule.ModuleVersionId.ToString(),rawLocation=location,evidence,contextType=context,deploymentPath=expected,deploymentSha256=sha,bytes=bytes.Length});
            }
            string report=OS.GetEnvironment("TRAINING_CLOSE_COPY_LOADED_REPORT");
            if(!Path.IsPathRooted(report)||Path.GetFullPath(report)!=report||report!=contract.GetProperty("loaded_report_absolute").GetString())throw new InvalidDataException("loaded_report_absolute");
            using(var f=Godot.FileAccess.Open(report,Godot.FileAccess.ModeFlags.Write))
            {if(f is null)throw new IOException("loaded_report_open");f.StoreString(JsonSerializer.Serialize(new{scope="REAL_NEW_VIEW_STATE_CONTROLLED_BINDING",contractSha256=args[3],assemblies=observed,viewType=typeof(NewTrainingEquipmentView).FullName,viewModuleMvid=typeof(NewTrainingEquipmentView).Assembly.ManifestModule.ModuleVersionId.ToString(),casesStarted=false,memoryPeHashProven=false,actualBackingPathProvenForMappedModules=false}));if(f.GetError()!=Error.Ok)throw new IOException("loaded_report_write");}
            using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("TrainingCloseCopy.InputIdentity.json"))
            {if(stream is null||stream.Length>65536||Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant()!=contract.GetProperty("input_identity_sha256").GetString())throw new InvalidDataException("embedded_source_identity");}
            const string fontPath="res://assets/fonts/simhei.ttf";
            using(var font=Godot.FileAccess.Open(fontPath,Godot.FileAccess.ModeFlags.Read))
            {if(font is null||font.GetLength()!=9753388UL||Convert.ToHexString(SHA256.HashData(font.GetBuffer(9753388))).ToLowerInvariant()!="aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8")throw new InvalidDataException("exact_original_font");}
            GD.Print("LOADED TRAINING CLOSE COPY EXACT ASSEMBLIES");
            await StartProbe();GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
