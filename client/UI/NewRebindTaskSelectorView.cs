using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
// NEW opt-in selector for the existing three protocol tasks, not a task journal.
// Every selection uses its owner's serial presentation capability. A guide
// lifetime closes dialogue first; a queued readonly owner never invents one.
internal sealed partial class NewRebindTaskSelectorView:Control
{
 INewRebindTaskPresentation? session;NewRebindSourceTaskEntry? entry;
 readonly List<Button> choices=[];Label? status;bool busy,retired;
 public override void _Ready(){Ui.Fill(this);Theme=Ui.MakeTheme();MouseFilter=MouseFilterEnum.Ignore;}
 internal void Bind(INewRebindTaskPresentation value)
 {
  ArgumentNullException.ThrowIfNull(value);
  if(session is not null||retired)throw new InvalidOperationException("task_selector_already_bound_or_retired");
  session=value;entry=new(){FeedbackTop=64};AddChild(entry);entry.Bind(value.Tasks);
  var bar=new HBoxContainer{Name="NewRebindTaskChoices",Position=new(24,8),ZIndex=2000,MouseFilter=MouseFilterEnum.Ignore};AddChild(bar);
  foreach(uint quest in new uint[]{1267,1268,1269})
  {
   var button=new Button{Name="NewRebindTaskSelect"+quest,Text="任务 "+quest,CustomMinimumSize=new(132,40),TooltipText="只读取任务记录，不接取、不提交、不发奖"};choices.Add(button);bar.AddChild(button);
   button.Pressed+=()=>Select(quest);
  }
  status=new(){Text="只读任务",MouseFilter=MouseFilterEnum.Ignore};bar.AddChild(status);Refresh();
 }
 bool Current()=>!retired&&GodotObject.IsInstanceValid(this)&&IsInsideTree()&&entry is not null&&GodotObject.IsInstanceValid(entry)&&entry.IsDisplayOwner;
 async void Select(uint quest)
 {
  if(!Current()||busy||session is null)return;
  busy=true;Refresh();
  try{await session.ShowTasksAsync(quest,CancellationToken.None,Current);}
  catch{if(Current()&&status is not null)status.Text="读取未确认，请重新连接后核验。";}
  finally{busy=false;Refresh();}
 }
 void Refresh(){foreach(var button in choices)if(GodotObject.IsInstanceValid(button))button.Disabled=busy||!Current();}
 public override void _Process(double delta)=>Refresh();
 public override void _ExitTree(){retired=true;Refresh();}
}
