using System.Text;
using System.Security.Cryptography;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using Jianxia2.GS;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.StarterStory;
if(args.Length!=4)throw new ArgumentException("launch maps navigation task-resource-root");
int checks=0;void Check(bool value,string name){if(!value)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
void Deny(Action action,string code){try{action();throw new Exception("accepted "+code);}catch(InvalidDataException e){Check(e.Message=="fixed_task_contact_"+code,"reject "+code);}}
int VerifySymbols(string dll)
{
 using var pe=new PEReader(File.OpenRead(dll));
 var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView));
 using var provider=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(Path.ChangeExtension(dll,"pdb")));
 var reader=provider.GetMetadataReader();
 if(new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray())!=cv.Guid)throw new Exception("PE/PDB identity");
 int count=0;
 foreach(var handle in reader.Documents){var doc=reader.GetDocument(handle);var path=reader.GetString(doc.Name);var expected=reader.GetBlobBytes(doc.Hash);
  if(expected.Length!=32||!File.Exists(path)||!SHA256.HashData(File.ReadAllBytes(path)).SequenceEqual(expected))throw new Exception("source/PDB mismatch:"+path);count++;}
 if(count==0)throw new Exception("missing source documents");return count;
}
int hostDocuments=VerifySymbols(typeof(SourceWorldStartup).Assembly.Location),testDocuments=VerifySymbols(System.Reflection.Assembly.GetExecutingAssembly().Location);
var world=SourceWorldStartup.Load(args[0],args[1],args[2]);var pop=world.FixedPopulation!;
Console.WriteLine(JsonSerializer.Serialize(new { sourceFixedCount=pop.Entries.Count, missingRegionCount=pop.MissingRegions.Count, missingRegionSample=pop.MissingRegions.Take(3) }));
byte[] packageBytes=File.ReadAllBytes(args[1]);
using var launchDocument=JsonDocument.Parse(File.ReadAllBytes(args[0]));
Check(Convert.ToHexString(SHA256.HashData(packageBytes)).ToLowerInvariant()==launchDocument.RootElement.GetProperty("mapsPackageSha256").GetString(),"direct PAK lookup rechecks package identity");
var package=new Recovered_KapkArchive(packageBytes);Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var sourceEncoding=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
var missingLookups=pop.MissingRegions.Select(path=>{byte[] raw=sourceEncoding.GetBytes(path);bool found=package.TryFind(raw,out _);return new{path,rawPathHex=Convert.ToHexString(raw).ToLowerInvariant(),packageFileId=Recovered_KapkArchive.FilenameHash(raw),found};}).ToArray();
Check(missingLookups.Length==239&&missingLookups.All(x=>!x.found),"239 exact original-encoded paths not found in this verified PAK only");
Check(package.TryFind(sourceEncoding.GetBytes(@"\maps\江南区\泉州\v_087\090_Region_S.dat"),out _)&&package.TryFind(sourceEncoding.GetBytes(@"\maps\江南区\泉州\v_093\086_Region_S.dat"),out _),"both selected source regions found by same PAK reader");
var task=StarterStoryMobileV2Catalog.Load(args[3],2);
SourceFixedTaskContactBinding Binding(string region,string key)
{
 var e=pop.Entries.Single(e=>e.RegionPath==region&&e.RecordIndex==0);var p=e.Plan!;
 return new(key,p.OriginIdentitySha256,p.IdentitySha256,p.Template.IdentitySha256,p.ScriptRawHex,p.Template.Map.SourceGsMapId,p.Region.VirtualPath,p.Region.Sha256,p.RecordIndex,p.RecordSha256,p.Template.Key,p.DisplayName);
}
// Explicit audited source records, NOT first by name/Unity UID.
var yesou=Binding(@"\maps\江南区\泉州\v_087\090_Region_S.dat","yesou");
var weapons=Binding(@"\maps\江南区\泉州\v_093\086_Region_S.dat","weapons");
var config=new SourceFixedTaskContactConfiguration(1,SourceFixedTaskContactCatalog.Profile,pop.SourceInventorySha256,pop.IdentitySha256,task.Identity,[yesou,weapons],SourceFixedTaskContactCatalog.ExplicitInstances);
SourceFixedTaskContactCatalog Compile(SourceFixedTaskContactConfiguration c)=>SourceFixedTaskContactCatalog.Compile(c,pop,task,args[3])!;
Check(SourceFixedTaskContactCatalog.Compile(null,pop,task,"/not-retained/no-task-resource") is null,"default null stays read-only without reading a task path");
Deny(()=>Compile(config with{CoverageMode=SourceFixedTaskContactCatalog.CompleteMap}),"incomplete_source_coverage");
Deny(()=>Compile(config with{CoverageMode="ignore-missing"}),"configuration");
var catalog=Compile(config);
Check(catalog.MissingRegions.Count==239&&!catalog.ClaimsWholeMapUniqueness,"explicit partial scope records gaps and makes no whole-map uniqueness claim");Check(catalog.Capabilities.Count==2,"two exact source contacts");
var y=catalog.Capabilities.Single(c=>c.NpcKey=="yesou");var w=catalog.Capabilities.Single(c=>c.NpcKey=="weapons");
Check(y.AcceptTasks.SequenceEqual(new[]{261,262})&&y.FinishTasks.SequenceEqual(new[]{261}),"source giver/recipient yesou");
Check(w.AcceptTasks.SequenceEqual(new[]{263})&&w.FinishTasks.SequenceEqual(new[]{262,263}),"source giver/recipient weapons");
Check(catalog.Capabilities.SelectMany(c=>c.AcceptTasks.Concat(c.FinishTasks)).All(id=>id is >=261 and <=263),"no new task capability");
Check(catalog.Identity==Compile(config with{Bindings=[weapons,yesou]}).Identity,"order-independent identity");
foreach(var e in pop.Entries.Where(e=>e.Plan?.OriginIdentitySha256==yesou.OriginIdentitySha256||e.Plan?.OriginIdentitySha256==weapons.OriginIdentitySha256))
 Check(catalog.RequireExactAdmission(e.Preallocation!).OriginIdentitySha256==e.Plan!.OriginIdentitySha256,"same typed admission owner");
var reloaded=SourceWorldStartup.Load(args[0],args[1],args[2]);
Deny(()=>catalog.RequireExactAdmission(reloaded.FixedPopulation!.Entries.Single(e=>e.Plan?.OriginIdentitySha256==yesou.OriginIdentitySha256).Preallocation!),"admission_owner");
Deny(()=>Compile(config with{Bindings=[yesou]}),"incomplete_contact_set");
Deny(()=>Compile(config with{Version=2}),"configuration");
Deny(()=>Compile(config with{Bindings=[]}),"configuration");
Deny(()=>Compile(config with{Profile="original-global-task-hook"}),"configuration");
Deny(()=>Compile(config with{TaskCatalogIdentity=new string('0',64)}),"configuration");
Deny(()=>Compile(config with{SourceInventorySha256=new string('0',64)}),"configuration");
Deny(()=>Compile(config with{Bindings=[yesou with{NpcKey="unknown"}]}),"role");
Deny(()=>Compile(config with{FixedPlanSha256=new string('0',64)}),"configuration");
Deny(()=>Compile(config with{Bindings=[yesou,yesou]}),"duplicate_binding");
Deny(()=>Compile(config with{Bindings=[yesou with{NpcKey="weapons"}]}),"source_binding");
Deny(()=>Compile(config with{Bindings=[yesou with{SourceMapId=8045}]}),"source_binding");
Deny(()=>Compile(config with{Bindings=[yesou with{ScriptRawHex=weapons.ScriptRawHex}]}),"source_binding");
Deny(()=>Compile(config with{Bindings=[yesou with{TemplateIdentitySha256=weapons.TemplateIdentitySha256}]}),"source_binding");
Deny(()=>Compile(config with{Bindings=[yesou with{TypedPlanIdentitySha256=weapons.TypedPlanIdentitySha256}]}),"source_binding");
Deny(()=>Compile(config with{Bindings=[yesou with{RegionSha256=weapons.RegionSha256}]}),"source_binding");
Deny(()=>Compile(config with{Bindings=[yesou with{RecordIndex=1}]}),"source_binding");
Deny(()=>Compile(config with{Bindings=[yesou with{RecordSha256=weapons.RecordSha256}]}),"source_binding");
Deny(()=>Compile(config with{Bindings=[yesou with{TemplateKey=weapons.TemplateKey}]}),"source_binding");
Deny(()=>Compile(config with{Bindings=[yesou with{Name=weapons.Name}]}),"source_binding");
Deny(()=>Compile(config with{Bindings=[yesou with{OriginIdentitySha256=new string('0',64)}]}),"origin_not_ready");
Check(task.Story.Definitions.Keys.Where(id=>task.Capability(id)=="").Order().SequenceEqual(new[]{261,262,263}),"shipping admission unchanged");
Check(Enumerable.Range(264,4).All(id=>task.Capability(id)!=""),"264-267 closed");
string temporary=Path.Combine(Path.GetTempPath(),"fixed-task-source-test-"+Guid.NewGuid().ToString("N"));
try
{
 Directory.CreateDirectory(Path.Combine(temporary,"original/script/task/global_task"));
 File.WriteAllText(Path.Combine(temporary,"original/script/task/global_task/npc_talk.lua"),"Map_Information = {[100]=1}; -- not the source closure");
 Deny(()=>SourceFixedTaskContactCatalog.Compile(config,pop,task,temporary),"task_map_source");
}
finally{Directory.Delete(temporary,true);}
// Independent review: immutable outputs and caller-owned configuration storage.
var callerBindings=new[]{yesou,weapons};
var captured=Compile(config with{Bindings=callerBindings});
string capturedIdentity=captured.Identity;
callerBindings[0]=weapons with{SourceMapId=999};
Check(captured.Identity==capturedIdentity&&captured.Capabilities.Single(c=>c.NpcKey=="yesou").SourceMapId==100,"caller array replacement cannot mutate compiled snapshot");
void Immutable(Action action,string name){try{action();throw new Exception("mutable "+name);}catch(NotSupportedException){Check(true,name);}}
Immutable(()=>((IList<SourceFixedTaskContactCapability>)captured.Capabilities)[0]=w,"capabilities collection immutable");
Immutable(()=>((IList<int>)y.AcceptTasks)[0]=999,"accept tasks immutable");
Immutable(()=>((IList<int>)w.FinishTasks)[0]=999,"finish tasks immutable");
Immutable(()=>((IList<string>)captured.MissingRegions)[0]="changed","missing regions immutable");
Check(SourceFixedTaskContactCatalog.Compile(null,null!,null!,"/must-not-be-read") is null,"null configuration does not inspect dependencies or external path");
Deny(()=>SourceFixedTaskContactCatalog.Compile(config with{Bindings=[]},pop,task,"/must-not-be-read"),"configuration");
Deny(()=>Compile(config with{Bindings=[null!,weapons]}),"duplicate_binding");
Deny(()=>Compile(config with{Bindings=[yesou,weapons with{OriginIdentitySha256=yesou.OriginIdentitySha256}]}),"duplicate_binding");
Deny(()=>Compile(config with{Bindings=[yesou with{RegionPath=weapons.RegionPath},weapons]}),"source_binding");
Check(ReferenceEquals(captured.RequireExactAdmission(pop.Entries.Single(e=>e.Plan?.OriginIdentitySha256==yesou.OriginIdentitySha256).Preallocation!),captured.Capabilities.Single(c=>c.NpcKey=="yesou")),"static capability reuse is exact owner lookup only");
string budgetRoot=Path.Combine(Path.GetTempPath(),"fixed-task-budget-"+Guid.NewGuid().ToString("N"));
try
{
 string directory=Path.Combine(budgetRoot,"original/script/task/global_task");Directory.CreateDirectory(directory);
 string path=Path.Combine(directory,"npc_talk.lua");
 File.WriteAllBytes(path,new byte[2238]);
 Deny(()=>SourceFixedTaskContactCatalog.Compile(config,pop,task,budgetRoot),"task_map_source");
 File.WriteAllBytes(path,new byte[2237]);
 Deny(()=>SourceFixedTaskContactCatalog.Compile(config,pop,task,budgetRoot),"task_map_source");
 File.WriteAllBytes(path,new byte[2239]);
 Deny(()=>SourceFixedTaskContactCatalog.Compile(config,pop,task,budgetRoot),"task_map_source");
 using(var oversized=new FileStream(path,FileMode.Open,FileAccess.Write)){oversized.SetLength(64L*1024*1024);}
 long before=GC.GetAllocatedBytesForCurrentThread();
 Deny(()=>SourceFixedTaskContactCatalog.Compile(config,pop,task,budgetRoot),"task_map_source");
 Check(GC.GetAllocatedBytesForCurrentThread()-before<1024*1024,"oversized source rejected without size-proportional allocation");
}
finally{Directory.Delete(budgetRoot,true);}
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,hostDocuments,testDocuments,missingLookups,absenceMeansOriginalEmpty=false,catalog.Identity,catalog.CoverageMode,missingRegionCount=catalog.MissingRegions.Count,catalog.ClaimsWholeMapUniqueness,capabilities=catalog.Capabilities,nativeRootsAllocated=false,liveLeaseVerified=false,hostConnected=false,storeTransactionExecuted=false,clientClickExecuted=false}));
