using Jianxia2.BusinessHost;
using Jianxia2.Shared;
var d=ConfiguredMedicineCatalog.Active();
if(ConfiguredMedicineCatalog.Enabled||d.Source.Particular!=422||d.Source.Percent!=66||d.Source.MaximumStack!=999||d.Source.SourceGrade!=3||d.Source.SourceCooldown!=18||d.Source.SourceEffect!=199||!MobileRootMedicineV3Contract.Valid(d.Execution)||MobileRootMedicineV3Contract.Apply(d.Execution,1,5)!=(70,5))throw new Exception("definition");
Console.WriteLine("configured source smoke PASS");
var dir=ConfiguredMedicineCatalog.DirectoryPath;
var indexPath=Path.Combine(dir,"configured-supply.v3.json");var indexBytes=File.ReadAllBytes(indexPath);
var original=System.Text.Json.Nodes.JsonNode.Parse(indexBytes)!.AsObject();
var archive=original["Policies"]!.AsArray()[0]!.AsObject();var policyBytes=File.ReadAllBytes(Path.Combine(dir,archive["File"]!.GetValue<string>()));
var sourceBytes=File.ReadAllBytes(Path.Combine(dir,"usable.txt"));int checks=9;
string Hash(byte[] b)=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(b)).ToLowerInvariant();
void Variant(Action<System.Text.Json.Nodes.JsonObject> change,byte[]? source=null,bool pass=false,string? expectedError=null)
{
 try{
 var p=System.Text.Json.Nodes.JsonNode.Parse(policyBytes)!.AsObject();change(p);
 if(source is not null){File.WriteAllBytes(Path.Combine(dir,"NEW-probe.txt"),source);p["SourceFile"]="NEW-probe.txt";p["SourceSha256"]=Hash(source);p["SourceKind"]="NEW";}
 var bytes=System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(p);File.WriteAllBytes(Path.Combine(dir,"NEW-probe-policy.json"),bytes);
 var index=System.Text.Json.Nodes.JsonNode.Parse(indexBytes)!.AsObject();index["ActivePolicySha256"]=Hash(bytes);index["Policies"]=System.Text.Json.Nodes.JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(new[]{new{Sha256=Hash(bytes),File="NEW-probe-policy.json"}}));File.WriteAllBytes(indexPath,System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(index));
 if(pass){var x=ConfiguredMedicineCatalog.Active();if(x.Execution.Percent!=67||MobileRootMedicineV3Contract.Apply(x.Execution,1,5)!=(71,5))throw new Exception("source propagation");}
 else{bool rejected=false;try{ConfiguredMedicineCatalog.Active();}catch(Exception e)when(e is InvalidDataException or System.Text.DecoderFallbackException){rejected=expectedError is null||e.Message==expectedError;}if(!rejected)throw new Exception("invalid config accepted");}
 checks++;
 }finally{File.WriteAllBytes(indexPath,indexBytes);}
}
Variant(p=>p["LifetimeClaims"]=2);Variant(p=>p["Quantity"]=2);Variant(p=>p["ClientType"]=1);Variant(p=>p["Mechanism"]="guessed-original-GS");Variant(p=>p["SourceKind"]="worlddb");Variant(p=>p["SourceSha256"]=new string('0',64));Variant(p=>p["Particular"]=42);Variant(p=>p["SourceFile"]="../usable.txt");
System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);var gbk=System.Text.Encoding.GetEncoding(936);var lines=gbk.GetString(sourceBytes).Split('\n');int row=Array.FindIndex(lines,s=>s.Split('\t') is{} c&&c.Length==30&&c[1]=="1"&&c[2]=="0"&&c[3]=="422");if(row<0)throw new Exception("source row");
byte[] Mutate(int cell,string value){var copy=(string[])lines.Clone();var c=copy[row].Split('\t');c[cell]=value;copy[row]=string.Join('\t',c);return gbk.GetBytes(string.Join('\n',copy));}
var changed=Mutate(8,"67");var changedLines=gbk.GetString(changed).Split('\n');var changedCells=changedLines[row].Split('\t');changedCells[12]="67";changedLines[row]=string.Join('\t',changedCells);Variant(_=>{},gbk.GetBytes(string.Join('\n',changedLines)),true);
Variant(_=>{},Mutate(23,"\\script\\unknown.lua"));Variant(_=>{},Mutate(15,"18"));Variant(_=>{},Mutate(9,"imme_mana_percent_add"));Variant(_=>{},Mutate(8,"0"));Variant(_=>{},Mutate(12,"65"));Variant(_=>{},sourceBytes.Concat(new byte[]{0x81}).ToArray());
if(!sourceBytes.SequenceEqual(File.ReadAllBytes(Path.Combine(dir,"usable.txt")))||!policyBytes.SequenceEqual(File.ReadAllBytes(Path.Combine(dir,archive["File"]!.GetValue<string>()))))throw new Exception("input modified");checks++;
Console.WriteLine($"configured source {checks} checks PASS");

// Independent provenance check uses raw line slices, not decode/re-encode.
byte[] needle=System.Text.Encoding.ASCII.GetBytes("\t1\t0\t422\t");byte[]? rawRow=null;int begin=0;
for(int at=0;at<=sourceBytes.Length;at++)if(at==sourceBytes.Length||sourceBytes[at]==10){int end=at;if(end>begin&&sourceBytes[end-1]==13)end--;var line=sourceBytes.AsSpan(begin,end-begin);if(line.IndexOf(needle)>=0)rawRow=line.ToArray();begin=at+1;}
if(rawRow is null||Hash(rawRow)!=d.Execution.RowSha256)throw new Exception("raw row SHA provenance");checks++;
var strict=System.Text.Encoding.GetEncoding(936,System.Text.EncoderFallback.ExceptionFallback,System.Text.DecoderFallback.ExceptionFallback);byte[]? alias=null;int validPairs=0;
for(int lead=0x81;lead<=0xfe&&alias is null;lead++)for(int trail=0x40;trail<=0xfe&&alias is null;trail++)try{var pair=new byte[]{(byte)lead,(byte)trail};var decoded=strict.GetString(pair);validPairs++;if(decoded.All(c=>!char.IsControl(c))&&!strict.GetBytes(decoded).SequenceEqual(pair))alias=pair;}catch(System.Text.DecoderFallbackException){}
if(alias is not null){int at=sourceBytes.AsSpan().IndexOf(rawRow);Variant(_=>{},sourceBytes.Take(at).Concat(alias).Concat(sourceBytes.Skip(at)).ToArray(),expectedError:"configured_medicine_noncanonical_gbk");Console.WriteLine("PASS noncanonical GBK valid alias guard "+Convert.ToHexString(alias));}
else Console.WriteLine($"GBK pair scan {validPairs}: no valid noncanonical alias found; alias-specific negative NOT claimed");
Console.WriteLine($"FINALPASS configured source {checks} checks with raw-row byte SHA");
