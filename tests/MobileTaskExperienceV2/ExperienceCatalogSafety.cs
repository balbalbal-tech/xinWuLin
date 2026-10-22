using System.Reflection;
using Jianxia2.BusinessHost.StarterStory;
internal static class ExperienceCatalogSafety
{
 internal static int Run(StarterStoryMobileV2Catalog source,string root)
 {
  int count=0;void Check(bool b,string label){if(!b)throw new Exception(label);count++;Console.WriteLine("PASS "+label);}
  StarterStoryMobileV2Catalog Build(int amount,int version=2,bool extra=false){
   const string identity="NEW-TEST-only-positive-experience-configuration";
   var defs=source.Story.Definitions.ToDictionary(x=>x.Key,x=>x.Value with{SourceRuleIdentity=identity});
   var d=defs[261];var finish=d.Actions!.Finish.Select(a=>a.Kind==StarterStoryActionKind.Experience?a with{Amount=amount}:a).ToList();
   if(extra)finish.Add(new(99999,StarterStoryActionKind.Experience,0,10,""));
   var actions=(StarterStoryActionRules)typeof(StarterStoryActionRules).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single().Invoke(new object[]{d.Actions.Accept.ToArray(),finish.ToArray()});
   defs[261]=d with{Actions=actions};
   var story=(StarterStoryCatalog)typeof(StarterStoryCatalog).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single().Invoke(new object?[]{defs,null,null,null});
   return new(story,identity,source.Storage,source.ActiveSlots,version);
  }
  foreach(int amount in new[]{1,7,37,101,2_000_000_000}){
   var c=Build(amount);Check(c.Capability(261)==""&&c.AwardExperience(0,amount)==amount,"configured positive award admitted "+amount);
  }
  foreach(int amount in new[]{0,-1,int.MinValue,int.MaxValue})Check(Build(amount).Capability(261)=="mobile_task_v2_experience_unsupported","invalid award denied "+amount);
  try{Build(2_000_000_000,extra:true);throw new Exception("aggregate budget accepted");}catch(InvalidDataException){Check(true,"aggregate rewards exceeding NEW wire budget rejected");}
  var old=Build(37,1);Check(old.Capability(261)=="mobile_task_v2_experience_unsupported","legacy rule1 whitelist preserved");
  var current=Build(37);Check(current.ExperienceDomain.Quantum==1&&current.ExperienceDomain.Maximum==37&&current.Identity!=old.Identity,"new rule has distinct archive identity and derived GCD");
  Check(StarterStoryMobileV2Catalog.Load(root).Identity==StarterStoryMobileV2Catalog.Load(root,1).Identity,"omitted rule remains exact legacy rule1");
  Check(StarterStoryMobileV2Catalog.Load(root,1).Identity!=StarterStoryMobileV2Catalog.Load(root,2).Identity,"same original source under new semantics changes archive identity");
  Check(StarterStoryMobileV2Catalog.Load(root,1).Identity==Environment.GetEnvironmentVariable("FROZEN261_CATALOG_ID"),"rule1 canonical identity equals actual frozen261 Host output");
  return count;
 }
}
