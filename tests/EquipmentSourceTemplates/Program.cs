using Jianxia2.BusinessHost;
using GsFoundation.EquipmentAttackSource;
using Source=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
int checks=0;
void Check(bool v,string label){checks++;if(!v)throw new Exception(label);}
void Reject(Action a,string label){try{a();}catch(InvalidDataException e)when(e.Message=="mobile_weapon_instance_unproven_type"){checks++;return;}throw new Exception("accepted:"+label);}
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
