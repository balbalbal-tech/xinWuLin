using System.Reflection;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using WirePacket = Jianxia2.Shared.Packet;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;

// Actual production facade/receivers with an admitted-owner fixture. Outgoing187
// uses real loopback framing. Incoming samples are synthetic protocol inputs via
// the exact production receivers, not evidence of a Host battle or Godot render.
int checks = 0;
void Check(bool value, string label) { if (!value) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
void Field(MobileBootstrapClient c, string name, object? value) => typeof(MobileBootstrapClient).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(c, value);
object? Invoke(MobileBootstrapClient c, string name, params object[] values)
{
    try { return typeof(MobileBootstrapClient).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(c, values); }
    catch (TargetInvocationException e) when (e.InnerException is not null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); throw; }
}
void Reject(Action action, string code, string label)
{ bool caught = false; try { action(); } catch (InvalidDataException e) { caught = e.Message == code; } Check(caught, label); }
Check(!MobileCombatDaxumiLaunchOptions.Parse([], true, true, true), "flag_default_false");
Check(MobileCombatDaxumiLaunchOptions.Parse(["--mobile-combat-daxumi", "true"], true, true, true), "explicit_true_depends_practice_and_weituo");
Check(!MobileCombatDaxumiLaunchOptions.Parse(["--mobile-combat-daxumi", "false"], false, false, false), "explicit_false_does_not_require_practice");
Reject(() => MobileCombatDaxumiLaunchOptions.Parse(["--mobile-combat-daxumi", "true"], true, false, true), "mobile_combat_daxumi_profile_conflict", "flag_requires_practice");
Reject(() => MobileCombatDaxumiLaunchOptions.Parse(["--mobile-combat-daxumi-extra", "true"], true, true, true), "mobile_combat_daxumi_flag_invalid", "prefix_lookalike_rejected");
Reject(() => MobileCombatDaxumiLaunchOptions.Parse(["--mobile-combat-daxumi", "true", "--mobile-combat-daxumi", "false"], true, true, true), "mobile_combat_daxumi_flag_invalid", "duplicate_flag_rejected");
Reject(() => MobileCombatDaxumiLaunchOptions.Parse(["--mobile-combat-daxumi", "True"], true, true, true), "mobile_combat_daxumi_boolean_required", "strict_boolean_required");
Check(!Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("CombatDaxumi", StringComparison.OrdinalIgnoreCase) &&
      !Encoding.UTF8.GetString(WireJson.Encode(new ResumeRequest())).Contains("CombatDaxumi", StringComparison.OrdinalIgnoreCase) &&
      !Encoding.UTF8.GetString(WireJson.Encode(new AuthResult())).Contains("CombatDaxumi", StringComparison.OrdinalIgnoreCase), "legacy_auth_resume_result_omit_false");
Reject(() => MobileCombatDaxumiLaunchOptions.Parse(["--mobile-combat-daxumi", "true"], true, true, false), "mobile_combat_daxumi_profile_conflict", "flag_requires_weituo");
Check(!Encoding.UTF8.GetString(WireJson.Encode(new OrdinaryCombatState())).Contains("DaxumiAvailableUntilUnixMs", StringComparison.OrdinalIgnoreCase), "old_state_omits_unnegotiated_window");
bool dependency = false; try { using var invalid = new MobileBootstrapClient(enableCombatDaxumi: true); } catch (ArgumentException e) { dependency = e.Message == "mobile_combat_daxumi_profile_conflict"; }
Check(dependency, "constructor_rejects_missing_practice");
long clock = 0;
using var client = new MobileBootstrapClient(requireGodotPresentation: true, monotonicMilliseconds: () => clock,
    enableRepeatedPath: true, enableOrdinaryCreature: true, enableEquipmentCrossMap: true, enableNativeClock: true,
    enableManualLevelUp: true, enableStarter261: true, enableCombatPractice: true, enableCombatDensity: true, enableCombatWeituo: true, enableCombatDaxumi: true);
Check(client.EnableCombatDaxumi && client.EnableCombatWeituo && !client.EnableCombatWenshu, "daxumi_constructor_has_no_wenshu_dependency");
var auth = (AuthRequest)Invoke(client, "PrepareCombatPracticeAuthentication", Op.AuthLogin, new AuthRequest())!;
var resume = (ResumeRequest)Invoke(client, "PrepareCombatPracticeAuthentication", Op.AuthResume, new ResumeRequest())!;
Check(auth.CombatDaxumi && resume.CombatDaxumi && !auth.CombatWenshu && !resume.CombatWenshu, "actual_auth_and_resume_request_distinct_capability");
using var listener = new TcpListener(IPAddress.Loopback, 0); listener.Start(); var accepting = listener.AcceptTcpClientAsync();
Check(await client.Connection.ConnectAsync("127.0.0.1", ((IPEndPoint)listener.LocalEndpoint).Port), "loopback_connected");
using var peer = await accepting; var stream = peer.GetStream();
async Task<WirePacket> Read() { using var timeout = new CancellationTokenSource(3000); return await FrameCodec.ReadAsync(stream, timeout.Token) ?? throw new IOException("closed"); }
var hero = ObjGuid.Create(42, 11); var primary = ObjGuid.Create(28732, 10); var second = ObjGuid.Create(28733, 10); var map = InstGuid.Create(1, 8, 1);
var definitions = MobileOrdinaryDefinitions.ForMap(8, true, includeLearningNpc: true, includeCombatNpc: true, includeCombatDensity: true);
var scope = new New_OrdinaryRenderScope(hero, map, definitions.Count, OrdinaryAdmissionPolicy.CanonicalCreatureV1, crossMapEntries: true, allowCombatNpc: true, allowCombatDensity: true);
MobilePacket Create(ObjGuid guid)
{
    var d = definitions.Single(d => d.SpawnId == guid.Uid);
    var body = new CreatureCreateBody { Locatable = new() { InstanceGuidConsumedDiscarded = map, Position = new(d.X, d.Y, d.Z), Direction = d.HeadingDegrees switch { 0 => new(0, 0, 1), 90 => new(1, 0, 0), 180 => new(0, 0, -1), 270 => new(-1, 0, 0), _ => throw new InvalidDataException("fixture_heading") }, ModelId = d.ModelId, LifeTimeMilliseconds = -1 }, Unit = new() { CharPrototypeId = d.PrototypeId }, Creature = new() { SpawnId = guid.Uid, NameOverride = d.Name } };
    body.Values32[4] = 1; body.Values64[3] = body.Values64[4] = 144;
    return MobileWorldCodec.EncodeCreateObject(new(guid, body), hero);
}
scope.Receive(Create(primary)); scope.Receive(Create(second)); var target = scope.Registry.FindController(primary)!;
Field(client, "<Phase>k__BackingField", MobileBootstrapPhase.InMap);
Field(client, "<EnteredMap>k__BackingField", new PlayerEnterMap(hero, map, default, new(0, 0, 1)));
Field(client, "<RepeatedPath>k__BackingField", new MobileRepeatedPathState(hero, default, new(0, 0, 1)));
Field(client, "<OrdinaryScope>k__BackingField", scope); Field(client, "_selectingCharacter", 42u);
var ownerType = typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner", BindingFlags.NonPublic)!;
Field(client, "_worldOwner", Activator.CreateInstance(ownerType, client.InstanceId, 0L, 0L, hero));
foreach (string f in new[] { "_starter261Accepted", "_combatPracticeAccepted", "_combatDensityAccepted", "_combatWeituoAccepted", "_combatHasSpeed" }) Field(client, f, true);
Field(client, "_combatState", MobileCombatPracticeLoadState.Ready);
var state = new OrdinaryCombatState { CharacterId = 42, Generation = 1, Enabled = true, Saved = true, MovementSession = "daxumi-client-fixture",
    PolicyId = "new-mobile-l2-practice-gs35-v1", CombatNamespace = "new-mobile-practice/gs35-v1",
    TargetCreationGeneration = 1, Targets = new[] { new OrdinaryCombatTargetState(28732, 1), new OrdinaryCombatTargetState(28733, 1) },
    Learned = new[] { new CombatLearnedSkill(35, 1, 1), new CombatLearnedSkill(38, 1, 1), new CombatLearnedSkill(41, 1, 1) },
    DaxumiAvailableUntilUnixMs = 14000,
    Combat = new ActiveSkillState { CharacterId = 42, Generation = 1, Enabled = true, Saved = true, SkillId = 35, SkillLevel = 1, Gas = 2, MaxGas = 10, ServerTimeMs = 10000, CooldownUntilMs = 10000 } };
Check(ExtractedUiGate.Learned(state with { ContactKey = "yesou" }, 41), "actual_ui_saved41_ownership_gate");
Check(!ExtractedUiGate.Learned(state with { ContactKey = "yesou", Saved = false }, 41) && !ExtractedUiGate.Learned(state with { ContactKey = "yesou" }, 183), "actual_ui_unsaved_and_unsupported_skill_closed");
Field(client, "_combatLesson", state);
void Changed(OrdinaryCombatState value) => Invoke(client, "ReceiveCombatPracticeControl", new WirePacket(OrdinaryCombatOp.Changed, WireJson.Encode(value)));
void World(MobilePacket packet) => Invoke(client, "ReceiveCombatPracticeWorld", packet);
Check(!client.CanUseCombatDaxumi && !client.TryCastCombatPractice(target, 41), "local_flag_without_acceptance_cannot_cast");
Reject(() => Changed(state), "mobile_combat_daxumi_window_capability", "unaccepted41_cannot_receive_window");
Field(client, "_combatDaxumiAccepted", true); Changed(state);
Check(client.CanUseCombatDaxumi && client.CanCastCombatPractice(target, 41), "accepted_saved35_and38_and41_allow_ready_intent");
Reject(() => Changed(state with { Learned = new[] { new CombatLearnedSkill(35, 1, 1), new CombatLearnedSkill(41, 1, 1) } }), "mobile_combat_daxumi_prerequisite", "41_without_saved38_rejected");
Check(client.CombatDaxumiWindow is { Known:true, RemainingMs:4000 }, "window_only_from_authoritative_deadline");
clock = 1000; Changed(state); Check(client.CombatDaxumiWindow.RemainingMs == 3000, "duplicate_snapshot_does_not_extend_window");
clock = 4000; Check(client.CombatDaxumiWindow.RemainingMs == 0 && !client.CanCastCombatPractice(target, 41), "monotonic_expiry_blocks_without_new_server_snapshot");
Changed(state with { DaxumiAvailableUntilUnixMs = 0, Combat = state.Combat! with { ServerTimeMs = 14000 } });
Check(client.CombatDaxumiWindow is { Known:true, RemainingMs:0 } && !client.TryCastCombatPractice(target, 41), "equal_revision_new_server_time_closes_window");
Reject(() => Changed(state with { DaxumiAvailableUntilUnixMs = null }), "mobile_combat_daxumi_window_capability", "negotiated_window_missing_is_not_inferred_from38");
Reject(() => Changed(state with { DaxumiAvailableUntilUnixMs = 20000 }), "mobile_combat_daxumi_window_time", "oversized_window_rejected");
state = state with { DaxumiAvailableUntilUnixMs = 18000, Combat = state.Combat! with { ServerTimeMs = 14000, Revision = 1 } }; Changed(state);
Check(client.CombatDaxumiWindow.RemainingMs == 4000, "new_server_window_opens_after_prior_expiry");

Changed(state with { Combat = state.Combat! with { Gas = 1 } }); Check(!client.TryCastCombatPractice(target, 41), "insufficient_server_gas_blocks_intent"); Changed(state);
Check(client.TryCastCombatPractice(target, 41), "one_daxumi_intent_submitted");
var outgoing = await Read(); var cast = MobileWorldCodec.DecodeSpellCastRequest(new(outgoing.Opcode, outgoing.Payload));
Check(outgoing.Opcode == 187 && cast.SpellId == 11075 && cast.Target == primary && cast.SpellSerial != 0, "actual187_uses11075_not41");
Check(client.CombatPracticeEvents.Count == 0 && !client.TryCastCombatPractice(target, 41), "submission_has_no_predicted_cast_or_repeat");
MobilePacket Stage(ulong instance) => MobileWorldCodec.EncodeSpellStage(195, new(hero, default, new(0, 0, 1), instance, 11075, 1, primary, default, cast.SpellSerial, 0, 0, 0, 1));
Reject(() => World(Stage(0)), "mobile_combat_root_not_confirmed", "zero_instance195_before188_rejected");
Reject(() => World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial + 1, 77, 0))), "mobile_combat_cast_response", "wrong_serial188_rejected");
World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial, 77, 0))); Check(client.CombatPracticeEvents.Count == 0, "188_alone_does_not_animate");
scope.ApplyDead(primary, true); World(Stage(77));
Check(client.CombatPracticeEvents is [{ Kind: MobileCombatPracticeEventKind.Cast, SkillId: 11075, CastInstance: 77 }] && client.CombatPracticeEvents[0].CastSerial == cast.SpellSerial, "same_creation_dead_target_still_allows_confirmed_root195");
Reject(() => World(Stage(77)), "mobile_combat_duplicate_root_stage", "duplicate195_cannot_animate_twice");
var item1 = new OrdinaryCombatMissileImpact(1, 0, 1, second.Uid, 1, 8, 136, 2);
var item2 = new OrdinaryCombatMissileImpact(1, 0, 2, primary.Uid, 1, 4, 0, 2);
var batch = new OrdinaryCombatMissileImpactBatch(cast.SpellSerial, 77, 1, state.MovementSession, 11075, new[] { item1, item2 });
Reject(() => Changed(state with { MissileImpacts = batch with { DisplaySkillId = 11073 } }), "mobile_combat_impact_batch_owner", "wenshu_batch_cannot_authorize_daxumi");
Reject(() => Changed(state with { MissileImpacts = batch with { Items = Enumerable.Range(1, 10).Select(n => item1 with { Ordinal = n }).ToArray() } }), "mobile_combat_impact_batch_owner", "daxumi_batch_more_than9_rejected");
Reject(() => Changed(state with { MissileImpacts = batch with { Items = new[] { item1 with { Ordinal = 2 } } } }), "mobile_combat_impact_batch_target", "skipped_ordinal_rejected_atomically");
Changed(state with { MissileImpacts = batch, DaxumiAvailableUntilUnixMs = 0, Combat = state.Combat! with { Revision = 2 } });
Check(client.CombatPractice.Lesson!.MissileImpacts is null && client.CombatPracticeEvents.Count == 1 && !client.TryCastCombatPractice(scope.Registry.FindController(second)!, 41), "transient_batch_not_retained_or_presented_and_terminal_waits_for176");
Reject(() => Changed(state with { MissileImpacts = batch }), "mobile_combat_impact_batch_owner", "pending_batch_cannot_be_overwritten");
MobilePacket Hurt(OrdinaryCombatMissileImpact item, uint display = 11075) => MobileWorldCodec.EncodeUnitHurt(new(ObjGuid.Create(item.TargetUid, 10), hero, item.AttackResult, item.Damage, item.FinalHp, display));
Reject(() => World(Hurt(item1, 11073)), "mobile_combat_impact_authorization_mismatch", "wrong176_family_does_not_consume_authorization");
World(Hurt(item1)); Check(client.CombatPracticeEvents[^1] is { Kind: MobileCombatPracticeEventKind.Hurt, ImpactOrdinal: 1, Damage: 8 } && client.CombatPracticeEvents[^1].Target.Guid == second, "authorized_nonprimary176_has_own_hit_sequence");
World(Hurt(item2)); Check(client.CombatPracticeEvents.Count == 3 && client.CombatPracticeEvents[^1].ImpactOrdinal == 2 && client.CombatPracticeEvents[^1].Target.Guid == primary, "second_region_defender_lethal176_keeps_global_ordinal");
Reject(() => World(Hurt(item2)), "mobile_combat_impact_authorization_missing", "duplicate176_has_no_second_hit");
Reject(() => Changed(state with { MissileImpacts = batch }), "mobile_combat_impact_batch_owner", "terminal_batch_cannot_be_replayed");
Check(!client.CanCastCombatPractice(target, 41) && !client.CanCastCombatPractice(scope.Registry.FindController(second)!, 41), "consumed_window_blocks_all_targets_after_completion");
state = state with { DaxumiAvailableUntilUnixMs = 18500, Combat = state.Combat! with { ServerTimeMs = 14500, Revision = 3 } }; Changed(state);
Check(!client.CanCastCombatPractice(target, 41) && client.CanCastCombatPractice(scope.Registry.FindController(second)!, 41), "new_authoritative_window_allows_only_current_living_target");
// A fresh cast receives a real authorization; replacing its target before176 must
// invalidate that exact controller even if the UID is reused.
var secondTarget = scope.Registry.FindController(second)!; Check(client.TryCastCombatPractice(secondTarget, 41), "fresh_current_secondary_target_can_cast");
var outgoing2 = await Read(); var cast2 = MobileWorldCodec.DecodeSpellCastRequest(new(outgoing2.Opcode, outgoing2.Payload));
World(MobileWorldCodec.EncodeSpellCastResponse(new(cast2.SpellSerial, 78, 0)));
World(MobileWorldCodec.EncodeSpellStage(195, new(hero, default, new(0, 0, 1), 78, 11075, 1, second, default, cast2.SpellSerial, 0, 0, 0, 1)));
Changed(state with { MissileImpacts = batch with { CastSerial = cast2.SpellSerial, CastInstance = 78, Items = new[] { item1 } } });
scope.Receive(MobileWorldCodec.EncodeRemoveObject(second)); scope.Receive(Create(second));
Reject(() => World(Hurt(item1)), "mobile_combat_impact_authorization_mismatch", "same_uid_replacement_cannot_consume_old_authorization");
Invoke(client, "RetireCombatPractice");
Check(client.CombatPracticeEvents.Count == 0 && !client.CombatDaxumiWindow.Known && !client.CanCastCombatPractice(scope.Registry.FindController(second)!, 41), "scope_retirement_clears_events_and_intent_authority");
Console.WriteLine("FINALPASS " + checks + " production Daxumi client checks");
