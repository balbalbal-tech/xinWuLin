using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
int n=0;void Check(bool b,string why){if(!b)throw new Exception(why);n++;Console.WriteLine("PASS "+why);}
var hero=ObjGuid.Create(77,11);var other=ObjGuid.Create(88,11);var inst=InstGuid.Create(1,25,1);
PlayerCreateBody Body(int flags){var b=new PlayerCreateBody {Locatable=new(){InstanceGuidConsumedDiscarded=inst,Direction=new(1,0,0)},Unit=new(){CharPrototypeId=900},Player=new(){Name="remote",CreateConfigId=1011}};b.Values32[4]=1;b.Values32[9]=BitConverter.SingleToInt32Bits(4);b.Values32[22]=flags;return b;}
Packet Create(int flags)=>MobileWorldCodec.EncodeCreateObject(new(other,Body(flags)),hero);
Packet Update(ObjGuid guid,int flags,float? speed=null){var values=new List<AttributeValue>();var mask=new byte[5];if(speed.HasValue){mask[1]=2;values.Add(new(9,unchecked((uint)BitConverter.SingleToInt32Bits(speed.Value))));}mask[2]=64;values.Add(new(22,unchecked((uint)flags)));return AttributeCodec.Encode(new(84,guid,ObjectPropertyType.Player,values,mask));}
var s=new New_OrdinaryRenderScope(hero,inst,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true);s.Receive(Create(0x800));var e=s.Registry.FindController(other)!;var token=e.CreationIdentity;Check(s.Project(e).PlayerWalkMode,"initial82 flag selects Walk");
var p=Update(other,unchecked((int)0x80000000));Check(p.Payload.Length==17,"Player84 GUID+five-byte mask+I32 slot22");s.ReceiveRemoteAttributes(p);Check(!s.Project(e).PlayerWalkMode&&e.Snapshot().Body.Values32[22]==unchecked((int)0x80000000),"other bits preserved without inferred effects");
s.ReceiveRemoteAttributes(Update(other,unchecked((int)0x80000800),2));Check(s.Project(e).PlayerWalkMode&&e.Snapshot().Body.Values32[9]==BitConverter.SingleToInt32Bits(2)&&ReferenceEquals(token,e.CreationIdentity),"speed plus Walk update atomic and same creation");
try{s.ReceiveRemoteAttributes(Update(other,0,float.NaN));throw new Exception("invalid accepted");}catch(InvalidDataException){Check(s.Project(e).PlayerWalkMode&&e.Snapshot().Body.Values32[9]==BitConverter.SingleToInt32Bits(2),"invalid speed does not apply flag");}
s.Receive(Create(0));Check(!s.Project(e).PlayerWalkMode&&ReferenceEquals(token,e.CreationIdentity)&&e.Snapshot().Body.Values32[22]==0,"repeated82 replaces raw flags and clears overlay");
s.ReceiveRemoteAttributes(Update(ObjGuid.Create(999,11),0x800));Check(s.Registry.Count==1&&!s.Project(e).PlayerWalkMode,"unknown fully decoded noop");
Check(SourceEquippedLocomotion.Select(1,0,true,true).SourceClip=="z_move_m1"&&SourceEquippedLocomotion.Select(1,0,true,true).Index==10002&&SourceEquippedLocomotion.Select(1,0,true).SourceClip=="k_walk_m1"&&SourceEquippedLocomotion.Select(1,0,false,true).SourceClip=="k_stand2_m1","source Walk Run Stand selectors");
Console.WriteLine($"PASS {n} minimal field/selector checks; no producer or rendered-engine claim");
