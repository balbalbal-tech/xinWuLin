using System.Globalization;
using Jianxia2.Client.QA;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
MobileMapPresentation Map(ushort id)=>new(Guid.NewGuid(),1,2,ObjGuid.Create(77,11),InstGuid.Create(1,id,1),new(1,0,2)){PortalTravel=true};
var east=MobileMapTravelGuideSnapshot.Create(Map(25),true);var west=MobileMapTravelGuideSnapshot.Create(Map(8),true);
Check(east.CurrentMapName=="泉州"&&east.TargetMapName=="泉州府西"&&ReferenceEquals(east.Portal,MobileWalkPortal.ForMap(25)),"east name and exact portal from current shared source definition");
Check(west.CurrentMapName=="泉州府西"&&west.TargetMapName=="泉州"&&ReferenceEquals(west.Portal,MobileWalkPortal.ForMap(8)),"west return source is independent actual reverse portal");
Check(east.Portal!.X==30.767099380493164&&east.Portal.Z==79.61900329589844&&west.Portal!.X==71.30400085449219&&west.Portal.Z==4.706500053405762,"original endpoint precision retained before display rounding");
CultureInfo prior=CultureInfo.CurrentCulture;try{CultureInfo.CurrentCulture=new("fr-FR");Check(east.Describe().Contains("X 30.767 / Z 79.619",StringComparison.Ordinal)&&west.Describe().Contains("X 71.304 / Z 4.707",StringComparison.Ordinal),"display rounding is invariant and does not alter source coordinates");}finally{CultureInfo.CurrentCulture=prior;}
Check(east.Describe().Contains("服务器最终校验",StringComparison.Ordinal)&&east.Describe().Contains("不会把角色传回城",StringComparison.Ordinal),"supported profile is not a server admission promise or town return");
Check(MobileMapTravelGuideSnapshot.Create(Map(25),false).Describe().Contains("当前会话未启用跨图",StringComparison.Ordinal),"disabled profile has explicit supported-entry guidance");
var unknown=MobileMapTravelGuideSnapshot.Create(Map(99),true);Check(unknown.Portal is null&&unknown.CurrentMapName is null&&unknown.Describe().Contains("尚未开放",StringComparison.Ordinal),"unsupported map has no invented name or portal");
using(var inactive=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableCrossMap:true))Check(inactive.ReadMapTravelGuide() is null,"local flag alone exposes no negotiated/current guide");
SingleThread.Run(async()=>
{
 foreach(var item in new[]{(Map:(ushort)25,Cross:false),(Map:(ushort)25,Cross:true),(Map:(ushort)8,Cross:true)})
 {
  OrdinaryRepeatedFixture.Instance=InstGuid.Create(1,item.Map,1);
  await using var f=await OrdinaryRepeatedFixture.Open(cross:item.Cross);var client=f.Client;
  Check(client.ReadMapTravelGuide() is null,"connected but unauthenticated owner remains unknown");await f.Authenticate();
  Check(client.ReadMapTravelGuide() is null,"successful runtime authentication alone does not invent a loaded map");await f.Loading();
  Check(client.ReadMapTravelGuide() is null,"44 loading is not entered state");Check(client.CompleteMapLoad(client.ScopeEpoch),"real45 accepted");Check((await f.Read()).Opcode==45,"real45 wire");await f.EnterHero();
  var guide=client.ReadMapTravelGuide();Check(guide is not null&&guide.Map.InstanceGuid==OrdinaryRepeatedFixture.Instance&&guide.CrossMapNegotiated==item.Cross,"actual admitted42/82 owner exposes precise accepted runtime mode");
  Check(guide!.CurrentMapName==(item.Map==25?"泉州":"泉州府西"),"current server-loaded map chooses source label");
  Check(Enumerable.Range(0,100).All(_=>client.ReadMapTravelGuide()==guide),"repeated inspection is stable and read-only");
  var marker=MobileWorldCodec.EncodePing();await client.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(marker.Opcode,marker.Payload));Check((await f.Read()).Opcode==3,"FIFO marker proves guide emitted no request or move");
  await f.SendWorld(MobileWorldCodec.EncodeLeaveMap(new(OrdinaryRepeatedFixture.HeroGuid,OrdinaryRepeatedFixture.Instance)));await f.Until(()=>client.Phase==MobileBootstrapPhase.AwaitingLoad);
  Check(client.ReadMapTravelGuide() is null,"actual43 immediately retires old map guide");
 }
 OrdinaryRepeatedFixture.Instance=InstGuid.Create(1,25,1);
 await using(var f=await OrdinaryRepeatedFixture.Open(cross:true))
 {
  string id=f.Client.SendControl(Op.AuthRegister,new AuthRequest{Username="mode_fixture",Password="synthetic_peer_only"});_ = await f.Read();
  await f.Send(Op.AuthResult,new AuthResult{RequestId=id,Success=true,RuntimeMode=MobileBootstrapClient.OrdinaryCreatureRepeatedRuntimeMode});await f.Until(()=>f.Client.Phase==MobileBootstrapPhase.Failed);
  Check(f.Client.Failure=="mobile_runtime_profile_mismatch"&&f.Client.ReadMapTravelGuide() is null,"mismatched successful AuthResult cannot claim cross-map support");
 }
});
Console.WriteLine($"FINALPASS {checks} map guide pure projection and synthetic-loopback production receiver checks; no Host/transfer/visual claim");
