using Jianxia2.Shared;
using Jianxia2.Client.Business;
static class Program
{
 static void Need(bool ok,string name){if(!ok)throw new Exception(name);}
 static OrdinaryCraftingState State(int stamina,int recipe=2)
 {
  OrdinaryCraftingOffer Offer(int id)=>new(OrdinaryCraftingDefinitions.Recipe(id),stamina>=OrdinaryCraftingDefinitions.Recipe(id).StaminaCost,stamina>=OrdinaryCraftingDefinitions.Recipe(id).StaminaCost?"":"craft_stamina_insufficient");
  var one=Offer(1);var s=new OrdinaryCraftingState(1,1,1,1,true,OrdinaryCraftingDefinitions.Policy,2,stamina,100,0,stamina,one.CanStart,one.Code,one.Recipe,null,null,new[]{one,Offer(2)});
  return OrdinaryCraftingDefinitions.Select(s,recipe)!;
 }
 static void Main()
 {
  Need(OrdinaryCraftingQueue.SelectionLimit(State(20))==2,"bandage budget");
  Need(OrdinaryCraftingQueue.SelectionLimit(State(19))==1,"floor budget");
  Need(OrdinaryCraftingQueue.SelectionLimit(State(20,1))==10,"loaf unchanged");
  Need(OrdinaryCraftingQueue.SelectionLimit(State(100))==10,"ceiling");
  Need(OrdinaryCraftingQueue.SelectionLimit(State(9))==0,"insufficient");
  Need(OrdinaryCraftingQueue.SelectionLimit(State(20) with{PolicyVersion=1})==0,"unknown");
  Need(!new OrdinaryCraftingQueue().Begin(3,State(20),0),"overbudget refuses before send");
  var q=new OrdinaryCraftingQueue();Need(q.Begin(2,State(20),0)&&q.Submitted("a",State(20),1),"bounded begin");
  var receipt=new OrdinaryCraftingReceipt("a","completed","",11,2);
  var done=State(10) with{ActorRevision=3,PlayerRevision=3,LastReceipt=receipt};
  q.Observe(done,true,true,2);Need(q.Active&&q.Requested==2&&q.Completed==1&&q.Ready,"do not shrink running intent");
  Need(q.Submitted("b",done,3),"remaining one allowed");
  q.Observe(State(0) with{ActorRevision=5,PlayerRevision=5,LastReceipt=new("b","completed","",12,2)},true,true,4);
  Need(!q.Active&&q.Completed==2,"both complete");
  Console.WriteLine("PASS: stamina selection bounds, unknown/overbudget rejection, unchanged two-item receipt chain");
 }
}
