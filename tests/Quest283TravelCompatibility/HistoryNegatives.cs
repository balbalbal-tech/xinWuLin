using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.Quest283Transactions;
internal sealed partial class CompatSuite
{
    private static T Copy<T>(T value)=>JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json),BusinessStore.Json)!;
    private OnlineState Earned(string key)=>JsonSerializer.Deserialize<OnlineState>(earnedStates[key],BusinessStore.Json)!;
    private AdventureMapCatalog Catalog()=>new(AdventureNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz")),ShaolinTravelProfile.Load(Path.Combine(root,"server-business/Online/FactionTravel/Resources/shaolin-navigation.json.gz")));
    private void ColdReject(OnlineState state,string label)
    {
        string? staticCode=null,coldCode=null;
        try{BusinessStore.Validate(state);}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or JsonException){staticCode=e.Message;}
        string dir=Path.Combine(temporary,"negative-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json);string file=Path.Combine(dir,"business-world.json");File.WriteAllBytes(file,bytes);
        try{using var cold=new BusinessStore(dir,Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.Default.Append(204).ToHashSet(),Catalog());}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or JsonException){coldCode=e.Message;}
        Check(staticCode is not null,"static rejects "+label);
        Check(coldCode==staticCode&&File.ReadAllBytes(file).SequenceEqual(bytes),"cold reader rejects without rewriting "+label);
        Console.WriteLine("REJECT "+label+":"+staticCode+"/"+coldCode);
    }
    private Task HistoryNegatives()
    {
        foreach(string key in new[]{"35-A-F-36/A","35-36-A-F/A"})
        {
            var s=Earned(key);var p=s.AdventurePlayers[id];p.Experience+=77;var q=p.Quest283!;
            q.Acceptance=Quest283Policy.Receipt(q.Acceptance.Data with{ExperienceBefore=q.Acceptance.Data.ExperienceBefore+77,ExperienceAfter=q.Acceptance.Data.ExperienceAfter+77});
            ColdReject(s,"rehashed-unearned-exp-jump-"+key);
        }
        foreach(string kind in new[]{"mixed-revision","occupied-learning-step","time-inversion","skill-owner","skill-domain","learning-faction","growth-evidence"})
        {
            var s=Earned("35-A-36-F/F");var p=s.AdventurePlayers[id];var q=p.Quest283!;var lesson=s.ActiveSkills[id].OrdinaryTraining!;var d=q.Acceptance.Data;
            switch(kind)
            {
                case "mixed-revision":d=d with{Request=d.Request with{ExpectedActorRevision=lesson.ExpectedActorRevision-1},ActorRevision=lesson.ExpectedActorRevision};break;
                case "occupied-learning-step":d=d with{Request=d.Request with{ExpectedActorRevision=lesson.ExpectedActorRevision,ExpectedPlayerRevision=lesson.ExpectedPlayerRevision},ActorRevision=lesson.ExpectedActorRevision+1,PlayerRevision=lesson.ExpectedPlayerRevision+1};break;
                case "time-inversion":d=d with{UnixMs=lesson.LearnedUnixMs-1};break;
                case "skill-owner":s.ActiveSkills[id].CharacterId++;break;
                case "skill-domain":s.ActiveSkills[id].Policy="forged-qa-domain";break;
                case "learning-faction":lesson.SectAtLearning=1;break;
                case "growth-evidence":q.Completion=Quest283Policy.Receipt(q.Completion!.Data with{GrowthSha256=new string('0',64)});break;
            }
            q.Acceptance=Quest283Policy.Receipt(d);if(q.Completion is{} f)q.Completion=Quest283Policy.Receipt(f.Data with{ParentReceiptSha256=q.Acceptance.Sha256});
            ColdReject(s,kind);
        }
        {
            var s=Earned("35-A-36-F/F");var p=s.AdventurePlayers[id];long time=p.FactionTravel!.Receipts.Last().Data.UnixMs-1;
            p.Quest283!.Completion=Quest283Policy.Receipt(p.Quest283.Completion!.Data with{UnixMs=time});p.OrdinaryProgression!.AcceptedUnixMs=time;
            ColdReject(s,"finish-before-actual-departure-clock");
        }
        foreach(bool completion in new[]{false,true})
        {
            var s=Earned("A-F-35-36/36");var old=s.ActiveSkills[id].SecondLesson!;var q=old.PrefixPlayer.Quest283!;
            if(completion){q.Completion=Quest283Policy.Receipt(q.Completion!.Data with{UnixMs=q.Completion.Data.UnixMs+1});old.PrefixPlayer.OrdinaryProgression!.AcceptedUnixMs=q.Completion.Data.UnixMs;}
            else {q.Acceptance=Quest283Policy.Receipt(q.Acceptance.Data with{UnixMs=q.Acceptance.Data.UnixMs+1});q.Completion=Quest283Policy.Receipt(q.Completion!.Data with{ParentReceiptSha256=q.Acceptance.Sha256});}
            old.PrefixPlayerSha256=SecondCombatLessonPolicy.Hash(old.PrefixPlayer);
            ColdReject(s,"rehashed-old-quest-prefix-"+(completion?"finish":"accept"));
        }
        return Task.CompletedTask;
    }
}
