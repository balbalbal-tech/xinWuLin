using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.MobileWorldProtocol;
int checks=0;
void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(ProtocolException){rejected=true;}Check(rejected,label);}
byte[] Bytes(Action<BinaryWriter> write){using var m=new MemoryStream();using var w=new BinaryWriter(m);write(w);return m.ToArray();}
void Vec(BinaryWriter w,Vector3f v){w.Write(v.X);w.Write(v.Y);w.Write(v.Z);}
void Exact(Packet actual,ushort op,byte[] expected){Check(actual.Opcode==op,"opcode");Check(actual.Payload.SequenceEqual(expected),"independent byte oracle "+op);}
var p=new Vector3f(1.25f,-2.5f,3.75f);var d=new Vector3f(-4,5,-6);var t=new Vector3f(7,8,9);
const uint epoch=0x12345678, key=0x89abcdef;
var hero=ObjGuid.Create(0x12345678,11,0xabcd);var remote=ObjGuid.Create(0x23456789,11,0xbcde);
var walk=new MobileWalkRequest(epoch,p,d,t,.5f,3,[p,t]);
var walkBytes=Bytes(w=>{w.Write(epoch);Vec(w,p);Vec(w,d);Vec(w,t);w.Write(.5f);w.Write(3u);w.Write(2u);Vec(w,p);Vec(w,t);});
Exact(MobileWorldCodec.EncodeWalkRequest(walk),47,walkBytes);Check(walkBytes.Length==76,"47 length");
var decoded=MobileWorldCodec.DecodeWalkRequest(new(47,walkBytes));Check(decoded.PathIndex==3&&decoded.Points.Count==2,"index is absolute start, not index into suffix");
foreach(var pair in new[]{(4096u,0),(4095u,1),(0u,4096)})Check(MobileWorldCodec.DecodeWalkRequest(MobileWorldCodec.EncodeWalkRequest(walk with{PathIndex=pair.Item1,Points=new Vector3f[pair.Item2]})).PathIndex==pair.Item1,"bounded index boundary");
foreach(var pair in new[]{(4097u,0),(4096u,1),(uint.MaxValue,0)}){
 Reject(()=>MobileWorldCodec.EncodeWalkRequest(walk with{PathIndex=pair.Item1,Points=new Vector3f[pair.Item2]}),"encode invalid index");
 var b=Bytes(w=>{w.Write(epoch);Vec(w,p);Vec(w,d);Vec(w,t);w.Write(0f);w.Write(pair.Item1);w.Write((uint)pair.Item2);for(int i=0;i<pair.Item2;i++)Vec(w,p);});
 Reject(()=>MobileWorldCodec.DecodeWalkRequest(new(47,b)),"decode invalid index");}
var overflow=(byte[])walkBytes.Clone();BinaryPrimitives.WriteUInt32LittleEndian(overflow.AsSpan(48),uint.MaxValue);Reject(()=>MobileWorldCodec.DecodeWalkRequest(new(47,overflow)),"count overflow");
Exact(MobileWorldCodec.EncodeSpeedSettings(new(epoch,key,4.5f)),56,Bytes(w=>{w.Write(epoch);w.Write(key);w.Write(4.5f);}));
Exact(MobileWorldCodec.EncodeSpeedAcknowledgment(new(epoch,key)),57,Bytes(w=>{w.Write(epoch);w.Write(key);}));
var request=Bytes(w=>{w.Write(epoch);Vec(w,p);Vec(w,d);w.Write((byte)1);});
var notification=Bytes(w=>{w.Write(hero.Raw);w.Write(epoch);Vec(w,p);Vec(w,d);});
Exact(MobileWorldCodec.EncodeStopRequest(new(epoch,p,d,true)),49,request);Exact(MobileWorldCodec.EncodeStopNotification(new(hero,epoch,p,d)),49,notification);
Check(request.Length==29&&notification.Length==36,"direction-specific 49 lengths");
Reject(()=>MobileWorldCodec.DecodeStopRequest(new(49,notification)),"notification cannot decode as request");Reject(()=>MobileWorldCodec.DecodeStopNotification(new(49,request)),"request cannot decode as notification");
foreach(byte b in new byte[]{1,2,127,255}){request[^1]=b;Check(MobileWorldCodec.DecodeStopRequest(new(49,request)).IsKeepServerMoving,"all nonzero bool bytes");}
// Source-name migration preserves constructor position, deconstruction and exact49 wire.
var namedStop = new MobileStopRequest(SpeedEpoch: epoch, Position: p, Direction: d, IsKeepServerMoving: true);
Exact(MobileWorldCodec.EncodeStopRequest(namedStop),49,Convert.FromHexString("785634120000a03f000020c000007040000080c00000a0400000c0c001"));
var (namedEpoch, namedPosition, namedDirection, namedKeepMoving) = namedStop;
Check(namedEpoch == epoch && namedPosition == p && namedDirection == d && namedKeepMoving, "named constructor and deconstruction preserve field order");
Check(namedStop == new MobileStopRequest(epoch,p,d,true), "record equality unchanged");
var renamedFalse = namedStop with { IsKeepServerMoving = false };
Check(!renamedFalse.IsKeepServerMoving && namedStop.IsKeepServerMoving, "record with preserves original and changes only final flag");
foreach(bool keep in new[]{false,true})
{
 var expectedStop = Bytes(w=>{w.Write(epoch);Vec(w,p);Vec(w,d);w.Write((byte)(keep?1:0));});
 Exact(MobileWorldCodec.EncodeStopRequest(namedStop with { IsKeepServerMoving=keep }),49,expectedStop);
 Check(MobileWorldCodec.DecodeStopRequest(new(49,expectedStop)).IsKeepServerMoving==keep,"both semantic flag values roundtrip");
}
for(int rawFlag=0;rawFlag<256;rawFlag++)
{
 var flagBytes=Bytes(w=>{w.Write(epoch);Vec(w,p);Vec(w,d);w.Write((byte)rawFlag);});
 var flagRequest=MobileWorldCodec.DecodeStopRequest(new(49,flagBytes));
 Check(flagRequest.IsKeepServerMoving==(rawFlag!=0),"source Read(bool) accepts every nonzero byte");
 Check(MobileWorldCodec.EncodeStopRequest(flagRequest).Payload[^1]==(rawFlag==0?0:1),"source Write(bool) canonicalizes true to1");
}
string stopJson=JsonSerializer.Serialize(namedStop);
using(var stopDocument=JsonDocument.Parse(stopJson))
{
 var fields=stopDocument.RootElement.EnumerateObject().Select(x=>x.Name).ToArray();
 Check(fields.Length==4 && fields.Count(x=>x=="IsKeepServerMoving")==1 && !fields.Contains("OffMesh"),"JSON has one canonical flag, no duplicate legacy alias");
}
Check(JsonSerializer.Deserialize<MobileStopRequest>(stopJson)==namedStop,"canonical record JSON roundtrip");
foreach(float bad in new[]{0f,-1f,float.NaN,float.PositiveInfinity,float.NegativeInfinity})Reject(()=>MobileWorldCodec.DecodeSpeedSettings(new(56,Bytes(w=>{w.Write(epoch);w.Write(key);w.Write(bad);}))),"invalid inbound speed");
foreach(ushort op in new ushort[]{48,50,51,52,53,54})Reject(()=>MobileWorldCodec.DecodeWalkRequest(new(op,walkBytes)),"unsupported opcode cannot alias 47");
// Independent minimal creation oracle, with sentinel values in fixed arrays and every fixed Locatable field.
byte[] Creation(ObjGuid guid,int n32,int n64,bool player)=>Bytes(w=>{
 w.Write(guid.Raw);for(int i=0;i<n32;i++)w.Write(0x12340000+i);for(int i=0;i<n64;i++)w.Write(0x1234567800000000L+i);
 w.Write(0xabcdef1234567890UL);Vec(w,p);Vec(w,d);w.Write(0x11223344u);w.Write(0x55667788u);w.Write(-123);w.Write(0UL);w.Write(0UL);
 w.Write(0x12345678u);w.Write((byte)0);w.Write((byte)0);w.Write((byte)0);w.Write((byte)0);w.Write((ushort)0);for(int i=0;i<3;i++)w.Write((ushort)0);
 if(player)w.Write(new byte[34]);else{w.Write(0x99887766u);w.Write((ushort)0);}
});
ObjectCreateBody Model(bool player){ObjectCreateBody b=player?new PlayerCreateBody():new CreatureCreateBody();for(int i=0;i<b.Values32.Length;i++)b.Values32[i]=0x12340000+i;for(int i=0;i<b.Values64.Length;i++)b.Values64[i]=0x1234567800000000L+i;b.Locatable=new(){InstanceGuidConsumedDiscarded=new(0xabcdef1234567890UL),Position=p,Direction=d,ModelId=0x11223344,SpawnElapsedMilliseconds=0x55667788,LifeTimeMilliseconds=-123};b.Unit.CharPrototypeId=0x12345678;if(b is CreatureCreateBody c)c.Creature.SpawnId=0x99887766;return b;}
foreach(bool player in new[]{false,true}){
 var guid=player?remote:ObjGuid.Create(0x12345678,10,0xabcd);var body=Model(player);var bytes=Creation(guid,body.PropertyCount32,body.PropertyCount64,player);
 Check(bytes.Length==(player?910:382),"82 minimal length");Exact(MobileWorldCodec.EncodeCreateObject(new(guid,body),hero),82,bytes);
 var parsed=MobileWorldCodec.DecodeCreateObject(new(82,bytes),hero);Check(parsed.Body.GetType()==body.GetType(),"82 TID selects body");Check(parsed.Body.Values32[^1]==body.Values32[^1]&&parsed.Body.Values64[^1]==body.Values64[^1],"82 array offsets");
 for(int i=0;i<bytes.Length;i++)Reject(()=>MobileWorldCodec.DecodeCreateObject(new(82,bytes[..i]),hero),"82 truncation");Reject(()=>MobileWorldCodec.DecodeCreateObject(new(82,[..bytes,0]),hero),"82 trailing");
}
var full=new HeroCreateBody();var hp=MobileWorldCodec.EncodeCreateObject(new(hero,full),hero);Check(MobileWorldCodec.DecodeCreateObject(hp,hero).Body is HeroCreateBody,"hero selected only by session identity");Reject(()=>MobileWorldCodec.DecodeCreateObject(hp,remote),"hero tail cannot be consumed as remote");
Reject(()=>MobileWorldCodec.EncodeCreateObject(new(hero,new PlayerCreateBody()),hero),"no invented fullHero wire flag");Reject(()=>MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(1,12),new CreatureCreateBody()),hero),"unsupported object TID");
var pb=new PlayerCreateBody();pb.Player.VisibleEquipment.Add(new(){Slot=41});var pp=MobileWorldCodec.EncodeCreateObject(new(remote,pb),hero);Check(MobileWorldCodec.DecodeCreateObject(pp,hero).Body is PlayerCreateBody,"slot 41 valid");
// Empty strings and absent player path put first equipment slot at byte 896.
Check(BinaryPrimitives.ReadUInt32LittleEndian(pp.Payload.AsSpan(896))==41,"equipment slot oracle offset");
foreach(uint slot in new[]{42u,uint.MaxValue}){var bad=(byte[])pp.Payload.Clone();BinaryPrimitives.WriteUInt32LittleEndian(bad.AsSpan(896),slot);Reject(()=>MobileWorldCodec.DecodeCreateObject(new(82,bad),hero),"invalid inbound equipment slot");pb.Player.VisibleEquipment[0].Slot=slot;Reject(()=>MobileWorldCodec.EncodeCreateObject(new(remote,pb),hero),"invalid outbound equipment slot");}
foreach(var pair in new[]{(full.Hero.Inventory.Equipment,42u),(full.Hero.Inventory.Bag,128u),(full.Hero.Inventory.Bank,350u),(full.Hero.Inventory.LifeBag,300u),(full.Hero.Inventory.SeaPearlBag,300u),(full.Hero.Inventory.ElementSealBag,300u),(full.Hero.Inventory.WardrobeBag,128u)}){
 pair.Item1.Add(new(){Slot=pair.Item2-1});Check(MobileWorldCodec.DecodeCreateObject(MobileWorldCodec.EncodeCreateObject(new(hero,full),hero),hero).Body is HeroCreateBody,"inventory final valid index");pair.Item1[0].Slot=pair.Item2;Reject(()=>MobileWorldCodec.EncodeCreateObject(new(hero,full),hero),"inventory capacity is exclusive");pair.Item1.Clear();}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="independent binary oracles and bounds; no SDK host, network, renderer, or opcode 48 implementation"}));
