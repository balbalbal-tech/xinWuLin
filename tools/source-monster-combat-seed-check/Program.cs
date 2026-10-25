using Jianxia2.BusinessHost;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
int checks=0;void C(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
string Hash(byte[] x)=>Convert.ToHexString(SHA256.HashData(x)).ToLowerInvariant();
const string tableHash="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47";
byte[] bytes=File.ReadAllBytes(args[0]);C(Hash(bytes)==tableHash,"original table pin");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
string[] rows=gbk.GetString(bytes).Split("\r\n"),headers=rows[0].Split('\t');
string root=Path.GetFullPath(args[1]);var catalog=SourceMonsterConfiguration.Load(new(
 Path.Combine(root,"source-monster-authoring/manifest.json"),"148cbf3fdc0df715fa1353407b3542b135065af55ea112dc336c4447a6b8ce1d",
 Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.json.gz"),Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.receipt.json"),"7246f7f2a5a516aa672bdcaf5bc7aecf88b5fde70f7b466ba35134e7004b0468"));
int[] cols=[4,39,18,19,20,21],offsets=[0x48,0x5c,0x72,0x74,0x76,0x78],attributeIds=[0x1b,0x9e,0x1a,0x9d];
SourceMonsterBehaviorConfiguration Make(string[] cells,string key)
{
 var fields=cells.Select((v,i)=>new SourceMonsterFieldConfiguration(key+":cell:"+i,i,headers[i],v,SourceMonsterValueState.Integer,777777)).ToArray();
 SourceMonsterReferenceConfiguration Ref(int i)=>new(fields[i].SourceKey,cells[i],null,SourceMonsterReferenceState.UnresolvedSourceReference,"fixture");
 return new("5988037fa7f800370581c30c23d3b12a37655a9c",key,Array.AsReadOnly(fields),fields[9],fields[23],fields[24],fields[38],Ref(37),Ref(46),Ref(52));
}
int? Parse(string raw)
{
 if(raw.Length>4096||raw.Any(c=>c>127||c=='\0'))return null;
 var m=System.Text.RegularExpressions.Regex.Match(raw[..Math.Min(31,raw.Length)],@"\A[ \t\r\n\v\f]*([+-]?[0-9]+)");
 if(!m.Success)return 0;var n=System.Numerics.BigInteger.Parse(m.Groups[1].Value,CultureInfo.InvariantCulture);
 return n<int.MinValue||n>int.MaxValue?null:(int)n;
}
string S(object? x)=>x is null?"?":Convert.ToString(x,CultureInfo.InvariantCulture)!;
int corpusRows=0,seedFields=0,unsupported=0,emptyDefaults=0,healthFallbackSeeds=0,levelWordTruncations=0,defenseWordTruncations=0,negativeDefenseArguments=0;
var digest=new StringBuilder();var unsupportedExamples=new List<object>();var negativeDefenseExamples=new List<object>();
foreach(var (raw,line) in rows.Select((r,i)=>(r,i+1)).Skip(1))
{
 if(raw.Length==0)continue;var cells=raw.Split('\t');C(cells.Length==54,"source row width");string rowHash=Hash(gbk.GetBytes(raw)),key=$"npcs:{tableHash}:{line}:{rowHash}";
 var imported=SourceMonsterCombatSeeds.ReadTemplate(catalog,key);var lexical=SourceMonsterCombatSeeds.ReadLexical(Make(cells,key));
 C(imported.ImportedRowOwnershipChecked&&!lexical.ImportedRowOwnershipChecked,"source ownership distinction");
 C(imported.SourceRowId==key&&imported.SourceRevisionSha1=="5988037fa7f800370581c30c23d3b12a37655a9c"&&!imported.RuntimeEnabled&&!imported.OriginalTemplateLoadingEstablished&&!imported.CurrentActorValuesAvailable,"identity no runtime");
 var parsed=cols.Select(i=>Parse(cells[i])).ToArray();var stored=parsed.Select((x,i)=>x is int v?i<2?(uint?)unchecked((uint)v):(uint)(v&65535):null).ToArray();
 for(int i=0;i<6;i++)
 {
  var f=imported.Fields[i];C(f.Field.RawValue==cells[cols[i]]&&f.Field.ColumnIndex==cols[i]&&f.Field.Header==headers[cols[i]],"raw field retained");
  C(f.Field.SourceKey==imported.SourceRevisionSha1+":"+key+":cell:"+cols[i],"source field key");
  C(f.ParsedInteger==parsed[i]&&f.StoredTemplateBits==stored[i]&&f.TemplateStorageBits==(i<2?32:16)&&f.TemplateOffset==offsets[i],"independent parse/width/storage");
  C(lexical.Fields[i].ParsedInteger==parsed[i]&&lexical.Fields[i].StoredTemplateBits==stored[i],"ignore untrusted integer annotation");
  C(!f.RuntimeEnabled&&(f.ParseStatus==SourceMonsterSkillIntegerStatus.Unsupported)==!parsed[i].HasValue,"unsupported domain retained");
  if(!parsed[i].HasValue){unsupported++;unsupportedExamples.Add(new{line,name=cells[0],column=cols[i],raw=cells[cols[i]]});}if(cells[cols[i]].Length==0)emptyDefaults++;
  digest.Append($"{line}:{cols[i]}:{S(parsed[i])}:{S(stored[i])}\n");seedFields++;
 }
 int? hp=parsed[0].HasValue?parsed[0]!.Value>0?parsed[0]!.Value:1:null;uint? level=stored[1]&65535u;
 var d=stored.Skip(2).Select(x=>x is uint v?(int?)(v<32768?v:v-65536L):null).ToArray();
 C(imported.HealthSeedUsesNonpositiveFallback==(parsed[0].HasValue?(bool?)(parsed[0]!.Value<=0):null),"HP fallback predicate remains nullable");
 C(imported.HealthStoreArgument.ActorOffset==0x1808&&imported.HealthStoreArgument.StorageBits==32&&imported.HealthStoreArgument.BitsIfSourceSeedUnchanged==(hp.HasValue?(uint?)hp.Value:null),"conditional HP direct store");
 C(imported.LevelStoreArgument.ActorOffset==0xd6&&imported.LevelStoreArgument.StorageBits==16&&imported.LevelStoreArgument.BitsIfSourceSeedUnchanged==level,"full template DWORD versus actor WORD");
 C(imported.LevelStoreArgument.Condition.Contains("actor15c_not5",StringComparison.Ordinal),"level actor-kind branch explicit");
 for(int i=0;i<2;i++){var a=imported.HealthAttributeArguments[i];C(a.AttributeIndex==i+1&&a.Mode==0&&a.ValueIfSourceSeedUnchanged==hp&&!a.EffectiveAttributeValueAvailable&&!a.RuntimeEnabled,"HP call operand not effective health");}
 for(int i=0;i<4;i++)
 {
  var a=imported.DefenseAttributeArguments[i];C(a.AttributeIndex==attributeIds[i]&&a.Mode==0&&a.ValueIfSourceSeedUnchanged==d[i]&&!a.EffectiveAttributeValueAvailable&&!a.RuntimeEnabled,"signed defense call argument");
  if(parsed[i+2].HasValue&&unchecked((uint)parsed[i+2]!.Value)!=stored[i+2])defenseWordTruncations++;
  if(d[i]<0){negativeDefenseArguments++;negativeDefenseExamples.Add(new{line,name=cells[0],column=cols[i+2],raw=cells[cols[i+2]],storedWord=stored[i+2],signedArgument=d[i],attribute=attributeIds[i]});}
 }
 if(parsed[0]<=0)healthFallbackSeeds++;if(stored[1].HasValue&&stored[1]!=level)levelWordTruncations++;
 digest.Append($"{line}:initial:{S(hp)}:{S(level)}:{string.Join(':',d.Select(x=>S(x)))}\n");
 bool readOnly=false;try{((IList<SourceMonsterCombatSeed>)imported.Fields)[0]=imported.Level;}catch(NotSupportedException){readOnly=true;}C(readOnly,"seed list immutable");
 bool attrsReadOnly=false;try{((IList<SourceMonsterCombatAttributeArgument>)imported.DefenseAttributeArguments)[0]=imported.HealthAttributeArguments[0];}catch(NotSupportedException){attrsReadOnly=true;}C(attrsReadOnly,"argument list immutable");corpusRows++;
}
C(corpusRows==4952&&seedFields==29712&&catalog.Templates.Count==corpusRows,"all source rows/fields");
int syntheticCases=0;string[] texts=["","0","1","-1","32767","32768","65535","65536","-65536","100000","2147483647","-2147483648","2147483648","-2147483649","+17tail"," no digits"," +","中文", "1\0",new string(' ',31)+"1",new string('x',4097)];
foreach(string text in texts)
{
 string[] cells=Enumerable.Repeat("",54).ToArray();foreach(int c in cols)cells[c]=text;var v=SourceMonsterCombatSeeds.ReadLexical(Make(cells,"synthetic"));int? n=Parse(text),hp=n.HasValue?n>0?n.Value:1:null;uint? expectedBits=n.HasValue?unchecked((uint)n.Value):null;
 C(v.Health.StoredTemplateBits==expectedBits&&v.Level.StoredTemplateBits==expectedBits,"template DWORD never prematurely WORD narrowed");
 C(v.LevelStoreArgument.BitsIfSourceSeedUnchanged==(expectedBits&65535u),"level low WORD including zero negative large");
 C(v.HealthAttributeArguments.All(a=>a.ValueIfSourceSeedUnchanged==hp),"positive HP or constant1 only for known seed");
 for(int i=0;i<4;i++){int? word=n.HasValue?n.Value&65535:null;int? signed=word.HasValue?word<32768?word.Value:word.Value-65536:null;C(v.DefenseAttributeArguments[i].ValueIfSourceSeedUnchanged==signed,"signed defense and unknown preserve");}syntheticCases++;
}
var partial=Enumerable.Repeat("",54).ToArray();partial[18]="中文";partial[19]="10";partial[20]="20";partial[21]="30";var pv=SourceMonsterCombatSeeds.ReadLexical(Make(partial,"partial"));
C(pv.DefenseAttributeArguments.Select(a=>a.ValueIfSourceSeedUnchanged).SequenceEqual(new int?[]{null,10,20,30}),"unsupported defense never zero-filled; other fields remain known");
partial[4]="中文";pv=SourceMonsterCombatSeeds.ReadLexical(Make(partial,"partial"));C(pv.HealthSeedUsesNonpositiveFallback is null&&pv.HealthStoreArgument.BitsIfSourceSeedUnchanged is null&&pv.HealthAttributeArguments.All(x=>x.ValueIfSourceSeedUnchanged is null),"unknown HP does not become fallback1");
var bad=Make(partial,"bad");var fs=bad.Fields.ToArray();fs[39]=fs[39] with{Header="wrong"};bool rejected=false;try{SourceMonsterCombatSeeds.ReadLexical(bad with{Fields=fs});}catch(InvalidDataException){rejected=true;}C(rejected,"header mismatch rejected");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,sourceRows=corpusRows,seedFields,unsupported,emptyDefaults,healthFallbackSeeds,levelWordTruncations,defenseWordTruncations,negativeDefenseArguments,unsupportedExamples,negativeDefenseExamples,projectionSha256=Hash(Encoding.UTF8.GetBytes(digest.ToString())),syntheticCases,runtimeEnabled=false,originalExecuted=false,scope="authenticated configuration integrity and conditional constructor scalar operands only; no source executable, actors, attributes, scaling or gameplay"},new JsonSerializerOptions{WriteIndented=true}));
