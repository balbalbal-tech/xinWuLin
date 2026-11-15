global using System;
global using System.Linq;
global using System.Collections.Generic;
using Jianxia2.Shared;
using Jianxia2.Client.UI;
internal static class Program
{
 static void Check(bool ok,string name){if(!ok)throw new Exception(name);}
 static StarterStoryItemState Item(long id,int cell,int slot,string name)=>new(id,1,0,0,0,name,1,cell,slot,1,1,"");
 static void Main()
 {
  var bag=Item(1,7,0,"同名装备");var early=Item(2,2,0,"同名装备");var weapon=Item(3,-1,2,"同名装备");var cap=Item(4,-1,16,"同名装备");
  StarterStoryItemState[] items=[cap,bag,weapon,early];
  var found=StarterBagSearch.Matches(items,"同名");Check(found.Length==2&&ReferenceEquals(found[0],early)&&ReferenceEquals(found[1],bag),"bag order and exact objects");
  found=StarterBagSearch.Matches(items,"同名",StarterBagSearch.Scope.Equipped);Check(found.Length==2&&ReferenceEquals(found[0],weapon)&&ReferenceEquals(found[1],cap),"equipped slot order and exact objects");
  Check(StarterBagSearch.Matches(items,"#4").Length==0&&ReferenceEquals(StarterBagSearch.Matches(items,"#4",StarterBagSearch.Scope.Equipped).Single(),cap),"id scoped");
  Check(StarterBagSearch.Matches(items," ",StarterBagSearch.Scope.Equipped).Length==0&&StarterBagSearch.Matches(items,"不存在",StarterBagSearch.Scope.Equipped).Length==0,"empty and no match");
  Check(StarterBagSearch.Matches([weapon,weapon with {InstanceId=9}],"同名",StarterBagSearch.Scope.Equipped).Length==0&&StarterBagSearch.Matches([cap with {BagCell=0}],"同名",StarterBagSearch.Scope.Equipped).Length==0,"duplicate slot and malformed location rejected");
  Check(StarterBagSearch.Matches(items,"同名",(StarterBagSearch.Scope)99).Length==0&&bag.BagCell==7&&cap.EquipmentSlot==16&&ReferenceEquals(items[0],cap),"invalid scope and original snapshot unchanged");
  Console.WriteLine("PASS 6 local search groups; synthetic DTOs only, no UI, authorization, Host or inventory mutation.");
 }
}
