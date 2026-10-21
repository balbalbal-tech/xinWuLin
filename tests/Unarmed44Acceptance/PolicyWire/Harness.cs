using System.Reflection;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
using Wire=Jianxia2.Shared.Packet;
sealed class Harness:IDisposable
{
 public MobileBootstrapClient Client{get;}
 readonly string mode;
 readonly TcpListener listener=new(IPAddress.Loopback,0);
 readonly TcpClient peer;
 object owner=null!;
 public Harness(string mode){this.mode=mode;Client=new(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:mode==MobileBladeRootCombatContract.RuntimeMode,enableBladeRootField:mode==MobileBladeRootFieldContract.RuntimeMode,enableBladeRootEndurance:mode==MobileBladeRootEnduranceContract.RuntimeMode);Field("<EnteredMap>k__BackingField",new PlayerEnterMap(ObjGuid.Create(42,11),InstGuid.Create(1,8,1),default,new(0,0,1)));Field("_bladeObserverAccepted",true);Field("_bladeObserverCompleteAccepted",true);
listener.Start();var incoming=listener.AcceptTcpClientAsync();if(!Client.Connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult())throw new IOException("loopback connection");peer=incoming.GetAwaiter().GetResult();
var hero=ObjGuid.Create(42,11);var map=InstGuid.Create(1,8,1);Field("<Presentation>k__BackingField",new MobileBootstrapSnapshot(new MobileMapPresentation(Client.InstanceId,Client.ConnectionGeneration,Client.ScopeEpoch,hero,map,default),true,new MobileHeroPresentation(hero,map,default,1011,"fixture",1,100,100,0,false){Mp=100,MaxMp=110},new Dictionary<ObjGuid,MobileNpcPresentation>()));
var type=typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!;owner=Activator.CreateInstance(type,Client.InstanceId,Client.ConnectionGeneration,Client.AuthenticationGeneration,hero)!;
Field(mode==MobileBladeRootCombatContract.RuntimeMode?"_bladeRootCombatAccepted":mode==MobileBladeRootFieldContract.RuntimeMode?"_bladeRootFieldAccepted":"_bladeRootEnduranceAccepted",true);
}
 void Field(string name,object? value)=>typeof(MobileBootstrapClient).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(Client,value);
 object? Call(string name,params object?[] args){try{return typeof(MobileBootstrapClient).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(Client,args);}catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}}
 public void ChanyuanAccepted(bool accepted)=>Field("_chanyuanAccepted",accepted);
 public void RetireTumo()=>Call("RetireTumoDemo");
 public void Live(MobileTumoDemoState state){Field("<Phase>k__BackingField",MobileBootstrapPhase.InMap);Field("_worldOwner",owner);Call("ReceiveTumoDemoState",new Wire(MobileTumoDemoOp.State,WireJson.Encode(state)));}
 public void Retire(){Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);Field("<ScopeEpoch>k__BackingField",1L);var type=typeof(MobileBootstrapClient).GetNestedType("TumoRetiredPrefix",BindingFlags.NonPublic)!;var prefix=Activator.CreateInstance(type,Client.ConnectionGeneration,0L,ObjGuid.Create(42,11),8,null,1,new string('a',32),0u,0UL,default(ObjGuid),null)!;type.GetProperty("RootCombat")!.SetValue(prefix,true);type.GetProperty("RootField")!.SetValue(prefix,mode==MobileBladeRootFieldContract.RuntimeMode);type.GetProperty("RootEndurance")!.SetValue(prefix,mode==MobileBladeRootEnduranceContract.RuntimeMode);Field("_tumoRetiredPrefix",prefix);}
 public bool Drain(MobileTumoDemoState state){Field("<Phase>k__BackingField",MobileBootstrapPhase.Leaving);Field("_worldOwner",null);return (bool)Call("TryDrainRetiredTumoPacket",new Wire(MobileTumoDemoOp.State,WireJson.Encode(state)))!;}
 public MobileBladeObserverStart Start(string runtime,MobileBladeActionDefinition d,bool endurance)=>new(){PolicyId=MobileBladeObserverContract.PolicyIdFor(d),PolicyVersion=MobileBladeObserverContract.VersionFor(d),PublicationId=new string('b',32),ObserverCharacterId=42,ObserverGeneration=1,ObserverMovementSession=new string('a',32),MapId=8,RuntimeMode=runtime,CasterUid=43,CasterCharacterGeneration=1,CasterCreationGeneration=1,TargetUid=28732,TargetCreationGeneration=1,TargetSessionEpoch=new string('c',32),CastSerial=1,CastInstance=((ulong)43<<32)|1,Definition=d,TargetHealth=endurance?MobileBladeRootEnduranceContract.TargetHealth:null,MaximumHp=endurance?1440:144};
 public void Observer(MobileBladeObserverStart start)=>Call("ReceiveBladeObserverControl",new Wire(MobileBladeObserverContract.Start,WireJson.Encode(start)));
 public void Dispose(){Client.Dispose();peer.Dispose();listener.Stop();}
}
