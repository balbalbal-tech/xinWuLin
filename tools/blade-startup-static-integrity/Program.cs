extern alias baseline;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Old=baseline::Jianxia2.BusinessHost.ActiveSkills;

internal static class Program
{
 private static int nativeImportAttempts;
 internal static int Main(string[] args)
 {
  if(args.Length!=2)throw new ArgumentException("Usage: <repository-root> <baseline-managed-directory>");
  string repository=Path.GetFullPath(args[0]),baselinePath=Path.GetFullPath(args[1]);
  if(!Directory.Exists(repository)||!Directory.Exists(baselinePath))throw new DirectoryNotFoundException("explicit_repository_and_baseline_required");
  AssemblyLoadContext.Default.Resolving+=(_,name)=>{var path=Path.Combine(baselinePath,name.Name+".dll");return File.Exists(path)?AssemblyLoadContext.Default.LoadFromAssemblyPath(path):null;};
  var scripts=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(baselinePath,"Jianxia2.BusinessScripts.dll"));
  NativeLibrary.SetDllImportResolver(scripts,(_,_,_)=>{nativeImportAttempts++;throw new InvalidOperationException("native_execution_forbidden");});
  Run(repository,baselinePath);return 0;
 }
 [MethodImpl(MethodImplOptions.NoInlining)]
 private static void Run(string repository,string baselinePath)
 {
 string resources=Path.Combine(repository,"server-business/Online/CombatSkills/Resources");
 int checks=0;
 if(Jianxia2.Shared.MobileSkillRuntimeConfiguration.IsInitialized)throw new Exception("unexpected_runtime_configuration_initialized_before");
 void Must(bool ok,string label){if(!ok)throw new InvalidDataException(label);checks++;}
 string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 string? Error(Action action){try{action();return null;}catch(Exception e){return e.GetType().FullName+":"+e.Message;}}
 Old.TumoSourceConfiguration OldConfiguration(TumoSourceConfiguration c)=>new(c.SkillId,c.Level,c.Records.Select(r=>new Old.TumoSourceRecord(r.Category,r.Index,r.Value)).ToArray(),c.ManaPointCost);
 void Validate(TumoSourceConfiguration c,bool previous)
 {
  if(previous)
  {
   var old=OldConfiguration(c);
   switch(c.SkillId){case 30:_=Old.DachengPassiveSource.Parse(old);break;case 24:_=Old.ZhanmoRootFactor.Parse(old);break;case 27:_=Old.RanmuRootFactor.Parse(old);break;case 25:_=Old.FengmoRootFactor.Parse(old);break;case 28:_=Old.WuchangRootFactor.Parse(old);break;case 1910:Old.WuchangRootFactor.ValidateNextConfiguration(old);break;case 31:_=Old.DamoRootFactor.Parse(old);break;case 172:Old.DamoRootFactor.ValidateNextConfiguration(old);break;default:throw new Exception("no_validator");}
  }
  else switch(c.SkillId){case 30:_=DachengPassiveSource.Parse(c);break;case 24:_=ZhanmoRootFactor.Parse(c);break;case 27:_=RanmuRootFactor.Parse(c);break;case 25:_=FengmoRootFactor.Parse(c);break;case 28:_=WuchangRootFactor.Parse(c);break;case 1910:WuchangRootFactor.ValidateNextConfiguration(c);break;case 31:_=DamoRootFactor.Parse(c);break;case 172:DamoRootFactor.ValidateNextConfiguration(c);break;default:throw new Exception("no_validator");}
 }
 int sourceScopeChecks=0,baselineIdentityChecks=0;
 using(var scope=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(repository,"docs/skill-configuration/blade-startup-static-v1/scope-proof.json"))))
 {
  foreach(var file in scope.RootElement.GetProperty("files").EnumerateArray())
  {
   byte[] actual=File.ReadAllBytes(Path.Combine(repository,file.GetProperty("path").GetString()!));
   if(Hash(actual)!=file.GetProperty("output").GetProperty("sha256").GetString())throw new InvalidDataException("candidate_source_identity");
   sourceScopeChecks++;
   string inverse=new UTF8Encoding(false,true).GetString(actual);
   foreach(var change in file.GetProperty("callReplacements").EnumerateArray())
   {
    string to=change.GetProperty("to").GetString()!,from=change.GetProperty("from").GetString()!;
    int first=inverse.IndexOf(to,StringComparison.Ordinal);
    if(first<0||inverse.IndexOf(to,first+to.Length,StringComparison.Ordinal)>=0)throw new InvalidDataException("inverse_exact_single_call");
    inverse=inverse.Replace(to,from,StringComparison.Ordinal);
   }
   if(Hash(Encoding.UTF8.GetBytes(inverse))!=file.GetProperty("preimage").GetProperty("sha256").GetString())throw new InvalidDataException("inverse_preimage_identity");
   sourceScopeChecks++;
  }
  foreach(var reference in scope.RootElement.GetProperty("baselineManagedReferences").EnumerateArray())
  {
   if(Hash(File.ReadAllBytes(Path.Combine(baselinePath,reference.GetProperty("filename").GetString()!)))!=reference.GetProperty("sha256").GetString())throw new InvalidDataException("baseline_managed_identity");
   baselineIdentityChecks++;
  }
 }
 byte[] helper=File.ReadAllBytes(Path.Combine(resources,"native/skillfunctions.lua"));
 var outputs=new List<object>();
 foreach(var (group,id) in new[]{("tumo",2359),("wubu",2360),("dacheng",30),("zhanmo",24),("ranmu",27),("fengmo",25),("wuchang",28),("wuchang",1910),("damo",31),("damo",172)})
 {
  byte[] script=File.ReadAllBytes(Path.Combine(resources,group,id+".lua"));
  var configuration=TumoSourceConfig.ReadOriginalLiteral(group,id,1,helper,script);
  Must(configuration.SkillId==id&&configuration.Level==1,"identity:"+id);
  if(id is 2359 or 2360)Must(configuration.ManaPointCost==1,"action_cost:"+id);
  else
  {
   Validate(configuration,false);checks++;Validate(configuration,true);checks++;
   var mutants=new[]{configuration with{Level=2},configuration with{ManaPointCost=(configuration.ManaPointCost??0)+1},configuration with{Records=configuration.Records.Take(configuration.Records.Count-1).ToArray()},configuration with{Records=configuration.Records.Select((r,i)=>i==0?r with{Value=r.Value+"0"}:r).ToArray()}};
   foreach(var mutant in mutants)
   {string? current=Error(()=>Validate(mutant,false));Must(current is not null&&current==Error(()=>Validate(mutant,true)),"unchanged_guard_error:"+id);}
  }
  var damaged=(byte[])script.Clone();damaged[^1]^=1;
  Must(Error(()=>TumoSourceConfig.ReadOriginalLiteral(group,id,1,helper,damaged))=="System.IO.InvalidDataException:tumo_configuration_source_identity","source_identity_reject:"+id);
  Must(Error(()=>TumoSourceConfig.ReadOriginalLiteral(group,id,2,helper,script))=="System.NotSupportedException:"+group+"_configuration_level_domain","level_reject:"+id);
  Must(Error(()=>TumoSourceConfig.ReadOriginalLiteral("unknown",id,1,helper,script))=="System.NotSupportedException:unknown_configuration_skill_domain","group_reject:"+id);
  outputs.Add(new{group,sourceSkillId=id,level=1,helperSha256=Hash(helper),scriptBytes=script.Length,scriptSha256=Hash(script),configurationSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(configuration)),configuration});
 }
 // Audited safe action-only definition creation: constants, SHA256 and immutable rows.
 BladeActionDefinitions.ValidateOriginalSources(resources);checks++;
 Must(JsonSerializer.Serialize(BladeActionDefinitions.All)==JsonSerializer.Serialize(Old.BladeActionDefinitions.All),"action_definition_bytes_unchanged");
 Must(!Jianxia2.Shared.MobileSkillRuntimeConfiguration.IsInitialized,"no_aggregate_runtime_configuration_initialization");
 if(nativeImportAttempts!=0)throw new InvalidDataException("native_import_attempted");
 Console.WriteLine(JsonSerializer.Serialize(new{status="BLADE_STARTUP_SOURCE_BINDING_PASS",checks,sourceScopeChecks,baselineIdentityChecks,nativeImportAttempts,configurations=outputs,aggregateRootInitialized=false,legacyReaderInvoked=false,luaVmGsGameplayRngCastSaveExecuted=false,notes="Compiled both production candidate files; executed only direct literal reader, pure old/new factor guards, and audited action-only initializer+validator. No factor Evaluate or aggregate root initializer/validator."}));
}
}
