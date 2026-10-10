using System.Text.Json;
using Jianxia2.BusinessHost;
internal static class LiveHost
{
    // Explicit test-mode server for real Godot QA. Uses System time, no accounts,
    // actors, HP, skills or coordinates are injected. Client performs real auth
    // and creation, all gameplay is ordinary production request handling.
    internal static async Task Run(string sourceRoot,string maps,string output)
    {
        string root=Path.GetFullPath(sourceRoot);output=Path.GetFullPath(output);
        if(Directory.Exists(output))throw new InvalidOperationException("fresh_live_directory_required");Directory.CreateDirectory(output);
        string R(string name)=>Path.Combine(root,"server-business/Online",name,"Resources");
        await using var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),Path.Combine(output,"private-save"),Path.GetFullPath(maps),0,
            AdventureNavigationPath:Path.Combine(R("Adventure"),"quanzhou-navigation.json.gz"),CombatTestEnabled:true,CombatTestMapRoot:R("CombatTestMap"),CombatTestItemRoot:R("CombatTestItems")));
        await host.StartAsync();File.WriteAllText(Path.Combine(output,"ready.json"),JsonSerializer.Serialize(new{port=host.Port,testMode=true,clock="system",save="private-save",policy="new-source-monster-single-impact-five-models-v2"}));
        using var deadline=new CancellationTokenSource(TimeSpan.FromMinutes(8));
        while(!File.Exists(Path.Combine(output,"stop.request"))&&!deadline.IsCancellationRequested)await Task.Delay(100);
        if(deadline.IsCancellationRequested)throw new TimeoutException("live_qa_stop_deadline");
    }
}
