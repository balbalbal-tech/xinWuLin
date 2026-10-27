using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Retryable read-only inputs for the separate NEW world. Never opens or changes any save.
public sealed record NewConfiguredWorldClientInputs(NewConfiguredWorldClientOptions Options,
    NewConfiguredWorldConfiguration Configuration,NewConfiguredWorldPopulationInfo Population,string CatalogSha256,NewConfiguredNpcSourceCatalog? NpcSource=null)
{
    public static NewConfiguredWorldClientInputs Load(string[] args)
    {
        var options=NewConfiguredWorldClientOptions.Parse(args);
        using var file=File.OpenRead(options.Configuration);
        if(file.Length is <1 or >4*1024*1024)throw new InvalidDataException("configured_world_input_budget");
        var bytes=new byte[(int)file.Length];file.ReadExactly(bytes);if(file.ReadByte()!=-1)throw new InvalidDataException("configured_world_input_changed");
        using var document=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});
        NewConfiguredWorldNavigationPolicy.RejectDuplicateProperties(document.RootElement);
        var configuration=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(bytes,NewConfiguredWorldContract.Json)??throw new InvalidDataException("configured_world_catalog_empty");
        if(configuration.Version!=1||configuration.Profile!=NewConfiguredWorldContract.Profile||configuration.OriginalGsPairingRecovered||
            configuration.Maps is not{Length:>0 and <=4096}||configuration.Maps.Any(m=>m is null)||
            configuration.Maps.Select(m=>m.ClientMapId).Distinct().Count()!=configuration.Maps.Length)throw new InvalidDataException("configured_world_catalog_identity");
        foreach(var row in configuration.Maps)NewConfiguredWorldNavigationPolicy.ValidateSelection(row,configuration.Profile,configuration.UnityRevision);
        var population=NewConfiguredWorldPopulationInfo.Load(options.Population);
        var source=options.NpcSource is null?null:NewConfiguredNpcSourceCatalog.Load(options.NpcSource);
        if(source is not null)foreach(var entity in population.Configuration.Entities.Where(e=>e.IsNpc))source.RequireEntity(entity);
        if(options.QuestPolicy is not null)
        {
            using var policy=File.OpenRead(options.QuestPolicy);if(policy.Length is <1 or >65536)throw new InvalidDataException("quest1201_policy_budget");byte[] raw=new byte[(int)policy.Length];policy.ReadExactly(raw);
            if(policy.ReadByte()!=-1||Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant()!=NewConfiguredQuest1201Protocol.PolicySha256)throw new InvalidDataException("quest1201_policy_pin");
        }
        if(options.CombatEnabled)
        {
            using var registry=File.OpenRead(options.CombatRegistry!);if(registry.Length is <1 or >256*1024)throw new InvalidDataException("combat_registry_budget");byte[] raw=new byte[(int)registry.Length];registry.ReadExactly(raw);
            if(registry.ReadByte()!=-1||Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant()!=NewConfiguredCombatProtocol.RegistrySha256)throw new InvalidDataException("combat_registry_pin");
        }
        if(options.All31CombatEnabled)_=XinWuLin.All31SourceMonsters.All31Registry.LoadFile(options.All31CombatRegistry!);
        return new(options,configuration,population,Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),source);
    }
    // Read/JSON/schema/resource-shape errors may be repaired before an explicit retry.
    // MapLoader uses GetProperty/GetInt32 and indexed JSON arrays: missing keys,
    // out-of-range numbers and short arrays must retire the connection, not strand its roster ACK.
    // Fatal errors such as OutOfMemoryException/AccessViolationException are deliberately not caught.
    public static bool IsRecoverable(Exception error)=>error is IOException or UnauthorizedAccessException or
        JsonException or InvalidDataException or ArgumentException or InvalidOperationException or
        FormatException or KeyNotFoundException or IndexOutOfRangeException;
}
