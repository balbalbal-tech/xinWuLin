using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared.ConfiguredWorld;
int count=0;void Check(bool value,string name){if(!value)throw new Exception(name);Console.WriteLine("PASS "+name);count++;}
foreach(var entry in NewMobileItemDirectory.Entries.Values)
{
 var key=NewMobileItemDirectory.Prefix+entry.ItemTypeId;var view=NewConfiguredInventoryItemProjection.FromConfirmedRow(key,7);
 Check(view.RawKey==key&&view.Quantity==7&&view.DisplayName==entry.Metadata!.Name&&view.ItemTypeId==entry.ItemTypeId&&ReferenceEquals(view.Icon,entry.Icon)&&view.HasVerifiedDirectoryEntry,"exact source directory "+entry.ItemTypeId);
}
foreach(string key in new[]{"31509","NEW-mobile-item-v1:031509","NEW-mobile-item-v1:999999","new-mobile-item-v1:31509","NEW-mobile-item-v1:３１５０９","[url=unsafe]原键[/url]","1/2/31509"})
{
 var view=NewConfiguredInventoryItemProjection.FromConfirmedRow(key,2);Check(view.RawKey==key&&view.DisplayName==key&&view.Quantity==2&&!view.HasVerifiedDirectoryEntry&&view.Icon is null,"opaque unchanged "+key);
}
var many=NewConfiguredInventoryItemProjection.FromConfirmedRow("NEW-mobile-item-v1:1001",1234);Check(many.Quantity==1234&&many.PlainLabel.EndsWith("× 1234"),"aggregate quantity not split or clamped to stack1");
var zeroStack=NewConfiguredInventoryItemProjection.FromConfirmedRow("NEW-mobile-item-v1:34901",3);Check(zeroStack.Quantity==3&&zeroStack.SourceDescription.Contains("源叠加字段 0"),"source zero stack not invented capacity");
var a=NewConfiguredInventoryItemProjection.FromConfirmedRow("NEW-mobile-item-v1:1011",1);var b=NewConfiguredInventoryItemProjection.FromConfirmedRow("NEW-mobile-item-v1:1084",1);Check(a.DisplayName==b.DisplayName&&a.RawKey!=b.RawKey&&a.ItemTypeId!=b.ItemTypeId,"same name variant IDs remain distinct");
foreach(var pair in new[]{("",1),(new string('x',129),1),("bad\nkey",1),("key",0),("key",-1)})
{
 bool reject=false;try{NewConfiguredInventoryItemProjection.FromConfirmedRow(pair.Item1,pair.Item2);}catch(InvalidDataException){reject=true;}Check(reject,"invalid confirmed row rejected "+count);
}
Check(count==40,"predeclared forty checks before count gate");
if(count!=41)throw new Exception("expected41");Console.WriteLine("RESULT 41 PASS; pure presentation only, no inventory grants or View/Main");
