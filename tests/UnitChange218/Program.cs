using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
int n=0;void Check(bool b,string name){if(!b)throw new Exception(name);n++;Console.WriteLine("PASS "+name);}
void Reject(Action action,string name){try{action();}catch(Exception e)when(e is ProtocolException or InvalidDataException or InvalidOperationException){Check(true,name);return;}throw new Exception(name);}
var hero=ObjGuid.Create(77,11);var other=ObjGuid.Create(88,11);var inst=InstGuid.Create(1,25,1);
Packet Create(){var b=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=inst,Position=new(0,0,0),Direction=new(1,0,0)},Unit=new(){CharPrototypeId=900},Player=new(){Name="remote",CreateConfigId=1011,HasPlayerNavPath=true,PlayerNavPath=new(){TargetPosition=new(10,0,0),MovePathIndex=7,Points=[new(10,0,0)]}}};b.Values32[9]=BitConverter.SingleToInt32Bits(4);return MobileWorldCodec.EncodeCreateObject(new(other,b),hero);}
var keep=MobileWorldCodec.EncodeUnitMoveChange(new(other,0,2,default));
Check(keep.Payload.Length==16&&MobileWorldCodec.DecodeUnitMoveChange(keep).KeepDistance==2,"218 kind0 exact16 bytes");
var face=MobileWorldCodec.EncodeUnitMoveChange(new(other,1,0,new(4,float.MaxValue,8)));
Check(face.Payload.Length==24&&MobileWorldCodec.DecodeUnitMoveChange(face).FacePosition.Y==float.MaxValue,"218 kind1 exact24 and original finite face sentinel");
var registry=new New_DecodedOrdinaryRegistry(hero,1,true,true);var e=registry.Receive82(Create());var identity=e.CreationIdentity;
registry.ReceiveMoveChange(keep);
Check(e.PathCount==7&&e.PathMoving&&ReferenceEquals(identity,e.CreationIdentity)&&((PlayerCreateBody)e.Snapshot().Body).Player.PlayerNavPath.KeepDistance==2,"keep update preserves cursor path creation");
registry.ReceiveMoveChange(face);registry.AdvanceStopCorrections(.1f);
Check(Math.Abs(e.Snapshot().Body.Locatable.Position.X-.4f)<.0001&&e.PathCount==7,"face update preserves route and advances without restart");
var malformed=new Packet(218,keep.Payload.Concat(new byte[]{0}).ToArray());Reject(()=>registry.ReceiveMoveChange(malformed),"trailing data rejected before mutation");
Check(((PlayerCreateBody)e.Snapshot().Body).Player.PlayerNavPath.KeepDistance==2,"invalid packet no partial mutation");
Reject(()=>MobileWorldCodec.EncodeUnitMoveChange(new(other,2,0,default)),"unknown kind bounded rejection");
Reject(()=>MobileWorldCodec.EncodeUnitMoveChange(new(other,0,float.NaN,default)),"nonfinite keep bounded rejection");
Reject(()=>registry.ReceiveMoveChange(MobileWorldCodec.EncodeUnitMoveChange(new(hero,0,1,default))),"Hero outside ordinary receiver");
registry.Receive83(MobileWorldCodec.EncodeRemoveObject(other));Check(!registry.ReceiveMoveChange(keep)&&!e.Alive,"83 then218 unknown no recreation");
var replacement=registry.Receive82(Create());Check(!ReferenceEquals(identity,replacement.CreationIdentity)&&((PlayerCreateBody)replacement.Snapshot().Body).Player.PlayerNavPath.KeepDistance==0,"sameGUID82 no old keep inherited");
registry.Retire();Reject(()=>registry.ReceiveMoveChange(keep),"retired scope rejects218");
Console.WriteLine($"PASS {n} unit218 checks");
