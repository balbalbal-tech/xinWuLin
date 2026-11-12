using Godot;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
public partial class LoaderIdentityBootstrap : Node
{
    public override void _Ready()
    {
        try
        {
            var args=OS.GetCmdlineUserArgs();if(args.Length!=2||args[0]!="--loaded-contract")throw new InvalidDataException("loaded_contract_argument");
            using var doc=JsonDocument.Parse(System.IO.File.ReadAllBytes(args[1]));var contract=doc.RootElement;
            if(contract.GetProperty("scope").GetString()!="FINITE_REAL_MAP170_LOADER_ONLY")throw new InvalidDataException("loaded_scope");
            var assemblies=new[]{typeof(Loader170Probe).Assembly,typeof(Jianxia2.Shared.ConfiguredWorld.NewConfiguredWorldNavigationUse).Assembly,typeof(Godot.Node).Assembly,Assembly.GetExecutingAssembly(),typeof(object).Assembly,AppDomain.CurrentDomain.GetAssemblies().Single(x=>x.GetName().Name=="GodotPlugins")};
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
            string reportPath=OS.GetEnvironment("MAP170_LOADED_IDENTITY_REPORT");
            if(!Path.IsPathRooted(reportPath)||Path.GetFullPath(reportPath)!=reportPath||contract.GetProperty("report_paths").GetProperty("MAP170_LOADED_IDENTITY_REPORT").GetString()!=reportPath)throw new InvalidDataException("explicit_loaded_report_path");
            string loaderReport=OS.GetEnvironment("MAP170_LOADER_REPORT");
            if(!Path.IsPathRooted(loaderReport)||Path.GetFullPath(loaderReport)!=loaderReport||loaderReport==reportPath||Path.GetDirectoryName(loaderReport)!=Path.GetDirectoryName(reportPath)||contract.GetProperty("report_paths").GetProperty("MAP170_LOADER_REPORT").GetString()!=loaderReport)throw new InvalidDataException("explicit_loader_report_path");
            using(var f=Godot.FileAccess.Open(reportPath,Godot.FileAccess.ModeFlags.Write))
            {if(f is null)throw new IOException("loaded_report_open");f.StoreString(JsonSerializer.Serialize(new{scope="FINITE_REAL_MAP170_LOADER_ONLY",assemblies=observed,memoryPeHashProven=false,actualBackingPathProvenForMappedModules=false}));if(f.GetError()!=Error.Ok)throw new IOException("loaded_report_write");}
            GD.Print("LOADED FINITE MAP170 EXACT ASSEMBLIES");
            AddChild(new Loader170Probe());
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
