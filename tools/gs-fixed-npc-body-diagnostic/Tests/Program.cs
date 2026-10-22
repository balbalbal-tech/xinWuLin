using System.Text.Json;
using Jianxia2.Candidates.FixedNpcDisplay;
using Jianxia2.Diagnostics.FixedNpcBody;
using Jianxia2.Shared.SourceWorld.FixedNpcs;
if (args.Length != 3) throw new ArgumentException("launcher JSON, external launcher SHA, result file required");
string candidateRoot=Path.GetDirectoryName(DiagnosticPaths.NoLinks(args[0]))!;
string attempt=DiagnosticPaths.RequireAttempt(candidateRoot,Path.GetDirectoryName(Path.GetFullPath(args[2]))!,"managed");
if(Path.GetFileName(args[2])!="result.json")throw new InvalidDataException("managed_result_name");
var fixture = DiagnosticInputs.Load(args[0],args[1]); var request = fixture.Request; int checks=0, rejects=0;
void Check(bool value,string label) { if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label); }
void Reject(Action action,string label) {try{action();}catch(Exception e)when(e is InvalidDataException or ArgumentException){checks++;rejects++;Console.WriteLine("PASS REJECT "+label);return;}throw new Exception("accepted "+label);}
Check(fixture.Plan.Source.Seeds.Count==38 && fixture.Plan.Source.Templates.Count==20,"real source38/templates20");
Check(fixture.Plan.RealSelectedBodyValidatedCount==1 && fixture.Plan.BlockedCount==37,"one explicit original body; no template-wide selection");
Check(fixture.WitnessCount==31 && request.Visual.BodyFiles.Count==3,"original31-source and3-body closure");
Check(request.RuntimeUid is null && !request.RuntimeAdmissionAllowed && fixture.Plan.RealDisplayReadyCount==0,"no diagnostic runtime authority");
Check(request.SourceRecord.SourceKind==6 && request.SourceRecord.InitialLevelWordAssignment==0,"Kind6/level0 retained");
Check(request.SourceRecord.InitialBaseHpAssignment==1 && request.SourceRecord.InitialCurrentHpSetterInput==1,"HP1 is initialization only");
Check(request.SourceRecord.NativeDirection is null && request.SourceRecord.NativeDirectionKnowledge.StartsWith("Unknown",StringComparison.Ordinal),"native direction stays Unknown");
Check(request.SourceRecord.SourceTemplateKey!=request.SourceRecord.InstanceDisplayName,"template and instance labels remain separate");
Check(typeof(SourceFixedNpcCapabilities).GetProperties().All(p=>(bool)p.GetValue(request.SourceRecord.Capabilities)! == false),"all eleven capabilities remain false");
Check(!request.SourceRecord.OriginalWorldDbReverified && !request.SourceRecord.FullPrefabAnimationCollectionComplete && !request.SourceRecord.HistoricalAttachmentCompletenessKnown,"historical completeness not elevated");
Check(typeof(DiagnosticBodyRequest).GetConstructors().Length==0,"no arbitrary public diagnostic request constructor");
Check(typeof(DiagnosticBodyRequest).Assembly.GetReferencedAssemblies().All(x=>x.Name is not "GodotSharp" and not "Jianxia2.Client" and not "Jianxia2.Shared"),"pure request factory has no engine/wire dependency");
Check(request.Visual.Animations.SequenceEqual(new[]{"idle"}) && request.Visual.RequiredAttachments.Count==0,"explicit body-only idle scope");
Reject(()=>DiagnosticInputs.Load(args[0],new string('0',64)),"external launcher pin mismatch");
Reject(()=>DiagnosticBodyRequest.Create(fixture.Plan,new string('f',64)),"unknown source origin");
Reject(()=>DiagnosticBodyRequest.Create(fixture.Plan,fixture.Plan.Instances.First(x=>x.Status==FixedNpcDisplayStatus.Blocked).Source.OriginIdentitySha256),"another real source instance remains blocked");
Reject(()=>DiagnosticBodyRequest.Create(null!,request.SourceRecord.Source.OriginIdentitySha256),"null plan");
Reject(()=>DiagnosticBodyRequest.Create(fixture.Plan,"not-a-hash"),"malformed origin");
var unavailable=FixedNpcDisplayPlanner.Plan(fixture.Plan.Source,FixedNpcDisplayEvidenceCatalog.UnavailableAfterReset(),new([]),new Dictionary<string,byte[]>());
Reject(()=>DiagnosticBodyRequest.Create(unavailable,request.SourceRecord.Source.OriginIdentitySha256),"unavailable resource evidence cannot render");
// TEST-only launcher mutations have an independent test digest, never release authorization.
var originalLauncher=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllBytes(args[0]))!;
void RejectLauncher(Action<System.Text.Json.Nodes.JsonNode> mutate,string label)
{
    var node=originalLauncher.DeepClone(); string baseDir=Path.GetDirectoryName(Path.GetFullPath(args[0]))!;
    foreach(string key in new[]{"profilePath","seedFixtureRoot","assetDirectory"})node[key]=Path.GetFullPath(Path.Combine(baseDir,node[key]!.GetValue<string>()));
    foreach(var p in node["sourceRoots"]!.AsObject().ToArray())node["sourceRoots"]![p.Key]=Path.GetFullPath(Path.Combine(baseDir,p.Value!.GetValue<string>()));
    mutate(node); byte[] data=JsonSerializer.SerializeToUtf8Bytes(node);
    string folder=Path.Combine(attempt,"managed-launcher-cases");Directory.CreateDirectory(folder);
    string file=Path.Combine(folder,Guid.NewGuid().ToString("N")+".json");File.WriteAllBytes(file,data);
    string pin=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(data)).ToLowerInvariant();
    try{Reject(()=>DiagnosticInputs.Load(file,pin),label);}finally{File.Delete(file);}
}
RejectLauncher(n=>n["schema"]="runtime-ready","unsupported launcher schema");
RejectLauncher(n=>n["selfSha256"]="self-certified","unknown/self-authentication field");
RejectLauncher(n=>n.AsObject().Remove("camera"),"missing camera");
RejectLauncher(n=>n["profileSha256"]=new string('0',64),"wrong independent body-profile pin");
RejectLauncher(n=>n["camera"]!["worldAuthority"]=true,"unknown camera field");
RejectLauncher(n=>n["camera"]!["orthographicSize"]=0,"invalid camera size");
RejectLauncher(n=>n["sourceRoots"]!["unity"]=null,"null source alias path");
RejectLauncher(n=>n["assetManifestWitnessKey"]="not-a-witness","unverified loader manifest");
// These links and files are synthetic test fixtures under this attempt, never original resources.
string cases=Path.Combine(attempt,"path-cases");Directory.CreateDirectory(cases);
string target=Path.Combine(cases,"target");Directory.CreateDirectory(target);
File.WriteAllText(Path.Combine(target,"data.txt"),"synthetic path witness");
Check(DiagnosticPaths.NoLinks(Path.Combine(target,"data.txt"))==Path.Combine(target,"data.txt"),"ordinary exact source path");
Reject(()=>DiagnosticPaths.RequireAttempt(candidateRoot,target,"managed"),"output outside direct attempt directory");
Reject(()=>DiagnosticPaths.RequireAttempt(candidateRoot,attempt,"engine"),"mode-swapped output attempt");
Reject(()=>DiagnosticPaths.RequireAttempt(candidateRoot,attempt,"unknown"),"unknown attempt mode");
string link=Path.Combine(cases,"link"),fileLink=Path.Combine(cases,"file-link");
Directory.CreateSymbolicLink(link,target);File.CreateSymbolicLink(fileLink,Path.Combine(target,"data.txt"));
Reject(()=>DiagnosticPaths.NoLinks(Path.Combine(link,"data.txt")),"symlink ancestor");
Reject(()=>DiagnosticPaths.NoLinks(fileLink),"symlink leaf");
Reject(()=>DiagnosticPaths.NoLinks(Path.Combine(link,"..","target","data.txt")),"lexical symlink cannot disappear through dotdot");
Reject(()=>DiagnosticPaths.RequireAttempt(candidateRoot,link,"managed"),"symlink output directory");
DiagnosticPaths.RejectOptionalLoaderManifest(target);Check(true,"no optional loader manifest present");
string optional=Path.Combine(target,"female-characters-manifest.json");File.WriteAllText(optional,"synthetic extra manifest");
Reject(()=>DiagnosticPaths.RejectOptionalLoaderManifest(target),"extra optional loader input");File.Delete(optional);
File.CreateSymbolicLink(optional,Path.Combine(target,"missing-target"));
Reject(()=>DiagnosticPaths.RejectOptionalLoaderManifest(target),"broken optional manifest link");File.Delete(optional);
DiagnosticPaths.WriteNew(attempt,"synthetic-artifact.txt",new byte[]{1});Check(true,"new artifact within attempt");
Reject(()=>DiagnosticPaths.WriteNew(attempt,"../escape",new byte[]{1}),"artifact path traversal");
try{DiagnosticPaths.WriteNew(attempt,"synthetic-artifact.txt",new byte[]{2});throw new Exception("overwrote existing artifact");}
catch(IOException){checks++;rejects++;Console.WriteLine("PASS REJECT existing artifact");}
File.Delete(fileLink);Directory.Delete(link);Directory.Delete(cases,true);
DiagnosticPaths.WriteNew(attempt,"result.json",JsonSerializer.SerializeToUtf8Bytes(new{status="PASS_MANAGED_DIAGNOSTIC_BOUNDARY_ONLY",checks,rejects,runtimeReady=0,godotRun=false},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"PASS TOTAL {checks} / {rejects} rejection cases; no engine run");
