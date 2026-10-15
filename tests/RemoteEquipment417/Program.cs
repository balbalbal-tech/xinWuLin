using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
int n=0;void Check(bool b,string name){if(!b)throw new Exception(name);n++;Console.WriteLine("PASS "+name);}
void Reject(Action a,string name){try{a();}catch(Exception e)when(e is ProtocolException or InvalidDataException){Check(true,name);return;}throw new Exception(name);}
var hero=ObjGuid.Create(77,11);var other=ObjGuid.Create(88,11);var inst=InstGuid.Create(1,25,1);
ItemInSlot Item(uint slot,uint id)=>new(){Slot=slot,Item=new(){SerialNumber=1,Guid=2,TypeId=id,Count=1,Owner=88,Creator=88}};
Packet Create(params ItemInSlot[] items){var b=new PlayerCreateBody {Locatable=new(){InstanceGuidConsumedDiscarded=inst,Position=new(1,0,0),Direction=new(1,0,0)},Unit=new(){CharPrototypeId=900},Player=new(){Name="remote",CreateConfigId=1011,VisibleEquipment=items.ToList(),HasPlayerNavPath=true,PlayerNavPath=new(){TargetPosition=new(10,0,0),MovePathIndex=4,Points=[new(10,0,0)]}}};b.Values32[4]=1;b.Values32[9]=BitConverter.SingleToInt32Bits(4);return MobileWorldCodec.EncodeCreateObject(new(other,b),hero);}
var item=Item(10,123);var packet=MobileWorldCodec.EncodeEquipmentReload(new(other,[item]));
Check(packet.Opcode==417&&packet.Payload.Length==42,"417 GUID8 count2 slot4 full status0 item28");
var decoded=MobileWorldCodec.DecodeEquipmentReload(packet);Check(decoded.Guid==other&&decoded.Equipment[0].Item.TypeId==123,"shared item roundtrip");
Reject(()=>MobileWorldCodec.DecodeEquipmentReload(new(417,packet.Payload[..^1])),"truncated full item rejected");
Reject(()=>MobileWorldCodec.DecodeEquipmentReload(new(417,[..packet.Payload,0])),"trailing payload rejected");
Reject(()=>MobileWorldCodec.DecodeEquipmentReload(packet,new(MaxCollectionCount:0)),"collection budget enforced");
var s=new New_OrdinaryRenderScope(hero,inst,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true,allowEquipment:true);s.Receive(Create());var e=s.Registry.FindController(other)!;var token=e.CreationIdentity;
s.ReceiveRemoteEquipment(packet);Check(ReferenceEquals(e,s.Registry.FindController(other))&&ReferenceEquals(token,e.CreationIdentity)&&e.PathCount==4&&e.PathMoving,"417 preserves creation and active path");
Check(s.Project(s.Registry.FindController(other)!).VisibleEquipment!.Single().Item.TypeId==123,"projection consumes current equipment");
item.Item.TypeId=999;decoded.Equipment[0].Item.TypeId=998;var mutable=e.Snapshot();((PlayerCreateBody)mutable.Body).Player.VisibleEquipment[0].Item.TypeId=997;
Check(((PlayerCreateBody)e.Snapshot().Body).Player.VisibleEquipment[0].Item.TypeId==123,"caller snapshots cannot mutate equipment state");
Reject(()=>s.ReceiveRemoteEquipment(MobileWorldCodec.EncodeEquipmentReload(new(other,[Item(10,9),Item(10,10)]))),"duplicate slot atomic reject");
Reject(()=>s.ReceiveRemoteEquipment(MobileWorldCodec.EncodeEquipmentReload(new(other,[Item(2,9),Item(42,10)]))),"invalid second slot atomic reject");
Check(s.Project(s.Registry.FindController(other)!).VisibleEquipment!.Single().Item.TypeId==123,"failed replacement leaves previous equipment intact");
s.ReceiveRemoteEquipment(MobileWorldCodec.EncodeEquipmentReload(new(ObjGuid.Create(999,11),[Item(2,9)])));Check(s.Registry.Count==1,"unknown full GUID creates nothing");
s.ReceiveRemoteEquipment(MobileWorldCodec.EncodeEquipmentReload(new(other,[])));Check(s.Project(s.Registry.FindController(other)!).VisibleEquipment!.Count==0,"empty417 clears all previous slots");
s.Receive(Create(Item(2,456)));Check(ReferenceEquals(token,e.CreationIdentity)&&s.Project(s.Registry.FindController(other)!).VisibleEquipment!.Single().Item.TypeId==456,"repeat82 replaces equipment overlay on same creation");
s.Receive(MobileWorldCodec.EncodeRemoveObject(other));s.Receive(Create());Check(!e.Alive&&!ReferenceEquals(token,s.Registry.FindController(other)!.CreationIdentity)&&s.Project(s.Registry.FindController(other)!).VisibleEquipment!.Count==0,"83 recreate has no old equipment");
Console.WriteLine($"PASS {n} equipment state checks");
