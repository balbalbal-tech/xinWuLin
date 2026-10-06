using System.Globalization;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal sealed class GrowthWarrantEvidence(BusinessServer server, string save)
{
    internal readonly List<string> Effects = [];
    internal bool DurableArrivalBeforeFight;
    internal void Observe(Jianxia2.BusinessScripts.WantedHostCall call)
    {
        if (call.Name is "NewWorld" or "SetFightState") Effects.Add(call.Name);
        if (call.Name != "SetFightState") return;
        var disk = JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(save, "business-world.json")), BusinessStore.Json)!;
        var selected = disk.WantedLifecycles[1].Selection!; var actor = disk.Gameplay.Actors[1];
        DurableArrivalBeforeFight = actor.Level == 87 && actor.Potential == 48 && actor.Map == selected.Map &&
            actor.X == selected.RawWorldX + 3 && actor.Y == selected.RawWorldY + 3 && actor.Travel!.FightState == 0 &&
            disk.WantedMapEntries.ContainsKey(1) && disk.WantedCombat!.Entities.Count == 0 &&
            disk.WantedWarrants[1].Receipt is { NewWorldApplied: true, FightApplied: false } &&
            server.Store.State.PlayerGrowth[1].Receipt is { Phase: "Completed", CallbackCompleted: true };
    }
    internal bool Verified => DurableArrivalBeforeFight && Effects.SequenceEqual(new[] { "NewWorld", "SetFightState" });
    internal static void RequireTerminal(OnlineState state, bool requireTravelReceipt = false)
    {
        var actor = state.Gameplay.Actors[1]; var selected = state.WantedLifecycles[1].Selection!;
        if (actor.Level != 87 || actor.Potential != 48) throw new InvalidOperationException("fixture_growth_warrant_actor_arithmetic");
        if (actor.Map != selected.Map || actor.X != selected.RawWorldX + 3 || actor.Y != selected.RawWorldY + 3)
            throw new InvalidOperationException("fixture_growth_warrant_persisted_destination");
        if (actor.Travel?.FightState != 1 || state.WantedMapEntries.Count != 0)
            throw new InvalidOperationException("fixture_growth_warrant_arrival_or_fight_state");
        if (state.WantedWarrants[1].Receipt is not { Phase: "Finished", ScriptSucceeded: true } receipt)
            throw new InvalidOperationException("fixture_growth_warrant_receipt_not_finished");
        bool travel = receipt.AcceptedOpcode == WantedWarrantOp.Choose && receipt.NewWorldApplied && receipt.FightApplied;
        // The production Return action invokes the original Close entry. That
        // intentionally replaces the latest receipt without undoing movement.
        bool close = receipt.AcceptedOpcode == WantedWarrantOp.Close && !receipt.NewWorldApplied && !receipt.FightApplied && receipt.ItemIndex == 0;
        if (!(travel || close) || requireTravelReceipt && !travel)
            throw new InvalidOperationException("fixture_growth_warrant_terminal_operation");
    }

}

internal sealed partial class GrowthSuite
{
    private async Task WarrantTravel(GrowthFixture fixture, BusinessServer server, TcpFixture client)
    {
        var evidence = new GrowthWarrantEvidence(server, fixture.SavePath); server.WantedWarrant!.ObserveHostForTest = evidence.Observe;
        var state = (await client.Call(WantedWarrantOp.StateRequest, new WantedWarrantStateRequest())).Json<WantedWarrantReply>();
        Check(state.Saved && state.State!.CanUse && state.Actor is { Level: 87, GsMap: 100, FightState: 0 }, "grown_actor_can_use_real_source_created_warrant");
        var item = state.Lifecycle!.InventoryItems.Single(i => i is { Genre: 2, Detail: 0, Particular: 338, Quantity: 1 });
        int index = int.Parse(item.Key, NumberStyles.None, CultureInfo.InvariantCulture);
        Check(state.State!.HeldItemIndexes.Contains(index), "source_inventory_instance_binds_warrant_request");
        var used = (await client.Call(WantedWarrantOp.Use, new WantedWarrantUseRequest {
            ProfileGeneration = state.State.ProfileGeneration, LifecycleRevision = state.State.LifecycleRevision,
            ActorRevision = state.State.ActorRevision, Revision = state.State.Revision, ItemIndex = index })).Json<WantedWarrantReply>();
        Check(used.Accepted && used.ScriptSucceeded && used.Saved && used.Dialogue is { Options.Count: 2 } &&
            !used.NewWorldApplied && !used.FightApplied, "actual_source_vip_menu_precedes_movement");
        var travel = used.Dialogue!.Options.Single(o => o.Text.Contains("传送", StringComparison.Ordinal));
        var request = new WantedWarrantChooseRequest { RequestId = "grown-source-warrant-travel", ProfileGeneration = used.ProfileGeneration,
            Revision = used.Revision, Session = used.Dialogue.Session, DialogueRevision = used.Dialogue.Revision, Option = travel.Token };
        var packet = await client.Call(WantedWarrantOp.Choose, request); var moved = packet.Json<WantedWarrantReply>();
        Check(moved.Accepted && moved.ScriptSucceeded && moved.Saved && moved.NewWorldApplied && moved.FightApplied && evidence.Verified,
            "real_grown_warrant_newworld_durable_before_fight_then_source_arrival");
        GrowthWarrantEvidence.RequireTerminal(server.Store.State, requireTravelReceipt: true);
        string before = Bytes(server.Store.State); var replay = await client.Call(WantedWarrantOp.Choose, request);
        Check(packet.Payload.SequenceEqual(replay.Payload) && before == Bytes(server.Store.State), "grown_warrant_replay_cannot_move_twice");
        Check((await Combat(client)).Snapshot!.Entities.Count == 1, "source_warrant_arrival_creates_actual_target");
        _outcomes.Add(new { mode = "warrant", evidence.DurableArrivalBeforeFight, sourceEffects = evidence.Effects.ToArray(),
            testHostArrivalUsed = false, exactHeldInventoryInstance = true, opaqueVipMenuChoice = true });
    }
}
