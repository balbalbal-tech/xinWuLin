using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

public static partial class MobileBootstrapLaunch
{
    private static MobileBootstrapOptions ParseSourceWorld(string[] args)
    {
        string[] allowed=["--mobile-bootstrap-profile","--mobile-bootstrap-projection","--mobile-source-world-config","--mobile-source-world-contract-out","--business-data","--maps","--data-dir","--adventure-navigation","--mobile-navigation","--mobile-map","--port","--mobile-source-fixed-tasks","--starter-story-data","--ordinary-growth-data","--ordinary-growth-experience-data"];
        var values=new Dictionary<string,string>(StringComparer.Ordinal);
        for(int i=0;i<args.Length;i+=2)
        {if(!allowed.Contains(args[i])||i+1>=args.Length||args[i+1].StartsWith("--",StringComparison.Ordinal)||!values.TryAdd(args[i],args[i+1]))throw new ArgumentException("source_world_launch_option");}
        string Required(string k)=>values.GetValueOrDefault(k) is{Length:>0} v?v:throw new ArgumentException("source_world_required_option:"+k);
        foreach(var key in allowed.Where(x=>x is not("--port" or "--mobile-map" or "--mobile-source-world-contract-out" or "--mobile-source-fixed-tasks" or "--starter-story-data" or "--ordinary-growth-data" or "--ordinary-growth-experience-data")))_ = Required(key);
        if(Required("--mobile-bootstrap-profile")!=SourceWorldWire.Profile)throw new ArgumentException("source_world_profile");
        if(!Path.IsPathFullyQualified(Required("--data-dir")))throw new ArgumentException("source_world_absolute_save_required");
        if(values.TryGetValue("--port",out var port)&&(!int.TryParse(port,out int p)||p is <0 or >65535))throw new ArgumentException("source_world_port");
        uint map=values.GetValueOrDefault("--mobile-map","25") switch{"25"=>25u,"8"=>8u,_=>throw new ArgumentException("source_world_mobile_map")};
        var contractOutput=values.GetValueOrDefault("--mobile-source-world-contract-out");
        if(contractOutput is not null&&!Path.IsPathFullyQualified(contractOutput))throw new ArgumentException("source_world_absolute_contract_required");
        bool tasks=values.TryGetValue("--mobile-source-fixed-tasks",out var taskVersion);
        string[] taskSources=["--starter-story-data","--ordinary-growth-data","--ordinary-growth-experience-data"];
        if(tasks&&(taskVersion!="1"||map!=25)||taskSources.Any(k=>values.ContainsKey(k))!=tasks||tasks&&taskSources.Any(k=>!values.TryGetValue(k,out var v)||!Path.IsPathFullyQualified(v)))
            throw new ArgumentException("fixed_task_launch_tuple");
        var source=SourceWorldStartup.Load(Required("--mobile-source-world-config"),Required("--maps"),Required(map==25?"--adventure-navigation":"--mobile-navigation"));
        if(tasks!=(source.FixedTaskContacts is not null)||tasks&&Path.GetFullPath(Required("--starter-story-data"))!=Path.GetFullPath(source.FixedTaskResourceRoot!))throw new InvalidDataException("fixed_task_launch_source");
        var projection=ReadProjection(Required("--mobile-bootstrap-projection"));ValidateGodotProjection(projection);
        if(projection.HeroPrototypeId!=900)throw new InvalidDataException("source_world_hero_prototype");
        return new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileMapId:map,
            MobileNavigationPath:Required("--mobile-navigation"),EnableBoundedPortalLifetimeTransfer:true,EnableStarter261:tasks,EnableManualLevelUp:tasks,TaskFlowVersion:tasks?MobileTaskFlowContract.Version:0,TaskExperienceRulesVersion:tasks?2:1,SourceWorld:source,SourceWorldContractOutputPath:contractOutput);
    }
    internal static void PrepareSourceWorldSave(string path,SourceWorldStartup startup)
    {
        if(!Path.IsPathFullyQualified(path))throw new ArgumentException("source_world_absolute_save_required");
        const string name="source-world-display-save.json";var marker=Path.Combine(path,name);
        if(Directory.Exists(path)&&Directory.EnumerateFileSystemEntries(path).Any()&&!File.Exists(marker))throw new InvalidDataException("source_world_requires_separate_save");
        if(File.Exists(marker))
        {
            var bytes=SourceWorldStartup.ReadBounded(marker,32768);
            var old=JsonSerializer.Deserialize<SourceWorldIdentity>(bytes,WireJson.Options);
            if(old!=startup.Identity)throw new InvalidDataException("source_world_save_identity");
        }
        else{Directory.CreateDirectory(path);File.WriteAllBytes(marker,WireJson.Encode(startup.Identity));}
    }
}
