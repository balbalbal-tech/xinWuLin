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
Check(!MobileCombatLuohanStopLaunchOptions.Parse([],true,true,true),"default_false");
Check(MobileCombatLuohanStopLaunchOptions.Parse(["--mobile-combat-luohan-stop","true"],true,true,true),"strict_flag_enabled");
Reject(()=>MobileCombatLuohanStopLaunchOptions.Parse(["--mobile-combat-luohan-stop","true"],true,true,false),"mobile_combat_luohan_stop_profile_conflict","requires_timing");
Reject(()=>MobileCombatLuohanStopLaunchOptions.Parse(["--mobile-combat-luohan-stop","true"],true,false,true),"mobile_combat_luohan_stop_profile_conflict","requires_practice");
Reject(()=>MobileCombatLuohanStopLaunchOptions.Parse(["--mobile-combat-luohan-stop-extra","true"],true,true,true),"mobile_combat_luohan_stop_flag_invalid","lookalike_rejected");
Reject(()=>MobileCombatLuohanStopLaunchOptions.Parse(["--mobile-combat-luohan-stop","True"],true,true,true),"mobile_combat_luohan_stop_boolean_required","strict_bool");
Check(!Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("CombatLuohanStop",StringComparison.OrdinalIgnoreCase)&&
 !Encoding.UTF8.GetString(WireJson.Encode(new ResumeRequest())).Contains("CombatLuohanStop",StringComparison.OrdinalIgnoreCase)&&
 !Encoding.UTF8.GetString(WireJson.Encode(new AuthResult())).Contains("CombatLuohanStop",StringComparison.OrdinalIgnoreCase),"legacy_json_omits_false");
long clock = 0;
using var client = new MobileBootstrapClient(requireGodotPresentation: true, monotonicMilliseconds: () => clock,
    enableRepeatedPath: true, enableOrdinaryCreature: true, enableEquipmentCrossMap: true, enableNativeClock: true,
    enableManualLevelUp: true, enableStarter261: true, enableCombatPractice: true, enableCombatLuohanTiming: true, enableCombatLuohanStop: true);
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
foreach (string f in new[] { "_starter261Accepted", "_combatPracticeAccepted", "_combatHasSpeed" }) Field(client, f, true);
Field(client, "_combatState", MobileCombatPracticeLoadState.Ready);
var state = new OrdinaryCombatState { CharacterId = 42, Generation = 1, Enabled = true, Saved = true, MovementSession = "luohan-stop-fixture",
    PolicyId = "new-mobile-l2-practice-gs35-v1", CombatNamespace = "new-mobile-practice/gs35-v1", TargetCreationGeneration = 1,
    Learned = new[] { new CombatLearnedSkill(35,1,1) },
    Combat = new ActiveSkillState { CharacterId = 42, Generation = 1, Enabled = true, Saved = true, SkillId = 35, SkillLevel = 1, Gas = 10, MaxGas = 10, ServerTimeMs = 10000, CooldownUntilMs = 10000 } };
Field(client,"_combatLesson",state);
void Changed(OrdinaryCombatState value) => Invoke(client,"ReceiveCombatPracticeControl",new WirePacket(OrdinaryCombatOp.Changed,WireJson.Encode(value)));
void World(MobilePacket value) => Invoke(client,"ReceiveCombatPracticeWorld",value);
Changed(state);
var auth=(AuthRequest)Invoke(client,"PrepareCombatLuohanStopAuthentication",Op.AuthLogin,new AuthRequest())!;
var resume=(ResumeRequest)Invoke(client,"PrepareCombatLuohanStopAuthentication",Op.AuthResume,new ResumeRequest())!;
Check(auth.CombatLuohanStop&&resume.CombatLuohanStop&&!auth.RemoteCombatPreview,"auth_resume_independent_of_remote");
Field(client,"_combatLuohanTimingAccepted",true);
Check(!client.CanUseCombatLuohanStop,"local_flag_not_acceptance");Field(client,"_combatLuohanStopAccepted",true);
Check(client.CanUseCombatLuohanStop,"accepted_stop_capability");
async Task<MobileSpellCastRequest> Cast()
{
 Check(client.TryCastCombatPractice(target,35),"actual187_submitted");
 var p=await Read();Check(p.Opcode==187,"original187_wire");return MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode,p.Payload));
}
void Stage(ushort op,MobileSpellCastRequest c,ulong instance,uint duration)=>World(MobileWorldCodec.EncodeSpellStage(op,new(hero,default,new(0,0,1),instance,11069,1,npc,default,c.SpellSerial,0,duration,0,1)));
void Accept(MobileSpellCastRequest c,ulong instance)
{ World(MobileWorldCodec.EncodeSpellCastResponse(new(c.SpellSerial,instance,0)));Stage(193,c,instance,0);Stage(194,c,instance,166); }
MobileSpellStop Stop(MobileSpellCastRequest c,ulong instance,bool cancelled=false)=>new(hero,new(123,0,456),new(-1,0,0),instance,11069,1,npc,default,c.SpellSerial,0,cancelled,0);
void Receive(MobileSpellStop stop)=>Invoke(client,"HandleWorld",MobileWorldCodec.EncodeSpellStop(stop));
var first=await Cast();Changed(state);Check(!client.TryCastCombatPractice(target,35),"empty_state_before188_cannot_release_request");
Accept(first,77);Changed(state);
Check(client.CombatPracticeEvents.All(e=>e.Kind!=MobileCombatPracticeEventKind.ChantCancelled)&&!client.TryCastCombatPractice(target,35),"empty_state_after193_cannot_infer_stop");
Stage(195,first,77,300);World(MobileWorldCodec.EncodeUnitHurt(new(npc,hero,1,90,54,11069)));Changed(state);
Check(!client.TryCastCombatPractice(target,35),"hit_and_empty_state_still_wait_actual197");
var heroBefore=client.Presentation.Hero;var motionBefore=client.RepeatedPath!.Motion;
Receive(Stop(first,77,true));
Check(client.CombatPracticeEvents[^1] is {Kind:MobileCombatPracticeEventKind.Stop,IsCanceled:true,InterruptBy:0,CastSerial:var sn,CastInstance:77}&&sn==first.SpellSerial,"actual197_after_hit_emits_exact_cancelled_root");
Check(ReferenceEquals(client.CombatPracticeEvents[^1].CasterCreation,heroBefore)&&client.CombatPracticeEvents.Any(e=>e.Kind==MobileCombatPracticeEventKind.Hurt),"stop_keeps_caster_proof_and_confirmed_hit");
Check(ReferenceEquals(client.Presentation.Hero,heroBefore)&&client.RepeatedPath.Motion==motionBefore,"Hero197_does_not_apply_position_direction_or_movement");
Check(client.CombatPractice.State==MobileCombatPracticeLoadState.Loading&&!client.TryCastCombatPractice(target,35),"stop_alone_does_not_grant_readiness");
int count=client.CombatPracticeEvents.Count;Receive(Stop(first,77,true));Check(client.CombatPracticeEvents.Count==count,"duplicate197_inert");Changed(state);
var second=await Cast();Receive(Stop(first,77));Check(!client.TryCastCombatPractice(target,35),"old197_cannot_clear_new_pre188_request");
World(MobileWorldCodec.EncodeSpellCastResponse(new(second.SpellSerial,0,1)));Check(client.CombatPractice.State==MobileCombatPracticeLoadState.Error,"matched188_rejection_needs_no197");Changed(state);
var third=await Cast();Accept(third,79);
Reject(()=>Receive(Stop(third,80)),"mobile_luohan_stop_owner","wrong_instance_rejected");
Reject(()=>Receive(Stop(third,79) with{SpellSerial=third.SpellSerial+1}),"mobile_luohan_stop_owner","future_serial_rejected");
Stage(195,third,79,300);World(MobileWorldCodec.EncodeUnitHurt(new(npc,hero,2,0,144,11069)));Receive(Stop(third,79));
Check(client.CombatPracticeEvents[^1] is {Kind:MobileCombatPracticeEventKind.Stop,IsCanceled:false}&&client.CombatPracticeEvents[^2] is{Kind:MobileCombatPracticeEventKind.Hurt,Damage:0},"zero_damage_actual176_then_normal197");Changed(state);
var fourth=await Cast();Accept(fourth,80);var captured=target.CreationIdentity;
scope.Receive(MobileWorldCodec.EncodeRemoveObject(npc));scope.Receive(Create());var replacement=scope.Registry.FindController(npc)!;
Check(!ReferenceEquals(replacement,target)&&!ReferenceEquals(replacement.CreationIdentity,captured),"target_recreated_with_new_identity");
Receive(Stop(fourth,80));Check(ReferenceEquals(client.CombatPracticeEvents[^1].Target,target)&&ReferenceEquals(client.CombatPracticeEvents[^1].TargetCreation,captured),"197_retires_held_target_without_rebinding_replacement");
var stopped=client.CombatPracticeEvents[^1];var visual=new Jianxia2.Client.Business.AdventureView();visual.Configure(client,stopped);
visual.Observe(client,stopped with{CastSerial=stopped.CastSerial+1});Check(visual.Visual.Stops==0&&visual.ActiveCast==42,"actual_visual_method_wrong_root_keeps_action");
visual.Observe(client,stopped with{CasterCreation=new object()});Check(visual.Visual.Stops==0,"actual_visual_method_wrong_Hero_creation_ignored");
visual.Observe(client,stopped);Check(visual.Visual.Stops==1&&visual.Visual.StoppedCast==42&&visual.Visual.ConfirmedTailCount==1&&visual.ActiveCast==0,"actual_visual_method_retires_chant_only_with_retired_target");
visual.Observe(client,stopped);Check(visual.Visual.Stops==1,"actual_visual_duplicate_does_not_stop_again");
Changed(state);target=replacement;
Field(client,"_combatLuohanStopAccepted",false);var legacy=await Cast();Accept(legacy,81);Stage(195,legacy,81,300);Changed(state);
Check(client.CombatPracticeEvents[^1].Kind==MobileCombatPracticeEventKind.ChantCancelled,"old_timing_peer_keeps_empty_state_cancel_adapter");
Field(client,"_combatLuohanStopAccepted",true);var fifth=await Cast();Accept(fifth,82);Invoke(client,"RetireCombatPractice");
Receive(Stop(fifth,82,true));Check(client.CombatPracticeEvents.Count==0,"retired_root_late197_does_not_recreate_receipt");
Console.WriteLine($"FINALPASS {checks} actual production receiver checks; synthetic inbound samples; no Host or GUI rendering");
