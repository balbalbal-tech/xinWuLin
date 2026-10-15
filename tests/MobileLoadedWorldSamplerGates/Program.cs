using System.Reflection;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.Lifecycle;
int checks=0;void Check(bool v,string label){if(!v)throw new Exception(label);checks++;}
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
MobileOrdinaryMapEntries Entries(BusinessServer host)=>(MobileOrdinaryMapEntries)typeof(BusinessServer).GetField("_mobileOrdinaryMaps",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
foreach(bool projected in new[]{true,false})
{
 string dir=Path.Combine(output,projected?"loaded":"legacy");
 MobileBootstrapLaunch.PrepareSaveDirectory(dir,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
 var options=new MobileBootstrapOptions(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,
   MobileNavigationPath:Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),EnableBoundedPortalLifetimeTransfer:projected);
 var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),dir,args[1],0,
   AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:options));
 try
 {
  var entries=Entries(host);Check(entries.InMapOrder.Count==2,"two actual map samplers");
  foreach(var entry in entries.InMapOrder)
  {
   int expected=projected?(entry.MapId==25?100:105):0;
   Check(entry.Sampler.WorldGate0C==expected&&entry.Sampler.WorldGate10==expected,"actual sampler source world gates");
   Check(projected ? entry.LoadedWorld is {IsRetired:false} && entry.LoadedWorld.Descriptor.MapId==expected : entry.LoadedWorld is null,"gate actual loader provenance");
   if(projected)Check(entry.LoadedWorld!.WorldIndex!=expected&&entry.Instance.MapId!=expected,"slot and mobile instance are not substituted");
   Check(entries.ForMap(entry.MapId).All(e=>ReferenceEquals(e.LoadedWorld,entry.LoadedWorld)&&ReferenceEquals(e.Sampler,entry.Sampler)),"per-map exact owner and shared sampler");
   int calls=0;var visit=entry.Sampler.Visit(AcceptedCoreFrame.FromCoreStage(new FrameContext(1,56)),_=>calls++,(_,_)=>calls++);
   Check(!visit.RegionVisited&&calls==0,"unchanged inactive actual sampler consumption");
  }
  var retained=entries.InMapOrder.Select(e=>e.LoadedWorld).ToArray();
  host.DisposeAsync().AsTask().GetAwaiter().GetResult();
  Check(retained.All(w=>w is null||w.IsRetired),"actual world owner retires with Host");
 }
 finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
Console.WriteLine($"PASS {checks} actual Host loaded-world sampler gate checks (no listener/TCP)");
