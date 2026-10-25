using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.SourceMapDefinitions;

namespace Jianxia2.BusinessHost;

public sealed record SourceSingleMapPopulationIdentity(string Domain,SourceSingleMapPlanIdentity SingleMap,
    string PreparationSha256,string RuntimeBindingSha256,SourceWorldIdentity Population);

public sealed record SourceSingleMapPortableFile(string Path,int Bytes,string Sha256);
public sealed record SourceSingleMapPortablePopulationEnvelope(int Version,string Kind,
    SourceWorldLaunchConfiguration Inputs,SourceSingleMapPortableFile[] Files);

/// <summary>Bounded retained inputs to the existing generic source planner. No allocation or listener.</summary>
public sealed class SourceSingleMapPopulationPreparation
{
    public const string IdentityDomain="NEW-single-map-source-population-initialize-v1";
    internal SourceSingleMapPreparation Domain {get;}
    internal SourceRuntimeMapBindingPlan Bindings {get;}
    internal SourceWorldStartup Startup {get;private set;}=null!;
    public SourceSingleMapPopulationIdentity Identity {get;private set;}=null!;
    internal string ConfigurationPath {get;}
    internal string MapsPath {get;}
    internal string NavigationPath {get;}
    private readonly Dictionary<string,byte[]> snapshots=new(StringComparer.Ordinal);
    private SourceSingleMapPopulationPreparation(SourceSingleMapPreparation domain,SourceMapDefinitionPlan definitions,string path)
    {
        Domain=domain;Bindings=SourceRuntimeMapBindingCompiler.FromSingleMap(domain.Plan,definitions);
        ConfigurationPath=Path.GetFullPath(path);
        MapsPath=Path.Combine(Path.GetDirectoryName(ConfigurationPath)!,".retained-single-map-package");
        NavigationPath=Path.Combine(Path.GetDirectoryName(ConfigurationPath)!,".retained-single-map-navigation.gz");
    }
    public static SourceSingleMapPopulationPreparation Prepare(SourceSingleMapPreparation domain,SourceMapDefinitionPlan definitions,
        string envelopePath,string expectedSha256)
    {
        if(!Path.IsPathFullyQualified(envelopePath))throw new InvalidDataException("single_map_population_absolute_path");
        byte[] config=SourceWorldStartup.ReadBounded(envelopePath,65536);
        if(Hash(config)!=expectedSha256)throw new InvalidDataException("single_map_population_configuration_pin");
        return PrepareSnapshot(domain,definitions,envelopePath,config,expectedSha256,SourceWorldStartup.ReadBounded);
    }
    private static SourceSingleMapPopulationPreparation PrepareSnapshot(SourceSingleMapPreparation domain,SourceMapDefinitionPlan definitions,
        string envelopePath,byte[] config,string identitySha256,Func<string,int,byte[]> read)
    {
        ArgumentNullException.ThrowIfNull(domain);ArgumentNullException.ThrowIfNull(definitions);
        var result=new SourceSingleMapPopulationPreparation(domain,definitions,envelopePath);
        using(var raw=JsonDocument.Parse(config,new JsonDocumentOptions{MaxDepth=8}))SourceWorldStartup.RequireUnique(raw.RootElement);
        var options=new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=8};
        var envelope=JsonSerializer.Deserialize<SourceWorldPreparationEnvelope>(config,options)??throw new InvalidDataException("single_map_population_envelope");
        var (c,kind0Positive,kind6SourceDefaults)=ValidateEnvelope(domain,envelope);
        result.snapshots.Add(result.ConfigurationPath,config);
        result.snapshots.Add(result.MapsPath,domain.Package);result.snapshots.Add(result.NavigationPath,domain.NavigationBytes);
        long total=0;
        void Capture(string path,int maximum)
        {
            if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("single_map_population_absolute_input");
            path=Path.GetFullPath(path);
            if(result.snapshots.ContainsKey(path))throw new InvalidDataException("single_map_population_input_alias");
            byte[] bytes=read(path,checked((int)Math.Min(maximum,64L*1024*1024-total)));total=checked(total+bytes.Length);
            if(total>64L*1024*1024)throw new InvalidDataException("single_map_population_input_total_budget");
            result.snapshots.Add(path,bytes);
        }
        foreach(var file in c.LooseFiles)Capture(file.Path,16*1024*1024);
        Capture(c.VisualCatalogPath,16*1024*1024);Capture(c.VisualEvidencePath,16*1024*1024);
        Capture(c.FixedPopulation!.VisualCatalogPath,16*1024*1024);Capture(c.FixedPopulation!.VisualEvidencePath,16*1024*1024);
        result.Startup=SourceWorldStartup.PrepareSingleMap(result);
        if(c.DynamicCatalogMode=="fixed-world-v2"&&(result.Startup.Plan.Sorts.Count!=0||result.Startup.Plan.Templates.Count!=0||result.Startup.Plan.Attempts.Count!=0))
            throw new InvalidDataException("single_map_fixed_world_requires_empty_dynamic");
        var budget=result.Startup.RuntimeBudgetRequirements;
        if(budget.PlayerCapacity!=1||budget.RetainedOrdinaryCapacity!=0||!(kind0Positive||kind6SourceDefaults&&c.DynamicCatalogMode=="fixed-world-v2")&&result.Startup.FixedPopulation!.ReadyCount!=0)
            throw new InvalidDataException("single_map_population_budget_or_fixed_admission");
        result.Identity=new(IdentityDomain,domain.Plan.Identity,identitySha256,result.Bindings.IdentitySha256,result.Startup.Identity);
        return result;
    }
    private static (SourceWorldLaunchConfiguration Configuration,bool Kind0Positive,bool Kind6SourceDefaults) ValidateEnvelope(
        SourceSingleMapPreparation domain,SourceWorldPreparationEnvelope envelope)
    {
        var c=envelope.Inputs??throw new InvalidDataException("single_map_population_inputs");
        if(envelope.Version!=1||envelope.Kind!=SourceWorldContractPreparation.Kind||c.PlanVersion!=2||c.InputPinMode!="explicit-source-v2"||
            c.RuntimeMapBinding is not null||c.DynamicCatalogMode is not ("source-presentation-v2" or "fixed-world-v2")||c.FixedPopulation is null||c.LooseFiles is not{Length:4}||c.LooseFiles.Any(x=>x is null||x.Gzip)||
            c.MapSourceOverlays is not null||c.JoinExclusions is not null||c.FixedTasks is not null||c.ShopPreview is not null||c.TextPreview is not null||c.PopulationCatalog is not null||c.ReaderCompatibilityMode is not null||
            c.FixedPopulation.MembershipProfile is not null||c.SourceRevisionSha1!=domain.Plan.SourceRevisionSha1||c.NavigationSha256!=domain.Plan.Identity.NavigationSha256)
            throw new InvalidDataException("single_map_population_scope");
        var initialization=c.FixedPopulation.Initialization??throw new InvalidDataException("single_map_fixed_initialization_required");
        bool kind0Positive=initialization.Profile==NewFixedNoncombatPolicy.Kind0PositiveProfile&&
            initialization.InternalLevel==0&&initialization.InternalHp==0&&initialization.AcceptedSourceKinds is{Length:1}&&initialization.AcceptedSourceKinds[0]==0;
        bool legacyKind6=initialization.AcceptedSourceKinds is{Length:1}&&initialization.AcceptedSourceKinds[0]==6;
        bool kind6SourceDefaults=legacyKind6&&initialization.Profile==NewFixedNoncombatPolicy.SourceDefaultsProfile&&initialization.InternalLevel==0&&initialization.InternalHp==0;
        if(c.DynamicCatalogMode=="fixed-world-v2"&&!kind6SourceDefaults)throw new InvalidDataException("single_map_fixed_world_policy_scope");
        if(!kind0Positive&&!legacyKind6)throw new InvalidDataException("single_map_fixed_policy_scope");
        return(c,kind0Positive,kind6SourceDefaults);
    }
    public const string PortableKind="NEW-single-map-portable-population-v1";
    // Canonical signed input remains root-independent. Only this private reader view contains resolved absolute locators.
    public static SourceSingleMapPopulationPreparation PreparePortable(SourceSingleMapPreparation domain,SourceMapDefinitionPlan definitions,
        string envelopePath,string expectedSha256,string resourceRoot)
    {
        ArgumentNullException.ThrowIfNull(domain);ArgumentNullException.ThrowIfNull(definitions);
        RequirePortablePathNoLinks(envelopePath);RequirePortablePathNoLinks(resourceRoot);
        byte[] canonical=ReadPortableRegularFile(envelopePath,65536);
        if(Hash(canonical)!=expectedSha256)throw new InvalidDataException("single_map_portable_envelope_pin");
        using(var raw=JsonDocument.Parse(canonical,new JsonDocumentOptions{MaxDepth=8}))SourceWorldStartup.RequireUnique(raw.RootElement);
        var options=new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=8};
        var portable=JsonSerializer.Deserialize<SourceSingleMapPortablePopulationEnvelope>(canonical,options)
            ??throw new InvalidDataException("single_map_portable_envelope");
        if(portable.Version!=1||portable.Kind!=PortableKind||portable.Inputs is null||portable.Files is not{Length:8})
            throw new InvalidDataException("single_map_portable_scope");
        var inputs=portable.Inputs;
        _=ValidateEnvelope(domain,new SourceWorldPreparationEnvelope(1,SourceWorldContractPreparation.Kind,inputs));
        if(inputs.LooseFiles is not{Length:4}||inputs.LooseFiles.Any(x=>x is null)||inputs.FixedPopulation is null)
            throw new InvalidDataException("single_map_portable_inputs");
        var logical=inputs.LooseFiles.Select(x=>x.Path).Concat(new[]{inputs.VisualCatalogPath,inputs.VisualEvidencePath,
            inputs.FixedPopulation.VisualCatalogPath,inputs.FixedPopulation.VisualEvidencePath}).ToArray();
        if(logical.Any(x=>!PortableRelativePath(x))||logical.Distinct(StringComparer.OrdinalIgnoreCase).Count()!=8)
            throw new InvalidDataException("single_map_portable_path_or_alias");
        var pins=new Dictionary<string,SourceSingleMapPortableFile>(StringComparer.Ordinal);
        long declared=0;
        foreach(var file in portable.Files)
        {
            if(file is null||!PortableRelativePath(file.Path)||file.Bytes is <1 or >16*1024*1024||
                file.Sha256 is not{Length:64}||file.Sha256.Any(c=>c is not (>= '0' and <= '9' or >= 'a' and <= 'f'))||
                !pins.TryAdd(file.Path,file))throw new InvalidDataException("single_map_portable_file_pin");
            declared=checked(declared+file.Bytes);
        }
        if(declared>64L*1024*1024||!pins.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(logical))
            throw new InvalidDataException("single_map_portable_file_set_or_budget");
        string root=Path.GetFullPath(resourceRoot);
        var resolved=new Dictionary<string,SourceSingleMapPortableFile>(StringComparer.Ordinal);
        string Resolve(string relative)
        {
            string path=Path.GetFullPath(Path.Combine(root,relative.Replace('/',Path.DirectorySeparatorChar)));
            if(!path.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar,
                OperatingSystem.IsWindows()?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal))
                throw new InvalidDataException("single_map_portable_root_escape");
            RequirePortablePathNoLinks(path);
            resolved.Add(path,pins[relative]);return path;
        }
        var view=inputs with {LooseFiles=inputs.LooseFiles.Select(x=>x with{Path=Resolve(x.Path)}).ToArray(),
            VisualCatalogPath=Resolve(inputs.VisualCatalogPath),VisualEvidencePath=Resolve(inputs.VisualEvidencePath),
            FixedPopulation=inputs.FixedPopulation with{VisualCatalogPath=Resolve(inputs.FixedPopulation.VisualCatalogPath),
                VisualEvidencePath=Resolve(inputs.FixedPopulation.VisualEvidencePath)}};
        byte[] viewBytes=JsonSerializer.SerializeToUtf8Bytes(new SourceWorldPreparationEnvelope(1,SourceWorldContractPreparation.Kind,view),options);
        if(viewBytes.Length>65536)throw new InvalidDataException("single_map_portable_resolved_view_budget");
        byte[] ReadPinned(string path,int limit)
        {
            if(!resolved.TryGetValue(path,out var pin)||pin.Bytes>limit)throw new InvalidDataException("single_map_portable_unlisted_read");
            RequirePortablePathNoLinks(path);
            byte[] bytes=ReadPortableRegularFile(path,pin.Bytes);
            if(bytes.Length!=pin.Bytes||Hash(bytes)!=pin.Sha256)throw new InvalidDataException("single_map_portable_content_pin");
            return bytes;
        }
        return PrepareSnapshot(domain,definitions,envelopePath,viewBytes,expectedSha256,ReadPinned);
    }
    // NEW Linux x64 locator policy. Hold every directory while opening its child, never follow links,
    // reject devices/FIFOs before reading. Unsupported platforms fail closed, not an unproved fallback.
    internal static byte[] ReadPortableRegularFile(string path,int maximum)
    {
        if(!OperatingSystem.IsLinux()||System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture!=System.Runtime.InteropServices.Architecture.X64)
            throw new PlatformNotSupportedException("single_map_portable_secure_reader_linux_x64_only");
        if(maximum<1||!Path.IsPathFullyQualified(path)||Path.GetFullPath(path)!=path)
            throw new InvalidDataException("single_map_portable_locator_or_budget");
        const int noFollow=0x20000,nonBlock=0x800,closeOnExec=0x80000,directory=0x10000;
        var handles=new List<Microsoft.Win32.SafeHandles.SafeFileHandle>();
        try
        {
            int root=PortableOpenAt(-100,"/",directory|noFollow|nonBlock|closeOnExec);
            if(root<0)throw new IOException("single_map_portable_root_open");
            handles.Add(new((IntPtr)root,true));
            string[] parts=path.Split('/',StringSplitOptions.RemoveEmptyEntries);
            if(parts.Length==0)throw new InvalidDataException("single_map_portable_file_required");
            for(int i=0;i<parts.Length;i++)
            {
                int fd=PortableOpenAt(handles[^1].DangerousGetHandle().ToInt32(),parts[i],noFollow|nonBlock|closeOnExec|(i+1<parts.Length?directory:0));
                if(fd<0)throw new IOException("single_map_portable_nofollow_open");
                handles.Add(new((IntPtr)fd,true));
            }
            byte[] stat=new byte[144]; // Linux x86_64 struct stat, checked architecture above.
            if(PortableFStat(handles[^1].DangerousGetHandle().ToInt32(),stat)!=0||(BitConverter.ToUInt32(stat,24)&0xf000)!=0x8000||BitConverter.ToUInt64(stat,16)!=1)
                throw new InvalidDataException("single_map_portable_regular_file_required");
            long length=BitConverter.ToInt64(stat,48);
            if(length<1||length>maximum)throw new InvalidDataException("single_map_portable_file_budget");
            using var stream=new FileStream(handles[^1],FileAccess.Read,65536,false);
            byte[] bytes=new byte[checked((int)length)];stream.ReadExactly(bytes);
            if(stream.ReadByte()!=-1)throw new InvalidDataException("single_map_portable_file_changed");
            return bytes;
        }
        finally{for(int i=handles.Count-1;i>=0;i--)handles[i].Dispose();}
    }
    [System.Runtime.InteropServices.DllImport("libc",EntryPoint="openat",SetLastError=true)]
    private static extern int PortableOpenAt(int directory,string path,int flags);
    [System.Runtime.InteropServices.DllImport("libc",EntryPoint="fstat",SetLastError=true)]
    private static extern int PortableFStat(int fd,[System.Runtime.InteropServices.Out] byte[] data);

    internal static bool PortableRelativePath(string? value)=>value is{Length:>0 and <=240}&&
        !value.Any(c=>char.IsControl(c)||c is ':' or '\\' or '%' or '?' or '#')&&
        !Path.IsPathRooted(value)&&value.Split('/').All(p=>p.Length>0&&p is not("." or "..")&&p.Trim()==p&&
            !p.EndsWith('.')&&p.All(c=>char.IsAsciiLetterOrDigit(c)||c is '.' or '_' or '-')&&
            !new[]{"CON","PRN","AUX","NUL","COM1","COM2","COM3","COM4","COM5","COM6","COM7","COM8","COM9","LPT1","LPT2","LPT3","LPT4","LPT5","LPT6","LPT7","LPT8","LPT9"}.Contains(p.Split('.')[0],StringComparer.OrdinalIgnoreCase));
    private static void RequirePortablePathNoLinks(string path)
    {
        if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("single_map_portable_absolute_locator");
        for(string? current=Path.GetFullPath(path);current is not null;current=Path.GetDirectoryName(current))
            if((File.Exists(current)||Directory.Exists(current))&&(File.GetAttributes(current)&FileAttributes.ReparsePoint)!=0)
                throw new InvalidDataException("single_map_portable_symlink");
    }
    internal byte[] Read(string path,int limit)
    {
        if(!snapshots.TryGetValue(Path.GetFullPath(path),out var bytes)||bytes.Length is <1||bytes.Length>limit)
            throw new InvalidDataException("single_map_population_snapshot_missing_or_budget");
        return bytes;
    }
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}
