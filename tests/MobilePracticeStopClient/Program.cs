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
Check(!MobileCombatJiayeStopLaunchOptions.Parse([],true,true,true)&&!MobileCombatFuhuStopLaunchOptions.Parse([],true,true,true),"both_stop_flags_default_false");
foreach (var name in new[]{"jiaye","fuhu"})
{
 Func<string[],bool,bool,bool,bool> parse = name=="jiaye" ? MobileCombatJiayeStopLaunchOptions.Parse : MobileCombatFuhuStopLaunchOptions.Parse;
 string flag="--mobile-combat-"+name+"-stop", code="mobile_combat_"+name+"_stop";
 Check(parse([flag,"true"],true,true,true),name+"_enabled");
 Reject(()=>parse([flag,"true"],true,true,false),code+"_profile_conflict",name+"_own_timing_required");
 Reject(()=>parse([flag+"-extra","true"],true,true,true),code+"_flag_invalid",name+"_lookalike_rejected");
 Reject(()=>parse([flag,"True"],true,true,true),code+"_boolean_required",name+"_strict_bool");
}
string[] paired=["--mobile-combat-fuhu","true","--mobile-combat-fuhu-timing","true","--mobile-combat-fuhu-stop","true"];
Check(MobileCombatFuhuLaunchOptions.Parse(paired,true,true)&&MobileCombatFuhuTimingLaunchOptions.Parse(paired,true,true,true)&&MobileCombatFuhuStopLaunchOptions.Parse(paired,true,true,true),"fuhu_original_timing_stop_exact_prefixes");
Check(!Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("Stop",StringComparison.OrdinalIgnoreCase)&&
 !Encoding.UTF8.GetString(WireJson.Encode(new ResumeRequest())).Contains("Stop",StringComparison.OrdinalIgnoreCase)&&
 !Encoding.UTF8.GetString(WireJson.Encode(new AuthResult())).Contains("Stop",StringComparison.OrdinalIgnoreCase),"legacy_json_omits_false_stop_caps");
using(var onlyJiaye=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatSecond:true,enableCombatJiayeTiming:true,enableCombatJiayeStop:true))
 Check(onlyJiaye.EnableCombatJiayeStop&&!onlyJiaye.EnableCombatLuohanStop&&!onlyJiaye.EnableCombatFuhuStop&&!onlyJiaye.EnableRemoteCombatPreview,"jiaye_independent_of_other_stop_and_remote");
using(var onlyFuhu=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatFuhu:true,enableCombatFuhuTiming:true,enableCombatFuhuStop:true))
 Check(onlyFuhu.EnableCombatFuhuStop&&!onlyFuhu.EnableCombatLuohanStop&&!onlyFuhu.EnableCombatJiayeStop&&!onlyFuhu.EnableRemoteCombatPreview,"fuhu_independent_of_other_stop_and_remote");
long clock = 0;
using var client = new MobileBootstrapClient(requireGodotPresentation: true, monotonicMilliseconds: () => clock,
    enableRepeatedPath: true, enableOrdinaryCreature: true, enableEquipmentCrossMap: true, enableNativeClock: true,
    enableManualLevelUp: true, enableStarter261: true, enableCombatPractice: true, enableCombatLuohanTiming: true, enableCombatLuohanStop: true,
    enableCombatSecond: true, enableCombatJiayeTiming: true, enableCombatJiayeStop: true,
    enableCombatFuhu: true, enableCombatFuhuTiming: true, enableCombatFuhuStop: true);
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
foreach (string f in new[] { "_starter261Accepted", "_combatPracticeAccepted", "_combatHasSpeed", "_combatSecondAccepted", "_combatFuhuAccepted", "_combatLuohanTimingAccepted", "_combatJiayeTimingAccepted", "_combatFuhuTimingAccepted" }) Field(client, f, true);
Field(client, "_combatState", MobileCombatPracticeLoadState.Ready);
var state = new OrdinaryCombatState { CharacterId = 42, Generation = 1, Enabled = true, Saved = true, MovementSession = "luohan-stop-fixture",
    PolicyId = "new-mobile-l2-practice-gs35-v1", CombatNamespace = "new-mobile-practice/gs35-v1", TargetCreationGeneration = 1,
    Learned = new[] { new CombatLearnedSkill(35,1,1), new CombatLearnedSkill(36,1,1), new CombatLearnedSkill(46,1,1) },
    Combat = new ActiveSkillState { CharacterId = 42, Generation = 1, Enabled = true, Saved = true, SkillId = 35, SkillLevel = 1, Gas = 10, MaxGas = 10, ServerTimeMs = 10000, CooldownUntilMs = 10000 } };
Field(client,"_combatLesson",state);
void Changed(OrdinaryCombatState value) => Invoke(client,"ReceiveCombatPracticeControl",new WirePacket(OrdinaryCombatOp.Changed,WireJson.Encode(value)));
void World(MobilePacket value) => Invoke(client,"ReceiveCombatPracticeWorld",value);
Changed(state);
var auth=(AuthRequest)Invoke(client,"PrepareCombatLuohanStopAuthentication",Op.AuthLogin,new AuthRequest())!;
var resume=(ResumeRequest)Invoke(client,"PrepareCombatLuohanStopAuthentication",Op.AuthResume,new ResumeRequest())!;
Check(auth.CombatJiayeStop&&auth.CombatFuhuStop&&resume.CombatJiayeStop&&resume.CombatFuhuStop&&!auth.RemoteCombatPreview,"auth_resume_caps_without_remote");
Check(!client.CanUseCombatJiayeStop&&!client.CanUseCombatFuhuStop,"flags_are_not_acceptance");
foreach(string f in new[]{"_combatLuohanStopAccepted","_combatJiayeStopAccepted","_combatFuhuStopAccepted"}) Field(client,f,true);
Check(client.CanUseCombatLuohanStop&&client.CanUseCombatJiayeStop&&client.CanUseCombatFuhuStop,"three_independent_acceptances");
uint Display(int root)=>root switch{35=>11069,36=>11070,46=>11046,_=>throw new Exception()};
async Task<MobileSpellCastRequest> Cast(int root)
{
 Check(client.TryCastCombatPractice(target,root),"actual187_root"+root);
 var p=await Read();var c=MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode,p.Payload));
 Check(p.Opcode==187&&c.SpellId==Display(root),"original187_display"+root);return c;
}
void Stage(ushort op,MobileSpellCastRequest c,ulong instance,uint duration)=>World(MobileWorldCodec.EncodeSpellStage(op,new(hero,default,new(0,0,1),instance,(uint)c.SpellId,1,npc,default,c.SpellSerial,0,duration,0,1)));
void Accept(MobileSpellCastRequest c,ulong instance)
{World(MobileWorldCodec.EncodeSpellCastResponse(new(c.SpellSerial,instance,0)));Stage(193,c,instance,c.SpellId==11046?633u:0u);}
MobileSpellStop Stop(MobileSpellCastRequest c,ulong instance,bool cancelled=false)=>new(hero,new(123,0,456),new(-1,0,0),instance,(uint)c.SpellId,1,npc,default,c.SpellSerial,0,cancelled,0);
void Receive(MobileSpellStop stop)=>Invoke(client,"HandleWorld",MobileWorldCodec.EncodeSpellStop(stop));
void Visual(MobileCombatPracticeEvent stopped,int root)
{
 var v=new Jianxia2.Client.Business.AdventureView();v.Configure(client,stopped);
 var selected=root==36?v.Jiaye:root==46?v.Fuhu:v.Visual;
 v.Observe(client,stopped with{CasterCreation=new object()});Check(selected.Stops==0,"wrong_Hero_creation_keeps_root"+root);
 v.Observe(client,stopped);Check(selected.Stops==1&&selected.StoppedCast==42&&selected.ConfirmedTailCount==1&&v.ActiveCast==0,"actual_visual_selects_animation_only_root"+root);
}
// 35 regression, then cross-skill old197 while36 still awaits188.
var first=await Cast(35);Accept(first,77);Receive(Stop(first,77,true));Visual(client.CombatPracticeEvents[^1],35);Changed(state);
var jiaye=await Cast(36);Changed(state);Receive(Stop(first,77));
Check(!client.TryCastCombatPractice(target,36),"old35_stop_and_empty2435_cannot_release_new36_pre188");
Accept(jiaye,78);Stage(194,jiaye,78,166);Stage(195,jiaye,78,300);Changed(state);
Check(!client.TryCastCombatPractice(target,36)&&client.CombatPracticeEvents[^1].Kind==MobileCombatPracticeEventKind.Cast,"36_after195_waits197_not_empty2435");
var pose=client.Presentation.Hero;var motion=client.RepeatedPath!.Motion;
Receive(Stop(jiaye,78,true));
Check(client.CombatPracticeEvents[^1] is{Kind:MobileCombatPracticeEventKind.Stop,SkillId:11070,IsCanceled:true,InterruptBy:0}&&client.CombatPractice.State==MobileCombatPracticeLoadState.Loading,"36_real_cancel197_then_loading");
Check(ReferenceEquals(pose,client.Presentation.Hero)&&motion==client.RepeatedPath.Motion,"Hero_pose_motion_unchanged");
Visual(client.CombatPracticeEvents[^1],36);Changed(state);
// 46 cancellation during633 chant, then normal single impact and retired target.
var fuhu=await Cast(46);Accept(fuhu,79);Changed(state);
Check(client.CombatFuhuCastbar is{Active:true,DurationMs:633}&&!client.TryCastCombatPractice(target,46),"46_bar_and_pending_survive_empty2435");
Receive(Stop(fuhu,79,true));Check(!client.CombatFuhuCastbar.Active&&client.CombatPracticeEvents[^1].IsCanceled,"46_cancel197_retires_bar");Visual(client.CombatPracticeEvents[^1],46);Changed(state);
var normal=await Cast(46);Accept(normal,80);Stage(194,normal,80,0);Stage(195,normal,80,433);
World(MobileWorldCodec.EncodeUnitHurt(new(npc,hero,1,144,0,11046)));Changed(state);
Check(!client.TryCastCombatPractice(target,46)&&client.CombatPracticeEvents[^1] is{Kind:MobileCombatPracticeEventKind.Hurt,Damage:144,FinalHp:0},"46_single_lethal_actual176_waits197");
Reject(()=>Receive(Stop(normal,81)),"mobile_fuhu_stop_owner","46_wrong_instance_not_stop");
var original=target;scope.Receive(MobileWorldCodec.EncodeRemoveObject(npc));scope.Receive(Create());target=scope.Registry.FindController(npc)!;
Receive(Stop(normal,80));Check(ReferenceEquals(client.CombatPracticeEvents[^1].Target,original)&&client.CombatPracticeEvents[^1] is{IsCanceled:false,SkillId:11046},"46_197_closes_held_target_not_replacement");
Visual(client.CombatPracticeEvents[^1],46);int count=client.CombatPracticeEvents.Count;Receive(Stop(normal,80));Check(count==client.CombatPracticeEvents.Count,"duplicate197_inert");Changed(state);
// Legacy own-timing behavior remains, independent from new caps of other roots.
foreach(int root in new[]{36,46})
{
 Field(client,root==36?"_combatJiayeStopAccepted":"_combatFuhuStopAccepted",false);
 var legacy=await Cast(root);Accept(legacy,90+(ulong)root);
 if(root==36){Stage(194,legacy,126,166);Stage(195,legacy,126,300);}
 Changed(state);Check(client.CombatPracticeEvents[^1].Kind==MobileCombatPracticeEventKind.ChantCancelled,"legacy_empty2435_adapter_root"+root);
}
// Exact production Fuhu renderer, with explicit engine/audio resource doubles.
var fence=new Jianxia2.Client.SkillVisual.SkillVisualFence(42,1,0);
var renderer=new Jianxia2.Client.SkillVisual.Fuhu.FuhuUnityVisuals();
var caster=new Jianxia2.Client.World.ActorView{EntityId=42};var victim=new Jianxia2.Client.World.ActorView{EntityId=28732,ModelPath=Jianxia2.Client.SkillVisual.HumanoidImpactTargets.Model};
Check(renderer.Activate(fence)&&renderer.PlayChant(fence,1,1,caster,victim)&&renderer.PlayImpact(fence,1,2,caster,victim),"actual_fuhu_renderer_creates_confirmed_audio_double");
var animation=caster.Children.OfType<Jianxia2.Client.SkillVisual.Fuhu.FuhuSourceAnimation>().Single();
var sound=renderer.Children.OfType<Godot.AudioStreamPlayer>().Single();
renderer.RetireChant(fence with{SelectionEpoch=2},1);Check(!animation.Stopped&&sound.Playing,"wrong_fence_keeps_animation_and_audio");
renderer.RetireChant(fence,1);Check(animation.Stopped&&sound.Playing&&!sound.Stopped&&renderer.RemoteActiveCount==1,"actual_owner_core_retires_animation_preserves_bwqC_tail");
sound.FinishNow();Check(renderer.RemoteActiveCount==0,"confirmed_audio_natural_completion");
Console.WriteLine($"FINALPASS {checks} actual receivers/visual methods; synthetic inbound and engine resources; no Host or GUI");
