using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business.Inventory;
int count=0;
void Check(bool ok,string name){if(!ok)throw new Exception("FAIL "+name);Console.WriteLine($"PASS {++count} {name}");}
using var items=JsonDocument.Parse(File.ReadAllText(args[0]));
using var columns=JsonDocument.Parse(File.ReadAllText(args[1]));
var table=columns.RootElement.EnumerateArray().ToDictionary(x=>x.GetProperty("id").GetUInt32(),x=>x.GetProperty("attachtype").GetUInt32());
Check(table.Count==57,"actual table count");
int weapons=0,secondary=0,mounts=0,none=0;
foreach(var row in items.RootElement.EnumerateArray())
{
 var n=row.GetProperty("native");uint id=n.GetProperty("itemTypeID").GetUInt32(),c=n.GetProperty("itemClass").GetUInt32(),s=n.GetProperty("itemSubClass").GetUInt32(),third=n.GetProperty("item3rdClass").GetUInt32();
 Check(NewMobileItemDirectory.Entries.TryGetValue(id,out var entry)&&entry.Metadata is{} m&&m.Class==c&&m.SubClass==s&&m.ThirdClass==third,$"{id} actual metadata identity");
 uint[] keys={c*100000+s*1000+third,c*100000+s*1000,c*100000};uint slot=0;foreach(uint k in keys)if(table.TryGetValue(k,out slot))break;
 string expected=slot switch{11=>"原版槽位：武器（仅来源元数据，不代表当前可装备）。",12=>"原版槽位：副武器（仅来源元数据，不代表当前可装备）。",24=>"原版槽位：坐骑（仅来源元数据，不代表当前可装备）。",0=>"原版槽位：此来源分类未映射装备部位；不推断当前使用方式。",_=>throw new Exception("unexpected slot")};
 Check(NewInventoryOriginalSlotProjection.Describe(NewMobileItemDirectory.Prefix+id)==expected,$"{id} actual fallback projection");
 if(slot==11)weapons++;else if(slot==12)secondary++;else if(slot==24)mounts++;else none++;
}
Check(weapons==16&&secondary==5&&mounts==1&&none==3,"22 source attachments and 3 unmapped");
Check(!table.ContainsKey(403002)&&table[403000]==12,"34801 original subclass fallback");
foreach(string? key in new string?[]{null,"","1009","NEW-mobile-item-v1:01009","NEW-mobile-item-v1:999999","NEW-mobile-item-v1:1009 ","new-mobile-item-v1:1009","NEW-mobile-item-v1:-1","NEW-mobile-item-v1:4294967296"})
 Check(NewInventoryOriginalSlotProjection.Describe(key)=="原版槽位：暂无已核验资料，不推测。","opaque/unverified key is not slot authority "+key);
Check(NewInventoryOriginalSlotProjection.Describe("NEW-mobile-item-v1:1005").Contains("：武器"),"hand named weapon not armor from name");
Check(NewInventoryOriginalSlotProjection.Describe("NEW-mobile-item-v1:34925").Contains("：副武器"),"sword named item follows actual class4 column");
Check(NewInventoryOriginalSlotProjection.Describe("NEW-mobile-item-v1:34546").Contains("未映射"),"food description grants no action");
Console.WriteLine($"SOURCE_SLOT_PASS {count}; metadata only; no native rendering or equipment permission test");
