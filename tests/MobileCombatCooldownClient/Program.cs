using System.Reflection;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using WirePacket = Jianxia2.Shared.Packet;

// Production receiver, facade and wire framing; admitted owner/scope fixtures.
// Server timestamps are synthetic samples, not a Host world/combat simulation.
bool baseline = args.SequenceEqual(new[] { "--expect-cooldown-baseline" });
if (!baseline && args.Length != 0) throw new ArgumentException("test arguments");
int checks = 0; long ms = 0;
void Check(bool value, string label)
{ if (!value) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
void Field(MobileBootstrapClient c, string name, object? value) =>
    typeof(MobileBootstrapClient).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(c, value);
void Invoke(MobileBootstrapClient c, string name, params object[] values) =>
    typeof(MobileBootstrapClient).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(c, values);
using var client = new MobileBootstrapClient(requireGodotPresentation: true, monotonicMilliseconds: () => ms,
    enableRepeatedPath: true, enableOrdinaryCreature: true, enableEquipmentCrossMap: true, enableNativeClock: true,
    enableManualLevelUp: true, enableStarter261: true, enableCombatPractice: true, enableCombatSecond: true);
using var listener = new TcpListener(IPAddress.Loopback, 0); listener.Start();
var accepting = listener.AcceptTcpClientAsync();
Check(await client.Connection.ConnectAsync("127.0.0.1", ((IPEndPoint)listener.LocalEndpoint).Port), "actual_loopback_connected");
using var peer = await accepting; var stream = peer.GetStream();
async Task<WirePacket> Read()
{ using var timeout = new CancellationTokenSource(3000); return await FrameCodec.ReadAsync(stream, timeout.Token) ?? throw new IOException("closed"); }
async Task Quiet(string label) { await Task.Delay(15); Check(!stream.DataAvailable, label); }
var hero = ObjGuid.Create(42, 11); var guid = ObjGuid.Create(28732, 10); var map = InstGuid.Create(1, 8, 1);
New_OrdinaryRenderScope NewScope() => new(hero, map, 2, OrdinaryAdmissionPolicy.CanonicalCreatureV1, crossMapEntries: true, allowCombatNpc: true);
Jianxia2.MobileWorldProtocol.Packet Create()
{
    var d = MobileOrdinaryDefinitions.ForMap(8, true, includeCombatNpc: true).Single(d => d.SpawnId == guid.Uid);
    var body = new CreatureCreateBody
    {
        Locatable = new() { InstanceGuidConsumedDiscarded = map, Position = new(d.X, d.Y, d.Z), Direction = new(-1, 0, 0), ModelId = d.ModelId, LifeTimeMilliseconds = -1 },
        Unit = new() { CharPrototypeId = d.PrototypeId }, Creature = new() { SpawnId = guid.Uid, NameOverride = d.Name }
    }; body.Values32[4] = 1; body.Values64[3] = body.Values64[4] = 144;
    return MobileWorldCodec.EncodeCreateObject(new(guid, body), hero);
}
var scope = NewScope(); scope.Receive(Create()); var target = scope.Registry.FindController(guid)!;
Field(client, "<Phase>k__BackingField", MobileBootstrapPhase.InMap);
Field(client, "<EnteredMap>k__BackingField", new PlayerEnterMap(hero, map, default, new(0, 0, 1)));
Field(client, "<RepeatedPath>k__BackingField", new MobileRepeatedPathState(hero, default, new(0, 0, 1)));
Field(client, "<OrdinaryScope>k__BackingField", scope); Field(client, "_selectingCharacter", 42u);
var ownerType = typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner", BindingFlags.NonPublic)!;
Field(client, "_worldOwner", Activator.CreateInstance(ownerType, client.InstanceId, 0L, 0L, hero));
foreach (string field in new[] { "_starter261Accepted", "_combatPracticeAccepted", "_combatSecondAccepted", "_combatHasSpeed" }) Field(client, field, true);
Field(client, "_combatState", MobileCombatPracticeLoadState.Ready);
var state = new OrdinaryCombatState
{
    CharacterId = 42, Generation = 1, Enabled = true, Saved = true, MovementSession = "cooldown-fixture",
    PolicyId = "new-mobile-l2-practice-gs35-v1", CombatNamespace = "new-mobile-practice/gs35-v1",
    Learned = new[] { new CombatLearnedSkill(35, 1, 1), new CombatLearnedSkill(36, 1, 1) },
    Combat = new ActiveSkillState { CharacterId = 42, Generation = 1, Enabled = true, Saved = true,
        SkillId = 35, SkillLevel = 1, Gas = 10, MaxGas = 10, ServerTimeMs = 10000, CooldownUntilMs = 12000 }
};
Field(client, "_combatLesson", state); // Prior owner only; subsequent samples use the real receiver.
void Changed(OrdinaryCombatState value) => Invoke(client, "ReceiveCombatPracticeControl", new WirePacket(OrdinaryCombatOp.Changed, WireJson.Encode(value)));
Changed(state);
if (baseline)
{
    Check(client.CanCastCombatPractice(target) && client.TryCastCombatPractice(target), "baseline_gate_admits_future_server_deadline");
    var packet = await Read(); Check(packet.Opcode == 187, "baseline_actually_emits187_during_confirmed_cooldown");
    Console.WriteLine("BASELINE REPRODUCED " + checks); return;
}
Check(client.CombatPracticeCooldown is { Known: true, RemainingMs: 2000, DurationMs: 2000 }, "remaining_comes_from_received_server_interval");
Check(!client.CanCastCombatPractice(target, 35) && !client.CanCastCombatPractice(target, 36), "both_current_skills_share_confirmed_practice_cooldown");
Check(!client.TryCastCombatPractice(target), "future_server_deadline_blocks187"); await Quiet("no_packet_during_confirmed_cooldown");
ms = 500; Changed(state);
Check(client.CombatPracticeCooldown.RemainingMs == 1500, "duplicate_snapshot_does_not_restart_receipt_clock");
Changed(state with { Combat = state.Combat! with { ServerTimeMs = 9000, CooldownUntilMs = 9000 } });
Check(client.CombatPracticeCooldown.RemainingMs == 1500 && !client.CanCastCombatPractice(target), "older_sample_cannot_clear_newer_deadline");
state = state with { Combat = state.Combat! with { ServerTimeMs = 11000, CooldownUntilMs = 12500 } }; Changed(state);
Check(client.CombatPracticeCooldown is { RemainingMs: 1500, DurationMs: 1500 }, "new_server_deadline_rebases_estimate");
ms = 1000; Changed(state with { ActorRevision = 1 });
Check(client.CombatPracticeCooldown.RemainingMs == 1000, "unrelated_revision_does_not_restart_identical_timing");
state = state with { ActorRevision = 1, Combat = state.Combat! with { ServerTimeMs = 11500 } }; Changed(state);
Check(client.CombatPracticeCooldown is { RemainingMs: 1000, DurationMs: 1500 }, "new_same_deadline_sample_preserves_radial_span");
ms = 2000;
Check(client.CombatPracticeCooldown.RemainingMs == 0 && client.CanCastCombatPractice(target), "elapsed_server_interval_allows_only_current_ready_target");
Check(state.Combat!.CooldownUntilMs == 12500 && client.CombatPractice.Lesson!.Combat!.CooldownUntilMs == 12500, "countdown_does_not_edit_server_deadline");
Check(client.TryCastCombatPractice(target, 36), "one_post_deadline_intent_submitted");
var castPacket = await Read(); var cast = MobileWorldCodec.DecodeSpellCastRequest(new(castPacket.Opcode, castPacket.Payload));
Check(castPacket.Opcode == 187 && cast.SpellId == 11070 && cast.Target == guid, "actual187_preserves_selected_skill_and_target");
Check(!client.TryCastCombatPractice(target), "pending_intent_still_blocks_repeat"); await Quiet("pending_intent_emits_no_second187");
Changed(state); // Synthetic server terminal sample, never a fabricated success/damage event.
scope.ApplyDead(guid, true);
Check(!client.CanCastCombatPractice(target) && !client.TryCastCombatPractice(target), "dead_target_cannot_be_rearmed_by_elapsed_cooldown");
scope.Receive(MobileWorldCodec.EncodeRemoveObject(guid)); scope.Receive(Create()); var replacement = scope.Registry.FindController(guid)!;
Check(!scope.Current(target) && !client.CanCastCombatPractice(target) && client.CanCastCombatPractice(replacement), "same_guid_replacement_rejects_old_creation");
var foreign = NewScope(); foreign.Receive(Create());
Check(!client.CanCastCombatPractice(foreign.Registry.FindController(guid)!), "foreign_scope_target_rejected"); foreign.Retire();
Changed(state with { Combat = state.Combat! with { PendingCastId = "server-pending" } });
Check(!client.CanCastCombatPractice(replacement), "server_pending_remains_closed_at_zero");
Changed(state with { Saved = false });
Check(!client.CombatPracticeCooldown.Known && !client.CanCastCombatPractice(replacement), "unsaved_sample_retires_timing_authority");
state = state with { Combat = state.Combat! with { ServerTimeMs = 22000, CooldownUntilMs = 22000 } }; Changed(state);
Check(client.CombatPracticeCooldown is { Known: true, RemainingMs: 0 } && client.CanCastCombatPractice(replacement), "fresh_saved_expired_sample_restores_ready_gate");
Invoke(client, "RetireCombatPractice");
Check(!client.CombatPracticeCooldown.Known && !client.CanCastCombatPractice(replacement), "scope_reset_clears_cooldown_and_cast_authority");
Field(client, "_combatLesson", state); Field(client, "_combatState", MobileCombatPracticeLoadState.Ready);
state = state with { Combat = state.Combat! with { ServerTimeMs = 30000, CooldownUntilMs = 33000 } }; Changed(state);
Check(client.CombatPracticeCooldown is { Known: true, RemainingMs: 3000 }, "new_scope_sample_does_not_inherit_old_clock");
ms = 1000;
Check(client.CombatPracticeCooldown.RemainingMs == 3000 && !client.CanCastCombatPractice(replacement), "backward_local_clock_does_not_shorten_confirmed_interval");
scope.Retire(); Check(!client.TryCastCombatPractice(replacement), "retired_registry_cannot_cast");
await Quiet("negative_target_cases_emit_no187");
Console.WriteLine("FINALPASS " + checks + " production cooldown consumer checks");
