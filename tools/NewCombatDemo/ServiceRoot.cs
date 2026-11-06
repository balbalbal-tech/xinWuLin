using Godot;
using XinWuLin.NewCombatProcess;
using XinWuLin.SourceAlignedDamage;

namespace XinWuLin.NewCombatDemo;

/// <summary>Optional ServiceMain scene, never installed in the ordinary game.</summary>
public partial class ServiceRoot : Control
{
    public string OwnedParent { get; set; } = "";
    public string DotnetPath { get; set; } = "";
    public string ServiceApplication { get; set; } = "";
    public ServiceSession? Session { get; private set; }
    public SpinBox FirstLevel { get; private set; } = null!;
    public SpinBox SecondLevel { get; private set; } = null!;
    public OptionButton Seed { get; private set; } = null!;
    public LineEdit Scenario { get; private set; } = null!;
    public Button CreateButton { get; private set; } = null!;
    public Button OpenButton { get; private set; } = null!;
    public Button ReadButton { get; private set; } = null!;
    public Button ReconnectButton { get; private set; } = null!;
    public Button FirstAttack { get; private set; } = null!;
    public Button SecondAttack { get; private set; } = null!;
    public Button RetryButton { get; private set; } = null!;
    public Label Health { get; private set; } = null!;
    public Label Result { get; private set; } = null!;
    public Label Status { get; private set; } = null!;
    private readonly Dictionary<Button,(long Generation,Func<Task<bool>> Apply)> armed=new();
    private bool exited;
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var args=OS.GetCmdlineUserArgs();
        for(int i=0;i+1<args.Length;i++)
        {
            if(args[i]=="--owned-parent"&&OwnedParent.Length==0)OwnedParent=args[i+1];
            if(args[i]=="--dotnet"&&DotnetPath.Length==0)DotnetPath=args[i+1];
            if(args[i]=="--service-app"&&ServiceApplication.Length==0)ServiceApplication=args[i+1];
        }
        var margin=new MarginContainer();AddChild(margin);margin.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        foreach(string edge in new[]{"left","right","top","bottom"})margin.AddThemeConstantOverride("margin_"+edge,12);
        var scroll=new ScrollContainer{HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};margin.AddChild(scroll);
        var body=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};body.AddThemeConstantOverride("separation",6);scroll.AddChild(body);
        Label Text(string text,int size=16)
        {var l=new Label{Text=text,AutowrapMode=TextServer.AutowrapMode.WordSmart,SizeFlagsHorizontal=SizeFlags.ExpandFill};l.AddThemeFontSizeOverride("font_size",size);body.AddChild(l);return l;}
        Text("NEW service combat",26);
        Text("Separate synthetic actors and files. Existing game damage 25/27 is unchanged.");
        Text("A real local child service owns damage and the 750ms cooldown. UI sends no HP, damage or timestamp.");
        var levels=new HBoxContainer();body.AddChild(levels);
        levels.AddChild(new Label{Text="A level"});FirstLevel=new SpinBox{MinValue=1,MaxValue=20,Value=1,Step=1};levels.AddChild(FirstLevel);
        levels.AddChild(new Label{Text="B level"});SecondLevel=new SpinBox{MinValue=1,MaxValue=20,Value=1,Step=1};levels.AddChild(SecondLevel);
        Seed=new OptionButton();Seed.AddItem("Ordinary 0",0);Seed.AddItem("Critical 23",23);Seed.AddItem("Miss 12",12);levels.AddChild(Seed);
        CreateButton=Button(body,"Create separate NEW scenario",()=>{int a=(int)FirstLevel.Value,b=(int)SecondLevel.Value;uint seed=(uint)Seed.GetSelectedId();return ()=>Session!.Create(a,b,seed);});
        Scenario=new LineEdit{PlaceholderText="Explicit NEW scenario GUID",SizeFlagsHorizontal=SizeFlags.ExpandFill};body.AddChild(Scenario);
        var open=new HBoxContainer();body.AddChild(open);
        OpenButton=Button(open,"Open scenario",()=>{string text=Scenario.Text;return ()=>Guid.TryParse(text,out var id)?Session!.Open(id):Task.FromResult(false);});
        ReadButton=Button(open,"Read current HP",()=>()=>Session!.Read());
        ReconnectButton=Button(open,"Reconnect service",()=>()=>Task.FromResult(Session!.Reconnect()));
        Health=Text("Current HP not verified.",20);
        var attacks=new HBoxContainer();body.AddChild(attacks);
        FirstAttack=Button(attacks,"A attacks B",()=>()=>Session!.Attack(0));
        SecondAttack=Button(attacks,"B attacks A",()=>()=>Session!.Attack(1));
        RetryButton=Button(body,"Retry retained request",()=>()=>Session!.Retry());
        Result=Text("No attack receipt.");Status=Text("");
        Text("Unresolved intent stays on disk. Reconnect/restart then Retry; no new action or scenario switch until resolved. Receipts are historical; current HP is separate.");
        try
        {
            if(OwnedParent.Length==0||DotnetPath.Length==0||ServiceApplication.Length==0)throw new ArgumentException("Supply --owned-parent, --dotnet and --service-app.");
            Session=new(OwnedParent,DotnetPath,ServiceApplication);Session.Reconnect();
        }
        catch(Exception e){Status.Text="Startup blocked: "+e.Message;}
        RefreshView();
    }
    private Button Button(Node parent,string text,Func<Func<Task<bool>>> capture)
    {
        var b=new Button{Text=text,CustomMinimumSize=new Vector2(0,36),SizeFlagsHorizontal=SizeFlags.ExpandFill};parent.AddChild(b);
        b.ButtonDown+=()=>{if(!b.Disabled&&Session is not null)armed[b]=(Session.Generation,capture());};
        b.Pressed+=async()=>
        {
            if(Session is null||!armed.Remove(b,out var action)||action.Generation!=Session.Generation||b.Disabled)return;
            try{Task<bool> work=action.Apply();RefreshView();await work;if(!exited)RefreshView();}
            catch(Exception e){if(!exited){Session.InvalidateHeldInput();Status.Text="Operation blocked: "+e.GetType().Name;RefreshButtons();}}
        };
        return b;
    }
    private void RefreshButtons()
    {
        CreateButton.Disabled=OpenButton.Disabled=!(Session?.CanNew??false);
        FirstAttack.Disabled=SecondAttack.Disabled=!(Session?.CanAttack??false);
        ReadButton.Disabled=!(Session?.CanNew??false)||Session!.RememberedScenario is null;
        RetryButton.Disabled=!(Session?.CanRetry??false);
        ReconnectButton.Disabled=Session is null||Session.Busy;
    }
    public void RefreshView()
    {
        if(Session is not null)
        {
            if(Session.RememberedScenario is { } id)Scenario.Text=id.ToString();
            var s=Session.Snapshot;
            Health.Text=s is null?"Current HP not verified. No local damage assumed.":$"A L{s.Actors[0].Level}: {s.Actors[0].CurrentHp}/{s.Actors[0].MaximumHp} HP | B L{s.Actors[1].Level}: {s.Actors[1].CurrentHp}/{s.Actors[1].MaximumHp} HP\nCurrent revision {s.Revision}";
            if(Session.LastReceiptReply is { Receipt: { } r } reply)
            {
                var d=r.Arithmetic;string kind=d.Outcome==DamageOutcome.Miss?"MISS":d.ProbabilityTrace.Any(p=>p.Stage=="critical"&&p.Passed)?"CRITICAL":"HIT";
                Result.Text=$"{(reply.Kind==ReplyKind.Replay?"HISTORICAL REPLAY, no new damage":"COMMITTED RECEIPT")} | {kind} | damage {d.Damage}\nReceipt HP {d.HpBefore} -> {d.HpAfter}; revision {r.ArenaRevisionAfter}\nRequest {r.Command.CommandId}";
            }
            else Result.Text="No attack receipt for this scenario.";
            Status.Text=Session.Status+(Session.Pending is { } p?$"\nPending {p.Operation}: {p.RequestId}":"");
        }
        RefreshButtons();
    }
    public override void _Notification(int what)
    {if(what==NotificationWMWindowFocusOut){armed.Clear();Session?.InvalidateHeldInput();}}
    public override void _ExitTree(){exited=true;armed.Clear();Session?.Dispose();}
}
