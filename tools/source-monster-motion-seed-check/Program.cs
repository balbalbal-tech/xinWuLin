using Jianxia2.BusinessHost;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
int checks=0;void C(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
const string tableHash="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47";
byte[] bytes=File.ReadAllBytes(args[0]);C(Hash(bytes)==tableHash,"original source pin");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
var rows=gbk.GetString(bytes).Split("\r\n");var headers=rows[0].Split('\t');string root=Path.GetFullPath(args[1]);
var catalog=SourceMonsterConfiguration.Load(new(Path.Combine(root,"source-monster-authoring/manifest.json"),"148cbf3fdc0df715fa1353407b3542b135065af55ea112dc336c4447a6b8ce1d",Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.json.gz"),Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.receipt.json"),"7246f7f2a5a516aa672bdcaf5bc7aecf88b5fde70f7b466ba35134e7004b0468"));
SourceMonsterBehaviorConfiguration Make(string[] cells,string key)
{
 var fields=cells.Select((v,i)=>new SourceMonsterFieldConfiguration(key+":cell:"+i,i,headers[i],v,SourceMonsterValueState.Integer,-777777)).ToArray();
 SourceMonsterReferenceConfiguration Ref(int i)=>new(fields[i].SourceKey,cells[i],null,SourceMonsterReferenceState.UnresolvedSourceReference,"fixture");
 return new("5988037fa7f800370581c30c23d3b12a37655a9c",key,Array.AsReadOnly(fields),fields[9],fields[23],fields[24],fields[38],Ref(37),Ref(46),Ref(52));
}
int? Parse(string s)
{
 if(s.Length>4096||s.Any(c=>c>127||c=='\0'))return null;
 var m=System.Text.RegularExpressions.Regex.Match(s[..Math.Min(s.Length,31)],@"\A[ \t\r\n\v\f]*([+-]?[0-9]+)");if(!m.Success)return 0;
 var n=System.Numerics.BigInteger.Parse(m.Groups[1].Value,CultureInfo.InvariantCulture);return n<int.MinValue||n>int.MaxValue?null:(int)n;
}
string S(object? v)=>v is null?"?":Convert.ToString(v,CultureInfo.InvariantCulture)!;
int[] actors=[0xd5,0x18ba,0x18be,0x18bc];uint[] producers=[0x5f7218,0x5f7259,0x5f729a,0x5f72db],stores=[0x5ad603,0x5ae22f,0x5ae25d,0x5ae246];
int sourceRows=0,seedFields=0,unsupported=0,narrowed=0,negativeSigned=0;int[] blanks=new int[4];var digest=new StringBuilder();
foreach(var (raw,line) in rows.Select((x,i)=>(x,i+1)).Skip(1))
{
 if(raw.Length==0)continue;var cells=raw.Split('\t');C(cells.Length==54,"source row width");string key=$"npcs:{tableHash}:{line}:{Hash(gbk.GetBytes(raw))}";
 var v=SourceMonsterMotionSeeds.ReadTemplate(catalog,key);var lex=SourceMonsterMotionSeeds.ReadLexical(Make(cells,key));
 C(v.ImportedRowOwnershipChecked&&!lex.ImportedRowOwnershipChecked&&v.SourceRowId==key,"authenticated row versus lexical");
 C(!v.RuntimeEnabled&&!v.OriginalTemplateLoadingEstablished&&!v.CurrentActorValuesAvailable&&!v.CurrentActorKindAvailable&&!v.KindFiveGlobalValuesAvailable&&!v.TimingConversionAvailable&&!v.AnimationBindingAvailable,"no state/timing/animation capabilities");
 for(int i=0;i<4;i++)
 {
  int col=i+5;var f=v.Fields[i];int? p=Parse(cells[col]),b=p.HasValue?p.Value&255:null,s=b.HasValue?b<128?b.Value:b.Value-256:null;uint? target=b.HasValue?i==0?(uint)b.Value:(uint)(s!.Value&65535):null;
  C(f.Integer.Field.RawValue==cells[col]&&f.Integer.Field.Header==headers[col]&&f.Integer.Field.ColumnIndex==col,"raw source field");
  C(f.Integer.Field.SourceKey==v.SourceRevisionSha1+":"+key+":cell:"+col,"source field ownership key");
  C(f.Integer.IntegerValue==p&&f.Integer.StoredValue==b&&f.Integer.StorageBits==8&&f.SignedSourceByte==s,"numeric BYTE signed projection");
  C(f.TemplateOffset==0x4e+i&&f.ActorOffset==actors[i]&&f.ActorStorageBits==(i==0?8:16)&&f.ActorBitsIfCopyReached==target,"direct BYTE versus sign-extended WORD stores and non-column order");
  C(f.ProducerPc==producers[i]&&f.StorePc==stores[i]&&!f.RuntimeEnabled&&!f.CurrentActorValueAvailable,"exact PCs and runtime fence");
  C(lex.Fields[i].Integer.IntegerValue==p&&lex.Fields[i].ActorBitsIfCopyReached==target,"untrusted integer annotations not used");
  if(!p.HasValue)unsupported++;if(p!=b)narrowed++;if(s<0)negativeSigned++;if(cells[col].Length==0)blanks[i]++;
  digest.Append($"{line}:{col}:{S(p)}:{S(b)}:{S(s)}:{S(target)}\n");seedFields++;
 }
 C(v.MovementSpeed.Condition.Contains("actor15c_not5",StringComparison.Ordinal)&&v.MovementSpeed.Condition.Contains("template4e_BYTE_unchanged",StringComparison.Ordinal),"movement copy gate is explicit");
 for(int i=0;i<2;i++)
 {
  var a=v.NonFiveKindMovementArguments[i];C(a.AttributeIndex==0x99+i&&a.Mode==0&&a.ValueIfNonFiveKindAndCopiedByteUnchanged==v.MovementSpeed.SignedSourceByte&&!a.EffectiveAttributeValueAvailable&&!a.RuntimeEnabled,"conditional movement argument not effective attribute");
  C(a.ActorByteReadPc==(i==0?0x5ad60du:0x5ad63au)&&a.CallPc==(i==0?0x5ad631u:0x5ad65eu),"separate actor d5 reads and call sites");
  var g=v.KindFiveGlobalBoundaries[i];C(g.AttributeIndex==0x99+i&&g.Mode==0&&g.GlobalVariableOffset==0x639f0+4*i&&g.Value is null&&!g.RuntimeEnabled,"kind5 globals never substituted or zero-filled");
  C(g.ReadPc==(i==0?0x5ad66cu:0x5ad698u)&&g.CallPc==(i==0?0x5ad68cu:0x5ad6b8u),"separate global read sites");
 }
 bool immutable=false;try{((IList<SourceMonsterMotionSeed>)v.Fields)[0]=v.DodgeDuration;}catch(NotSupportedException){immutable=true;}C(immutable,"field snapshots immutable");
 bool globalsImmutable=false;try{((IList<SourceMonsterMotionGlobalBoundary>)v.KindFiveGlobalBoundaries)[0]=v.KindFiveGlobalBoundaries[1];}catch(NotSupportedException){globalsImmutable=true;}C(globalsImmutable,"unknown boundary snapshots immutable");sourceRows++;
}
C(sourceRows==4952&&seedFields==19808&&catalog.Templates.Count==sourceRows,"complete new cohort source coverage");
int cases=0;
void Synthetic(string text)
{
 string[] cells=Enumerable.Repeat("",54).ToArray();for(int i=5;i<=8;i++)cells[i]=text;cells[1]="5";var v=SourceMonsterMotionSeeds.ReadLexical(Make(cells,"synthetic"));int? p=Parse(text),b=p.HasValue?p.Value&255:null,s=b.HasValue?b<128?b.Value:b.Value-256:null;
 for(int i=0;i<4;i++){uint? t=b.HasValue?i==0?(uint)b.Value:(uint)(s!.Value&65535):null;C(v.Fields[i].Integer.IntegerValue==p&&v.Fields[i].SignedSourceByte==s&&v.Fields[i].ActorBitsIfCopyReached==t,"synthetic parse/narrow/sign-extend");}
 C(v.NonFiveKindMovementArguments.All(a=>a.ValueIfNonFiveKindAndCopiedByteUnchanged==s),"source-kind5 does not silently select actual actor branch");
 C(v.KindFiveGlobalBoundaries.All(a=>a.Value is null),"synthetic globals remain unknown for all seeds");cases++;
}
for(int i=0;i<=255;i++)Synthetic(i.ToString(CultureInfo.InvariantCulture));
foreach(string t in new[]{"","-1","-128","-129","-256","-257","256","257","65535","65536","2147483647","-2147483648","2147483648","-2147483649"," +17tail"," no digits","+","中文","1\0",new string(' ',31)+"1",new string('x',4097)})Synthetic(t);
var bad=Make(Enumerable.Repeat("",54).ToArray(),"bad");var fbad=bad.Fields.ToArray();fbad[7]=fbad[7] with{Header="wrong"};bool rejected=false;try{SourceMonsterMotionSeeds.ReadLexical(bad with{Fields=fbad});}catch(InvalidDataException){rejected=true;}C(rejected,"exact header check");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,sourceRows,seedFields,unsupported,narrowed,negativeSigned,emptyDefaultCounts=blanks,projectionSha256=Hash(Encoding.UTF8.GetBytes(digest.ToString())),syntheticCases=cases,runtimeEnabled=false,originalExecuted=false,scope="new four-field authenticated configuration integrity and conditional initial operands only; no actor, attribute operations, globals, motion, clocks, animation, original executable or gameplay"},new JsonSerializerOptions{WriteIndented=true}));
