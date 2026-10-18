using System.Reflection;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using WirePacket = Jianxia2.Shared.Packet;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;

// Actual client187 over loopback framing; admitted state and server stage samples
// are synthetic fixtures. This does not claim a Host battle or rendered heading.
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception("FAIL "+label);checks++;Console.WriteLine("PASS "+label);}
void Field(MobileBootstrapClient c,string name,object? value)=>typeof(MobileBootstrapClient).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(c,value);
object? Invoke(MobileBootstrapClient c,string name,params object[] args)
{
    try{return typeof(MobileBootstrapClient).GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(c,args);}
    catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}
}
Check(new[]{35,36,46}.All(MobileTargetCastDirection.Applies)&&new[]{1,38,39,41}.All(x=>!MobileTargetCastDirection.Applies(x)),"only_three_targeted_roots");
foreach(var t in new[]{new Vector3f(1,0,0),new Vector3f(-1,0,0),new Vector3f(0,0,1),new Vector3f(0,0,-1)})
    Check(MobileTargetCastDirection.TryResolve(default,t,new(0,0,1),out var d)&&d==t,"cardinal_"+t);
Check(MobileTargetCastDirection.TryResolve(new(4,5,8),new(7,8,12),default,out var diagonal)&&Math.Abs(diagonal.X-.6)<.00001&&diagonal.Y==0&&Math.Abs(diagonal.Z-.8)<.00001,"target_self_plane_not_height");
Check(MobileTargetCastDirection.TryResolve(new(4,5,8),new(4,8,8),new(-1,0,0),out var coincident)&&coincident==new Vector3f(-1,0,0),"coincident_XZ_keeps_valid_prior");
Check(!MobileTargetCastDirection.TryResolve(default,default,default,out _),"coincident_zero_prior_rejected");
Check(!MobileTargetCastDirection.TryResolve(new(float.NaN,0,0),default,new(0,0,1),out _),"nonfinite_position_rejected");
foreach(var invalid in new[]{default(Vector3f),new Vector3f(float.NaN,0,1),new Vector3f(0,0,float.PositiveInfinity),new Vector3f(0,.1f,1),new Vector3f(0,0,2)})
    Check(!MobileTargetCastDirection.IsLegal(invalid),"Host_illegal_direction_"+invalid);
Check(MobileTargetCastDirection.IsLegal(new(.6f,0,.8f))&&MobileTargetCastDirection.IsLegal(new(0,.005f,.999f)),"float32_and_existing_tolerance");
// Host validates the already-fenced vector, not another angle from its fresh
// positions. Existing reported-position and real target/range gates remain there.
Check(MobileTargetCastDirection.IsLegal(new(0,0,-1)),"legal_cast_can_face_opposite_old_movement");

using var client=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>0,
    enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,
    enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatSecond:true,enableCombatFuhu:true,
    enableCombatLuohanTiming:true,enableCombatJiayeTiming:true,enableCombatFuhuTiming:true);
using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accepting=listener.AcceptTcpClientAsync();
Check(await client.Connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"loopback_connected");
using var peer=await accepting;var stream=peer.GetStream();
async Task<WirePacket> Read(){using var timeout=new CancellationTokenSource(3000);return await FrameCodec.ReadAsync(stream,timeout.Token)??throw new IOException("closed");}
var hero=ObjGuid.Create(42,11);var npc=ObjGuid.Create(28732,10);var map=InstGuid.Create(1,8,1);
var scope=new New_OrdinaryRenderScope(hero,map,2,OrdinaryAdmissionPolicy.CanonicalCreatureV1,crossMapEntries:true,allowCombatNpc:true);
var def=MobileOrdinaryDefinitions.ForMap(8,true,includeCombatNpc:true).Single(d=>d.SpawnId==npc.Uid);
var targetPosition=new Vector3f(def.X,def.Y,def.Z);var heroPosition=new Vector3f(def.X,def.Y,def.Z+1);
var body=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=targetPosition,Direction=new(-1,0,0),ModelId=def.ModelId,LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=def.PrototypeId},Creature=new(){SpawnId=npc.Uid,NameOverride=def.Name}};
body.Values32[4]=1;body.Values64[3]=body.Values64[4]=144;
scope.Receive(MobileWorldCodec.EncodeCreateObject(new(npc,body),hero));var target=scope.Registry.FindController(npc)!;
Field(client,"<Phase>k__BackingField",MobileBootstrapPhase.InMap);
Field(client,"<EnteredMap>k__BackingField",new PlayerEnterMap(hero,map,heroPosition,new(0,0,1)));
Field(client,"<RepeatedPath>k__BackingField",new MobileRepeatedPathState(hero,heroPosition,new(0,0,1)));
Field(client,"<OrdinaryScope>k__BackingField",scope);Field(client,"_selectingCharacter",42u);
Field(client,"<Presentation>k__BackingField",new MobileBootstrapSnapshot(null,true,new MobileHeroPresentation(hero,map,heroPosition,1011,"fixture",2,100,100,0,false){Mp=100,MaxMp=100},new Dictionary<ObjGuid,MobileNpcPresentation>()));
var ownerType=typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!;
Field(client,"_worldOwner",Activator.CreateInstance(ownerType,client.InstanceId,0L,0L,hero));
foreach(var name in new[]{"_starter261Accepted","_combatPracticeAccepted","_combatHasSpeed","_combatSecondAccepted","_combatFuhuAccepted","_combatLuohanTimingAccepted","_combatJiayeTimingAccepted","_combatFuhuTimingAccepted"})Field(client,name,true);
Field(client,"_combatState",MobileCombatPracticeLoadState.Ready);
var state=new OrdinaryCombatState{CharacterId=42,Generation=1,Enabled=true,Saved=true,MovementSession="target-facing-fixture",PolicyId="new-mobile-l2-practice-gs35-v1",CombatNamespace="new-mobile-practice/gs35-v1",TargetCreationGeneration=1,
    Learned=new[]{new CombatLearnedSkill(35,1,1),new CombatLearnedSkill(36,1,1),new CombatLearnedSkill(46,1,1)},
    Combat=new ActiveSkillState{CharacterId=42,Generation=1,Enabled=true,Saved=true,SkillId=35,SkillLevel=1,Gas=10,MaxGas=10,ServerTimeMs=10000,CooldownUntilMs=10000}};
Field(client,"_combatLesson",state);
void Changed()=>Invoke(client,"ReceiveCombatPracticeControl",new WirePacket(OrdinaryCombatOp.Changed,WireJson.Encode(state)));
void World(MobilePacket p)=>Invoke(client,"ReceiveCombatPracticeWorld",p);
Changed();
foreach(int root in new[]{35,36,46})
{
    var before=client.RepeatedPath!.Motion;
    Check(client.TryCastCombatPractice(target,root),$"root{root}_actual_submission");
    Check(!client.TryCastCombatPractice(target,root),$"root{root}_single_pending_retained");
    var packet=await Read();Check(packet.Opcode==187,$"root{root}_187_without_extra51");
    var cast=MobileWorldCodec.DecodeSpellCastRequest(new(packet.Opcode,packet.Payload));
    Check(cast.Direction==new Vector3f(0,0,-1)&&cast.Position==heroPosition&&cast.TargetPosition==targetPosition,$"root{root}_faces_target_behind_old_direction");
    Check(MobileTargetCastDirection.IsLegal(cast.Direction)&&client.RepeatedPath.Motion==before,$"root{root}_legal_Host_vector_movement_unchanged");
    ulong instance=(ulong)(100+root);World(MobileWorldCodec.EncodeSpellCastResponse(new(cast.SpellSerial,instance,0)));
    foreach(ushort opcode in new ushort[]{193,194,195})
    {
        uint duration=root switch{35=>MobileLuohanTiming.Stage(opcode,0).AnimationTimeMs,36=>MobileJiayeTiming.Stage(opcode,0).AnimationTimeMs,_=>MobileFuhuTiming.Stage(opcode,0).AnimationTimeMs};
        var stage=new MobileSpellStage(hero,heroPosition,cast.Direction,instance,(uint)cast.SpellId,1,npc,targetPosition,cast.SpellSerial,0,duration,0,1);
        World(MobileWorldCodec.EncodeSpellStage(opcode,stage));
        Check(client.CombatPracticeEvents[^1].CastDirection==cast.Direction,$"root{root}_{opcode}_actual_receiver_retains_server_direction");
    }
    Changed();
}
Field(client,"<RepeatedPath>k__BackingField",new MobileRepeatedPathState(hero,targetPosition,new(-1,0,0)));
Check(client.TryCastCombatPractice(target,35),"coincident_actual187_submitted");
var samePacket=await Read();var same=MobileWorldCodec.DecodeSpellCastRequest(new(samePacket.Opcode,samePacket.Payload));
Check(same.Direction==new Vector3f(-1,0,0),"coincident_actual187_keeps_prior_direction");
World(MobileWorldCodec.EncodeSpellCastResponse(new(same.SpellSerial,0,1)));Changed();
scope.Receive(MobileWorldCodec.EncodeRemoveObject(npc));
Check(!client.TryCastCombatPractice(target,35),"retired_target_still_rejected");
Console.WriteLine($"FINALPASS {checks}; production helper/client187 and stage receivers; synthetic admitted state; no Host battle or GUI");
