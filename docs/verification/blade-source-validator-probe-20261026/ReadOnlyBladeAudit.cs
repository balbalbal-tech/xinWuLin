using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;

internal static class ReadOnlyBladeAudit
{
    private const string ManifestSha256="303724e0cdfe725e9b5fb909ed5a506de043e4d9ba3c9c97110c80792ab8d819";
    private static int nativeImportAttempts;
    private static string phase="preflight";
    private static bool? before,afterAction,afterRoot;
    private static string? configurationIdentity;
    private static readonly List<object> events=new();
    private static readonly List<string> attemptedValidators=new();
    private static readonly List<string> loadedProductAssemblies=new();
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static void Must(bool value,string reason){if(!value)throw new InvalidDataException(reason);}
    private static void Record(string step,object evidence)
    {var entry=new{step,evidence};events.Add(entry);Console.WriteLine(JsonSerializer.Serialize(entry));}
    private static string Normalize(string path)=>Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
    private static string PathUnder(string root,string relative)
    {
        Must(!Path.IsPathRooted(relative)&&!relative.Split('/').Any(p=>p is "." or ".."),"pin_relative_path");
        string path=Path.GetFullPath(Path.Combine(root,relative));
        Must(path.StartsWith(Normalize(root)+Path.DirectorySeparatorChar,StringComparison.Ordinal),"pin_path_escape");
        for(FileSystemInfo? item=new FileInfo(path);item is not null;item=item is FileInfo f?f.Directory:((DirectoryInfo)item).Parent)
            Must(item.LinkTarget is null,"symlink_forbidden:"+item.FullName);
        return path;
    }
    private static void VerifyPin(string root,JsonElement pin)
    {
        string relative=pin.GetProperty("path").GetString()!,path=PathUnder(root,relative);
        byte[] bytes=File.ReadAllBytes(path);
        Must(bytes.LongLength==pin.GetProperty("bytes").GetInt64()&&Hash(bytes)==pin.GetProperty("sha256").GetString(),"file_pin:"+relative);
    }
    public static int Main(string[] args)
    {
        if(args.Length!=2)throw new ArgumentException("usage: <input-manifest.json> <result.json>");
        string output=Path.GetFullPath(args[1]);
        try
        {
            byte[] manifestBytes=File.ReadAllBytes(args[0]);Must(Hash(manifestBytes)==ManifestSha256,"audit_manifest_pin");
            using var manifest=JsonDocument.Parse(manifestBytes);
            Run(manifest.RootElement);
            WriteResult(output,"PASS",null);return 0;
        }
        catch(Exception error)
        {
            Record("failure",new{phase,error=error.ToString(),nativeImportAttempts});
            WriteResult(output,"FAIL",error.ToString());return 1;
        }
    }
    private static void WriteResult(string path,string status,string? error)
    {
        var result=new{schemaVersion=1,status,phase,inputManifestSha256=ManifestSha256,nativeImportAttempts,
            configurationInitiallyInitialized=before,configurationAfterActionInitialized=afterAction,
            configurationAfterRootInitialized=afterRoot,configurationIdentity,
            attemptedValidators,
            loadedProductAssemblies,events,error,
            scope="Only two exact source validators and configuration-state inspection; no Host entry/constructor, aggregate startup, Lua/GS VM, resolver/evaluator, cast/RNG, network/listener, engine, store/save or RuntimeSkillCostSource.ValidateStartup.",
            limitations="Root initializes managed immutable configuration/caches and code-page registration. This is not full 26-row runtime-source validation, every lazy parameter getter, gameplay, or original runtime equivalence."};
        File.WriteAllText(path,JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Run(JsonElement manifest)
    {
        string repository=manifest.GetProperty("repositoryRoot").GetString()!;
        string deployment=manifest.GetProperty("deploymentRoot").GetString()!;
        Must(Normalize(AppContext.BaseDirectory)==Normalize(deployment),"actual_base_directory_must_equal_real_deployment");
        VerifyPin(repository,manifest.GetProperty("expectedV21"));
        foreach(var pin in manifest.GetProperty("auditedSourceFiles").EnumerateArray())VerifyPin(repository,pin);
        foreach(var pin in manifest.GetProperty("assemblies").EnumerateArray())VerifyPin(deployment,pin);
        foreach(var pin in manifest.GetProperty("deploymentDataFiles").EnumerateArray())VerifyPin(deployment,pin);
        var assemblyPins=manifest.GetProperty("assemblies").EnumerateArray().ToDictionary(p=>Path.GetFileNameWithoutExtension(p.GetProperty("path").GetString()!),p=>p.Clone(),StringComparer.Ordinal);
        Must(assemblyPins["Jianxia2.BusinessHost"].GetProperty("sha256").GetString()=="4454662de4971a03082bbce6bf3b9c0df6a953aaa569daad6521680ff9402150","exact_host");
        Must(assemblyPins["Jianxia2.Shared"].GetProperty("sha256").GetString()=="a20377f24af6425b9001384339c4531e4fc1aafe223ff06c84d89d88b9ac6ae8","exact_shared");
        Must(assemblyPins["Jianxia2.BusinessScripts"].GetProperty("sha256").GetString()=="e3c8c318ab21d85947d08de0a9ff1b790af38c624732f2b488ff590acfcbc1b1","exact_scripts");
        using(var expected=JsonDocument.Parse(File.ReadAllBytes(PathUnder(repository,manifest.GetProperty("expectedV21").GetProperty("path").GetString()!))))
        {
            foreach(var pin in expected.RootElement.GetProperty("reviewedSourceFiles").EnumerateArray())
                Must(Hash(File.ReadAllBytes(PathUnder(repository,pin.GetProperty("path").GetString()!)))==pin.GetProperty("sha256").GetString(),"v21_reviewed_source_pin");
        }
        Record("inputPins",new{actualBaseDirectory=AppContext.BaseDirectory,sourceFiles=manifest.GetProperty("auditedSourceFiles").GetArrayLength(),assemblyFiles=assemblyPins.Count,deploymentDataFiles=manifest.GetProperty("deploymentDataFiles").GetArrayLength()});
        string frameworkRoot=Normalize(Path.GetDirectoryName(typeof(object).Assembly.Location)!);
        void CheckLoaded(Assembly assembly)
        {
            if(assembly==typeof(ReadOnlyBladeAudit).Assembly)return;
            string location=assembly.Location;
            Must(location.Length>0,"unknown_dynamic_assembly");
            if(Normalize(Path.GetDirectoryName(location)!)==frameworkRoot)return;
            string name=assembly.GetName().Name!;
            Must(assemblyPins.TryGetValue(name,out var pin),"unreviewed_loaded_assembly:"+name);
            Must(Normalize(location)==Normalize(PathUnder(deployment,pin.GetProperty("path").GetString()!)),"foreign_assembly_location:"+name);
            VerifyPin(deployment,pin);
            if(!loadedProductAssemblies.Contains(name))loadedProductAssemblies.Add(name);
        }
        AppDomain.CurrentDomain.AssemblyLoad+=(_,args)=>CheckLoaded(args.LoadedAssembly);
        foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies())CheckLoaded(assembly);
        AssemblyLoadContext.Default.Resolving+=(_,name)=>
        {
            if(!assemblyPins.TryGetValue(name.Name!,out var pin))throw new InvalidDataException("unreviewed_assembly_resolution:"+name.FullName);
            VerifyPin(deployment,pin);
            return AssemblyLoadContext.Default.LoadFromAssemblyPath(PathUnder(deployment,pin.GetProperty("path").GetString()!));
        };
        // No product type or method is inspected before this resolver is installed.
        var scripts=AssemblyLoadContext.Default.LoadFromAssemblyPath(PathUnder(deployment,"Jianxia2.BusinessScripts.dll"));
        NativeLibrary.SetDllImportResolver(scripts,(name,_,_)=>
        {
            nativeImportAttempts++;
            Console.WriteLine(JsonSerializer.Serialize(new{step="nativeImportRejected",name,nativeImportAttempts}));
            throw new InvalidOperationException("native_execution_forbidden:"+name);
        });
        Record("nativeGuardInstalled",new{assembly=scripts.FullName,failClosed=true});
        var shared=AssemblyLoadContext.Default.LoadFromAssemblyPath(PathUnder(deployment,"Jianxia2.Shared.dll"));
        var host=AssemblyLoadContext.Default.LoadFromAssemblyPath(PathUnder(deployment,"Jianxia2.BusinessHost.dll"));
        foreach(var pin in manifest.GetProperty("expectedEmbeddedResources").EnumerateArray())
        {
            string name=pin.GetProperty("name").GetString()!;
            var owners=new[]{shared,host}.Where(a=>a.GetManifestResourceNames().Contains(name)).ToArray();
            Must(owners.Length==1,"embedded_owner:"+name);
            using var stream=owners[0].GetManifestResourceStream(name)!;using var bytes=new MemoryStream();stream.CopyTo(bytes);
            Must(bytes.Length==pin.GetProperty("bytes").GetInt64()&&Hash(bytes.ToArray())==pin.GetProperty("sha256").GetString(),"embedded_pin:"+name);
        }
        Record("embeddedPins",new{count=manifest.GetProperty("expectedEmbeddedResources").GetArrayLength()});
        InvokeValidators(host,shared,Path.Combine(deployment,"CombatSkills","Resources"),manifest.GetProperty("expectedRuntimeIdentity").GetString()!);
        foreach(var pin in manifest.GetProperty("auditedSourceFiles").EnumerateArray())VerifyPin(repository,pin);
        foreach(var pin in manifest.GetProperty("assemblies").EnumerateArray())VerifyPin(deployment,pin);
        foreach(var pin in manifest.GetProperty("deploymentDataFiles").EnumerateArray())VerifyPin(deployment,pin);
        Record("postPins",new{unchanged=true,nativeImportAttempts});phase="complete";
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void InvokeValidators(Assembly host,Assembly shared,string resources,string expectedIdentity)
    {
        Must(nativeImportAttempts==0,"native_attempt_before_validators");
        var configuration=shared.GetType("Jianxia2.Shared.MobileSkillRuntimeConfiguration",true)!;
        var initialized=configuration.GetProperty("IsInitialized",BindingFlags.Public|BindingFlags.Static)!;
        bool IsInitialized()=>(bool)initialized.GetValue(null)!;
        before=IsInitialized();Must(before==false,"unexpected_preinitialized_runtime_configuration");
        phase="action-validator";
        InvokeOne(host,"BladeActionDefinitions",resources);
        afterAction=IsInitialized();Must(afterAction==false,"action_initialized_runtime_configuration");
        Must(nativeImportAttempts==0,"native_attempt_after_action");
        Record("actionValidator",new{status="pass",runtimeConfigurationInitialized=afterAction,nativeImportAttempts});
        phase="root-validator";
        InvokeOne(host,"BladeRootCombatDefinitions",resources);
        afterRoot=IsInitialized();Must(afterRoot==true,"root_did_not_initialize_configuration");
        object current=configuration.GetProperty("Current",BindingFlags.Public|BindingFlags.Static)!.GetValue(null)!;
        configurationIdentity=(string)configuration.GetProperty("Identity")!.GetValue(current)!;
        Must(configurationIdentity==expectedIdentity,"unexpected_runtime_configuration_identity");
        Must(nativeImportAttempts==0,"native_attempt_after_root");
        Record("rootValidator",new{status="pass",runtimeConfigurationInitialized=afterRoot,configurationIdentity,nativeImportAttempts});
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void InvokeOne(Assembly host,string typeName,string resources)
    {
        var type=host.GetType("Jianxia2.BusinessHost.ActiveSkills."+typeName,true)!;
        var method=type.GetMethod("ValidateOriginalSources",BindingFlags.NonPublic|BindingFlags.Static,null,new[]{typeof(string)},null)
            ??throw new MissingMethodException(typeName,"ValidateOriginalSources(string)");
        attemptedValidators.Add(typeName+".ValidateOriginalSources(string)");
        method.Invoke(null,new object[]{resources});
    }
}
