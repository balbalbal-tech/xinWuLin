using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;
static void Must(bool ok,string message){if(!ok)throw new Exception(message);}
static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
if(args.Length!=2)throw new ArgumentException("Usage: <repository-root> <expected-built-host-sha256>");
var hostPath=typeof(MobileImmediateMedicineCatalog).Assembly.Location;
var hostHash=Hash(File.ReadAllBytes(hostPath));
Must(hostHash==args[1],"actual loaded Host hash");
Console.WriteLine($"hostSha256={hostHash};hostPath={hostPath};productionSourceShadowing=false");
var originalPath=Path.Combine(Path.GetFullPath(args[0]),"server-business","Online","MobileMedicine","Resources","usable.txt");
var original=File.ReadAllBytes(originalPath);
var config=SourceItemConfiguration.Current;
var bytes=CanonicalItemSourceBytes.ReadTable(config,"settings/item/usable.txt",MobileMedicineSource.Sha256,1048576);
Must(bytes.SequenceEqual(original)&&bytes.Length==115583&&Hash(bytes)==MobileMedicineSource.Sha256,"whole original bytes");
var direct=MobileImmediateMedicineCatalog.Load(originalPath);
var canonical=MobileImmediateMedicineCatalog.LoadOriginal();
var hp=canonical.Require(1,0,42,ImmediateMedicineEffect.LifePercent);
var mp=canonical.Require(1,0,45,ImmediateMedicineEffect.ManaPercent);
Must(hp==direct.Require(1,0,42,ImmediateMedicineEffect.LifePercent)&&mp==direct.Require(1,0,45,ImmediateMedicineEffect.ManaPercent),"exact 2 record equality");
Must(MobileHpMedicineSource.Definition==MobileHpMedicineSource.Load(originalPath),"shipping HP definition");
Must(MobileMedicineSource.Definition==MobileMedicineSource.Load(originalPath),"shipping MP definition");
var table=config.Document.GetProperty("tables").EnumerateArray().Single(t=>t.GetProperty("sourcePath").GetString()=="settings/item/usable.txt");
Must(table.GetProperty("gitBlob").GetString()==MobileMedicineSource.GitBlob,"blob");
foreach(var (d,line,rowhash,cooldown,effect) in new[]{(hp,120,"e9636b2dce828d3b4e484b3f013e53a4a0971549c74a483e8051fac4eaba457d",3240,199),(mp,123,"2be51748adc0e57c0431a81b4879bfe515505c81c031849afcbcfb79b1370190",1080,198)})
{
 var row=table.GetProperty("rows")[line-1];
 Must(row.GetProperty("physicalLine").GetInt32()==line&&row.GetProperty("rawRowSha256").GetString()==rowhash,"row pin");
 Must(d.Percent==60&&d.MaximumStack==99&&d.Weight==0&&d.Price==1&&d.SourceGrade==7&&d.SourceCooldown==cooldown&&d.SourceEffect==effect,"field pin");
 var serialized=JsonSerializer.Serialize(d);
 Console.WriteLine($"tuple={d.Genre}/{d.Detail}/{d.Particular};physicalLine={line};rowSha256={rowhash};recordSha256={Hash(Encoding.UTF8.GetBytes(serialized))};record={serialized}");
}
Console.WriteLine($"PASS exactBytes={bytes.Length};sha256={Hash(bytes)};records=2;directLoadAndShippingDefinitionsEqual=true;noRestoreGrantReplayOrGameplayInvoked=true");
