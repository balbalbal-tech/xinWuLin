using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

internal sealed partial class StarterTrainingSuite
{
    private async Task FailedAttackSave(TrainingHostFixture fixture, TrainingHostWire client, StarterTrainingAttackRequest command)
    {
        string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
        await fixture.Fault(client, true);
        try
        {
            var failed = (await client.Call(StarterTrainingOp.Attack, command)).Json<StarterTrainingReply>();
            Check(!failed.Accepted && !failed.Saved && failed.Code == "starter_save_failed", "real partial/death write failure rejects transaction");
            Check(fixture.StateJson() == before && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), "failed attack rolls back HP credit trigger cooldown revision and durable ledger");
        }
        finally { await fixture.Fault(client, false); }
    }
    private async Task FailedStorySave(TrainingHostFixture fixture, TrainingHostWire client, ushort opcode, StarterStoryTaskRequest command)
    {
        string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
        await fixture.Fault(client, true);
        try
        {
            var failed = await Story(client, opcode, command);
            Check(!failed.Accepted && !failed.Saved && failed.Code == "starter_save_failed", "real story write failure rejects transaction");
            Check(fixture.StateJson() == before && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), "failed acceptance/turn-in rolls back tasks trigger ownership rewards and receipt");
        }
        finally { await fixture.Fault(client, false); }
    }
    private async Task AuthorityBeforeDamage(TrainingHostFixture fixture, TrainingHostWire client, uint character)
    {
        var state = await Training(client); var intent = AttackIntent(state, 1) with { RequestId = "" };
        await Reject(fixture, client, StarterTrainingOp.Attack, intent with { TargetId = 99 }, "starter_training_target_stale");
        await Reject(fixture, client, StarterTrainingOp.Attack, intent with { TargetGeneration = 2 }, "starter_training_target_stale");
        await Reject(fixture, client, StarterTrainingOp.Attack, intent with { ExpectedRevision = state.Revision - 1 }, "starter_revision_stale");
        await Reject(fixture, client, StarterTrainingOp.Attack, intent with { Session = new string('0', 64) }, "starter_training_session_stale");
        foreach (string field in new[] { "hp", "damage", "killCount", "deathCredited", "characterId", "map", "cash", "experience", "triggerCompleted" })
        {
            string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
            var raw = JsonSerializer.SerializeToNode(intent with { RequestId = Guid.NewGuid().ToString("N") }, WireJson.Options)!.AsObject();
            raw[field] = 1;
            var result = await client.Raw(StarterTrainingOp.Attack, raw.ToJsonString());
            Check(!Accepted(result) && Code(result) == "malformed_payload", "client authority injection rejected:" + field);
            Check(before == fixture.StateJson() && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), "injected authority leaves state unchanged");
        }
        await using (var outsider = await fixture.Register(TrainingHostFixture.Credentials()))
        {
            Check(Code(await outsider.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = character })) == "character_not_owned", "cross-account owner selection denied");
            var created = await TrainingHostFixture.Create(outsider, TrainingHostFixture.Intent("其他木桩客")); Check(created.Accepted, "other ordinary character created");
            await TrainingHostFixture.Select(outsider, created.CharacterId);
            await Reject(fixture, outsider, StarterTrainingOp.Attack, intent with { RequestId = Guid.NewGuid().ToString("N") },
                "starter_training_session_stale", "starter_training_quest_required");
            var other = await Training(outsider);
            Check(other.CharacterId == created.CharacterId && other.KillCount == 0 && !other.Adopted, "foreign actor never obtains target owner progress");
        }
        // Deliberately invalid canonical contexts for rejection only, restored
        // before any accepted action. They never initialize the playable path.
        var player = fixture.Host.Store.State.AdventurePlayers[character]; var actor = fixture.Host.Store.State.Gameplay.Actors[character];
        var originalPosition = player.Position; int originalMap = actor.Map;
        await MutateNegative(fixture, client, () => { player.Position = originalPosition with { Map = 101 }; actor.Map = 101; });
        try
        {
            await Reject(fixture, client, StarterTrainingOp.Attack, intent with { RequestId = Guid.NewGuid().ToString("N") },
                "starter_training_contact_required", "starter_training_session_stale", "starter_profile_not_admitted", "starter_actor_unavailable", "starter_owner_required", "starter_movement_session_required");
        }
        finally { await MutateNegative(fixture, client, () => { player.Position = originalPosition; actor.Map = originalMap; }); }
        int originalGeneration = actor.Generation;
        state = await Training(client); intent = AttackIntent(state, 1) with { RequestId = "" };
        await MutateNegative(fixture, client, () => actor.Generation = originalGeneration + 1);
        try { await Reject(fixture, client, StarterTrainingOp.Attack, intent, "starter_owner_required"); }
        finally { await MutateNegative(fixture, client, () => actor.Generation = originalGeneration); }
        int originalHp = player.Hp;
        await MutateNegative(fixture, client, () => player.Hp = 0);
        try
        {
            string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
            var reply = (await client.Call(StarterTrainingOp.StateRequest, new EmptyRequest())).Json<StarterTrainingReply>();
            Check(!reply.Accepted && reply.State is null && reply.Code.Length != 0, "dead actor read emits explicit rejection rather than accepted-null state");
            Check(before == fixture.StateJson() && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), "dead actor read is nonmutating");
        }
        finally { await MutateNegative(fixture, client, () => player.Hp = originalHp); }
        await WalkNpc(fixture, client, "yesou"); state = await Training(client);
        await Reject(fixture, client, StarterTrainingOp.Attack, AttackIntent(state, 1), "starter_training_contact_required");
        await Reject(fixture, client, Op.Move, new MoveRequest { Target = state.Targets.Single(t => t.TargetId == 1).Position }, "operation_unavailable_in_business_profile");
        var movement = await TrainingHostFixture.State(client);
        var started = (await client.Call(AdventureMovementOp.Move, TrainingHostFixture.Move(movement, state.Targets.Single(t => t.TargetId == 1).Position))).Json<AdventureMovementReply>();
        Check(started.Accepted && started.State!.Moving, "production movement starts while quest active");
        await Reject(fixture, client, StarterTrainingOp.Attack, AttackIntent(state, 1), "starter_movement_active");
        var stopped = (await client.Call(AdventureMovementOp.Stop, TrainingHostFixture.Stop(started.State!))).Json<AdventureMovementReply>();
        Check(stopped.Accepted && !stopped.State!.Moving, "authoritative stop retains player position");
        await Reject(fixture, client, StarterTrainingOp.Attack, AttackIntent(state, 1), "starter_training_session_stale");
        state = await Training(client); var expiring = AttackIntent(state, 1);
        fixture.Clock.Advance(TimeSpan.FromSeconds(61));
        await Reject(fixture, client, StarterTrainingOp.Attack, expiring, "starter_training_session_stale", "starter_training_session_expired");
    }
    private async Task NegativeReserve(TrainingHostFixture fixture, TrainingHostWire client, uint character, bool finishing)
    {
        var player = fixture.Host.Store.State.AdventurePlayers[character];
        var original = player.Inventory;
        var full = JsonSerializer.Deserialize<StoredAdventureInventory>(JsonSerializer.SerializeToUtf8Bytes(original, BusinessStore.Json), BusinessStore.Json)!;
        while (full.FreeCells > 2)
        {
            long id = full.NextInstanceId++;
            full.Items.Add(id, new StoredAdventureItem { InstanceId = id, Generation = 1, Genre = 9, Detail = 1, Particular = 1,
                Name = "NEW negative capacity probe", Quantity = 1, Weight = 0, RequiredLevel = 1, EquipmentSlot = 0, SourceCatalogSha256 = new string('a', 64) });
            full.BagSlots[full.BagSlots.IndexOf(0)] = id;
        }
        await MutateNegative(fixture, client, () => player.Inventory = full);
        try
        {
            var story = await Open(client, "martial-teacher");
            await Reject(fixture, client, finishing ? StarterStoryOp.Finish : StarterStoryOp.Accept, Intent(story, 273), "starter_inventory_reserve");
        }
        finally { await MutateNegative(fixture, client, () => player.Inventory = original); }
    }
    private async Task CashOverflow(TrainingHostFixture fixture, TrainingHostWire client, uint character)
    {
        var actor = fixture.Host.Store.State.Gameplay.Actors[character]; long? original = actor.Economy!.Cash;
        await MutateNegative(fixture, client, () => actor.Economy.Cash = long.MaxValue - 499);
        try
        {
            var story = await Open(client, "martial-teacher");
            await Reject(fixture, client, StarterStoryOp.Finish, Intent(story, 273), "starter_cash_overflow");
        }
        finally { await MutateNegative(fixture, client, () => actor.Economy.Cash = original); }
    }
    private async Task ExpiredAndReplacedOwner(TrainingHostFixture fixture, TrainingHostWire first, AuthRequest auth, uint character)
    {
        var original = await Training(first); var intent = AttackIntent(original, 1);
        await using var replacement = await fixture.Login(auth); await TrainingHostFixture.Select(replacement, character);
        await Reject(fixture, first, StarterTrainingOp.Attack, intent, "character_required", "starter_owner_required");
        await Reject(fixture, replacement, StarterTrainingOp.Attack, intent, "starter_training_session_stale", "starter_training_quest_required");
        await replacement.Call(Op.Ping, new EmptyRequest()); int observed = replacement.Observed.Count;
        fixture.Clock.Advance(TimeSpan.FromHours(2));
        await Reject(fixture, replacement, StarterTrainingOp.StateRequest, new EmptyRequest(), "session_expired_or_revoked");
        Check(!replacement.Observed.Skip(observed).Any(p => p.Opcode is StarterTrainingOp.Changed or StarterStoryOp.Changed), "expired authentication receives no new private training/story push");
        await using var restored = await fixture.Login(auth); await TrainingHostFixture.Select(restored, character);
        var reauthed = await Training(restored);
        Check(reauthed.QuestCompleted && reauthed.KillCount == 3, "reauthentication recovers actual terminal ownership");
    }
    private async Task ReplayDuringMovement(TrainingHostFixture fixture, TrainingHostWire client, StarterTrainingAttackRequest successful)
    {
        var training = await Training(client); var movement = await TrainingHostFixture.State(client);
        var moving = (await client.Call(AdventureMovementOp.Move, TrainingHostFixture.Move(movement, training.Targets.Single(t => t.TargetId == 2).Position))).Json<AdventureMovementReply>();
        Check(moving.Accepted && moving.State!.Moving, "real movement invalidates stopped attack context");
        string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
        var replay = (await client.Call(StarterTrainingOp.Attack, successful)).Json<StarterTrainingReply>();
        Check(!replay.Accepted && replay.Code.Length != 0, "cached success while moving is explicitly rejected rather than accepted-null");
        Check(before == fixture.StateJson() && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), "moving replay cannot damage or credit another death");
        var stopped = (await client.Call(AdventureMovementOp.Stop, TrainingHostFixture.Stop(moving.State!))).Json<AdventureMovementReply>();
        Check(stopped.Accepted && !stopped.State!.Moving, "stop recovers ordinary movement authority after stale replay");
    }
    private void PersistenceTampering(TrainingHostFixture fixture, uint character, bool deaths)
    {
        void Invalid(Action<OnlineState> alter, string label)
        {
            var proposal = JsonSerializer.Deserialize<OnlineState>(fixture.StateJson(), BusinessStore.Json)!;
            alter(proposal); bool rejected = false;
            try { BusinessStore.Validate(proposal); }
            catch (Exception error) when (error is InvalidDataException or JsonException or OverflowException) { rejected = true; }
            Check(rejected, "cold state rejects unsupported claim:" + label);
        }
        Invalid(s => s.AdventurePlayers[character].StarterTraining!.TriggerTemplateId = 1807, "wrong source trigger template");
        Invalid(s => s.AdventurePlayers[character].StarterTraining!.TriggerCustomId = 6732, "wrong source custom trigger ordinal");
        Invalid(s => s.AdventurePlayers[character].StarterTraining!.Targets[0].OwnerId = character + 1000, "foreign target owner");
        Invalid(s => s.AdventurePlayers[character].StarterTraining!.Targets[0].Name = "新手木桩", "abbreviated dialogue name cannot replace exact objective");
        Invalid(s => s.AdventurePlayers[character].StarterTraining!.Targets[0].Hp = 25, "unproved client HP");
        Invalid(s => s.AdventurePlayers[character].StarterTraining!.KillCount = deaths ? 2 : 3, "count cannot invent or erase deaths");
        Invalid(s => s.AdventurePlayers[character].Tasks[2988] = deaths ? 0 : 1, "completion flag cannot disagree with actual deaths");
        if (deaths)
        {
            Invalid(s => s.AdventurePlayers[character].StarterTraining!.Deaths.Add(s.AdventurePlayers[character].StarterTraining!.Deaths[0]), "repeated death cannot add credit");
            Invalid(s => s.AdventurePlayers[character].StarterTraining!.Hits.RemoveAt(0), "death requires entire actual damage history");
        }
    }
}
