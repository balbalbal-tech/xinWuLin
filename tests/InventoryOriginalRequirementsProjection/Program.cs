using System.Text.Json;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared.ConfiguredWorld;
int count=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine($"PASS {++count} {label}");}
using var doc=JsonDocument.Parse(File.ReadAllText(args[0]));int nonzero=0;
foreach(var item in doc.RootElement.EnumerateArray()){
 var n=item.GetProperty("native");uint id=n.GetProperty("itemTypeID").GetUInt32();string key=NewMobileItemDirectory.Prefix+id;
 var r=NewInventoryOriginalRequirementsProjection.Resolve(key);
 Check(r==new NewOriginalItemRequirements(n.GetProperty("itemReqLevel").GetUInt32(),n.GetProperty("itemReqGender").GetUInt32(),n.GetProperty("itemReqSect").GetUInt32(),n.GetProperty("itemReqCareer").GetUInt32(),n.GetProperty("itemReqSizeID").GetUInt32(),n.GetProperty("itemReqQuestID").GetUInt32()),$"{id} six exact original fields");
 Check(NewInventoryOriginalRequirementsProjection.Describe(key).Contains("不判断当前使用或装备资格"),$"{id} not authority");if(r!.Career!=0)nonzero++;
}
Check(nonzero==4,"four nonzero original careers");
Check(NewInventoryOriginalRequirementsProjection.SourceCareer(2097152).Contains("位21=cuiyanwuxian"),"source bit21");
Check(NewInventoryOriginalRequirementsProjection.SourceCareer(4194304).Contains("位22=cuiyanlingnv"),"source bit22");
Check(NewInventoryOriginalRequirementsProjection.SourceCareer(8192).Contains("位13=kunlunjianzun"),"source bit13");
var multi=NewInventoryOriginalRequirementsProjection.SourceCareer(2097152|8192);Check(multi.Contains("位21=cuiyanwuxian")&&multi.Contains("位13=kunlunjianzun"),"multiple source bits not collapsed");
Check(NewInventoryOriginalRequirementsProjection.SourceCareer(1u<<31).Contains("位31=未核验枚举"),"unknown bit preserved not fabricated");
Check(NewInventoryOriginalRequirementsProjection.SourceCareer(0).Contains("不表示当前无限制"),"zero not current unrestricted permission");
foreach(string? key in new string?[]{null,"1009","NEW-mobile-item-v1:01009","NEW-mobile-item-v1:999999"})Check(NewInventoryOriginalRequirementsProjection.Resolve(key)is null,"opaque key no metadata");
Console.WriteLine($"REQUIREMENTS_PASS {count}; source metadata only; no native UI or permission test");
