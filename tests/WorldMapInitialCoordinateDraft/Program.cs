using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Jianxia2.Client.UI;

if(args.Length!=3)throw new ArgumentException("production coordinate partial, original map source, fresh report");
int checks=0,axes=0,maps=0;var labels=new List<string>();
void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
string Draft(double? value)=>value?.ToString("R",CultureInfo.InvariantCulture)??"";
string source=File.ReadAllText(args[0]);
foreach(string axis in new[]{"X","Z"})
{
 string required=$"_coordinate{axis}Draft=_state.{axis}?.ToString(\"R\",CultureInfo.InvariantCulture)??\"\";";
 Check(Regex.Matches(source,Regex.Escape(required)).Count==1,"exact production initial "+axis+" binding");
 Check(Regex.Matches(source,@"Name=""WorldMapCoordinate"+axis+@"""[^\r\n]*MaxLength=32,").Count==1,"production "+axis+" field length binding");
}
Check(!source.Contains("ToString(\"0.###\""),"no lossy three-decimal initialization remains");
Check(source.Contains("x>=projection.MinX&&x<=projection.MaxX&&z>=projection.MinZ&&z<=projection.MaxZ"),"existing target bounds retained");
Check(source.Contains("double.IsFinite(value)&&Math.Abs(value)<=100000"),"existing finite coordinate gate retained");
Check(Draft(null)=="","unknown initial position stays empty");
var previous=CultureInfo.CurrentCulture;
try
{
 CultureInfo.CurrentCulture=new CultureInfo("fr-FR");
 for(uint id=1;id<=65535;id++)
 {
  var map=OriginalWorldMapLocalMap.Resolve(id);if(map is null)continue;maps++;
  foreach(var axis in new[]{(Name:"X",Min:map.MinX,Max:map.MaxX),(Name:"Z",Min:map.MinZ,Max:map.MaxZ)})
  {
   Check(double.IsFinite(axis.Min)&&double.IsFinite(axis.Max)&&axis.Min<axis.Max,"real source bounds "+id+axis.Name);
   foreach(double value in new[]{axis.Min,Math.BitIncrement(axis.Min),axis.Min+(axis.Max-axis.Min)/2,Math.BitDecrement(axis.Max),axis.Max})
   {
    string draft=Draft(value);
    Check(draft.Length<=32,"existing LineEdit length budget");
    Check(double.TryParse(draft,NumberStyles.Float,CultureInfo.InvariantCulture,out double restored),"invariant parser accepts draft");
    Check(BitConverter.DoubleToInt64Bits(restored)==BitConverter.DoubleToInt64Bits(value),"bit-exact value roundtrip");
    Check(restored>=axis.Min&&restored<=axis.Max,"valid boundary remains in original range");
    axes++;
   }
  }
 }
}
finally{CultureInfo.CurrentCulture=previous;}
Check(maps>0,"real original map definitions compiled");
foreach(var sample in new[]{(Map:2u,Axis:"X"),(Map:14u,Axis:"Z")})
{
 var map=OriginalWorldMapLocalMap.Resolve(sample.Map)!;
 double minimum=sample.Axis=="X"?map.MinX:map.MinZ;
 double old=double.Parse(minimum.ToString("0.###",CultureInfo.InvariantCulture),CultureInfo.InvariantCulture);
 Check(old<minimum,"old formatter demonstrably crosses lower source boundary");
 labels.Add($"map{sample.Map}.{sample.Axis}: {minimum:R} previously became {old:R}");
}
foreach(double invalid in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity,100001d,-100001d})
{
 bool accepted=double.TryParse(Draft(invalid),NumberStyles.Float,CultureInfo.InvariantCulture,out double parsed)&&double.IsFinite(parsed)&&Math.Abs(parsed)<=100000;
 Check(!accepted,"invalid position does not gain movement permission from formatter");
}
Check(!File.Exists(args[2]),"fresh result only");
string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
var report=new{status="PURE_FORMATTING_AND_STATIC_BINDING_PASS",checks,maps,coordinateSamples=axes,
 demonstratedOldFailures=labels,productionPartialSha256=Hash(args[0]),sourceMapSha256=Hash(args[1]),
 limits=new[]{"Native .NET formatting plus exact source-expression binding; not a full Godot View compile.","Map bounds use the actual linked OriginalWorldMapLocalMap source, not invented limits.","No Host, authoritative movement, new native UI run or rendered-pixel acceptance."}};
File.WriteAllText(args[2],JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine(JsonSerializer.Serialize(report));
