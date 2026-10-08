using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private async Task FenceTests(TrainingHostFixture f,TrainingHostWire c,ActiveSkillState s,int id)
    {
        var intent=CastIntent(s,id);var reference=intent.RabbitTarget!;
        var forged=JsonNode.Parse(WireJson.Encode(intent))!.AsObject();forged["damage"]=999;forged["hp"]=0;forged["experience"]=999999;forged["gas"]=10;forged["stageSlot"]=3;forged["probabilitySeed"]=0;
        string canonical=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);var denied=await c.Raw(ActiveSkillOp.Cast,forged.ToJsonString());
        Check(!Accepted(denied)&&Code(denied)=="malformed_payload"&&f.StateJson()==canonical&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"client cannot inject HP/damage/EXP/gas/slot/RNG");
        intent=intent with {RequestId=Guid.NewGuid().ToString("N")};
        await Reject(f,c,ActiveSkillOp.Cast,intent with {MovementSession="stale"},"ordinary_combat_cast_movement_fence_stale");
        await Reject(f,c,ActiveSkillOp.Cast,intent with {RequestId=Guid.NewGuid().ToString("N"),PositionRevision=s.PositionRevision-1},"ordinary_combat_cast_movement_fence_stale");
        await Reject(f,c,ActiveSkillOp.Cast,intent with {RequestId=Guid.NewGuid().ToString("N"),CasterGeneration=s.Generation+1},"active_revision_conflict");
        await Reject(f,c,ActiveSkillOp.Cast,intent with {RequestId=Guid.NewGuid().ToString("N"),TargetRevision=intent.TargetRevision+1},"active_target_fence_conflict");
        foreach(var wrong in new[] {reference with {CharacterId=reference.CharacterId+1}, reference with {CharacterGeneration=reference.CharacterGeneration+1},
            reference with {Admission279Revision=reference.Admission279Revision+1},reference with {TargetGeneration=2},reference with {GsMap=101},
            reference with {ClientMap=10026},reference with {Kind="practice"},reference with {PolicyId="untrusted"}})
            await Reject(f,c,ActiveSkillOp.Cast,intent with {RequestId=Guid.NewGuid().ToString("N"),RabbitTarget=wrong},"rabbit_skill_target_reference_stale");
        await Reject(f,c,ActiveSkillOp.Cast,intent with {RequestId=Guid.NewGuid().ToString("N"),TargetGeneration=2},"rabbit_skill_target_reference_stale");
        await Reject(f,c,ActiveSkillOp.Cast,intent with {RequestId=Guid.NewGuid().ToString("N"),RabbitTarget=null},"active_target_fence_conflict");
    }

    private async Task Basic(TrainingHostFixture f,TrainingHostWire c,int id)
    {
        f.Clock.Advance(TimeSpan.FromMilliseconds(700));await Task.Delay(125);var before=await Hunting(c);var old=before.Targets.Single(x=>x.TargetId==id);
        var actor=f.Host.Store.State.Gameplay.Actors[before.CharacterId];long actorBefore=actor.Revision;
        var active=await Combat(c);long experience=f.Host.Store.State.AdventurePlayers[before.CharacterId].Experience;
        var intent=BasicIntent(before,id);var reply=(await c.Call(NoviceHuntingOp.Attack,intent)).Json<NoviceHuntingReply>();
        Check(reply.Accepted&&reply.Saved&&!reply.WasReplay,"genuine basic hit saved:"+reply.Code);
        int expected=Math.Min(10,old.Hp);var hit=reply.State!.Targets.Single(x=>x.TargetId==id);
        Check(hit.Hp==old.Hp-expected&&reply.State.Revision==before.Revision+1&&actor.Revision==actorBefore+1,"basic exact capped canonical HP and +1 player/actor revisions");
        Check((await Combat(c)).Revision==active.Revision,"basic owns no active-skill revision");
        Check(f.Host.Store.State.AdventurePlayers[before.CharacterId].Experience==experience+(hit.Hp==0?2:0),"only actual alive-to-dead basic adds2EXP");
        string state=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);
        var replay=(await c.Call(NoviceHuntingOp.Attack,intent)).Json<NoviceHuntingReply>();
        Check(replay.Accepted&&replay.WasReplay&&f.StateJson()==state&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"basic exact request replay cannot damage/reward twice");
        if(hit.Hp==0)await Reject(f,c,NoviceHuntingOp.Attack,BasicIntent(await Hunting(c),id),"rabbit_dead");
    }
    private bool fullBagChecked;
    private async Task PickupIfPresent(TrainingHostFixture f,TrainingHostWire c,int id)
    {
        var hunt=await Hunting(c);var target=hunt.Targets.Single(x=>x.TargetId==id);if(!target.LootAvailable||target.PickedUp)return;
        if(!fullBagChecked){await RejectFullBagPickup(f,c,hunt,id);hunt=await Hunting(c);await RejectValidCapacityPickup(f,c,hunt,id);hunt=await Hunting(c);fullBagChecked=true;}
        var intent=BasicIntent(hunt,id);var pickup=(await c.Call(NoviceHuntingOp.Pickup,intent)).Json<NoviceHuntingReply>();
        Check(pickup.Accepted&&pickup.Saved&&pickup.State!.Targets.Single(x=>x.TargetId==id).PickedUp,"existing canonical tail pickup");
        string state=f.StateJson();var retry=(await c.Call(NoviceHuntingOp.Pickup,intent)).Json<NoviceHuntingReply>();
        Check(retry.Accepted&&retry.WasReplay&&f.StateJson()==state,"tail replay no duplicate inventory");
        await Reject(f,c,NoviceHuntingOp.Pickup,BasicIntent(await Hunting(c),id),"rabbit_already_picked");
    }
    private async Task RejectFullBagPickup(TrainingHostFixture f,TrainingHostWire c,NoviceHuntingState hunt,int id)
    {
        var player=f.Host.Store.State.AdventurePlayers[hunt.CharacterId];var original=player.Inventory.BagSlots.ToList();
        long owned=player.Inventory.Items.Keys.First();string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);
        var intent=BasicIntent(hunt,id);bool injected=false;
        void Restore(){player.Inventory.BagSlots=original;f.Host.BeforeHandle=null;f.Host.BeforeLifecycleTick=null;}
        // Rejection-only slot fault, using an existing owned ID. No fictitious
        // item is minted or persisted. Restore at the next gate entry before
        // any lifecycle validation, even if the real ticker wins the race.
        f.Host.BeforeHandle=packet=>
        {
            if(packet.Opcode!=NoviceHuntingOp.Pickup||packet.Json<NoviceHuntingAttackRequest>().RequestId!=intent.RequestId)return;
            for(int i=0;i<player.Inventory.BagSlots.Count;i++)if(player.Inventory.BagSlots[i]==0)player.Inventory.BagSlots[i]=owned;
            injected=true;f.Host.BeforeLifecycleTick=Restore;f.Host.BeforeHandle=_=>Restore();
        };
        Packet result;
        try {result=await c.Call(NoviceHuntingOp.Pickup,intent);await c.Call(Op.Ping,new EmptyRequest());}
        finally {Restore();}
        Check(injected&&!Accepted(result)&&Code(result)=="starter_state_invalid","duplicate-slot malformed inventory rejected before capacity: "+Code(result));
        Check(f.StateJson()==before&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"full-bag rejection preserves canonical death/EXP/loot/item ownership");
        BusinessStore.Validate(f.Host.Store.State);scenarios.Add("reversible malformed duplicate-slot inventory rejects starter_state_invalid; not a full-bag capacity proof");
    }
    private async Task RejectValidCapacityPickup(TrainingHostFixture f,TrainingHostWire c,NoviceHuntingState hunt,int id)
    {
        var player=f.Host.Store.State.AdventurePlayers[hunt.CharacterId];var original=player.Inventory;
        string before=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);
        var negative=JsonSerializer.Deserialize<OnlineState>(before,BusinessStore.Json)!;var inventory=negative.AdventurePlayers[hunt.CharacterId].Inventory;
        string source=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("test-only-inert-full-bag-capacity-arrangement-v1"))).ToLowerInvariant();
        for(int cell=0;cell<inventory.BagSlots.Count;cell++)if(inventory.BagSlots[cell]==0)
        {
            long instance=inventory.NextInstanceId++;
            inventory.Items.Add(instance,new Jianxia2.BusinessHost.Adventure.StoredAdventureItem {InstanceId=instance,Generation=1,
                Genre=900000,Detail=900000,Particular=900000,Name="容量探针（仅测试）",Quantity=1,Weight=0,RequiredLevel=1,EquipmentSlot=0,SourceCatalogSha256=source});
            inventory.BagSlots[cell]=instance;
        }
        // This is a dedicated synthetic capacity-only negative arrangement,
        // never claimed to be earned products or original source item metadata.
        // Every instance is distinct, fully located, inert and unequipped. The
        // entire cloned world must pass unchanged production validation first.
        BusinessStore.Validate(negative);Check(inventory.FreeCells==0,"dedicated negative capacity inventory is valid and exactly full64");
        var intent=BasicIntent(hunt,id);bool injected=false;
        void Restore(){player.Inventory=original;f.Host.BeforeHandle=null;f.Host.BeforeLifecycleTick=null;}
        f.Host.BeforeHandle=packet=>
        {
            if(packet.Opcode!=NoviceHuntingOp.Pickup||packet.Json<NoviceHuntingAttackRequest>().RequestId!=intent.RequestId)return;
            player.Inventory=inventory;injected=true;f.Host.BeforeLifecycleTick=Restore;f.Host.BeforeHandle=_=>Restore();
        };
        Packet result;
        try {result=await c.Call(NoviceHuntingOp.Pickup,intent);await c.Call(Op.Ping,new EmptyRequest());}
        finally {Restore();}
        Check(injected&&!Accepted(result)&&Code(result)=="rabbit_inventory_full","valid full64 capacity rejects pickup: "+Code(result));
        Check(f.StateJson()==before&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"valid-capacity rejection keeps actual rabbit death/EXP/loot and inventory unchanged");
        BusinessStore.Validate(f.Host.Store.State);scenarios.Add("validated synthetic inert full64 capacity-only negative inventory: rabbit_inventory_full, no injected state persisted; real tail then picked normally");
    }
    private async Task CancelByMovement(TrainingHostFixture f,TrainingHostWire c,int rabbit)
    {
        var anchor=(await Hunting(c)).Targets.Single(x=>x.TargetId==rabbit).Position;
        // A new valid move intent cancels the owned cast even when its route has
        // zero distance. This is an actual TCP move, never a state teleport.
        await Walk(f,c,anchor,"cancel pending rabbit cast with canonical move");
    }
    private async Task Practice(TrainingHostFixture f,TrainingHostWire c,string label)
    {
        var active=await Combat(c);Check(active.Target is {Hp:>0},"practice remains available "+label);
        await Walk(f,c,active.Target!.Position,"practice "+label);f.Clock.Advance(TimeSpan.FromMilliseconds(2100));await Task.Delay(125);active=await Combat(c);
        long exp=f.Host.Store.State.AdventurePlayers[active.CharacterId].Experience;string rabbit=JsonSerializer.Serialize(f.Host.Store.State.AdventurePlayers[active.CharacterId].NoviceHunting,BusinessStore.Json);
        var cast=(await c.Call(ActiveSkillOp.Cast,CastIntent(active))).Json<ActiveSkillReply>();
        Check(cast.Accepted&&cast.Saved&&cast.State!.Gas==active.Gas-1,"practice root still admitted "+label+":"+cast.Code);
        f.Clock.Advance(TimeSpan.FromMilliseconds(1000));var done=await Until(c,s=>s.PendingCastId=="","practice interleave");
        Check(done.Events.Any(e=>e.CastId==cast.State!.PendingCastId&&e.Kind=="Completed"&&e.RabbitTarget is null),"practice events keep distinct untyped practice identity");
        Check(f.Host.Store.State.AdventurePlayers[active.CharacterId].Experience==exp&&JsonSerializer.Serialize(f.Host.Store.State.AdventurePlayers[active.CharacterId].NoviceHunting,BusinessStore.Json)==rabbit,"practice creates no rabbit HP/death/EXP/loot mutation");
        BusinessStore.Validate(f.Host.Store.State);
    }
    private async Task Reconcile(TrainingHostFixture f,TrainingHostWire c,uint id,int rabbit)
    {
        var active=await Combat(c);var hunt=await Hunting(c);var move=await TrainingHostFixture.State(c);var world=await TrainingHostFixture.World(c);var p=f.Host.Store.State.AdventurePlayers[id];
        Check(active.RabbitTargets.Single(x=>x.EntityId==rabbit).Hp==hunt.Targets.Single(x=>x.TargetId==rabbit).Hp&&hunt.Targets.Single(x=>x.TargetId==rabbit).Hp==p.NoviceHunting!.Rabbits.Single(x=>x.Id==rabbit).Hp,"active/hunting/canonical HP single authority");
        Check(active.PlayerRevision==p.Revision&&active.PositionRevision==p.Revision&&hunt.Revision==p.Revision&&hunt.PositionRevision==p.Revision&&move.PositionRevision==p.Revision&&world.Self.Revision==p.Revision,"active/hunting/movement/world current canonical revision handoff");
        Check(active.MovementSession==hunt.MovementSession&&hunt.MovementSession==move.Session&&!move.Moving,"same actual stopped movement session");
    }
    private void AssertDeathPublication(TrainingHostWire c,int start,uint id,string castId)
    {
        var packets=c.Observed.Skip(start).ToArray();
        int death=Array.FindIndex(packets,p=>p.Opcode==ActiveSkillOp.Changed&&p.Json<ActiveSkillState>().Events.Any(e=>e.CastId==castId&&e.Kind=="Death"));
        Check(death>=0,"saved live death publication observed");
        var value=packets[death].Json<ActiveSkillState>().Events.Single(e=>e.CastId==castId&&e.Kind=="Death");
        int hunting=Array.FindIndex(packets,p=>p.Opcode==NoviceHuntingOp.Changed&&p.Json<NoviceHuntingReply>().State is {} s&&s.CharacterId==id&&s.Revision==value.PlayerRevision);
        Check(hunting>death,"live active death precedes same durable canonical hunting snapshot");
    }
    private async Task GrowthAndCraft(TrainingHostFixture f,TrainingHostWire c,uint id)
    {
        var p=f.Host.Store.State.AdventurePlayers[id];int gas=p.CombatResources!.Gas;
        var growth=(await c.Call(OrdinaryGrowthOp.StateRequest,new EmptyRequest())).Json<OrdinaryGrowthReply>().State!;
        var upgraded=(await c.Call(OrdinaryGrowthOp.Upgrade,new OrdinaryGrowthRequest {Generation=growth.Generation,ExpectedActorRevision=growth.ActorRevision,ExpectedPlayerRevision=growth.PlayerRevision})).Json<OrdinaryGrowthReply>();
        Check(upgraded.Accepted&&upgraded.Saved&&upgraded.State!.Level==2,"genuine ordinary manual growth after live rabbit279");
        f.Clock.Advance(TimeSpan.FromMilliseconds(1100));
        for(int n=0;n<120;n++) {growth=(await c.Call(OrdinaryGrowthOp.StateRequest,new EmptyRequest())).Json<OrdinaryGrowthReply>().State!;if(!growth.PendingTimer)break;await Task.Delay(25);}
        Check(!growth.PendingTimer,"growth source timer completes");
        var craft=(await c.Call(OrdinaryCraftingOp.StateRequest,new EmptyRequest())).Json<OrdinaryCraftingReply>().State!;
        var started=(await c.Call(OrdinaryCraftingOp.Start,new OrdinaryCraftingStartRequest {Generation=craft.Generation,ExpectedActorRevision=craft.ActorRevision,ExpectedPlayerRevision=craft.PlayerRevision,RecipeId=1})).Json<OrdinaryCraftingReply>();
        Check(started.Accepted&&started.Saved,"existing recipe1 life skill route accepts");f.Clock.Advance(TimeSpan.FromMilliseconds(3100));
        for(int n=0;n<160;n++) {craft=(await c.Call(OrdinaryCraftingOp.StateRequest,new EmptyRequest())).Json<OrdinaryCraftingReply>().State!;if(craft.Pending is null)break;await Task.Delay(25);}
        Check(craft.Pending is null&&craft.LastReceipt is {Status:"completed"}&&p.Inventory.Items.Values.Any(x=>x.Name=="窝头"),"actual crafting scheduler item/receipt coexists");
        Check(p.CombatResources.Gas==gas&&f.Host.Store.State.Gameplay.Actors[id].Skills.ContainsKey(1)&&f.Host.Store.State.ActiveSkills[id].Learned.Keys.SequenceEqual(new[]{35}),"life and combat namespaces/resource ownership remain separate");
    }
    private async Task TamperCopies(TrainingHostFixture f,uint id)
    {
        string canonical=f.StateJson();int n=0;
        void RejectCopy(Action<OnlineState> mutation,string label)
        {
            var changed=JsonSerializer.Deserialize<OnlineState>(canonical,BusinessStore.Json)!;mutation(changed);bool rejected=false;
            try { BusinessStore.Validate(changed); } catch(Exception e)when(e is InvalidDataException or JsonException or OverflowException) {rejected=true;}
            Check(rejected,"earned-copy validator rejects "+label);n++;
        }
        RejectCopy(s=>s.AdventurePlayers[id].NoviceHunting!.Combat=null,"v2 without required combat ledger");
        RejectCopy(s=>s.AdventurePlayers[id].NoviceHunting!.Version=1,"v1 cannot contain v2 combat ledger");
        RejectCopy(s=>s.AdventurePlayers[id].NoviceHunting!.Rabbits[0].Hp=1,"canonical HP resurrection");
        RejectCopy(s=>s.AdventurePlayers[id].NoviceHunting!.Rabbits[0].DeathRevision=0,"missing canonical death");
        RejectCopy(s=>s.AdventurePlayers[id].Experience++,"unearned EXP");
        RejectCopy(s=>s.AdventurePlayers[id].NoviceHunting!.Combat!.Receipts.RemoveAt(0),"missing damage receipt");
        RejectCopy(s=>s.AdventurePlayers[id].NoviceHunting!.Combat!.Receipts.Add(s.AdventurePlayers[id].NoviceHunting!.Combat!.Receipts[0]),"duplicate impact receipt");
        RejectCopy(s=>{var c=s.AdventurePlayers[id].NoviceHunting!.Combat!;c.Receipts[0]=c.Receipts[0] with {Target=c.Receipts[0].Target with {CharacterId=id+1}};},"foreign receipt owner");
        RejectCopy(s=>{var c=s.AdventurePlayers[id].NoviceHunting!.Combat!;c.Receipts[0]=c.Receipts[0] with {Target=c.Receipts[0].Target with {GsMap=101}};},"wrong receipt map");
        RejectCopy(s=>{var c=s.AdventurePlayers[id].NoviceHunting!.Combat!;int i=c.Receipts.FindIndex(x=>x.Source is not null);c.Receipts[i]=c.Receipts[i] with {Source=c.Receipts[i].Source! with {Slot=2}};},"noncanonical source slot");
        RejectCopy(s=>{var c=s.AdventurePlayers[id].NoviceHunting!.Combat!;int i=c.Receipts.FindIndex(x=>x.Source is not null);c.Receipts[i]=c.Receipts[i] with {Source=c.Receipts[i].Source! with {DueMs=c.Receipts[i].Source!.DueMs-1}};},"tampered source deadline");
        RejectCopy(s=>s.AdventurePlayers[id].NoviceHunting!.Hits[0]=s.AdventurePlayers[id].NoviceHunting!.Hits[0] with {After=41},"rewritten v1 fixed10 history");
        RejectCopy(s=>s.ActiveSkills[id].Whole!.ProbabilitySeed++,"rerolled canonical probability RNG");
        RejectCopy(s=>s.ActiveSkills[id].Whole!.ByteSeed++,"rerolled canonical child RNG");
        // This is an actual cold store read of an earned copied snapshot. It is
        // explicitly separate from the in-memory validation cases above.
        string dir=Path.Combine(temporary,"cold-tamper");CopySave(f.Save,dir);
        var node=JsonNode.Parse(File.ReadAllText(Path.Combine(dir,"business-world.json")))!;
        node["AdventurePlayers"]![id.ToString()]!["NoviceHunting"]!["Combat"]!["Receipts"]![0]!.AsObject().Remove("Damage");
        File.WriteAllText(Path.Combine(dir,"business-world.json"),node.ToJsonString());bool coldRejected=false;
        try { using var bad=new BusinessStore(dir); } catch(Exception e)when(e is InvalidDataException or JsonException) {coldRejected=true;}
        Check(coldRejected,"actual cold reader rejects missing mandatory live receipt member");
        int sourceIndex=f.Host.Store.State.AdventurePlayers[id].NoviceHunting!.Combat!.Receipts.FindIndex(r=>r.Source is not null);
        var validSource=f.Host.Store.State.AdventurePlayers[id].NoviceHunting!.Combat!.Receipts[sourceIndex].Source!;
        var validCold=JsonSerializer.Deserialize<OnlineState>(canonical,BusinessStore.Json)!;BusinessStore.Validate(validCold);
        Check(validCold.AdventurePlayers[id].NoviceHunting!.Combat!.Receipts[sourceIndex].Source!.ImpactId==$"{validSource.Cast.CastId}:{validSource.Slot}","exact serialized source ImpactId survives strict cold reader");
        var rawMutations=new (string Name,Action<JsonObject> Change)[] {
            ("missing",source=>source.Remove("ImpactId")),
            ("wrong-cast",source=>source["ImpactId"]=$"wrong-cast:{validSource.Slot}"),
            ("wrong-slot",source=>source["ImpactId"]=$"{validSource.Cast.CastId}:2"),
            ("null",source=>source["ImpactId"]=null),
            ("nonstring",source=>source["ImpactId"]=123)
        };
        foreach(var change in rawMutations)
        {
            string target=Path.Combine(temporary,"cold-impact-id-"+change.Name);CopySave(f.Save,target);
            var raw=JsonNode.Parse(canonical)!;var source=raw["AdventurePlayers"]![id.ToString()]!["NoviceHunting"]!["Combat"]!["Receipts"]![sourceIndex]!["Source"]!.AsObject();
            change.Change(source);File.WriteAllText(Path.Combine(target,"business-world.json"),raw.ToJsonString());bool denied=false;
            try {using var invalid=new BusinessStore(target);}
            catch(JsonException error) {denied=error.Message.Contains("live_rabbit_source_impact_id",StringComparison.Ordinal);if(!denied)throw;}
            Check(denied,"actual cold reader rejects serialized source ImpactId "+change.Name+" rather than recomputing it");
        }
        scenarios.Add($"{n} negative earned-copy validation probes, actual cold missing-member rejection and five strict serialized Source.ImpactId cold-file probes");await Task.CompletedTask;
    }
}
