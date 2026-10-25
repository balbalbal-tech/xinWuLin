using Jianxia2.BusinessHost;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
int checks=0;void C(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
const string tableHash="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47";
byte[] bytes=File.ReadAllBytes(args[0]);C(Hash(bytes)==tableHash,"pinned original source");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);var rows=gbk.GetString(bytes).Split("\r\n");var headers=rows[0].Split('\t');string root=Path.GetFullPath(args[1]);
var catalog=SourceMonsterConfiguration.Load(new(Path.Combine(root,"source-monster-authoring/manifest.json"),"148cbf3fdc0df715fa1353407b3542b135065af55ea112dc336c4447a6b8ce1d",Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.json.gz"),Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.receipt.json"),"7246f7f2a5a516aa672bdcaf5bc7aecf88b5fde70f7b466ba35134e7004b0468"));
SourceMonsterBehaviorConfiguration Make(string[] cells,string key)
{
 var fields=cells.Select((v,i)=>new SourceMonsterFieldConfiguration(key+":cell:"+i,i,headers[i],v,SourceMonsterValueState.Integer,-1234567)).ToArray();
 SourceMonsterReferenceConfiguration Ref(int i)=>new(fields[i].SourceKey,cells[i],null,SourceMonsterReferenceState.UnresolvedSourceReference,"fixture");
 return new("5988037fa7f800370581c30c23d3b12a37655a9c",key,Array.AsReadOnly(fields),fields[9],fields[23],fields[24],fields[38],Ref(37),Ref(46),Ref(52));
}
int? Parse(string s)
{
 if(s.Length==0||s.Length>4096||s.Any(c=>c>127||c=='\0'))return null;
 var m=System.Text.RegularExpressions.Regex.Match(s[..Math.Min(s.Length,31)],@"\A[ \t\r\n\v\f]*([+-]?[0-9]+)");if(!m.Success)return 0;
 var n=System.Numerics.BigInteger.Parse(m.Groups[1].Value,CultureInfo.InvariantCulture);return n<int.MinValue||n>int.MaxValue?null:(int)n;
}
string S(object? value)=>value is null?"?":Convert.ToString(value,CultureInfo.InvariantCulture)!;
int[] columns=[9,45],offsets=[0x54,0xf0],actors=[0x18c0,0x14d0];uint[] getters=[0x5f7318,0x5f7a60],reads=[0x5adb1b,0x5ad592],stores=[0x5adb22,0x5ad59c];
void FieldCheck(SourceMonsterLifecycleSeed f,string raw,int i)
{
 bool empty=raw.Length==0;int? parsed=Parse(raw),value=empty?i:parsed;uint? bits=value.HasValue?unchecked((uint)value.Value):null;
 var status=empty?SourceMonsterLifecycleIntegerStatus.EmptyCellUsesFieldDefault:parsed.HasValue?SourceMonsterLifecycleIntegerStatus.ParsedBoundedAtoi:SourceMonsterLifecycleIntegerStatus.Unsupported;
 C(f.Field.RawValue==raw&&f.Field.ColumnIndex==columns[i]&&f.Field.Header==headers[columns[i]],"exact raw field/header");
 C(f.Status==status&&f.DefaultApplied==empty&&f.EmptyCellDefault==i,"distinct defaults and status");
 C(f.ParsedNonemptyInteger==parsed&&f.GetterInteger==value,"parsed nonempty separate from getter default");
 C(f.StoredTemplateBits==bits&&f.ActorBitsIfSeedUnchanged==bits&&f.TemplateStorageBits==32&&f.ActorStorageBits==32,"full DWORD preserved");
 C(f.TemplateOffset==offsets[i]&&f.ActorOffset==actors[i]&&f.GetterCallPc==getters[i]&&f.ActorReadPc==reads[i]&&f.ActorStorePc==stores[i],"source locations");
 C(f.TemplateStorePc==(i==0?null:(uint?)0x5f7a68),"direct getter output versus temporary producer store");
 C(!f.RuntimeEnabled&&!f.CurrentActorValueAvailable&&!f.EffectiveBehaviorAvailable&&f.Condition.Contains("actual_template_DWORD_read",StringComparison.Ordinal),"conditional source store not actor state");
}
int sourceRows=0,seedFields=0,unsupported=0;int[] blanks=[0,0];var exceptionalRegen=new List<object>();var digest=new StringBuilder();
foreach(var(raw,line)in rows.Select((x,i)=>(x,i+1)).Skip(1))
{
 if(raw.Length==0)continue;var cells=raw.Split('\t');C(cells.Length==54,"source row width");string key=$"npcs:{tableHash}:{line}:{Hash(gbk.GetBytes(raw))}";
 var v=SourceMonsterLifecycleSeeds.ReadTemplate(catalog,key);var lex=SourceMonsterLifecycleSeeds.ReadLexical(Make(cells,key));
 C(v.ImportedRowOwnershipChecked&&!lex.ImportedRowOwnershipChecked&&v.SourceRowId==key,"owned row versus lexical");
 C(!v.RuntimeEnabled&&!v.OriginalTemplateLoadingEstablished&&!v.CurrentActorValuesAvailable&&!v.RegenerationBehaviorAvailable&&!v.RespawnScheduleAvailable&&!v.TimingConversionAvailable,"lifecycle boundaries");
 for(int i=0;i<2;i++)
 {
  var f=v.Fields[i];FieldCheck(f,cells[columns[i]],i);C(f.Field.SourceKey==v.SourceRevisionSha1+":"+key+":cell:"+columns[i],"source field identity");
  C(f.GetterInteger==lex.Fields[i].GetterInteger&&f.StoredTemplateBits==lex.Fields[i].StoredTemplateBits,"caller integer annotation ignored");
  if(f.DefaultApplied)blanks[i]++;if(f.Status==SourceMonsterLifecycleIntegerStatus.Unsupported)unsupported++;
  digest.Append($"{line}:{columns[i]}:{S(f.ParsedNonemptyInteger)}:{S(f.GetterInteger)}:{S(f.StoredTemplateBits)}:{f.DefaultApplied}\n");seedFields++;
 }
 if(v.HpRegenerationSetting.GetterInteger is int value&&value is not(0 or 1))exceptionalRegen.Add(new{line,name=cells[0],raw=cells[45],getterInteger=value,templateBits=v.HpRegenerationSetting.StoredTemplateBits});
 bool immutable=false;try{((IList<SourceMonsterLifecycleSeed>)v.Fields)[0]=v.HpRegenerationSetting;}catch(NotSupportedException){immutable=true;}C(immutable,"immutable snapshots");sourceRows++;
}
C(sourceRows==4952&&seedFields==9904&&catalog.Templates.Count==4952,"new two-field source completeness");
string[] cases=[""," ","\t","\r","\n","\v","\f"," \t\r\n\v\f","abc","no digits","+","-","0","000","1","58","90","-1","65536","2147483647","-2147483648","2147483648","-2147483649"," +17tail","0x10","中文","1\0",new string(' ',31)+"1",new string('x',4097)];
foreach(string text in cases)
{
 var cells=Enumerable.Repeat("",54).ToArray();cells[9]=cells[45]=text;var v=SourceMonsterLifecycleSeeds.ReadLexical(Make(cells,"synthetic"));FieldCheck(v.RespawnDuration,text,0);FieldCheck(v.HpRegenerationSetting,text,1);
 var original=SourceMonsterSkillReferenceReader.ReadInteger(v.HpRegenerationSetting.Field,16);C(original.IntegerValue==(text.Length==0?0:Parse(text)),"existing numeric reader default0 unchanged");
 if(text.Length==0)C(v.RespawnDuration.GetterInteger==0&&v.HpRegenerationSetting.GetterInteger==1&&v.Fields.All(x=>x.ParsedNonemptyInteger is null),"only true empty cell uses distinct defaults");
 if(text is " "or"abc"or"+")C(v.HpRegenerationSetting.GetterInteger==0&&!v.HpRegenerationSetting.DefaultApplied,"nonnumeric/nonempty whitespace is atoi0 not default1");
}
var mixed=Enumerable.Repeat("",54).ToArray();mixed[9]="2147483648";var partial=SourceMonsterLifecycleSeeds.ReadLexical(Make(mixed,"partial"));C(partial.RespawnDuration.GetterInteger is null&&partial.RespawnDuration.ActorBitsIfSeedUnchanged is null&&partial.HpRegenerationSetting.GetterInteger==1,"partial unsupported field does not suppress independent default1");
var bad=Make(Enumerable.Repeat("",54).ToArray(),"bad");var wrong=bad.Fields.ToArray();wrong[45]=wrong[45]with{Header="wrong"};bool rejected=false;try{SourceMonsterLifecycleSeeds.ReadLexical(bad with{Fields=wrong});}catch(InvalidDataException){rejected=true;}C(rejected,"exact header rejection");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,sourceRows,seedFields,unsupported,emptyDefaultCounts=blanks,nonBooleanRegenSeeds=exceptionalRegen,projectionSha256=Hash(Encoding.UTF8.GetBytes(digest.ToString())),syntheticCases=cases.Length,componentOnly=typeof(SourceMonsterLifecycleSeeds).Assembly!=typeof(SourceMonsterConfiguration).Assembly,runtimeEnabled=false,originalExecuted=false,scope="new two-field authenticated configuration only; no actor state, HP calculation, scheduler, clocks, original executable, Lua or gameplay"},new JsonSerializerOptions{WriteIndented=true}));
