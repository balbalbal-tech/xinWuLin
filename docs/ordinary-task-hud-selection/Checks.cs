using Jianxia2.Shared;using Jianxia2.Client.Business;
static class Checks {static void Main(){
 var a=new OrdinaryTaskHudSelection();a.ObserveOwner(1,1,100,10025,"session",1);
 StarterStoryTaskState T(int id)=>new(id,"Task"+id,"from","to",true,false,false,false,false,"","",Array.Empty<string>(),Array.Empty<string>());
 StarterStoryState S(long revision,params StarterStoryTaskState[] t)=>new(1,1,revision,1,0,0,10,0,100,0,0,t,Array.Empty<StarterStoryItemState>(),0,"","");
 var s=S(5,T(261),T(262));Need(a.Observe(s)&&a.SelectedTask?.TaskId==261,"default automatic");
 Need(a.Choose(s,262)&&a.SelectedTask?.TaskId==262,"explicit target");
 a.ObserveOwner(1,1,100,10025,"session",50);Need(a.State==s&&a.SelectedTask?.TaskId==262,"movement retains last record");
 var completed=S(6,T(261),T(262) with{Completed=true});Need(a.Observe(completed)&&a.SelectedTask is null&&a.Selection==262,"completion never chooses another");
 Need(!a.Choose(s,261),"old snapshot callback");Need(a.Choose(completed,-1),"cancel");
 var next=S(7,T(261));Need(a.Observe(next)&&a.Selection==-1&&a.SelectedTask is null,"cancel survives refresh");
 Need(a.Choose(next,0)&&a.SelectedTask?.TaskId==261,"explicit automatic");
 a.ObserveOwner(1,1,204,10204,"nextsession",50);Need(a.State is null&&a.Selection==0&&!a.InScope,"map retirement");
 a.ObserveOwner(2,1,100,10025,"other",1);Need(!a.Observe(s),"other owner");
 Console.WriteLine("PASS: explicit/automatic/off, movement history, completion, snapshot and scope retirement");
 }static void Need(bool x,string msg){if(!x)throw new Exception(msg);}}
