using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
string root=args[0],baseRoot=args[1];
byte[] configBytes=File.ReadAllBytes(Path.Combine(root,"config/configured-world/maps.v1.json"));string configHash=Convert.ToHexString(SHA256.HashData(configBytes));
var original=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(configBytes,NewConfiguredWorldContract.Json)!;
var c=original with{Maps=original.Maps.Where(r=>r.ClientMapId is 1 or 518).ToArray()};
byte[] nav1=File.ReadAllBytes(Path.Combine(baseRoot,"client/assets/maps/10001_wulingmeng/navigation.json.gz")),nav518=File.ReadAllBytes(Path.Combine(root,"tests/Map518ClientNavigation/resources/navigation.json.gz")),selection=File.ReadAllBytes(Path.Combine(root,"tests/Map518SourceContract/selection.json"));
var contract=NewConfiguredMapSourceContracts.Compile(selection);var reads=new List<uint>();
byte[] Read(NewConfiguredMap row){reads.Add(row.ClientMapId);return row.ClientMapId==1?nav1:nav518;}
byte[] Bytes(NewConfiguredWorldConfiguration x)=>JsonSerializer.SerializeToUtf8Bytes(x,NewConfiguredWorldContract.Json);
int checks=0;void Check(bool b,string why){checks++;if(!b)throw new Exception(why);}
void Reject(Action call,string? code=null){bool rejected=false;try{call();}catch(InvalidDataException e){rejected=true;if(code is not null)Check(e.Message==code,"wrong rejection: "+e.Message);}Check(rejected,"must reject");}
var old=NewConfiguredWorldCatalog.Compile(Bytes(c),Read,semanticIdentity:true);Check(old.PlayableMaps.Count==1&&old.MapSourceContractIdentity is null,"legacy baseline");string legacyIdentity=NewConfiguredJsonInput.CatalogIdentity(Bytes(c),NewConfiguredWorldNavigationUse.NativeOnly,new Dictionary<uint,string>{{1,NewConfiguredJsonInput.NavigationIdentity(nav1,true)}});Check(old.IdentitySha256==legacyIdentity,"legacy identity unchanged");
reads.Clear();var disabled=NewConfiguredWorldCatalog.CompileWithSourceContracts(Bytes(c),Read,contract);Check(disabled.NativeNavigationCount==1&&reads.SequenceEqual(new uint[]{1}),"contract does not promote or read518");Reject(()=>disabled.RequirePlayable(518),"configured_world_map_unavailable");Check(disabled.MapSourceContractIdentity==contract.IdentitySha256&&disabled.IdentitySha256==contract.BindCatalogIdentity(legacyIdentity)&&disabled.IdentitySha256!=old.IdentitySha256,"explicit identity domain");
var row=c.Maps.Single(r=>r.ClientMapId==518) with{Availability=NewConfiguredWorldContract.NavigationReady,NavigationSha256=Convert.ToHexString(SHA256.HashData(nav518)).ToLowerInvariant(),EntryX=26.525400161743164,EntryZ=35.26380157470703,EntryPolicy=NewConfiguredMapSourceContracts.OriginalTeleportPolicy};
NewConfiguredWorldConfiguration With(NewConfiguredMap r)=>c with{Maps=c.Maps.Select(x=>x.ClientMapId==518?r:x).ToArray()};var candidate=With(row);
Reject(()=>NewConfiguredWorldCatalog.Compile(Bytes(candidate),Read,semanticIdentity:true),"configured_world_entry_policy");
var joined=NewConfiguredWorldCatalog.CompileWithSourceContracts(Bytes(candidate),Read,contract);Check(joined.NativeNavigationCount==2&&joined.UnityRevision==NewConfiguredMapSourceContracts.SchemaRevision,"separate actual resource revisions");Check(joined.RequirePlayable(1)==old.RequirePlayable(1),"existing row unchanged");var entry=joined.Entry(518);Check(entry.X==row.EntryX&&entry.Z==row.EntryZ&&entry.RuntimeMapId==1000518,"actual source759 entry");Check(joined.Contains(518,entry.X,entry.Z),"native entry containment");Check(joined.WithPlayableRestriction(new HashSet<uint>{1}).MapSourceContractIdentity==contract.IdentitySha256,"restriction retains contract identity");Reject(()=>joined.WithPlayableRestriction(new HashSet<uint>{1}).RequirePlayable(518),"configured_world_map_unavailable");
var identities=new Dictionary<uint,string>{{1,NewConfiguredJsonInput.NavigationIdentity(nav1,true)},{518,NewConfiguredJsonInput.NavigationIdentity(nav518,true)}};Check(joined.IdentitySha256==contract.BindCatalogIdentity(NewConfiguredJsonInput.CatalogIdentity(Bytes(candidate),NewConfiguredWorldNavigationUse.NativeOnly,identities)),"shared client/server identity recipe");
foreach(var wrong in new[]{row with{EntryPolicy="NEW-largest-native-polygon-center-v1"},row with{EntryX=26},row with{EntryZ=-35.26380157470703},row with{NavigationSha256=new string('0',64)}})Reject(()=>NewConfiguredWorldCatalog.CompileWithSourceContracts(Bytes(With(wrong)),Read,contract),"map_source_contract_entry_binding");
Reject(()=>NewConfiguredWorldCatalog.CompileWithSourceContracts(Bytes(candidate with{UnityRevision=NewConfiguredMapSourceContracts.ResourceRevision}),Read,contract),"map_source_contract_catalog_provenance");
foreach(var change in new Action<JsonNode>[]{n=>n["version"]=2,n=>n["maps"]![0]!["clientMapId"]=1,n=>n["maps"]![0]!["teleportPointId"]=518,n=>n["maps"]![0]!["resourceRevision"]=NewConfiguredMapSourceContracts.SchemaRevision,n=>n["maps"]![0]!["worlddbSha256"]="wrong",n=>n["maps"]![0]!["entryY"]=.009411288425326347,n=>n["maps"]![0]!["entryPolicy"]="NEW-largest-native-polygon-center-v1",n=>n["maps"]![0]!["navigationPayloadSha256"]=new string('0',64),n=>n["unknown"]=true}){var n=JsonNode.Parse(selection)!;change(n);Reject(()=>NewConfiguredMapSourceContracts.Compile(System.Text.Encoding.UTF8.GetBytes(n.ToJsonString())));}
byte[] altered;using(var doc=NewMapBundleIdentityContract.ParseSidecar(nav518)){var n=JsonNode.Parse(doc.RootElement.GetRawText())!;n["navigation"]!["spawn"]![0]=26.0;using var output=new MemoryStream();using(var gz=new GZipStream(output,CompressionLevel.Optimal,true)){var b=System.Text.Encoding.UTF8.GetBytes(n.ToJsonString());gz.Write(b);}altered=output.ToArray();}
Reject(()=>NewConfiguredWorldCatalog.CompileWithSourceContracts(Bytes(candidate),r=>r.ClientMapId==1?nav1:altered,contract),"map_source_contract_navigation_payload");
var missingY=JsonNode.Parse(selection)!;missingY["maps"]![0]!.AsObject().Remove("entryY");Reject(()=>NewConfiguredMapSourceContracts.Compile(System.Text.Encoding.UTF8.GetBytes(missingY.ToJsonString())));
Reject(()=>NewConfiguredMapSourceContracts.Compile(System.Text.Encoding.UTF8.GetBytes(System.Text.Encoding.UTF8.GetString(selection).Replace("\"version\": 1", "\"version\": 1, \"version\": 1"))));
var reordered=NewConfiguredMapSourceContracts.Compile(System.Text.Encoding.UTF8.GetBytes(JsonNode.Parse(selection)!.ToJsonString()));Check(reordered.IdentitySha256==contract.IdentitySha256,"format-independent contract identity");Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"config/configured-world/maps.v1.json"))))==configHash,"production configuration untouched");
var clientNav=new Dictionary<uint,string>{{1,NewConfiguredJsonInput.NavigationIdentity(nav1,true)}};
Check(contract.CatalogIdentity(Bytes(c),clientNav)==disabled.IdentitySha256,"shared disabled startup identity agrees with server");
Check(contract.CatalogIdentity(Bytes(candidate),identities)==joined.IdentitySha256,"shared candidate startup identity agrees with server");
Reject(()=>contract.CatalogIdentity(Bytes(c),identities),"map_source_contract_identity_navigation_set");
Reject(()=>contract.CatalogIdentity(Bytes(candidate),clientNav),"map_source_contract_identity_navigation_set");
Reject(()=>contract.CatalogIdentity(Bytes(c),new Dictionary<uint,string>()),"map_source_contract_identity_navigation_set");
foreach(string digest in new[]{"",new string('x',64),clientNav[1].ToUpperInvariant()})
 Reject(()=>contract.CatalogIdentity(Bytes(c),new Dictionary<uint,string>{{1,digest}}),"map_source_contract_identity_navigation_digest");
var different=new Dictionary<uint,string>(clientNav){{2,clientNav[1]}};
Reject(()=>contract.CatalogIdentity(Bytes(c),different),"map_source_contract_identity_navigation_set");
Check(contract.CatalogIdentity(Bytes(c),new Dictionary<uint,string>{{1,new string('0',64)}})!=disabled.IdentitySha256,"different loaded resource identity cannot negotiate same catalog");
Check(contract.CatalogIdentity(System.Text.Encoding.UTF8.GetBytes(JsonNode.Parse(Bytes(c))!.ToJsonString()),clientNav)==disabled.IdentitySha256,"format-independent startup catalog");
Reject(()=>contract.CatalogIdentity(Bytes(c with{Maps=c.Maps.Concat(new[]{c.Maps[0]}).ToArray()}),clientNav),"map_source_contract_identity_scope");
// File integration uses an owned fresh directory. No 518 resource is installed or read.
string scratch=Path.Combine(Path.GetTempPath(),"map518-contract-loader-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(scratch);
try
{
 string cfg=Path.Combine(scratch,"maps.json"),sel=Path.Combine(scratch,"source.json"),maps=Path.Combine(scratch,"maps");
 Directory.CreateDirectory(Path.Combine(maps,c.Maps.Single(r=>r.ClientMapId==1).ResourceName));
 File.WriteAllBytes(cfg,Bytes(c));File.WriteAllBytes(sel,selection);
 File.WriteAllBytes(Path.Combine(maps,c.Maps.Single(r=>r.ClientMapId==1).ResourceName,"navigation.json.gz"),nav1);
 var clientSelection=NewConfiguredMapSourceContracts.Load(sel);
 var fromFiles=NewConfiguredWorldCatalog.LoadWithSourceContracts(cfg,maps,sel);
 Check(fromFiles.IdentitySha256==disabled.IdentitySha256,"file and memory catalog match");
 Check(fromFiles.MapSourceContractIdentity==clientSelection.IdentitySha256,"independent process selection identity");
 Check(fromFiles.NativeNavigationCount==1&&!Directory.Exists(Path.Combine(maps,"10518_tianlao")),"disabled518 needs no installed assets");
 Reject(()=>fromFiles.RequirePlayable(518),"configured_world_map_unavailable");
 Check(NewConfiguredWorldCatalog.Load(cfg,maps,semanticIdentity:true).IdentitySha256==old.IdentitySha256,"legacy loader ignores adjacent selection");
 Reject(()=>NewConfiguredMapSourceContracts.Load("source.json"),"map_source_contract_absolute_path_required");
 Reject(()=>NewConfiguredWorldCatalog.LoadWithSourceContracts("maps.json",maps,sel),"configured_world_absolute_paths_required");
 Reject(()=>NewConfiguredWorldCatalog.LoadWithSourceContracts(cfg,"maps",sel),"configured_world_absolute_paths_required");
 File.WriteAllBytes(sel,new byte[16385]);Reject(()=>NewConfiguredMapSourceContracts.Load(sel),"map_source_contract_budget");
 Check(clientSelection.IdentitySha256==contract.IdentitySha256,"loaded contract snapshot survives file replacement");
 File.WriteAllBytes(sel,Array.Empty<byte>());Reject(()=>NewConfiguredMapSourceContracts.Load(sel),"map_source_contract_budget");
 File.WriteAllText(sel,"{}");Reject(()=>NewConfiguredWorldCatalog.LoadWithSourceContracts(cfg,maps,sel));
 bool missing=false;try{NewConfiguredMapSourceContracts.Load(Path.Combine(scratch,"missing.json"));}catch(FileNotFoundException){missing=true;}Check(missing,"missing selection fails closed");
}
finally{Directory.Delete(scratch,true);}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_EXPLICIT_SOURCE_CONTRACT_NO_PRODUCTION_ACTIVATION",checks,disabledPlayableMaps=disabled.PlayableMaps.Select(r=>r.ClientMapId),isolatedInMemoryPlayableMaps=joined.PlayableMaps.Select(r=>r.ClientMapId),contractIdentity=contract.IdentitySha256,productionCatalogChanged=false,mapOpened=false}));
