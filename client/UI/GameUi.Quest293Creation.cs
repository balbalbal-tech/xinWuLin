using Godot;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private CheckButton? _quest293CreationChoice;
    private Button? _quest293CreationRetry;
    private Label? _quest293CreationNotice;
    public event Action? Quest293CreationRetryRequested;
    public bool Quest293CreationSelected=>_adventureCreatorOpen&&_quest293CreationChoice?.ButtonPressed==true;
    public void ResetQuest293CreationChoice()
    {if(_quest293CreationChoice is not null)_quest293CreationChoice.ButtonPressed=false;}
    public void SetQuest293CreationState(bool blocked,bool retry,string notice)
    {
        // Reuse the existing creation panel, not another overlapping floating HUD.
        if(_restCreationBox is null)return;
        if(_quest293CreationChoice is null)
        {
            _quest293CreationChoice=new CheckButton{Text="NEW：少林293男性新角色（不可同时选择休息）",ButtonPressed=false};
            _quest293CreationNotice=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart};
            _quest293CreationRetry=new Button{Text="核对原293角色创建请求"};
            _quest293CreationRetry.Pressed+=()=>{if(Page=="characters"&&!_quest293CreationRetry.Disabled)Quest293CreationRetryRequested?.Invoke();};
            _restCreationBox.AddChild(_quest293CreationChoice);_restCreationBox.AddChild(_quest293CreationNotice);_restCreationBox.AddChild(_quest293CreationRetry);
        }
        _quest293CreationChoice.Visible=_adventureCreatorOpen&&_adventureCreationCatalog?.Quest293Offer is not null;
        _quest293CreationChoice.Disabled=blocked||_restCreationBlocked||_adventureCreationBusy;
        _quest293CreationNotice!.Text=notice;
        _quest293CreationRetry!.Visible=blocked;_quest293CreationRetry.Disabled=!retry;
        if(_adventureCreateButton is not null&&GodotObject.IsInstanceValid(_adventureCreateButton))
            _adventureCreateButton.Disabled=blocked||_restCreationBlocked||_adventureCreationBusy||_adventureCreationCatalog?.CanCreate!=true;
    }
}
