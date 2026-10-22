using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.Shared;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is InvalidDataException or ArgumentException or JsonException or InvalidOperationException){Check(true,label);return;}throw new Exception("expected rejection: "+label);}
var root=AppContext.BaseDirectory;var table=GsNpcTemplateCatalog.Parse(File.ReadAllBytes(Path.Combine(root,"CombatTestMap/Resources/npcs.original.txt")));
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var independentLines=Encoding.GetEncoding(936).GetString(File.ReadAllBytes(Path.Combine(root,"CombatTestMap/Resources/npcs.original.txt"))).Split("\r\n",StringSplitOptions.None);
var independentHeader=independentLines[0].Split('\t');var independentRow=independentLines.Single(x=>x.StartsWith("无赖\t",StringComparison.Ordinal)).Split('\t');
Check(independentHeader[9]=="重生时间(游戏桢数)"&&independentHeader[10]=="NpcResType"&&independentRow[9]=="540"&&independentRow[10]=="无赖","independent raw GBK row/header oracle excludes off-by-one resource-type column");
var health=OrdinaryGsHealthDomains.Load(root);string config=File.ReadAllText(Path.Combine(root,"Adventure/Resources/ordinary-gs-lifecycle-v1.json"));
OrdinaryGsLifecycleDomains Parse(JsonObject c)=>OrdinaryGsLifecycleDomains.Parse(Encoding.UTF8.GetBytes(c.ToJsonString()),table,health);
JsonObject Config()=>JsonNode.Parse(config)!.AsObject();
var original=OrdinaryGsLifecycleDomains.Load(root);Check(!original.Enabled&&original.For(health.Active) is null,"deployment default disabled");
Check(original.Active.SourceRespawnFrames==540&&table.RequireUniqueSpawnTemplate("无赖").Cells[9]=="540","exact complete GS one-based column10 / zero-based index9 source540");
var all=new List<MobileNpcLifecycleDomainV1>();
foreach(int multiplier in new[]{1,2,3})foreach(var name in new[]{"gs-default","new-fast-third"})
{
 var c=Config();c["enabled"]=true;c["current"]=name+"-x"+multiplier;var registry=Parse(c);var v=registry.Active;all.Add(v);
 var h=health.Active with{NewMultiplier=multiplier,MaxHp=144*multiplier};h=h with{DomainId=MobileNpcHealthDomainContract.Digest(h)};health.Require(h);
 Check(registry.For(h)==v&&v.RespawnFrames==(name=="gs-default"?540:180),"configuration-derived core frames "+v.Alias);
 Check(v.HealthDomainId==h.DomainId&&v.GsRowSha256==h.GsRowSha256,"full GS row and health binding "+v.Alias);
 Check(original.Require(v,h)==v,"trusted archive independent of selected alias "+v.Alias);
 Reject(()=>original.Require(v with{RespawnFrames=v.RespawnFrames+1}),"cannot edit captured duration "+v.Alias);
}
Check(all.Select(v=>v.DomainId).Distinct().Count()==6,"six distinct immutable domains");
void Bad(Action<JsonObject> edit,string label){var c=Config();edit(c);Reject(()=>Parse(c),label);}
Bad(c=>c["sourceSha256"]="missing","whole source SHA required");Bad(c=>c["extra"]=1,"unknown configuration field");
Bad(c=>c["enabled"]="true","boolean enabled not coerced");Bad(c=>c["current"]="unknown","unknown current alias");
Bad(c=>c["domains"]![0]!["newScaleNumerator"]=0,"zero numerator");Bad(c=>c["domains"]![0]!["newScaleNumerator"]=2,"unapproved numerator");
Bad(c=>c["domains"]![0]!["newScaleDenominator"]=2,"unapproved half scale");Bad(c=>c["domains"]![0]!["newScaleDenominator"]=0,"zero denominator");
Bad(c=>c["domains"]![0]!["newScaleDenominator"]=1.5,"fractional denominator");Bad(c=>c["domains"]![0]!["newScaleDenominator"]=long.MaxValue,"overflow denominator");
Bad(c=>c["domains"]![0]!["gsTemplateKey"]="","empty key");Bad(c=>c["domains"]![0]!["gsTemplateKey"]="unknown","missing key");
string duplicate=table.Rows.GroupBy(v=>v.TemplateKey).First(g=>g.Key.Length>0&&g.Count()>1).Key;
Bad(c=>c["domains"]![0]!["gsTemplateKey"]=duplicate,"ambiguous actual GS key");
Bad(c=>c["domains"]![1]!["alias"]="gs-default-x1","duplicate archive alias");
Bad(c=>c["domains"]![1]!["gsTemplateKey"]="小白兔","different archive source cannot borrow existing display identity");
Bad(c=>c["domains"]![0]!["respawnFrames"]=1,"no self-asserted source duration");
Reject(()=>OrdinaryGsLifecycleDomains.Parse(Encoding.UTF8.GetBytes(config.Replace("\"enabled\": false","\"enabled\": false, \"enabled\": true")),table,health),"duplicate JSON property");
var forged=original.Active with{Alias="invented"};forged=forged with{DomainId=MobileNpcLifecycleDomainContract.Digest(forged)};MobileNpcLifecycleDomainContract.ValidateDescriptor(forged);
Reject(()=>original.Require(forged),"self-consistent digest is not trusted authority");
var reduced=Config();reduced["domains"]!.AsArray().RemoveAt(1);Reject(()=>Parse(reduced).Require(all[1]),"removed archive rejects without reinterpreting as current");
Reject(()=>MobileNpcLifecycleDomainContract.RequireHealth(all[1],null),"lifecycle requires health-v2");Reject(()=>original.Require(all[2],health.Active),"cross health identity rejected");
var rounded=all[1] with{SourceRespawnFrames=541};rounded=rounded with{DomainId=MobileNpcLifecycleDomainContract.Digest(rounded)};Reject(()=>MobileNpcLifecycleDomainContract.ValidateDescriptor(rounded),"fractional source division never rounded");
var empty=new OnlineState();string legacy=JsonSerializer.Serialize(empty,BusinessStore.Json);Check(!legacy.Contains("NpcLifecycleDomain"),"legacy empty bytes omit optional header");BusinessStore.Validate(empty);
var cnew=new OnlineState{Mode=NpcLifecyclePersistence.Mode,NpcLifecycleDomain=all[1]};BusinessStore.Validate(cnew);Check(cnew.Version==1,"local save mode retains global version1");
Reject(()=>BusinessStore.Validate(new OnlineState{NpcLifecycleDomain=all[1]}),"legacy mode cannot carry new header");Reject(()=>BusinessStore.Validate(new OnlineState{Mode=NpcLifecyclePersistence.Mode}),"new mode cannot omit header");
var clone=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(cnew,BusinessStore.Json),BusinessStore.Json)!;Check(clone.Mode==cnew.Mode&&clone.NpcLifecycleDomain==cnew.NpcLifecycleDomain,"real snapshot clone preserves mode and identity");
Reject(()=>NpcLifecyclePersistence.Open(empty,all[1],true),"even existing empty legacy file is not silently migrated");Reject(()=>NpcLifecyclePersistence.RequireExpected(cnew,all[0]),"current change cannot reinterpret enrolled world");
var old=new StoredMobileBasicAttack(MobileBasicAttackPolicy.Id,MobileBasicAttackPolicy.SourceSha256,MobileBasicAttackPolicy.ProfileSha256,1,1,1,1,1,[]);
Check(MobileBasicAttackPolicy.RequireDomain(old) is null&&!JsonSerializer.Serialize(old,BusinessStore.Json).Contains("Lifecycle"),"legacy receipt bytes stay lifecycle-free");
var modern=old with{Policy=MobileNpcLifecycleDomainContract.BasicAttackPolicy,NpcHealthDomainV2=health.Active,NpcLifecycleDomain=all[1],ProfileSha256=MobileBasicAttackPolicy.ProfileFor(health.Active)};
Check(MobileBasicAttackPolicy.RequireDomain(modern)==health.Active,"new persisted policy validated separately from unchanged damage profile");
Reject(()=>MobileBasicAttackPolicy.RequireDomain(modern with{NpcLifecycleDomain=null}),"new historical policy cannot lose header");
Reject(()=>MobileBasicAttackPolicy.RequireDomain(modern with{Policy=MobileNpcHealthDomainContract.BasicAttackPolicy}),"old health policy cannot smuggle lifecycle header");
Reject(()=>MobileBasicAttackPolicy.RequireDomain(modern with{NpcLifecycleDomain=all[2]}),"receipt life and HP domains must agree");
if(args.Length!=1||Directory.Exists(args[0]))throw new ArgumentException("fresh output directory required");Directory.CreateDirectory(args[0]);
string dir=Path.Combine(args[0],"new"),file=Path.Combine(dir,"business-world.json");
using(var store=new BusinessStore(dir,npcLifecycleDomain:all[1])){Check(store.State.Mode==NpcLifecyclePersistence.Mode&&store.State.NpcLifecycleDomain==all[1],"actual empty-store enrollment before actors or attacks");var before=File.ReadAllBytes(file);store.State.NpcLifecycleDomain=all[0];Reject(()=>store.Save(),"atomic writer rejects changing captured world domain");Check(File.ReadAllBytes(file).SequenceEqual(before),"rejected snapshot leaves durable bytes unchanged");store.State.NpcLifecycleDomain=all[1];store.Save();}
using(var store=new BusinessStore(dir,npcLifecycleDomain:all[1]))Check(store.State.NpcLifecycleDomain==all[1],"actual empty-store cold read exact identity");
Reject(()=>{using var store=new BusinessStore(dir);},"feature-disabled reader rejects enrolled save");Reject(()=>{using var store=new BusinessStore(dir,npcLifecycleDomain:all[0]);},"other current domain refuses actual cold store");
string legacyDir=Path.Combine(args[0],"legacy");using(var store=new BusinessStore(legacyDir))Check(store.State.Mode==BusinessStore.Mode,"actual old empty save unchanged");Reject(()=>{using var store=new BusinessStore(legacyDir,npcLifecycleDomain:all[1]);},"actual old empty save cannot opt in through restart");
Console.WriteLine("PASS lifecycle source/persistence checks="+checks+"; actual TCP expiry tests separate");
