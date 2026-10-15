using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
int n=0;void Check(bool b,string name){if(!b)throw new Exception(name);n++;Console.WriteLine("PASS "+name);}
void Reject(Action a,string name){try{a();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException or ProtocolException){Check(true,name);return;}throw new Exception(name);}
var hero=ObjGuid.Create(77,11);uint[] types=[1001,1010,2249,2171,2177,7595];
var body=new HeroCreateBody();body.Hero.Inventory.BagCapacity=64;body.Hero.Inventory.Bag=types.Select((id,i)=>new ItemInSlot{Slot=(uint)i,Item=new(){SerialNumber=(uint)i+1,Guid=(uint)i+1,TypeId=id,Owner=77,Creator=77,Count=1}}).ToList();
var state=new MobileEquipmentState(hero,body);Check(state.Items.Count==6&&state.Equipment.Count==0,"Hero82 actual six items");
var request=state.Begin(state.Items[0]);var reader=new PacketReader(request.Payload);Check(request.Opcode==98&&reader.U32()==0&&reader.U32()==uint.MaxValue&&state.Busy,"real98 original two slots");reader.EnsureEnd();
var swap=MobileWorldCodec.DecodeInventorySwap(MobileWorldCodec.EncodeInventorySwap(new(1,0,0,10)));state.ApplySwap(swap);Check(state.Items.Single(i=>i.Guid==1).Storage==0&&state.Busy,"106 swaps actual inventory before ack");Check(state.AppearanceEquipment.Count==0&&state.AppearanceRevision==1,"106 does not reload appearance before417");
Reject(()=>state.Acknowledge(new(101,[])),"wrong ack rejected");
state.Acknowledge(new(99,[]));state.CheckVisible(state.Equipment);Check(!state.Busy&&state.Equipment.Single().Item.TypeId==1001,"99 plus matching417 releases busy");Check(state.AppearanceEquipment.Single().Item.TypeId==1001&&state.AppearanceRevision==2,"417 publishes checked appearance");
var before=state.Revision;Reject(()=>state.ApplySwap(new(1,1,0,2)),"weapon to armor slot rejects atomically");Check(state.Revision==before&&state.Items.Single(i=>i.Guid==2).Storage==1,"failed swap leaves inventory unchanged");
var equipped=state.Items.Single(i=>i.Storage==0);request=state.Begin(equipped);reader=new(request.Payload);Check(request.Opcode==100&&reader.U32()==10&&reader.U32()==0,"100 chooses actual free bag slot");state.ApplySwap(new(0,10,1,0));state.Acknowledge(new(101,[]));state.CheckVisible([]);Check(!state.Busy&&state.Equipment.Count==0,"unequip confirmed by empty417");
Reject(()=>state.ApplyCreate(new(1,body.Hero.Inventory.Bag[0])),"duplicate102 cannot overwrite live item");
var facade=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentPreview:true);Check(facade.EnableEquipmentPreview&&facade.EnableTwoPlayer&&!facade.EnableCrossMap,"exact preview derives only required capability");
Reject(()=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentPreview:true,enableTwoPlayer:true),"new and old explicit profiles conflict");
state.Retire();Reject(()=>state.Begin(equipped),"retired inventory cannot send");Console.WriteLine($"PASS {n} equipment preview state checks");
