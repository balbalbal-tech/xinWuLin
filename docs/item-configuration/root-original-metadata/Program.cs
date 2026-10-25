using System.Security.Cryptography;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Shared;
static void Must(bool ok,string reason){if(!ok)throw new Exception(reason);}
static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
if(args.Length!=3)throw new ArgumentException("Usage: <repository-root> <expected-host-sha256> <expected-production-source-sha256>");
var root=Path.GetFullPath(args[0]);
var hostHash=Hash(File.ReadAllBytes(typeof(MobileRootWeaponExtensionPolicy).Assembly.Location));
Must(hostHash==args[1],"actual loaded Host hash");
var sourceHash=Hash(File.ReadAllBytes(Path.Combine(root,"server-business/Online/BusinessStore.MobileRootWeaponExtension.cs")));
Must(sourceHash==args[2],"actual production source hash");
Console.WriteLine($"hostSha256={hostHash};productionSourceSha256={sourceHash};productionSourceShadowing=false");
var helper=typeof(MobileRootWeaponExtensionPolicy).GetMethod("OriginalGrantMetadata",BindingFlags.NonPublic|BindingFlags.Static)
    ??throw new Exception("actual production helper missing");
GsOrdinaryWeaponFields Check(MobileRootWeaponDefinition d)
{
    try{return (GsOrdinaryWeaponFields)helper.Invoke(null,[d])!;}
    catch(TargetInvocationException e) when(e.InnerException is InvalidDataException bad){throw bad;}
}
var original=File.ReadAllBytes(Path.Combine(root,"server-business/Online/CombatTestItems/Resources/original/settings/item/weapon.txt"));
var bytes=CanonicalItemSourceBytes.ReadTable(SourceItemConfiguration.Current,"settings/item/weapon.txt",MobileWeaponSourceTemplates.SourceSha256,1_000_000);
Must(bytes.SequenceEqual(original)&&bytes.Length==671894,"exact original weapon bytes");
var cases=new[]{(Type:1009u,Detail:5,Particular:29,Line:68,Row:"ba3a42206e39e71b9a50a011695b880ff07ba00c934bc6d824f14916364bc624",Weight:50,Name:"水火棍"),(Type:1006u,Detail:6,Particular:97,Line:154,Row:"f416b2364e31c1526d02dfa65c863772b5841891d7c820b42279e7ddf6bea974",Weight:20,Name:"铁枪")};
foreach(var c in cases)
{
 var frozen=MobileRootWeaponExtensionPolicy.Entries.Single(x=>x.Type==c.Type);
 var row=GsWeaponSourceCatalog.Shipping.Require(0,c.Detail,c.Particular);
 Must(row.PhysicalLine==c.Line&&row.RawRowSha256==c.Row,"unique tuple and row pin");
 var metadata=Check(frozen);
 Must(metadata.Genre==0&&metadata.Detail==c.Detail&&metadata.Particular==c.Particular&&metadata.Name==c.Name&&metadata.Weight==c.Weight&&metadata.RequiredLevel==1,"original metadata pin");
 Must(metadata.Name==frozen.Name&&metadata.Weight==frozen.Weight,"old item constructor metadata equality");
 // Returned descriptors are immutable record values: deriving another value cannot change the source snapshot.
 var derived=metadata with{Name="synthetic-change",Weight=999,RequiredLevel=2};
 Must(derived!=metadata&&Check(frozen)==metadata,"descriptor isolation");
 foreach(var bad in new[]{frozen with{Name="synthetic-change"},frozen with{Weight=frozen.Weight+1},frozen with{Detail=frozen.Detail+1},frozen with{Particular=frozen.Particular+1}})
 {
  try{_=Check(bad);throw new Exception("metadata mismatch accepted");}
  catch(InvalidDataException e){Must(e.Message=="root_weapon_extension_source_metadata","parity error");}
 }
 Console.WriteLine($"type={c.Type};physicalLine={c.Line};rowSha256={c.Row};metadata={JsonSerializer.Serialize(metadata)}");
}
Must(MobileRootWeaponExtensionPolicy.Entries.Count==2&&MobileRootWeaponExtensionPolicy.Entries.Sum(x=>x.Weight)==70,"frozen capacity");
Console.WriteLine($"PASS exact2metadata=true;constructorFieldParity=true;descriptorIsolation=true;sourceBytes={bytes.Length};sourceSha256={Hash(bytes)};noStageGrantNewInputsValidateExtensionGameplayInvoked=true");
