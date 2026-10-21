using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
if(args.Length!=4)throw new ArgumentException("formal252-source-root original-maps actual-exited38-save fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),source=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
if(Directory.Exists(output)||output==source||output.StartsWith(source+Path.DirectorySeparatorChar,StringComparison.Ordinal)||source.StartsWith(output+Path.DirectorySeparatorChar,StringComparison.Ordinal))throw new IOException("fresh independent clone output required");
string H(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
int checks=0;void Check(bool yes,string name){if(!yes)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
var pins=new Dictionary<string,string>{{"Jianxia2.BusinessHost.dll","f6de0da15deeb7f0b64e8979819663a27cfb9ce21dc410bf16550c0f7ada6314"},{"Jianxia2.Shared.dll","ad675c33d129b5290f8e62e62af267bd276f7955689261d651621734ab0b7497"},{"GsFoundation.WalkStep.dll","bb41844ce1f8cd47c26e0669b3c23f3dc7027975ec1ed5dea29710d5b1e5e80e"}};
foreach(var p in pins)Check(H(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,p.Key)))==p.Value,"exact formal252 dependency "+p.Key);
Check(BusinessStore.Json.UnmappedMemberHandling==JsonUnmappedMemberHandling.Disallow,"actual252 strict unknown-member option");
var originals=Directory.GetFiles(source,"*",SearchOption.AllDirectories).ToDictionary(p=>Path.GetRelativePath(source,p),File.ReadAllBytes);
Check(originals.ContainsKey("business-world.json")&&originals.ContainsKey("mobile-bootstrap-save.json"),"actual exited38 world and profile present");
using(var document=JsonDocument.Parse(originals["business-world.json"]))
{
 var metric=document.RootElement.GetProperty("MobileMetricRecords").EnumerateObject().Select(x=>x.Value).Single(x=>x.TryGetProperty("Chanyuan",out var c)&&c.ValueKind==JsonValueKind.Object);
 var stored=metric.GetProperty("Chanyuan");
 Check(stored.GetProperty("Grant").GetProperty("PolicyId").GetString()=="NEW-mobile-chanyuan45-standing-mana40-rebuild-v10"&&stored.GetProperty("Ticks").GetArrayLength()>0,"source is actual learned45 with existing recovery witnesses");
}
Directory.CreateDirectory(output);string clone=Path.Combine(output,"clone");Directory.CreateDirectory(clone);
foreach(var f in originals){string p=Path.Combine(clone,f.Key);Directory.CreateDirectory(Path.GetDirectoryName(p)!);File.WriteAllBytes(p,f.Value);}
string projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
var options=MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",maps,"--data-dir",clone,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])??throw new Exception("CLI");
BusinessServer? unexpectedHost=null;JsonException? rejection=null;
try
{
 // Constructor only. No StartAsync, authentication, selection, migration or Save.
 unexpectedHost=new BusinessServer(new(business,clone,maps,0,AdventureNavigationPath:east,MobileBootstrap:options));
}
catch(JsonException e){rejection=e;}
finally
{
 // Host.DisposeAsync can checkpoint. Never call it here. An unexpected successful
 // constructor releases only Store's non-writing lease; process termination owns
 // unused resources. Expected strict rejection already disposes its own lease.
 unexpectedHost?.Store.Dispose();
 Check(Directory.GetFiles(source,"*",SearchOption.AllDirectories).Select(p=>Path.GetRelativePath(source,p)).Order().SequenceEqual(originals.Keys.Order()),"original exact file set unchanged");
 Check(originals.All(f=>File.ReadAllBytes(Path.Combine(source,f.Key)).SequenceEqual(f.Value)),"original all file bytes unchanged");
 Check(Directory.GetFiles(clone,"*",SearchOption.AllDirectories).Select(p=>Path.GetRelativePath(clone,p)).Order().SequenceEqual(originals.Keys.Order()),"clone exact file set unchanged");
 Check(originals.All(f=>File.ReadAllBytes(Path.Combine(clone,f.Key)).SequenceEqual(f.Value)),"clone all file bytes unchanged");
}
Check(unexpectedHost is null,"old252 did not construct with unsupported45 state");
Check(rejection is not null&&rejection.Path is not null&&rejection.Path.Contains("MobileMetricRecords",StringComparison.Ordinal)&&rejection.Path.EndsWith(".Chanyuan",StringComparison.Ordinal)&&rejection.Message.Contains("Chanyuan",StringComparison.Ordinal),"exact named Chanyuan JsonException, not a generic load failure");
using(var lease=new FileStream(Path.Combine(clone,"business-world.lock"),FileMode.Open,FileAccess.ReadWrite,FileShare.None))Check(lease.Length==0,"failed constructor released non-writing lease");
File.WriteAllText(Path.Combine(output,"public-result.json"),JsonSerializer.Serialize(new{stage="ACTUAL_FORMAL252_CONSTRUCTOR_REJECTS38_CHANYUAN",sourceWorldSha256=H(originals["business-world.json"]),exceptionType=rejection!.GetType().FullName,unknownField="Chanyuan",exactPathEndsWithChanyuan=true,originalAllBytesUnchanged=true,cloneAllBytesUnchanged=true,startAsyncCalled=false,hostDisposeCheckpointCalled=false,checks},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine("CHANYUAN_REVERSE252_CONSTRUCTOR_REJECT_FINALPASS "+checks);
