using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using Mode=Jianxia2.Client.Business.NewRecordedQuestJournalFilterMode;
static class Program
{
 static int groups;
 static void Assert(bool value,string label){if(!value)throw new Exception(label);}
 static void Group(string name,Action test){test();groups++;Console.WriteLine("CHECK "+name);}
 static string H(char c)=>new(c,64);
 static NewRecordedQuestLogRow Row(uint id,string category)=>new(id,id is 1205 or 1208?"Kill":id is 1206 or 1209?"Guide":"Talk",category,category=="UnsupportedOrUnknown"?-1:category=="Accepted"?0:id is 1205 or 1208?3:1,id is 1205 or 1208?3:1,H('a'),category=="Completed","synthetic confirmed record");
 static void Main()
 {
  Group("cycle_all_unfinished_awaiting_all",()=>{
   var mode=Mode.All;
   foreach(var expected in new[]{Mode.Unfinished,Mode.AwaitingSubmit,Mode.All}){mode=NewRecordedQuestJournalFilter.Next(mode);Assert(mode==expected,"cycle");}
   foreach(var mode2 in Enum.GetValues<Mode>()){Assert(NewRecordedQuestJournalFilter.Label(mode2).Length>0,"label");Assert(!NewRecordedQuestJournalFilter.EmptyDetail(mode2).Contains("当前可提交"),"not authority");}
  });
  Group("exact_categories_no_eligibility",()=>{
   foreach(var c in new string?[]{"Accepted","AwaitingSubmit","Completed","UnsupportedOrUnknown",null,"awaitingsubmit"}){
    Assert(NewRecordedQuestJournalFilter.Includes(Mode.All,c),"all");
    Assert(NewRecordedQuestJournalFilter.Includes(Mode.Unfinished,c)==(c!="Completed"),"unfinished unchanged");
    Assert(NewRecordedQuestJournalFilter.Includes(Mode.AwaitingSubmit,c)==(c=="AwaitingSubmit"),"only recorded category");
   }
  });
  Group("whole_view_cycle_rows_no_actions",()=>{
   var f=new Fixture();var proof=f.Confirm(Row(1204,"Accepted"),Row(1205,"AwaitingSubmit"),Row(1206,"Completed"),Row(1207,"UnsupportedOrUnknown"));
   f.Filter.EmitPressed();Assert(f.Filter.Text=="未完成记录"&&f.Ids.SequenceEqual(new uint[]{1205,1204,1207}),"unfinished");
   f.Filter.EmitPressed();Assert(f.Filter.Text=="待提交记录"&&f.Ids.SequenceEqual(new uint[]{1205}),"awaiting");
   f.Filter.EmitPressed();Assert(f.Filter.Text=="全部记录"&&f.Ids.SequenceEqual(new uint[]{1205,1204,1207,1206}),"all");
   Assert(ReferenceEquals(f.State.Display(f.Context),proof)&&proof.Rows.Length==4&&f.Reads==0&&f.Navigations==0&&f.Dismissals==0,"local only");f.Close();
  });
  Group("selection_fallback_and_stale_rows",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"),Row(1205,"AwaitingSubmit"),Row(1206,"Completed"));
   var oldRow=f.Button("SourceQuestJournalRow1206");oldRow.EmitPressed();Assert(f.Name=="task1206","select completed");
   f.Filter.EmitPressed();Assert(f.Name=="task1205","existing selection fallback");oldRow.EmitPressed();Assert(f.Name=="task1205","row revision rejects stale");
   f.Filter.EmitPressed();Assert(f.Ids.SequenceEqual(new uint[]{1205})&&f.Name=="task1205","preserve visible selected");f.Close();
  });
  Group("empty_filter_not_empty_server_records",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"),Row(1206,"Completed"));f.Filter.EmitPressed();f.Filter.EmitPressed();
   Assert(f.Ids.Length==0&&f.Status=="当前筛选无匹配记录"&&f.Detail.Contains("没有已记录待提交项")&&!f.Detail.Contains("服务器已确认1204–1209范围内没有已记录任务"),"filtered empty");
   Assert(f.State.Display(f.Context)!.Rows.Length==2,"facts retained");f.Filter.EmitPressed();Assert(f.Ids.Length==2,"restore all");f.Close();
  });
  Group("same_owner_refresh_and_category_changes",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"),Row(1205,"AwaitingSubmit"));f.Filter.EmitPressed();f.Filter.EmitPressed();
   var before=f.Filter;f.BeginRead();Assert(before.Disabled&&f.Ids.Length==0,"unconfirmed hidden");before.EmitPressed();Assert(before.Text=="待提交记录","disabled cannot cycle");
   f.Deliver(Row(1204,"AwaitingSubmit"),Row(1205,"Completed"));Assert(f.Filter.Text=="待提交记录"&&f.Ids.SequenceEqual(new uint[]{1204})&&f.Name=="task1204","fresh server category replaces old");f.Close();
  });
  Group("changed_owner_close_reopen_old_callback",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"),Row(1205,"AwaitingSubmit"));f.Filter.EmitPressed();f.Filter.EmitPressed();var old=f.Filter;
   f.Context=f.Context with{ReceiveGeneration=2};f.Present();Assert(!f.View.IsOpen,"changed owner retires");old.EmitPressed();Assert(!f.View.IsOpen&&f.Reads==0,"old callback no effect");
   f.Open();f.Confirm(Row(1204,"Accepted"),Row(1205,"AwaitingSubmit"));Assert(f.Filter.Text=="全部记录","owner reopen default");old.EmitPressed();Assert(f.Filter.Text=="全部记录"&&f.Ids.Length==2,"old generation not new owner");
   var closed=f.Filter;f.Close();f.Open();f.Confirm(Row(1204,"Accepted"));closed.EmitPressed();Assert(f.Filter.Text=="全部记录"&&f.Ids.SequenceEqual(new uint[]{1204}),"close reopen default");f.Close();
  });
  Group("whole_view_retire_and_selection_contract",()=>{
   var selection=new NewRecordedQuestJournalSelection();selection.Present(new uint[]{1205,1204});selection.Select(1204,new uint[]{1205,1204});selection.Present(null);Assert(selection.Selected is null,"pending clear");
   selection.Present(new uint[]{1205,1204});Assert(selection.Selected==1204,"existing remembered selection");
   var f=new Fixture();f.Confirm(Row(1205,"AwaitingSubmit"));f.Filter.EmitPressed();f.Filter.EmitPressed();f.View.Retire();f.Open();f.Confirm();Assert(f.Filter.Text=="全部记录"&&f.Status=="当前没有已记录任务","real Retire reset and confirmed empty");f.Close();
  });
  Console.WriteLine("PASS "+groups+" controlled journal awaiting-filter groups; whole View with managed facade, real state/protocol/selection; no native/Main/network/authority");
 }
 sealed class Fixture
 {
  internal readonly NewRecordedQuestJournalView View=new();
  internal readonly NewRecordedQuestJournalClientState State=new();
  internal NewRecordedQuestJournalContext Context=new(new object(),1,1,new("synthetic-character",1,1,1,1,1));
  internal int Reads,Navigations,Dismissals;long revision;NewRecordedQuestLogRequest? pending;
  internal Fixture(){View._Ready();Open();}
  internal SourcePrefabView Panel=>View.GetChildren().OfType<SourcePrefabView>().Single();
  internal Button Button(string name)=>SourcePrefabView.Descendants(View).OfType<Button>().Single(x=>x.Name==name);
  internal Button Filter=>Button("SourceQuestJournalFilter");
  internal uint[] Ids=>SourcePrefabView.Descendants(View).OfType<Button>().Where(x=>x.Name.StartsWith("SourceQuestJournalRow")).Select(x=>uint.Parse(x.Name["SourceQuestJournalRow".Length..])).ToArray();
  internal string Name=>Panel.TextAt("$questName");internal string Detail=>Panel.TextAt("$questDesc");internal string Status=>Panel.TextAt("$questStatus");
  internal void Open(){
   State.Activate(Context,NewRecordedQuestLogProtocol.Mode,H('d'),Enumerable.Range(1204,6).Select(id=>new NewRecordedQuestJournalDefinition((uint)id,"task"+id,H('a'))));
   long own=State.ViewGeneration;
   View.Open(()=>State.IsOpen&&State.ViewGeneration==own&&State.Observe(Context),State.Title,()=>Reads++,()=>{Dismissals++;Close();},(_,_)=>false,(_,_)=>Navigations++);
  }
  internal void Close(){State.Close();View.Retire();}
  internal void Present()=>View.Present(State.Status,State.Display(Context),!State.Pending);
  internal void BeginRead(){pending=State.Read(Context)??throw new Exception("pending read");Present();}
  internal NewRecordedQuestLogReply Confirm(params NewRecordedQuestLogRow[] rows){BeginRead();return Deliver(rows);}
  internal NewRecordedQuestLogReply Deliver(params NewRecordedQuestLogRow[] rows){
   var q=pending??throw new Exception("no pending");revision++;
   var r=new NewRecordedQuestLogReply(1,NewRecordedQuestLogProtocol.Mode,q.RequestId,q.ViewGeneration,true,"observed-recorded-quests",new(Context.Owner,revision,revision.ToString("x64"),H('d')),rows.OrderBy(x=>x.QuestId).ToArray());
   Assert(State.Receive(new(Context.Transport,Context.LocalGeneration,Context.ReceiveGeneration),Context,true,NewRecordedQuestLogProtocol.EncodeReply(r)),"actual state admits synthetic reply");
   Present();pending=null;return State.Display(Context)!;
  }
 }
}
