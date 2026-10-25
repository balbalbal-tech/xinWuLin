using Jianxia2.BusinessHost;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
int checks=0;void C(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
string Hex(byte[] b)=>Convert.ToHexString(b).ToLowerInvariant();string Sha(byte[] b)=>Hex(SHA256.HashData(b));
const string tableHash="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47";
byte[] bytes=File.ReadAllBytes(args[0]);C(Sha(bytes)==tableHash,"pinned original bytes");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
string decoded=gbk.GetString(bytes);C(gbk.GetBytes(decoded).SequenceEqual(bytes),"complete CP936 round-trip byte proof");
var rows=decoded.Split("\r\n");var headers=rows[0].Split('\t');string root=Path.GetFullPath(args[1]);
C(headers[47]=="BodyRadius"&&headers[46]=="BossAISetting"&&headers[52]=="行为树脚本"&&headers[53]=="","exact index/header neighbors");
var catalog=SourceMonsterConfiguration.Load(new(Path.Combine(root,"source-monster-authoring/manifest.json"),"148cbf3fdc0df715fa1353407b3542b135065af55ea112dc336c4447a6b8ce1d",Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.json.gz"),Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.receipt.json"),"7246f7f2a5a516aa672bdcaf5bc7aecf88b5fde70f7b466ba35134e7004b0468"));
SourceMonsterBehaviorConfiguration Make(string raw,string name="name")
{
 var cells=Enumerable.Repeat("",54).ToArray();cells[0]=name;cells[52]=raw;
 var f=cells.Select((v,i)=>new SourceMonsterFieldConfiguration("fixture:cell:"+i,i,headers[i],v,SourceMonsterValueState.Integer,777)).ToArray();
 SourceMonsterReferenceConfiguration Ref(int i)=>new(f[i].SourceKey,cells[i],null,SourceMonsterReferenceState.UnresolvedSourceReference,"fixture");
 return new("fixture","synthetic",Array.AsReadOnly(f),f[9],f[23],f[24],f[38],Ref(37),Ref(46),Ref(52));
}
// Independent wide-integer arithmetic oracle: explicit modulo2^32, not uint overflow.
(byte[] payload,byte[] folded,uint hash) Expected(byte[] raw)
{
 var p=raw.Take(79).ToArray();var f=p.Select(b=>b>=65&&b<=90?(byte)(b+32):b==47?(byte)92:b).ToArray();
 BigInteger s=0,mod=BigInteger.One<<32;
 for(int i=0;i<f.Length;i++){s=(s+(i+1)*(f[i]<128?f[i]:f[i]-256)+mod)%mod;if(s>=0x8000000b)s-=0x8000000b;s=(-17*s)%mod;if(s<0)s+=mod;}
 return(p,f,p.Length==0?0:(uint)s^0x12345678u);
}
void Verify(SourceMonsterScriptInitialHash v,string raw,string name)
{
 var f=v.ScriptField;var b=gbk.GetBytes(raw);var e=Expected(b);bool empty=b.Length==0;
 C(f.Field.RawValue==raw&&f.Field.ColumnIndex==52&&f.Field.Header==headers[52],"exact source cell");
 C(f.RawBytesHex==Hex(b)&&f.RawByteCount==b.Length&&f.CopiedPayloadBytesHex==Hex(e.payload)&&f.CopiedCStringBytesHex==Hex(e.payload.Concat(new byte[]{0}).ToArray()),"byte copy not text truncation");
 C(f.FoldedHashInputBytesHex==Hex(e.folded)&&f.InitialTemplateBitsIfProducerReached==e.hash,"independent signed-byte/wrapping hash");
 C(f.EmptyDefaultFallback==empty&&f.HashCallIfProducerReached==!empty&&f.GetterResultIfExactCellLoaded==(empty?-1:1)&&f.WasTruncated==(b.Length>=80),"separate empty/default/hash branches");
 C(f.MaximumPayloadBytes==79&&f.GetterCapacityBytes==80&&f.TemplateOffset==0x154&&f.TemplateStorageBits==32&&f.NativeOneBasedColumn==53,"source widths and indices");
 C(f.GetterCallPc==0x5f7c9b&&f.HashCallPc==(empty?null:(uint?)0x5f7cb2)&&f.TemplateStorePc==(empty?0x5f7cbfu:0x5f7cb7u),"exact producer sites");
 C(f.FirstNullByteOffset==e.payload.Length&&f.RawCopyBytesBeforeTermination==Math.Min(80,b.Length)&&f.TerminatorWriteOffset==(empty||b.Length>=80?79:b.Length),"copy/terminator distinction");
 var c=v.OnCreateCall;C(c.HashGateBitsIfSeedUnchanged==e.hash&&c.HashArgumentBitsIfSeedUnchanged==e.hash&&c.HashGatePassesIfSeedUnchanged==(e.hash!=0)&&c.GateReadPc!=c.ArgumentRereadPc,"hash condition and two reads");
 C(c.CallbackLiteral=="OnCreate"&&c.FormatLiteral=="d"&&c.ActorArgumentOffset==12&&c.ActorArgumentWidthBits==32&&c.ActualActorArgumentBits is null&&c.R8dConstant==0&&c.ActorReadHelperPc==0x4b9edc&&c.CallPc==0x5ae3d8&&c.CalleePc==0x7edc15,"static literals and unknown actual actor value");
 C(!c.ActualTemplateReadsAvailable&&!c.LookupResultAvailable&&!c.RegistrationOrExecutionAvailable&&!c.CallOutcomeAvailable&&!c.RuntimeEnabled,"no call outcomes invented");
 int nameBytes=gbk.GetByteCount(name);var state=nameBytes==0?SourceMonsterScriptNamePreludeStatus.EmptyNameSkipped:nameBytes>63?SourceMonsterScriptNamePreludeStatus.Over63ByteNameSkipped:SourceMonsterScriptNamePreludeStatus.PassesNamePreludeOnly;
 C(v.RawNameBytesHex==Hex(gbk.GetBytes(name))&&v.NamePreludeStatus==state&&v.PassesNamePreludeOnly==(nameBytes is >0 and <=63)&&v.InitialTemplateBitsIfNamePreludePasses==(v.PassesNamePreludeOnly?e.hash:null),"name prelude not actual load");
 C(!v.RuntimeEnabled&&!v.OriginalTemplateLoadingEstablished&&!v.CurrentActorStateAvailable&&!v.ScriptContentOrResolutionAvailable&&!v.NaturalAiEligibilityEstablished&&!v.ModelMappingAvailable,"scope boundaries");
}
int sourceRows=0,rawNonempty=0,namedNonempty=0,ai32=0,excludedNonempty=0,truncated=0;var paths=new HashSet<string>(StringComparer.Ordinal);var exceptions=new List<object>();var digest=new StringBuilder();
foreach(var(raw,line)in rows.Select((x,i)=>(x,i+1)).Skip(1))
{
 if(raw.Length==0)continue;var cells=raw.Split('\t');C(cells.Length==54,"source width");string key=$"npcs:{tableHash}:{line}:{Sha(gbk.GetBytes(raw))}";
 var v=SourceMonsterScriptInitialHash.ReadTemplate(catalog,key);Verify(v,cells[52],cells[0]);
 C(v.ImportedRowOwnershipChecked&&v.SourceRowId==key&&v.ScriptField.Field.SourceKey==v.SourceRevisionSha1+":"+key+":cell:52","owned exact template key");
 if(cells[52].Length>0){rawNonempty++;if(v.PassesNamePreludeOnly){namedNonempty++;paths.Add(cells[52]);if(cells[23]=="32")ai32++;else exceptions.Add(new{line,name=cells[0],rawAi=cells[23],reference=cells[52]});}else excludedNonempty++;}
 if(v.ScriptField.WasTruncated)truncated++;
 digest.Append($"{line}:{v.RawNameBytesHex}:{v.ScriptField.RawBytesHex}:{v.ScriptField.CopiedPayloadBytesHex}:{v.ScriptField.FoldedHashInputBytesHex}:{v.ScriptField.InitialTemplateBitsIfProducerReached}:{v.NamePreludeStatus}\n");sourceRows++;
}
C(sourceRows==4952&&rawNonempty==103&&namedNonempty==102&&ai32==101&&excludedNonempty==1&&paths.Count==76&&truncated==0,"cohort completeness without invented AI32 gate");
string[] cases=[""," ","0","A/B.LUA","a\\b.lua","中文路径/脚本.LUA",new string('a',78),new string('b',79),new string('c',80),new string('d',81),new string('x',78)+"中",new string('中',40),new string('X',4096)];
foreach(string raw in cases){var v=SourceMonsterScriptInitialHash.ReadLexical(Make(raw));Verify(v,raw,"name");C(!v.ImportedRowOwnershipChecked,"lexical not authenticated");}
foreach(string name in new[]{"",new string('a',63),new string('a',64),new string('中',31),new string('中',32),new string('z',128)})Verify(SourceMonsterScriptInitialHash.ReadLexical(Make("A/B",name)),"A/B",name);
var split=SourceMonsterScriptInitialHash.ReadLexical(Make(new string('x',78)+"中"));C(split.ScriptField.CopiedPayloadBytesHex.EndsWith("d6",StringComparison.Ordinal)&&split.ScriptField.CopiedPayloadBytesHex.Length==158,"split GBK byte kept undecoded");
var aliasA=SourceMonsterScriptInitialHash.ReadLexical(Make("A/B.LUA"));var aliasB=SourceMonsterScriptInitialHash.ReadLexical(Make("a\\b.lua"));C(aliasA.ScriptField.RawBytesHex!=aliasB.ScriptField.RawBytesHex&&aliasA.ScriptField.InitialTemplateBitsIfProducerReached==aliasB.ScriptField.InitialTemplateBitsIfProducerReached,"byte folding not identity deduplication");
void Reject(Action action,string label){bool bad=false;try{action();}catch(Exception e)when(e is InvalidDataException or ArgumentNullException){bad=true;}C(bad,label);}
foreach(var raw in new[]{"x\0y","x\ty","x\ry","x\ny","😀",new string('a',4097),new string('中',2049)})Reject(()=>SourceMonsterScriptInitialHash.ReadLexical(Make(raw)),"reject outside exact bounded cell domain");
var wrong=Make("script");var fields=wrong.Fields.ToArray();fields[52]=fields[52]with{Header="BodyRadius"};Reject(()=>SourceMonsterScriptInitialHash.ReadLexical(wrong with{Fields=fields}),"reject wrong header");fields=wrong.Fields.ToArray();fields[52]=fields[52]with{ColumnIndex=53};Reject(()=>SourceMonsterScriptInitialHash.ReadLexical(wrong with{Fields=fields}),"reject wrong index");
Reject(()=>SourceMonsterScriptInitialHash.ReadTemplate(catalog,"not-a-template-row"),"unknown exact template rejected");
// A direct tail descriptor accepts distinct reads and bases its gate on hash bits, not text or AI.
C(!new SourceMonsterScriptOnCreateCall(0,123).HashGatePassesIfSeedUnchanged&&new SourceMonsterScriptOnCreateCall(1,0).HashGatePassesIfSeedUnchanged,"independent gate versus reread operands");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,sourceRows,rawNonempty,namedNonempty,ai32,excludedNonempty,distinctNamedReferences=paths.Count,nonAi32Rows=exceptions,truncated,syntheticByteCases=cases.Length,syntheticNameCases=6,negativeCases=10,completeSourceEncodingRoundTrip=true,projectionSha256=Sha(Encoding.UTF8.GetBytes(digest.ToString())),componentOnly=typeof(SourceMonsterScriptInitialHash).Assembly!=typeof(SourceMonsterConfiguration).Assembly,runtimeEnabled=false,originalExecuted=false,scope="one authenticated authored script field plus conditional initial hash/call metadata only"},new JsonSerializerOptions{WriteIndented=true}));
