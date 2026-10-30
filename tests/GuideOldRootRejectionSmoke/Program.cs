using System.Text.Json;
using System.Security.Cryptography;
using S = XinWuLin.All31ManualLevel.Persistence;
using G = XinWuLin.GenericNewQuest;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
string source=args[0], destination=args[1], config=args[2];
if(Directory.Exists(destination))throw new Exception("fresh destination required");
Directory.CreateDirectory(destination);
var files=Directory.GetFiles(source,"*.json").ToDictionary(p=>Path.GetFileName(p)!,p=>File.ReadAllBytes(p));
foreach(var f in files)File.WriteAllBytes(Path.Combine(destination,f.Key!),f.Value);
var bytes=File.ReadAllBytes(Path.Combine(config,"talk-kill-source-deployment.v1.json"));
using var doc=JsonDocument.Parse(bytes);
var deployment=G.Deployment.Load(bytes,G.Policy.HashText(System.Text.Encoding.UTF8.GetString(bytes)),doc.RootElement.GetProperty("registrySha256").GetString()!);
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));
var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
string rejection="";
try{using var old=S.FreshCombatQuestStore.OpenOrdinaryGeneric(destination,policy,registry,deployment,S.OrdinaryGenericFreshCreationPolicy.Create(2));}
catch(Exception e)when(e is InvalidOperationException or InvalidDataException){rejection=e.Message;}
if(!rejection.Contains("generic_root_snapshot_shape")&&!rejection.Contains("quest_store_profile_no_legacy_or_backend_import"))throw new Exception("expected old serialization/profile rejection, actual: "+rejection);
if(Directory.GetFiles(destination,"*.json").Length!=files.Count)throw new Exception("old root JSON file count changed");
foreach(var f in files)if(!File.ReadAllBytes(Path.Combine(destination,f.Key!)).SequenceEqual(f.Value))throw new Exception("old root JSON rewritten");
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,oldSource=source,safeJsonFiles=files.Count,rejection,scope="Byte-cloned real previously released schema12 root; same original four-task deployment identity. New guide serialization refuses old root rather than migrating or silently accepting it. No lease/token bytes copied."}));
