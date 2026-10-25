using Jianxia2.BusinessHost;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
int checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
const string tableHash="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47";byte[] bytes=File.ReadAllBytes(args[0]);Check(Hash(bytes)==tableHash,"original table pin");Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);var rows=gbk.GetString(bytes).Split("\r\n");string root=Path.GetFullPath(args[1]);
var catalog=SourceMonsterConfiguration.Load(new(Path.Combine(root,"source-monster-authoring/manifest.json"),"148cbf3fdc0df715fa1353407b3542b135065af55ea112dc336c4447a6b8ce1d",Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.json.gz"),Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.receipt.json"),"7246f7f2a5a516aa672bdcaf5bc7aecf88b5fde70f7b466ba35134e7004b0468"));
Check(typeof(SourceMonsterLifecycleSeeds).Assembly==typeof(SourceMonsterConfiguration).Assembly,"new producer really integrated into actual Host, not checker component copy");var selected=new List<object>();
foreach(int line in new[]{2,13,1412,4870,4871})
{
 var cells=rows[line-1].Split('\t');string key=$"npcs:{tableHash}:{line}:{Hash(gbk.GetBytes(rows[line-1]))}";var result=SourceMonsterLifecycleSeeds.ReadTemplate(catalog,key);
 Check(result.ImportedRowOwnershipChecked&&result.SourceRowId==key,"exact owned template");Check(result.Fields.Count==2&&result.Fields.All(f=>f.TemplateStorageBits==32&&f.ActorStorageBits==32),"full DWORDs");
 Check(result.RespawnDuration.EmptyCellDefault==0&&result.HpRegenerationSetting.EmptyCellDefault==1,"distinct declared defaults");
 Check(!result.RuntimeEnabled&&!result.CurrentActorValuesAvailable&&!result.OriginalTemplateLoadingEstablished&&!result.RegenerationBehaviorAvailable&&!result.RespawnScheduleAvailable&&!result.TimingConversionAvailable,"current state/scheduling boundaries");
 foreach(var f in result.Fields)Check(f.DefaultApplied==(f.Field.RawValue.Length==0)&&f.ActorBitsIfSeedUnchanged==f.StoredTemplateBits,"empty-only default and conditional bits");
 if(line==2)Check(result.RespawnDuration.GetterInteger==0&&result.HpRegenerationSetting.GetterInteger==1&&result.Fields.All(f=>f.ParsedNonemptyInteger is null),"blank defaults not parsed data");
 if(line==1412)Check(result.HpRegenerationSetting.GetterInteger==0&&!result.HpRegenerationSetting.DefaultApplied,"authored0 not default1");
 if(line is 4870 or 4871)Check(result.HpRegenerationSetting.GetterInteger==(line==4870?58:90),"58/90 not normalized");
 selected.Add(new{line,key,result});
}
var map=catalog.Maps.OrderBy(x=>x.Key).First(x=>x.Value.Placements.Count>0);var placement=map.Value.Placements[0];var options=new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,Converters={new JsonStringEnumConverter()},WriteIndented=true,MaxDepth=64};
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,selected,placement=new{mapId=map.Key,originKey=placement.OriginKey},integratedHostProducer=true,scope="selected actual Host immutable reader outputs only; no actor, HP calculation, scheduler, original execution or gameplay",runtimeEnabled=false},options));
