using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
string root=args[0],baseRoot=args[1];
var original=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes(Path.Combine(root,"config/configured-world/maps.v1.json")),NewConfiguredWorldContract.Json)!;
var c=original with{Maps=original.Maps.Where(r=>r.ClientMapId is 1 or 518).ToArray()};
byte[] nav1=File.ReadAllBytes(Path.Combine(baseRoot,"client/assets/maps/10001_wulingmeng/navigation.json.gz")),nav518=File.ReadAllBytes(Path.Combine(root,"tests/Map518ClientNavigation/resources/navigation.json.gz"));
var read=new List<uint>();
NewConfiguredWorldCatalog Compile(NewConfiguredWorldConfiguration config){read.Clear();return NewConfiguredWorldCatalog.Compile(JsonSerializer.SerializeToUtf8Bytes(config,NewConfiguredWorldContract.Json),r=>{read.Add(r.ClientMapId);return r.ClientMapId==1?nav1:nav518;},semanticIdentity:true);}
int checks=0;var outcomes=new List<object>();void Check(bool b,string reason){checks++;if(!b)throw new Exception(reason);}
void Reject(string name,string code,Action action){try{action();throw new Exception("unexpected acceptance: "+name);}catch(InvalidDataException e){Check(e.Message==code,name+": "+e.Message);outcomes.Add(new{name,code,readMaps=read.ToArray()});}}
var baseline=Compile(c);Check(baseline.NativeNavigationCount==1&&baseline.PlayableMaps.Select(r=>r.ClientMapId).SequenceEqual(new uint[]{1}),"only original1 playable");Check(read.SequenceEqual(new uint[]{1}),"disabled518 never reads candidate navigation");
Reject("unchanged518 unavailable","configured_world_map_unavailable",()=>baseline.RequirePlayable(518));
Reject("resource restriction cannot add518","configured_world_restriction_cannot_add_maps",()=>baseline.WithPlayableRestriction(new HashSet<uint>{1,518}));
var row=c.Maps.Single(r=>r.ClientMapId==518) with{Availability=NewConfiguredWorldContract.NavigationReady,NavigationSha256=Convert.ToHexString(SHA256.HashData(nav518)).ToLowerInvariant(),EntryX=26.525400161743164,EntryZ=35.26380157470703,EntryPolicy="ORIGINAL-worlddb-teleport-point-v1"};
NewConfiguredWorldConfiguration With(NewConfiguredMap map)=>c with{Maps=c.Maps.Select(r=>r.ClientMapId==518?map:r).ToArray()};
// Deliberately rejected in-memory proposals only; never save changed catalog rows.
Reject("honestly labelled original759 policy","configured_world_entry_policy",()=>Compile(With(row)));Check(!read.Contains(518),"new entry policy fails before518 nav read");
Reject("legacy label does not solve source mismatch","configured_world_navigation_identity",()=>Compile(With(row with{EntryPolicy="NEW-largest-native-polygon-center-v1"})));Check(read.SequenceEqual(new uint[]{1,518}),"518 source revision checked");
Reject("global revision rewrite breaks existing map1","configured_world_navigation_identity",()=>Compile(With(row with{EntryPolicy="NEW-largest-native-polygon-center-v1"}) with{UnityRevision="80d85636b0cd82bd5f334a2a6a360f507f4abdb7"}));Check(read.SequenceEqual(new uint[]{1}),"existing map1 rejected first");
Check(original.Maps.Single(r=>r.ClientMapId==518).Availability=="SourceReferenceConversionFailed","original object unchanged");
var result=new{status="PASS_ACTUAL_SERVER_CATALOG_BOUNDARIES_NOT_OPEN",checks,outcomes,fixtureClientMapIds=new[]{1,518},map1NavigationSha256=Convert.ToHexString(SHA256.HashData(nav1)).ToLowerInvariant(),map518NavigationSha256=Convert.ToHexString(SHA256.HashData(nav518)).ToLowerInvariant(),mapOpened=false,configurationWritten=false};
File.WriteAllText(args[2],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine(JsonSerializer.Serialize(result));
