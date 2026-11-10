using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business.Inventory;
int checks=0;
void Check(bool condition,string message){if(!condition)throw new Exception(message);Console.WriteLine($"PASS {++checks} {message}");}
string key=NewMobileItemDirectory.Prefix+1009;
foreach(var entry in NewMobileItemDirectory.Entries.Values){
 string raw=NewMobileItemDirectory.Prefix+entry.ItemTypeId;
 foreach(string prefix in new[]{"#","物品:","物品：","id:"})Check(NewInventoryLocalQuery.Matches(raw,1,prefix+entry.ItemTypeId),"verified exact "+prefix+entry.ItemTypeId);
 Check(!NewInventoryLocalQuery.Matches(raw,1,"#"+(entry.ItemTypeId+1000000)),"different prototype rejected "+entry.ItemTypeId);
}
foreach(string query in new[]{"#","物品:","物品：","id:","#0","#-1009","#+1009","#1009x","#1009 1","# 1009","#１009","#١٠٠٩","#4294967296","#99999999999999999999","物品:0","物品：-1","id:1.0","id:0x3f1"})
 Check(!NewInventoryLocalQuery.Matches(key,1,query),"invalid reserved query no fallback "+query);
Check(NewInventoryLocalQuery.Matches(key,1," ID:1009 "),"outer trim and ASCII prefix case");
Check(NewInventoryLocalQuery.Matches(key,1,"#01009"),"decimal leading zero query normalizes number, not raw key");
Check(!NewInventoryLocalQuery.Matches("opaque#1009",1,"#1009"),"opaque key substring not prototype");
Check(!NewInventoryLocalQuery.Matches(NewMobileItemDirectory.Prefix+"01009",1,"#1009"),"noncanonical raw key not inferred");
Check(!NewInventoryLocalQuery.Matches(NewMobileItemDirectory.Prefix+"4294967295",1,"#4294967295"),"valid uint but absent source unknown");
Check(!NewInventoryLocalQuery.Matches(NewMobileItemDirectory.Prefix+"11009",1,"#1009"),"suffix collision not exact");
var rows=NewMobileItemDirectory.Entries.Keys.Select(id=>(Key:NewMobileItemDirectory.Prefix+id,Quantity:1)).Append((Key:"opaque1009",Quantity:3)).ToArray();
var before=rows.ToArray();
foreach(string q in new[]{"1009","100","杖","判官笔","NEW-mobile-item","opaque",""," 1009 "}){
 var expected=rows.Where(x=>x.Key.Contains(q.Trim(),StringComparison.OrdinalIgnoreCase)||NewConfiguredInventoryItemProjection.FromConfirmedRow(x.Key,x.Quantity).DisplayName.Contains(q.Trim(),StringComparison.OrdinalIgnoreCase)).ToArray();
 Check(rows.Where(x=>NewInventoryLocalQuery.Matches(x.Key,x.Quantity,q)).SequenceEqual(expected),"ordinary query unchanged "+q);
}
Check(rows.Where(x=>NewInventoryLocalQuery.Matches(x.Key,x.Quantity,"#1009")).Select(x=>x.Key).SequenceEqual(new[]{key}),"only exact source row");
Check(rows.SequenceEqual(before),"confirmed row sequence and quantities unchanged");
Console.WriteLine("EXACT_PROTOTYPE_QUERY_PASS "+checks);
