using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.Shared;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is InvalidDataException or ArgumentException or JsonException or InvalidOperationException){Check(true,label);return;}throw new Exception("expected reject: "+label);}
string root=AppContext.BaseDirectory;
var table=GsNpcTemplateCatalog.Parse(File.ReadAllBytes(Path.Combine(root,"CombatTestMap/Resources/npcs.original.txt")));
var adapters=OrdinaryGsTemplateAdapters.Load(root);
var config=File.ReadAllText(Path.Combine(root,"Adventure/Resources/ordinary-gs-health-domains-v2.json"));
var original=OrdinaryGsHealthDomains.Load(root);
var all=new List<MobileNpcHealthDomainV2>();
foreach(int multiplier in new[]{1,2,3})
{
 var registry=OrdinaryGsHealthDomains.Parse(Encoding.UTF8.GetBytes(config.Replace("\"current\": \"ordinary-new-x1\"","\"current\": \"ordinary-new-x"+multiplier+"\"")),table,adapters);
 var domain=registry.Active;all.Add(domain);
 Check(domain.GsBaseHp==144&&domain.MaxHp==144*multiplier,"full GS base and NEW multiplier "+multiplier);
 Check(domain.GsRowSha256==table.RequireUniqueSpawnTemplate("无赖").RawRowSha256,"exact raw row binding "+multiplier);
 Check(original.Require(domain)==domain,"retained archive independent of current "+multiplier);
 MobileBasicAttackPolicy.RequireTarget(new("test_epoch",28732,1,1,domain.MaxHp,domain.MaxHp,9),domain);
 Reject(()=>MobileBasicAttackPolicy.RequireTarget(new("test_epoch",28732,1,1,domain.MaxHp+1,domain.MaxHp,9),domain),"HP above configured max");
 Reject(()=>original.Require(domain with{MaxHp=domain.MaxHp+1}),"tampered descriptor max");
}
Check(all.Select(x=>x.DomainId).Distinct().Count()==3,"versioned multiplier identities distinct");
Reject(()=>OrdinaryGsHealthDomains.Parse(Encoding.UTF8.GetBytes(config.Replace("\"newMultiplier\": 2","\"newMultiplier\": 0")),table,adapters),"zero multiplier");
Reject(()=>OrdinaryGsHealthDomains.Parse(Encoding.UTF8.GetBytes(config.Replace("\"current\": \"ordinary-new-x1\"","\"current\": \"missing\"")),table,adapters),"unknown current");
Reject(()=>OrdinaryGsHealthDomains.Parse(Encoding.UTF8.GetBytes(config.Replace("无赖","unknown")),table,adapters),"unknown GS key");
Reject(()=>OrdinaryGsHealthDomains.Parse(Encoding.UTF8.GetBytes(config.Replace("\"prototypeId\": 1183","\"prototypeId\": 1116")),table,adapters),"unsupported display");
Reject(()=>MobileBasicAttackPolicy.RequireTarget(new("test_epoch",28732,1,1,288,288,9),null),"v1 still rejects v2 HP");
var request=new AuthRequest();Check(!JsonSerializer.Serialize(request).Contains("GsNpcHealth"),"absent v1 request bytes omit new fields");
Check(!JsonSerializer.Serialize(new AuthResult()).Contains("GsNpcHealth"),"absent v1 response bytes omit new fields");
void BadConfig(Action<System.Text.Json.Nodes.JsonObject> change,string label)
{var c=System.Text.Json.Nodes.JsonNode.Parse(config)!.AsObject();change(c);Reject(()=>OrdinaryGsHealthDomains.Parse(Encoding.UTF8.GetBytes(c.ToJsonString()),table,adapters),label);}
BadConfig(c=>c["sourceSha256"]="unknown","wrong complete source hash");
BadConfig(c=>c["extra"]=1,"unknown config field");
BadConfig(c=>c["domains"]![0]!["newMultiplier"]=4,"unapproved multiplier4");
BadConfig(c=>c["domains"]![0]!["newMultiplier"]=1.5,"fractional multiplier");
BadConfig(c=>c["domains"]![0]!["gsTemplateKey"]="","empty GS key");
BadConfig(c=>c["domains"]![1]!["alias"]="ordinary-new-x1","duplicate alias");
BadConfig(c=>c["domains"]![1]!["newMultiplier"]=1,"duplicate domain under another alias");
BadConfig(c=>c["domains"]![0]!["maxHp"]=432,"HP self-assertion not accepted in config");
var duplicateKey=table.Rows.GroupBy(r=>r.TemplateKey).First(g=>g.Key.Length>0&&g.Count()>1).Key;
BadConfig(c=>c["domains"]![0]!["gsTemplateKey"]=duplicateKey,"ambiguous actual GS key");
foreach(var domain in all)
{
 Reject(()=>original.Require(domain with{GsRowSha256=new string('0',64)}),"forged source row");
 Reject(()=>original.Require(domain with{DomainId=new string('0',64)}),"forged domain identity");
 Reject(()=>MobileBasicAttackPolicy.RequireTarget(new("test_epoch",28733,1,1,1,domain.MaxHp,9),domain),"wrong actual spawn");
 Reject(()=>MobileBasicAttackPolicy.RequireTarget(new("test_epoch",28732,0,1,1,domain.MaxHp,9),domain),"unbound creation");
 Reject(()=>MobileBasicAttackPolicy.RequireTarget(new("test_epoch",28732,1,1,1,144*4,9),domain),"cross-domain target maximum");
}
var forged=all[0] with{GsBaseHp=145,MaxHp=145};forged=forged with{DomainId=MobileNpcHealthDomainContract.Digest(forged)};
MobileNpcHealthDomainContract.ValidateDescriptor(forged);Reject(()=>original.Require(forged),"self-consistent save hash cannot invent authoritative HP");
var archive=System.Text.Json.Nodes.JsonNode.Parse(config)!.AsObject();archive["domains"]!.AsArray().RemoveAt(1);
var reduced=OrdinaryGsHealthDomains.Parse(Encoding.UTF8.GetBytes(archive.ToJsonString()),table,adapters);Reject(()=>reduced.Require(all[1]),"removed archive fails closed no reinterpretation");
var legacy=new StoredMobileBasicAttack(MobileBasicAttackPolicy.Id,MobileBasicAttackPolicy.SourceSha256,MobileBasicAttackPolicy.ProfileSha256,1,1,1,1,1,[]);
Check(MobileBasicAttackPolicy.RequireDomain(legacy) is null&&!JsonSerializer.Serialize(legacy,BusinessStore.Json).Contains("NpcHealthDomain"),"legacy stored header remains v1 no domain bytes");
Reject(()=>MobileBasicAttackPolicy.RequireDomain(legacy with{NpcHealthDomainV2=all[0]}),"legacy policy cannot be reinterpreted as v2");
Reject(()=>MobileBasicAttackPolicy.RequireDomain(legacy with{Policy=MobileNpcHealthDomainContract.BasicAttackPolicy}),"v2 cannot omit domain");
Check(MobileBasicAttackPolicy.ProfileFor(null)==MobileBasicAttackPolicy.ProfileSha256,"legacy profile hash unchanged");
Check(all.Select(MobileBasicAttackPolicy.ProfileFor).Distinct().Count()==3&&!all.Select(MobileBasicAttackPolicy.ProfileFor).Contains(MobileBasicAttackPolicy.ProfileSha256),"v2 policy hashes isolate all domain versions from v1");
var otherUniqueKey=table.Rows.GroupBy(r=>r.TemplateKey,StringComparer.Ordinal).Where(g=>g.Key.Length>0&&g.Key!="无赖"&&g.Count()==1)
 .Select(g=>g.Single()).First(r=>int.TryParse(r.Cells[4],System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out var hp)&&hp is >0 and <=333333&&hp.ToString(System.Globalization.CultureInfo.InvariantCulture)==r.Cells[4]).TemplateKey;
var wrongArchive=System.Text.Json.Nodes.JsonNode.Parse(config)!.AsObject();wrongArchive["domains"]![1]!["gsTemplateKey"]=otherUniqueKey;
bool archiveAdapterRejected=false;
try{OrdinaryGsHealthDomains.Parse(Encoding.UTF8.GetBytes(wrongArchive.ToJsonString()),table,adapters);}
catch(InvalidDataException e)when(e.Message=="ordinary_gs_health_adapter_mismatch"){archiveAdapterRejected=true;}
Check(archiveAdapterRejected,"non-current archive cannot bind another real unique GS key to existing display");
Console.WriteLine("PASS source-domain checks="+checks+"; TCP results separate");
