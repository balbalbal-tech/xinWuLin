using Godot;
namespace Jianxia2.Client.UI;

// One renderer only. The previous NewQuest1203View remains available in source
// for an explicit code rollback, but is not instantiated alongside this view.
public partial class NewQuest1203UnifiedView:Control
{
 readonly NewQuest1203TaskFormAdapter adapter=new();
 NewSourceTaskFormView form=null!;bool rendering;
 public event Action? Closed;
 public event Action<string>? PresentationUnavailable;
 public bool IsOpen=>adapter.IsOpen;
 public override void _Ready()
 {
  Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;form=new();AddChild(form);
  adapter.Changed+=Render;adapter.Closed+=OnClosed;
 }
 void OnClosed()=>Closed?.Invoke();
 void Render()
 {
  if(rendering||!IsInsideTree())return;rendering=true;
  try{if(adapter.Current is null)form.RetirePresentation();else form.Show(adapter);}
  catch(NewSourceTaskFormResourceException error)
  {form.RetirePresentation();adapter.Close();PresentationUnavailable?.Invoke("1203任务界面资源未就绪，已关闭本次展示；未确认操作结果，不自动重试："+error.Message);}
  finally{rendering=false;}
 }
 public void Show(NewQuest1203ViewSnapshot snapshot,Action<NewQuest1203ViewIntent>? sink=null)=>adapter.Show(snapshot,sink);
 public void ConfirmOutcome(string token,NewQuest1203ViewAction action)=>adapter.ConfirmOutcome(token,action);
 public void SetPending(bool pending)=>adapter.SetPending(pending);
 public bool RequireCurrentScope(NewQuest1203ViewScope scope)=>adapter.RequireCurrentScope(scope);
 public void Close()=>adapter.Close();
 public void ResetSession()=>adapter.ResetSession();
 public override void _Process(double delta)=>adapter.Refresh();
 public override void _ExitTree(){adapter.Changed-=Render;adapter.Closed-=OnClosed;adapter.Close();}
}
