using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
// Explicit opt-in, read-only retained original TaskForm. No Main registration.
internal sealed partial class NewRebindSourceTaskEntry:Control
{
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;}
 NewSourceTaskFormView? view;NewRebindTaskFormAdapter? adapter;
 internal void Bind(NewRebindTaskFormAdapter value)
 {
  if(adapter is not null)throw new InvalidOperationException("task_entry_already_bound");
  adapter=value;view=new();AddChild(view);value.Changed+=Present;Present();
 }
 void Present(){if(!IsInsideTree()||view is null||adapter is null)return;if(adapter.Current is null)view.Close();else view.Show(adapter);}
 public override void _ExitTree(){if(adapter is not null)adapter.Changed-=Present;view?.Close();}
}
