using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
// Actual Networking, codecs and registries with synthetic server input. Reflection
// installs admitted scopes; this is not an actual Host two-player or GUI test.
bool baseline=args.Contains("--baseline");int checks=0;
void Check(bool value,string label){if(!value)throw new Exception("FAIL "+label);checks++;Console.WriteLine("PASS "+label);}
void Field(MobileBootstrapClient c,string name,object? value)=>typeof(MobileBootstrapClient).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(c,value);
object? Call(MobileBootstrapClient c,string name,params object[] args)
{
 try{return typeof(MobileBootstrapClient).GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(c,args);}
 catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}
}
async Task Scenario(bool refresh)
{
 string mode=refresh?"82 refresh":"83 removal";
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
  enableEquipmentCrossMap:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,
  enableCombatDensity:true,enableRemoteCombatPreview:true);
 using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accept=listener.AcceptTcpClientAsync();
 Check(await client.Connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),mode+" actual transport available");using var peer=await accept;
 var hero=ObjGuid.Create(42,11);var caster=ObjGuid.Create(43,11);var a=ObjGuid.Create(28732,10);var b=ObjGuid.Create(28734,10);var map=InstGuid.Create(1,8,1);
 int ordinaryCapacity=MobileOrdinaryDefinitions.ForMap(8,true,includeCombatNpc:true,includeCombatDensity:true).Count;
 var ordinary=new New_OrdinaryRenderScope(hero,map,ordinaryCapacity,OrdinaryAdmissionPolicy.CanonicalCreatureV1,crossMapEntries:true,allowCombatNpc:true,allowCombatDensity:true);
 var remote=new New_OrdinaryRenderScope(hero,map,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true,allowCrossMapRemote:true,allowEquipment:true);
 MobilePacket Npc(ObjGuid id)
 {
  var d=MobileOrdinaryDefinitions.ForMap(8,true,includeCombatNpc:true,includeCombatDensity:true).Single(x=>x.SpawnId==id.Uid);
  var body=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=new(d.X,d.Y,d.Z),Direction=d.HeadingDegrees switch{0=>new(0,0,1),90=>new(1,0,0),180=>new(0,0,-1),270=>new(-1,0,0),_=>throw new InvalidDataException("fixture_heading")},ModelId=d.ModelId,LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=d.PrototypeId},Creature=new(){SpawnId=id.Uid,NameOverride=d.Name}};
  body.Values32[4]=1;body.Values64[3]=body.Values64[4]=144;return MobileWorldCodec.EncodeCreateObject(new(id,body),hero);
 }
 MobilePacket Player()
 {
  var body=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){Name="remote caster",CreateConfigId=1011}};
  body.Values32[4]=1;body.Values32[9]=BitConverter.SingleToInt32Bits(2);body.Values64[3]=body.Values64[4]=100;
  return MobileWorldCodec.EncodeCreateObject(new(caster,body),hero);
 }
 MobilePacket Remove(ObjGuid id){var w=new PacketWriter();w.Guid(id);return new(83,w.ToArray());}
 ordinary.Receive(Npc(a));ordinary.Receive(Npc(b));remote.Receive(Player());
 Field(client,"<Phase>k__BackingField",MobileBootstrapPhase.InMap);Field(client,"<EnteredMap>k__BackingField",new PlayerEnterMap(hero,map,default,new(0,0,1)));
 Field(client,"<OrdinaryScope>k__BackingField",ordinary);Field(client,"<RemotePlayerScope>k__BackingField",remote);
 var ownerType=typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!;
 Field(client,"_worldOwner",Activator.CreateInstance(ownerType,client.InstanceId,0L,0L,hero));
 Field(client,"_starter261Accepted",true);Field(client,"_combatPracticeAccepted",true);Field(client,"_combatDensityAccepted",true);Field(client,"_remoteCombatPreviewAccepted",true);
 var lesson=client.CombatPractice;var originalHp=ordinary.Registry.FindController(b)!.Snapshot().Body.Values64[3];
 void World(MobilePacket p)=>Call(client,"HandleWorld",p);
 void Lifecycle(MobilePacket p,New_OrdinaryRenderScope scope){Call(client,"ObserveRemoteCombatLifecycle",p);scope.Receive(p);}
 void Stage(ObjGuid target,ushort op,uint serial)=>World(MobileWorldCodec.EncodeSpellStage(op,new(caster,default,new(0,0,1),100UL+serial,11069,1,target,default,serial,0,op switch{194=>166U,195=>300U,_=>0U},0,1)));
 void Stop(ObjGuid target,uint serial)=>World(MobileWorldCodec.EncodeSpellStop(new(caster,default,new(0,0,1),100UL+serial,11069,1,target,default,serial,0,false,0)));
 void Hurt(ObjGuid target,long damage,long hp)=>World(MobileWorldCodec.EncodeUnitHurt(new(target,caster,2,damage,hp,11069)));
 Stage(a,193,1);var oldA=client.RemoteCombatEvents[^1];Stage(a,194,1);Stage(a,195,1);Hurt(a,90,54);Stop(a,1);
 Check(client.RemoteCombatContextCount==0&&client.RemoteCombatEvents[^1].Kind==MobileRemoteCombatEventKind.Stop,mode+" old A root completed");
 Stage(b,193,2);var activeB=client.RemoteCombatEvents[^1];
 Check(client.RemoteCombatContextCount==1&&activeB.Target.Guid==b&&client.CurrentRemoteCombatEvent(activeB),mode+" new B root active");
 var oldAEntry=ordinary.Registry.FindController(a)!;
 Lifecycle(refresh?Npc(a):Remove(a),ordinary);
 if(baseline)
 {
  Check(client.RemoteCombatContextCount==0&&!client.CurrentRemoteCombatEvent(activeB),mode+" BASELINE REPRODUCED: historical A retires unrelated active B");
  return;
 }
 Check(client.RemoteCombatContextCount==1&&client.CurrentRemoteCombatEvent(activeB),mode+" unrelated B root survives A lifecycle");
 Check(!client.CurrentRemoteCombatEvent(oldA),mode+" old A receipt no longer current");
 Check(client.RemoteCombatEvents.All(e=>e.Target.Guid==b)&&client.RemoteCombatEvents[^1].LocalEpoch==activeB.LocalEpoch,mode+" only A history removed without changing B epoch");
 if(refresh)Check(ReferenceEquals(oldAEntry,ordinary.Registry.FindController(a))&&oldAEntry.RefreshCount==1,mode+" full82 really reused same creation and advanced refresh");
 else
 {
  ordinary.Receive(Npc(a));
  Check(!ReferenceEquals(oldAEntry.CreationIdentity,ordinary.Registry.FindController(a)!.CreationIdentity)&&!client.CurrentRemoteCombatEvent(oldA),mode+" recreated A cannot inherit old receipt");
 }
 Stop(a,1);Check(client.RemoteCombatContextCount==1,mode+" stale A197 cannot terminate B");
 Lifecycle(Remove(ObjGuid.Create(123456,10)),ordinary);
 Check(client.RemoteCombatContextCount==1&&client.CurrentRemoteCombatEvent(activeB),mode+" unrelated unknown83 cannot retire B");
 Stage(b,194,2);Stage(b,195,2);Hurt(b,70,74);Hurt(b,70,4);Stop(b,2);
 Check(client.RemoteCombatContextCount==0&&client.RemoteCombatEvents.TakeLast(5).Select(e=>e.Kind).SequenceEqual(new[]{MobileRemoteCombatEventKind.Channel,MobileRemoteCombatEventKind.Cast,MobileRemoteCombatEventKind.Hurt,MobileRemoteCombatEventKind.Hurt,MobileRemoteCombatEventKind.Stop}),mode+" B continues194195 two equal176 and exact197");
 Check(client.RemoteCombatEvents.TakeLast(3).Take(2).All(e=>e.Damage==70),mode+" equal damages remain two separate hits");
 Stage(b,193,3);var refreshedB=client.RemoteCombatEvents[^1];var bEntry=ordinary.Registry.FindController(b)!;
 Lifecycle(Npc(b),ordinary);
 Check(client.RemoteCombatContextCount==0&&!client.CurrentRemoteCombatEvent(refreshedB)&&ReferenceEquals(bEntry,ordinary.Registry.FindController(b)),mode+" current target full82 retires only its root even same entry");
 Stage(b,194,3);Hurt(b,1,3);Stop(b,3);
 Check(client.RemoteCombatEvents.Count==0,mode+" retired target stages hurt and197 cannot replay");
 Stage(b,193,3);Check(client.RemoteCombatContextCount==0,mode+" seen root remains rejected after target refresh");
 Stage(b,193,4);var freshB=client.RemoteCombatEvents[^1];Check(client.CurrentRemoteCombatEvent(freshB),mode+" fresh root binds refreshed B");
 Lifecycle(Player(),remote);
 Check(client.RemoteCombatContextCount==0&&client.RemoteCombatEvents.Count==0&&!client.CurrentRemoteCombatEvent(freshB),mode+" caster full82 retains full retirement");
 Stage(b,193,4);Check(client.RemoteCombatContextCount==0,mode+" caster refresh does not replay old serial instance");
 Stage(a,193,5);var casterReceipt=client.RemoteCombatEvents[^1];var casterEntry=remote.Registry.FindController(caster)!;
 Lifecycle(Remove(caster),remote);remote.Receive(Player());
 Check(!ReferenceEquals(casterEntry.CreationIdentity,remote.Registry.FindController(caster)!.CreationIdentity)&&!client.CurrentRemoteCombatEvent(casterReceipt),mode+" caster83 new82 changes creation and rejects old root");
 Stage(a,193,6);Check(client.RemoteCombatContextCount==1,mode+" new caster creation admits a fresh root");
 Check(client.CombatPractice==lesson&&ordinary.Registry.FindController(b)!.Snapshot().Body.Values64[3]==originalHp,mode+" observer private state and target HP were not changed by remote combat events");
 Call(client,"RetireMapScope");Check(client.RemoteCombatContextCount==0&&client.RemoteCombatEvents.Count==0&&!client.CurrentRemoteCombatEvent(freshB),mode+" map retirement still invalidates all roots");
}
await Scenario(false);await Scenario(true);
Console.WriteLine($"{(baseline?"BASELINE REPRODUCED":"FINALPASS")} {checks} actual production remote target lifecycle; synthetic receipts, no Host battle or GUI");
