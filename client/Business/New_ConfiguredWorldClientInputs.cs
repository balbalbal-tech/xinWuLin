using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Retryable read-only inputs for the separate NEW world. Never opens or changes any save.
public sealed record NewConfiguredWorldClientInputs(NewConfiguredWorldClientOptions Options,
    NewConfiguredWorldConfiguration Configuration,NewConfiguredWorldPopulationInfo Population,string CatalogSha256,NewConfiguredNpcSourceCatalog? NpcSource=null)
{
    public NewTalkFamilyBindingInput? DefaultGenericBinding{get;init;}
    public NewKillTaskBindingInput? DefaultGenericComposite{get;init;}
    public NewGuide1206BindingInput? DefaultGuide1206{get;init;}
    public NewKillTaskBindingInput? KillTaskBinding{get;init;}
    public NewGenericTalk1204BindingInput? GenericTalkBinding{get;init;}
    public NewTalkFamilyBindingInput? TalkFamilyBinding{get;init;}
    // Per-resource identities captured for this connection, never preset artifact pins.
    public IReadOnlyDictionary<uint,string> NavigationIdentities{get;init;}=new System.Collections.ObjectModel.ReadOnlyDictionary<uint,string>(new Dictionary<uint,string>());
    public static NewConfiguredWorldClientInputs Load(string[] args,Func<NewConfiguredMap,string,byte[]>? readNavigation=null)
    {
        var options=NewConfiguredWorldClientOptions.Parse(args);
        using var file=File.OpenRead(options.Configuration);
        if(file.Length is <1 or >4*1024*1024)throw new InvalidDataException("configured_world_input_budget");
        var bytes=new byte[(int)file.Length];file.ReadExactly(bytes);if(file.ReadByte()!=-1)throw new InvalidDataException("configured_world_input_changed");
        byte[] original=bytes;bytes=NewConfiguredJsonInput.Snapshot(bytes);
        using var document=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});
        NewConfiguredWorldNavigationPolicy.RejectDuplicateProperties(document.RootElement);
        var configuration=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(bytes,NewConfiguredWorldContract.Json)??throw new InvalidDataException("configured_world_catalog_empty");
        if(configuration.Version!=1||configuration.Profile!=NewConfiguredWorldContract.Profile||configuration.OriginalGsPairingRecovered||
            configuration.Maps is not{Length:>0 and <=4096}||configuration.Maps.Any(m=>m is null)||
            configuration.Maps.Select(m=>m.ClientMapId).Distinct().Count()!=configuration.Maps.Length)throw new InvalidDataException("configured_world_catalog_identity");
        foreach(var row in configuration.Maps)NewConfiguredWorldNavigationPolicy.ValidateSelection(row,configuration.Profile,configuration.UnityRevision);
        var population=NewConfiguredWorldPopulationInfo.Load(options.Population,semanticIdentity:options.All31CombatEnabled);
        byte[]? npcBytes=options.NpcSource is null?null:ReadOwned(options.NpcSource,1024*1024);
        var source=npcBytes is null?null:NewConfiguredNpcSourceCatalog.Compile(npcBytes);
        var killBinding=options.KillTaskEnabled?NewKillTaskBindingInput.Compile(ReadOwned(options.GenericDeployment!,256*1024),npcBytes??throw new InvalidDataException("kill_task_npc_source_required"),ReadOwned(options.GenericDialogue!,512*1024),ReadOwned(options.KillSource!,512*1024)):null;
        var genericBinding=options.GenericTalkEnabled?NewGenericTalk1204BindingInput.Compile(ReadOwned(options.GenericDeployment!,32768),npcBytes??throw new InvalidDataException("generic1204_npc_source_required"),ReadOwned(options.GenericDialogue!,32768)):null;
        var familyBinding=killBinding?.TalkInput??(options.TalkFamilyEnabled?NewTalkFamilyBindingInput.Compile(ReadOwned(options.GenericDeployment!,256*1024),npcBytes??throw new InvalidDataException("talk_family_npc_source_required"),ReadOwned(options.GenericDialogue!,512*1024)):null);
        NewKillTaskBindingInput? normalComposite=null;NewGuide1206BindingInput? normalGuide=null;
        if(options.All31CombatEnabled&&options.ManualLevelEnabled&&!options.FieldAiEnabled&&!options.PlayerHealthEnabled&&options.GenericDeployment is null&&options.NpcSource is{} npcPath)
        {
            string directory=Path.GetDirectoryName(Path.GetFullPath(npcPath))!;
            normalGuide=NewGuide1206BindingInput.Compile(ReadOwned(Path.Combine(directory,"ordinary-guide1206-1209-source-deployment.v2.json"),384*1024),npcBytes!,ReadOwned(Path.Combine(directory,"talk-family-source-dialogue.v1.json"),512*1024),ReadOwned(Path.Combine(directory,"talk-kill-source-dialogue.v1.json"),512*1024));
            normalComposite=normalGuide.FourTaskPresentation;
        }
        if(source is not null)foreach(var entity in population.Configuration.Entities.Where(e=>e.IsNpc))source.RequireEntity(entity);
        if(options.QuestPolicy is not null)
        {
            using var policy=File.OpenRead(options.QuestPolicy);if(policy.Length is <1 or >65536)throw new InvalidDataException("quest1201_policy_budget");byte[] raw=new byte[(int)policy.Length];policy.ReadExactly(raw);
            if(policy.ReadByte()!=-1)throw new InvalidDataException("quest1201_policy_changed");NewConfiguredJsonInput.ValidateObject(NewConfiguredJsonInput.Snapshot(raw),32);
        }
        if(options.CombatEnabled)
        {
            using var registry=File.OpenRead(options.CombatRegistry!);if(registry.Length is <1 or >256*1024)throw new InvalidDataException("combat_registry_budget");byte[] raw=new byte[(int)registry.Length];registry.ReadExactly(raw);
            if(registry.ReadByte()!=-1)throw new InvalidDataException("combat_registry_changed");NewConfiguredJsonInput.ValidateObject(NewConfiguredJsonInput.Snapshot(raw),32);
        }
        if(options.All31CombatEnabled)_=XinWuLin.All31SourceMonsters.All31Registry.LoadFile(options.All31CombatRegistry!);
        var navigationIdentities=new Dictionary<uint,string>();
        var sourceContracts=options.SourceContracts is{} selection?NewConfiguredMapSourceContracts.Load(selection):null;
        if(options.All31CombatEnabled||sourceContracts is not null)
        {
            readNavigation??=ReadNavigationResource;
            foreach(var row in configuration.Maps)
            {
                if(!NewConfiguredWorldContract.ResourceNameValid(row.ResourceName))throw new InvalidDataException("configured_world_resource_name");
                bool road=row.ExperimentalNavigation is not null;
                if(!road&&row.Availability!=NewConfiguredWorldContract.NavigationReady)continue;
                string name=road?NewConfiguredRoadProfileRegistry.Require(row.ClientMapId).ArtifactFile:"navigation.json.gz";
                navigationIdentities.Add(row.ClientMapId,NewConfiguredJsonInput.NavigationIdentity(readNavigation(row,name),!road));
            }
        }
        return new(options,configuration,population,sourceContracts is not null?sourceContracts.CatalogIdentity(bytes,navigationIdentities):options.All31CombatEnabled?NewConfiguredJsonInput.CatalogIdentity(bytes,options.NavigationUse,navigationIdentities):Convert.ToHexString(SHA256.HashData(original)).ToLowerInvariant(),source)
        {DefaultGuide1206=normalGuide,DefaultGenericBinding=normalComposite?.TalkInput,DefaultGenericComposite=normalComposite,KillTaskBinding=killBinding,GenericTalkBinding=genericBinding,TalkFamilyBinding=familyBinding,NavigationIdentities=new System.Collections.ObjectModel.ReadOnlyDictionary<uint,string>(navigationIdentities)};
    }
    private static byte[] ReadOwned(string path,int maximum)
    {using var file=File.OpenRead(path);if(file.Length<1||file.Length>maximum)throw new InvalidDataException("configured_world_owned_input_budget");var bytes=new byte[(int)file.Length];file.ReadExactly(bytes);if(file.ReadByte()!=-1)throw new InvalidDataException("configured_world_owned_input_changed");return bytes;}
    private static byte[] ReadNavigationResource(NewConfiguredMap row,string name)
    {
        string path=row.ResourceDirectory+"/"+name;
        using var file=Godot.FileAccess.Open(path,Godot.FileAccess.ModeFlags.Read);
        if(file is null)throw new FileNotFoundException("configured_world_navigation_missing",path);
        ulong length=file.GetLength();int maximum=name=="navigation.json.gz"?64*1024*1024:2*1024*1024;
        if(length==0||length>(ulong)maximum)throw new InvalidDataException("configured_world_navigation_budget");
        byte[] bytes=file.GetBuffer((long)length);
        if((ulong)bytes.Length!=length||file.GetLength()!=length)throw new InvalidDataException("configured_world_navigation_changed");
        return bytes;
    }
    // Read/JSON/schema/resource-shape errors may be repaired before an explicit retry.
    // MapLoader uses GetProperty/GetInt32 and indexed JSON arrays: missing keys,
    // out-of-range numbers and short arrays must retire the connection, not strand its roster ACK.
    // Fatal errors such as OutOfMemoryException/AccessViolationException are deliberately not caught.
    public static bool IsRecoverable(Exception error)=>error is IOException or UnauthorizedAccessException or
        JsonException or InvalidDataException or ArgumentException or InvalidOperationException or
        FormatException or KeyNotFoundException or IndexOutOfRangeException;
}
