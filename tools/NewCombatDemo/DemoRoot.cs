using Godot;

namespace XinWuLin.NewCombatDemo;

public partial class DemoRoot : Control
{
    public DemoSession Session { get; } = new();
    public string JournalParent { get; set; } = "";
    public string InitialStore { get; set; } = "";
    public SpinBox FirstLevel { get; private set; } = null!;
    public SpinBox SecondLevel { get; private set; } = null!;
    public OptionButton Seed { get; private set; } = null!;
    public Button CreateButton { get; private set; } = null!;
    public Button FirstAttack { get; private set; } = null!;
    public Button SecondAttack { get; private set; } = null!;
    public Button RetryButton { get; private set; } = null!;
    public Button RecoverButton { get; private set; } = null!;
    public Button OpenButton { get; private set; } = null!;
    public Label Health { get; private set; } = null!;
    public Label Result { get; private set; } = null!;
    public Label Status { get; private set; } = null!;
    public LineEdit PathInput { get; private set; } = null!;
    private readonly Dictionary<Button,(long Generation,Action Apply)> armed=new();

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        string[] args=OS.GetCmdlineUserArgs();
        for(int i=0;i+1<args.Length;i++)
        {if(args[i]=="--journal-parent"&&JournalParent.Length==0)JournalParent=args[i+1];if(args[i]=="--open"&&InitialStore.Length==0)InitialStore=args[i+1];}
        var margin=new MarginContainer();AddChild(margin);margin.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        foreach(string edge in new[]{"left","right","top","bottom"})margin.AddThemeConstantOverride("margin_"+edge,18);
        var scroll=new ScrollContainer{HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};margin.AddChild(scroll);
        var body=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};body.AddThemeConstantOverride("separation",10);scroll.AddChild(body);
        Label Text(string text,int size=16)
        {var label=new Label{Text=text,AutowrapMode=TextServer.AutowrapMode.WordSmart,SizeFlagsHorizontal=SizeFlags.ExpandFill};label.AddThemeFontSizeOverride("font_size",size);body.AddChild(label);return label;}
        Text("NEW combat laboratory",28);
        Text("Synthetic, temporary rules. Separate data. Existing game damage (25/27) is unchanged.");
        Text("Each attack advances logical time to readiness. This is not the live server or real-time cooldown.");
        var settings=new HBoxContainer();body.AddChild(settings);
        settings.AddChild(new Label{Text="A level"});FirstLevel=new SpinBox{MinValue=1,MaxValue=20,Step=1,Value=1};settings.AddChild(FirstLevel);
        settings.AddChild(new Label{Text="B level"});SecondLevel=new SpinBox{MinValue=1,MaxValue=20,Step=1,Value=1};settings.AddChild(SecondLevel);
        Seed=new OptionButton();Seed.AddItem("Seed 0: ordinary",0);Seed.AddItem("Seed 23: critical",23);Seed.AddItem("Seed 12: miss",12);settings.AddChild(Seed);
        CreateButton=Button(body,"Create a separate NEW scenario",()=>
        {
            int a=(int)FirstLevel.Value,b=(int)SecondLevel.Value;uint seed=(uint)Seed.GetSelectedId();string parent=JournalParent;
            return ()=>{Session.Create(parent,a,b,seed);};
        });
        Text("Store path (copy this to reopen after exit):");
        PathInput=new LineEdit{PlaceholderText="Explicit new-combat-journal-v1-* directory only",SizeFlagsHorizontal=SizeFlags.ExpandFill};body.AddChild(PathInput);
        var openRow=new HBoxContainer();body.AddChild(openRow);
        OpenButton=Button(openRow,"Open typed NEW journal",()=>{string path=PathInput.Text;return ()=>{Session.Open(path);};});
        RecoverButton=Button(openRow,"Recover current journal",()=>()=>{Session.Recover();});
        Health=Text("No journal loaded.",22);
        var attacks=new HBoxContainer();body.AddChild(attacks);
        FirstAttack=Button(attacks,"Advance + A attacks B",()=>()=>{Session.Attack(0);});
        SecondAttack=Button(attacks,"Advance + B attacks A",()=>()=>{Session.Attack(1);});
        RetryButton=Button(body,"Replay last exact request (no second damage)",()=>()=>{Session.Retry();});
        Result=Text("No attack yet.",18);Status=Text("");
        Text("Only verified journal receipts are displayed as damage. No old save import, equipment authority, skills, rewards, network or power-loss guarantee.");
        if(InitialStore.Length>0)Session.Open(InitialStore);
        RefreshView();
    }
    private Button Button(Node parent,string text,Func<Action> capture)
    {
        var button=new Button{Text=text,CustomMinimumSize=new Vector2(0,38),SizeFlagsHorizontal=SizeFlags.ExpandFill};parent.AddChild(button);
        button.ButtonDown+=()=>{if(!button.Disabled)armed[button]=(Session.Generation,capture());};
        button.Pressed+=()=>
        {
            if(!armed.Remove(button,out var action)||action.Generation!=Session.Generation||button.Disabled)return;
            action.Apply();RefreshView();
        };
        return button;
    }
    public void RefreshView()
    {
        if(Session.StorePath.Length>0)PathInput.Text=Session.StorePath;
        var s=Session.Snapshot;
        Health.Text=s is null?"No verified current HP. Recover before attacking.":
            $"A L{s.Actors[0].Level}: {s.Actors[0].CurrentHp}/{s.Actors[0].MaximumHp} HP     B L{s.Actors[1].Level}: {s.Actors[1].CurrentHp}/{s.Actors[1].MaximumHp} HP\nRevision {s.Revision} | seed {s.ProbabilitySeed} | stored receipts {s.ReceiptCount}";
        Result.Text=Session.LastResult;Status.Text=Session.Status;
        FirstAttack.Disabled=SecondAttack.Disabled=!Session.CanAttack;
        RetryButton.Disabled=!Session.CanRetry;RecoverButton.Disabled=Session.StorePath.Length==0;
        CreateButton.Disabled=!Session.CanSwitch||JournalParent.Length==0;OpenButton.Disabled=!Session.CanSwitch;
    }
    public override void _Notification(int what)
    {
        if(what==NotificationWMWindowFocusOut){armed.Clear();Session.InvalidateHeldInput();}
    }
    public override void _ExitTree(){armed.Clear();Session.InvalidateHeldInput();}
}
