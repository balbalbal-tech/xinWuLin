using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
int n=0;void Check(bool v,string why){if(!v)throw new Exception(why);n++;Console.WriteLine("PASS "+why);}
var hero=ObjGuid.Create(77,11);var other=ObjGuid.Create(88,11);var instance=InstGuid.Create(1,25,1);
Packet Create(float speed){var b=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=instance,Position=new(1,0,2),Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){Name="远端",CreateConfigId=1011}};b.Values32[4]=1;b.Values32[9]=BitConverter.SingleToInt32Bits(speed);return MobileWorldCodec.EncodeCreateObject(new(other,b),hero);}
Packet Update(ushort slot,int bits){byte[] mask=new byte[5];mask[slot/8]|=(byte)(1<<(slot%8));return AttributeCodec.Encode(new(84,other,ObjectPropertyType.Player,new[]{new AttributeValue(slot,unchecked((uint)bits))},mask));}
var scope=new New_OrdinaryRenderScope(hero,instance,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true);scope.Receive(Create(4));var entry=scope.Registry.FindController(other)!;var identity=entry.CreationIdentity;
Check(scope.Project(entry).MoveSpeedRaw32==BitConverter.SingleToInt32Bits(4)&&scope.Project(entry).RemotePlayerRunAnimationSpeed==3,"82 raw4 gives rate3");
foreach(var (speed,rate) in new[]{(2f,1f),(1f,0f),(.5f,-.5f),(0f,-1f),(3.5f,2.5f)}){scope.ReceiveRemoteAttributes(Update(9,BitConverter.SingleToInt32Bits(speed)));Check(scope.Project(entry).RemotePlayerRunAnimationSpeed==rate,"84 raw"+speed+" gives rate"+rate);}
Check(ReferenceEquals(identity,entry.CreationIdentity)&&scope.Project(entry).Position==new Vector3f(1,0,2),"speed update preserves entry and position");
scope.ReceiveRemoteAttributes(Update(22,0x800));Check(scope.Project(entry).PlayerWalkMode,"Walk flag preserved independently");
scope.Receive(Create(4));Check(scope.Project(entry).RemotePlayerRunAnimationSpeed==3&&!scope.Project(entry).PlayerWalkMode&&ReferenceEquals(identity,entry.CreationIdentity),"full82 resets speed and flag overlays on same entry");
var plain=new New_OrdinaryRenderProjection(other,OrdinaryAssetContract.Male1011,default,"plain",false);Check(plain.RemotePlayerRunAnimationSpeed is null,"unconfigured Actor has no remote rate");
scope.Retire();Check(!scope.Current(entry),"retirement keeps existing owner fence");Console.WriteLine($"PASS {n} remote run-rate checks");
