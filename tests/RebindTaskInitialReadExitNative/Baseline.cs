// Exact 899da8b6e entry source; only class name differs for the native control.
using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
// Explicit opt-in, read-only retained original TaskForm. No Main registration.
internal sealed partial class TaskInitialExitBaseline:Control
{
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;Present();}
 static readonly System.Runtime.CompilerServices.ConditionalWeakTable<NewRebindTaskFormAdapter,WeakReference<TaskInitialExitBaseline>> owners=new();
 bool OwnsDisplay()=>adapter is not null&&owners.TryGetValue(adapter,out var owner)&&owner.TryGetTarget(out var entry)&&ReferenceEquals(entry,this);
 NewSourceTaskFormView? view;NewRebindTaskFormAdapter? adapter;Label? readError;
 internal void Bind(NewRebindTaskFormAdapter value)
 {
  if(adapter is not null)throw new InvalidOperationException("task_entry_already_bound");
  if(owners.TryGetValue(value,out var previous)&&previous.TryGetTarget(out var old)){value.Changed-=old.Present;old.view?.RetirePresentation();old.readError?.Hide();}
  owners.Remove(value);owners.Add(value,new(this));
  adapter=value;view=new();AddChild(view);
  readError=new(){Name="NewSourceTaskReadError",MouseFilter=MouseFilterEnum.Ignore,Visible=false,AutowrapMode=TextServer.AutowrapMode.WordSmart};
  AddChild(readError);Ui.Fill(readError);readError.OffsetLeft=24;readError.OffsetTop=24;readError.OffsetRight=-24;readError.OffsetBottom=-24;
  value.Changed+=Present;Present();
 }
 void Present(){if(!IsInsideTree()||view is null||adapter is null||!OwnsDisplay())return;if(readError is not null){readError.Text=adapter.ReadError??"";readError.Visible=adapter.ReadError is not null;}if(adapter.Current is null)view.Close();else view.Show(adapter);}
 public override void _ExitTree()
 {
  if(adapter is not null)adapter.Changed-=Present;
  if(OwnsDisplay())
  {
   owners.Remove(adapter!);
   // Retire this presentation generation even when the network read made its
   // previous facts stale. The connection and the in-flight read remain owned elsewhere.
   if(adapter!.Current is{} current)adapter.Dismiss(current);
   view?.Close();
  }
  else view?.RetirePresentation(); // A later entry may now own the same exact display.
  if(readError is not null){readError.Text="";readError.Hide();}
 }
}
