using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Headgear;
using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private bool headgearStoragePendingGateChecked;
    private sealed record StoredLiveRabbitCap(long Loaf,long Bag,long Cap,StarterHeadgearRequest Use,
        OrdinaryStorageRequest Deposit,string Preserved,string Issuance);
    private sealed record WithdrawnLiveRabbitCap(OrdinaryStorageRequest Request,string Inventory,long PlayerRevision,long ActorRevision);

    private static OrdinaryStorageRequest LiveCapStorageIntent(OrdinaryStorageState state,long item,bool deposit)=>new()
    {
        RequestId=Guid.NewGuid().ToString("N"),Session=state.Session,Generation=state.Generation,
        ExpectedActorRevision=state.ActorRevision,ExpectedPlayerRevision=state.PlayerRevision,
        InstanceId=item,ItemGeneration=1,Quantity=1,Deposit=deposit
    };
    private async Task<OrdinaryStorageState> OpenLiveCapStorage(TrainingHostWire c)
    {
        var reply=(await c.Call(OrdinaryStorageOp.Open,new EmptyRequest())).Json<OrdinaryStorageReply>();
        Check(reply.Accepted&&reply.Saved&&!reply.WasReplay&&reply.State is {Capacity:24,Unlocked:true},"live combat owner opens earned279 storage:"+reply.Code);
        Check(reply.State!.Session.Length==32&&reply.State.PolicyId==OrdinaryStoragePolicy.Id,"live combat owner bound storage session and policy");
        return reply.State;
    }
    private static string LiveCapPreserved(TrainingHostFixture f,uint id,bool beforeUse=false)
    {
        var player=JsonSerializer.SerializeToNode(f.Host.Store.State.AdventurePlayers[id],BusinessStore.Json)!.AsObject();
        player.Remove("Revision");
        if(beforeUse)
        {
            player.Remove("HeadgearUse");
            var inventory=player["Inventory"]!.AsObject();inventory.Remove("NextInstanceId");inventory.Remove("Items");inventory.Remove("BagSlots");
        }
        else
        {
            player.Remove("OrdinaryStorage");
            var inventory=player["Inventory"]!.AsObject();inventory.Remove("BagSlots");inventory.Remove("StorageSlots");
        }
        var actor=JsonSerializer.SerializeToNode(f.Host.Store.State.Gameplay.Actors[id],BusinessStore.Json)!.AsObject();actor.Remove("Revision");
        return player.ToJsonString()+actor.ToJsonString()+JsonSerializer.Serialize(f.Host.Store.State.ActiveSkills[id],BusinessStore.Json)+
            JsonSerializer.Serialize(f.Host.Store.State.ActiveSkillWorld,BusinessStore.Json);
    }
    private async Task LiveCapPendingCombatGate(TrainingHostFixture f,TrainingHostWire c,uint id)
    {
        if(headgearStoragePendingGateChecked)return;
        var p=f.Host.Store.State.AdventurePlayers[id];var active=await Combat(c);
        Check(p.NoviceHunting is {Version:2,Combat:not null}&&active.PendingCastId.Length>0,"storage gate runs on actual promoted pending rabbit cast");
        await Reject(f,c,OrdinaryStorageOp.Open,new EmptyRequest(),"craft_combat_active");
        await Reject(f,c,OrdinaryStorageOp.Transfer,new OrdinaryStorageRequest
        {
            RequestId=Guid.NewGuid().ToString("N"),Session=Guid.NewGuid().ToString("N"),Generation=p.CharacterGeneration,
            ExpectedActorRevision=f.Host.Store.State.Gameplay.Actors[id].Revision,ExpectedPlayerRevision=p.Revision,
            InstanceId=p.Inventory.BagSlots.First(item=>item!=0),ItemGeneration=1,Quantity=1,Deposit=true
        },"craft_combat_active");
        Check((await Combat(c)).PendingCastId==active.PendingCastId,"storage rejection neither resolves nor cancels accepted rabbit cast");
        headgearStoragePendingGateChecked=true;
        scenarios.Add("same live rabbit owner: actual pending promoted source cast rejects storage open and transfer with craft_combat_active before279 unlock; negative transfer carries an unissued session; no fabricated positive grant");
    }
    private async Task<StoredLiveRabbitCap> StoreLiveRabbitCap(TrainingHostFixture f,TrainingHostWire c,uint id)
    {
        var p=f.Host.Store.State.AdventurePlayers[id];var actor=f.Host.Store.State.Gameplay.Actors[id];var lesson=await Lesson(c);
        Check(lesson.Enabled&&lesson.Learned.Single()==new CombatLearnedSkill(35,1,1)&&p.NoviceHunting is {Version:2,Combat:not null},"headgear journey uses actual promoted live rabbit owner with enabled GS35 lesson");
        Check(headgearStoragePendingGateChecked&&p.NoviceHunting!.Hits.Count>0&&p.NoviceHunting.Combat!.Receipts.Any(r=>r.Source is not null)&&p.NoviceHunting.Rabbits.All(r=>r.Hp==0),"coexistence includes v1 prefix, actual source damage and ten canonical deaths");
        var craft=p.OrdinaryCrafting!.Receipts.Single(r=>r.Status=="completed");long loaf=craft.ItemInstanceId;
        Check(craft.RecipeId==1&&p.Inventory.BagSlots.Contains(loaf)&&p.Inventory.Items[loaf].Name=="窝头","282 input is exact genuinely completed GrowthAndCraft loaf");
        string sourceCombat=JsonSerializer.Serialize(new{p.NoviceHunting!.Hits,p.NoviceHunting.Rabbits,p.NoviceHunting.Combat},BusinessStore.Json);
        string activeOwner=JsonSerializer.Serialize(f.Host.Store.State.ActiveSkills[id],BusinessStore.Json);
        string resources=JsonSerializer.Serialize(p.CombatResources,BusinessStore.Json);long exp=p.Experience,cash=actor.Economy!.Cash!.Value;
        var story=await Open(c,"storage");story=await Story(c,StarterStoryOp.Accept,Intent(story,280));Check(story.Accepted&&story.Saved,"live owner actual280 accepted");
        await WalkNpc(f,c,"baixiaosheng");story=await Open(c,"baixiaosheng");story=await Story(c,StarterStoryOp.Finish,Intent(story,280));
        Check(story.Accepted&&story.Saved&&p.Experience==exp+500&&actor.Economy!.Cash==cash+50,"live owner actual280 exact500EXP50cash");
        story=await Story(c,StarterStoryOp.Accept,Intent(story,281));Check(story.Accepted&&story.Saved,"live owner actual281 accepted");
        await WalkNpc(f,c,"yesou");story=await Open(c,"yesou");story=await Story(c,StarterStoryOp.Finish,Intent(story,281));
        Check(story.Accepted&&story.Saved&&p.Experience==exp+1000&&actor.Economy!.Cash==cash+50,"live owner actual281 exact500EXP and unopened reward");
        long bag=p.NoviceHunting!.Completions[281].GrantedItem;
        Check(p.HeadgearUse is null&&p.Inventory.BagSlots.Contains(bag)&&p.Inventory.Items[bag] is {Genre:2,Detail:96,Particular:79},"live owner actual281 bag remains sole unopened reward");
        story=await Story(c,StarterStoryOp.Accept,Intent(story,282));Check(story.Accepted&&story.Saved,"live owner actual282 accepted");
        story=await Story(c,StarterStoryOp.Finish,Intent(story,282));
        Check(story.Accepted&&story.Saved&&p.Experience==exp+1500&&actor.Economy!.Cash==cash+50&&story.State!.Task3359==20,"live owner actual282 exact500EXP without extra cash");
        Check(p.NoviceHunting.Completions[282].Consumed.Single().InstanceId==loaf&&!p.Inventory.Items.ContainsKey(loaf)&&
            p.OrdinaryCrafting.Receipts.Single(r=>r.ItemInstanceId==loaf).Status=="completed","282 consumes exact completed receipt-backed loaf once");
        await Reject(f,c,StarterStoryOp.Finish,Intent(story,282),"starter_task_completed");
        Check(JsonSerializer.Serialize(new{p.NoviceHunting!.Hits,p.NoviceHunting.Rabbits,p.NoviceHunting.Combat},BusinessStore.Json)==sourceCombat&&
            JsonSerializer.Serialize(f.Host.Store.State.ActiveSkills[id],BusinessStore.Json)==activeOwner&&JsonSerializer.Serialize(p.CombatResources,BusinessStore.Json)==resources,
            "280–282 preserve exact v1 hits v2 source receipts RNG skill history and gas");
        await WalkNpc(f,c,"storage");story=await StoryState(c);
        var use=new StarterHeadgearRequest{RequestId=Guid.NewGuid().ToString("N"),OperationId=Guid.NewGuid().ToString("N"),
            Session=story.InventoryContext!.Session,ExpectedRevision=p.Revision,ExpectedActorRevision=actor.Revision,InstanceId=bag,ItemGeneration=1};
        string preserved=LiveCapPreserved(f,id,true);long cap=p.Inventory.NextInstanceId,weight=p.Inventory.CurrentWeight;int count=p.Inventory.Items.Count,cell=p.Inventory.BagSlots.IndexOf(bag);
        string otherItems=JsonSerializer.Serialize(p.Inventory.Items.Where(x=>x.Key!=bag).ToArray(),BusinessStore.Json);
        var expectedBag=p.Inventory.BagSlots.Select(x=>x==bag?cap:x).ToArray();
        var used=await Story(c,StarterStoryOp.UseHeadgear,use);
        Check(used.Accepted&&used.Saved&&!used.WasReplay&&p.Revision==use.ExpectedRevision+1&&actor.Revision==use.ExpectedActorRevision+1,"live owner explicit actual281 use commits one revision per authority:"+used.Code);
        Check(LiveCapPreserved(f,id,true)==preserved,"headgear use preserves gas skills source RNG combat receipts economy HP and unrelated earned histories");
        Check(p.HeadgearUse is{} issued&&issued.Consumed.InstanceId==bag&&issued.GrantedInstanceId==cap&&issued.SourceAddItemArguments.SequenceEqual(HeadgearPolicy.SourceVector(2))&&
            HeadgearPolicy.IsCap(p.Inventory.Items[cap],2)&&!p.Inventory.Items.ContainsKey(bag)&&p.Inventory.BagSlots[cell]==cap&&p.Inventory.NextInstanceId==cap+1&&
            p.Inventory.Items.Count==count&&p.Inventory.CurrentWeight==weight+5&&p.Inventory.Equipment.Values.All(x=>x!=cap),"actual281 replaces one bag with exact fixed male cap in same cell, never equips");
        Check(p.Inventory.BagSlots.SequenceEqual(expectedBag)&&JsonSerializer.Serialize(p.Inventory.Items.Where(x=>x.Key!=cap).ToArray(),BusinessStore.Json)==otherItems,"use preserves all other actual inventory slots and instance metadata");
        var storage=await OpenLiveCapStorage(c);Check(storage.Depositable.Count(x=>x.InstanceId==cap)==1,"promoted owner's exact issued cap is storage eligible");
        var stale=LiveCapStorageIntent(storage,cap,true);storage=await OpenLiveCapStorage(c);
        await Reject(f,c,OrdinaryStorageOp.Transfer,stale,"storage_session_stale");
        await Reject(f,c,OrdinaryStorageOp.Transfer,LiveCapStorageIntent(storage,cap,true) with{ExpectedActorRevision=storage.ActorRevision-1},"storage_revision_stale");
        await Reject(f,c,OrdinaryStorageOp.Transfer,LiveCapStorageIntent(storage,cap,true) with{ExpectedPlayerRevision=storage.PlayerRevision-1},"storage_revision_stale");
        preserved=LiveCapPreserved(f,id);string issuance=JsonSerializer.Serialize(p.HeadgearUse,BusinessStore.Json);
        var deposit=LiveCapStorageIntent(storage,cap,true);await TransferLiveCap(f,c,id,deposit);
        Check(LiveCapPreserved(f,id)==preserved&&JsonSerializer.Serialize(p.HeadgearUse,BusinessStore.Json)==issuance,"live cap deposit preserves immutable issuer and full combat/economy history");
        await ReplayLiveCapTransfer(f,c,deposit);
        await ReplayLiveCapUse(f,c,use,cap,true);
        await Reject(f,c,OrdinaryStorageOp.Transfer,deposit with{Deposit=false},"request_id_payload_conflict","storage_request_id_conflict");
        BusinessStore.Validate(f.Host.Store.State);
        return new(loaf,bag,cap,use,deposit,preserved,issuance);
    }
    private async Task TransferLiveCap(TrainingHostFixture f,TrainingHostWire c,uint id,OrdinaryStorageRequest request)
    {
        var p=f.Host.Store.State.AdventurePlayers[id];string preserved=LiveCapPreserved(f,id);long weight=p.Inventory.CurrentWeight;
        int receipts=p.OrdinaryStorage!.Receipts.Count;
        var reply=(await c.Call(OrdinaryStorageOp.Transfer,request)).Json<OrdinaryStorageReply>();
        Check(reply.Accepted&&reply.Saved&&!reply.WasReplay&&reply.State is not null,"promoted live owner exact-cap transfer committed:"+reply.Code);
        Check(reply.State!.PlayerRevision==request.ExpectedPlayerRevision+1&&reply.State.ActorRevision==request.ExpectedActorRevision+1&&
            p.OrdinaryStorage!.Receipts.Count==receipts+1&&p.OrdinaryStorage.Receipts[^1].RequestId==request.RequestId,"cap transfer exactly one pair of revisions and one receipt");
        Check(p.Inventory.BagSlots.Count(x=>x==request.InstanceId)==(request.Deposit?0:1)&&p.Inventory.StorageSlots!.Count(x=>x==request.InstanceId)==(request.Deposit?1:0)&&
            p.Inventory.Equipment.Values.All(x=>x!=request.InstanceId)&&p.Inventory.CurrentWeight==weight+(request.Deposit?-5:5),"sole cap changes canonical location and carried weight only");
        Check(LiveCapPreserved(f,id)==preserved,"cap transfer preserves exact gas skills RNG active events v1/v2 rabbit ledger items provenance economy and all other domains");
        BusinessStore.Validate(f.Host.Store.State);
    }
    private async Task ReplayLiveCapTransfer(TrainingHostFixture f,TrainingHostWire c,OrdinaryStorageRequest request)
    {
        string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);
        var reply=(await c.Call(OrdinaryStorageOp.Transfer,request)).Json<OrdinaryStorageReply>();
        Check(reply.Accepted&&reply.Saved&&reply.WasReplay&&f.StateJson()==before&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"live owner cap transfer replay reauthorizes without any live/durable mutation");
    }
    private async Task ReplayLiveCapUse(TrainingHostFixture f,TrainingHostWire c,StarterHeadgearRequest use,long cap,bool stored)
    {
        string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);
        var reply=await Story(c,StarterStoryOp.UseHeadgear,use with{RequestId=Guid.NewGuid().ToString("N")});
        Check(reply.Accepted&&reply.Saved&&reply.WasReplay&&reply.Effects.Count==0&&f.StateJson()==before&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"live owner earned-bag operation replay cannot recreate cap or bag");
        Check(reply.State!.Items.Count(x=>x.InstanceId==cap)==(stored?0:1),"ordinary bag projection follows exact cap canonical location during use replay");
    }
    private async Task<WithdrawnLiveRabbitCap> WithdrawLiveRabbitCap(TrainingHostFixture f,TrainingHostWire c,uint id,StoredLiveRabbitCap proof)
    {
        var p=f.Host.Store.State.AdventurePlayers[id];
        Check(p.Inventory.StorageSlots!.Count(x=>x==proof.Cap)==1&&!p.Inventory.BagSlots.Contains(proof.Cap)&&LiveCapPreserved(f,id)==proof.Preserved&&
            JsonSerializer.Serialize(p.HeadgearUse,BusinessStore.Json)==proof.Issuance,"cold authenticated live combat owner retains stored exact cap and every protected domain");
        // No storage session survives process restart. A new request must fail;
        // only the exact durable request may reauthorize and mint a fresh view.
        await Reject(f,c,OrdinaryStorageOp.Transfer,proof.Deposit with{RequestId=Guid.NewGuid().ToString("N")},"storage_session_stale");
        await ReplayLiveCapTransfer(f,c,proof.Deposit);await ReplayLiveCapUse(f,c,proof.Use,proof.Cap,true);
        await Reject(f,c,OrdinaryStorageOp.Transfer,proof.Deposit with{Deposit=false},"request_id_payload_conflict","storage_request_id_conflict");
        var storage=await OpenLiveCapStorage(c);var withdraw=LiveCapStorageIntent(storage,proof.Cap,false);
        await TransferLiveCap(f,c,id,withdraw);await ReplayLiveCapTransfer(f,c,withdraw);await ReplayLiveCapUse(f,c,proof.Use,proof.Cap,false);
        Check(LiveCapPreserved(f,id)==proof.Preserved&&JsonSerializer.Serialize(p.HeadgearUse,BusinessStore.Json)==proof.Issuance,"cold withdrawal returns exact cap without any combat/economy/issuer change");
        return new(withdraw,JsonSerializer.Serialize(p.Inventory,BusinessStore.Json),p.Revision,f.Host.Store.State.Gameplay.Actors[id].Revision);
    }
    private async Task ReopenWithdrawnLiveRabbitCap(string save,AuthRequest auth,uint id,long clock,StoredLiveRabbitCap proof,WithdrawnLiveRabbitCap withdrawn)
    {
        await using var f=new TrainingHostFixture(root,maps,save,initialClockTicks:clock);await f.Host.StartAsync();
        await using var c=await f.Login(auth);await TrainingHostFixture.Select(c,id);var p=f.Host.Store.State.AdventurePlayers[id];
        await ReplayLiveCapTransfer(f,c,withdrawn.Request);await ReplayLiveCapUse(f,c,proof.Use,proof.Cap,false);
        Check(p.Revision==withdrawn.PlayerRevision&&f.Host.Store.State.Gameplay.Actors[id].Revision==withdrawn.ActorRevision&&
            JsonSerializer.Serialize(p.Inventory,BusinessStore.Json)==withdrawn.Inventory&&LiveCapPreserved(f,id)==proof.Preserved&&
            JsonSerializer.Serialize(p.HeadgearUse,BusinessStore.Json)==proof.Issuance,"second cold reopen retains exact returned cap revisions full inventory combat ledger and issuer");
        Check(p.NoviceHunting!.Version==2&&p.NoviceHunting.Rabbits.All(x=>x.Hp==0)&&p.Inventory.Equipment.Values.All(x=>x!=proof.Cap),"final live rabbit deck remains dead and cap remains unequipped");
        BusinessStore.Validate(f.Host.Store.State);
        scenarios.Add("same actual promoted male1011 owner completes280–282 with its genuine GrowthAndCraft loaf, consumes actual281 bag to fixed cap, stores exact instance, cold reauthorizes/replays while stored, withdraws and cold replays again; gas/GS35/life skill/RNG/source ledger/economy retained");
        File.WriteAllText(Path.Combine(report,"headgear-storage-live-rabbit-coexistence.json"),JsonSerializer.Serialize(new
        {
            passed=true,ordinaryCombatEnabled=true,sameGenuinelyEarnedOwner=true,appearance=1011,particular=2,
            actual279Completed=true,actual280281282Completed=true,actualCraftedLoaf=proof.Loaf,actual281Bag=proof.Bag,issuedCap=proof.Cap,
            legacyV1Hits=p.NoviceHunting.Hits.Count,sourceImpactReceipts=p.NoviceHunting.Combat!.Receipts.Count(x=>x.Source is not null),
            canonicalDeaths=p.NoviceHunting.Rabbits.Count(x=>x.Hp==0),gas=p.CombatResources!.Gas,
            useDepositWithdraw=true,coldStoredUseAndDepositReplay=true,coldWithdrawReplay=true,staleSessionAndBothRevisionFences=true,
            exactCombatSkillLifeSkillRngSourceLedgerEconomyPreserved=true,issuerAndElevenSourceArgumentsUnchanged=true,
            pendingCombatGate="actual pending promoted rabbit cast before279 unlock rejects storage open/transfer as craft_combat_active; no cap pending-combat scenario claimed",
            injectedPositiveState=false,seedReset=false,equipment=false,femaleLiveCombat=false,originalGsExecuted=false,nativeClientExecuted=false
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
