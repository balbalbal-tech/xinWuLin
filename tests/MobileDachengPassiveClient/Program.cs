using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
using Wire = Jianxia2.Shared.Packet;
using Mobile = Jianxia2.MobileWorldProtocol.Packet;

int checks = 0;
void Check(bool ok, string label) { if (!ok) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
void Reject(Action action, string code, string label)
{
    bool rejected = false;
    try { action(); } catch (InvalidDataException e) { rejected = e.Message == code; }
    Check(rejected, label);
}
var grant = MobileDachengPassiveContract.Grant;
Check(MobileBladeRootCombatContract.ActionCatalogVersion == 10 && grant == new MobileDachengPassiveGrant(
    "NEW-source30-L1-fresh-grant-known-baseline-v1", 1, 30, 11045, 1, true, 2, 100, 100, 100, 105, 110, 120),
    "catalog10_exact_new_fresh_once_grant_not_an_eighth_active_skill");
await using var root = await Harness.Create("root");
Check(root.Client.BladeRootCombatState is null && root.Client.CanUseBladeRootCombat,
    "accepted_profile_and_82_resources_do_not_fabricate_passive_confirmation");
Check(root.Client.Presentation is { CurrentHp: 100, CurrentMaxHp: 105, CurrentMp: 100, CurrentMaxMp: 110 },
    "actual_encoded82_initial_current100_max105_110_projected");
Check(Math.Abs(root.Client.Presentation.CurrentHpRatio - 100d / 105) < 1e-12 &&
    Math.Abs(root.Client.Presentation.CurrentMpRatio!.Value - 100d / 110) < 1e-12,
    "display_ratios_use_actual_maxima_without_healing_to_max");
Reject(() => root.Publish(root.State with { DachengPassive = null }), "mobile_tumo_demo_state_domain", "root_missing_grant_rejected");
Reject(() => root.Publish(root.State with { ActionCatalogVersion = 9 }), "mobile_tumo_demo_state_domain", "old_catalog9_rejected");
foreach (var bad in new[] { grant with { Active = false }, grant with { Revision = 1 }, grant with { SourceSkillId = 29 },
    grant with { MaxHp = 106 }, grant with { MaxMp = 111 }, grant with { Accuracy = 121 }, grant with { BaseAccuracy = 99 },
    grant with { PolicyId = "unknown" } })
    Reject(() => root.Publish(root.State with { DachengPassive = bad }), "mobile_tumo_demo_state_domain", "mutated_grant_rejected_" + checks);
root.Publish(root.State);
Check(root.Client.BladeRootCombatState?.DachengPassive == grant && root.Client.BladeRootCombatState.Definitions.Length == 7 &&
    root.Client.Presentation.CurrentHp == 100 && root.Client.Presentation.CurrentMp == 100,
    "confirmed_grant_is_read_only_seven_action_catalog_and_no_free_heal");
var heroCreation = root.Client.Presentation.Hero;
root.Resources(90, 105, 86, 110);
Check(root.Client.Presentation is { CurrentHp: 90, CurrentMaxHp: 105, CurrentMp: 86, CurrentMaxMp: 110 } &&
    ReferenceEquals(root.Client.Presentation.Hero, heroCreation) && root.Client.HeroAttributes!.AppliedMessages == 1,
    "actual85_atomic_resources_on_same_hero_creation");
Check(root.Client.BladeRootCombatState?.DachengPassive == grant, "spent_resources_do_not_revoke_or_reinfer_grant");
Reject(() => root.Resources(90, 105, 111, 110), "hero_attribute_mana_pair", "invalid85_mp_pair_rejected");
Check(root.Client.Presentation.CurrentMp == 86 && root.Client.HeroAttributes!.AppliedMessages == 1,
    "rejected85_does_not_partially_commit");
Reject(() => root.World(AttributeCodec.Encode(AttributeCodec.CreateMasked(85, root.Hero, ObjectPropertyType.Hero,
    new AttributeValue[] { new(7, 1) }))), "hero_attribute_mask", "new_grant_does_not_admit_unrelated_attribute_slots");
Reject(() => root.Resources(90, 105, 86, 110, ObjGuid.Create(43, 11)), "mobile_remote_attributes_scope", "other_hero85_cannot_mutate_owner");
Reject(() => root.Publish(root.State with { Generation = 2, StateSequence = 2 }), "mobile_tumo_demo_state_owner", "valid_grant_does_not_bypass_current_generation");
var prefix = root.Call("CaptureTumoLeavingPrefix");
var retiredAttributes = root.Client.HeroAttributes!;
root.Call("RetireScope"); root.Set("<Phase>k__BackingField", MobileBootstrapPhase.Leaving);
root.Set("_tumoRetiredPrefix", prefix); root.Set("_bladeRootCombatAccepted", false);
Check(root.Client.BladeRootCombatState is null && root.Client.Presentation.Hero is null && !retiredAttributes.Active,
    "scope_retirement_clears_passive_state_and_resource_overlay");
Check(root.Drain(root.State) && root.Client.BladeRootCombatState is null,
    "exact_old_scope_grant_state_drains_without_regranting");
Check(!root.Drain(root.State with { DachengPassive = null }) && !root.Drain(root.State with { DachengPassive = grant with { Revision = 3 } }) &&
    !root.Drain(root.State with { CharacterId = 43 }) && !root.Drain(root.State with { Generation = 2 }),
    "leaving_rejects_unknown_grant_and_other_owner_generation");
root.Set("<ConnectionGeneration>k__BackingField", root.Client.ConnectionGeneration + 1);
Check(!root.Drain(root.State), "new_connection_cannot_reuse_old_grant_prefix");
await using var demo = await Harness.Create("demo", 100, 100, 100, 100);
demo.Publish(demo.State);
Check(demo.Client.BladeActionDemoState is { DachengPassive: null, Definitions: { Length: 2 } },
    "demo22_remains_two_actions_without_passive_grant");
Reject(() => demo.Publish(demo.State with { DachengPassive = grant, StateSequence = 2 }), "mobile_tumo_demo_state_domain", "demo22_cannot_receive_root_passive");
var demoPrefix = demo.Call("CaptureTumoLeavingPrefix"); demo.Call("RetireScope");
demo.Set("<Phase>k__BackingField", MobileBootstrapPhase.Leaving); demo.Set("_tumoRetiredPrefix", demoPrefix); demo.Set("_tumoDemoAccepted", false);
Check(demo.Drain(demo.State) && !demo.Drain(demo.State with { DachengPassive = grant }), "demo_retired_prefix_also_requires_null_grant");
foreach (string mode in new[] { "field", "endurance" })
{
    await using var other = await Harness.Create(mode);
    Reject(() => other.Publish(other.State with { DachengPassive = null }), "mobile_tumo_demo_state_domain", mode + "_missing_grant_rejected");
    other.Publish(other.State);
    Check(other.ReadState()?.DachengPassive == grant, mode + "_exact_grant_accepted_through_same_executor");
}
await using var coldProjection = await Harness.Create("root", 73, 105, 51, 110);
coldProjection.Publish(coldProjection.State);
Check(coldProjection.Client.Presentation is { CurrentHp: 73, CurrentMaxHp: 105, CurrentMp: 51, CurrentMaxMp: 110 } &&
    coldProjection.Client.BladeRootCombatState?.DachengPassive == grant && !ReferenceEquals(coldProjection.Client.Presentation.Hero, heroCreation),
    "new_facade_encoded82_preserves_supplied_persisted_resources_not_initial100");
var coldAttributes = coldProjection.Client.HeroAttributes!;
coldProjection.Call("RetireMapScope"); coldProjection.Set("<Phase>k__BackingField", MobileBootstrapPhase.AwaitingLoad);
coldProjection.Resources(105, 105, 110, 110);
Check(!coldAttributes.Active && coldProjection.Client.HeroAttributes is null && coldProjection.Client.Presentation.CurrentHp is null &&
    coldProjection.Client.BladeRootCombatState is null, "old85_during_map_transition_cannot_restore_old_resources_or_grant");
Console.WriteLine($"FINALPASS {checks} Dacheng passive client checks; synthetic82/85/2961 with actual codec and client handlers; no Store cold or Host publication claim");

sealed class Harness : IAsyncDisposable
{
    public MobileBootstrapClient Client { get; }
    public ObjGuid Hero { get; } = ObjGuid.Create(42, 11);
    private InstGuid Map { get; } = InstGuid.Create(1, 8, 1);
    public MobileTumoDemoState State { get; private set; } = new();
    private readonly string mode;
    private TcpListener listener = null!;
    private TcpClient peer = null!;
    private Harness(string mode)
    {
        this.mode = mode;
        Client = new(requireGodotPresentation: true, monotonicMilliseconds: () => 0, enableRepeatedPath: true,
            enableNativeClock: true, enableOrdinaryCreature: true, enableEquipmentCrossMap: true, enableMultiCornerPath: true,
            enableBladeActionDemo: mode == "demo", enableBladeRootCombat: mode == "root",
            enableBladeRootField: mode == "field", enableBladeRootEndurance: mode == "endurance");
    }
    public static async Task<Harness> Create(string mode, long hp = 100, long maxHp = 105, long mp = 100, long maxMp = 110)
    {
        var h = new Harness(mode);
        h.listener = new(IPAddress.Loopback, 0); h.listener.Start(); var incoming = h.listener.AcceptTcpClientAsync();
        if (!await h.Client.Connection.ConnectAsync("127.0.0.1", ((IPEndPoint)h.listener.LocalEndpoint).Port)) throw new IOException("fixture_connect");
        h.peer = await incoming;
        h.Set("<Phase>k__BackingField", MobileBootstrapPhase.InMap);
        h.Set("<EnteredMap>k__BackingField", new PlayerEnterMap(h.Hero, h.Map, default, new(0, 0, 1)));
        h.Set("<Presentation>k__BackingField", new MobileBootstrapSnapshot(new MobileMapPresentation(h.Client.InstanceId,
            h.Client.ConnectionGeneration, h.Client.ScopeEpoch, h.Hero, h.Map, default) { PortalTravel = true }, true, null,
            new Dictionary<ObjGuid, MobileNpcPresentation>()));
        var owner = typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner", BindingFlags.NonPublic)!;
        h.Set("_worldOwner", Activator.CreateInstance(owner, h.Client.InstanceId, h.Client.ConnectionGeneration, h.Client.AuthenticationGeneration, h.Hero));
        h.Set(mode switch { "demo" => "_tumoDemoAccepted", "root" => "_bladeRootCombatAccepted", "field" => "_bladeRootFieldAccepted", _ => "_bladeRootEnduranceAccepted" }, true);
        var body = new HeroCreateBody();
        body.Locatable.InstanceGuidConsumedDiscarded = h.Map; body.Locatable.Direction = new(0, 0, 1);
        body.Unit.CharPrototypeId = 1011; body.Player.CreateConfigId = 1011; body.Player.Name = "大乘测试";
        body.Hero.Inventory.BagCapacity = 64;
        uint blade = MobileTumoWeaponCatalog.WireGuid(h.Hero.Uid);
        body.Hero.Inventory.Bag.Add(new() { Slot = 0, Item = new() { Guid = blade, SerialNumber = blade,
            TypeId = 1001, Count = 1, Creator = h.Hero.Uid, Owner = h.Hero.Uid } });
        body.Values32[4] = 1;
        body.Values64[3] = hp; body.Values64[4] = maxHp; body.Values64[5] = mp; body.Values64[6] = maxMp;
        h.World(MobileWorldCodec.EncodeCreateObject(new(h.Hero, body), h.Hero));
        h.State = new()
        {
            PolicyId = mode switch { "demo" => MobileBladeActionContract.PolicyId, "field" => MobileBladeRootFieldContract.PolicyId,
                "endurance" => MobileBladeRootEnduranceContract.PolicyId, _ => MobileBladeRootCombatContract.PolicyId },
            ActionCatalogVersion = mode == "demo" ? MobileBladeActionContract.ActionCatalogVersion : MobileBladeRootCombatContract.ActionCatalogVersion,
            Definitions = Definitions(mode == "demo"), Enabled = true, Saved = true, CharacterId = 42, Generation = 1,
            MovementSession = "passive-fixture", MapId = 8, StateSequence = 1, PlayerRevision = 2, Revision = 0,
            ServerTimeMs = 100, NextCastSequence = 1, TargetUid = mode == "field" ? 0u : 28732u,
            TargetKnown = false, TargetCreationGeneration = 0, Targets = mode == "field" ? [] : null,
            TargetHealth = mode == "endurance" ? MobileBladeRootEnduranceContract.TargetHealth : null,
            DachengPassive = mode == "demo" ? null : MobileDachengPassiveContract.Grant,
            Status = "weapon_required", Available = false, Weapon = new() { Known = true, Approved = false,
                WireGuid = blade, Serial = blade, Type = 1001, SourceInstanceId = 1, SourceGeneration = 1, BagSlot = 0, InventoryRevision = 1 }
        };
        return h;
    }
    private static MobileBladeActionDefinition[] Definitions(bool demo)
    {
        var a = new MobileBladeActionDefinition { DefinitionId = demo ? MobileBladeActionContract.TumoDefinitionId : MobileBladeRootCombatContract.TumoDefinitionId,
            ConfigurationDigest = new string('a', 64), SourceSkillId = 2359, DisplaySkillId = 1038, Level = 1, ManaCost = 1,
            ChantMilliseconds = 0, ChannelMilliseconds = 666, CastMilliseconds = 266, NormalStopMilliseconds = 1000 };
        var b = a with { DefinitionId = demo ? MobileBladeActionContract.WubuDefinitionId : MobileBladeRootCombatContract.WubuDefinitionId,
            SourceSkillId = 2360, DisplaySkillId = 11027, ChannelMilliseconds = 500, CastMilliseconds = 500 };
        if (demo) return [a, b];
        return [a, b,
            a with { DefinitionId = MobileBladeRootCombatContract.ZhanmoDefinitionId, SourceSkillId = 24, DisplaySkillId = 11036, ManaCost = 2, CastMilliseconds = 333 },
            a with { DefinitionId = MobileBladeRootCombatContract.RanmuDefinitionId, SourceSkillId = 27, DisplaySkillId = 11037, ManaCost = 5, CastMilliseconds = 333, NormalStopMilliseconds = 1034 },
            a with { DefinitionId = MobileBladeRootCombatContract.FengmoDefinitionId, SourceSkillId = 25, DisplaySkillId = 11040, ManaCost = 3, ChannelMilliseconds = 600, CastMilliseconds = 433, NormalStopMilliseconds = 1034 },
            a with { DefinitionId = MobileBladeRootCombatContract.WuchangDefinitionId, SourceSkillId = 28, DisplaySkillId = 11041, ManaCost = 6, ChannelMilliseconds = 600 },
            a with { DefinitionId = MobileBladeRootCombatContract.DamoDefinitionId, SourceSkillId = 31, DisplaySkillId = 11038, ManaCost = 14, ChannelMilliseconds = 466, CastMilliseconds = 400, NormalStopMilliseconds = 1301, Followup = MobileBladeRootCombatContract.DamoFollowup }];
    }
    public MobileTumoDemoState? ReadState() => mode switch { "demo" => Client.BladeActionDemoState, "field" => Client.BladeRootFieldState,
        "endurance" => Client.BladeRootEnduranceState, _ => Client.BladeRootCombatState };
    public void Set(string name, object? value) => typeof(MobileBootstrapClient).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(Client, value);
    public object? Call(string name, params object?[] args)
    {
        try { return typeof(MobileBootstrapClient).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(Client, args); }
        catch (TargetInvocationException e) when (e.InnerException is not null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); throw; }
    }
    public void World(Mobile packet) => Call("HandleWorld", packet);
    public void Publish(MobileTumoDemoState state) { Call("ReceiveTumoDemoState", new Wire(MobileTumoDemoOp.State, WireJson.Encode(state))); State = state; }
    public bool Drain(MobileTumoDemoState state) => (bool)Call("TryDrainRetiredTumoPacket", new Wire(MobileTumoDemoOp.State, WireJson.Encode(state)))!;
    public void Resources(ulong hp, ulong maxHp, ulong mp, ulong maxMp, ObjGuid? guid = null) =>
        World(AttributeCodec.Encode(AttributeCodec.CreateMasked(85, guid ?? Hero, ObjectPropertyType.Hero,
            new AttributeValue[] { new(3, hp), new(4, maxHp), new(5, mp), new(6, maxMp) })));
    public ValueTask DisposeAsync() { Client.Dispose(); peer.Dispose(); listener.Stop(); return ValueTask.CompletedTask; }
}
