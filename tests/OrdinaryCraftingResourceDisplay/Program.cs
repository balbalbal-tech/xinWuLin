using Jianxia2.Shared;using Jianxia2.Client.Business;using Jianxia2.Client.UI;
static class Program {
static void Need(bool ok,string n){if(!ok)throw new Exception(n);}
 static OrdinaryCraftingState State(int stamina,int recipe=2)
 {
  OrdinaryCraftingOffer Offer(int id)=>new(OrdinaryCraftingDefinitions.Recipe(id),stamina>=OrdinaryCraftingDefinitions.Recipe(id).StaminaCost,stamina>=OrdinaryCraftingDefinitions.Recipe(id).StaminaCost?"":"craft_stamina_insufficient");
  var one=Offer(1);var s=new OrdinaryCraftingState(1,1,1,1,true,OrdinaryCraftingDefinitions.Policy,2,stamina,100,0,stamina,one.CanStart,one.Code,one.Recipe,null,null,new[]{one,Offer(2)});
  return OrdinaryCraftingDefinitions.Select(s,recipe)!;
 }
static void Main(){
var s=State(20);var receipt=new OrdinaryCraftingReceipt("a","completed","",11,2);s=s with{LastReceipt=receipt};
var ready=OrdinaryCraftingResourceDisplay.From(s,false,true,2);Need(ready.Confirmed&&ready.Stamina=="20/100"&&ready.Fill==.2&&ready.KnownLevel=="1级","confirmed display");
foreach(var v in new[]{OrdinaryCraftingResourceDisplay.From(s,true,true,2),OrdinaryCraftingResourceDisplay.From(s,false,false,2),OrdinaryCraftingResourceDisplay.From(null,false,true,2),OrdinaryCraftingResourceDisplay.From(s with{PolicyVersion=1},false,true,2),OrdinaryCraftingResourceDisplay.From(s,false,true,1)})Need(!v.Confirmed&&v.Stamina=="—/—"&&v.Fill==0&&v.Experience=="经验 待确认"&&v.KnownLevel=="—","withdraw uncertain resources");
Need(ReferenceEquals(s.LastReceipt,receipt)&&s.AvailableStamina==20,"history and snapshot not mutated");
var pending=s with{Pending=new("b",1,3001,2),ReservedStamina=10,CanStart=false,Offers=s.Offers!.Select(o=>o with{CanStart=false}).ToArray()};
Need(OrdinaryCraftingResourceDisplay.From(pending,false,true,2).Confirmed,"confirmed server pending is not UI busy");
var q=new OrdinaryCraftingQueue();Need(q.Begin(2,s,0)&&q.Submitted("b",s,1),"queue started");
_ = OrdinaryCraftingResourceDisplay.From(s,true,true,2);Need(q.Active&&q.Requested==2&&q.Completed==0,"presentation does not cancel/change queue");
Console.WriteLine("PASS: confirmed/uncertain resources, recipe identity, server pending, history and queue preserved");}}
