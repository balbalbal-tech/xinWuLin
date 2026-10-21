using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost;
int checks=0;
void Check(bool value,string name){checks++;if(!value)throw new Exception(name);}
void Reject(Action action,string name){checks++;try{action();}catch(InvalidDataException){return;}catch(InvalidOperationException){return;}throw new Exception("accepted:"+name);}
string path=args.Single();byte[] original=File.ReadAllBytes(path);
Check(Convert.ToHexString(SHA256.HashData(original)).ToLowerInvariant()==MobileMedicineSource.Sha256,"pinned-source");
// Only this standalone test's private output directory receives the verified resource.
string runtimeSource=Path.Combine(AppContext.BaseDirectory,"MobileMedicine","Resources","usable.txt");
Directory.CreateDirectory(Path.GetDirectoryName(runtimeSource)!);File.WriteAllBytes(runtimeSource,original);
var source=MobileImmediateMedicineCatalog.Load(path);var hp=source.Require(1,0,42,ImmediateMedicineEffect.LifePercent);var mp=source.Require(1,0,45,ImmediateMedicineEffect.ManaPercent);
Check(hp.Name=="续命丹"&&hp.Percent==60&&hp.MaximumStack==99&&hp.SourceCooldown==3240&&hp.SourceEffect==199,"hp-source");
Check(mp.Name=="无常散"&&mp.Percent==60&&mp.MaximumStack==99&&mp.SourceCooldown==1080&&mp.SourceEffect==198,"mp-source");
Check(MobileHpMedicineSource.Load(path)==new MobileHpMedicineDefinition(1,0,42,"续命丹",0,1,99,7,3240,199,60,MobileMedicineSource.Sha256),"hp-definition");
Check(MobileMedicineSource.Load(path)==new MobileMedicineDefinition(1,0,45,"无常散",0,1,99,7,1080,198,60,MobileMedicineSource.Sha256),"mp-definition");
for(int b=1;b<105;b++)Check(hp.Restore(b,105)==Math.Min(105,b+63),"root-hp");
for(int b=0;b<110;b++)Check(mp.Restore(b,110)==Math.Min(110,b+66),"root-mp");
for(int b=1;b<100;b++)Check(MobileHpMedicineSource.RestoreLife(b,100)==hp.Restore(b,100),"old-hp");
for(int b=0;b<100;b++)Check(MobileMedicineSource.RestoreMana(b,100)==mp.Restore(b,100),"old-mp");
Reject(()=>hp.Restore(0,105),"no-revival");Reject(()=>hp.Restore(105,105),"hp-full");Reject(()=>mp.Restore(110,110),"mp-full");
Reject(()=>hp.Restore(1,10001),"high-max");Reject(()=>mp.Restore(-1,110),"negative-mp");
Reject(()=>source.Require(1,0,42,ImmediateMedicineEffect.ManaPercent),"wrong-effect");Reject(()=>source.Require(1,0,999999,ImmediateMedicineEffect.ManaPercent),"unknown-tuple");
Reject(()=>source.Require(1,0,45,(ImmediateMedicineEffect)99),"unknown-handler");Reject(()=>MobileImmediateMedicineCatalog.ParseVerified(original,new string('0',64)),"bad-hash");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936);
string[] Row(int id)=>gbk.GetString(original).Split('\n').Single(x=>x.Split('\t') is var c&&c.Length>3&&c[1]=="1"&&c[2]=="0"&&c[3]==id.ToString()).TrimEnd('\r').Split('\t');
var row=Row(45);
MobileImmediateMedicineCatalog Fixture(params string[][] rows){var bytes=gbk.GetBytes(string.Join("\n",rows.Select(r=>string.Join("\t",r))));return MobileImmediateMedicineCatalog.ParseVerified(bytes,Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());}
var reordered=Fixture(row,Row(42));Check(reordered.Require(1,0,42,ImmediateMedicineEffect.LifePercent).Name=="续命丹"&&reordered.Require(1,0,45,ImmediateMedicineEffect.ManaPercent).Name=="无常散","reordered-rows");
byte[] badGbk=[0x81];bool rejected=false;try{MobileImmediateMedicineCatalog.ParseVerified(badGbk,Convert.ToHexString(SHA256.HashData(badGbk)).ToLowerInvariant());}catch(DecoderFallbackException){rejected=true;}Check(rejected,"strict-gbk");
var changed=(string[])row.Clone();changed[0]="配置测试药";changed[3]="999";changed[8]=changed[12]="35";changed[6]="20";
var generic=Fixture(changed).Require(1,0,999,ImmediateMedicineEffect.ManaPercent);
Check(generic.Percent==35&&generic.MaximumStack==20&&generic.Name=="配置测试药"&&generic.Restore(10,110)==48,"new-tuple-same-handler");Check(generic.Restore(100,110)==110,"clamp");
Reject(()=>Fixture(row,row).Require(1,0,45,ImmediateMedicineEffect.ManaPercent),"duplicate");
foreach(var m in new (int C,string V)[]{(7,"unknown_effect"),(11,"imme_life_percent_add"),(8,"101"),(8,"0"),(8,"-1"),(8," 60"),(23,"unsafe.lua"),(15,"10"),(17,"0"),(16,"0"),(9,"second_effect"),(6,"0"),(4,"-1"),(27,"2147483648")}){
 var bad=(string[])row.Clone();bad[m.C]=m.V;if(m.C==8)bad[12]=m.V;Reject(()=>Fixture(bad).Require(1,0,45,ImmediateMedicineEffect.ManaPercent),"column-"+m.C);
}
Reject(()=>Fixture(row[..29]).Require(1,0,45,ImmediateMedicineEffect.ManaPercent),"shape");var mutated=(byte[])original.Clone();mutated[^1]^=1;Reject(()=>MobileImmediateMedicineCatalog.ParseVerified(mutated,MobileMedicineSource.Sha256),"production-source-mutation");
Reject(()=>MobileHpMedicineSource.RestoreLife(0,100),"legacy-hp-dead");
Reject(()=>MobileHpMedicineSource.RestoreLife(100,100),"legacy-hp-full");
Reject(()=>MobileHpMedicineSource.RestoreLife(1,105),"legacy-hp-max");
Reject(()=>MobileMedicineSource.RestoreMana(-1,100),"legacy-mp-negative");
Reject(()=>MobileMedicineSource.RestoreMana(100,100),"legacy-mp-full");
Reject(()=>MobileMedicineSource.RestoreMana(1,110),"legacy-mp-max");
Console.WriteLine($"PASS ImmediateMedicineCatalog checks={checks}; newly executed after cloud restoration.");
