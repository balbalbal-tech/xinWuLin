using Jianxia2.Shared;
using Jianxia2.Client.Business;
static class Checks
{
 static void Need(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);}
 static readonly string Id=new('a',32);
 static OrdinaryCraftingState State(long revision,int stamina,bool can,OrdinaryRestState rest)=>new(1,1,revision,revision,true,
  OrdinaryRestDefinitions.Policy,3,stamina,100,0,stamina,can,can?"":"craft_stamina_insufficient",OrdinaryCraftingDefinitions.Recipe(1),null,null,
  new[]{new OrdinaryCraftingOffer(OrdinaryCraftingDefinitions.Recipe(1),can,can?"":"craft_stamina_insufficient"),new OrdinaryCraftingOffer(OrdinaryCraftingDefinitions.Recipe(2),can,can?"":"craft_stamina_insufficient")}){Rest=rest};
 static OrdinaryRestCraftIntent Begin()
 {
  var p=new OrdinaryRestCraftIntent();var rest=new OrdinaryRestState(OrdinaryRestDefinitions.Identity,true,"",false,"rest_not_pending",64,null,null);
  if(!p.Begin(State(3,0,false,rest),new(){RequestId=Id,Generation=1,ExpectedActorRevision=3,ExpectedPlayerRevision=3},0))throw new Exception("valid begin");return p;
 }
 static void Main()
 {
  var pending=State(4,0,false,new(OrdinaryRestDefinitions.Identity,false,"rest_history_or_pending",true,"",63,new(Id,1000,11000),null));
  var done=State(5,20,true,new(OrdinaryRestDefinitions.Identity,true,"",false,"rest_not_pending",63,null,new(Id,"completed","",20,5,5,null)));
  var p=Begin();p.Observe(pending,true,20000);Need(p.Active&&!p.Ready,"local elapsed time cannot complete rest");p.Observe(done,false,20001);Need(!p.Ready,"unsaved or stale projection cannot release");p.Observe(done,true,20002);Need(p.Ready&&p.Consume()&&!p.Consume(),"exact saved final receipt releases at most one craft");
  p=Begin();p.Observe(done with{Rest=done.Rest! with{LastReceipt=done.Rest.LastReceipt! with{RequestId=new string('b',32)}}},true,12000);Need(!p.Active&&!p.Ready,"other receipt cannot release");
  p=Begin();p.Observe(done with{Rest=done.Rest! with{LastReceipt=done.Rest.LastReceipt! with{TerminalActorRevision=4}}},true,12000);Need(!p.Active,"wrong terminal revision cannot release");
  p=Begin();p.Observe(State(5,20,false,done.Rest!),true,12000);Need(!p.Active,"fresh actual recipe refusal stops follow-up");
  p=Begin();p.Stop("local cancel only");p.Observe(done,true,12000);Need(!p.Consume(),"cancelled local intent never resurrects on later completion");
  p=Begin();p.Observe(pending,true,30000);Need(!p.Active,"bounded wait stops without restarting rest");
 }
}
