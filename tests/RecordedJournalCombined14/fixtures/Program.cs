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
 static bool Overview(Fixture f,int total,int visible)=>f.Detail.Contains($"上次确认 {total} 条，当前列表 {visible} 条。");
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
   Assert(Overview(f,4,4),"initial all summary");
   for(int cycle=0;cycle<3;cycle++){
    f.Filter.EmitPressed();Assert(f.Filter.Text=="未完成记录"&&f.Ids.SequenceEqual(new uint[]{1205,1204,1207})&&Overview(f,4,3),"repeated unfinished summary");
    f.Filter.EmitPressed();Assert(f.Filter.Text=="待提交记录"&&f.Ids.SequenceEqual(new uint[]{1205})&&Overview(f,4,1),"repeated awaiting summary");
    f.Filter.EmitPressed();Assert(f.Filter.Text=="全部记录"&&f.Ids.SequenceEqual(new uint[]{1205,1204,1207,1206})&&Overview(f,4,4),"repeated all summary");
    Assert(f.Detail.Contains("已接取 1 条；待提交记录 1 条；已完成 1 条；状态未知 1 条。"),"category totals remain snapshot totals");
   }
   Assert(ReferenceEquals(f.State.Display(f.Context),proof)&&proof.Rows.Length==4&&f.Reads==0&&f.Navigations==0&&f.Dismissals==0,"local only");f.Close();
  });
  Group("selection_fallback_and_stale_rows",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"),Row(1205,"AwaitingSubmit"),Row(1206,"Completed"));
   var oldRow=f.Button("SourceQuestJournalRow1206");oldRow.EmitPressed();Assert(f.Name=="task1206","select completed");
   f.Filter.EmitPressed();Assert(f.Name=="task1205","existing selection fallback");oldRow.EmitPressed();Assert(f.Name=="task1205","row revision rejects stale");
   f.Filter.EmitPressed();Assert(f.Ids.SequenceEqual(new uint[]{1205})&&f.Name=="task1205"&&Overview(f,3,1),"preserve visible selected");
   f.Filter.EmitPressed();Assert(f.Name=="task1205"&&Overview(f,3,3),"all does not resurrect excluded selection");f.Close();
  });
  Group("empty_filter_not_empty_server_records",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"),Row(1206,"Completed"));f.Filter.EmitPressed();f.Filter.EmitPressed();
   Assert(f.Ids.Length==0&&f.Status=="当前筛选无匹配记录"&&f.Detail.Contains("没有已记录待提交项")&&!f.Detail.Contains("服务器已确认1204–1209范围内没有已记录任务"),"filtered empty");
   Assert(f.State.Display(f.Context)!.Rows.Length==2&&Overview(f,2,0),"empty awaiting retains confirmed total");f.Filter.EmitPressed();Assert(f.Ids.Length==2&&Overview(f,2,2),"restore all");f.Close();
  });
  Group("same_owner_refresh_and_category_changes",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"),Row(1205,"AwaitingSubmit"));f.Filter.EmitPressed();f.Filter.EmitPressed();
   var before=f.Filter;f.BeginRead();Assert(before.Disabled&&f.Ids.Length==0&&!f.Detail.Contains("上次确认 "),"unconfirmed rows and overview hidden");before.EmitPressed();Assert(before.Text=="待提交记录","disabled cannot cycle");
   f.Deliver(Row(1204,"AwaitingSubmit"),Row(1205,"Completed"));Assert(f.Filter.Text=="待提交记录"&&f.Ids.SequenceEqual(new uint[]{1204})&&f.Name=="task1204"&&Overview(f,2,1)&&f.Detail.Contains("已接取 0 条；待提交记录 1 条；已完成 1 条"),"fresh synthetic confirmed category replaces old across filter and overview");f.Close();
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
  Group("pure_exact_categories_unknown_and_count_fence",()=>{
   string[] categories=["Accepted","AwaitingSubmit","Completed","UnsupportedOrUnknown","awaitingsubmit"];
   string text=NewRecordedQuestJournalPresentation.RecordOverview(categories,4);
   Assert(text=="上次确认 5 条，当前列表 4 条。\n已接取 1 条；待提交记录 1 条；已完成 1 条；状态未知 2 条。\n","exact counts and lower-case not awaiting");
   Assert(categories.SequenceEqual(new[]{"Accepted","AwaitingSubmit","Completed","UnsupportedOrUnknown","awaitingsubmit"}),"no mutation");
   Assert(NewRecordedQuestJournalPresentation.RecordOverview(null,0)=="","unknown not confirmed zero");
   foreach(int invalid in new[]{-1,6}){bool rejected=false;try{_=NewRecordedQuestJournalPresentation.RecordOverview(categories,invalid);}catch(ArgumentOutOfRangeException){rejected=true;}Assert(rejected,"impossible list count");}
  });
  Group("whole_view_confirmed_counts_preserve_facts_and_actions",()=>{
   var f=new Fixture();var proof=f.Confirm(Row(1204,"Accepted"),Row(1205,"AwaitingSubmit"),Row(1206,"Completed"),Row(1207,"UnsupportedOrUnknown"));
   Assert(Overview(f,4,4)&&f.Detail.Contains("已接取 1 条；待提交记录 1 条；已完成 1 条；状态未知 1 条。"),"whole view summary");
   Assert(ReferenceEquals(f.State.Display(f.Context),proof)&&proof.Rows.Length==4&&f.Reads==0&&f.Navigations==0&&f.Dismissals==0,"local only");
   Assert(!f.Detail.Contains("当前可提交"),"not authority");f.Close();
  });
  Group("filtered_list_count_selection_and_stale_row",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"),Row(1205,"AwaitingSubmit"),Row(1206,"Completed"));
   var old=f.Button("SourceQuestJournalRow1206");old.EmitPressed();Assert(f.Name=="task1206","explicit selection");
   f.Filter.EmitPressed();Assert(Overview(f,3,2)&&f.Ids.SequenceEqual(new uint[]{1205,1204})&&f.Name=="task1205","count entire filtered list and preserve fallback");
   old.EmitPressed();Assert(f.Name=="task1205"&&Overview(f,3,2),"retired row cannot change facts");
   f.Filter.EmitPressed();Assert(Overview(f,3,1)&&f.Filter.Text=="待提交记录"&&f.Name=="task1205","third filter and overview agree");
   f.Filter.EmitPressed();Assert(Overview(f,3,3)&&f.Filter.Text=="全部记录"&&f.Name=="task1205"&&f.Reads==0&&f.Navigations==0,"all restore local");f.Close();
  });
  Group("confirmed_empty_distinct_from_unconfirmed_and_filtered_empty",()=>{
   var f=new Fixture();Assert(!f.Detail.Contains("上次确认 0 条"),"opening unconfirmed has no zero summary");
   f.Confirm();Assert(Overview(f,0,0)&&f.Status=="当前没有已记录任务","confirmed empty");
   f.Confirm(Row(1206,"Completed"));f.Filter.EmitPressed();Assert(Overview(f,1,0)&&f.Status=="当前筛选无匹配记录","filtered empty retains server total");
   f.BeginRead();Assert(!f.Detail.Contains("上次确认 ")&&f.Ids.Length==0,"pending clears count");f.Close();
  });
  Group("pending_late_reply_and_current_changed_categories",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"),Row(1205,"AwaitingSubmit"));f.Filter.EmitPressed();f.Filter.EmitPressed();
   Assert(f.Filter.Text=="待提交记录"&&Overview(f,2,1),"awaiting before replacement read");
   f.BeginRead();var old=f.CapturePendingReply(Row(1204,"Completed"));long oldId=f.State.PendingRequestId!.Value;
   f.State.Failed(oldId);f.Present();Assert(!f.Detail.Contains("上次确认 ")&&f.Ids.Length==0,"unavailable null snapshot clears overview defensively");
   // Actual Main closes Unavailable first; this direct View null presentation is not a full-Main test.
   f.BeginRead();long current=f.State.PendingRequestId!.Value;Assert(current!=oldId,"new request identity");
   Assert(!f.TryDeliverOld(old)&&f.State.PendingRequestId==current&&!f.Detail.Contains("上次确认 "),"stale response cannot restore old overview");
   f.Deliver(Row(1204,"AwaitingSubmit"));Assert(Overview(f,1,1)&&f.Filter.Text=="待提交记录"&&f.Ids.SequenceEqual(new uint[]{1204})&&f.Detail.Contains("已接取 0 条；待提交记录 1 条"),"new confirmed result changes summary while preserving third filter");f.Close();
  });
  Group("owner_retirement_close_reopen_default_and_old_callback",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"),Row(1206,"Completed"));f.Filter.EmitPressed();f.Filter.EmitPressed();var old=f.Filter;
   Assert(Overview(f,2,0)&&f.Filter.Text=="待提交记录","empty awaiting before new owner");
   f.BeginRead();var priorOwnerReply=f.CapturePendingReply(Row(1204,"Completed"));
   f.Context=f.Context with{ReceiveGeneration=2};f.Present();Assert(!f.View.IsOpen,"receive owner change retires overview");
   old.EmitPressed();Assert(!f.View.IsOpen,"old callback cannot reopen retired owner");
   f.Open();Assert(!f.Detail.Contains("上次确认 ")&&f.Filter.Text=="全部记录","new owner starts unconfirmed all");
   f.BeginRead();var current=f.State.PendingRequestId;
   Assert(!f.TryDeliverOld(priorOwnerReply)&&f.State.PendingRequestId==current&&!f.Detail.Contains("上次确认 "),"prior owner request cannot fill new owner overview");
   f.Deliver(Row(1205,"AwaitingSubmit"));old.EmitPressed();Assert(Overview(f,1,1)&&f.Filter.Text=="全部记录","old generation cannot filter new owner");
   var priorMap=f.Filter;f.Context=f.Context with{Owner=f.Context.Owner with{MapEpoch=2}};f.Present();Assert(!f.View.IsOpen,"map epoch change retires view");
   f.Open();f.Confirm(Row(1204,"Accepted"));priorMap.EmitPressed();Assert(Overview(f,1,1)&&f.Filter.Text=="全部记录"&&f.Name=="task1204","map replacement uses only new confirmed snapshot");
   var closed=f.Filter;f.Close();f.Open();Assert(!f.Detail.Contains("上次确认 "),"close clears old counts");
   f.Confirm();closed.EmitPressed();Assert(Overview(f,0,0)&&f.Filter.Text=="全部记录"&&f.Reads==0&&f.Navigations==0,"explicit reopen fresh confirmed zero");f.Close();
  });
  Console.WriteLine("PASS "+groups+" controlled combined journal filter-overview groups; whole final View with managed facade, real State/Selection/Protocol; no native/Main/network/authority");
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
  internal byte[] CapturePendingReply(params NewRecordedQuestLogRow[] rows){
   var q=pending??throw new Exception("no pending");
   return NewRecordedQuestLogProtocol.EncodeReply(new(1,NewRecordedQuestLogProtocol.Mode,q.RequestId,q.ViewGeneration,true,"observed-recorded-quests",new(Context.Owner,revision+1,(revision+1).ToString("x64"),H('d')),rows.OrderBy(x=>x.QuestId).ToArray()));
  }
  internal bool TryDeliverOld(byte[] bytes){bool accepted=State.Receive(new(Context.Transport,Context.LocalGeneration,Context.ReceiveGeneration),Context,true,bytes);Present();return accepted;}

  internal NewRecordedQuestLogReply Confirm(params NewRecordedQuestLogRow[] rows){BeginRead();return Deliver(rows);}
  internal NewRecordedQuestLogReply Deliver(params NewRecordedQuestLogRow[] rows){
   var q=pending??throw new Exception("no pending");revision++;
   var r=new NewRecordedQuestLogReply(1,NewRecordedQuestLogProtocol.Mode,q.RequestId,q.ViewGeneration,true,"observed-recorded-quests",new(Context.Owner,revision,revision.ToString("x64"),H('d')),rows.OrderBy(x=>x.QuestId).ToArray());
   Assert(State.Receive(new(Context.Transport,Context.LocalGeneration,Context.ReceiveGeneration),Context,true,NewRecordedQuestLogProtocol.EncodeReply(r)),"actual state admits synthetic reply");
   Present();pending=null;return State.Display(Context)!;
  }
 }
}
