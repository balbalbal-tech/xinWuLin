using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.StarterStory;

internal sealed record MobileTaskStorage(int Variable, int Bit)
{
    internal long Mask => 1L << (Bit - 1);
}
// Trusted runtime input, never deserialized from a save/client. Load verifies the
// complete original closure before compiling capabilities or reading storage.
internal sealed class StarterStoryMobileV2Catalog
{
    internal StarterStoryCatalog Story { get; }
    internal string SourceIdentity { get; }
    internal string Identity { get; }
    internal int ExperienceRulesVersion {get;}
    internal long AwardExperience(long before,int amount)=>ExperienceRulesVersion==StarterStoryMobileExperiencePolicy.Legacy ? StarterStoryPolicy.AwardExperience(before,amount) : StarterStoryMobileExperiencePolicy.Award(before,amount,ExperienceDomain.Maximum);
    internal MobileTaskFlowExperienceDomain ExperienceDomain {get;}
    internal IReadOnlyDictionary<int,MobileTaskStorage> Storage { get; }
    internal IReadOnlyList<int> ActiveSlots { get; }
    internal IReadOnlyDictionary<int,string> Denied { get; }
    internal StarterStoryMobileV2Catalog(StarterStoryCatalog story,string sourceIdentity,
        IReadOnlyDictionary<int,MobileTaskStorage> storage,IReadOnlyList<int> activeSlots,int experienceRulesVersion=StarterStoryMobileExperiencePolicy.Legacy)
    {
        if(string.IsNullOrEmpty(sourceIdentity)||story.Definitions.Count is <1 or >MobileTaskFlowContract.MaximumTasks ||
            storage.Count!=story.Definitions.Count||activeSlots.Count!=10||activeSlots.Distinct().Count()!=activeSlots.Count)
            throw new InvalidDataException("mobile_task_v2_source_shape");
        if(experienceRulesVersion is not(StarterStoryMobileExperiencePolicy.Legacy or StarterStoryMobileExperiencePolicy.PositiveInteger))throw new InvalidDataException("mobile_task_experience_rules_version");
        ExperienceRulesVersion=experienceRulesVersion;
        Story=story;SourceIdentity=sourceIdentity;
        Storage=new System.Collections.ObjectModel.ReadOnlyDictionary<int,MobileTaskStorage>(storage.ToDictionary(x=>x.Key,x=>x.Value));
        ActiveSlots=Array.AsReadOnly(activeSlots.ToArray());
        var denied=new Dictionary<int,string>();
        foreach(var d in story.Definitions.Values)
        {
            if(!Storage.TryGetValue(d.Id,out var cell)||cell.Bit is <1 or >31||cell.Variable<1||d.Id<1)
                throw new InvalidDataException("mobile_task_v2_storage_shape");
            denied[d.Id]=Compile(d,sourceIdentity,experienceRulesVersion);
        }
        if(Storage.Values.GroupBy(x=>(x.Variable,x.Bit)).Any(g=>g.Count()!=1))throw new InvalidDataException("mobile_task_v2_storage_collision");
        Denied=new System.Collections.ObjectModel.ReadOnlyDictionary<int,string>(denied);
        long quantum=OrdinaryGrowth.OrdinaryGrowthPolicy.Costs[2],budget=0;
        static long Gcd(long a,long b){while(b!=0){long remainder=a%b;a=b;b=remainder;}return a;}
        foreach(var d in story.Definitions.Values.Where(d=>denied[d.Id]==""))
            foreach(var action in d.Actions!.Accept.Concat(d.Actions.Finish).Where(a=>a.Kind==StarterStoryActionKind.Experience))
            {quantum=Gcd(quantum,action.Amount);budget=checked(budget+action.Amount);}
        ExperienceDomain=new(quantum,budget);
        if(!ExperienceDomain.ValidShape)throw new InvalidDataException("mobile_task_v2_experience_budget");
        var canonical=new{Version=MobileTaskFlowContract.Version,SourceIdentity,ActiveSlots,ExperienceDomain,
            Tasks=story.Definitions.Values.OrderBy(d=>d.Id).Select(d=>new{d.Id,d.Name,d.FromKey,d.ToKey,
                Storage=Storage[d.Id],AcceptActions=d.Actions?.Accept,FinishActions=d.Actions?.Finish,
                AcceptConditions=d.Conditions?.Accept,FinishConditions=d.Conditions?.Finish,Denied=denied[d.Id]}).ToArray()};
        // Keep historical rule1 canonical bytes EXACTLY unchanged. Rule2 is a new archive identity.
        byte[] identityBytes=ExperienceRulesVersion==StarterStoryMobileExperiencePolicy.Legacy?JsonSerializer.SerializeToUtf8Bytes(canonical):JsonSerializer.SerializeToUtf8Bytes(new{ExperienceRulesVersion,Catalog=canonical});
        Identity=Convert.ToHexString(SHA256.HashData(identityBytes)).ToLowerInvariant();
    }
    internal static StarterStoryMobileV2Catalog Load(string root,int experienceRulesVersion=StarterStoryMobileExperiencePolicy.Legacy)
    {
        var story=StarterStoryCatalog.Load(root);
        byte[] bytes=File.ReadAllBytes(Path.Combine(root,"first-slice-source-contract.json"));
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=StarterStoryCatalog.SourceSha256)
            throw new InvalidDataException("mobile_task_v2_source_changed");
        using var doc=JsonDocument.Parse(bytes);var s=doc.RootElement.GetProperty("storage");
        if(s.GetProperty("triggerCountOffset").GetInt32()!=10||s.GetProperty("triggerStateOffset").GetInt32()!=20||s.GetProperty("extraOffset").GetInt32()!=30)
            throw new InvalidDataException("mobile_task_v2_trigger_storage_unsupported");
        return new(story,StarterStoryCatalog.SourceSha256,
            s.GetProperty("completion").EnumerateArray().ToDictionary(x=>x.GetProperty("task").GetInt32(),x=>new MobileTaskStorage(x.GetProperty("variable").GetInt32(),x.GetProperty("bit").GetInt32())),
            s.GetProperty("activeSlots").EnumerateArray().Select(x=>x.GetInt32()).ToArray(),experienceRulesVersion);
    }
    internal string Capability(int id)=>Denied.GetValueOrDefault(id,"mobile_task_v2_unknown_task");
    private static string Compile(StarterStoryDefinition d,string source,int experienceRulesVersion)
    {
        if(d.SourceRuleIdentity!=source)return "mobile_task_v2_source_identity";
        if(d.FromKey!="yesou"||d.ToKey!="yesou")return "mobile_task_v2_npc_unsupported";
        if(d.Actions is null||d.Conditions is null)return "mobile_task_v2_rules_missing";
        if(d.Conditions.Accept.Concat(d.Conditions.Finish).Any(x=>x.Kind is not(StarterStoryConditionKind.MinimumLevel or StarterStoryConditionKind.TaskVariableEquals or StarterStoryConditionKind.NoPlayerRoute or StarterStoryConditionKind.PreviousTaskComplete)))
            return "mobile_task_v2_condition_unsupported";
        foreach(var a in d.Actions.Accept.Concat(d.Actions.Finish))
        {
            if(a.Kind==StarterStoryActionKind.Experience)
            {try{if(experienceRulesVersion==StarterStoryMobileExperiencePolicy.Legacy)StarterStoryPolicy.AwardExperience(0,a.Amount);else StarterStoryMobileExperiencePolicy.Award(0,a.Amount,MobileTaskFlowContract.MaximumExperience);}catch(InvalidDataException){return "mobile_task_v2_experience_unsupported";}}
            else if(a.Kind==StarterStoryActionKind.Statistic){if(a.Text!="MainTask_New1B"||a.Amount!=1)return "mobile_task_v2_statistic_unsupported";}
            else if(a.Kind is StarterStoryActionKind.AddTaskVariable or StarterStoryActionKind.SetTaskVariable)
            {if(a.Key is not(3359 or 3378))return "mobile_task_v2_variable_unsupported";}
            else return "mobile_task_v2_action_unsupported";
        }
        return "";
    }
}
