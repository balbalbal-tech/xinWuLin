using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
var nav=MetricNavigation.Load(args.Single());int checks=0;
void Check(bool x,string why){if(!x)throw new Exception(why);checks++;}
void Reject<T>(Action f,string why)where T:Exception{try{f();}catch(T){checks++;return;}throw new Exception(why);}
NewMobileRuntimeHandle Prepare(NewMobileRuntimeRegistry r,uint id)
{
 var p=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);MetricProjection.TryBusinessMirror(p,out var m);
 return r.PrepareMetric(new("account"+id,id.ToString(),1,"peer"+id,1,100,100,m.XQ16,m.YQ16),p,new MetricFacing(1,0),1,new(100,100,100,100,100,100));
}
using var registry=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1,2);
var a=Prepare(registry,3);var b=Prepare(registry,5);
foreach(var h in new[]{a,b})
{
 var state=registry.InspectPlayerMissionMapping(h);var provider=registry.BindPlayerTaskMissionMapping(h);
 Check(state.PlayerAddress==registry.InspectPlayerBacking(h).PlayerAddress&&state.MappingAddress==state.PlayerAddress+0x410,"same actual Player child+68");
 Check(state.Columns==1&&state.Rows==36&&state.FreshMappingOnly,"real initialized mapping dimensions, no loaded claim");
 Check(state.CellsAddress!=0&&registry.ReadPlayer64(h,state.MappingAddress)==state.CellsAddress,"same live nonnull pointer");
 Check(registry.ReadPlayer32(h,state.MappingAddress+8)==0&&registry.ReadPlayer32(h,state.MappingAddress+20)==0,"source count and tail bytes");
 Check(Enumerable.Range(0,36).All(slot=>provider.Map74401a(state.MappingAddress,0,slot)==0),"actual cleared 36 cells");
 Check(provider.Map74401a(state.MappingAddress,-1,0)==-1&&provider.Map74401a(state.MappingAddress,1,0)==-1&&provider.Map74401a(state.MappingAddress,0,-1)==-1&&provider.Map74401a(state.MappingAddress,0,36)==-1,"original signed bounds");
 Reject<InvalidOperationException>(()=>provider.Map74401a(state.MappingAddress+24,0,0),"wrong member is not an empty mapping");
 Reject<InvalidOperationException>(()=>registry.ReadPlayer32(h,state.PlayerAddress+0x3a8+0x2a8),"unrepresented record remains unknown");
 Reject<NotSupportedException>(()=>provider.Resolve4f3e80(1,1),"nonzero mission pool is not fabricated null");
 Reject<NotSupportedException>(()=>provider.DispatchD85c6a(1,0x20001,1,2,1),"actual mission event is not fabricated success");
}
var prior=registry.InspectPlayerMissionMapping(a);var borrowed=registry.BindPlayerTaskMissionMapping(a);var other=registry.InspectPlayerMissionMapping(b);
Check(prior.CellsAddress!=other.CellsAddress,"independent actual arrays and identities");
registry.Retire(a);
Reject<InvalidOperationException>(()=>borrowed.Map74401a(prior.MappingAddress,0,0),"retired provider cannot return empty success");
Check(registry.InspectPlayerMissionMapping(b)==other,"other Player mapping survives");
var next=Prepare(registry,7);Check(registry.InspectPlayerMissionMapping(next).CellsAddress!=prior.CellsAddress,"reused pool slot gets new lifetime and mapping");
registry.Dispose();registry.Dispose();
Reject<InvalidOperationException>(()=>registry.InspectPlayerMissionMapping(b),"dispose revokes mission storage");
Console.WriteLine($"PASS {checks} real Player fresh mission mapping checks");
