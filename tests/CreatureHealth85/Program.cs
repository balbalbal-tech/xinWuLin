using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
var count=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
var npc=ObjGuid.Create(24849,10);
Packet Health(ObjGuid guid,params AttributeValue[] values)=>AttributeCodec.Encode(AttributeCodec.CreateMasked(85,guid,ObjectPropertyType.Creature,values));
async Task Deliver(OrdinaryRepeatedFixture f,Packet p){await f.SendWorld(p);await f.WaitIncoming();f.Client.Pump();}
async Task Enter(OrdinaryRepeatedFixture f){await f.Authenticate();await f.Loading();f.Client.CompleteMapLoad(f.Client.ScopeEpoch);await f.Read();await f.EnterHero();}
async Task Create(OrdinaryRepeatedFixture f)=>await Deliver(f,MobileWorldCodec.EncodeCreateObject(new(npc,OrdinaryRepeatedFixture.Npc()),OrdinaryRepeatedFixture.HeroGuid));
SingleThread.Run(async()=>{
foreach(bool repeated in new[]{false,true}) await using(var f=await OrdinaryRepeatedFixture.Open(repeated:repeated)){
 await Enter(f);await Create(f);var c=f.Client;var scope=c.OrdinaryScope!;var entry=scope.Registry.FindController(npc)!;var identity=entry.CreationIdentity;var movement=c.RepeatedPath;
 await Deliver(f,Health(npc,new AttributeValue(3,73),new AttributeValue(4,120)));
 Check(entry.Snapshot().Body.Values64[3]==73&&entry.Snapshot().Body.Values64[4]==120,"85 exact HP/max "+repeated);
 Check(ReferenceEquals(entry,scope.Registry.FindController(npc))&&ReferenceEquals(identity,entry.CreationIdentity)&&ReferenceEquals(movement,c.RepeatedPath),"creation and movement preserved");
 await Deliver(f,Health(npc,new AttributeValue(3,0)));Check(entry.Snapshot().Body.Values64[3]==0&&entry.Snapshot().Body.Values64[4]==120&&!entry.Snapshot().Body.Unit.IsDead,"single-slot merge does not infer death");
 await Deliver(f,Health(ObjGuid.Create(999,10),new AttributeValue(3,55)));Check(scope.Registry.Count==1&&entry.Snapshot().Body.Values64[3]==0,"unknown GUID no creation");
 await Create(f);Check(ReferenceEquals(entry,scope.Registry.FindController(npc))&&entry.Snapshot().Body.Values64[3]==75&&entry.Snapshot().Body.Values64[4]==100,"82 refresh resets overlay same creation");
 await Deliver(f,MobileWorldCodec.EncodeRemoveObject(npc));await Deliver(f,Health(npc,new AttributeValue(3,70)));Check(scope.Registry.Count==0&&!entry.Alive,"83 then85 ignored");
 await Create(f);var next=scope.Registry.FindController(npc)!;Check(!ReferenceEquals(next.CreationIdentity,identity)&&next.Snapshot().Body.Values64[3]==75,"sameGUID rebuild starts own values");
 await Deliver(f,MobileWorldCodec.EncodeLeaveMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance)));await Deliver(f,Health(npc,new AttributeValue(3,61)));Check(c.Phase==MobileBootstrapPhase.AwaitingLoad&&next.Snapshot().Body.Values64[3]==61,"43 keeps old scope health");
 await Deliver(f,MobileWorldCodec.EncodeLoadMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance,new(20,0,30,0))));await Deliver(f,Health(npc,new AttributeValue(3,51)));Check(c.Phase==MobileBootstrapPhase.Loading&&!scope.Registry.Active&&c.OrdinaryScope!.Registry.Count==0,"44 new empty scope ignores85");
 f.ClosePeer();await f.Until(()=>c.Phase==MobileBootstrapPhase.Disconnected);Check(c.OrdinaryScope is null,"EOF retires health scope");
}
foreach(string fault in new[]{"slot","negative","trailing","short"})await using(var f=await OrdinaryRepeatedFixture.Open()){
 await Enter(f);await Create(f);Packet p=Health(npc,new AttributeValue(3,50));
 if(fault=="slot")p=Health(npc,new AttributeValue(5,1));
 if(fault=="negative")p=Health(npc,new AttributeValue(3,ulong.MaxValue));
 if(fault=="trailing")p=new(85,p.Payload.Concat(new byte[]{1}).ToArray());
 if(fault=="short")p=new(85,p.Payload[..^1]);
 await Deliver(f,p);Check(f.Client.Phase==MobileBootstrapPhase.Failed&&f.Client.OrdinaryScope is null,"malformed retires "+fault);
}
await using(var f=await OrdinaryRepeatedFixture.Open(ordinary:false)){
 await Enter(f);await Deliver(f,Health(npc,new AttributeValue(3,70)));Check(f.Client.Phase==MobileBootstrapPhase.Failed,"nonordinary retains85 rejection");
}
});
Console.WriteLine($"PASS {count} targeted checks; synthetic loopback; no actual Host/Godot claim");
