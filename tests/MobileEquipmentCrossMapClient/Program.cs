using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
// Isolated production-handler invocation, not a simulated server epoch or TCP test.
int count=0;void Check(bool value,string name){if(!value)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true);
Check(client.EnableEquipmentCrossMap&&client.EnableEquipmentPreview&&client.EnableTwoPlayerCrossMap&&client.EnableCrossMap,"exact new capability composition");
try{using var bad=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableEquipmentPreview:true);throw new Exception("accepted conflict");}catch(ArgumentException){Check(true,"old preview cannot combine with new flag");}
var hero=ObjGuid.Create(77,11);var body=new HeroCreateBody();body.Hero.Inventory.BagCapacity=64;uint[] types=[1001,1010,2249,2171,2177,7595];body.Hero.Inventory.Bag=types.Select((id,i)=>new ItemInSlot{Slot=(uint)i,Item=new(){SerialNumber=(uint)i+1,Guid=(uint)i+1,TypeId=id,Owner=77,Creator=77,Count=1}}).ToList();
var state=new MobileEquipmentState(hero,body);state.Begin(state.Items[0]);state.ApplySwap(new(1,0,0,10));state.Acknowledge(new(99,[]));state.CheckVisible(state.Equipment);
var t=typeof(MobileBootstrapClient);const BindingFlags all=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
var ownerType=t.GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!;var owner=Activator.CreateInstance(ownerType,all,null,[client.InstanceId,client.ConnectionGeneration,client.AuthenticationGeneration,hero],null)!;
t.GetField("_worldOwner",all)!.SetValue(client,owner);t.GetProperty("EquipmentState",all)!.SetValue(client,state);
var handle=t.GetMethod("HandleWorld",all)!;long revision=state.AppearanceRevision;
foreach(var phase in new[]{MobileBootstrapPhase.AwaitingLoad,MobileBootstrapPhase.Loading,MobileBootstrapPhase.AwaitingEnter})
{
 t.GetProperty("Phase",all)!.SetValue(client,phase);
 handle.Invoke(client,[MobileWorldCodec.EncodeEquipmentReload(new(hero,[]))]);
 Check(state.AppearanceRevision==revision&&state.AppearanceEquipment.Single().Item.TypeId==1001,"417 does not overwrite inventory/appearance during "+phase);
}
try{handle.Invoke(client,[new Packet(417,new byte[]{1})]);throw new Exception("malformed accepted");}catch(TargetInvocationException e)when(e.InnerException is ProtocolException or InvalidDataException){Check(true,"discard path still fully decodes malformed417");}
Console.WriteLine($"PASS {count} equipment cross-map consumer checks");
