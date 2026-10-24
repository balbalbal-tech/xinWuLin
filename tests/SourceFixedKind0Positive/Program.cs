using Jianxia2.GS;
using System.Text;
using Jianxia2.MobileMetric;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;

// Offline real-source factory test. No listeners, original binaries, scripts, network or world activation.
if(args.Length!=4)throw new ArgumentException("pak sourceSnapshot configDirectory navigation9.gz");
string Sha(byte[] b)=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(b)).ToLowerInvariant();
int checks=0;var rejected=new List<string>();
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is SourceSpawnDescriptorException or InvalidDataException or ArgumentException){rejected.Add(label);checks++;return;}throw new Exception("not_rejected:"+label);}
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936);
byte[] pak=File.ReadAllBytes(args[0]);Check(Sha(pak)=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","pak_pin");
string Local(string p)=>Path.Combine(args[1],p.TrimStart('\\').Replace('\\','/'));
string[] paths=["\\maps\\map_list.ini","\\settings\\npcs.txt","\\settings\\npc\\npc_replace_name_old.txt","\\settings\\npc\\npc_replace_name_new.txt"];
var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"verified-source/maps_s.pak",new Recovered_KapkArchive(pak))],paths.Select(p=>new Recovered_LooseMemoryFile(gbk.GetBytes(p),File.ReadAllBytes(Local(p)),p)));
var catalog=New_GsSpawnCatalogReader.Read(source,108,"5988037fa7f800370581c30c23d3b12a37655a9c");
byte[] Read(string p){if(!source.TryRead(gbk.GetBytes(p),out var r))throw new Exception("missing:"+p);return r!.Bytes;}
var files=catalog.Sources.Select(r=>{var b=Read(r.VirtualPath);return SourceSpawnFileDigest.Capture(r.VirtualPath,b,Sha(b));}).Append(SourceSpawnFileDigest.Capture("data/maps_s.pak",pak,Sha(pak))).ToArray();
var map=new SourceSpawnMapIdentity(catalog.RevisionLabel,108,catalog.MapStem,files);
Check(map.IdentitySha256=="b4251001040a6ecfa6fdcaaa6bbb7b7614b1a6b409a14b71bde34f27ee4b4d4e","inventory_pin");
var evidence=File.ReadAllBytes(Path.Combine(args[2],"gs108-kind0-source-evidence.v3.json"));
var visuals=SourceVisualCatalog.LoadForFixedPopulation(File.ReadAllBytes(Path.Combine(args[2],"gs108-kind0-empty-mappings.v3.json")),evidence,Sha(evidence));
var config=JsonSerializer.Deserialize<SourceFixedInitializationConfiguration>(File.ReadAllBytes(Path.Combine(args[2],"gs108-kind0-positive-initialization.v1.json")),new JsonSerializerOptions{PropertyNameCaseInsensitive=true})!;
var policy=new NewFixedNoncombatPolicy(config.Profile,config.InternalLevel,config.InternalHp,config.AcceptedSourceKinds,config.Reason);
Check(policy.InternalHp==0&&policy.InternalLevel==0&&policy.UsesSourceScalars&&!policy.UsesSourceDefaults,"unresolved_markers");
var table=files.Single(f=>f.VirtualPath=="\\settings\\npcs.txt");
var rectangle=new SourceNativeRegionRect(catalog.RegionRect.Left,catalog.RegionRect.Top,catalog.RegionRect.Right,catalog.RegionRect.Bottom);
// Published explicit NEW arrival-pair affine. Offline map9 candidate, not Host activation.
var projection=NewSourceSpawnDisplayProjection.ExplicitAffine("NEW-gs108-map9-portal119-selected-arrival-display-v1",108,9,new(44672,102464),16.059999465942383,10.289999961853027,.32,-.16);
byte[] navBytes=File.ReadAllBytes(args[3]);string nav=Sha(navBytes);
Check(nav=="ad89a2aecd60c3f48de0c43c233cdba54d5192210b003da5f468a97b30fdff9d","navigation_pin");
var navigation=MetricNavigation.LoadSnapshot(navBytes,true,MobileMapDefinition.ResolveOfflineCandidate(9));
bool Contains(NewSourceDisplayPoint p)=>navigation.Contains(new(p.X,p.Z));
using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(1,2);
using var registry=pool.CreateRegistry(navigation,2);
var admissions=new List<SourceFixedAdmission>();var rows=new List<object>();
foreach(var region in catalog.Regions)foreach(var record in region.FixedNpcs){
 var row=record.Template.UniqueRow!;var template=SourceFixedTemplate.Create(map,table,row.PhysicalLine,row.RawRowSha256,row.NativeLookupHash,row.Cells,visuals);
 var regionProof=files.Single(f=>f.VirtualPath==region.VirtualPath);
 var plan=SourceTypedFixedPlan.Read(template,regionProof,Read(region.VirtualPath),record.Index,region.X,region.Y,rectangle);
 Check(template.Visual is null&&template.PresentationFallbackPolicy is not null,"unknown_model_null");
 Reject(()=>policy.RequireResolvedFor(template),"unresolved_cannot_allocate");
 var admitted=SourceFixedAdmission.Require(plan,policy,projection,nav,Contains);admissions.Add(admitted);
 Check(admitted.Policy.ResolvedTemplateIdentitySha256==template.IdentitySha256,"resolved_template_pin");
 Check(admitted.Policy.InternalHp==row.SourceHp&&admitted.Policy.InternalLevel==row.SourceInitialLevel,"source_scalars");
 foreach(string old in new[]{NewFixedNoncombatPolicy.SourceScalarsProfile,NewFixedNoncombatPolicy.SourceDefaultsProfile})Reject(()=>SourceFixedAdmission.Require(plan,new(old,0,0,[0],"test"),projection,nav,Contains),"old_profile_rejects_kind0");
 using var root=SourceFixedRootLease.Create(admitted,(uint)(900+admissions.Count),new object(),registry,Contains);
 var actual=root.InspectEngine();Check(actual.Hp==row.SourceHp&&actual.MaxHp==row.SourceHp&&actual.BaseHp==row.SourceHp&&actual.NativeTemplateInitialLevel==row.SourceInitialLevel&&actual.Kind==0&&actual.HpRecoveryGate==0,"real_factory_readback");
 rows.Add(new{row.TemplateKey,row.PhysicalLine,templateIdentity=template.IdentitySha256,plan.OriginIdentitySha256,hp=actual.Hp,level=actual.NativeTemplateInitialLevel,model=(int?)null,initialization=admitted.Policy.IdentitySha256});
}
Check(admissions.Count==2,"two_actual_records");
Check(admissions.Select(a=>a.Policy.InternalHp).Order().SequenceEqual(new[]{3456,8250}),"exact_hp");
Check(admissions.Select(a=>a.Policy.InternalLevel).Order().SequenceEqual(new[]{10,18}),"exact_level");
Reject(()=>admissions[0].Policy.RequireResolvedFor(admissions[1].Plan.Template),"cross_template_policy");
foreach(int[] kinds in new[]{Array.Empty<int>(),new[]{6},new[]{3},new[]{0,6},new[]{0,0}})Reject(()=>new NewFixedNoncombatPolicy(config.Profile,0,0,kinds,"test"),"kind_domain");
foreach(var (l,h) in new[]{(1,1),(0,1),(1,0),(-1,0),(65536,1),(1,1000001)})Reject(()=>new NewFixedNoncombatPolicy(config.Profile,l,h,[0],"test"),"constructor_not_unresolved");
// Synthetic row-domain probes are deliberately separate from the two original-source factory results.
SourceTypedFixedPlan Synthetic(int? kind,int? level,int? hp){
 var original=admissions[0].Plan;var t=original.Template;var cells=t.Cells.ToArray();
 cells[1]=kind?.ToString(System.Globalization.CultureInfo.InvariantCulture)??"";cells[39]=level?.ToString(System.Globalization.CultureInfo.InvariantCulture)??"";cells[4]=hp?.ToString(System.Globalization.CultureInfo.InvariantCulture)??"";
 string hash=Sha(gbk.GetBytes(string.Join('\t',cells)));
 var e=JsonNode.Parse(evidence)!;e["sourceTemplates"]![0]!["templateRowSha256"]=hash;
 byte[] eb=Encoding.UTF8.GetBytes(e.ToJsonString());var c=JsonNode.Parse(File.ReadAllBytes(Path.Combine(args[2],"gs108-kind0-empty-mappings.v3.json")))!;c["evidenceSha256"]=Sha(eb);
 var v=SourceVisualCatalog.LoadForFixedPopulation(Encoding.UTF8.GetBytes(c.ToJsonString()),eb,Sha(eb));
 var st=SourceFixedTemplate.Create(map,table,t.PhysicalLine,hash,t.LookupHash,cells,v);
 var region=catalog.Regions.Single(r=>r.VirtualPath==original.Region.VirtualPath);
 return SourceTypedFixedPlan.Read(st,original.Region,Read(original.Region.VirtualPath),original.RecordIndex,region.X,region.Y,rectangle);
}
foreach(int? hp in new int?[]{null,-1,0,1000001})Reject(()=>SourceFixedAdmission.Require(Synthetic(0,18,hp),policy,projection,nav,Contains),"source_hp_domain");
foreach(int? level in new int?[]{null,-1,0,65536})Reject(()=>SourceFixedAdmission.Require(Synthetic(0,level,8250),policy,projection,nav,Contains),"source_level_domain");
foreach(int? kind in new int?[]{null,3,4,6})Reject(()=>SourceFixedAdmission.Require(Synthetic(kind,18,8250),policy,projection,nav,Contains),"source_kind_domain");
foreach(int kind in new[]{3,6}){
 var positive=SourceFixedAdmission.Require(Synthetic(kind,18,8250),new(NewFixedNoncombatPolicy.SourceScalarsProfile,0,0,[kind],"legacy regression"),projection,nav,Contains);
 Check(positive.Policy.InternalHp==8250&&positive.Policy.InternalLevel==18,"legacy_positive_unchanged");
 var defaults=SourceFixedAdmission.Require(Synthetic(kind,null,null),new(NewFixedNoncombatPolicy.SourceDefaultsProfile,0,0,[kind],"legacy regression"),projection,nav,Contains);
 Check(defaults.Policy.InternalHp==1&&defaults.Policy.InternalLevel==0&&defaults.Policy.HpSourceRule==SourceFixedWire.HpDefaultRule(null),"legacy_default_unchanged");
}
foreach(var (l,h) in new[]{(1,1),(65535,1000000)}){
 var boundary=SourceFixedAdmission.Require(Synthetic(0,l,h),policy,projection,nav,Contains);
 using var root=SourceFixedRootLease.Create(boundary,999,new object(),registry,Contains);
 Check(root.InspectEngine().Hp==h&&root.InspectEngine().NativeTemplateInitialLevel==l,"synthetic_factory_budget_boundary");
}
var identity=new SourceFixedIdentity(2,SourceFixedWire.PresentationProfile,map.IdentitySha256,new('b',64),visuals.ConfigurationSha256,policy.IdentitySha256,projection.IdentitySha256,nav);
var templates=admissions.Select((a,i)=>{var t=a.Plan.Template;var d=t.PresentationDescriptor!;return new SourceFixedWireTemplate(i,t.IdentitySha256,t.LookupHash,d.DescriptorId,d.PrototypeId,d.ModelId,t.SourceKind,t.SourceLevel,t.SourceHp,new(config.Profile,a.Policy.InternalLevel,a.Policy.InternalHp,0,0),t.VisualBindingKind,null,t.PresentationFallbackPolicy!.IdentitySha256);}).ToArray();
var wire=new SourceFixedPublicContract(identity,templates);SourceFixedWire.ValidatePublicContract(wire);Check(SourceFixedWire.Encode(wire).SequenceEqual(SourceFixedWire.Encode(SourceFixedWire.Decode<SourceFixedPublicContract>(SourceFixedWire.Encode(wire)))),"codec_roundtrip");
void RejectWire(SourceFixedWireTemplate t,string label){Reject(()=>SourceFixedWire.ValidatePublicContract(wire with{Templates=[t,templates[1]]}),label);}
var first=templates[0];
foreach(int? hp in new int?[]{null,-1,0,1000001})RejectWire(first with{SourceHp=hp,Initialization=first.Initialization with{InternalHp=hp??0}},"hp_domain");
foreach(int? level in new int?[]{null,-1,0,65536})RejectWire(first with{SourceLevel=level,Initialization=first.Initialization with{InternalLevel=level??0}},"level_domain");
foreach(int? kind in new int?[]{null,3,4,6})RejectWire(first with{SourceKind=kind},"wire_kind_domain");
RejectWire(first with{Initialization=first.Initialization with{InternalHp=1}},"wire_hp_mismatch");
RejectWire(first with{Initialization=first.Initialization with{HpSourceRule="source-positive-hp"}},"unexpected_provenance");
foreach(var (l,h) in new[]{(1,1),(65535,1000000)}){SourceFixedWire.ValidatePublicContract(wire with{Templates=[first with{SourceLevel=l,SourceHp=h,Initialization=first.Initialization with{InternalLevel=l,InternalHp=h}},templates[1]]});checks++;}
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,rejected,rows,scope="offline real source reader / admission / factory / codec; actual map9 navigation and explicit NEW projection; no Host activation or network",inventory=map.IdentitySha256},new JsonSerializerOptions{WriteIndented=true}));
