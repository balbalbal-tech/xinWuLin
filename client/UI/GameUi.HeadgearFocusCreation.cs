using Godot;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private CheckButton? _headgearFocusCreationChoice;
    private Button? _headgearFocusCreationRetry;
    private Label? _headgearFocusCreationNotice;
    public event Action? HeadgearFocusCreationRetryRequested;
    public bool HeadgearFocusCreationSelected=>_adventureCreatorOpen&&_headgearFocusCreationChoice?.ButtonPressed==true;
    public void ResetHeadgearFocusCreationChoice()
    {if(_headgearFocusCreationChoice is not null)_headgearFocusCreationChoice.ButtonPressed=false;}
    public void SetHeadgearFocusCreationState(bool blocked,bool retry,string notice)
    {
        // Reuse the existing creation panel, not another overlapping floating HUD.
        if(_restCreationBox is null)return;
        if(_headgearFocusCreationChoice is null)
        {
            _headgearFocusCreationChoice=new CheckButton{Text="NEW：头饰男性新角色（可同时选293，不可选休息）",ButtonPressed=false};
            _headgearFocusCreationNotice=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart};
            _headgearFocusCreationRetry=new Button{Text="核对原头饰角色创建请求"};
            _headgearFocusCreationRetry.Pressed+=()=>{if(Page=="characters"&&!_headgearFocusCreationRetry.Disabled)HeadgearFocusCreationRetryRequested?.Invoke();};
            _restCreationBox.AddChild(_headgearFocusCreationChoice);_restCreationBox.AddChild(_headgearFocusCreationNotice);_restCreationBox.AddChild(_headgearFocusCreationRetry);
        }
        _headgearFocusCreationChoice.Visible=_adventureCreatorOpen&&_adventureCreationCatalog?.HeadgearFocusOffer is not null;
        _headgearFocusCreationChoice.Disabled=blocked||_restCreationBlocked||_adventureCreationBusy;
        _headgearFocusCreationNotice!.Text=notice;
        _headgearFocusCreationRetry!.Visible=blocked;_headgearFocusCreationRetry.Disabled=!retry;
        if(_adventureCreateButton is not null&&GodotObject.IsInstanceValid(_adventureCreateButton))
            _adventureCreateButton.Disabled=blocked||_restCreationBlocked||_adventureCreationBusy||_adventureCreationCatalog?.CanCreate!=true;
    }
}
