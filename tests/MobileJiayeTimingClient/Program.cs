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
Check(!MobileCombatJiayeTimingLaunchOptions.Parse([], true, true, true), "default_false");
Check(MobileCombatJiayeTimingLaunchOptions.Parse(["--mobile-combat-jiaye-timing", "true"], true, true, true), "independent_no_Luohan_or_Fuhu_timing_dependency");
Reject(() => MobileCombatJiayeTimingLaunchOptions.Parse(["--mobile-combat-jiaye-timing", "true"], true, false, true), "mobile_combat_jiaye_timing_profile_conflict", "requires_practice");
Reject(() => MobileCombatJiayeTimingLaunchOptions.Parse(["--mobile-combat-jiaye-timing", "true"], true, true, false), "mobile_combat_jiaye_timing_profile_conflict", "requires_second");
Reject(() => MobileCombatJiayeTimingLaunchOptions.Parse(["--mobile-combat-jiaye-timing-x", "true"], true, true, true), "mobile_combat_jiaye_timing_flag_invalid", "lookalike_rejected");
Reject(() => MobileCombatJiayeTimingLaunchOptions.Parse(["--mobile-combat-jiaye-timing", "True"], true, true, true), "mobile_combat_jiaye_timing_boolean_required", "strict_bool");
Check(!Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("CombatJiayeTiming", StringComparison.OrdinalIgnoreCase) &&
      !Encoding.UTF8.GetString(WireJson.Encode(new ResumeRequest())).Contains("CombatJiayeTiming", StringComparison.OrdinalIgnoreCase) &&
      !Encoding.UTF8.GetString(WireJson.Encode(new AuthResult())).Contains("CombatJiayeTiming", StringComparison.OrdinalIgnoreCase), "legacy_json_omits_false");
long clock = 0;
using var client = new MobileBootstrapClient(requireGodotPresentation: true, monotonicMilliseconds: () => clock,
    enableRepeatedPath: true, enableOrdinaryCreature: true, enableEquipmentCrossMap: true, enableNativeClock: true,
    enableManualLevelUp: true, enableStarter261: true, enableCombatPractice: true, enableCombatSecond: true, enableCombatJiayeTiming: true);
var auth = (AuthRequest)Invoke(client, "PrepareCombatPracticeAuthentication", Op.AuthLogin, new AuthRequest())!;
var resume = (ResumeRequest)Invoke(client, "PrepareCombatPracticeAuthentication", Op.AuthResume, new ResumeRequest())!;
Check(auth.CombatJiayeTiming && resume.CombatJiayeTiming && auth.CombatSecond && resume.CombatSecond && !auth.CombatLuohanTiming && !auth.CombatFuhuTiming && !auth.CombatFuhu, "actual_auth_resume_requested");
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
foreach (string f in new[] { "_starter261Accepted", "_combatPracticeAccepted", "_combatSecondAccepted", "_combatHasSpeed" }) Field(client, f, true);
Field(client, "_combatState", MobileCombatPracticeLoadState.Ready);
var state = new OrdinaryCombatState { CharacterId = 42, Generation = 1, Enabled = true, Saved = true, MovementSession = "jiaye-timing-fixture",
    PolicyId = "new-mobile-l2-practice-gs35-v1", CombatNamespace = "new-mobile-practice/gs35-v1", TargetCreationGeneration = 1,
    Learned = new[] { new CombatLearnedSkill(35,1,1), new CombatLearnedSkill(36,1,1) },
    Combat = new ActiveSkillState { CharacterId = 42, Generation = 1, Enabled = true, Saved = true, SkillId = 35, SkillLevel = 1, Gas = 10, MaxGas = 10, ServerTimeMs = 10000, CooldownUntilMs = 10000 } };
Field(client,"_combatLesson",state);
void Changed(OrdinaryCombatState value) => Invoke(client,"ReceiveCombatPracticeControl",new WirePacket(OrdinaryCombatOp.Changed,WireJson.Encode(value)));
void World(MobilePacket value) => Invoke(client,"ReceiveCombatPracticeWorld",value);
Changed(state);
Check(!client.CanUseCombatJiayeTiming,"local_flag_cannot_grant_timing");
Field(client,"_combatJiayeTimingAccepted",true);
Field(client,"_combatSecondAccepted",false);
Check(!client.CanUseCombatJiayeTiming,"child_acceptance_does_not_grant_parent_Second");
Field(client,"_combatSecondAccepted",true);
Check(client.CanUseCombatJiayeTiming&&!client.CanUseCombatLuohanTiming&&!client.CanUseCombatFuhuTiming&&!client.CanUseCombatFuhu&&client.TryCastCombatPractice(target,36),"accepted36_without_Luohan_or_Fuhu_timing");
var request=await Read();var cast=MobileWorldCodec.DecodeSpellCastRequest(new(request.Opcode,request.Payload));
Check(request.Opcode==187&&cast.SpellId==11070&&client.CombatPracticeEvents.Count==0,"actual187_has_no_predicted_chant");
MobileSpellStage Stage(uint serial,ulong instance,uint duration)=>new(hero,default,new(0,0,1),instance,11070,1,npc,default,serial,0,duration,0,1);
void Emit(ushort op,uint serial,ulong instance,uint duration)=>World(MobileWorldCodec.EncodeSpellStage(op,Stage(serial,instance,duration)));
Reject(()=>Emit(193,cast.SpellSerial,77,0),"mobile_combat_jiaye_timing_owner","193_before_nonzero188_rejected");
World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial,77,0)));
Reject(()=>World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial,77,0))),"mobile_combat_cast_response","duplicate188_rejected");
Check(client.CombatPracticeEvents.Count==0,"188_does_not_start_action");
Reject(()=>Emit(194,cast.SpellSerial,77,166),"mobile_combat_jiaye_timing_order","194_before193_rejected");
Reject(()=>Emit(193,cast.SpellSerial,77,1),"mobile_combat_jiaye_timing_stage","wrong193_duration_rejected");
Reject(()=>Emit(193,cast.SpellSerial+1,77,0),"mobile_combat_jiaye_timing_stage","wrong_serial_rejected");
Emit(193,cast.SpellSerial,77,0);
Check(client.CombatPracticeEvents is [{Kind:MobileCombatPracticeEventKind.Chant}]&&!client.CombatFuhuCastbar.Active,"actual193_action_only_no_zero_duration_bar");
Reject(()=>Emit(193,cast.SpellSerial,77,0),"mobile_combat_jiaye_timing_order","duplicate193_does_not_restart");
Reject(()=>Emit(195,cast.SpellSerial,77,300),"mobile_combat_jiaye_timing_order","195_before194_rejected");
Emit(194,cast.SpellSerial,77,166);
Reject(()=>Emit(194,cast.SpellSerial,77,166),"mobile_combat_jiaye_timing_order","duplicate194_rejected");
Changed(state with{Combat=state.Combat! with{PendingCastId="pending"}});clock=166;
Check(client.CombatPracticeEvents.Count==2&&!client.TryCastCombatPractice(target,36),"local166_elapsed_does_not_synthesize195_or_release_pending");
Reject(()=>World(MobileWorldCodec.EncodeUnitHurt(new(npc,hero,2,0,144,11070))),"mobile_combat_jiaye_hurt_before_cast","even_zero_damage176_before195_rejected");
scope.ApplyDead(npc,true);Emit(195,cast.SpellSerial,77,300);
Check(client.CombatPracticeEvents.Select(e=>e.Kind).SequenceEqual(new[]{MobileCombatPracticeEventKind.Chant,MobileCombatPracticeEventKind.Channel,MobileCombatPracticeEventKind.Cast}),"same_creation_dead_still_accepts_confirmed_stages");
Reject(()=>Emit(195,cast.SpellSerial,77,300),"mobile_combat_jiaye_timing_order","duplicate195_rejected");
World(MobileWorldCodec.EncodeUnitHurt(new(npc,hero,2,0,144,11070)));Changed(state);
Check(client.CombatPracticeEvents.Count==4&&client.CombatPracticeEvents[^1] is {Kind:MobileCombatPracticeEventKind.Hurt,Damage:0},"actual_zero_damage176_terminal_is_not_cancellation");
scope.ApplyDead(npc,false);
Check(client.TryCastCombatPractice(target,36),"next_cast_after_real_terminal");var next=await Read();var c2=MobileWorldCodec.DecodeSpellCastRequest(new(next.Opcode,next.Payload));
World(MobileWorldCodec.EncodeSpellCastResponse(new(c2.SpellSerial,78,0)));Emit(193,c2.SpellSerial,78,0);Emit(194,c2.SpellSerial,78,166);Emit(195,c2.SpellSerial,78,300);Changed(state);
Check(client.CombatPracticeEvents[^1].Kind==MobileCombatPracticeEventKind.ChantCancelled,"authoritative_empty_pending_after195_before_first176_cancels");
int before=client.CombatPracticeEvents.Count;Changed(state);Check(client.CombatPracticeEvents.Count==before,"duplicate_terminal_no_second_cancel");
Reject(()=>Emit(195,c2.SpellSerial,78,300),"mobile_combat_jiaye_timing_owner","late195_after_cancel_rejected");
Field(client,"_combatJiayeTimingAccepted",false);
Check(client.TryCastCombatPractice(target,36),"legacy36_remains_available");var legacy=await Read();var lc=MobileWorldCodec.DecodeSpellCastRequest(new(legacy.Opcode,legacy.Payload));
World(MobileWorldCodec.EncodeSpellCastResponse(new(lc.SpellSerial,79,0)));
Reject(()=>Emit(193,lc.SpellSerial,79,0),"mobile_combat_jiaye_timing_capability","unnegotiated193_rejected");Emit(195,lc.SpellSerial,79,0);
Check(client.CombatPracticeEvents[^1].Kind==MobileCombatPracticeEventKind.Cast,"legacy195_cast_only_preserved");Changed(state);
Field(client,"_combatJiayeTimingAccepted",true);
Check(client.TryCastCombatPractice(target,36),"current_cast_before_replacement");var last=await Read();var cr=MobileWorldCodec.DecodeSpellCastRequest(new(last.Opcode,last.Payload));
World(MobileWorldCodec.EncodeSpellCastResponse(new(cr.SpellSerial,80,0)));Emit(193,cr.SpellSerial,80,0);
scope.Receive(MobileWorldCodec.EncodeRemoveObject(npc));scope.Receive(Create());
Reject(()=>Emit(194,cr.SpellSerial,80,166),"mobile_combat_target_owner","replacement_cannot_inherit_old_chant");
Invoke(client,"RetireCombatPractice");Check(client.CombatPracticeEvents.Count==0&&!client.CombatFuhuCastbar.Active,"scope_retirement_clears_receipts");
Console.WriteLine($"FINALPASS {checks} actual production receiver checks; synthetic inbound samples; no Godot rendering");
