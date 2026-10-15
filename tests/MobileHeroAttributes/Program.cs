using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
int n=0;void Check(bool value,string name){if(!value)throw new Exception(name);n++;Console.WriteLine("PASS "+name);}
var hero=ObjGuid.Create(77,11);var instance=InstGuid.Create(1,25,1);
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableTwoPlayer:true);
const BindingFlags all=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;var t=typeof(MobileBootstrapClient);
var owner=Activator.CreateInstance(t.GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!,all,null,[client.InstanceId,client.ConnectionGeneration,client.AuthenticationGeneration,hero],null)!;
t.GetField("_worldOwner",all)!.SetValue(client,owner);t.GetProperty("EnteredMap")!.SetValue(client,new PlayerEnterMap(hero,instance,default,new(1,0,0)));t.GetProperty("Phase")!.SetValue(client,MobileBootstrapPhase.InMap);
var h=new MobileHeroPresentation(hero,instance,default,900,"self",1,10,20,0,false);
var body=new HeroCreateBody();body.Values64[3]=10;body.Values64[4]=20;
var state=new MobileAttributeState(new(client.InstanceId,client.ConnectionGeneration,client.ScopeEpoch,hero,h),ObjectPropertyType.Hero,body.Values64,body.Values32);
t.GetProperty("HeroAttributes")!.SetValue(client,state);t.GetProperty("Presentation")!.SetValue(client,new MobileBootstrapSnapshot(null,true,h,new Dictionary<ObjGuid,MobileNpcPresentation>(),state));
((Dictionary<ObjGuid,CreateObjectMessage>)t.GetField("_objects",all)!.GetValue(client)!).Add(hero,new(hero,body));
var handle=t.GetMethod("HandleWorld",all)!;
Packet Attr(ushort opcode,params (ushort,ulong)[] pairs){var mask=new byte[opcode==84?5:10];foreach(var(i,_)in pairs)mask[i/8]|=(byte)(1<<(i%8));return AttributeCodec.Encode(new(opcode,hero,ObjectPropertyType.Hero,pairs.Select(v=>new AttributeValue(v.Item1,v.Item2)),mask));}
void Receive(Packet packet)=>handle.Invoke(client,[packet]);
ulong Bits(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
Receive(Attr(84,(9,Bits(7)),(10,Bits(90))));Check(state.ReadRaw32(9)==BitConverter.SingleToInt32Bits(7)&&state.ReadRaw32(10)==BitConverter.SingleToInt32Bits(90),"self84 fullGUID raw speed pair");
Check(client.RepeatedPath is null&&!client.NativeClock.Pending,"84 creates no movement or clock handshake");
bool atomic=false;state.PropertyChanged+=i=>{if(i==1003)atomic=state.ReadRaw(3)==30&&state.ReadRaw(4)==60;};Receive(Attr(85,(3,30),(4,60)));
Check(atomic&&client.Presentation.CurrentHp==30&&client.Presentation.CurrentMaxHp==60&&client.Presentation.CurrentHpRatio==.5,"85 pair atomic before notification and HUD denominator current");
Check(!client.Presentation.OwnerHpFixture&&!h.IsDead,"ordinary self update not fixture or death");
Receive(Attr(85,(4,0)));Check(client.Presentation.CurrentMaxHp==0&&client.Presentation.CurrentHpRatio==0,"max0 clears denominator and fill");
try{Receive(Attr(84,(9,Bits(9)),(10,Bits(float.NaN))));throw new Exception("accepted");}catch(TargetInvocationException e)when(e.InnerException is InvalidDataException){Check(state.ReadRaw32(9)==BitConverter.SingleToInt32Bits(7),"invalid second speed no partial write");}
try{Receive(Attr(85,(3,2),(5,1)));throw new Exception("accepted");}catch(TargetInvocationException e)when(e.InnerException is InvalidDataException){Check(state.ReadRaw(3)==30,"unsupported slot rejects whole pair");}
Receive(MobileWorldCodec.EncodeLeaveMap(new(hero,instance)));Check(!state.Active&&client.HeroAttributes is null,"43 retires old self overlay");Receive(Attr(85,(3,99)));Check(client.HeroAttributes is null,"old43 queued85 cannot recreate state");
t.GetProperty("Phase")!.SetValue(client,MobileBootstrapPhase.Loading);t.GetProperty("EnteredMap")!.SetValue(client,null);Receive(Attr(85,(3,99)));Check(client.HeroAttributes is null,"loading uses selected owner GUID without old EnteredMap");
var replacement=new MobileAttributeState(new(client.InstanceId,client.ConnectionGeneration,client.ScopeEpoch+1,hero,new object()),ObjectPropertyType.Hero,body.Values64,body.Values32);Check(replacement.ReadRaw(3)==10&&replacement.ReadRaw32(9)==0,"new82 state resets old overlays");
var fixture=new MobileAttributeState(new(client.InstanceId,0,0,hero,new object()),ObjectPropertyType.Hero,body.Values64);fixture.Apply(AttributeCodec.Decode(Attr(85,(3,5)),ObjectPropertyType.Hero));Check(fixture.OwnerHpFixture&&fixture.ReadRaw(3)==5,"old single85 fixture API retained");
Console.WriteLine($"PASS {n} self attribute checks");
