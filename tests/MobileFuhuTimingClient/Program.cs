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
Check(!MobileCombatFuhuTimingLaunchOptions.Parse([], true, true, true), "default_false");
Check(MobileCombatFuhuLaunchOptions.Parse(["--mobile-combat-fuhu", "true", "--mobile-combat-fuhu-timing", "true"], true, true), "old_parser_does_not_swallow_exact_new_flag");
Check(MobileCombatFuhuTimingLaunchOptions.Parse(["--mobile-combat-fuhu", "true", "--mobile-combat-fuhu-timing", "true"], true, true, true), "strict_new_flag");
Reject(() => MobileCombatFuhuTimingLaunchOptions.Parse(["--mobile-combat-fuhu-timing", "true"], true, true, false), "mobile_combat_fuhu_timing_profile_conflict", "requires_fuhu");
Reject(() => MobileCombatFuhuTimingLaunchOptions.Parse(["--mobile-combat-fuhu-timing-x", "true"], true, true, true), "mobile_combat_fuhu_timing_flag_invalid", "lookalike_rejected");
Reject(() => MobileCombatFuhuLaunchOptions.Parse(["--mobile-combat-fuhu-extra", "true"], true, true), "mobile_combat_fuhu_flag_invalid", "old_lookalike_still_rejected");
Reject(() => MobileCombatFuhuTimingLaunchOptions.Parse(["--mobile-combat-fuhu-timing", "True"], true, true, true), "mobile_combat_fuhu_timing_boolean_required", "strict_bool");
Check(!Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("CombatFuhuTiming", StringComparison.OrdinalIgnoreCase) &&
      !Encoding.UTF8.GetString(WireJson.Encode(new ResumeRequest())).Contains("CombatFuhuTiming", StringComparison.OrdinalIgnoreCase) &&
      !Encoding.UTF8.GetString(WireJson.Encode(new AuthResult())).Contains("CombatFuhuTiming", StringComparison.OrdinalIgnoreCase), "legacy_json_omits_false");
long clock = 0;
using var client = new MobileBootstrapClient(requireGodotPresentation: true, monotonicMilliseconds: () => clock,
    enableRepeatedPath: true, enableOrdinaryCreature: true, enableEquipmentCrossMap: true, enableNativeClock: true,
    enableManualLevelUp: true, enableStarter261: true, enableCombatPractice: true, enableCombatFuhu: true, enableCombatFuhuTiming: true);
var auth = (AuthRequest)Invoke(client, "PrepareCombatPracticeAuthentication", Op.AuthLogin, new AuthRequest())!;
var resume = (ResumeRequest)Invoke(client, "PrepareCombatPracticeAuthentication", Op.AuthResume, new ResumeRequest())!;
Check(auth.CombatFuhuTiming && resume.CombatFuhuTiming && auth.CombatFuhu && resume.CombatFuhu, "actual_auth_resume_requested");
using var listener = new TcpListener(IPAddress.Loopback, 0); listener.Start(); var accepting = listener.AcceptTcpClientAsync();
Check(await client.Connection.ConnectAsync("127.0.0.1", ((IPEndPoint)listener.LocalEndpoint).Port), "loopback_connected");
using var peer = await accepting; var stream = peer.GetStream();
async Task<WirePacket> Read() { using var timeout = new CancellationTokenSource(3000); return await FrameCodec.ReadAsync(stream, timeout.Token) ?? throw new IOException("closed"); }
var hero = ObjGuid.Create(42, 11); var npc = ObjGuid.Create(28732, 10); var map = InstGuid.Create(1, 8, 1);
var scope = new New_OrdinaryRenderScope(hero, map, 2, OrdinaryAdmissionPolicy.CanonicalCreatureV1, crossMapEntries: true, allowCombatNpc: true);
MobilePacket Create()
{
    var d = MobileOrdinaryDefinitions.ForMap(8, true, includeCombatNpc: true).Single(d => d.SpawnId == npc.Uid);
    var body = new CreatureCreateBody { Locatable = new() { InstanceGuidConsumedDiscarded = map, Position = new(d.X, d.Y, d.Z), Direction = new(-1,0,0), ModelId = d.ModelId, LifeTimeMilliseconds = -1 }, Unit = new() { CharPrototypeId = d.PrototypeId }, Creature = new() { SpawnId = npc.Uid, NameOverride = d.Name } };
    body.Values32[4] = 1; body.Values64[3] = body.Values64[4] = 144;
    return MobileWorldCodec.EncodeCreateObject(new(npc, body), hero);
}
scope.Receive(Create()); var target = scope.Registry.FindController(npc)!;
Field(client, "<Phase>k__BackingField", MobileBootstrapPhase.InMap);
Field(client, "<EnteredMap>k__BackingField", new PlayerEnterMap(hero, map, default, new(0, 0, 1)));
Field(client, "<RepeatedPath>k__BackingField", new MobileRepeatedPathState(hero, default, new(0, 0, 1)));
Field(client, "<OrdinaryScope>k__BackingField", scope); Field(client, "_selectingCharacter", 42u);
Field(client, "<Presentation>k__BackingField", new MobileBootstrapSnapshot(null,true,new MobileHeroPresentation(hero,map,default,1011,"fixture",2,100,100,0,false){Mp=100,MaxMp=100},new Dictionary<ObjGuid,MobileNpcPresentation>()));
var ownerType = typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner", BindingFlags.NonPublic)!;
Field(client, "_worldOwner", Activator.CreateInstance(ownerType, client.InstanceId, 0L, 0L, hero));
foreach (string f in new[] { "_starter261Accepted", "_combatPracticeAccepted", "_combatFuhuAccepted", "_combatHasSpeed" }) Field(client, f, true);
Field(client, "_combatState", MobileCombatPracticeLoadState.Ready);
var state = new OrdinaryCombatState { CharacterId = 42, Generation = 1, Enabled = true, Saved = true, MovementSession = "fuhu-timing-fixture",
    PolicyId = "new-mobile-l2-practice-gs35-v1", CombatNamespace = "new-mobile-practice/gs35-v1", TargetCreationGeneration = 1,
    Learned = new[] { new CombatLearnedSkill(35,1,1), new CombatLearnedSkill(46,1,1) },
    Combat = new ActiveSkillState { CharacterId = 42, Generation = 1, Enabled = true, Saved = true, SkillId = 35, SkillLevel = 1, Gas = 10, MaxGas = 10, ServerTimeMs = 10000, CooldownUntilMs = 10000 } };
Field(client,"_combatLesson",state);
void Changed(OrdinaryCombatState value) => Invoke(client,"ReceiveCombatPracticeControl",new WirePacket(OrdinaryCombatOp.Changed,WireJson.Encode(value)));
void World(MobilePacket value) => Invoke(client,"ReceiveCombatPracticeWorld",value);
Changed(state);
Check(!client.CanUseCombatFuhuTiming && !client.CombatFuhuCastbar.Active,"local_flag_cannot_grant_timing");
Field(client,"_combatFuhuTimingAccepted",true);
Check(client.CanUseCombatFuhuTiming && client.TryCastCombatPractice(target,46),"accepted_saved46_intent");
var request=await Read();var cast=MobileWorldCodec.DecodeSpellCastRequest(new(request.Opcode,request.Payload));
Check(request.Opcode==187&&cast.SpellId==11046&&client.CombatPracticeEvents.Count==0&&!client.CombatFuhuCastbar.Active,"actual187_has_no_predicted_chant");
MobileSpellStage Stage(uint serial,ulong instance,uint duration)=>new(hero,default,new(0,0,1),instance,11046,1,npc,default,serial,0,duration,0,1);
void Emit(ushort op,uint serial,ulong instance,uint duration)=>World(MobileWorldCodec.EncodeSpellStage(op,Stage(serial,instance,duration)));
Reject(()=>Emit(193,cast.SpellSerial,77,633),"mobile_combat_fuhu_timing_owner","193_before_nonzero188_rejected");
World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial,77,0)));
Check(client.CombatPracticeEvents.Count==0&&!client.CombatFuhuCastbar.Active,"188_is_confirmation_not_duration_or_animation");
Reject(()=>Emit(194,cast.SpellSerial,77,0),"mobile_combat_fuhu_timing_order","194_before193_rejected");
Reject(()=>Emit(193,cast.SpellSerial,77,634),"mobile_combat_fuhu_timing_stage","wrong_duration_rejected");
Reject(()=>Emit(193,cast.SpellSerial+1,77,633),"mobile_combat_fuhu_timing_stage","wrong_serial_rejected");
Emit(193,cast.SpellSerial,77,633);
Check(client.CombatPracticeEvents is [{Kind:MobileCombatPracticeEventKind.Chant}]&&client.CombatFuhuCastbar is {Active:true,DurationMs:633,RemainingMs:633},"actual193_only_starts_chant_and_bar");
Reject(()=>Emit(193,cast.SpellSerial,77,633),"mobile_combat_fuhu_timing_order","duplicate193_does_not_restart");
clock=300;Changed(state with{Combat=state.Combat! with{PendingCastId="pending"}});
Check(client.CombatFuhuCastbar.RemainingMs==333,"pending_snapshot_does_not_restart_clock");
clock=633;Check(!client.CombatFuhuCastbar.Active&&!client.TryCastCombatPractice(target,46)&&client.CombatPracticeEvents.Count==1,"elapsed_bar_does_not_authorize_channel_cast_or_release_pending");
Reject(()=>Emit(195,cast.SpellSerial,77,433),"mobile_combat_fuhu_timing_order","195_before194_rejected");
Reject(()=>World(MobileWorldCodec.EncodeUnitHurt(new(npc,hero,2,4,140,11046))),"mobile_combat_fuhu_hurt_before_cast","176_before195_rejected");
scope.ApplyDead(npc,true);
var chant=client.CombatPracticeEvents[0];
Check(MobileFuhuConfirmedCastAdmission.IsCurrentChant(scope,chant,hero.Uid,client.ScopeEpoch,chant.Sequence,chant.Sequence,false),"later_same_creation_death_does_not_block_confirmed193");
Check(!MobileFuhuConfirmedCastAdmission.IsCurrentChant(scope,chant,hero.Uid,client.ScopeEpoch,chant.Sequence,chant.Sequence,true),"caster_dead_cannot_start_animation");
Emit(194,cast.SpellSerial,77,0);
Reject(()=>Emit(194,cast.SpellSerial,77,0),"mobile_combat_fuhu_timing_order","duplicate194_rejected");
Emit(195,cast.SpellSerial,77,433);
Check(client.CombatPracticeEvents.Select(x=>x.Kind).SequenceEqual(new[]{MobileCombatPracticeEventKind.Chant,MobileCombatPracticeEventKind.Channel,MobileCombatPracticeEventKind.Cast})&&!client.CombatFuhuCastbar.Active,"ordered_three_receipts_with_one_chant");
Reject(()=>Emit(195,cast.SpellSerial,77,433),"mobile_combat_fuhu_timing_order","duplicate195_rejected");
World(MobileWorldCodec.EncodeUnitHurt(new(npc,hero,2,4,0,11046)));Changed(state);
Check(client.CombatPracticeEvents.Count==4&&client.CombatPracticeEvents[^1].Kind==MobileCombatPracticeEventKind.Hurt,"actual176_then_terminal_is_not_cancellation");
scope.ApplyDead(npc,false);
Check(client.TryCastCombatPractice(target,46),"next_cast_after_real_terminal");var next=await Read();var c2=MobileWorldCodec.DecodeSpellCastRequest(new(next.Opcode,next.Payload));
World(MobileWorldCodec.EncodeSpellCastResponse(new(c2.SpellSerial,78,0)));Emit(193,c2.SpellSerial,78,633);Changed(state);
Check(client.CombatPracticeEvents[^1].Kind==MobileCombatPracticeEventKind.ChantCancelled&&!client.CombatFuhuCastbar.Active,"authoritative_empty_pending_cancels_before195");
int before=client.CombatPracticeEvents.Count;Changed(state);Check(client.CombatPracticeEvents.Count==before,"duplicate_cancel_snapshot_no_second_stop");
Reject(()=>Emit(194,c2.SpellSerial,78,0),"mobile_combat_fuhu_timing_owner","late_channel_after_cancel_rejected");
Field(client,"_combatFuhuTimingAccepted",false);
Check(client.TryCastCombatPractice(target,46),"legacy_fuhu_remains_available");var legacy=await Read();var lc=MobileWorldCodec.DecodeSpellCastRequest(new(legacy.Opcode,legacy.Payload));
World(MobileWorldCodec.EncodeSpellCastResponse(new(lc.SpellSerial,79,0)));
Reject(()=>Emit(193,lc.SpellSerial,79,633),"mobile_combat_fuhu_timing_capability","unnegotiated193_rejected");Emit(195,lc.SpellSerial,79,0);
Check(client.CombatPracticeEvents[^1].Kind==MobileCombatPracticeEventKind.Cast&&!client.CombatFuhuCastbar.Active,"legacy195_cast_only_preserved");Changed(state);
Field(client,"_combatFuhuTimingAccepted",true);
Check(client.TryCastCombatPractice(target,46),"current_cast_before_replacement");var last=await Read();var cr=MobileWorldCodec.DecodeSpellCastRequest(new(last.Opcode,last.Payload));
World(MobileWorldCodec.EncodeSpellCastResponse(new(cr.SpellSerial,80,0)));Emit(193,cr.SpellSerial,80,633);var oldChant=client.CombatPracticeEvents[^1];
scope.Receive(MobileWorldCodec.EncodeRemoveObject(npc));scope.Receive(Create());
Check(!client.CombatFuhuCastbar.Active,"replacement_hides_old_bar");
Check(!MobileFuhuConfirmedCastAdmission.IsCurrentChant(scope,oldChant,hero.Uid,client.ScopeEpoch,oldChant.Sequence,oldChant.Sequence,false),"same_uid_replacement_rejects_old_chant");
Reject(()=>Emit(194,cr.SpellSerial,80,0),"mobile_combat_target_owner","replaced_target_cannot_advance_stage");
Invoke(client,"RetireCombatPractice");
Check(client.CombatPracticeEvents.Count==0&&!client.CombatFuhuCastbar.Active,"scope_retirement_clears_bar_and_receipts");
Console.WriteLine($"FINALPASS {checks} actual production receiver and admission checks; inbound samples synthetic; no Godot rendering");
