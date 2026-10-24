using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.StarterStory;
namespace Jianxia2.BusinessHost;

// Explicit NEW input; task source is read only when this entire object is present.
public sealed record SourceFixedTaskAdapterConfiguration(int Version,string Profile,string ResourceRoot,JsonElement Contacts);
public sealed partial class SourceWorldStartup
{
    internal SourceFixedTaskContactCatalog? FixedTaskContacts {get;private set;}
    internal StarterStoryMobileV2Catalog? FixedTaskCatalog {get;private set;}
    internal string? FixedTaskResourceRoot=>resolvedConfiguration.FixedTasks?.ResourceRoot;
    private void InitializeFixedTasks(SourceFixedTaskAdapterConfiguration? input)
    {
        if(input is null)return;
        if(input.Version!=1||input.Profile!=SourceFixedTaskContactCatalog.Profile||
            !Path.IsPathFullyQualified(input.ResourceRoot)||!ExplicitSourcePins||PlanV2 is null||
            FixedPopulation is null||FixedPublicContract is null||RuntimeMapBinding.SourceGsMapId!=100)
            throw new InvalidDataException("fixed_task_startup_profile");
        if(input.Contacts.ValueKind!=JsonValueKind.Object||input.Contacts.GetRawText().Length>32768)
            throw new InvalidDataException("fixed_task_configuration_budget");
        RequireUnique(input.Contacts);
        var options=new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=8};
        var config=input.Contacts.Deserialize<SourceFixedTaskContactConfiguration>(options)??throw new InvalidDataException("fixed_task_configuration");
        FixedTaskCatalog=StarterStoryMobileV2Catalog.Load(input.ResourceRoot,2);
        FixedTaskContacts=SourceFixedTaskContactCatalog.Compile(config,FixedPopulation,FixedTaskCatalog,input.ResourceRoot);
    }
}
