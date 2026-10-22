using Jianxia2.BusinessHost;
using GsFoundation.EquipmentAttackSource;
using Source=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
int checks=0;
void Check(bool v,string label){checks++;if(!v)throw new Exception(label);}
void Reject(Action a,string label){try{a();}catch(InvalidDataException e)when(e.Message=="mobile_weapon_instance_unproven_type"){checks++;return;}throw new Exception("accepted:"+label);}
if(args.Contains("--config-extension"))
{
    var added=MobileWeaponSourceTemplates.Require(900001,MobileWeaponSourceTemplates.SourceSha256).Ordinary;
    Check(added.Name=="折铁刀" && added.Detail==3 && added.Particular==54 && added.Weight==45 && added.RequiredLevel==16,"new config-only real GS row");
    Check(Source.DecodePair(added.Template.PhysicalPacked)==new AttackPair(30,60),"new config-only construction");
#if HOST_TEMPLATE_CONSUMERS
    var probePolicy=typeof(MobileTumoEquipmentPolicy);
    var probeDefinition=probePolicy.GetMethod("SourceDefinition",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!;
    var probeResult=probeDefinition.Invoke(null,new object[]{900001u,123u,1,"probe-only"})!;
    Check((string)probeResult.GetType().GetProperty("Name")!.GetValue(probeResult)! =="折铁刀","actual production Definition consumes config-only mapping");
    try{probePolicy.GetMethod("Definition",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!.Invoke(null,new object[]{123u,999});throw new Exception("expanded grant domain");}
    catch(System.Reflection.TargetInvocationException e)when(e.InnerException is InvalidDataException){checks++;}
#endif
    Console.WriteLine($"Config-only new source mapping checks: {checks}");return;
}
// Frozen pre-refactor formal256 construction inputs, independently handwritten regression oracle.
var expected=new (uint Type,int? Ordinal,int Detail,int Particular,int Durability,int Pmin,int Pmax,int Mmin,int Mmax)[]{
(1006,0,6,97,70,10,30,0,0),(1008,1,4,108,50,10,24,0,0),(1009,2,5,29,70,18,36,0,0),
(1011,3,9,75,70,14,28,0,0),(1002,4,7,1,70,13,27,22,44),(1005,5,0,3,70,20,40,17,33),
(1007,6,1,42,70,16,32,0,0),(1013,7,11,1,70,13,27,17,33),(1015,8,14,10016,50,60,120,0,0),
(1001,null,3,53,70,20,40,0,0),(1010,null,8,86,70,13,27,22,44)};
try{MobileWeaponSourceTemplates.Require(1001,new string('0',64));throw new Exception("accepted wrong source contract");}
catch(InvalidDataException e)when(e.Message=="mobile_weapon_source_catalog_mismatch"){checks++;}
bool probe=args.Contains("--source-probe");
bool weightProbe=args.Contains("--weight-probe");
foreach(var (id,w) in new (uint,int)[]{(1001,30),(1005,35),(1010,30)})Check(MobileWeaponSourceTemplates.Require(id,MobileWeaponSourceTemplates.SourceSha256).Weight==(weightProbe&&id==1001?31:w),"original GS weight");
foreach(var e in expected){
var d=MobileWeaponSourceTemplates.Require(e.Type,MobileWeaponSourceTemplates.SourceSha256);
var pmin=probe&&e.Type==1001?21:e.Pmin;
var old=new WeaponTemplate(0,e.Detail,0,e.Durability,Source.PackPair(new(pmin,e.Pmax)),Source.PackPair(new(e.Mmin,e.Mmax)));
Check(d.Type==e.Type&&d.Genre==0&&d.Detail==e.Detail&&d.Particular==e.Particular&&d.PreviewOrdinal==e.Ordinal,"identity");
Check(d.Fields==old,"exact template including interval endpoints");Check(d.SourceLine>2,"source row evidence");
if(e.Ordinal.HasValue)Check(MobileWeaponSourceTemplates.RequirePreview(e.Type,MobileWeaponSourceTemplates.SourceSha256)==d,"preview retained");else Reject(()=>MobileWeaponSourceTemplates.RequirePreview(e.Type,MobileWeaponSourceTemplates.SourceSha256),"ordinary not admitted to preview");
#if HOST_TEMPLATE_CONSUMERS
if(e.Ordinal.HasValue){var actual=MobileWeaponInstancePolicy.Resolve(e.Type);Check(actual.Ordinal==e.Ordinal&&actual.Genre==0&&actual.Detail==e.Detail&&actual.Particular==e.Particular&&actual.Fields==old,"actual preview consumer");}
else Reject(()=>MobileWeaponInstancePolicy.Resolve(e.Type),"actual preview boundary");
#endif
foreach(uint seed in new uint[]{0,1,123456789,uint.MaxValue})foreach(uint time in new uint[]{0,Source.QualityTimeBoundary-1,Source.QualityTimeBoundary,Source.QualityTimeBoundary+1,uint.MaxValue})
Check(Source.RebuildOrdinaryWeapon(d.Fields,seed,time)==Source.RebuildOrdinaryWeapon(old,seed,time),"quality/RNG endpoint equivalence");
}
Reject(()=>MobileWeaponSourceTemplates.Require(0,MobileWeaponSourceTemplates.SourceSha256),"unknown zero");Reject(()=>MobileWeaponSourceTemplates.Require(999999,MobileWeaponSourceTemplates.SourceSha256),"unknown type");
Check(MobileWeaponSourceTemplates.Require(1015,MobileWeaponSourceTemplates.SourceSha256).Fields.MaximumDurability==50,"GS dagger durability not Unity70");
#if HOST_TEMPLATE_CONSUMERS
var definition=typeof(MobileTumoEquipmentPolicy).GetMethod("Definition",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!;
foreach(var (index,type,weight) in new (int,uint,int)[]{(1,1001,30),(2,1005,35),(3,1010,30)}){
var d=definition.Invoke(null,new object[]{1u,index})!;
Check((int)d.GetType().GetProperty("Weight")!.GetValue(d)! == weight,"actual ordinary definition weight");
Check((uint)d.GetType().GetProperty("Type")!.GetValue(d)! == type,"actual ordinary identity unchanged");
Check((int)d.GetType().GetProperty("Index")!.GetValue(d)! == index,"actual ordinary instance index unchanged");
}
Check(MobileTumoEquipmentPolicy.Template==MobileWeaponSourceTemplates.Require(1001,MobileWeaponSourceTemplates.SourceSha256).Fields,"ordinary blade consumer");
Check(MobileTumoEquipmentPolicy.StaffTemplate==MobileWeaponSourceTemplates.Require(1010,MobileWeaponSourceTemplates.SourceSha256).Fields,"ordinary staff consumer");
Check(MobileTumoEquipmentPolicy.GloveTemplate==MobileWeaponSourceTemplates.Require(1005,MobileWeaponSourceTemplates.SourceSha256).Fields,"ordinary glove consumer");
foreach(var d in MobileRootWeaponExtensionPolicy.Entries)Check(d.Template==MobileWeaponSourceTemplates.Require(d.Type,MobileWeaponSourceTemplates.SourceSha256).Fields,"extension historical contract remains");
#endif
Console.WriteLine($"PASS source template configuration: {checks} checks; sourceProbe={probe}");

// Actual production loader and ordinary projection, not a second test implementation.
var full=GsWeaponSourceCatalog.Shipping;
Check(full.Headers.Count==30 && full.Rows.Count==2772,"complete GS row/column retention");
var raw=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,GsWeaponSourceCatalog.ResourcePath));
var gbk=System.Text.Encoding.GetEncoding(936);var lines=gbk.GetString(raw).Split("\r\n");
foreach(var row in full.Rows)Check(row.Cells.SequenceEqual(lines[row.PhysicalLine-1].Split('\t')),"all original cells exact");
var byteRows=new List<byte[]>();int from=0;for(int at=0;at<raw.Length;at++)if(raw[at]==10){byteRows.Add(raw.AsSpan(from,at-from-1).ToArray());from=at+1;}if(from<raw.Length)byteRows.Add(raw.AsSpan(from).ToArray());
foreach(var row in full.Rows)Check(row.RawRowSha256==Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(byteRows[row.PhysicalLine-1])).ToLowerInvariant(),"raw byte row hash");
var modified=(string[])lines.Clone();var cells=modified[97].Split('\t');cells[0]="配置验证戒刀";cells[4]="31";cells[14]="2";cells[9]="21;40";modified[97]=string.Join('\t',cells);
var changed=GsWeaponSourceCatalog.Parse(gbk.GetBytes(string.Join("\r\n",modified))).Require(0,3,53).Ordinary();
Check(changed.Name=="配置验证戒刀"&&changed.Weight==31&&changed.RequiredLevel==2,"real ordinary source projection changes name weight requirement");
Check(Source.DecodePair(changed.Template.PhysicalPacked).Minimum==21,"real construction physical source change");
void SourceReject(Action action,string label){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception("accepted:"+label);}
SourceReject(()=>full.Require(0,99,999),"unknown GS tuple");
SourceReject(()=>GsWeaponSourceCatalog.Parse(gbk.GetBytes(string.Join("\r\n",lines)+lines[97]+"\r\n")).Require(0,3,53),"duplicate tuple");
SourceReject(()=>GsWeaponSourceCatalog.Parse(raw.Where(b=>b!=13).ToArray()),"LF-only");
SourceReject(()=>GsWeaponSourceCatalog.Load(Path.Combine(AppContext.BaseDirectory,GsWeaponSourceCatalog.ResourcePath),new string('0',64)),"wrong raw SHA");
foreach(int col in new[]{13,23}){var unsupported=(string[])modified.Clone();var c=unsupported[97].Split('\t');c[col]="1";unsupported[97]=string.Join('\t',c);SourceReject(()=>GsWeaponSourceCatalog.Parse(gbk.GetBytes(string.Join("\r\n",unsupported))).Require(0,3,53).Ordinary(),"unsupported mechanism");}
Console.WriteLine($"Full GS ordinary source checks: {checks}");
Check(GsWeaponSourceCatalog.Parse(raw.AsSpan(0,raw.Length-2).ToArray()).Rows.Count==2772,"optional last CRLF");
SourceReject(()=>GsWeaponSourceCatalog.Parse(raw.Concat(new byte[]{13,10}).ToArray()),"empty row");
var invalidGbk=(byte[])raw.Clone();invalidGbk[^3]=0x81;
SourceReject(()=>GsWeaponSourceCatalog.Parse(invalidGbk),"trailing invalid GBK");
var wrongHeader=(byte[])raw.Clone();wrongHeader[0]=65;
SourceReject(()=>GsWeaponSourceCatalog.Parse(wrongHeader),"header changed");
try{((IList<string>)full.Rows[96].Cells)[0]="mutate";throw new Exception("mutable row");}catch(NotSupportedException){checks++;}
Console.WriteLine($"FINAL full-source checks: {checks}");
