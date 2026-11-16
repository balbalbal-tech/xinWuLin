using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action<NoviceHuntingState>? PracticeRepeatRequested;
    private Button? _practiceRepeatButton;
    private bool _practiceRepeatRunning;
    public bool PracticeRepeatSurfaceCurrent=>_practiceRepeatRunning&&Page=="adventure"&&_practiceRepeatButton is{} button&&
        GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&button.IsVisibleInTree()&&
        _ordinaryPracticeBox is{} box&&ReferenceEquals(button.GetParent(),box);
    public bool PracticeRepeatOwnsActivation(InputEvent input)
    {
        if(input is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true} mouse)return PracticeRepeatButtonContains(mouse.Position);
        return input is InputEventKey{Pressed:true} key&&key.Keycode is Key.Enter or Key.KpEnter or Key.Space&&
            _practiceRepeatButton is{} button&&GodotObject.IsInstanceValid(button)&&ReferenceEquals(GetViewport().GuiGetFocusOwner(),button);
    }
    private bool PracticeRepeatButtonContains(Vector2 screen)
    {
        if(_practiceRepeatButton is not{} button||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion()||!button.IsVisibleInTree())return false;
        return new Rect2(Vector2.Zero,button.Size).HasPoint(button.GetGlobalTransformWithCanvas().AffineInverse()*screen);
    }
    private void BuildPracticeRepeatButton(VBoxContainer box)
    {
        var button=new Button{Name="OrdinaryPracticeRepeat",Text="连续攻击当前目标（NEW，关闭）",Disabled=true,
            TooltipText="仅已选V1练功兔；显式开启后逐次等待确认与冷却。0、手动操作、移动、换目标或未知结果即停止；已发攻击仍待服务器处理。不拾取、不换目标、不开始新轮。"};
        _practiceRepeatButton=button;box.AddChild(button);
        button.Pressed+=()=>
        {
            if(Page!="adventure"||!ReferenceEquals(_practiceRepeatButton,button)||!ReferenceEquals(_ordinaryPracticeBox,box)||
                !GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion()||!button.IsVisibleInTree()||button.Disabled||
                _ordinaryPracticeShown is not{} shown)return;
            PracticeRepeatRequested?.Invoke(shown);
        };
    }
    private void ResetPracticeRepeatButton(){_practiceRepeatButton=null;_practiceRepeatRunning=false;}
    public void SetPracticeRepeatRunning(bool running)
    {
        _practiceRepeatRunning=running;
        RefreshPracticeRepeatButton();
    }
    private void RefreshPracticeRepeatButton()
    {
        if(_practiceRepeatButton is not{} button||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion())return;
        bool running=_practiceRepeatRunning;
        button.Text=running?"停止连续攻击（已发请求不撤销）":"连续攻击当前目标（NEW，关闭）";
        if(!ReferenceEquals(_practiceRepeatButton,button)||running!=_practiceRepeatRunning)return;
        button.Disabled=!running&&(_ordinaryPracticeBusy||_ordinaryPracticeShown is not{Adopted:true,Practice.Version:1,Practice.Generation:>1});
    }
}
