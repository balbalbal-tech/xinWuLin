using System.Text.Json;
using System.IO.Compression;
using System.Security.Cryptography;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class Probe
{
 static int checks;
 static void Check(bool condition,string label){if(!condition)throw new Exception(label);Console.WriteLine($"PASS {++checks}: {label}");}
 static NewConfiguredEntity Row(string name="天阴死卫",uint map=1,uint prototype=1087,string role="Monster",string table="creature_spawn")=>new(1,1,map,prototype,1,name,role,0,0,0,0,"fixture",false,null,null,null,null,table);
 static void Main()
 {
  Proof.Verify();
  Check(NewKillTaskTargetNames.From(null).Describe(1,1087)=="原型 1087","null projection old fallback");
  var rows=new[]{Row(),Row(),Row("成都府南-成都",3,1087,"Portal","staticobject_spawn"),Row("another",2)};
  var names=NewKillTaskTargetNames.From(rows);
  Check(names.Describe(1,1087)=="天阴死卫（原型 1087）","name and identifier preserved");
  Check(names.Describe(2,1087)=="another（原型 1087）","map isolated");
  Check(names.Describe(3,1087)=="原型 1087","portal cannot supply name");
  Check(names.Describe(1,999)=="原型 999","unknown prototype fallback");
  rows[0]=Row("replaced");Check(names.Describe(1,1087)=="天阴死卫（原型 1087）","copied projection no source array retained");
  foreach(var bad in new[]{"", " ","bad\nname",new string('x',129)})
   Check(NewKillTaskTargetNames.From(new[]{Row(),Row(bad),Row()}).Describe(1,1087)=="原型 1087","invalid label fails closed");
  Check(NewKillTaskTargetNames.From(new[]{Row(),Row("different"),Row()}).Describe(1,1087)=="原型 1087","ambiguous name stays rejected");
  Check(NewKillTaskTargetNames.From(new[]{Row(),Row(table:"other"),Row()}).Describe(1,1087)=="原型 1087","bad source label blocks ambiguity");
  Check(NewKillTaskTargetNames.From(new[]{Row(map:0)}).Describe(0,1087)=="原型 1087","zero map rejected");
  Check(NewKillTaskTargetNames.From(new[]{Row(prototype:0)}).Describe(1,0)=="原型 0","zero prototype rejected");
  var path=Environment.GetEnvironmentVariable("POPULATION_INPUT")??throw new Exception("missing input");
  using var packed=JsonDocument.Parse(File.ReadAllBytes(path));var root=packed.RootElement;
  var compressed=Convert.FromBase64String(root.GetProperty("data").GetString()!);
  Check(Convert.ToHexString(SHA256.HashData(compressed)).ToLowerInvariant()==root.GetProperty("compressedSha256").GetString(),"actual compressed SHA");
  using var source=new MemoryStream(compressed);using var gzip=new GZipStream(source,CompressionMode.Decompress);using var output=new MemoryStream();
  var buffer=new byte[8192];int n;while((n=gzip.Read(buffer))!=0){if(output.Length+n>64*1024*1024)throw new Exception("decode bound");output.Write(buffer,0,n);}
  var decoded=output.ToArray();Check(decoded.Length==root.GetProperty("decodedBytes").GetInt32(),"actual decoded bytes");
  Check(Convert.ToHexString(SHA256.HashData(decoded)).ToLowerInvariant()==root.GetProperty("decodedSha256").GetString(),"actual decoded SHA");
  var config=JsonSerializer.Deserialize<NewConfiguredPopulationConfiguration>(decoded,new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
  var actual=NewKillTaskTargetNames.From(config.Entities);
  Check(actual.Describe(1,1087)=="天阴死卫（原型 1087）","actual retained monster source label");
  Check(actual.Describe(3,1087)=="原型 1087","actual portal collision excluded");
  Check(config.Entities.Count(x=>x.Role=="Monster"&&x.ClientMapId==1&&x.PrototypeId==1087&&x.Name=="天阴死卫")==210,"actual source rows not live spawn assertion");
  Console.WriteLine($"ALL {checks} PASS; helper only, not Main/coordinator/UI");
 }
}
