using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.Headgear;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private sealed record CapProof(long Cap,StarterHeadgearRequest Use,OrdinaryStorageRequest Deposit,string Preserved,string Issuance,string Lesson);
    internal async Task Run()
    {
        if(Directory.Exists(report))throw new InvalidOperationException("fresh_report_required");
        Directory.CreateDirectory(report);Directory.CreateDirectory(temporary);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temporary,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        try
        {
            SourceVectors();var first=await EarnFirst();
            await IntegratedJourney(first,false);Console.WriteLine("PASS merged lesson-before-promotion, earned281 cap and cold storage");
            await IntegratedJourney(first,true);Console.WriteLine("PASS merged cap-in-storage-before-second-lesson and immutable prefix fences");
            await FemaleLessonBoundary();
            File.WriteAllText(Path.Combine(report,"report.json"),JsonSerializer.Serialize(new{passed=true,assertions,movements,movementTicks,committedHits,committedDeaths,scenarios,
                authority="Fresh actual authenticated TCP273+35; unchanged earned save branches; second36 before promotion and after promoted rabbit/279/281/cap deposit. No positive-state injection or RNG reset.",
                female="Separate storage regression required; this suite only proves unchanged male-only lesson rejection.",originalGsExecuted=false,nativeClientExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine("PASS JiayeStorageIntegration "+assertions);
        }
        finally{Directory.Delete(temporary,true);}
    }
    private async Task<Checkpoint> EarnFirst()
    {
        var auth=TrainingHostFixture.Credentials();string save=Path.Combine(temporary,"first");
        await using var f=new TrainingHostFixture(root,maps,save);await f.Host.StartAsync();await using var c=await f.Register(auth);
        var created=await TrainingHostFixture.Create(c,TrainingHostFixture.Intent("仓储迦叶"));Check(created.Accepted,"real supported male1011 creation");
        await TrainingHostFixture.Select(c,created.CharacterId);var story=await OrdinaryChain(f,c,"male");
        story=await Story(c,StarterStoryOp.Accept,Intent(story,273));Check(story.Accepted,"real273 acceptance");
        foreach(int target in new[]{1,2,3}){await Walk(f,c,(await Training(c)).Targets.Single(x=>x.TargetId==target).Position,"genuine273");for(int n=0;n<3;n++)await Hit(f,c,target);}
        await WalkNpc(f,c,"martial-teacher");story=await Open(c,"martial-teacher");story=await Story(c,StarterStoryOp.Finish,Intent(story,273));Check(story.Accepted,"real273 completion");
        var first=(await c.Call(OrdinaryCombatOp.Learn,await OpenLesson(c,null))).Json<OrdinaryCombatReply>();
        Check(first.Accepted&&first.Saved&&first.State!.Learned.Single()==new CombatLearnedSkill(35,1,1),"real35 first lesson");
        BusinessStore.Validate(f.Host.Store.State);return Capture(f,auth,created.CharacterId,"earned-first-checkpoint");
    }
    private async Task Complete279(TrainingHostFixture f,TrainingHostWire c,uint id)
    {
        foreach(int rabbit in Enumerable.Range(1,10))
        {
            await Walk(f,c,(await Hunting(c)).Targets.Single(x=>x.TargetId==rabbit).Position,"actual rabbit "+rabbit);
            while((await Hunting(c)).Targets.Single(x=>x.TargetId==rabbit).Hp>0)await Basic(f,c,rabbit);
            var hunt=await Hunting(c);if(hunt.Targets.Single(x=>x.TargetId==rabbit).LootAvailable)
            {var pickup=(await c.Call(NoviceHuntingOp.Pickup,BasicIntent(hunt,rabbit))).Json<NoviceHuntingReply>();Check(pickup.Accepted&&pickup.Saved,"genuine tail pickup");}
        }
        var p=f.Host.Store.State.AdventurePlayers[id];Check(p.NoviceHunting!.Rabbits.All(x=>x.Hp==0)&&p.Inventory.Items.Values.Count(x=>x.Name=="兔尾")==5,"ten genuine deaths and five actual tail items");
        await WalkNpc(f,c,"storage");var story=await Open(c,"storage");story=await Story(c,StarterStoryOp.Finish,Intent(story,279));
        Check(story.Accepted&&story.Saved&&story.State!.Experience==1430&&story.State.Items.All(x=>x.Name!="兔尾"),"real279 consumes tails and pays once");
        await Reject(f,c,StarterStoryOp.Finish,Intent(story,279),"starter_task_completed");
    }
    private async Task<long> Earn281(TrainingHostFixture f,TrainingHostWire c,uint id)
    {
        var story=await Open(c,"storage");story=await Story(c,StarterStoryOp.Accept,Intent(story,280));Check(story.Accepted,"real280 acceptance");
        await WalkNpc(f,c,"baixiaosheng");story=await Open(c,"baixiaosheng");story=await Story(c,StarterStoryOp.Finish,Intent(story,280));Check(story.Accepted,"real280 completion");
        story=await Story(c,StarterStoryOp.Accept,Intent(story,281));Check(story.Accepted,"real281 acceptance");
        await WalkNpc(f,c,"yesou");story=await Open(c,"yesou");story=await Story(c,StarterStoryOp.Finish,Intent(story,281));Check(story.Accepted&&story.Saved,"real281 completion");
        var p=f.Host.Store.State.AdventurePlayers[id];long bag=p.NoviceHunting!.Completions[281].GrantedItem;
        Check(p.HeadgearUse is null&&p.Inventory.BagSlots.Contains(bag)&&p.Inventory.Items[bag] is{Genre:2,Detail:96,Particular:79},"sole genuinely earned unopened281 bag");
        await WalkNpc(f,c,"storage");return bag;
    }
    private static string Protected(TrainingHostFixture f,uint id)
    {
        var p=JsonSerializer.SerializeToNode(f.Host.Store.State.AdventurePlayers[id],BusinessStore.Json)!.AsObject();p.Remove("Revision");p.Remove("OrdinaryStorage");
        var inventory=p["Inventory"]!.AsObject();inventory.Remove("BagSlots");inventory.Remove("StorageSlots");
        var a=JsonSerializer.SerializeToNode(f.Host.Store.State.Gameplay.Actors[id],BusinessStore.Json)!.AsObject();a.Remove("Revision");
        return p.ToJsonString()+a.ToJsonString()+JsonSerializer.Serialize(f.Host.Store.State.ActiveSkills[id],BusinessStore.Json)+JsonSerializer.Serialize(f.Host.Store.State.ActiveSkillWorld,BusinessStore.Json);
    }
    private static OrdinaryStorageRequest StorageQ(OrdinaryStorageState s,long id,bool deposit)=>new(){RequestId=Guid.NewGuid().ToString("N"),Session=s.Session,Generation=s.Generation,
        ExpectedPlayerRevision=s.PlayerRevision,ExpectedActorRevision=s.ActorRevision,InstanceId=id,ItemGeneration=1,Quantity=1,Deposit=deposit};
    private async Task<OrdinaryStorageState> Box(TrainingHostWire c)
    {var r=(await c.Call(OrdinaryStorageOp.Open,new EmptyRequest())).Json<OrdinaryStorageReply>();Check(r.Accepted&&r.Saved&&r.State is{Capacity:24,Unlocked:true},"real storage contact opens:"+r.Code);return r.State!;}
    private async Task<OrdinaryStorageState> TransferCap(TrainingHostFixture f,TrainingHostWire c,uint id,OrdinaryStorageRequest q)
    {
        string preserved=Protected(f,id);var p=f.Host.Store.State.AdventurePlayers[id];long weight=p.Inventory.CurrentWeight;int receipts=p.OrdinaryStorage!.Receipts.Count;
        var movement=await TrainingHostFixture.State(c);int observed=c.Observed.Count;
        var reply=(await c.Call(OrdinaryStorageOp.Transfer,q)).Json<OrdinaryStorageReply>();Check(reply.Accepted&&reply.Saved&&!reply.WasReplay,"cap transfer accepted:"+reply.Code);
        Check(reply.State!.PlayerRevision==q.ExpectedPlayerRevision+1&&reply.State.ActorRevision==q.ExpectedActorRevision+1&&p.OrdinaryStorage.Receipts.Count==receipts+1,"one receipt and one player/actor revision each");
        Check(p.Inventory.BagSlots.Count(x=>x==q.InstanceId)==(q.Deposit?0:1)&&p.Inventory.StorageSlots!.Count(x=>x==q.InstanceId)==(q.Deposit?1:0)&&p.Inventory.CurrentWeight==weight+(q.Deposit?-5:5),"exact cap canonical location and carried weight");
        Check(Protected(f,id)==preserved,"transfer preserves gas HP target RNG old35/new36 receipts immutable lesson issuer and all other item/economy history");
        var after=await TrainingHostFixture.State(c);var active=await Combat(c);var world=await TrainingHostFixture.World(c);
        Check(after.Session==movement.Session&&after.PositionRevision==p.Revision&&active.MovementSession==after.Session&&active.PositionRevision==p.Revision&&world.Self.Revision==p.Revision&&!after.Moving,"storage-to-skill/world handoff shares unchanged movement session and canonical player revision");
        var packets=c.Observed.Skip(observed).ToArray();int ri=Array.FindIndex(packets,x=>x.Opcode==OrdinaryStorageOp.Reply&&x.Json<OrdinaryStorageReply>().RequestId==q.RequestId);
        int wi=Array.FindIndex(packets,x=>x.Opcode==AdventureOp.World&&x.Json<AdventureWorldState>().Self.Revision==p.Revision);
        Check(ri>=0&&wi>ri,"storage reply precedes committed world handoff");BusinessStore.Validate(f.Host.Store.State);return reply.State;
    }
    private async Task ReplayCap(TrainingHostFixture f,TrainingHostWire c,OrdinaryStorageRequest q)
    {string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);var r=(await c.Call(OrdinaryStorageOp.Transfer,q)).Json<OrdinaryStorageReply>();Check(r.Accepted&&r.Saved&&r.WasReplay&&f.StateJson()==before&&disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"exact transfer replay preserves live and durable bytes");}
    private async Task ReplayUse(TrainingHostFixture f,TrainingHostWire c,StarterHeadgearRequest q)
    {string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);var r=await Story(c,StarterStoryOp.UseHeadgear,q with{RequestId=Guid.NewGuid().ToString("N")});Check(r.Accepted&&r.Saved&&r.WasReplay&&r.Effects.Count==0&&f.StateJson()==before&&disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"earned281 use replay while stored cannot reissue cap or refill resources");}
    private void ForkNegatives(TrainingHostFixture f,uint id)
    {
        var original=f.Host.Store.State;var second=original.ActiveSkills[id].SecondLesson!;
        Check(second.PrefixPlayer.HeadgearUse is not null&&second.PrefixPlayer.OrdinaryStorage!.Receipts.Count==1,"captured prefix genuinely owns cap and pre-lesson deposit");
        var fork=SecondCombatLessonPolicy.Copy(original);var snapshot=fork.ActiveSkills[id].SecondLesson!;
        snapshot.PrefixPlayer.OrdinaryStorage!.Receipts[0]=snapshot.PrefixPlayer.OrdinaryStorage.Receipts[0] with{RequestId=Guid.NewGuid().ToString("N")};
        snapshot.PrefixPlayerSha256=SecondCombatLessonPolicy.Hash(snapshot.PrefixPlayer);
        ActiveSkillService.ValidateSecondLessonLegacy(fork,id,snapshot.PrefixPlayer,snapshot.PrefixActor,snapshot.PrefixOwner);
        bool rejected=false;try{SecondCombatLessonPolicy.Validate(fork,id,fork.ActiveSkills[id]);}catch(InvalidDataException e){rejected=e.Message=="second_lesson_storage_receipt_prefix";if(!rejected)throw;}
        Check(rejected,"independently valid rehashed cap-storage prefix fork rejected reciprocally");
        foreach(string kind in new[]{"issuer","gas","rng","target","duplicate-location","unreceipted-cap"})
        {
            var bad=SecondCombatLessonPolicy.Copy(original);var p=bad.AdventurePlayers[id];long cap=p.HeadgearUse!.GrantedInstanceId;
            if(kind=="issuer")p.HeadgearUse.OperationId=Guid.NewGuid().ToString("N");
            if(kind=="gas")p.CombatResources!.Gas++;
            if(kind=="rng")bad.ActiveSkills[id].Whole!.ProbabilitySeed++;
            if(kind=="target")bad.ActiveSkills[id].Target.Hp++;
            if(kind=="duplicate-location")p.Inventory.BagSlots[p.Inventory.BagSlots.IndexOf(0)]=cap;
            if(kind=="unreceipted-cap")p.OrdinaryStorage!.Receipts.Clear();
            rejected=false;try{BusinessStore.Validate(bad);}catch(InvalidDataException){rejected=true;}Check(rejected,"merged saved-state rejects "+kind);
        }
    }
    private async Task IntegratedJourney(Checkpoint first,bool late)
    {
        string label=late?"late-boxed-prefix":"early-before-promotion",save=Path.Combine(temporary,label);CopySave(first.Save,save);long ticks;CapProof proof;
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:first.Ticks))
        {
            await f.Host.StartAsync();await using var c=await f.Login(first.Auth);await TrainingHostFixture.Select(c,first.Id);
            Check((await Lesson(c)).Learned.Single()==new CombatLearnedSkill(35,1,1),"old genuine35 save opens unchanged in merged host");
            if(!late)await LearnSecond(f,c,first.Id);await Through279(f,c);
            await Walk(f,c,(await Hunting(c)).Targets.Single(x=>x.TargetId==10).Position,"v1 rabbit prefix");await Basic(f,c,10);
            await CastAndResolve(f,c,35,1);
            if(!late)await CastAndResolve(f,c,36,2);
            else{await WalkNpc(f,c,"martial-teacher");ExportClientCheckpoint(Capture(f,first.Auth,first.Id,"native-lesson-input"));}
            var p=f.Host.Store.State.AdventurePlayers[first.Id];Check(p.NoviceHunting is{Version:2,Combat:not null},"real source cast promoted original rabbit history");
            await Complete279(f,c,first.Id);long bag=await Earn281(f,c,first.Id);
            if(!late)await ExportMergedStorageFixture(f,c,first.Auth,first.Id,"male");
            var story=await StoryState(c);var use=new StarterHeadgearRequest{RequestId=Guid.NewGuid().ToString("N"),OperationId=Guid.NewGuid().ToString("N"),Session=story.InventoryContext!.Session,
                ExpectedRevision=p.Revision,ExpectedActorRevision=f.Host.Store.State.Gameplay.Actors[first.Id].Revision,InstanceId=bag,ItemGeneration=1};
            string active=SecondCombatLessonPolicy.Hash(f.Host.Store.State.ActiveSkills[first.Id]),resources=SecondCombatLessonPolicy.Hash(p.CombatResources);
            var used=await Story(c,StarterStoryOp.UseHeadgear,use);Check(used.Accepted&&used.Saved,"genuine281 use yields fixed cap:"+used.Code);long cap=p.HeadgearUse!.GrantedInstanceId;
            Check(HeadgearPolicy.IsCap(p.Inventory.Items[cap],2)&&p.HeadgearUse.SourceAddItemArguments.SequenceEqual(HeadgearPolicy.SourceVector(2))&&p.Inventory.Equipment.Values.All(x=>x!=cap),"exact male cap11 source arguments and unequipped state");
            Check(SecondCombatLessonPolicy.Hash(f.Host.Store.State.ActiveSkills[first.Id])==active&&SecondCombatLessonPolicy.Hash(p.CombatResources)==resources,"cap issuance preserves both skill history and gas");
            var box=await Box(c);var deposit=StorageQ(box,cap,true);
            await f.Fault(c,true);try{await Reject(f,c,OrdinaryStorageOp.Transfer,deposit,"storage_save_failed");}finally{await f.Fault(c,false);}
            await TransferCap(f,c,first.Id,deposit);await ReplayCap(f,c,deposit);
            if(late)
            {
                var beforeLessonStorage=StorageQ(await Box(c),cap,false);
                await LearnSecond(f,c,first.Id);string capture=SecondCombatLessonPolicy.Hash(f.Host.Store.State.ActiveSkills[first.Id].SecondLesson);
                await CastAndResolve(f,c,36,null);await WalkNpc(f,c,"storage");
                Check(SecondCombatLessonPolicy.Hash(f.Host.Store.State.ActiveSkills[first.Id].SecondLesson)==capture,"36 cast and later navigation preserve exact boxed-cap lesson prefix");
                await Reject(f,c,OrdinaryStorageOp.Transfer,beforeLessonStorage,"storage_session_stale");
                var currentBox=await Box(c);
                await Reject(f,c,OrdinaryStorageOp.Transfer,StorageQ(currentBox,cap,false) with{ExpectedPlayerRevision=beforeLessonStorage.ExpectedPlayerRevision},"storage_revision_stale");
                await Reject(f,c,OrdinaryStorageOp.Transfer,StorageQ(currentBox,cap,false) with{ExpectedActorRevision=beforeLessonStorage.ExpectedActorRevision},"storage_revision_stale");
                box=await Box(c);await TransferCap(f,c,first.Id,StorageQ(box,cap,false));box=await Box(c);deposit=StorageQ(box,cap,true);await TransferCap(f,c,first.Id,deposit);ForkNegatives(f,first.Id);
            }
            else
            {Check(f.Host.Store.State.AdventurePlayers[first.Id].NoviceHunting!.Combat!.PrefixOwner.SecondLesson is not null,"promotion retains actual earlier second lesson");}
            string retainedLesson=SecondCombatLessonPolicy.Hash(f.Host.Store.State.ActiveSkills[first.Id].SecondLesson);
            await CastAndResolve(f,c,late?35:36,null);await WalkNpc(f,c,"storage");
            Check(p.Inventory.StorageSlots!.Contains(cap)&&SecondCombatLessonPolicy.Hash(f.Host.Store.State.ActiveSkills[first.Id].SecondLesson)==retainedLesson,"real post-storage skill action consumes fresh handoff and retains boxed cap plus immutable lesson");
            box=await Box(c);var stale=StorageQ(box,cap,false);box=await Box(c);await Reject(f,c,OrdinaryStorageOp.Transfer,stale,"storage_session_stale");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageQ(box,cap,false) with{ExpectedPlayerRevision=box.PlayerRevision-1},"storage_revision_stale");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageQ(box,cap,false) with{ExpectedActorRevision=box.ActorRevision-1},"storage_revision_stale");
            await ReplayUse(f,c,use);BusinessStore.Validate(f.Host.Store.State);
            proof=new(cap,use,deposit,Protected(f,first.Id),SecondCombatLessonPolicy.Hash(p.HeadgearUse),SecondCombatLessonPolicy.Hash(f.Host.Store.State.ActiveSkills[first.Id].SecondLesson));ticks=f.Clock.GetTimestamp();
        }
        OrdinaryStorageRequest withdrawal;
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:ticks))
        {
            await f.Host.StartAsync();await using var c=await f.Login(first.Auth);await TrainingHostFixture.Select(c,first.Id);
            Check(Protected(f,first.Id)==proof.Preserved,"cold stored cap retains exact gas RNG skills receipts target and lesson capture");
            await Reject(f,c,OrdinaryStorageOp.Transfer,proof.Deposit with{RequestId=Guid.NewGuid().ToString("N")},"storage_session_stale");await ReplayCap(f,c,proof.Deposit);await ReplayUse(f,c,proof.Use);
            await Reject(f,c,OrdinaryStorageOp.Transfer,proof.Deposit with{Deposit=false},"request_id_payload_conflict","storage_request_id_conflict");
            withdrawal=StorageQ(await Box(c),proof.Cap,false);await f.Fault(c,true);try{await Reject(f,c,OrdinaryStorageOp.Transfer,withdrawal,"storage_save_failed");}finally{await f.Fault(c,false);}
            await TransferCap(f,c,first.Id,withdrawal);await ReplayCap(f,c,withdrawal);await ReplayUse(f,c,proof.Use);
            Check(Protected(f,first.Id)==proof.Preserved,"cold withdrawal preserves complete immutable cross-domain graph");BusinessStore.Validate(f.Host.Store.State);ticks=f.Clock.GetTimestamp();
        }
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:ticks))
        {
            await f.Host.StartAsync();await using var c=await f.Login(first.Auth);await TrainingHostFixture.Select(c,first.Id);await ReplayCap(f,c,withdrawal);await ReplayUse(f,c,proof.Use);
            var p=f.Host.Store.State.AdventurePlayers[first.Id];var owner=f.Host.Store.State.ActiveSkills[first.Id];
            Check(Protected(f,first.Id)==proof.Preserved&&SecondCombatLessonPolicy.Hash(p.HeadgearUse)==proof.Issuance&&SecondCombatLessonPolicy.Hash(owner.SecondLesson)==proof.Lesson&&p.Inventory.BagSlots.Contains(proof.Cap)&&!p.Inventory.StorageSlots!.Contains(proof.Cap),"second cold replay preserves exact returned cap and all old35/new36 domains");
            File.WriteAllText(Path.Combine(report,label+".json"),JsonSerializer.Serialize(new{passed=true,actual273=true,actual279=true,actual281=true,secondLessonBeforePromotion=!late,capStoredBeforeSecondLesson=late,
                maleAppearance1011=true,sourceCapArgumentsUnchanged=true,storageFaultBothDirections=true,staleSessionAndBothRevisionsRejected=true,coldDepositAndWithdrawalReplay=true,
                protectedDomainSha256=Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(proof.Preserved))).ToLowerInvariant(),
                immutableSecondLessonSha256=proof.Lesson,gas=p.CombatResources!.Gas,rootSkills=owner.Whole!.Casts.Select(x=>x.Intent.SkillId).Distinct().Order().ToArray(),
                canonicalRabbitDeaths=p.NoviceHunting!.Rabbits.Count(x=>x.Hp==0),sourceReceipts=p.NoviceHunting.Combat!.Receipts.Count,storageReceipts=p.OrdinaryStorage!.Receipts.Count,
                injection=false,seedReset=false,equipment=false,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
        }
        scenarios.Add(label+": genuine273/35 +36, actual promoted rabbits/279/281 cap, immutable storage and combat history, exact replay/fault/cold/session/revision fences");
    }
    private async Task FemaleLessonBoundary()
    {
        await using var f=new TrainingHostFixture(root,maps,Path.Combine(temporary,"female-boundary"));await f.Host.StartAsync();await using var c=await f.Register(TrainingHostFixture.Credentials());
        var created=await TrainingHostFixture.Create(c,TrainingHostFixture.Intent("仓储女侠") with{Gender="female",AppearanceId=AdventureInitialPolicy.FemaleAppearanceId,PolicyId=AdventureInitialPolicy.FemaleId,PolicyVersion=AdventureInitialPolicy.FemaleVersion});
        Check(created.Accepted,"real female creation");await TrainingHostFixture.Select(c,created.CharacterId);var s=await Lesson(c);
        foreach(int? skill in new int?[]{null,36})await Reject(f,c,OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest{LessonSkillId=skill,Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision},"ordinary_combat_male1_only");
        Check(!f.Host.Store.State.ActiveSkills.ContainsKey(created.CharacterId),"female storage scope never receives unsupported35/36 ownership");
        scenarios.Add("female actual creation preserves male-only first and second lesson refusal; storage remains independently tested");
    }
}
