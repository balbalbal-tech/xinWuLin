using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
static class TaskEntryMountProbe
{
 static int n;static void Check(string name,bool ok){if(!ok)throw new Exception(name);Console.WriteLine($"PASS {++n} {name}");}
 public static void Main()
 {
  var source=new Source();var adapter=new NewRebindTaskFormAdapter(source);adapter.ShowAsync(1267,default).GetAwaiter().GetResult();
  var entry=new NewRebindSourceTaskEntry{Inside=false};entry.Bind(adapter);var view=entry.Children.OfType<NewSourceTaskFormView>().Single();
  Check("pre-tree bind does not render",view.Shows==0);
  entry.Inside=true;entry._Ready();Check("mount replays already completed selection",view.Shows==1&&adapter.Current?.QuestId==1267);
  Check("mount neither rereads nor changes exact current",source.Calls==1&&adapter.IsCurrent(adapter.Current!));
  entry._Ready();int before=view.Shows;adapter.ShowAsync(1267,default).GetAwaiter().GetResult();
  Check("ready does not register duplicate Changed subscribers",view.Shows==before+2);
  entry._ExitTree();before=view.Shows;adapter.ShowAsync(1267,default).GetAwaiter().GetResult();Check("exit remains unsubscribed",view.Shows==before);
  source.Fail=true;adapter.ShowAsync(1267,default).GetAwaiter().GetResult();
  var failed=new NewRebindSourceTaskEntry{Inside=false};failed.Bind(adapter);var label=failed.Children.OfType<Label>().Single();
  Check("pre-tree failed binding remains silent",!label.Visible);
  failed.Inside=true;failed._Ready();Check("mount replays existing error without another request",label.Visible&&label.Text==adapter.ReadError);
  source.Fail=false;adapter.ShowAsync(1267,default).GetAwaiter().GetResult();Check("mounted failure can transition to current display",!label.Visible&&failed.Children.OfType<NewSourceTaskFormView>().Single().Shows==1);
  failed._ExitTree();
  var ordinary=new NewRebindSourceTaskEntry();ordinary._Ready();Check("unbound ready safe",ordinary.Children.Count==0);
  ordinary.Bind(adapter);Check("ready-before-bind path remains immediate",ordinary.Children.OfType<NewSourceTaskFormView>().Single().Shows==1);ordinary._ExitTree();
  Console.WriteLine($"PASS TOTAL {n} ACTUAL_ENTRY_PRETREE_BIND_MOUNT_NON_RENDERING");
 }
 sealed class Source:INewRebindTaskReadSource
 {
  internal bool Fail;internal int Calls;NewRebindGuideSelectedClient.TaskSnapshot? current;long seq;
  public Task<NewRebindGuideSelectedClient.TaskSnapshot> ReadTasksAsync(CancellationToken stop)
  {Calls++;if(Fail){current=null;return Task.FromException<NewRebindGuideSelectedClient.TaskSnapshot>(new IOException("fixture"));}return Task.FromResult(current=new(this,++seq,new string('a',64),Array.AsReadOnly(new[]{new NewRebindGuideTaskState(1267,new string('b',64),"Fixture",NewRebindGuidePhase.Active,0,"fixture","")})));}
  public bool IsCurrent(NewRebindGuideSelectedClient.TaskSnapshot value)=>ReferenceEquals(current,value);
 }
}
