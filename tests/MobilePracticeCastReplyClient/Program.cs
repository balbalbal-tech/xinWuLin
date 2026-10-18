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
long clock = 0;
using var client = new MobileBootstrapClient(requireGodotPresentation: true, monotonicMilliseconds: () => clock,
    enableRepeatedPath: true, enableOrdinaryCreature: true, enableEquipmentCrossMap: true, enableNativeClock: true,
    enableManualLevelUp: true, enableStarter261: true, enableCombatPractice: true, enableCombatLuohanTiming: true, enableCombatSecond: true, enableCombatJiayeTiming: true, enableCombatFuhu: true, enableCombatFuhuTiming: true);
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
foreach (string f in new[] { "_starter261Accepted", "_combatPracticeAccepted", "_combatHasSpeed", "_combatLuohanTimingAccepted", "_combatSecondAccepted", "_combatJiayeTimingAccepted", "_combatFuhuAccepted", "_combatFuhuTimingAccepted" }) Field(client, f, true);
Field(client, "_combatState", MobileCombatPracticeLoadState.Ready);
var state = new OrdinaryCombatState { CharacterId = 42, Generation = 1, Enabled = true, Saved = true, MovementSession = "luohan-timing-fixture",
    PolicyId = "new-mobile-l2-practice-gs35-v1", CombatNamespace = "new-mobile-practice/gs35-v1", TargetCreationGeneration = 1,
    Learned = new[] { new CombatLearnedSkill(35,1,1), new CombatLearnedSkill(36,1,1), new CombatLearnedSkill(46,1,1) },
    Combat = new ActiveSkillState { CharacterId = 42, Generation = 1, Enabled = true, Saved = true, SkillId = 35, SkillLevel = 1, Gas = 10, MaxGas = 10, ServerTimeMs = 10000, CooldownUntilMs = 10000 } };
Field(client,"_combatLesson",state);
void Changed(OrdinaryCombatState value) => Invoke(client,"ReceiveCombatPracticeControl",new WirePacket(OrdinaryCombatOp.Changed,WireJson.Encode(value)));
void World(MobilePacket value) => Invoke(client,"ReceiveCombatPracticeWorld",value);
uint Pending() => (uint)typeof(MobileBootstrapClient).GetField("_combatPendingSerial",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(client)!;
ulong Instance() => (ulong)typeof(MobileBootstrapClient).GetField("_combatInstance",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(client)!;
Changed(state);
foreach(int skill in new[]{35,36,46})
{
 Check(client.TryCastCombatPractice(target,skill),$"{skill} actual187 begins pending request");
 var packet=await Read();var request=MobileWorldCodec.DecodeSpellCastRequest(new(packet.Opcode,packet.Payload));
 Check(packet.Opcode==187&&Pending()==request.SpellSerial&&Instance()==0,$"{skill} awaits its own nonzero SN response");
 Changed(state); // Previously queued empty2435, delivered after this new187.
 if(args.Contains("--baseline"))
 {
  Check(skill==35&&Pending()==0,"baseline confirms old empty2435 wrongly clears pending request");
  Console.WriteLine($"BASELINEPASS {checks} actual receiver checks; no Host battle");return;
 }
 Check(Pending()==request.SpellSerial&&Instance()==0&&!client.TryCastCombatPractice(target,skill),$"{skill} old empty2435 cannot clear waiting188 or permit another187");
 ulong instance=(ulong)(700+skill);
 World(MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,instance,0)));
 Check(Pending()==request.SpellSerial&&Instance()==instance,$"{skill} matching188 confirms only its own root");
 Reject(()=>World(MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,0,1))),"mobile_combat_cast_response",$"{skill} rejection cannot cancel already accepted root");
 uint display=skill==35?11069u:skill==36?11070u:11046u;
 uint[] durations=skill==46?new uint[]{633,0,433}:new uint[]{0,166,300};
 for(ushort op=193;op<=195;op++)World(MobileWorldCodec.EncodeSpellStage(op,new(hero,default,new(0,0,1),instance,display,1,npc,default,request.SpellSerial,0,durations[op-193],0,1)));
 World(MobileWorldCodec.EncodeUnitHurt(new(npc,hero,2,0,144,display)));Changed(state);
 Check(Pending()==0&&client.CombatPracticeEvents[^1].Kind==MobileCombatPracticeEventKind.Hurt,$"{skill} existing confirmed stages actual176 and terminal still finish");
 Check(client.TryCastCombatPractice(target,skill),$"{skill} next actual187 begins");
 packet=await Read();var next=MobileWorldCodec.DecodeSpellCastRequest(new(packet.Opcode,packet.Payload));
 World(MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,instance,0)));
 World(MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,0,1)));
 Check(Pending()==next.SpellSerial&&Instance()==0,$"{skill} old success and error188 do not bind or clear new request");
 Reject(()=>World(MobileWorldCodec.EncodeSpellCastResponse(new(next.SpellSerial+1,0,1))),"mobile_combat_cast_response",$"{skill} future unissued SN remains invalid");
 Check(Pending()==next.SpellSerial&&Instance()==0,$"{skill} invalid reply leaves request fence unchanged");
 World(MobileWorldCodec.EncodeSpellCastResponse(new(next.SpellSerial,0,1)));
 Check(Pending()==0&&Instance()==0&&client.CombatPractice.State==MobileCombatPracticeLoadState.Error&&client.CombatPractice.Error=="mobile_practice_request_rejected",$"{skill} matching explicit188 failure releases only wait");
 Check(!client.CanCastCombatPractice(target,skill),$"{skill} failure alone does not invent fresh Ready");
 Changed(state);Check(client.CanCastCombatPractice(target,skill),$"{skill} actual current2435 restores readiness");
}
uint serialBefore=(uint)typeof(MobileBootstrapClient).GetField("_combatSerial",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(client)!;
Invoke(client,"RetireCombatPractice");
Check(Pending()==0&&Instance()==0&&client.CombatPracticeEvents.Count==0,"scope retirement still clears pending and confirmed events");
Check((uint)typeof(MobileBootstrapClient).GetField("_combatSerial",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(client)! == serialBefore,"scope retirement does not reuse local request SN");
Console.WriteLine($"FINALPASS {checks} actual production receiver checks; synthetic inbound188/2435 and real loopback187; no GUI");
