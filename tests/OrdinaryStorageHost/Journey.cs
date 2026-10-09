using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using StoryReply = Jianxia2.Shared.StarterStoryReply;
internal sealed partial class StarterTownSuite
{
    private static StarterTownTeamRequest TeamIntent(StoryReply story) => new() { ExpectedRevision=story.State!.Revision,
        OperationId=story.State.Revision.ToString(System.Globalization.CultureInfo.InvariantCulture)+":"+Guid.NewGuid().ToString("N"),RequestId=Guid.NewGuid().ToString("N") };
    private static StarterStoryCommand TeacherIntent(StoryReply story) => new() { ExpectedRevision=story.State!.Revision,Session=story.Menu!.Session };
    internal async Task Run()
    {
        if(Directory.Exists(report))throw new InvalidOperationException("fresh_report_required");
        PrepareFixtureExport();
        Directory.CreateDirectory(report);Directory.CreateDirectory(temporary);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temporary,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        try
        {
            if(args.Length==4)await Journey(args[3],args[3]=="male");
            else await Task.WhenAll(Journey("male",true),Journey("female",false));
            if(fixtureExport is not null){WriteFixtureExportReport();return;}
            File.WriteAllText(Path.Combine(report,"report.json"),JsonSerializer.Serialize(new {passed=true,reconstruction=true,assertions,movements,movementTicks,committedHits,committedDeaths,
                authority="Fresh real TCP registration/create/select and actual ordinary261–282,10rabbit deaths,5tail pickup+consumption, recipe1 craft-to282; actual earned-only source/crafted items stored/withdrawn, two storage cold replays per gender; no imported state or completed-task grants",capacityArrangement="full24box from actual crafting; full64bag is reversible rejection-only slot fault because current recipe stamina cannot earn64 items",globalGameClaim=false,
                sourceCommit="5988037fa7f800370581c30c23d3b12a37655a9c",through278Experience=1110,earnedThrough282Experience=2930,afterManualLevel10Experience=358,potential=28,through282Copper=900,task3359=20,
                unknownActions=new[]{7001,7002,7003},unknownPolicy="starter274-unresolved-actions-v1",teamPolicy="new-ordinary-owned-solo-team-v1",
                teacherGuardPolicy="new-local-teacher-anti-enthrallment0-v1",originalGsExecuted=false,originalStoryLuaExecuted=false,pinnedGrowthLuaExecuted=true,skill20Granted=false,godotExecuted=false,genders=args.Length==4?new[]{args[3]}:new[]{"male","female"},legacyMigrationGender="female",storagePolicy="new-ordinary-storage279-24-singleton-v1",storageTransfers,coldStorageReplays,storageCapacity=24,storageHistoryLimit=512,storageTests=true},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine($"PASS reconstructed OrdinaryStorageHost {assertions} assertions; {movements} movements; {committedDeaths} actual273 deaths");
        }
        finally{Directory.Delete(temporary,true);}
    }
    private async Task Journey(string gender,bool detailed)
    {
        string save=Path.Combine(temporary,gender);var credentials=TrainingHostFixture.Credentials();uint character;long clock;
        string inventory,teamId;StarterTownTeamRequest create;
        string actorName=gender=="female"?"城中女侠":"城中少侠";
        await using(var f=new TrainingHostFixture(root,maps,save,storage:gender!="female"))
        {
            await f.Host.StartAsync();await using var c=await f.Register(credentials);
            var creation=TrainingHostFixture.Intent(actorName);
            if(gender=="female")creation=creation with{Gender="female",AppearanceId=AdventureInitialPolicy.FemaleAppearanceId,PolicyId=AdventureInitialPolicy.FemaleId,PolicyVersion=AdventureInitialPolicy.FemaleVersion};
            var created=await TrainingHostFixture.Create(c,creation);Check(created.Accepted,"fresh normal character");character=created.CharacterId;await Reject(f,c,OrdinaryStorageOp.Open,new EmptyRequest(),"character_required","storage_owner_required");await TrainingHostFixture.Select(c,character);
            await Reject(f,c,StarterStoryOp.TeamCreate,new StarterTownTeamRequest{ExpectedRevision=1,OperationId="1:"+Guid.NewGuid().ToString("N")},"starter_town_adoption_required");
            await NorthWorldContract(f,c,gender,gender!="female");
            if(gender!="female")
            {
                await WalkNpc(f,c,OrdinaryStorageNpcIdentity.NorthKey);
                var north=await Open(c,OrdinaryStorageNpcIdentity.NorthKey);
                CheckNorthMenu(north);
                await Reject(f,c,OrdinaryStorageOp.Open,new EmptyRequest(),"storage_locked");
                await WalkNpc(f,c,OrdinaryStorageNpcIdentity.EastKey);var east=await Open(c,OrdinaryStorageNpcIdentity.EastKey);CheckEastMenu(east);
                await Reject(f,c,OrdinaryStorageOp.Open,new EmptyRequest(),"storage_locked");
            }
            await WalkNpc(f,c,"storage");await Reject(f,c,OrdinaryStorageOp.Open,new EmptyRequest(),gender=="female"?"storage_not_enabled":"storage_locked");
            var story=await OrdinaryChain(f,c,gender);story=await Story(c,StarterStoryOp.Accept,Intent(story,273));Check(story.Accepted,"genuine accept273");
            foreach(int target in new[]{1,2,3})
            {
                var training=await Training(c);await Walk(f,c,training.Targets.Single(t=>t.TargetId==target).Position,"target"+target);
                await Hit(f,c,target);await Hit(f,c,target);await Hit(f,c,target);
            }
            await WalkNpc(f,c,"martial-teacher");story=await Open(c,"martial-teacher");story=await Story(c,StarterStoryOp.Finish,Intent(story,273));
            Check(story.Accepted&&story.State is {Experience:390,Cash:700,Task3359:11},"genuine273 prerequisite and balances");
            inventory=JsonSerializer.Serialize(f.Host.Store.State.AdventurePlayers[character].Inventory,BusinessStore.Json);
            Check(f.Host.Store.State.Gameplay.Actors[character].Skills.Count==0,"ordinary skill registry empty");
            if(detailed)await SaveFailure(f,c,StarterStoryOp.Accept,Intent(story,274));
            story=await Open(c,"martial-teacher");CheckSourceMenu(story,actorName);
            var accept274=Intent(story,274) with{RequestId=Guid.NewGuid().ToString("N")};story=await Story(c,StarterStoryOp.Accept,accept274);
            Check(story.Accepted&&story.State is {Experience:390,Cash:700,Task3359:12,Task3378:0},"274 known effects only");
            Check(story.Effects.Where(e=>e.Kind is "task-variable-add" or "task-variable-set" or "compatibility-omission").Select(e=>e.SourceId).SequenceEqual(new[]{241,657,7001,7002}),"274 original known order then explicit Unknown ledger");
            Check(story.State!.StarterTown is {Adopted:true,TeacherVisited:false} town&&town.OmittedUnknownActionIds.SequenceEqual(new[]{7001,7002}),"persistent exact omitted IDs");
            var replay=await Story(c,StarterStoryOp.Accept,accept274);Check(replay.WasReplay&&replay.Effects.Count==0&&replay.State!.Revision==story.State.Revision,"acceptance retry has no second effect");
            await Reject(f,c,StarterStoryOp.Finish,Intent(story,274),"starter_teacher_visit_required");
            if(detailed)await SaveFailure(f,c,StarterStoryOp.TeacherOther,TeacherIntent(story));
            story=await Open(c,"martial-teacher");story=await Story(c,StarterStoryOp.TeacherOther,TeacherIntent(story));
            Check(story.Accepted&&story.State is {Task3378:1,Cash:700,Experience:390}&&story.Effects.Single().Kind=="teacher-script-flag","actual teacher3378 without tuition or skill");
            await Reject(f,c,StarterStoryOp.TeacherOther,TeacherIntent(story),"starter_teacher_already_visited");
            story=await Story(c,StarterStoryOp.Finish,Intent(story,274));Check(story.Accepted&&story.State is {Experience:470,Cash:700,Task3378:0},"274 exact80EXP without10tuition");
            Check(story.Effects.TakeLast(2).Select(e=>e.SourceId).SequenceEqual(new[]{248,657}),"274 finish reward order");
            foreach(var step in new[]{(Id:275,From:"martial-teacher",To:"restaurant"),(Id:276,From:"restaurant",To:"escort")})
            {
                story=await Open(c,step.From);CheckSourceMenu(story,actorName);story=await Story(c,StarterStoryOp.Accept,Intent(story,step.Id));Check(story.Accepted,"accept"+step.Id);
                await Reject(f,c,StarterStoryOp.Finish,Intent(story,step.Id),"starter_wrong_npc");
                await WalkNpc(f,c,step.To);story=await Open(c,step.To);CheckSourceMenu(story,actorName);story=await Story(c,StarterStoryOp.Finish,Intent(story,step.Id));
                Check(story.Accepted&&story.Effects.TakeLast(2).Select(e=>e.SourceId).SequenceEqual(new[]{249,245}),"exact dialogue160EXP then50cash:"+step.Id);
            }
            Check(story.State is {Experience:790,Cash:800,Task3359:14},"through276 exact balances");
            story=await Story(c,StarterStoryOp.Accept,Intent(story,277));Check(story.Accepted,"accept277");
            await WalkNpc(f,c,"yesou");story=await Open(c,"yesou");CheckSourceMenu(story,actorName);await Reject(f,c,StarterStoryOp.Finish,Intent(story,277),"starter_team_required");
            if(detailed)await SaveFailure(f,c,StarterStoryOp.TeamCreate,TeamIntent(story));
            story=await Open(c,"yesou");var firstCreate=TeamIntent(story);story=await Story(c,StarterStoryOp.TeamCreate,firstCreate);
            Check(story.Accepted&&story.State!.StarterTown!.Team is {Members.Count:1} team&&team.Members[0].CharacterId==character&&team.LeaderId==character,"actual owned solo team");
            string firstId=story.State!.StarterTown!.Team!.TeamId;
            story=await Story(c,StarterStoryOp.TeamDisband,TeamIntent(story));Check(story.Accepted&&story.State!.StarterTown!.Team is null,"disband removes relation");
            await Reject(f,c,StarterStoryOp.Finish,Intent(story,277),"starter_team_required");
            replay=await Story(c,StarterStoryOp.TeamCreate,firstCreate with{RequestId=Guid.NewGuid().ToString("N")});Check(replay.Accepted&&replay.Code=="starter_team_operation_replay"&&replay.State!.StarterTown!.Team is null,"retained retry never resurrects disbanded team");
            story=await Open(c,"yesou");create=TeamIntent(story);story=await Story(c,StarterStoryOp.TeamCreate,create);Check(story.Accepted,"replacement solo team");
            teamId=story.State!.StarterTown!.Team!.TeamId;Check(teamId!=firstId,"new team identity");
            if(detailed){Tampering(f,character);await TeamCoexistence(f,c,character);}
            Check(JsonSerializer.Serialize(f.Host.Store.State.AdventurePlayers[character].Inventory,BusinessStore.Json)==inventory,"town retains actual inventory");
            clock=f.Clock.GetTimestamp();
        }
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:clock,storage:gender!="female"))
        {
            await f.Host.StartAsync();await using var c=await f.Login(credentials);await TrainingHostFixture.Select(c,character);
            var story=await Open(c,"yesou");Check(story.State!.StarterTown!.Team!.TeamId==teamId&&story.Menu!.Tasks.Single(t=>t.TaskId==277).CanFinish,"cold team relation and current277 condition");
            var replay=await Story(c,StarterStoryOp.TeamCreate,create with{RequestId=Guid.NewGuid().ToString("N")});Check(replay.Accepted&&replay.Code=="starter_team_operation_replay"&&replay.Effects.Count==0,"cold durable replay no new team");
            story=await Open(c,"yesou");if(detailed){await TeamRotation(f,c,story);story=await Open(c,"yesou");await SaveFailure(f,c,StarterStoryOp.Finish,Intent(story,277));}
            story=await Open(c,"yesou");story=await Story(c,StarterStoryOp.Finish,Intent(story,277));Check(story.Accepted&&story.State is {Experience:950,Cash:800},"277160EXP no cash");
            story=await Story(c,StarterStoryOp.Accept,Intent(story,278));Check(story.Accepted&&story.State!.StarterTown!.MainTaskNew16B==1&&story.Effects.TakeLast(2).Select(e=>e.SourceId).SequenceEqual(new[]{241,967}),"278241 then967");
            if(gender!="female")
            {
                await WalkNpc(f,c,OrdinaryStorageNpcIdentity.NorthKey);var north=await Open(c,OrdinaryStorageNpcIdentity.NorthKey);
                CheckNorthMenu(north);
                await Reject(f,c,StarterStoryOp.Finish,Intent(north,278),"starter_wrong_npc");
                await Reject(f,c,OrdinaryStorageOp.Open,new EmptyRequest(),"storage_locked");
                await WalkNpc(f,c,OrdinaryStorageNpcIdentity.EastKey);var east=await Open(c,OrdinaryStorageNpcIdentity.EastKey);CheckEastMenu(east);
                await Reject(f,c,StarterStoryOp.Finish,Intent(east,278),"starter_wrong_npc");
                await Reject(f,c,OrdinaryStorageOp.Open,new EmptyRequest(),"storage_locked");
            }
            await WalkNpc(f,c,"storage");story=await Open(c,"storage");CheckSourceMenu(story,actorName);story=await Story(c,StarterStoryOp.Finish,Intent(story,278));
            Check(story.Accepted&&story.State is {Experience:1110,Cash:850,Task3359:16,Task3378:0,Level:1}&&story.State.Tasks.Where(t=>t.TaskId<=278).All(t=>t.Completed),"genuine ordinary278 exact balances and completion");
            Check(story.State!.Tasks.Count==20&&f.Host.Store.State.Gameplay.Actors[character].Skills.Count==0,"no279 orSkill20 grants");
            await Reject(f,c,StarterStoryOp.Finish,Intent(story,278),"starter_task_completed");
            Check(JsonSerializer.Serialize(f.Host.Store.State.AdventurePlayers[character].Inventory,BusinessStore.Json)==inventory,"four real owned rewards preserved");
            if(detailed)
            {
                for(int i=0;i<132;i++)
                {
                    f.Clock.Advance(TimeSpan.FromMilliseconds(100));bool createAgain=story.State!.StarterTown!.Team is null;
                    story=await Story(c,createAgain?StarterStoryOp.TeamCreate:StarterStoryOp.TeamDisband,TeamIntent(story));Check(story.Accepted,"post277 team rotation");
                }
                var t=f.Host.Store.State.AdventurePlayers[character].StarterTown!;
                Check(t.TeamCheckpoint.ThroughRevision>t.Completions[277].PlayerRevision,"checkpoint advances past277 preserving finish snapshot");
                foreach (long differentAction in new[] {t.Acceptances[275],t.Completions[275].PlayerRevision,t.TeacherVisitRevision})
                {
                    var damaged=JsonSerializer.Deserialize<OnlineState>(f.StateJson(),BusinessStore.Json)!;
                    var damagedTown=damaged.AdventurePlayers[character].StarterTown!;
                    var original=damagedTown.Completions[277];
                    string falseTeamId=$"solo:{character}:{damaged.AdventurePlayers[character].CharacterGeneration}:{differentAction}";
                    damagedTown.Completions[277]=original with {TeamId=falseTeamId,TeamAtFinish=original.TeamAtFinish! with {TeamId=falseTeamId,CreatedAtRevision=differentAction}};
                    bool rejected=false;
                    try{BusinessStore.Validate(damaged);}catch(InvalidDataException e){rejected=e.Message=="starter277_team_creation_conflict";}
                    Check(rejected,"post-compaction historical team birth cannot share a known story/teacher revision");
                }
            }
            await HuntAndQuest(f,c,character,gender);
            Check(gender=="female"?f.Host.Store.State.AdventurePlayers[character].OrdinaryStorage is null&&f.Host.Store.State.AdventurePlayers[character].Inventory.StorageSlots is null:f.Host.Store.State.AdventurePlayers[character].OrdinaryStorage is not null&&f.Host.Store.State.AdventurePlayers[character].Inventory.StorageSlots is {Count:24},"genuine legacy279 remains unadopted; enabled new279 adopts atomically");
            File.WriteAllText(Path.Combine(report,gender+"-completed278.json"),JsonSerializer.Serialize(new{gender,state=story.State,town=f.Host.Store.State.AdventurePlayers[character].StarterTown},new JsonSerializerOptions{WriteIndented=true}));clock=f.Clock.GetTimestamp();
        }
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:clock,storage:gender!="female"))
        {
            await f.Host.StartAsync();await using var c=await f.Login(credentials);await TrainingHostFixture.Select(c,character);
            var story=await StoryState(c);Check(story.State is {Experience:358,Cash:900,Task3359:20,Level:10}&&story.State.Tasks.Where(t=>t.TaskId<=282).All(t=>t.Completed),"cold restart after real281 and282 accepted");
            var hunt=await Hunting(c);Check(hunt.Targets.All(t=>t.Hp==0)&&hunt.Targets.Count(t=>t.PickedUp)==5,"cold rabbit deck no regeneration");
            if(fixtureExport is not null){await WalkNpc(f,c,"storage");await VerifyFixtureReady(f,c);}
            clock=f.Clock.GetTimestamp();
        }
        if(fixtureExport is not null){ExportEarnedFixture(gender,save,credentials,character,clock);return;}
        await StorageJourney(gender,save,credentials,character,clock,detailed);
        Console.WriteLine("PASS "+gender+" fresh ordinary261–282 and real earned storage with cold restart");
    }
    private void CheckSourceMenu(StoryReply story,string name)
    {
        var source=Jianxia2.BusinessHost.StarterTown.StarterTownCatalog.Load(Path.Combine(root,"server-business/Online/StarterTown/Resources"));
        foreach(var task in story.Menu!.Tasks.Where(t=>t.TaskId>=274&&t.TaskId<=278))
        {
            var original=source.Definitions[task.TaskId];string Render(string line,string npc)=>line.Replace("NpcName","<color=green>"+npc+"<color>",StringComparison.Ordinal).Replace("PlayerName","<color=green>"+name+"<color>",StringComparison.Ordinal);
            Check(task.AcceptDialogue.SequenceEqual(original.FromKey==story.Menu.NpcKey?original.AcceptDialogue.Select(t=>Render(t,original.FromNpc)):Array.Empty<string>()),"exact source acceptance dialogue");
            Check(task.FinishDialogue.SequenceEqual(original.ToKey==story.Menu.NpcKey?original.FinishDialogue.Select(t=>Render(t,original.ToNpc)):Array.Empty<string>()),"exact source finish dialogue");
        }
        Check(WireJson.Encode(story).Length<=FrameCodec.MaxPayload,"actual UTF8 within65531 frame");
    }
    private async Task SaveFailure(TrainingHostFixture f,TrainingHostWire c,ushort op,Versioned request)
    {await f.Fault(c,true);try{await Reject(f,c,op,request,"starter_save_failed");}finally{await f.Fault(c,false);}}
    private void Tampering(TrainingHostFixture f,uint id)
    {
        var original=f.StateJson();
        void RejectChange(Action<JsonObject> change,string label)
        {
            var node=JsonNode.Parse(original)!.AsObject();change(node["AdventurePlayers"]![id.ToString()]!.AsObject());bool rejected=false;
            try{BusinessStore.Validate(JsonSerializer.Deserialize<OnlineState>(node.ToJsonString(),BusinessStore.Json)!);}catch(Exception e)when(e is InvalidDataException or JsonException or OverflowException){rejected=true;}Check(rejected,"cold rejects "+label);
        }
        RejectChange(p=>p["StarterTown"]!["OmittedActions"]!.AsArray().RemoveAt(1),"missing7002");
        RejectChange(p=>p["StarterTown"]!["Team"]!["LeaderId"]=id+1,"foreign leader");
        RejectChange(p=>p["StarterTown"]!["Team"]!["Members"]![0]!["CharacterId"]=id+1,"foreign member");
        RejectChange(p=>p["StarterTown"]!["TeamEvents"]!.AsArray().RemoveAt(0),"missing lifecycle event");
        RejectChange(p=>p["StarterTown"]!["TeacherVisitRevision"]=0,"finish without teacher");
        RejectChange(p=>p["StarterTown"]!["TeacherGuardPolicyId"]="native-known","false original account status");
        RejectChange(p=>p["StarterTown"]!["Completions"]!["274"]!["CashAfter"]=690,"invented tuition");
        RejectChange(p=>p["Tasks"]!["3016"]=p["Tasks"]!["3016"]!.GetValue<long>()|(1L<<28),"fabricated277 completion");
    }
}
