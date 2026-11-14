using Jianxia2.Shared;using Jianxia2.Client.Business;
static class Checks {static void Main(){
 StarterStoryTaskState T(int id,bool active=false,bool done=false)=>new(id,"Task","a","b",active,done,false,false,false,"","",Array.Empty<string>(),Array.Empty<string>());
 StarterStoryState S(params StarterStoryTaskState[] tasks)=>new(1,1,1,1,0,0,10,0,100,0,0,tasks,Array.Empty<StarterStoryItemState>(),0,"","");
 var f=new OrdinaryTaskJournalFilter();var s=S(T(261,true),T(262),T(263,true,true),T(264,true));
 Need(f.Rows(s).Count==4&&f.Select(s)==261,"default all");Need(f.Choose(s,264),"chosen");
 f.SetMode(1);Need(f.Rows(s).Select(t=>t.TaskId).SequenceEqual(new[]{261,264}),"active only");f.Choose(s,264);
 f.SetMode(2);Need(f.Rows(s).Single().TaskId==262,"not accepted not eligibility");f.SetMode(3);Need(f.Rows(s).Single().TaskId==263,"completed wins");
 f.SetMode(1);Need(f.Select(s)==264,"intent per category");var next=S(T(261,true),T(264,true,true));Need(f.Select(next)==0,"missing selected no replacement");
 f.SetMode(0);Need(f.Select(s)==264,"all intent restored");Need(!f.SetMode(8),"invalid filter");f.Reset();Need(f.Mode==OrdinaryJournalFilter.All&&f.Select(s)==261,"owner reset");
 Console.WriteLine("PASS: four filters, explicit selection retention and invalidation");
 }static void Need(bool x,string s){if(!x)throw new Exception(s);}}
