using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
internal static class RootWeaponPairTests
{
 internal static void Run()
 {
  int n=0;void Pass(bool ok,string name){if(!ok)throw new Exception(name);n++;Console.WriteLine("PASS "+name);}
  void Reject(Action action,string name){try{action();}catch(InvalidDataException){Pass(true,name);return;}throw new Exception("accepted invalid "+name);}
  uint id=42;var req=new MobileRootWeaponSupplyRequest{RequestId="supply",CharacterId=id,Generation=1,MapId=25,MovementSession=new('a',32),Action="grant",
   ExpectedOwnerRevision=4,ExpectedPlayerRevision=20,ExpectedActorRevision=3,ExpectedStateSequence=2,ContactToken=new('c',64)};
  InventoryCreateMessage Wire(uint type,uint slot)=>new(1,new ItemInSlot{Slot=slot,Item=new(){Guid=MobileRootWeaponInventoryCatalog.KnownWire(id,type,true),SerialNumber=MobileRootWeaponInventoryCatalog.KnownWire(id,type,true),TypeId=type,Count=1,Owner=id,Creator=id}});
  MobileRootWeaponSupplyItem Row(uint type,uint slot)=>new(MobileRootWeaponInventoryCatalog.KnownInstance(type,true),1,type,MobileRootWeaponInventoryCatalog.KnownWire(id,type,true),MobileRootWeaponInventoryCatalog.KnownWire(id,type,true),1,slot);
  var receipt=new MobileRootWeaponSupplyGrant(MobileRootWeaponSupplyContract.OperationId(req),MobileRootWeaponSupplyContract.RequestHash(req),1000,4,5,22,23,3,[Row(1009,3),Row(1006,4)]);
  var state=new MobileRootWeaponSupplyState{Sequence=3,OwnerRevision=5,PlayerRevision=23,ActorRevision=3,HasExtension=true,FreeCells=59,Weight=165,MaximumWeight=1000,
   Items=[Row(1001,0),Row(1005,1),Row(1010,2),Row(1009,3),Row(1006,4)]};
  var reply=new MobileRootWeaponSupplyReply{RequestId=req.RequestId,RequestOpcode=2702,Action="grant",CharacterId=id,Generation=1,MapId=25,MovementSession=req.MovementSession,Accepted=true,Saved=true,State=state,Grant=receipt};
  MobileRootWeaponPairBuffer Pair(bool first=true,bool second=true){var b=new MobileRootWeaponPairBuffer(req);if(first)b.Add(Wire(1009,3));if(second)b.Add(Wire(1006,4));return b;}
  HeroCreateBody Body(bool extras=false)
  {var b=new HeroCreateBody();b.Hero.Inventory.BagCapacity=64;foreach(var i in extras?state.Items:state.Items.Take(3))b.Hero.Inventory.Bag.Add(Wire(i.Type,i.Slot).Item);return b;}
  MobileEquipmentState Inventory(bool capability=true)=>new(ObjGuid.Create(id,11),Body(),tumoDemo:true,luohanRoot:true,allowRootWeaponExtension:capability);
  var inventory=Inventory();var pair=Pair();Pass(inventory.Items.Count==3&&pair.Count==2,"buffered pair never mutates inventory");
  var completed=pair.Finish(reply);inventory.ApplyRootWeaponPair(completed);Pass(inventory.Items.Count==5,"valid full receipt installs exactly two atomically");
  Reject(()=>pair.Finish(reply),"duplicate final reply rejected");Reject(()=>pair.Add(Wire(1009,3)),"late102 rejected");Reject(()=>inventory.ApplyRootWeaponPair(completed),"duplicate inventory installation rejected");
  Reject(()=>Pair(false,false).Finish(reply),"reply before any102 rejected");Reject(()=>Pair(true,false).Finish(reply),"reply after one102 rejected");
  var reverse=new MobileRootWeaponPairBuffer(req);reverse.Add(Wire(1006,4));reverse.Add(Wire(1009,3));Pass(reverse.Finish(reply).Count==2,"two source102 order independent but final last");
  var duplicate=Pair(true,false);Reject(()=>duplicate.Add(Wire(1009,3)),"duplicate102 rejected");
  var sameSlot=Pair(true,false);Reject(()=>sameSlot.Add(Wire(1006,3)),"same slot pair rejected");
  foreach(var mutate in new Action<InventoryCreateMessage>[] {w=>w.Item.Item.Guid++,w=>w.Item.Item.SerialNumber++,w=>w.Item.Item.Owner++,w=>w.Item.Item.Creator++,w=>w.Item.Item.Count=2,w=>w.Item.Item.Status=1,w=>w.Item.Item.TypeId=2249,w=>w.Item.Slot=64})
  {var w=Wire(1009,3);mutate(w);Reject(()=>new MobileRootWeaponPairBuffer(req).Add(w),"invalid102 field "+n);}
  Reject(()=>Pair().Finish(reply with{CharacterId=id+1}),"wrong character reply");Reject(()=>Pair().Finish(reply with{Generation=2}),"wrong generation reply");
  Reject(()=>Pair().Finish(reply with{MovementSession=new('b',32)}),"wrong movement scope reply");Reject(()=>Pair().Finish(reply with{MapId=8}),"wrong map reply");
  Reject(()=>Pair().Finish(reply with{PolicyId="old-CombatTest"}),"other policy reply");Reject(()=>Pair().Finish(reply with{CapabilitySha256=new('0',64)}),"other capability reply");
  Reject(()=>Pair().Finish(reply with{RequestId="other"}),"unsolicited request reply");Reject(()=>Pair().Finish(reply with{RequestOpcode=2701}),"wrong action opcode reply");
  Reject(()=>Pair().Finish(reply with{Grant=receipt with{RequestHash=new('0',64)}}),"receipt payload hash mismatch");Reject(()=>Pair().Finish(reply with{Grant=receipt with{OperationId=new('0',64)}}),"receipt operation mismatch");
  Reject(()=>Pair().Finish(reply with{Grant=receipt with{OwnerRevisionBefore=3,OwnerRevisionAfter=4}}),"receipt owner revision mismatch");
  Reject(()=>Pair().Finish(reply with{Grant=receipt with{PlayerRevisionBefore=19,PlayerRevisionAfter=20}}),"receipt player rollback");
  Reject(()=>Pair().Finish(reply with{Grant=receipt with{Items=[Row(1009,5),Row(1006,4)]}}),"receipt slot differs from102");
  Reject(()=>Pair().Finish(reply with{Accepted=false,Grant=null}),"failure after102 cannot install partial batch");Reject(()=>Pair().Finish(reply with{WasReplay=true}),"replay cannot contain102");
  Pass(Pair(false,false).Finish(reply with{WasReplay=true}).Count==0,"validated replay without102 has no installation");
  Pass(Pair(false,false).Finish(reply with{Accepted=false,Grant=null,Code="denied"}).Count==0,"rejected empty batch no installation");
  var legacy=Inventory(false);Reject(()=>legacy.ApplyRootWeaponPair(completed),"old capability cannot receive pair");Pass(legacy.Items.Count==3,"denial keeps old inventory exact");
  var blocked=Inventory();blocked.SetRootMedicineSlots([3]);Reject(()=>blocked.ApplyRootWeaponPair(completed),"medicine occupied slot rejects whole pair");Pass(blocked.Items.Count==3,"failed pair has no partial mutation");
  Reject(()=>new MobileEquipmentState(ObjGuid.Create(id,11),Body(true),tumoDemo:true,luohanRoot:true),"cold five requires exact negotiated capability");
  Pass(new MobileEquipmentState(ObjGuid.Create(id,11),Body(true),tumoDemo:true,luohanRoot:true,allowRootWeaponExtension:true).Items.Count==5,"cold five exact capability accepted");
  Pass(MobileRootWeaponSupplyContract.ValidRequest(2702,req)&&!MobileRootWeaponSupplyContract.ValidRequest(2701,req),"strict finite action shape");
  Pass(!MobileRootWeaponSupplyContract.ValidRequest(2702,req with{ExpectedStateSequence=0}),"grant requires exact published view sequence");
  string json=System.Text.Encoding.UTF8.GetString(WireJson.Encode(req));
  try{_=JsonSerializer.Deserialize<MobileRootWeaponSupplyRequest>(json[..^1]+",\"legacySkill\":116}",WireJson.Options);throw new Exception("unknown schema accepted");}catch(JsonException){Pass(true,"unknown legacy schema field rejected no fallback");}
  Pass(!System.Text.Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("rootWeaponSupply"),"absent nullable capability preserves old auth JSON");
  Console.WriteLine("PAIRFINALPASS "+n);
 }
}
