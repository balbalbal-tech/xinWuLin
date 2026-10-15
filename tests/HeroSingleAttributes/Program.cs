using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
int checks=0;
void Check(bool condition,string name){if(!condition)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
void Reject(Action a,string name){try{a();}catch(Exception e)when(e is ProtocolException or InvalidDataException or InvalidOperationException || e is TargetInvocationException {InnerException:ProtocolException or InvalidDataException or InvalidOperationException}){Check(true,name);return;}throw new Exception(name);}
const BindingFlags all=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
var type=typeof(MobileBootstrapClient);var hero=ObjGuid.Create(77,11);var instance=InstGuid.Create(1,25,1);
void Set(MobileBootstrapClient c,string p,object v)=>type.GetProperty(p,all)!.SetValue(c,v);
void Receive(MobileBootstrapClient c,Packet packet)=>type.GetMethod("HandleWorld",all)!.Invoke(c,[packet]);
AttributeUpdate Single(ushort op,ushort slot,ulong bits,ObjGuid? guid=null)=>new(op,guid??hero,ObjectPropertyType.Hero,[new(slot,bits)]);
Packet Packet(ushort op,ushort slot,ulong bits,ObjGuid? guid=null)=>AttributeCodec.Encode(Single(op,slot,bits,guid));
HeroCreateBody Body(){var b=new HeroCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=instance,Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){Name="hero",CreateConfigId=1011}};b.Values32[4]=1;b.Values64[3]=80;b.Values64[4]=100;return b;}
MobileAttributeState Mount(MobileBootstrapClient c)
{
 var owner=Activator.CreateInstance(type.GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!,all,null,[c.InstanceId,c.ConnectionGeneration,c.AuthenticationGeneration,hero],null)!;
 type.GetField("_worldOwner",all)!.SetValue(c,owner);type.GetField("_selectingCharacter",all)!.SetValue(c,77u);
 Set(c,"EnteredMap",new PlayerEnterMap(hero,instance,default,new(0,0,1)));Set(c,"Phase",MobileBootstrapPhase.InMap);
 var body=Body();var projection=new MobileHeroPresentation(hero,instance,default,900,"hero",1,80,100,0,false);
 var state=new MobileAttributeState(new(c.InstanceId,c.ConnectionGeneration,c.ScopeEpoch,hero,projection),ObjectPropertyType.Hero,body.Values64,c.EnableTwoPlayer?body.Values32:null);
 Set(c,"HeroAttributes",state);Set(c,"Presentation",new MobileBootstrapSnapshot(new(c.InstanceId,c.ConnectionGeneration,c.ScopeEpoch,hero,instance,default),true,projection,new Dictionary<ObjGuid,MobileNpcPresentation>(),state));
 ((Dictionary<ObjGuid,CreateObjectMessage>)type.GetField("_objects",all)!.GetValue(c)!).Add(hero,new(hero,body));return state;
}
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableTwoPlayer:true);
var state=Mount(client);int notifications=0;state.PropertyChanged+=_=>notifications++;
Check(Packet(86,9,0).Payload.Length==14&&Packet(87,3,0).Payload.Length==18,"existing codec exact14/18 single wire widths");
Receive(client,Packet(86,9,0x80000000));Check(state.ReadRaw32(9)==int.MinValue&&notifications==0,"86 preserves signed raw negative-zero bits without notification");
Receive(client,Packet(86,10,(uint)BitConverter.SingleToInt32Bits(2.5f)));Check(state.ReadRaw32(10)==BitConverter.SingleToInt32Bits(2.5f)&&notifications==0,"86 turn rate writes only admitted slot");
Receive(client,Packet(87,3,61));Receive(client,Packet(87,4,120));Check(state.ReadRaw(3)==61&&state.ReadRaw(4)==120&&notifications==0&&state.AppliedMessages==4,"87 HP pair is two silent raw writes");
Check(client.Presentation.CurrentHp==61&&client.Presentation.CurrentMaxHp==120,"current immutable snapshot projects new raw health");
var mask=new byte[10];mask[0]=8;Receive(client,AttributeCodec.Encode(new(85,hero,ObjectPropertyType.Hero,[new(3,62)],mask)));
Check(notifications==1&&state.ReadRaw(3)==62,"existing85 still raises its original notification");
var prior=state.AppliedMessages;
Reject(()=>Receive(client,Packet(86,8,0)),"unsupported32 slot rejected without default");
Reject(()=>Receive(client,Packet(87,5,0)),"unsupported64 slot rejected");
Reject(()=>Receive(client,Packet(86,9,0x7fc00000)),"NaN does not enter finite current speed domain");
Reject(()=>Receive(client,Packet(87,3,ulong.MaxValue)),"unsupported signed health rejected without narrowing");
var valid=Packet(87,3,1);Reject(()=>Receive(client,new(87,valid.Payload.Concat(new byte[]{1}).ToArray())),"trailing bytes rejected before mutation");
Reject(()=>Receive(client,new(87,valid.Payload[..^1])),"truncated raw64 rejected before mutation");
Reject(()=>Receive(client,Packet(87,3,1,ObjGuid.Create(88,11))),"remote single support is not silently invented");
Check(state.AppliedMessages==prior&&state.ReadRaw(3)==62&&notifications==1,"all rejected packets preserve prior state and notifications");
Receive(client,MobileWorldCodec.EncodeLeaveMap(new(hero,instance)));Check(!state.Active&&client.HeroAttributes is null,"43 retires old self attributes");
Receive(client,Packet(87,3,11));Check(client.Phase==MobileBootstrapPhase.AwaitingLoad&&client.HeroAttributes is null,"decoded old single during43 wait cannot revive state");
Reject(()=>Receive(client,new(87,valid.Payload[..^1])),"waiting old single still requires full decode");
Reject(()=>state.ApplyHeroSingleLimited(Single(87,3,4)),"retired attribute reference cannot write");
Receive(client,MobileWorldCodec.EncodeLoadMap(new(hero,instance,default)));Receive(client,Packet(87,3,12));Check(client.HeroAttributes is null,"44 loading single cannot seed next creation");
Set(client,"Phase",MobileBootstrapPhase.AwaitingEnter);Reject(()=>Receive(client,Packet(87,3,13)),"single before42/82 is rejected not buffered");
Receive(client,MobileWorldCodec.EncodeEnterMap(new(hero,instance,default,new(0,0,1))));Receive(client,MobileWorldCodec.EncodeCreateObject(new(hero,Body()),hero));
var fresh=client.HeroAttributes!;Check(!ReferenceEquals(fresh,state)&&fresh.ReadRaw(3)==80,"new82 initializes fresh authoritative attributes");
Receive(client,Packet(87,3,77));Check(fresh.ReadRaw(3)==77&&client.Presentation.CurrentHp==77,"single attaches only to current creation");
Set(client,"ConnectionGeneration",client.ConnectionGeneration+1);Reject(()=>Receive(client,Packet(87,3,5)),"replacement connection rejects old owner");Check(fresh.ReadRaw(3)==77,"old owner rejection preserves new data");
using var fixture=new MobileBootstrapClient(requireGodotPresentation:true,enableOwnerHpAdmission:true);var hp=Mount(fixture);int hpEvents=0;hp.PropertyChanged+=_=>hpEvents++;
Receive(fixture,Packet(87,3,40));Check(hp.ReadRaw(3)==40&&hpEvents==0,"ownerHP fixture admits only silent87 HP");
Reject(()=>Receive(fixture,Packet(87,4,90)),"ownerHP fixture does not expand maximum domain");Reject(()=>Receive(fixture,Packet(86,9,0)),"ownerHP fixture has no invented32 storage");
Console.WriteLine($"PASS {checks} Hero single attribute checks");
