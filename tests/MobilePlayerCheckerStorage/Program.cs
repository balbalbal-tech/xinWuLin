using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("navigation-path");
var nav=MetricNavigation.Load(args[0]);int checks=0;
void Check(bool value,string reason){if(!value)throw new Exception(reason);checks++;}
void Reject(Action action,string reason){bool caught=false;try{action();}catch(Exception e)when(e is InvalidOperationException or ArgumentException){caught=true;}Check(caught,reason);}
NewMobileRuntimeHandle Prepare(NewMobileRuntimeRegistry registry,uint character,long selection=1)
{
 var point=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);
 if(!MetricProjection.TryBusinessMirror(point,out var mirror))throw new Exception("mirror");
 return registry.PrepareMetric(new("account"+character,character.ToString(System.Globalization.CultureInfo.InvariantCulture),1,"peer"+character,selection,100,100,mirror.XQ16,mirror.YQ16),point,new MetricFacing(1,0),1,new(100,100,100,100,100,100));
}
using(var single=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1))
{var h=Prepare(single,1);single.Publish(h);Reject(()=>Prepare(single,2),"default remains one");Check(single.IsLive(h),"failed second does not retire first");}
Reject(()=>new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricV1,2),"two requires repeated");
Reject(()=>new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1,3),"no unbounded capacity");
using var registry=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1,2);
var a=Prepare(registry,1);var aLink=new object();registry.BindPlayerConnection(a,aLink,0);registry.Publish(a);
var b=Prepare(registry,2);var bLink=new object();registry.BindPlayerConnection(b,bLink,1);registry.Publish(b);
Check(registry.IsLive(a)&&registry.IsLive(b),"second registration preserves first generation");
var playerA=registry.InspectPlayerBacking(a);var playerB=registry.InspectPlayerBacking(b);
ulong ca=playerA.PlayerAddress+(ulong)NewMobileRuntimeRegistry.NewPlayerCheckerOffset;
ulong cb=playerB.PlayerAddress+(ulong)NewMobileRuntimeRegistry.NewPlayerCheckerOffset;
Check(ca!=cb&&registry.ReadPlayer64(a,ca+0x1a0)==playerA.PlayerAddress&&registry.ReadPlayer64(b,cb+0x1a0)==playerB.PlayerAddress,"same canonical Player owner, separate storage per actual slot");
ulong[] methods=[0x5318ce,0x52fc68,0x52ff94,0x5302f8,0x5305e0,0x530a04,0x530fb6,0x53159a,0x5317c6,0x5317d4];
Check(Enumerable.Range(0,10).All(i=>registry.ReadPlayer64(a,ca+(ulong)i*16)==methods[i]&&registry.ReadPlayer64(a,ca+(ulong)i*16+8)==0),"exact ten opaque function identities and zero adjustors");
Check(registry.ReadPlayer32(a,ca+0xa0)==0&&registry.ReadPlayer16(a,ca+0x146)==2&&registry.ReadPlayer8(a,ca+0x1bc)==0,"original reset slot/count/word2");
Check(registry.ReadPlayer64(a,ca+0x150)==0&&registry.ReadPlayer64(a,ca+0x158)==0&&registry.ReadPlayer64(a,ca+0x160)==0,"constructed empty relation vector");
var known=new HashSet<int>(Enumerable.Range(0,0xa0));
foreach(var (o,n) in new(int,int)[]{(0xa0,4),(0xa8,0x1a),(0xc4,0x46),(0x10c,6),(0x114,0x1e),(0x134,0x18),(0x150,0x58),(0x1bc,1)})foreach(int i in Enumerable.Range(o,n))known.Add(i);
int observed=0;bool maskMatches=true;
for(int i=0;i<448;i++){bool readable=true;try{_=registry.ReadPlayer8(a,ca+(ulong)i);}catch(InvalidOperationException){readable=false;}if(readable)observed++;if(readable!=known.Contains(i))maskMatches=false;}
Check(maskMatches&&observed==409,"only 409 proven initialized bytes readable; padding and pending payload stay unknown");
Reject(()=>registry.ReadPlayer32(a,playerA.PlayerAddress+0x8731c),"checker storage does not fabricate Player visit counter");

Check(registry.Inspect(a).RootSlot==1&&registry.Inspect(b).RootSlot==2,"actual root slots");
Check(registry.Inspect(a).PlayerSlot==1&&registry.Inspect(b).PlayerSlot==2,"actual player slots");
Check(registry.Inspect(a).RootPoolResolvesSame&&registry.Inspect(b).RootPoolResolvesSame&&registry.Inspect(b).PlayerPoolResolvesSame,"exact pools");
var backing=registry.InspectPlayerBacking(b);
foreach(var offset in new ulong[]{0xc,0x5f60,0x5fb8,0x178})Check(registry.ReadPlayer32(b,backing.PlayerAddress+offset)==2,"canonical second slot field");
Check(registry.IsPlayerConnectionCurrent(a,aLink,0)&&registry.IsPlayerConnectionCurrent(b,bLink,1),"independent registration");
Reject(()=>Prepare(registry,3),"third refused");
registry.Retire(a);
Check(!registry.IsLive(a)&&registry.IsLive(b)&&registry.IsPlayerConnectionCurrent(b,bLink,1),"retire first preserves second");
var c=Prepare(registry,3,2);registry.Publish(c);
Check(registry.Inspect(c).RootSlot==1&&c.SlotGeneration>a.SlotGeneration,"reuse increments only first slot");
Check(registry.IsLive(b)&&registry.Inspect(b).SlotGeneration==b.SlotGeneration,"reuse preserves second");
Check(registry.ReadPlayer64(b,cb+0x1a0)==playerB.PlayerAddress,"other checker survives first-slot reuse unchanged");
var replacement=registry.InspectPlayerBacking(c);Check(replacement.PlayerAddress!=playerA.PlayerAddress&&registry.ReadPlayer64(c,replacement.PlayerAddress+0x5cf0+0x1a0)==replacement.PlayerAddress,"replacement checker owns new actual lifetime");
Reject(()=>registry.ReadPlayer64(a,ca+0x1a0),"retired checker view cannot read replacement");
Reject(()=>registry.CaptureMetric(a),"old handle cannot resolve replacement");
Reject(()=>registry.Retire(a),"stale retire cannot remove replacement");
Check(registry.IsLive(c)&&registry.IsLive(b),"stale failure keeps both live");
registry.Dispose();Check(!registry.IsLive(c)&&!registry.IsLive(b),"dispose revokes both");
Console.WriteLine($"PASS {checks} actual two-slot checker storage and lifecycle checks");
