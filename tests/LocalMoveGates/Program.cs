using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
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
Console.WriteLine($"PASS {count} local movement gate checks");
