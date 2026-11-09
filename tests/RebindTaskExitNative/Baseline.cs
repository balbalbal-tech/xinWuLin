// Exact pre-fix source with class name changed only. Test-only.
using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
// Explicit opt-in, read-only retained original TaskForm. No Main registration.
internal sealed partial class TaskExitBaseline:Control
{
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;Present();}
 NewSourceTaskFormView? view;NewRebindTaskFormAdapter? adapter;Label? readError;
 internal void Bind(NewRebindTaskFormAdapter value)
 {
  if(adapter is not null)throw new InvalidOperationException("task_entry_already_bound");
  adapter=value;view=new();AddChild(view);
  readError=new(){Name="NewSourceTaskReadError",MouseFilter=MouseFilterEnum.Ignore,Visible=false,AutowrapMode=TextServer.AutowrapMode.WordSmart};
  AddChild(readError);Ui.Fill(readError);readError.OffsetLeft=24;readError.OffsetTop=24;readError.OffsetRight=-24;readError.OffsetBottom=-24;
  value.Changed+=Present;Present();
 }
 void Present(){if(!IsInsideTree()||view is null||adapter is null)return;if(readError is not null){readError.Text=adapter.ReadError??"";readError.Visible=adapter.ReadError is not null;}if(adapter.Current is null)view.Close();else view.Show(adapter);}
 public override void _ExitTree(){if(adapter is not null)adapter.Changed-=Present;view?.Close();if(readError is not null){readError.Text="";readError.Hide();}}
}
