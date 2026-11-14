using Jianxia2.Shared;
using Jianxia2.Client.Business;
static class Program
{
 static void Need(bool b,string n){if(!b)throw new Exception(n);}
 static void Main()
 {
  var one=OrdinaryCraftingDefinitions.Recipe(1);var two=OrdinaryCraftingDefinitions.Recipe(2);
  var craft=new OrdinaryCraftingState(7,1,20,20,true,OrdinaryCraftingDefinitions.Policy,2,80,100,0,80,true,"",one,null,new("done","completed","",42,2),new[]{new OrdinaryCraftingOffer(one,true,""),new OrdinaryCraftingOffer(two,true,"")});
  var locator=OrdinaryCraftingProductLocation.From(craft)!;Need(locator is not null,"confirmed receipt");
  var item=new StarterStoryItemState(42,1,1,0,1,"绷带",1,63,0,0,1,OrdinaryCraftingProductLocation.Source);
  var state=new StarterStoryState(7,1,20,1,0,0,63,0,1000,0,0,Array.Empty<StarterStoryTaskState>(),new[]{item},0,"source","policy");
  Need(locator!.Find(state)==item&&OrdinaryCraftingProductLocation.Page(item.BagCell)==1,"exact cell64");
  Need(locator.Find(state with{CharacterId=8}) is null&&locator.Find(state with{Generation=2}) is null&&locator.Find(state with{Revision=19}) is null,"owner revision");
  foreach(var bad in new[]{item with{InstanceId=43},item with{Generation=2},item with{Quantity=2},item with{SourceCatalogSha256="wrong"},item with{Particular=2},item with{BagCell=-1},item with{EquipmentSlot=2}})
    Need(locator.Find(state with{Items=new[]{bad}}) is null,"identity fail closed");
  Need(locator.Find(state with{Items=new[]{item,item}}) is null,"duplicate instance");
  Need(locator.Find(state with{Items=new[]{item,item with{InstanceId=43}}}) is null,"duplicate slot");
  Need(locator.Find(state with{Items=Array.Empty<StarterStoryItemState>()}) is null,"gone no template fallback");
  Need(OrdinaryCraftingProductLocation.From(craft with{LastReceipt=new("cancel","cancelled","craft_cancelled",0,2)}) is null,"cancel no intent");
  Need(OrdinaryCraftingProductLocation.From(craft with{PolicyVersion=1}) is null,"unknown policy");
  Need(OrdinaryCraftingProductLocation.Page(29)==0&&OrdinaryCraftingProductLocation.Page(30)==0&&OrdinaryCraftingProductLocation.Page(59)==0&&OrdinaryCraftingProductLocation.Page(60)==1,"page boundaries");
  Console.WriteLine("PASS: exact product/owner/revision, wrong identity and missing-product rejection, page boundaries; no UI/controller runtime");
 }
}
