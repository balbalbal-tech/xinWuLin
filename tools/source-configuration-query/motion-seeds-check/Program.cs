using Jianxia2.BusinessHost;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
int checks=0;void Check(bool ok,string reason){checks++;if(!ok)throw new Exception(reason);}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
string root=Path.GetFullPath(args[0]);const string sha="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47";
var bytes=File.ReadAllBytes(Path.Combine(root,"server-business/Online/CombatTestMap/Resources/npcs.original.txt"));Check(Hash(bytes)==sha,"exact source table");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);var rows=gbk.GetString(bytes).Split("\r\n");
string config=Path.Combine(root,"config");var catalog=SourceMonsterConfiguration.Load(new(Path.Combine(config,"source-monster-authoring/manifest.json"),"148cbf3fdc0df715fa1353407b3542b135065af55ea112dc336c4447a6b8ce1d",Path.Combine(config,"source-monster-unlinked/unlinked-components.v1.json.gz"),Path.Combine(config,"source-monster-unlinked/unlinked-components.v1.receipt.json"),"7246f7f2a5a516aa672bdcaf5bc7aecf88b5fde70f7b466ba35134e7004b0468"));
var selected=new List<object>();
foreach(int line in new[]{2,9,13,3340,4803})
{
 string key=$"npcs:{sha}:{line}:{Hash(gbk.GetBytes(rows[line-1]))}";var result=SourceMonsterMotionSeeds.ReadTemplate(catalog,key);
 Check(result.ImportedRowOwnershipChecked&&result.SourceRowId==key,"exact owned row");
 Check(result.Fields.Count==4&&result.Fields.Select(f=>f.ActorOffset).SequenceEqual(new[]{0xd5,0x18ba,0x18be,0x18bc}),"source order and distinct actor offsets");
 Check(!result.RuntimeEnabled&&!result.CurrentActorValuesAvailable&&!result.CurrentActorKindAvailable&&!result.KindFiveGlobalValuesAvailable&&!result.TimingConversionAvailable&&!result.AnimationBindingAvailable&&!result.OriginalTemplateLoadingEstablished,"boundaries retained");
 Check(result.KindFiveGlobalBoundaries.All(x=>x.Value is null),"globals not invented");
 Check(result.NonFiveKindMovementArguments.All(x=>x.ValueIfNonFiveKindAndCopiedByteUnchanged==result.MovementSpeed.SignedSourceByte&&x.Condition.Contains("each_actual_actor_d5_read",StringComparison.Ordinal)),"explicit conditional read assumptions");
 selected.Add(new{line,key,result});
}
// Placement remains a separate keyed domain; provide one owned placement solely for old-view parity.
var map=catalog.Maps.OrderBy(x=>x.Key).First(x=>x.Value.Placements.Count>0);var placement=map.Value.Placements[0];
var json=new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,Converters={new JsonStringEnumConverter()},WriteIndented=true,MaxDepth=64};
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,selected,placement=new{mapId=map.Key,originKey=placement.OriginKey},scope="selected direct immutable API outputs only; no actor, globals, original GS/Lua, Host startup or gameplay",runtimeEnabled=false},json));
