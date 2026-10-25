using Jianxia2.BusinessHost;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
int checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
const string tableHash="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47";byte[] bytes=File.ReadAllBytes(args[0]);Check(Hash(bytes)==tableHash,"original table pin");Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);var rows=gbk.GetString(bytes).Split("\r\n");string root=Path.GetFullPath(args[1]);
var catalog=SourceMonsterConfiguration.Load(new(Path.Combine(root,"source-monster-authoring/manifest.json"),"148cbf3fdc0df715fa1353407b3542b135065af55ea112dc336c4447a6b8ce1d",Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.json.gz"),Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.receipt.json"),"7246f7f2a5a516aa672bdcaf5bc7aecf88b5fde70f7b466ba35134e7004b0468"));
Check(typeof(SourceMonsterScriptInitialHash).Assembly==typeof(SourceMonsterConfiguration).Assembly,"producer actually integrated into Host, not recompiled checker component");var selected=new List<object>();
foreach(int line in new[]{2,48,4277,4396,4870,4871})
{
 var cells=rows[line-1].Split('\t');string key=$"npcs:{tableHash}:{line}:{Hash(gbk.GetBytes(rows[line-1]))}";var result=SourceMonsterScriptInitialHash.ReadTemplate(catalog,key);var f=result.ScriptField;var call=result.OnCreateCall;
 Check(result.ImportedRowOwnershipChecked&&result.SourceRowId==key,"exact owned template");
 Check(f.Field.ColumnIndex==52&&f.Field.Header=="行为树脚本"&&f.Field.RawValue==cells[52]&&f.RawBytesHex==Convert.ToHexString(gbk.GetBytes(cells[52])).ToLowerInvariant(),"exact authored bytes and index");
 Check(f.MaximumPayloadBytes==79&&f.GetterCapacityBytes==80&&f.TemplateOffset==0x154&&f.TemplateStorageBits==32,"copy width and initial DWORD");
 Check(call.GateReadPc==0x5ae399&&call.ArgumentRereadPc==0x5ae3b5&&call.HashGatePassesIfSeedUnchanged==(f.InitialTemplateBitsIfProducerReached!=0),"separate conditional reads and hash gate");
 Check(call.CallbackLiteral=="OnCreate"&&call.FormatLiteral=="d"&&call.ActorArgumentOffset==12&&call.ActualActorArgumentBits is null&&call.R8dConstant==0,"exact static call operands with unknown actual actor");
 Check(!result.RuntimeEnabled&&!result.OriginalTemplateLoadingEstablished&&!result.CurrentActorStateAvailable&&!result.ScriptContentOrResolutionAvailable&&!result.NaturalAiEligibilityEstablished&&!result.ModelMappingAvailable&&!call.ActualTemplateReadsAvailable&&!call.LookupResultAvailable&&!call.RegistrationOrExecutionAvailable&&!call.CallOutcomeAvailable,"scope boundaries survive Host integration");
 if(line==2)Check(!result.PassesNamePreludeOnly&&result.NamePreludeStatus==SourceMonsterScriptNamePreludeStatus.EmptyNameSkipped&&result.InitialTemplateBitsIfNamePreludePasses is null&&f.HashCallIfProducerReached,"descriptive field retained but name prelude excludes source row");
 if(line==48)Check(result.PassesNamePreludeOnly&&f.EmptyDefaultFallback&&!f.HashCallIfProducerReached&&f.InitialTemplateBitsIfProducerReached==0&&!call.HashGatePassesIfSeedUnchanged,"blank direct zero differs from a hash call");
 if(line is 4277 or 4396)Check(result.PassesNamePreludeOnly&&f.HashCallIfProducerReached&&call.HashGatePassesIfSeedUnchanged&&cells[23]==(line==4277?"32":"2"),"AI32 and AI2 both retain nonempty hash, no invented AI32 gate");
 if(line is 4870 or 4871)Check(catalog.TemplateHeaders[47]=="BodyRadius"&&cells[47]==(line==4870?"463":"25600")&&f.Field.ColumnIndex==52&&!result.ModelMappingAvailable,"schema warning not a radius mapping or off-by-one repair");
 selected.Add(new{line,key,result});
}
var map=catalog.Maps.OrderBy(x=>x.Key).First(x=>x.Value.Placements.Count>0);var placement=map.Value.Placements[0];var options=new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,Converters={new JsonStringEnumConverter()},WriteIndented=true,MaxDepth=64};
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,selected,placement=new{mapId=map.Key,originKey=placement.OriginKey},integratedHostProducer=true,scope="selected actual Host immutable reader outputs only; no actor argument substitution, lookup, Lua, natural AI, radius or gameplay",runtimeEnabled=false},options));
