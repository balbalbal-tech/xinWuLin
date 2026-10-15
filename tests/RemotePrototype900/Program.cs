using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
int n=0;void Check(bool b,string name){if(!b)throw new Exception(name);n++;Console.WriteLine("PASS "+name);}
var hero=ObjGuid.Create(77,11);var other=ObjGuid.Create(88,11);var inst=InstGuid.Create(1,25,1);
Packet Create(uint prototype){var b=new PlayerCreateBody {Locatable=new(){InstanceGuidConsumedDiscarded=inst,Direction=new(1,0,0)},Unit=new(){CharPrototypeId=prototype},Player=new(){Name="remote",CreateConfigId=1011}};b.Values32[4]=1;b.Values32[9]=BitConverter.SingleToInt32Bits(4);return MobileWorldCodec.EncodeCreateObject(new(other,b),hero);}
var scope=new New_OrdinaryRenderScope(hero,inst,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true);
try{scope.Receive(Create(1011));throw new Exception("accepted wrong prototype");}catch(InvalidDataException e){Check(e.Message=="ordinary_render_remote_prototype"&&scope.Registry.FindController(other)==null,"wrong prototype rejected before creation");}
scope.Receive(Create(900));var entry=scope.Registry.FindController(other)!;Check(entry.Snapshot().Body.Unit.CharPrototypeId==900,"actual configured900 admitted");
try{scope.Receive(Create(901));throw new Exception("accepted wrong refresh");}catch(InvalidDataException e){Check(e.Message=="ordinary_render_remote_prototype"&&ReferenceEquals(entry,scope.Registry.FindController(other))&&entry.Snapshot().Body.Unit.CharPrototypeId==900,"invalid refresh preserves original entry and prototype");}
var preview=new New_OrdinaryRenderScope(hero,inst,1);preview.Receive(Create(1011));Check(preview.Registry.FindController(other)!=null,"existing preview nonzero contract preserved");
Console.WriteLine($"PASS {n} prototype admission checks");
