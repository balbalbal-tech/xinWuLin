using System.Text.Json;
using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
var count=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
SingleThread.Run(async()=>{
foreach(ushort mapId in new ushort[]{25,8}){
 var map=MobileMapDefinition.Resolve(mapId);OrdinaryRepeatedFixture.Instance=InstGuid.Create(1,mapId,map.InstanceType);OrdinaryRepeatedFixture.Position=new((float)map.SpawnX,0,(float)map.SpawnZ);
 await using(var f=await OrdinaryRepeatedFixture.Open()){
  await f.Authenticate();await f.Loading();var c=f.Client;var view=c.Presentation.Map!;
  Check(view.ResourceMapId==(mapId==25?10025u:10008u)&&view.SourceGsMapId==(mapId==25?100u:105u),"exact descriptor bridge "+mapId);
  Check((c.OrdinaryScope is not null)==map.AllowsOrdinaryCreature,"ordinary scope policy "+mapId);
  Check(view.Definition.ResourceDirectory.Contains(mapId==25?"10025":"10008",StringComparison.Ordinal),"resource path selected "+mapId);
  Check(c.CompleteMapLoad(c.ScopeEpoch)&&(await f.Read()).Opcode==45,"unchanged45 after geometry "+mapId);
  await f.EnterHero();Check(c.Presentation.Hero is not null&&c.Presentation.Hero.InstanceGuid==OrdinaryRepeatedFixture.Instance&&c.RepeatedPath is not null,"Hero82 instance admitted "+mapId);
  await f.SendWorld(MobileWorldCodec.EncodeSpeedSettings(new(17,23,4)));await f.WaitIncoming();c.Pump();Check((await f.Read()).Opcode==57,"unchanged speed57 "+mapId);
  if(mapId==8){await f.SendWorld(MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(24849,10),OrdinaryRepeatedFixture.Npc()),OrdinaryRepeatedFixture.HeroGuid));await f.Until(()=>c.Phase==MobileBootstrapPhase.Failed);Check(c.Failure=="mobile_map_npc_not_configured","map8 rejects Quanzhou Creature");}
 }
}
foreach(var instance in new[]{InstGuid.Create(2,8,1),InstGuid.Create(1,8,2),InstGuid.Create(1,9,1)}){
 try{MobileBootstrapPresentation.ProjectMap(Guid.NewGuid(),1,1,new(OrdinaryRepeatedFixture.HeroGuid,instance,new(1,0,2,0)),77);throw new Exception("bad map admitted");}catch(InvalidDataException){Check(true,"reject unsupported instance "+instance.Raw);}
}
var map8=MobileMapDefinition.Resolve(8);Check(!map8.AllowsOrdinaryCreature&&map8.ResourceMapId==10008&&map8.SceneIdentity.EndsWith(".unity",StringComparison.Ordinal),"map8 explicit scene and no NPC");
});
var nav8=NavigationMesh.Load(args[0]);var d8=MobileMapDefinition.Resolve(8);Check(nav8.IsNative&&nav8.Contains((float)d8.SpawnX,(float)d8.SpawnZ),"real map8 navigation contains descriptor spawn");
Console.WriteLine($"PASS {count} targeted checks; synthetic loopback; fresh-map admission only");
