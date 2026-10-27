using Godot;
namespace Jianxia2.Client.UI;

// Explicit NEW fallback entry. Not an original QuestTooltip control and not a travel-guide NPC.
// Mount in gameplay HUD; caller supplies only authenticated Active1203 state in the explicit test profile.
public partial class NewQuest1203ExploreEntry:Control
{
    private readonly NewQuest1203ExploreEntryModel model=new();
    private Button button=null!;private Label feedback=null!;
    private Action<NewQuest1203ExploreOpenIntent>? open;
    public event Action? Cancelled;
    public override void _Ready()
    {
        MouseFilter=MouseFilterEnum.Ignore;Theme=Ui.MakeTheme();
        button=new Button{Name="NewQuest1203OpenExplore",Text="NEW1203地点核验（未恢复原剧情）",MouseFilter=MouseFilterEnum.Stop};AddChild(button);
        button.Pressed+=()=>{if(open is not null&&model.TryOpen(model.Generation,out var intent)){Refresh();open(intent!);}};
        feedback=new Label{Name="NewQuest1203ExploreEntryFeedback",Position=new Vector2(0,42),MouseFilter=MouseFilterEnum.Ignore,AutowrapMode=TextServer.AutowrapMode.WordSmart,Size=new Vector2(420,70)};AddChild(feedback);Refresh();
    }
    public void Bind(NewQuest1203ExploreEntryState state,Action<NewQuest1203ExploreOpenIntent>? requestPrompt)
    {model.Bind(state);open=requestPrompt;Refresh();}
    public void ServerFeedback(string text){model.ServerFeedback(text);Refresh();}
    public void Cancel(){model.Cancel();Refresh();Cancelled?.Invoke();}
    public void Invalidate(){model.Invalidate();open=null;Refresh();}
    public override void _Notification(int what){if(what==NotificationApplicationFocusOut){Invalidate();Cancelled?.Invoke();}}
    public override void _ExitTree(){model.Invalidate();open=null;}
    private void Refresh()
    {
        if(button is null)return;
        Visible=model.Visible;button.Disabled=!model.CanOpen||open is null;
        button.TooltipText=NewQuest1203ViewSource.ReplacementNotice+"；此按钮仅请求服务器核验，不完成探索。";
        feedback.Text=model.Feedback;
    }
}
