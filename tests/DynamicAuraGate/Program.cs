using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.MobileAttributeProtocol;
using Packet=Jianxia2.MobileWorldProtocol.Packet;
int count=0;void Check(bool yes,string name){if(!yes)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
var type=typeof(MobileBootstrapClient);var hero=ObjGuid.Create(77,11);var instance=InstGuid.Create(1,25,1);
void Set(MobileBootstrapClient c,string p,object value)=>type.GetProperty(p,flags)!.SetValue(c,value);
void Receive(MobileBootstrapClient c,Packet p)=>type.GetMethod("HandleWorld",flags)!.Invoke(c,[p]);
using var doc=JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[0,0,20,0,20,20,0,20],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]}""");
var nav=NavigationMesh.FromJson(doc.RootElement);
HeroCreateBody Body(bool dead,int aura,long hp=80){var b=new HeroCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=instance,Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900,IsDead=dead},Player=new(){Name="hero",CreateConfigId=1011}};b.Values32[4]=1;b.Values32[13]=aura;b.Values64[3]=hp;b.Values64[4]=100;return b;}
MobileBootstrapClient Mount(bool repeated,bool dead,int aura,long hp=80)
{
 var c=new MobileBootstrapClient(requireGodotPresentation:true,enableOnePath:!repeated,enableRepeatedPath:repeated);
 var owner=Activator.CreateInstance(type.GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!,flags,null,[c.InstanceId,c.ConnectionGeneration,c.AuthenticationGeneration,hero],null)!;
 type.GetField("_worldOwner",flags)!.SetValue(c,owner); type.GetField("_selectingCharacter",flags)!.SetValue(c,77u);
 Set(c,"EnteredMap",new PlayerEnterMap(hero,instance,default,new(0,0,1)));Set(c,"Phase",MobileBootstrapPhase.InMap);
 Receive(c,MobileWorldCodec.EncodeCreateObject(new(hero,Body(dead,aura,hp)),hero));
 if(repeated){c.RepeatedPath!.SetNavigation(nav);c.RepeatedPath.Install(new(1,2,4));c.RepeatedPath.DrainActions();c.RepeatedPath.AcknowledgmentQueued();}
 else {c.OnePath!.SetNavigation(nav);c.OnePath.Install(new(1,2,4));c.OnePath.AcknowledgmentQueued();}
 // Hold the production writer chain. Any accidental enqueue changes its task,
 // even with no socket, before a packet can leave the facade.
 type.GetField("_movementTail",flags)!.SetValue(c,new TaskCompletionSource().Task);return c;
}
bool Start(MobileBootstrapClient c)=>c.EnableRepeatedPath?c.RequestRepeatedPath(new(4,0,4)):c.RequestOnePath(new(4,0,4));
object Tail(MobileBootstrapClient c)=>type.GetField("_movementTail",flags)!.GetValue(c)!;
foreach(bool repeated in new[]{false,true})
{
 foreach(var (dead,aura) in new[]{(true,0),(false,32),(false,64),(false,117512160)})
 {
  using var c=Mount(repeated,dead,aura);var tail=Tail(c);var before=c.NoPendingProofBarriers;
  Check(!Start(c),$"{repeated} dead={dead} aura={aura} refuses actual path request");
  Check(ReferenceEquals(tail,Tail(c))&&before==c.NoPendingProofBarriers,"denial precedes writer/barrier mutation");
  Check(repeated?c.RepeatedPath!.ActiveOperation is null&&!c.RepeatedPath.Motion.Moving:!c.OnePath!.Used&&!c.OnePath.Motion.Moving,"denial precedes prediction and one-shot consumption");
 }
 foreach(int aura in new[]{0,1,unchecked((int)0x80000000)})
 {
  using var c=Mount(repeated,false,aura,hp:0);var tail=Tail(c);
  Check(Start(c)&&!ReferenceEquals(tail,Tail(c)),"normal and unrelated aura bits allow path even when HP=0 without dead flag");
  var received=(HeroCreateBody)c.Objects[hero].Body;received.Unit.IsDead=true;received.Values32[13]=117512160;
  Check(repeated?c.RequestRepeatedStop():c.RequestOnePathStop(),"terminal stop remains available despite start-only death/aura gate");
 }
 using var retired=Mount(repeated,false,0);retired.Disconnect();Check(!Start(retired),"retired facade cannot start");
}
using(var c=Mount(true,true,0))
{
 var old=c.RepeatedPath!;type.GetMethod("RetireMapScope",flags)!.Invoke(c,null);
 Set(c,"EnteredMap",new PlayerEnterMap(hero,instance,default,new(0,0,1)));Set(c,"Phase",MobileBootstrapPhase.InMap);
 Receive(c,MobileWorldCodec.EncodeCreateObject(new(hero,Body(false,0)),hero));
 c.RepeatedPath!.SetNavigation(nav);c.RepeatedPath.Install(new(2,3,4));c.RepeatedPath.DrainActions();c.RepeatedPath.AcknowledgmentQueued();
 Check(old.IsRetired&&Start(c),"new82 reads fresh alive body rather than caching old dead gate");
}

Packet Aura(ushort opcode,uint value,ushort index=13)
{
 byte[]? mask=null;if(opcode==84){mask=new byte[5];mask[index/8]=(byte)(1<<(index%8));}
 return opcode==84 ? AttributeCodec.Encode(new(opcode,hero,ObjectPropertyType.Hero,[new(index,value)],mask!)) : AttributeCodec.Encode(new(opcode,hero,ObjectPropertyType.Hero,[new(index,value)]));
}
void Reject(Action action,string name){try{action();}catch(Exception e)when(e is InvalidDataException or ProtocolException || e is TargetInvocationException {InnerException:InvalidDataException or ProtocolException}){Check(true,name);return;}throw new Exception(name);}
foreach(bool repeated in new[]{false,true})
{
 using var c=Mount(repeated,false,32);var attrs=c.HeroAttributes!;int notes=0;attrs.PropertyChanged+=i=>{Check(i==13,"84 notifies raw slot13");notes++;};
 var initial=(HeroCreateBody)c.Objects[hero].Body;
 Check(!Start(c),"initial root blocks path");
 Receive(c,Aura(86,0));Check(attrs.ReadRaw32(13)==0&&notes==0&&initial.Values32[13]==32,"86 silently updates overlay, leaves immutable82 raw initial");
 Receive(c,Aura(84,64));var tail=Tail(c);Check(!Start(c)&&ReferenceEquals(tail,Tail(c))&&notes==1,"new84 restriction blocks before writer");
 Receive(c,Aura(86,0x80000000));Check(attrs.ReadRaw32(13)==int.MinValue&&notes==1,"86 high-bit aura retained without float filter or notification");
 Check(Start(c),"restriction removal immediately permits actual input despite rooted82");
 Check(repeated?c.RequestRepeatedStop():c.RequestOnePathStop(),"normal stop remains supported");
 var before=attrs.ReadRaw32(13);var updates=attrs.AppliedMessages;
 Reject(()=>Receive(c,AttributeCodec.Encode(new(87,hero,ObjectPropertyType.Hero,[new(3,1)]))),"aura-only profile does not gain self HP87");
 Reject(()=>Receive(c,Aura(86,0,9)),"aura-only profile does not gain self speed86");
 Reject(()=>Receive(c,Aura(84,0,10)),"aura-only profile does not gain self turn84");
 var packet=Aura(86,32);Reject(()=>Receive(c,new(86,packet.Payload[..^1])),"truncated86 rejected");
 Reject(()=>Receive(c,new(84,Aura(84,32).Payload.Concat(new byte[]{0}).ToArray())),"trailing84 rejected");
 Check(attrs.ReadRaw32(13)==before&&attrs.AppliedMessages==updates,"bad inputs preserve overlay");
 Receive(c,MobileWorldCodec.EncodeLeaveMap(new(hero,instance)));Check(!attrs.Active&&c.HeroAttributes is null,"43 retires aura overlay");
 Receive(c,Aura(84,32));Receive(c,Aura(86,64));Check(c.HeroAttributes is null,"between43/44 old84/86 cannot create state");
 Receive(c,MobileWorldCodec.EncodeLoadMap(new(hero,instance,default)));Receive(c,Aura(86,32));Check(c.HeroAttributes is null,"44 loading discards decoded old86");
 Set(c,"Phase",MobileBootstrapPhase.AwaitingEnter);Reject(()=>Receive(c,Aura(86,32)),"pre82 aura not buffered");
 Receive(c,MobileWorldCodec.EncodeEnterMap(new(hero,instance,default,new(0,0,1))));Receive(c,MobileWorldCodec.EncodeCreateObject(new(hero,Body(false,0)),hero));
 Check(c.HeroAttributes is {Active:true} fresh&&!ReferenceEquals(fresh,attrs)&&fresh.ReadRaw32(13)==0,"new82 resets prior aura and owns fresh overlay");
}
// The pre-existing TwoPlayer finite domain additionally retains speed/health.
using(var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableTwoPlayer:true))
{
 var owner=Activator.CreateInstance(type.GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!,flags,null,[c.InstanceId,c.ConnectionGeneration,c.AuthenticationGeneration,hero],null)!;type.GetField("_worldOwner",flags)!.SetValue(c,owner);
 Set(c,"EnteredMap",new PlayerEnterMap(hero,instance,default,new(0,0,1)));Set(c,"Phase",MobileBootstrapPhase.InMap);Receive(c,MobileWorldCodec.EncodeCreateObject(new(hero,Body(false,0)),hero));
 Receive(c,Aura(86,(uint)BitConverter.SingleToInt32Bits(4),9));Receive(c,Aura(84,32));Check(c.HeroAttributes!.ReadRaw32(9)==BitConverter.SingleToInt32Bits(4)&&c.HeroAttributes.ReadRaw32(13)==32,"TwoPlayer retains speed and adds aura13");
 Receive(c,Aura(86,0));Check(c.HeroAttributes.ReadRaw32(13)==0,"TwoPlayer single clears aura");
}
using(var c=Mount(true,false,0))
{
 var attrs=c.HeroAttributes!;attrs.PropertyChanged+=_=>c.Disconnect();Receive(c,Aura(84,32));
 Check(!attrs.Active&&c.HeroAttributes is null&&c.Presentation.Hero is null&&!Start(c),"84 callback retirement cannot republish stale overlay or restart movement");
}
using(var c=new MobileBootstrapClient(requireGodotPresentation:true,enableOwnerHpAdmission:true))
{
 var owner=Activator.CreateInstance(type.GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!,flags,null,[c.InstanceId,c.ConnectionGeneration,c.AuthenticationGeneration,hero],null)!;type.GetField("_worldOwner",flags)!.SetValue(c,owner);
 Set(c,"EnteredMap",new PlayerEnterMap(hero,instance,default,new(0,0,1)));Set(c,"Phase",MobileBootstrapPhase.InMap);Receive(c,MobileWorldCodec.EncodeCreateObject(new(hero,Body(false,0)),hero));
 Check(c.HeroAttributes!.OwnerHpFixture,"ownerHP remains64-only fixture");Reject(()=>Receive(c,Aura(86,32)),"ownerHP cannot gain aura13 storage");
 Receive(c,AttributeCodec.Encode(new(87,hero,ObjectPropertyType.Hero,[new(3,40)])));Check(c.HeroAttributes.ReadRaw(3)==40,"ownerHP original87 HP still supported");
}
Console.WriteLine($"PASS {count} dynamic aura gate checks");
