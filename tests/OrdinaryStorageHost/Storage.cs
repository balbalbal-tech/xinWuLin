using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private int storageTransfers, coldStorageReplays;
    private static OrdinaryStorageRequest StorageIntent(OrdinaryStorageState s,long item,bool deposit)=>new()
    {
        RequestId=Guid.NewGuid().ToString("N"),Session=s.Session,Generation=s.Generation,
        ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,InstanceId=item,ItemGeneration=1,Quantity=1,Deposit=deposit
    };
    private async Task<OrdinaryStorageState> StorageOpen(TrainingHostWire c)
    {
        var reply=(await c.Call(OrdinaryStorageOp.Open,new EmptyRequest())).Json<OrdinaryStorageReply>();
        Check(reply.Accepted&&reply.Saved&&!reply.WasReplay&&reply.State is {Capacity:24,Unlocked:true},"actual storage keeper open:"+reply.Code);
        Check(reply.State!.Session.Length==32&&reply.State.PolicyId==OrdinaryStoragePolicy.Id,"bound storage policy and opaque session");return reply.State;
    }
    private static string Preserved(TrainingHostFixture f,uint id)
    {
        var player=JsonSerializer.SerializeToNode(f.Host.Store.State.AdventurePlayers[id],BusinessStore.Json)!.AsObject();
        player.Remove("Revision");player.Remove("OrdinaryStorage");
        var inventory=player["Inventory"]!.AsObject();inventory.Remove("BagSlots");inventory.Remove("StorageSlots");
        var actor=JsonSerializer.SerializeToNode(f.Host.Store.State.Gameplay.Actors[id],BusinessStore.Json)!.AsObject();actor.Remove("Revision");
        return player.ToJsonString()+actor.ToJsonString();
    }
    private async Task<OrdinaryStorageState> Transfer(TrainingHostFixture f,TrainingHostWire c,OrdinaryStorageRequest q)
    {
        f.Clock.Advance(TimeSpan.FromMilliseconds(100));
        uint id=(await TrainingHostFixture.State(c)).CharacterId;var p=f.Host.Store.State.AdventurePlayers[id];
        string before=Preserved(f,id);long weight=p.Inventory.CurrentWeight;int itemWeight=p.Inventory.Items[q.InstanceId].Weight;
        int receipts=p.OrdinaryStorage?.Receipts.Count??0;var reply=(await c.Call(OrdinaryStorageOp.Transfer,q)).Json<OrdinaryStorageReply>();
        Check(reply.Accepted&&reply.Saved&&!reply.WasReplay&&reply.Code==""&&reply.State is not null,"real storage transfer durable:"+reply.Code);
        var state=reply.State!;p=f.Host.Store.State.AdventurePlayers[id];
        Check(state.PlayerRevision==q.ExpectedPlayerRevision+1&&state.ActorRevision==q.ExpectedActorRevision+1,"storage increments each canonical revision once");
        Check(Preserved(f,id)==before,"storage preserves all real item identities metadata provenance, HP, cash, EXP, level, team, story, growth and crafting history");
        Check(p.Inventory.Items.ContainsKey(q.InstanceId)&&p.Inventory.Items[q.InstanceId].Quantity==1&&
            p.Inventory.BagSlots.Count(x=>x==q.InstanceId)==(q.Deposit?0:1)&&p.Inventory.StorageSlots!.Count(x=>x==q.InstanceId)==(q.Deposit?1:0),"item has exactly one canonical bag or box location");
        Check(p.Inventory.CurrentWeight==weight+(q.Deposit?-itemWeight:itemWeight),"stored item contributes no carrying weight");
        Check(p.OrdinaryStorage!.Receipts.Count==receipts+1&&p.OrdinaryStorage.Receipts[^1].RequestId==q.RequestId,"one retained transfer receipt");
        Check(state.Stored.Concat(state.Depositable).All(i=>p.Inventory.Items.TryGetValue(i.InstanceId,out var item)&&i.Genre==item.Genre&&i.Detail==item.Detail&&i.Particular==item.Particular&&i.Quantity==item.Quantity&&i.SourceCatalogSha256==item.SourceCatalogSha256),"wire storage metadata projects exact owned source identity");
        Check(state.BagItems.Count==p.Inventory.BagSlots.Count(x=>x!=0)&&state.BagItems.All(i=>i.Slot>=0&&i.Slot<p.Inventory.BagSlots.Count&&p.Inventory.BagSlots[i.Slot]==i.InstanceId&&p.Inventory.Items[i.InstanceId].Quantity==i.Quantity)&&state.Depositable.All(i=>i.Quantity==1&&state.BagItems.Any(b=>b.InstanceId==i.InstanceId)),"wire full bag projection preserves all actual stacks and deposit subset");
        BusinessStore.Validate(f.Host.Store.State);Interlocked.Increment(ref storageTransfers);return state;
    }
    private async Task<long> CraftActualLoaf(TrainingHostFixture f,TrainingHostWire c,uint id,bool testPending=false)
    {
        var p=f.Host.Store.State.AdventurePlayers[id];long cash=f.Host.Store.State.Gameplay.Actors[id].Economy!.Cash!.Value,experience=p.Experience;
        var state=(await c.Call(OrdinaryCraftingOp.StateRequest,new EmptyRequest())).Json<OrdinaryCraftingReply>().State!;
        var request=new OrdinaryCraftingStartRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=state.Generation,ExpectedActorRevision=state.ActorRevision,ExpectedPlayerRevision=state.PlayerRevision,RecipeId=1};
        var reply=(await c.Call(OrdinaryCraftingOp.Start,request)).Json<OrdinaryCraftingReply>();
        Check(reply.Accepted&&reply.Saved&&reply.State!.Pending is not null,"real second-or-later recipe1 start:"+reply.Code);
        if(testPending)await Reject(f,c,OrdinaryStorageOp.Open,new EmptyRequest(),"storage_craft_pending");
        f.Clock.Advance(TimeSpan.FromMilliseconds(3100));
        for(int wait=0;wait<120;wait++){await Task.Delay(25);state=(await c.Call(OrdinaryCraftingOp.StateRequest,new EmptyRequest())).Json<OrdinaryCraftingReply>().State!;if(state.Pending is null)break;}
        Check(state.Pending is null&&state.LastReceipt is {Status:"completed"},"scheduler owns actual loaf completion");
        long item=state.LastReceipt!.ItemInstanceId;p=f.Host.Store.State.AdventurePlayers[id];
        Check(p.Inventory.BagSlots.Contains(item)&&p.Inventory.Items[item].Name=="窝头"&&p.OrdinaryCrafting!.Receipts.Single(r=>r.ItemInstanceId==item).Status=="completed","new loaf has actual distinct completed receipt");
        Check(p.Experience==experience&&f.Host.Store.State.Gameplay.Actors[id].Economy!.Cash==cash,"crafting does not fabricate EXP/copper");return item;
    }
    private async Task StorageJourney(string gender,string save,AuthRequest credentials,uint id,long clock,bool detailed)
    {
        OrdinaryStorageRequest deposit=null!,withdraw=null!;long loaf;string canonicalItems="",originalEvidence="";long finalRevision=0;
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:clock))
        {
            await f.Host.StartAsync();await using var c=await f.Login(credentials);await TrainingHostFixture.Select(c,id);
            Check(f.Host.Store.State.AdventurePlayers[id].NoviceHunting!.Completions.Keys.Order().SequenceEqual(new[]{279,280,281,282}),"storage input has genuine completed279 and282 receipt chains");
            await Reject(f,c,OrdinaryStorageOp.Open,new EmptyRequest(),"storage_keeper_out_of_range");
            await NorthWorldContract(f,c,gender,true);
            loaf=await CraftActualLoaf(f,c,id);await WalkNpc(f,c,OrdinaryStorageNpcIdentity.NorthKey);
            var north=await Open(c,OrdinaryStorageNpcIdentity.NorthKey);
            CheckNorthMenu(north);
            var state=await StorageOpen(c);
            var crossing=StorageIntent(state,loaf,true);
            await WalkNpc(f,c,OrdinaryStorageNpcIdentity.WestKey);
            await Reject(f,c,OrdinaryStorageOp.Transfer,crossing,"storage_session_stale");
            var westState=await StorageOpen(c);Check(westState.Stored.Count==state.Stored.Count,"north and west share the same24-slot contents");
            var westIntent=StorageIntent(westState,loaf,true);
            await WalkNpc(f,c,OrdinaryStorageNpcIdentity.EastKey);
            CheckEastMenu(await Open(c,OrdinaryStorageNpcIdentity.EastKey));
            await Reject(f,c,OrdinaryStorageOp.Transfer,westIntent,"storage_session_stale");
            state=await StorageOpen(c);
            var p=f.Host.Store.State.AdventurePlayers[id];Check(state.Stored.Count==0&&state.Depositable.Any(x=>x.InstanceId==loaf),"earned-only inventory begins with empty box and eligible real crafted loaf");
            bool legacy=p.OrdinaryStorage is null;Check(legacy==(gender=="female"),"female reaches storage through genuinely disabled legacy279; male through atomic new279");
            if(legacy)Check(p.Inventory.StorageSlots is null,"read-only open does not rewrite legacy storage entitlement");
            Check(state.Depositable.All(x=>!p.Inventory.Equipment.Values.Contains(x.InstanceId)),"equipped source weapon excluded from deposit menu");
            foreach(int quantity in new[]{0,2,int.MaxValue})await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,loaf,true) with{Quantity=quantity},"storage_request_invalid");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,loaf,true) with{Generation=state.Generation+1},"storage_request_invalid");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,loaf,true) with{ItemGeneration=2},"storage_request_invalid");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,loaf,true) with{Session="foreign-session"},"storage_session_stale");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,loaf,true) with{ExpectedPlayerRevision=state.PlayerRevision-1},"storage_revision_stale");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,loaf,true) with{ExpectedActorRevision=state.ActorRevision-1},"storage_revision_stale");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,p.Inventory.Equipment.Values.Single(),true),"storage_item_not_in_bag");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,long.MaxValue,true),"storage_item_unsupported");
            foreach(long stacked in p.Inventory.BagSlots.Where(x=>x!=0&&p.Inventory.Items[x].Quantity>1))await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,stacked,true),"storage_item_unsupported");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,loaf,false),"storage_item_not_in_box");
            await RejectUnknownStorageFields(f,c,OrdinaryStorageOp.Open,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")});
            await RejectUnknownStorageFields(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,loaf,true));
            var stale=StorageIntent(state,loaf,true);state=await StorageOpen(c);await Reject(f,c,OrdinaryStorageOp.Transfer,stale,"storage_session_stale");
            if(detailed)await StorageOwnerBoundaries(f,c,credentials,id,state,loaf);
            await WalkNpc(f,c,OrdinaryStorageNpcIdentity.EastKey);
            state=await StorageOpen(c);
            foreach(long reward in state.Depositable.Where(x=>x.InstanceId!=loaf).Select(x=>x.InstanceId).ToArray())
            {
                state=await Transfer(f,c,StorageIntent(state,reward,true));
                if(legacy){Check(p.OrdinaryStorage is not null&&p.Inventory.StorageSlots is {Count:24},"first real transfer adopts genuine legacy279 without repeating rewards or tail consumption");legacy=false;}
                state=await Transfer(f,c,StorageIntent(state,reward,false));
            }
            deposit=StorageIntent(state,loaf,true);
            await f.Fault(c,true);try{await Reject(f,c,OrdinaryStorageOp.Transfer,deposit,"storage_save_failed");}finally{await f.Fault(c,false);}
            state=await Transfer(f,c,deposit);Check(state.Stored.Single().InstanceId==loaf,"same failed intent succeeds once after BeforeReplace repaired");
            foreach(var keeper in new[]{OrdinaryStorageNpcIdentity.NorthKey,OrdinaryStorageNpcIdentity.WestKey,OrdinaryStorageNpcIdentity.EastKey})
            {
                var previous=StorageIntent(state,loaf,false);await WalkNpc(f,c,keeper);
                await Reject(f,c,OrdinaryStorageOp.Transfer,previous,"storage_session_stale");
                state=await StorageOpen(c);
                Check(state.Stored.Count(i=>i.InstanceId==loaf)==1&&state.Depositable.All(i=>i.InstanceId!=loaf),"east deposited exact singleton shared by keeper:"+keeper);
            }
            string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);
            var replay=(await c.Call(OrdinaryStorageOp.Transfer,deposit)).Json<OrdinaryStorageReply>();
            Check(replay.Accepted&&replay.WasReplay&&f.StateJson()==before&&disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"identical wire deposit replay leaves live and durable bytes unchanged");
            Check(replay.State is {} replayState&&replayState.Session==state.Session&&replayState.PlayerRevision==state.PlayerRevision,"durable replay retains the current east session and position-bound revision");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,loaf,false) with{Session=deposit.Session},"storage_session_stale");
            await WalkNpc(f,c,"restaurant");
            await Reject(f,c,OrdinaryStorageOp.Transfer,deposit,"storage_keeper_out_of_range");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,loaf,false),"storage_keeper_out_of_range");
            await WalkNpc(f,c,OrdinaryStorageNpcIdentity.EastKey);state=await StorageOpen(c);
            await Reject(f,c,OrdinaryStorageOp.Transfer,deposit with{Deposit=false},"request_id_payload_conflict","storage_request_id_conflict");
            await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,loaf,true),"storage_item_not_in_bag");
            canonicalItems=JsonSerializer.Serialize(f.Host.Store.State.AdventurePlayers[id].Inventory.Items,BusinessStore.Json);
            originalEvidence=Preserved(f,id);finalRevision=state.PlayerRevision;clock=f.Clock.GetTimestamp();
            File.WriteAllText(Path.Combine(report,gender+"-storage-deposited.json"),JsonSerializer.Serialize(new{gender,player=f.Host.Store.State.AdventurePlayers[id],policy=OrdinaryStoragePolicy.Id,earnedAdditionalLoaf=loaf},BusinessStore.Json));
        }
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:clock))
        {
            await f.Host.StartAsync();await using var c=await f.Login(credentials);await TrainingHostFixture.Select(c,id);
            var p=f.Host.Store.State.AdventurePlayers[id];Check(p.Revision==finalRevision&&p.Inventory.StorageSlots!.Contains(loaf)&&JsonSerializer.Serialize(p.Inventory.Items,BusinessStore.Json)==canonicalItems&&Preserved(f,id)==originalEvidence,"cold reload preserves sole canonical item dictionary and earned source histories");
            string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);
            var replay=(await c.Call(OrdinaryStorageOp.Transfer,deposit)).Json<OrdinaryStorageReply>();
            Check(replay.Accepted&&replay.WasReplay&&f.StateJson()==before&&disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"cold durable deposit replay without obsolete live session has no effect");Interlocked.Increment(ref coldStorageReplays);
            await Reject(f,c,OrdinaryStorageOp.Transfer,deposit with{Deposit=false},"request_id_payload_conflict","storage_request_id_conflict");
            // Reconnect before the changed payload to exercise persisted receipts rather than the wire cache.
            await using(var other=await f.Login(credentials))
            {
                await TrainingHostFixture.Select(other,id);
                await Reject(f,other,OrdinaryStorageOp.Transfer,deposit with{Deposit=false},"storage_request_id_conflict");
            }
            await TrainingHostFixture.Select(c,id);var state=await StorageOpen(c);withdraw=StorageIntent(state,loaf,false);
            await f.Fault(c,true);try{await Reject(f,c,OrdinaryStorageOp.Transfer,withdraw,"storage_save_failed");}finally{await f.Fault(c,false);}
            state=await Transfer(f,c,withdraw);Check(state.Stored.Count==0&&state.Depositable.Any(x=>x.InstanceId==loaf),"cold real withdrawal returns exact loaf to bag");
            if(detailed)await StorageCapacity(f,c,id,loaf);
            clock=f.Clock.GetTimestamp();finalRevision=p.Revision;
        }
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:clock))
        {
            await f.Host.StartAsync();await using var c=await f.Login(credentials);await TrainingHostFixture.Select(c,id);
            string before=f.StateJson();var replay=(await c.Call(OrdinaryStorageOp.Transfer,withdraw)).Json<OrdinaryStorageReply>();
            Check(replay.Accepted&&replay.WasReplay&&f.StateJson()==before&&f.Host.Store.State.AdventurePlayers[id].Revision==finalRevision,"cold withdrawal replay remains exactly once across later transfers");Interlocked.Increment(ref coldStorageReplays);
            var state=await StorageOpen(c);BusinessStore.Validate(f.Host.Store.State);
            File.WriteAllText(Path.Combine(report,gender+"-storage-cold-final.json"),JsonSerializer.Serialize(new{gender,player=f.Host.Store.State.AdventurePlayers[id],stored=state.Stored,bag=state.Depositable,policy=state.PolicyId},BusinessStore.Json));
        }
        Console.WriteLine("PASS "+gender+" ordinary storage actual crafted/reward provenance, rollback, transfer and two cold replays");
    }
    private async Task RejectUnknownStorageFields(TrainingHostFixture f,TrainingHostWire c,ushort opcode,Versioned request)
    {
        foreach(string field in new[]{"characterId","account","cash","position","itemDefinition"})
        {
            request=request with{RequestId=Guid.NewGuid().ToString("N")};
            var payload=JsonNode.Parse(WireJson.Encode((object)request))!.AsObject();payload[field]=999;
            string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);var packet=await c.Raw(opcode,payload.ToJsonString());
            Check(!Accepted(packet)&&Code(packet)=="malformed_payload"&&f.StateJson()==before&&disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"storage rejects unknown client authority field:"+field);
        }
    }
    private async Task StorageOwnerBoundaries(TrainingHostFixture f,TrainingHostWire c,AuthRequest credentials,uint id,OrdinaryStorageState state,long loaf)
    {
        var request=StorageIntent(state,loaf,true);
        AdventureCreateResult second;
        await using(var creator=await f.Login(credentials))second=await TrainingHostFixture.Create(creator,TrainingHostFixture.Intent("仓库隔离"));
        Check(second.Accepted,"second actual owned character creation:"+second.Code);
        await TrainingHostFixture.Select(c,second.CharacterId);await WalkNpc(f,c,"storage");
        await Reject(f,c,OrdinaryStorageOp.Transfer,request,"storage_locked");
        await TrainingHostFixture.Select(c,id);await Reject(f,c,OrdinaryStorageOp.Transfer,request with{RequestId=Guid.NewGuid().ToString("N")},"storage_session_stale");
        await using(var foreign=await f.Register(TrainingHostFixture.Credentials()))
        {
            await Reject(f,foreign,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id},"character_not_owned");
            await Reject(f,foreign,OrdinaryStorageOp.Transfer,request,"character_required","storage_owner_required");
        }
        state=await StorageOpen(c);request=StorageIntent(state,loaf,true);
        await using(var replacement=await f.Login(credentials))
        {
            await TrainingHostFixture.Select(replacement,id);await Reject(f,c,OrdinaryStorageOp.Transfer,request,"character_required","storage_owner_required");
            await Reject(f,replacement,OrdinaryStorageOp.Transfer,request,"storage_session_stale");
        }
        await TrainingHostFixture.Select(c,id);state=await StorageOpen(c);request=StorageIntent(state,loaf,true);
        await WalkNpc(f,c,"yesou");await Reject(f,c,OrdinaryStorageOp.Transfer,request,"storage_keeper_out_of_range");
        await WalkNpc(f,c,"storage");await Reject(f,c,OrdinaryStorageOp.Transfer,request with{RequestId=Guid.NewGuid().ToString("N")},"storage_session_stale");
    }
    private async Task StorageCapacity(TrainingHostFixture f,TrainingHostWire c,uint id,long originalLoaf)
    {
        // Positive capacity arrangement is 24 actual recipe1 scheduler completions,
        // never a fabricated item template, imported completed quest, or balance grant.
        var loaves=new List<long>{originalLoaf};for(int i=1;i<24;i++)loaves.Add(await CraftActualLoaf(f,c,id,testPending:i==1));
        var state=await StorageOpen(c);foreach(long item in loaves)state=await Transfer(f,c,StorageIntent(state,item,true));
        Check(state.Stored.Count==24&&state.Stored.Select(x=>x.InstanceId).Distinct().Count()==24,"all24 storage slots backed by distinct actual craft receipts");
        long sourceReward=state.Depositable.First().InstanceId;
        await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,sourceReward,true),"storage_full");
        var p=f.Host.Store.State.AdventurePlayers[id];var bag=p.Inventory.BagSlots.ToList();
        // Negative-only full-bag fault: existing owned item ID fills otherwise empty
        // slots temporarily. This intentionally invalid state can never be committed.
        // Current stamina cap cannot positively produce64 bag items. Restore every slot.
        await MutateNegative(f,c,()=>{for(int i=0;i<p.Inventory.BagSlots.Count;i++)if(p.Inventory.BagSlots[i]==0)p.Inventory.BagSlots[i]=sourceReward;});
        try{await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,originalLoaf,false),"storage_bag_full");}
        finally{await MutateNegative(f,c,()=>p.Inventory.BagSlots=bag);}
        BusinessStore.Validate(f.Host.Store.State);
        state=await Transfer(f,c,StorageIntent(state,originalLoaf,false));
        state=await Transfer(f,c,StorageIntent(state,sourceReward,true));
        state=await Transfer(f,c,StorageIntent(state,sourceReward,false));
        state=await Transfer(f,c,StorageIntent(state,originalLoaf,true));
        await StorageTampering(f,id);
        // Begin with24 genuinely occupied slots and attempt244 withdraw/deposit
        // cycles. Deposit must stop early enough to reserve every later withdrawal.
        int blockedAttempt=0;
        for(int attempt=1;attempt<=244;attempt++)
        {
            f.Clock.Advance(TimeSpan.FromMilliseconds(100));
            state=await Transfer(f,c,StorageIntent(state,originalLoaf,false));
            if(p.OrdinaryStorage!.Receipts.Count+state.Stored.Count+2>512)
            {
                await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,originalLoaf,true),"storage_history_capacity");
                blockedAttempt=attempt;break;
            }
            state=await Transfer(f,c,StorageIntent(state,originalLoaf,true));
        }
        Check(blockedAttempt is >0 and <244&&state.Stored.Count==23,"24occupied plus244-cycle stress rejects deposit early with all23 outstanding withdrawals reserved");
        foreach(long stored in p.Inventory.StorageSlots!.Where(x=>x!=0).ToArray())
        {
            f.Clock.Advance(TimeSpan.FromMilliseconds(100));
            if(state.Stored.Count==1)
            {
                Check(p.OrdinaryStorage!.Receipts.Count==511,"last item reaches511receipts with one withdrawal reserved");
                await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,sourceReward,true),"storage_history_capacity");
            }
            state=await Transfer(f,c,StorageIntent(state,stored,false));
        }
        Check(state.Stored.Count==0&&loaves.All(item=>p.Inventory.BagSlots.Contains(item)),"all24 genuine stored items drained with no512receipt lockout");
        await Reject(f,c,OrdinaryStorageOp.Transfer,StorageIntent(state,originalLoaf,true),"storage_history_capacity");
        Check(p.OrdinaryStorage!.Receipts.Count==512,"no eviction or513th receipt");
        File.WriteAllText(Path.Combine(report,"storage-capacity-boundary.json"),JsonSerializer.Serialize(new{passed=true,initiallyOccupied=24,attemptedCycleLimit=244,rejectedDepositAttempt=blockedAttempt,finalReceiptCount=512,finallyStored=state.Stored.Count,all24Returned=true,positiveArrangement="actual distinct completed crafting receipts",fullBagArrangement="reversible rejection-only slot fault"},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS full24 genuine craft-backed box, negative-only full bag, and actual512 receipt bound");
    }
    private Task StorageTampering(TrainingHostFixture f,uint id)
    {
        string original=f.StateJson();
        void Damaged(Action<StoredAdventurePlayer> change,string label)
        {
            var damaged=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;change(damaged.AdventurePlayers[id]);
            bool rejected=false;try{BusinessStore.Validate(damaged);}catch(InvalidDataException){rejected=true;}
            Check(rejected,"cold storage tamper controlled rejection:"+label);
        }
        Damaged(p=>p.Inventory.StorageSlots!.RemoveAt(23),"23-slot schema");
        Damaged(p=>p.OrdinaryStorage=null,"missing entitlement");
        Damaged(p=>p.OrdinaryStorage!.Completion279Revision++,"invented279unlock");
        Damaged(p=>p.OrdinaryStorage!.Receipts.Clear(),"unreceipted stored ownership");
        Damaged(p=>p.Inventory.BagSlots[p.Inventory.BagSlots.IndexOf(0)]=p.Inventory.StorageSlots!.First(x=>x!=0),"duplicated item location");
        Damaged(p=>p.Inventory.Items[p.Inventory.StorageSlots!.First(x=>x!=0)].Quantity=2,"unsupported stack mutation");
        Damaged(p=>p.Inventory.Items[p.Inventory.StorageSlots!.First(x=>x!=0)].SourceCatalogSha256="forged-source","item provenance mutation");
        Damaged(p=>p.OrdinaryStorage!.Receipts.Add(p.OrdinaryStorage.Receipts[0]),"duplicate receipt");
        Damaged(p=>p.OrdinaryStorage!.Receipts[0]=p.OrdinaryStorage.Receipts[0] with{Deposit=false},"withdrawal before deposit");
        Damaged(p=>p.OrdinaryStorage!.Receipts[0]=p.OrdinaryStorage.Receipts[0] with{StorageSlot=24},"receipt outside capacity");
        Damaged(p=>p.OrdinaryStorage!.Receipts[1]=p.OrdinaryStorage.Receipts[1] with{ExpectedActorRevision=p.OrdinaryStorage.Receipts[0].ExpectedActorRevision},"nonmonotonic actor revision");
        Damaged(p=>p.OrdinaryStorage!.Receipts[0]=p.OrdinaryStorage.Receipts[0] with{InstanceId=p.NoviceHunting!.Completions[282].Consumed.Single().InstanceId},"consumed282loaf transferred after its consumption");
        Damaged(p=>p.OrdinaryStorage!.Receipts[0]=p.OrdinaryStorage.Receipts[0] with{InstanceId=p.OrdinaryCrafting!.Receipts.Last().ItemInstanceId},"newer actual loaf transferred before its birth");
        Damaged(p=>p.Revision=AdventureInitialPolicy.MaximumRevision-p.Inventory.StorageSlots!.Count(x=>x!=0)+1,"insufficient canonical revision reserve for outstanding withdrawals");
        return Task.CompletedTask;
    }
}
