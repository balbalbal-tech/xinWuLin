using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
static class ReadErrorFeedbackProbe
{
 static int n;static void Check(string name,bool ok){if(!ok)throw new Exception(name);Console.WriteLine($"PASS {++n} {name}");}
 public static void Main()
 {
  var source=new Source();var adapter=new NewRebindTaskFormAdapter(source);var entry=new NewRebindSourceTaskEntry();entry._Ready();entry.Bind(adapter);
  var label=entry.Children.OfType<Label>().Single();var view=entry.Children.OfType<NewSourceTaskFormView>().Single();
  Check("initial feedback hidden",!label.Visible&&label.Text=="");
  Check("feedback neither captures input nor fabricates actions",label.MouseFilter==Control.MouseFilterEnum.Ignore&&entry.Children.Count==2);
  source.Fail=true;adapter.ShowAsync(1267,default).GetAwaiter().GetResult();
  Check("actual adapter read error displayed exactly",label.Visible&&label.Text==adapter.ReadError&&label.Text.Contains("重新连接"));
  Check("failed records not shown",adapter.Current is null&&view.Shows==0);
  Check("long feedback wraps with margins",label.AutowrapMode==TextServer.AutowrapMode.WordSmart&&label.OffsetLeft==24&&label.OffsetRight==-24);
  source.Fail=false;adapter.ShowAsync(1269,default).GetAwaiter().GetResult();
  Check("successful explicit reopen clears old error",!label.Visible&&label.Text==""&&adapter.ReadError is null);
  Check("reopen displays actual requested task",view.Shows==1&&adapter.Current?.QuestId==1269);
  source.Fail=true;adapter.ShowAsync(1267,default).GetAwaiter().GetResult();Check("later failure resurfaces feedback",label.Visible&&adapter.Current is null);
  entry._ExitTree();Check("exit clears feedback",!label.Visible&&label.Text=="");int closes=view.Closes;
  source.Fail=false;adapter.ShowAsync(1267,default).GetAwaiter().GetResult();Check("exit unsubscribes late changes",view.Closes==closes&&!label.Visible&&label.Text=="");
  var late=new NewRebindSourceTaskEntry();late.Inside=false;late.Bind(adapter);var lateLabel=late.Children.OfType<Label>().Single();
  source.Fail=true;adapter.ShowAsync(1267,default).GetAwaiter().GetResult();Check("detached entry ignores changes",!lateLabel.Visible&&lateLabel.Text=="");late._ExitTree();
  bool doubleBind=false;try{entry.Bind(adapter);}catch(InvalidOperationException){doubleBind=true;}Check("single bind admission preserved",doubleBind);
  Console.WriteLine($"PASS TOTAL {n} ACTUAL_ADAPTER_AND_ENTRY_NON_RENDERING_FEEDBACK");
 }
 sealed class Source:INewRebindTaskReadSource
 {
  internal bool Fail;NewRebindGuideSelectedClient.TaskSnapshot? current;long seq;
  public Task<NewRebindGuideSelectedClient.TaskSnapshot> ReadTasksAsync(CancellationToken stop)
  {if(Fail){current=null;return Task.FromException<NewRebindGuideSelectedClient.TaskSnapshot>(new IOException("fixture"));}return Task.FromResult(current=new(this,++seq,new string('a',64),Array.AsReadOnly(new[]{new NewRebindGuideTaskState(1267,new string('b',64),"Fixture",NewRebindGuidePhase.Active,0,"fixture",""),new NewRebindGuideTaskState(1269,new string('b',64),"Fixture",NewRebindGuidePhase.NotStarted,0,"","")})));}
  public bool IsCurrent(NewRebindGuideSelectedClient.TaskSnapshot value)=>ReferenceEquals(current,value);
 }
}
