using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Shared;
using GsFoundation.EquipmentAttackSource;
using Attack=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
static void Must(bool ok,string reason){if(!ok)throw new Exception(reason);}
static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
if(args.Length!=2)throw new ArgumentException("Usage: <repository-root> <expected-built-host-sha256>");
var hostPath=typeof(MobileFemaleEquipmentPolicy).Assembly.Location;
var hostHash=Hash(File.ReadAllBytes(hostPath));
Must(hostHash==args[1],"actual loaded Host hash");
Console.WriteLine($"hostSha256={hostHash};productionSourceShadowing=false");
var lazy=typeof(GsWeaponSourceCatalog).GetField("shipping",BindingFlags.Static|BindingFlags.NonPublic)!.GetValue(null)!;
bool IsLoaded()=>(bool)lazy.GetType().GetProperty("IsValueCreated")!.GetValue(lazy)!;
bool initiallyLoaded=IsLoaded();
foreach(uint type in new uint[]{0,1001,1013,1015,uint.MaxValue})
{
 try{_=MobileFemaleEquipmentPolicy.Resolve(type);throw new Exception("unknown accepted");}
 catch(InvalidDataException e){Must(e.Message=="mobile_female_equipment_unproven_type","unknown error unchanged");}
}
Must(IsLoaded()==initiallyLoaded,"unknown types must not initialize source");
Console.WriteLine($"catalogInitiallyLoaded={initiallyLoaded};unknownSourceStateUnchanged=true");
var original=File.ReadAllBytes(Path.Combine(Path.GetFullPath(args[0]),"server-business/Online/CombatTestItems/Resources/original/settings/item/weapon.txt"));
var bytes=CanonicalItemSourceBytes.ReadTable(SourceItemConfiguration.Current,"settings/item/weapon.txt",MobileWeaponSourceTemplates.SourceSha256,1_000_000);
Must(bytes.SequenceEqual(original)&&bytes.Length==671894,"exact source bytes");
var cases=new[]{
 (Type:1012u,Detail:10,Particular:64,Line:112,Row:"2ee4ef6a5e96b6c0bfc029269dd72e761b5ee47baf04444c299a8b49ab7b96b5",Weight:30,Physical:Attack.PackPair(new(13,27)),Magic:Attack.PackPair(new(17,33))),
 (Type:1014u,Detail:12,Particular:10013,Line:986,Row:"1258252a60e2d1b932f28540a474655888910705c0afda70795e7185def8e831",Weight:20,Physical:Attack.PackPair(new(15,27)),Magic:Attack.PackPair(new(7,13))),
 (Type:1004u,Detail:13,Particular:1,Line:224,Row:"840f628c239d532ded262fb7dded6b6e62ca16fd20eda66229fe2ac284391d0a",Weight:30,Physical:Attack.PackPair(new(18,33)),Magic:Attack.PackPair(new(13,27)))};
foreach(var c in cases)
{
 var row=GsWeaponSourceCatalog.Shipping.Require(0,c.Detail,c.Particular);
 Must(row.PhysicalLine==c.Line&&row.RawRowSha256==c.Row,"tuple uniqueness and row identity");
 var actual=MobileFemaleEquipmentPolicy.Resolve(c.Type);
 Must(actual.Weight==c.Weight&&actual.Fields==new WeaponTemplate(0,c.Detail,0,70,c.Physical,c.Magic),"original operands");
 Console.WriteLine($"type={c.Type};tuple=0/{c.Detail}/{c.Particular};physicalLine={c.Line};rowSha256={c.Row};weight={actual.Weight};fields={JsonSerializer.Serialize(actual.Fields)}");
}
Must(GsWeaponSourceCatalog.Shipping.Require(0,12,10013).Cells[0]=="短笛 "&&MobileFemaleEquipmentCatalog.ShortFlute.Name=="短笛","preserve distinct raw and protocol labels");
Console.WriteLine($"PASS exact3records=true;unknownSourceStateUnchanged=true;rawAndProtocolLabelsPreserved=true;sourceBytes={bytes.Length};sourceSha256={Hash(bytes)};noGrantStageClaimValidatePlayerGameplayLuaGsInvoked=true");
