using Jianxia2.Shared;using Jianxia2.Client.Business;
static class Checks {static void Main(){
 var t=new StarterStoryTaskState(261,"Task","from","to",true,false,true,false,true,"","",Array.Empty<string>(),Array.Empty<string>());
 var near=new AdventureVisibleNpc("to","NPC","",new Vec3(),0,true,true);
 Check(TaskJournalModel.Contact(t,new[]{near})==near,"exact target");
 Check(TaskJournalModel.Detail(t,new[]{near}).Contains("交谈"),"near talk description");
 Check(TaskJournalModel.Detail(t,new[]{near with{CanContact=false}}).Contains("前往人物"),"far only travel");
 Check(TaskJournalModel.Contact(t with{Completed=true},new[]{near}) is null,"completed no action");
 Check(TaskJournalModel.Contact(t with{TaskId=273,ObjectiveMet=false},new[]{near}) is null,"practice preserved");
 Console.WriteLine("PASS: exact target / near talk / far navigation / completed / practice");
 } static void Check(bool v,string s){if(!v)throw new Exception(s);}}
