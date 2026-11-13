using C=Jianxia2.Client.Business.NewConfiguredWorldMain;
using B=Before.NewConfiguredWorldMain;
static class Program
{
 const string PendingText="NEW NPC：正在等待只读资料；正文保留上次确认内容";
 static void Need(bool value,string message){if(!value)throw new Exception(message);}
 static void Check(string label,Action body){body();Console.WriteLine("CHECK "+label);}
 static C Issued(){var c=new C();c.Issue();Need(c.Header==PendingText&&c.HasNotice,"candidate pending");return c;}
 static void Main()
 {
  Check("ordinary_read_before_candidate_and_exact_order",()=>{
   var b=new B();b.Issue();Need(b.Header=="original header"&&!b.HasNotice,"baseline has no pending header");
   var c=Issued();Need(c.Trace.SequenceEqual(new[]{"CloseNpcStatus","SetPending","Read","Send"}),"tail order");
   Need(c.Sends==1&&ReferenceEquals(c.LastSent,c.Pending)&&c.Pending!.ChoiceKey=="source:a"&&c.ViewUnchanged,"exact sent record and view untouched");
   Need(b.Trace.SequenceEqual(c.Trace),"before/candidate dispatch relation");
  });
  Check("read_failure_and_non_current_request",()=>{
   var c=new C();c.ThrowRead=true;try{c.Issue();throw new Exception("Read should throw");}catch(InvalidOperationException){}
   Need(c.Header=="original header"&&!c.HasNotice&&c.Sends==0,"failure no notice/send");
   c=new C();c.PresentAgain();Need(c.Header=="original header"&&!c.HasNotice,"no pending");
   c=Issued();int writes=c.HeaderWrites;try{c.Issue();throw new Exception("duplicate should throw");}catch(InvalidOperationException){}
   Need(c.Sends==1&&c.HeaderWrites==writes,"no second dispatch");
  });
  Check("repeat_tick_and_same_text_new_write",()=>{
   var c=Issued();int writes=c.HeaderWrites;c.Tick();c.Tick();c.PresentAgain();
   Need(c.HeaderWrites==writes&&c.HasNotice,"no repeated write");
   c.Header=PendingText;writes=c.HeaderWrites;c.Cancel();c.Tick();
   Need(!c.HasNotice&&c.Header==PendingText&&c.HeaderWrites==writes,"same text new token protected");
   c=Issued();c.Header="new task";writes=c.HeaderWrites;c.Cancel();c.Tick();
   Need(c.Header=="new task"&&c.HeaderWrites==writes&&!c.HasNotice,"different new token");
  });
  Check("manual_close_next_frame_exact_restore",()=>{
   var c=Issued();c.Cancel();Need(c.Header==PendingText,"not synchronous Close");
   c.Tick();Need(c.Header=="original header"&&!c.HasNotice&&c.ViewUnchanged,"restore after close");
   int writes=c.HeaderWrites;c.Tick();Need(c.HeaderWrites==writes,"idempotent");
  });
  Check("reply_headers_and_request_replacement",()=>{
   foreach(string message in new[]{"accepted NPC","NPC rejected","expired existing"}){var c=Issued();c.Cancel();c.Header=message;int w=c.HeaderWrites;c.Tick();Need(c.Header==message&&c.HeaderWrites==w&&!c.HasNotice,"reply header wins");}
   var f=Issued();f.FailLike();f.Tick();Need(f.Header=="new failure"&&!f.HasNotice,"failure wins");
   var c2=Issued();c2.ReplacePending();var newer=c2.Pending;c2.Tick();Need(ReferenceEquals(c2.Pending,newer)&&!c2.HasNotice,"new request not cancelled");
   var c3=Issued();c3.ReplacePending();c3.PresentAgain();c3.Cancel();c3.Tick();Need(c3.Header=="original header","replacement does not restore pending text");
  });
  Check("scope_loss_label_and_exit_boundaries",()=>{
   foreach(Action<C> change in new Action<C>[]{x=>x.ChangeMainOwner(),x=>x.ChangeMap(),x=>x.ChangeTransport(),x=>x.ChangeReceiveOwner(),x=>x.Disconnect()})
   {var c=Issued();change(c);c.Tick();Need(c.Header==""&&!c.HasNotice,"old scope never restored");}
   var l=Issued();l.ReplaceLabel("new label");l.Cancel();l.Tick();Need(l.Header=="new label"&&!l.HasNotice,"label replacement");
   var q=Issued();q.QueueLabel();int w=q.HeaderWrites;q.Tick();Need(!q.HasNotice&&q.HeaderWrites==w,"queued no setter");
   var g=Issued();g.Graceful();w=g.HeaderWrites;g.Tick();Need(!g.HasNotice&&g.HeaderWrites==w,"graceful no setter");
   var e=Issued();w=e.HeaderWrites;e.Exit();e.Tick();Need(!e.HasNotice&&e.HeaderWrites==w,"exit no setter");
  });
  Check("present_setter_reentry_no_orphan_or_old_record",()=>{
   var c=new C();bool once=false;c.OnHeaderWrite=()=>{if(once)return;once=true;c.Cancel();};c.Issue();
   Need(c.Header=="original header"&&!c.HasNotice,"cancel during setter cleanup");
   c=new C();once=false;c.OnHeaderWrite=()=>{if(once)return;once=true;c.Cancel();c.Issue("source:new",2);};c.Issue();
   Need(c.Pending!.ChoiceKey=="source:new"&&c.HasNotice&&c.Header==PendingText&&c.Sends==2,"new notice survives old present");
   c.OnHeaderWrite=null;c.Cancel();c.Tick();Need(c.Header==""&&!c.HasNotice,"never resurrect a provisional pending fallback");
   c=new C();once=false;c.OnHeaderWrite=()=>{if(once)return;once=true;c.Header="new header during setter";};c.Issue();
   Need(c.Header=="new header during setter"&&!c.HasNotice,"new token after setter");
  });
  Check("retirement_setter_reentry_preserves_new_request",()=>{
   var c=Issued();c.Cancel();bool once=false;c.OnHeaderWrite=()=>{if(once)return;once=true;c.Issue("source:new",3);};c.Tick();
   Need(c.Pending!.ChoiceKey=="source:new"&&c.HasNotice&&c.Header==PendingText,"retirement cannot clear new owner record");
   c.OnHeaderWrite=null;c.Cancel();c.Tick();Need(c.Header=="original header"&&!c.HasNotice,"new lifecycle restore");
  });
  Console.WriteLine("PASS 8 NPC_READ_PENDING_HEADER_CHECKS");
 }
}
