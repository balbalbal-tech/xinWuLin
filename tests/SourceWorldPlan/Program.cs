using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.BusinessHost;

if(args.Length!=6)throw new ArgumentException("Usage: SourceWorldPlan raw-directory maps_s.pak foundation-source source-diagnostic-pins output-json variant-output-directory");
int checks=0;var negative=new List<string>();
void Check(bool okay,string label){checks++;if(!okay)throw new Exception(label);}
void Reject(Action action,string contains)
{checks++;try{action();}catch(Exception ex)when(ex is ArgumentException or FormatException or InvalidDataException or OverflowException){if(!ex.Message.Contains(contains,StringComparison.Ordinal))throw new Exception("wrong rejection: "+contains+" actual "+ex.Message,ex);negative.Add(contains);return;}throw new Exception("expected rejection: "+contains);}
string TestSha(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
byte[] Raw(string name,bool compressed=false){var bytes=File.ReadAllBytes(Path.Combine(args[0],name));if(!compressed)return bytes;using var gz=new GZipStream(new MemoryStream(bytes),CompressionMode.Decompress);using var output=new MemoryStream();gz.CopyTo(output);return output.ToArray();}
const string listPath="\\maps\\map_list.ini",tablePath="\\settings\\npcs.txt",oldPath="\\settings\\npc\\npc_replace_name_old.txt",newPath="\\settings\\npc\\npc_replace_name_new.txt",west="\\maps\\江南区\\泉州府西";
var loose=new Dictionary<string,byte[]>{{listPath,Raw("maps__map_list.ini")},{tablePath,Raw("npcs.original.txt.gz",true)},{oldPath,Raw("settings__npc__npc_replace_name_old.txt")},{newPath,Raw("settings__npc__npc_replace_name_old.txt")}};
var pak=Recovered_KapkArchive.Open(args[1]);
var archiveProof=SourceSpawnFileDigest.Capture("data/maps_s.pak",File.ReadAllBytes(args[1]),"97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585");
using var pinsDoc=JsonDocument.Parse(File.ReadAllBytes(args[3]));
var pins=pinsDoc.RootElement.GetProperty("sourceFiles").EnumerateArray().Where(x=>x.GetProperty("VirtualPath").GetString()!="data/maps_s.pak")
    .ToDictionary(x=>x.GetProperty("VirtualPath").GetString()!,x=>x.GetProperty("Sha256").GetString()!);
(New_GsSpawnCatalog Catalog,SourceSpawnMapIdentity Map) Load(Dictionary<string,byte[]>? overrides=null,bool pinOriginal=true,int mapId=105)
{
    var data=new Dictionary<string,byte[]>(loose);if(overrides is not null)foreach(var kv in overrides)data[kv.Key]=kv.Value;
    var source=new Recovered_GsFileSource([new Recovered_PakMount(3,"test/pinned-gs/maps_s.pak",pak)],data.Select(kv=>new Recovered_LooseMemoryFile(gbk.GetBytes(kv.Key),kv.Value,"test/"+TestSha(kv.Value))));
    var usePins=new Dictionary<string,string>(pins);if(overrides is not null&&!pinOriginal)foreach(var kv in overrides)usePins[kv.Key]=TestSha(kv.Value);
    var catalog=New_GsSpawnCatalogReader.Read(source,mapId,New_GsSpawnCatalogReader.EvidenceRevision,usePins);
    var files=catalog.Sources.Select(s=>{if(!source.TryRead(gbk.GetBytes(s.VirtualPath),out var read))throw new Exception("source disappeared");return SourceSpawnFileDigest.Capture(s.VirtualPath,read!.Bytes,s.ContentSha256);}).Append(archiveProof).ToArray();
    return(catalog,new(catalog.RevisionLabel,catalog.MapId,catalog.MapStem,files));
}
var configBytes=File.ReadAllBytes(Path.Combine(args[2],"config/source-monster-visual-adapter-v1.json"));
var evidenceBytes=File.ReadAllBytes(Path.Combine(args[2],"config/source-monster-visual-evidence-v1.json"));
var visuals=SourceVisualCatalog.Load(configBytes,evidenceBytes);
var navBytes=File.ReadAllBytes(Path.Combine(args[2],"server-business/Online/CombatTestMap/Resources/quanzhou-west-navigation.json.gz"));
Check(TestSha(navBytes)=="554b8fee65899f0d2719b07ccbf88c0ef31923591c63219510ca8590ba57bb47","navigation independently pinned");
using var navInput=new GZipStream(new MemoryStream(navBytes),CompressionMode.Decompress);using var navDoc=JsonDocument.Parse(navInput);
var nav=navDoc.RootElement.GetProperty("navigation");var vertices=nav.GetProperty("vertices").EnumerateArray().Select(x=>x.GetDouble()).ToArray();
var polygons=nav.GetProperty("polygons").EnumerateArray().Select(x=>x.GetProperty("vertices").EnumerateArray().Select(i=>i.GetInt32()).ToArray()).ToArray();
bool Contains(NewSourceDisplayPoint point)
{
    foreach(var indices in polygons){bool positive=false,negative=false;for(int i=0;i<indices.Length;i++)
        {int a=indices[i]*2,b=indices[(i+1)%indices.Length]*2;double dx=vertices[b]-vertices[a],dz=vertices[b+1]-vertices[a+1];double cross=dx*(point.Z-vertices[a+1])-dz*(point.X-vertices[a]);double epsilon=.0001*Math.Sqrt(dx*dx+dz*dz);positive|=cross>epsilon;negative|=cross< -epsilon;if(positive&&negative)break;}if(!(positive&&negative))return true;}return false;
}
var display=new SourceWorldDisplayAdmission(NewSourceSpawnDisplayProjection.CreateFiniteMap8Diagnostic(),TestSha(navBytes),Contains);
var options=new SourceWorldPlannerOptions(400,20,200,4,2,512L*1024*1024);
var loaded=Load();
SourceWorldPlan Build((New_GsSpawnCatalog Catalog,SourceSpawnMapIdentity Map) input,SourceWorldPlannerOptions? opts=null,SourceVisualCatalog? vc=null,ISourceWorldPlacementPolicy? pp=null,SourceWorldDisplayAdmission? dd=null)
    =>SourceWorldPlanner.Compile(input.Catalog,input.Map,vc??visuals,opts??options,pp??new SourceAnchorCyclePreviewV1(input.Map.IdentitySha256,400),dd??display);
var plan=Build(loaded);
Check(plan.Attempts.Count==351&&plan.Anchors.Count==138&&plan.FixedRecords.Count==10,"complete actual GS105 351/138/10 inventory");
Check(plan.Sorts.Select(x=>x.RequestedAttempts).SequenceEqual(new[]{85,100,1,85,80}),"INI Numbers, not arbitrary population24");
Check(plan.Sorts.Select(x=>x.Template.NativeTemplateInitialLevel).SequenceEqual(new ushort[]{2,5,10,9,14}),"native level col40, not INI operands");
Check(plan.Sorts.Select(x=>x.Template.InitialHp).SequenceEqual(new[]{50,104,2415,144,385}),"source HP, all five generic");
Check(plan.Sorts.All(x=>x.Template.SourceKind==0&&x.Template.HpRecoveryGate==1&&x.Template.HpRecoveryGateBinding.UsedSourceDefault),"kind and source default recovery gate");
Check(plan.Templates.Count==6&&plan.Templates.All(x=>x.RawFields.Count==54),"all six distinct rows retain every column");
Check(plan.Regions.Count==255&&plan.Map.IdentitySha256==pinsDoc.RootElement.GetProperty("IdentitySha256").GetString(),"whole-map source/region/PAK pins unchanged");
Check(plan.FixedRecords.All(x=>x.Template.SourceKind==3&&x.Template.SourceTemplateKey=="藏红花"&&x.Template.InitialHp==5&&x.Template.NativeTemplateInitialLevel==1&&x.Template.SourceRespawnFrames==720&&x.UnsupportedReasons.Contains("missing_visual_binding")&&x.UnsupportedReasons.Contains("unsupported_stationary_source_kind")),"all ten herbs explicitly unsupported, never rewritten");
Check(plan.FixedRecords.Select(x=>x.IdentitySha256).Distinct().Count()==10&&plan.FixedRecords.Select(x=>(x.SourceRegionX,x.SourceRegionY)).Distinct().Count()==9,"ten identities over nine original regions");
Check(!plan.Activatable&&!loaded.Catalog.Activatable&&!visuals.OrdinaryWorldActivation&&plan.Templates.All(x=>!x.Activatable),"all old/new catalogs remain non-activatable");
Check(plan.Templates.All(x=>!x.Capabilities.BasicDamage&&!x.Capabilities.SkillDamage&&!x.Capabilities.AI&&!x.Capabilities.Drops&&!x.Capabilities.Respawn),"no gameplay capabilities inferred from visibility");
Check(plan.Sorts.All(x=>x.Template.Capabilities.StationaryDisplayPlan&&x.Template.VisualBinding is not null),"five generic stationary display plans");
Check(plan.Templates.All(x=>x.RawFields.Any(f=>f.Knowledge==SourceFieldKnowledge.Unknown)&&x.RawFields.Any(f=>f.Knowledge==SourceFieldKnowledge.ObservedRaw)&&x.NewPolicyFields.All(f=>f.Knowledge==SourceFieldKnowledge.NewPolicy)),"raw/unknown/source/new distinctions retained");
foreach(var attempt in plan.Attempts)
{
    var expected=attempt.Sort.Anchors[attempt.AttemptIndex%attempt.Sort.Anchors.Count];
    Check(ReferenceEquals(attempt.Anchor,expected)&&attempt.RawAnchorPoint==attempt.NewCandidatePoint,"cycle exactly original anchor, no spacing/clamp");
    Check(attempt.OriginalSelectionStatus==SourceOriginalSelectionStatus.NotReplayed&&attempt.OriginalSelectedPoint is null&&!attempt.RuntimeAdmissionPerformed,"not original success or live-root receipt");
    Check(attempt.NativeGrid==SourceNativeGridCoordinates.From(attempt.NewCandidatePoint)&&attempt.SourceLocation.Status==SourceNativeLocationStatus.InRange,"exact source original region/cell");
}
var anchorCoverage=plan.Anchors.Select(display.Assess).ToArray();
Check(anchorCoverage.Count(x=>x.Status==SourceNewDisplayAdmissionStatus.OutsideNewNavigation)==18&&plan.Anchors.Count==138,"18 NEW nav misses retain all original anchors");
Check(plan.Attempts.Count(x=>x.Display.Status==SourceNewDisplayAdmissionStatus.OutsideNewNavigation)>18,"attempt counts not conflated with anchor/live counts");
Check(plan.Attempts.Any(x=>x.Display.Projection.RoundTripStatus==NewSourceRoundTripStatus.Lossy)&&plan.Attempts.All(x=>x.NewCandidatePoint==x.RawAnchorPoint),"lossy display never roundtrips authoritative int32");
Check(plan.Sorts[2].Anchors.Count==4&&plan.Attempts.Count(x=>x.Sort.IniSortIndex==2)==1,"unselected source anchors retained");
Check(plan.Budget.DynamicAttemptCapacity==351&&plan.Budget.FixedRecordCapacity==10&&plan.Budget.RetainedOrdinaryCapacity==4&&plan.Budget.OrdinaryCapacity==365&&plan.Budget.AvatarNpcCapacity==367&&plan.Budget.NpcSlotArrayLength==368,"explicit351+10+4 retained,2 avatars,sentinel budget");
Check(Build(loaded).IdentitySha256==plan.IdentitySha256,"deterministic read-only plan");
// Actual source-INI variant, same table/catalog parser: changes configuration, not species branches.
var ini=pak.Read(gbk.GetBytes(west+".ini"));var iniText=gbk.GetString(ini);
var variantBytes=gbk.GetBytes(iniText.Replace("Number=85","Number=3",StringComparison.Ordinal).Replace("Number=100","Number=5",StringComparison.Ordinal).Replace("Number=80","Number=2",StringComparison.Ordinal));
var variantInput=Load(new(){{west+".ini",variantBytes}},false);var variant=Build(variantInput);
Check(variant.Attempts.Count==14&&variant.Anchors.Count==138&&variant.FixedRecords.Count==10,"actual INI variant3/5/1/3/2 proves no351 hardcode");
Check(variant.SourceInventoryIdentitySha256!=plan.SourceInventoryIdentitySha256&&variant.IdentitySha256!=plan.IdentitySha256,"changed input rekeys manifest and plan");
var changedConfig=JsonNode.Parse(configBytes)!;var mappings=changedConfig["mappings"]!.AsArray();mappings[0]!["client"]=mappings[1]!["client"]!.DeepClone();
var vc=SourceVisualCatalog.Load(Encoding.UTF8.GetBytes(changedConfig.ToJsonString()),evidenceBytes);var visualVariant=Build(loaded,vc:vc);
Check(visualVariant.Sorts[0].Template.VisualBinding!.Client.PrototypeId==plan.Sorts[1].Template.VisualBinding!.Client.PrototypeId&&visualVariant.Sorts[0].Template.InitialHp==50&&visualVariant.Sorts[0].Template.SourceTemplateLookupHash==plan.Sorts[0].Template.SourceTemplateLookupHash,"visual remap leaves source field bindings untouched");
Check(visualVariant.IdentitySha256!=plan.IdentitySha256&&visualVariant.Attempts[0].IdentitySha256==plan.Attempts[0].IdentitySha256,"visual change alters contract not source attempt identity");
Reject(()=>Load(new(){{west+".ini",variantBytes}}),"source_hash_mismatch");
Reject(()=>Build(loaded,options with{MaximumDynamicAttempts=350}),"population_bound");
Reject(()=>Build(loaded,options with{MaximumAnchors=137}),"population_bound");
Reject(()=>Build(loaded,options with{MaximumFixedRecords=9}),"population_bound");
Reject(()=>Build(loaded,options with{PoolAdmissionBudgetBytes=plan.Budget.RequiredAdmissionBytes-1}),"budget");
Reject(()=>Build(loaded,options with{RetainedOrdinaryCount=int.MaxValue}),"overflow");
Reject(()=>Build(loaded,options with{PlayerCount=3}),"playerCapacity");
Reject(()=>Build(loaded,pp:new SourceAnchorCyclePreviewV1(new string('0',64),400)),"foreign_map");
Reject(()=>Build(loaded,pp:new SourceAnchorCyclePreviewV1(loaded.Map.IdentitySha256,99)),"request_bound");
var foreignMap=new SourceSpawnMapIdentity(loaded.Map.RevisionSha1,106,loaded.Map.MapStem,loaded.Map.Files);
Reject(()=>SourceWorldPlanner.Compile(loaded.Catalog,foreignMap,visuals,options,new SourceAnchorCyclePreviewV1(foreignMap.IdentitySha256,400),display),"cross_map");
var missingPin=new SourceSpawnMapIdentity(loaded.Map.RevisionSha1,105,loaded.Map.MapStem,loaded.Map.Files.Where(x=>!x.VirtualPath.EndsWith(".wor",StringComparison.Ordinal)));
Reject(()=>SourceWorldPlanner.Compile(loaded.Catalog,missingPin,visuals,options,new SourceAnchorCyclePreviewV1(missingPin.IdentitySha256,400),display),"source_manifest_pin");
Reject(()=>new SourceWorldPlan(plan.Map,plan.RegionRect,plan.Templates,plan.Sorts,plan.Attempts.Take(350).Append(plan.Attempts[0]),plan.FixedRecords,plan.Regions,plan.Budget,plan.PlacementPolicyId,plan.PlacementPolicyIdentitySha256,plan.DisplayPolicyIdentitySha256),"duplicate_or_foreign_identity");
Reject(()=>new SourceWorldPlan(plan.Map,plan.RegionRect,plan.Templates,plan.Sorts,plan.Attempts,plan.FixedRecords.Take(9).Append(plan.FixedRecords[0]),plan.Regions,plan.Budget,plan.PlacementPolicyId,plan.PlacementPolicyIdentitySha256,plan.DisplayPolicyIdentitySha256),"duplicate_or_foreign_identity");
var fixed0=plan.FixedRecords[0];var movedPoint=new SourceNativePoint(fixed0.Native.X+1,fixed0.Native.Y);
var movedFixed=new SourceWorldFixedPlan(fixed0.Template,fixed0.RegionFile,fixed0.SourceRegionX,fixed0.SourceRegionY,fixed0.RecordIndex,fixed0.RecordOffset,fixed0.RecordSha256,fixed0.DisplayName,movedPoint,SourceNativeSpawnValidation.Locate(movedPoint,plan.RegionRect),fixed0.Raw72,fixed0.Raw74,fixed0.Raw76,fixed0.Script,fixed0.ScriptRawHex);
Reject(()=>new SourceWorldPlan(plan.Map,plan.RegionRect,plan.Templates,plan.Sorts,plan.Attempts,plan.FixedRecords.Take(9).Append(movedFixed),plan.Regions,plan.Budget,plan.PlacementPolicyId,plan.PlacementPolicyIdentitySha256,plan.DisplayPolicyIdentitySha256),"conflicting_fixed_origin");
// Mandatory-field unknowns/narrowing reject before source binding; raw columns remain exact.
var row=loaded.Catalog.DynamicRecords[0].Template.UniqueRow!;var proof=plan.Map.Files.Single(x=>x.VirtualPath==tablePath);
SourceBoundTemplate AlterRow(int column,string value)
{var cells=row.Cells.ToArray();cells[column-1]=value;return SourceBoundTemplate.Create(plan.Map,proof,row.PhysicalLine,TestSha(gbk.GetBytes(string.Join('\t',cells))),row.NativeLookupHash,loaded.Catalog.TemplateHeaders,cells,visuals);}
Reject(()=>AlterRow(40,"65536"),"mandatory_column_range_40");Reject(()=>AlterRow(40,""),"unknown_mandatory_column_40");
Reject(()=>AlterRow(2,"256"),"mandatory_column_range_2");Reject(()=>AlterRow(5,"not-known"),"unknown_mandatory_column_5");
Check(AlterRow(5,"0").InitialHp==1&&AlterRow(5,"0").InitialHpBinding.UsedSourceDefault,"proven nonpositive source HP fallback, not invented zero");
Check(AlterRow(46,int.MinValue.ToString()).HpRecoveryGate==int.MinValue,"gate preserves int32 zero/nonzero domain");
Check(AlterRow(46,"0").HpRecoveryGate==0&&!AlterRow(46,"0").HpRecoveryGateBinding.UsedSourceDefault,"explicit0 is not empty/default1");
Check(!AlterRow(40,"3").Capabilities.Display&&AlterRow(40,"3").UnsupportedReasons.Contains("missing_visual_binding"),"changed row without exact visual binding unsupported, never fallback");
// Genuine DAT configuration variants exercise parser joins, no-anchor, source bounds and generic record count.
var originalDat=pak.Read(gbk.GetBytes(west+"Npc_S.dat"));
var firstRecord=loaded.Catalog.DynamicRecords[0];int pointStart=firstRecord.CandidateAnchors[0].FileOffset;
var noAnchors=originalDat.Take(pointStart).Concat(originalDat.Skip(pointStart+firstRecord.CandidateAnchors.Count*8)).ToArray();
BinaryPrimitives.WriteInt16LittleEndian(noAnchors.AsSpan(firstRecord.FileOffset+68),0);
Reject(()=>Build(Load(new(){{west+"Npc_S.dat",noAnchors}},false)),"attempts_without_anchors");
var outside=(byte[])originalDat.Clone();BinaryPrimitives.WriteInt32LittleEndian(outside.AsSpan(pointStart),int.MaxValue);
Reject(()=>Build(Load(new(){{west+"Npc_S.dat",outside}},false)),"anchor_outside_source_map");
var noJoin=gbk.GetBytes(iniText.Replace("Name=野兔","Name=未映射",StringComparison.Ordinal));
Reject(()=>Build(Load(new(){{west+".ini",noJoin}},false)),"unjoined_dat_record");
// Zero source attempt is still a sort with all anchors retained; never forces a replacement root.
var zeroIni=gbk.GetBytes(iniText.Replace("Number=85","Number=0",StringComparison.Ordinal));
var zeroPlan=Build(Load(new(){{west+".ini",zeroIni}},false));
Check(zeroPlan.Attempts.Count==181&&zeroPlan.Anchors.Count==138&&zeroPlan.Sorts[0].Anchors.Count==29,"zero-attempt source sorts keep anchor inventory");
var manyIni=gbk.GetBytes(iniText.Replace("Number=85","Number=1000000",StringComparison.Ordinal));
Reject(()=>Build(Load(new(){{west+".ini",manyIni}},false)),"population_bound");
// Contradictory candidate source/policy references and duplicated raw origins fail before any plan can be consumed.
var s0=plan.Sorts[0];var a0=plan.Attempts[0];var a1=plan.Attempts[1];
Reject(()=>new SourceWorldSortPlan(s0.IniSortIndex,s0.IniNameLine,s0.DisplayName,s0.LevelOperand1,s0.LevelOperand2,s0.RequestedAttempts,s0.NativeJoinedDatIndex,s0.NativeAnchorNumberOperand,s0.MatchingDatIndices,s0.Template,s0.Raw64,s0.Raw65,s0.Raw66,s0.Script,s0.ScriptRawHex,new[]{s0.Anchors[0],s0.Anchors[0]}),"duplicate_source_origin");
var rawAnchor=s0.Anchors[0];var movedNative=new SourceNativePoint(rawAnchor.Native.X+1,rawAnchor.Native.Y);
var movedAnchor=new SourceNativeSpawnDescriptor(rawAnchor.Map,rawAnchor.SourceTemplateKey,rawAnchor.SourceTemplateLookupHash,rawAnchor.TemplateTable,rawAnchor.TemplatePhysicalLine,rawAnchor.TemplateRowSha256,rawAnchor.SpawnDat,rawAnchor.IniSortIndex,rawAnchor.DatRecordIndex,rawAnchor.DatRecordOffset,rawAnchor.DatRecordSha256,rawAnchor.AnchorIndex,rawAnchor.AnchorFileOffset,movedNative,SourceSpawnPointKind.CandidateAnchor,null,movedNative);
Reject(()=>new SourceWorldSortPlan(s0.IniSortIndex,s0.IniNameLine,s0.DisplayName,s0.LevelOperand1,s0.LevelOperand2,s0.RequestedAttempts,s0.NativeJoinedDatIndex,s0.NativeAnchorNumberOperand,s0.MatchingDatIndices,s0.Template,s0.Raw64,s0.Raw65,s0.Raw66,s0.Script,s0.ScriptRawHex,new[]{rawAnchor,movedAnchor}),"conflicting_source_coordinates");
Reject(()=>new SourceWorldAttempt(s0,0,plan.PlacementPolicyId,plan.PlacementPolicyIdentitySha256,SourceOriginalSelectionStatus.NotReplayed,a0.Anchor,new SourceNativePoint(0,0),a0.Candidate,a0.SourceLocation,a0.Display),"original_selection_evidence");
Reject(()=>new SourceWorldAttempt(s0,0,plan.PlacementPolicyId,plan.PlacementPolicyIdentitySha256,SourceOriginalSelectionStatus.NotReplayed,a0.Anchor,null,a1.Candidate,a1.SourceLocation,a1.Display),"attempt_identity");
Reject(()=>Build(loaded,dd:new SourceWorldDisplayAdmission(NewSourceSpawnDisplayProjection.ExplicitAffine("NEW-wrong-map",105,25,new(0,0),0,0,1,1),TestSha(navBytes),null)),"visual_display_map_mismatch");
var notEvaluated=Build(loaded,dd:new SourceWorldDisplayAdmission(NewSourceSpawnDisplayProjection.CreateFiniteMap8Diagnostic(),TestSha(navBytes),null));
Check(notEvaluated.Attempts.All(x=>x.Display.Status==SourceNewDisplayAdmissionStatus.NotEvaluated)&&notEvaluated.Attempts.Count==351,"missing navigation observation is unknown, not source failure");
var unsupportedProjection=Build(loaded,dd:new SourceWorldDisplayAdmission(NewSourceSpawnDisplayProjection.Unsupported("NEW-no-projection",105,8),TestSha(navBytes),null));
Check(unsupportedProjection.Attempts.All(x=>x.Display.Status==SourceNewDisplayAdmissionStatus.UnsupportedProjection)&&unsupportedProjection.Anchors.Count==138,"unsupported display projection retains source plan");
foreach(var t in plan.Templates)
{
    Check(t.RawFields.Select(f=>f.RawValue).SequenceEqual(loaded.Catalog.TemplateRows.Single(r=>r.PhysicalLine==t.TemplatePhysicalLine).Cells),"all54 raw cells survive verbatim");
    Check(t.KindBinding.Column==2&&t.InitialHpBinding.Column==5&&t.InitialLevelBinding.Column==40&&t.HpRecoveryGateBinding.Column==46,"field columns are source bindings not display aliases");
    Check(t.GetType().GetProperties().All(p=>p.SetMethod is null),"template properties cannot be reassigned");
}
Check(plan.GetType().GetProperties().All(p=>p.SetMethod is null)&&plan.Attempts.GetType()!=typeof(SourceWorldAttempt[]),"plan uses frozen collection snapshots");
Check(plan.Attempts.All(x=>x.Sort.Template.SourceTemplateLookupHash!=x.Sort.Template.VisualBinding!.Client.PrototypeId),"uint source lookup hashes not Unity prototypeIDs");
var cloneHeaders=loaded.Catalog.TemplateHeaders.ToArray();var cloneCells=row.Cells.ToArray();
var immutable=SourceBoundTemplate.Create(plan.Map,proof,row.PhysicalLine,row.RawRowSha256,row.NativeLookupHash,cloneHeaders,cloneCells,visuals);
cloneCells[4]="9999";cloneHeaders[4]="changed";
Check(immutable.InitialHp==50&&immutable.RawFields[4].RawValue=="50"&&immutable.RawFields[4].Header!="changed","caller arrays cannot mutate bound source row");
var summary=new{status="PASS",checks,sourceWorldActivated=false,plan.IdentitySha256,plan.SourceInventoryIdentitySha256,
    dynamicAttempts=plan.Attempts.Count,anchors=plan.Anchors.Count,fixedRecords=plan.FixedRecords.Count,unsupportedFixed=plan.FixedRecords.Count(x=>x.UnsupportedReasons.Count!=0),
    anchorsOutsideNewNavigation=anchorCoverage.Count(x=>x.Status==SourceNewDisplayAdmissionStatus.OutsideNewNavigation),attemptsOutsideNewNavigation=plan.Attempts.Count(x=>x.Display.Status==SourceNewDisplayAdmissionStatus.OutsideNewNavigation),
    plan.Budget,sorts=plan.Sorts.Select(s=>new{s.IniSortIndex,s.DisplayName,s.RequestedAttempts,anchors=s.Anchors.Count,s.Template.SourceTemplateKey,s.Template.SourceTemplateLookupHash,s.Template.NativeTemplateInitialLevel,s.Template.InitialHp,s.Template.SourceKind,s.Template.HpRecoveryGate,s.Template.SourceRespawnFrames,prototype=s.Template.VisualBinding?.Client.PrototypeId,model=s.Template.VisualBinding?.Client.ModelId}),negative};
Directory.CreateDirectory(args[5]);File.WriteAllBytes(Path.Combine(args[5],"variant-source.ini"),variantBytes);File.WriteAllText(Path.Combine(args[5],"variant-visual.json"),changedConfig.ToJsonString());
var ledger=new {
    plan.IdentitySha256,plan.SourceInventoryIdentitySha256,plan.PlacementPolicyId,plan.PlacementPolicyIdentitySha256,plan.DisplayPolicyIdentitySha256,plan.Budget,
    source=plan.Map,templates=plan.Templates,
    sorts=plan.Sorts.Select(s=>new {s.IniSortIndex,s.IniNameLine,s.DisplayName,s.LevelOperand1,s.LevelOperand2,s.RequestedAttempts,s.NativeJoinedDatIndex,s.NativeAnchorNumberOperand,s.MatchingDatIndices,template=s.Template.IdentitySha256,s.Raw64,s.Raw65,s.Raw66,s.Script,s.ScriptRawHex,s.ScriptKnowledge,
        anchors=s.Anchors.Select(a=>new{a.IdentitySha256,a.OriginIdentitySha256,a.DatRecordIndex,a.DatRecordOffset,a.DatRecordSha256,a.AnchorIndex,a.AnchorFileOffset,a.Native,a.Grid})}),
    attempts=plan.Attempts.Select(a=>new {a.IdentitySha256,a.Sort.IniSortIndex,a.AttemptIndex,template=a.Sort.Template.IdentitySha256,anchor=a.Anchor.IdentitySha256,a.RawAnchorPoint,a.OriginalSelectionStatus,a.OriginalSelectedPoint,a.NewCandidatePoint,a.NativeGrid,a.SourceLocation,
        newDisplayStatus=a.Display.Status,display=a.Display.Projection.Display,roundtrip=a.Display.Projection.RoundTripStatus,a.RuntimeAdmissionPerformed}),
    fixedRecords=plan.FixedRecords.Select(f=>new{f.IdentitySha256,f.OriginIdentitySha256,template=f.Template.IdentitySha256,region=f.RegionFile.VirtualPath,f.SourceRegionX,f.SourceRegionY,f.RecordIndex,f.RecordOffset,f.RecordSha256,f.DisplayName,f.Native,f.SourceLocation,f.Raw72,f.Raw74,f.Raw76,f.Script,f.ScriptRawHex,f.ScriptKnowledge,f.UnsupportedReasons,f.RuntimeAdmissionPerformed}),
    regions=plan.Regions,worldActivated=false,nativeRootsAllocated=0};
File.WriteAllText(Path.Combine(args[5],"source-plan-ledger.json"),JsonSerializer.Serialize(ledger,new JsonSerializerOptions{WriteIndented=true}));
File.WriteAllText(args[4],JsonSerializer.Serialize(summary,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"FINALPASS {checks} pure-source-world planning checks; {plan.Attempts.Count} attempts, {plan.Anchors.Count} anchors, {plan.FixedRecords.Count} unsupported fixed records; no roots/world activation");
