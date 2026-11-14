using System;
using System.Linq;
using Jianxia2.Shared;
using Jianxia2.Client.UI;
static class Program
{
 static void Need(bool ok,string message){if(!ok)throw new Exception(message);}
 static StarterStoryItemState Item(long id,string name,int cell)=>new(id,1,1,0,1,name,1,cell,0,0,1,"source");
 static void Main()
 {
  var items=new[]{Item(2,"绷带",63),Item(1,"绷带",0),Item(3,"窝头",30),Item(4,"Wood",59),Item(5,"佩戴物",-1) with{EquipmentSlot=2}};
  Need(StarterBagSearch.Matches(items," 绷 ").Select(x=>x.InstanceId).SequenceEqual(new long[]{1,2}),"names in real cell order");
  Need(StarterBagSearch.Matches(items,"#2").Single().BagCell==63,"exact instance");
  Need(StarterBagSearch.Matches(items,"wood").Single().InstanceId==4,"ordinal ignorecase");
  foreach(string q in new[]{"","#","#-1","#0","#2x","#9999999999999999999999999",new string('a',65),"佩戴"})Need(StarterBagSearch.Matches(items,q).Length==0,"invalid or nonbag");
  Need(StarterBagSearch.Matches(new[]{items[0],items[0]},"绷").Length==0,"duplicate identity");
  Need(StarterBagSearch.Matches(new[]{items[0],items[1] with{BagCell=63}},"绷").Length==0,"duplicate slot");
  Need(StarterBagSearch.Matches(new[]{items[0] with{BagCell=64}},"绷").Length==0,"out of range");
  Need(StarterBagSearch.Matches(new[]{Item(9,"绷带",0)},"#2").Length==0,"removed old ID never replaced by same name");
  Need(items[0].BagCell==63&&items[1].BagCell==0,"no relocation");
  Console.WriteLine("PASS name/exact ID search, real-cell ordering, invalid inputs and ambiguous inventory rejection; no UI runtime");
 }
}
