using Godot;
using XinWuLin.NewCombatWorldProcess;
using XinWuLin.SourceAlignedDamage;
namespace XinWuLin.NewWorldCombatDemo;

public partial class WorldRoot:Control
{
    public string DotnetPath{get;set;}="";public string ServiceApplication{get;set;}="";
    public string ExactWorldPath{get;set;}="";public string OwnedClientParent{get;set;}="";public string? ServiceWitness{get;set;}
    public WorldViewSession? Session{get;private set;}
    public Dictionary<WorldAction,Button> Actions{get;}=new();
    public Button RetryButton{get;private set;}=null!;public Button ReadButton{get;private set;}=null!;public Button ReconnectButton{get;private set;}=null!;
    public Label State{get;private set;}=null!;public Label Receipt{get;private set;}=null!;public Label Status{get;private set;}=null!;public WorldBoard Board{get;private set;}=null!;
    private readonly Dictionary<Button,long> armed=new();private bool exited;
    public override async void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);var args=OS.GetCmdlineUserArgs();
        for(int i=0;i+1<args.Length;i++)
        {if(args[i]=="--dotnet"&&DotnetPath.Length==0)DotnetPath=args[i+1];if(args[i]=="--service-app"&&ServiceApplication.Length==0)ServiceApplication=args[i+1];if(args[i]=="--world"&&ExactWorldPath.Length==0)ExactWorldPath=args[i+1];if(args[i]=="--client-parent"&&OwnedClientParent.Length==0)OwnedClientParent=args[i+1];}
        var margin=new MarginContainer();AddChild(margin);margin.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);foreach(string edge in new[]{"left","right","top","bottom"})margin.AddThemeConstantOverride("margin_"+edge,12);
        var scroll=new ScrollContainer{HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};margin.AddChild(scroll);var body=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};scroll.AddChild(body);body.AddThemeConstantOverride("separation",6);
        Label Text(string text,int font=15){var label=new Label{Text=text,AutowrapMode=TextServer.AutowrapMode.WordSmart,SizeFlagsHorizontal=SizeFlags.ExpandFill};label.AddThemeFontSizeOverride("font_size",font);body.AddChild(label);return label;}
        Text("NEW world combat · separate local service",23);Text("Synthetic world only. Actual game damage25/27 and old saves are unchanged. Blue ring: NEW 1.5-unit range.");
        Board=new WorldBoard{CustomMinimumSize=new Vector2(0,170),SizeFlagsHorizontal=SizeFlags.ExpandFill};body.AddChild(Board);State=Text("No verified world snapshot.");
        var moves=new GridContainer{Columns=4};body.AddChild(moves);
        foreach(var pair in new[]{(WorldAction.Left,"Left"),(WorldAction.Right,"Right"),(WorldAction.Forward,"Forward"),(WorldAction.Back,"Back")})
        {WorldAction action=pair.Item1;Actions[action]=AddButton(moves,pair.Item2,()=>Session!.Act(action));}
        var combat=new HBoxContainer();body.AddChild(combat);Actions[WorldAction.Attack]=AddButton(combat,"Attack target",()=>Session!.Act(WorldAction.Attack));Actions[WorldAction.Respawn]=AddButton(combat,"Request respawn",()=>Session!.Act(WorldAction.Respawn));
        var tools=new HBoxContainer();body.AddChild(tools);RetryButton=AddButton(tools,"Retry saved intent",()=>Session!.Retry());ReadButton=AddButton(tools,"Read current state",()=>Session!.Read());ReconnectButton=AddButton(tools,"Reconnect",()=>Session!.Connect());
        Receipt=Text("No historical receipt.");Status=Text("Starting...");Text("Last confirmed snapshot is not a new damage event. Pending requests survive restart; read/reconnect never discards them. The service owns position, time and damage.");
        try
        {
            if(new[]{DotnetPath,ServiceApplication,ExactWorldPath,OwnedClientParent}.Any(string.IsNullOrWhiteSpace))throw new ArgumentException("Supply --dotnet, --service-app, --world and --client-parent.");
            Session=new(DotnetPath,ServiceApplication,ExactWorldPath,OwnedClientParent,ServiceWitness);var task=Session.Connect();RefreshView();await task;if(!exited)RefreshView();
        }
        catch(Exception e){if(!exited){Status.Text="Startup blocked: "+e.GetType().Name;RefreshButtons();}}
    }
    private Button AddButton(Node parent,string text,Func<Task<bool>> action)
    {
        var b=new Button{Text=text,CustomMinimumSize=new Vector2(0,36),SizeFlagsHorizontal=SizeFlags.ExpandFill};parent.AddChild(b);
        b.ButtonDown+=()=>{if(!b.Disabled&&Session is not null)armed[b]=Session.Generation;};
        b.Pressed+=async()=>
        {
            if(Session is null||!armed.Remove(b,out long generation)||generation!=Session.Generation||b.Disabled)return;
            try{var task=action();RefreshView();await task;if(!exited)RefreshView();}
            catch(Exception e){if(!exited){Session.InvalidateHeldInput();Status.Text="Input blocked: "+e.GetType().Name;RefreshButtons();}}
        };return b;
    }
    private void RefreshButtons()
    {
        foreach(var pair in Actions)pair.Value.Disabled=!(Session?.CanAct??false);
        RetryButton.Disabled=!(Session?.CanOperate??false)||Session?.Pending is null;
        ReadButton.Disabled=!(Session?.CanOperate??false);ReconnectButton.Disabled=!(Session?.CanReconnect??false);
    }
    public void RefreshView()
    {
        if(Session is not null)
        {
            var s=Session.Snapshot;Board.Present(s,Session.VisualEvent);
            State.Text=s is null?"No verified world snapshot.":$"Last confirmed: owner HP{s.Owner.Hp}/{s.Owner.MaximumHp} at({s.OwnerPosition.X:0.##},{s.OwnerPosition.Z:0.##}) | target HP{s.Target.Hp}/{s.Target.MaximumHp} at({s.TargetPosition.X:0.##},{s.TargetPosition.Z:0.##})\nWorld revision{s.Revision}; target life{s.TargetGeneration}; movement{s.OwnerMovementRevision}; target pose{s.TargetPoseRevision}.";
            if(Session.LastReply is {Receipt:{ } r} reply)
            {
                string prefix=reply.Kind==WorldReplyKind.Replay?"HISTORICAL REPLAY, no new damage":"COMMITTED RECEIPT";
                if(r.AttackReceipt is { } attack)
                {var a=attack.Arithmetic;string kind=a.Outcome==DamageOutcome.Miss?"MISS":a.ProbabilityTrace.Any(x=>x.Stage=="critical"&&x.Passed)?"CRITICAL":"HIT";Receipt.Text=$"{prefix}: {kind}, damage{a.Damage}; receipt HP{a.HpBefore}->{a.HpAfter}\nOperation {r.Command.OperationId}; receipt revision{r.After.Revision}.";}
                else Receipt.Text=$"{prefix}: {r.Command.Kind}; receipt revision{r.After.Revision}.\nOperation {r.Command.OperationId}.";
            }
            else Receipt.Text="No accepted historical receipt in the latest reply.";
            Status.Text=Session.Status+(Session.Pending is { } p?$"\nPending {p.Action}: {p.RequestId}":"");
        }
        RefreshButtons();
    }
    public override void _Notification(int what){if(what==NotificationWMWindowFocusOut){armed.Clear();Session?.InvalidateHeldInput();}}
    public override void _ExitTree(){exited=true;armed.Clear();Session?.Dispose();}
}
