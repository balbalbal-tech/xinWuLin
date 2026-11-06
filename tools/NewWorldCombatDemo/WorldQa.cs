using Godot;
using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatWorldJournal;
using XinWuLin.NewCombatWorldProcess;
using XinWuLin.NewCombatWorldClient;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;
namespace XinWuLin.NewWorldCombatDemo;

// Explicit QA scene only. Fresh canaries and real child service; no game scene/global autoload.
public partial class WorldQa:Node
{
    private WorldRoot? ui;private int checks,clicks;private readonly List<string> names=new();
    private sealed record Handoff(string World,string Client,Guid Pending);
    private void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);checks++;names.Add(name);GD.Print("PASS "+name);}
    private async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Idle()
    {var watch=System.Diagnostics.Stopwatch.StartNew();while(ui?.Session is null||ui.Session.Busy){if(watch.ElapsedMilliseconds>12000)throw new TimeoutException("world_ui_idle");await Frames(1);}await Frames(3);}
    private async Task Pointer(Button b,bool down)
    {
        var pos=b.GetGlobalRect().GetCenter();Input.ParseInputEvent(new InputEventMouseMotion{Position=pos,GlobalPosition=pos});await Frames(1);
        Input.ParseInputEvent(new InputEventMouseButton{Position=pos,GlobalPosition=pos,ButtonIndex=MouseButton.Left,Pressed=down,ButtonMask=down?MouseButtonMask.Left:(MouseButtonMask)0});await Frames(2);
    }
    private async Task Click(Button b){Check(!b.Disabled,"enabled native click: "+b.Text);await Pointer(b,true);await Pointer(b,false);clicks++;await Idle();}
    private async Task Act(WorldAction action)=>await Click(ui!.Actions[action]);
    private object[] Loaded()=>new[]{typeof(WorldRoot).Assembly,typeof(WorldClientSession).Assembly,typeof(WorldService).Assembly,typeof(WorldJournal).Assembly,typeof(SyntheticWorld).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly}.Select(a=>
    {string p=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/"+a.GetName().Name+".dll");return(object)new{name=a.GetName().Name,mvid=a.ManifestModule.ModuleVersionId,location=a.Location,persistedPath=p,persistedSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant()};}).ToArray();
    public override async void _Ready()
    {
        var args=OS.GetCmdlineUserArgs();string Arg(string key)=>args[Array.IndexOf(args,key)+1];string output="",phase="",fixtures="";bool passed=false;string? failure=null;
        try
        {
            foreach(var key in new[]{"--qa-result","--phase","--fixtures","--dotnet","--service-app"})if(!args.Contains(key))throw new ArgumentException(key);
            output=Arg("--qa-result");phase=Arg("--phase");fixtures=Arg("--fixtures");GetTree().Root.Size=new Vector2I(960,720);
            string world,client;
            if(phase is "initial" or "replay")
            {
                Directory.CreateDirectory(fixtures);var made=WorldJournal.CreateNew(fixtures,new(Guid.NewGuid(),1,1,Guid.NewGuid(),1,Guid.NewGuid(),1,0));Check(made.Accepted&&made.Store is not null,"fresh NEW world created only by QA setup");world=made.Store!.StorePath;client=Path.Combine(fixtures,"ui-client");Directory.CreateDirectory(client);
            }
            else
            {var previous=JsonSerializer.Deserialize<Handoff>(File.ReadAllText(Path.Combine(fixtures,"handoff.json")))!;world=previous.World;client=previous.Client;}
            if(phase=="replay")
            {
                var current=WorldJournal.OpenExisting(world).Store!.Read().Current!;var request=WorldWire.Request(current,WorldAction.Attack);
                using(var box=WorldOutbox.OpenOrCreate(client,current))
                {box.Prepare(current,request);var service=WorldService.Open(world);using(service.Service!){var reply=service.Service!.Handle(request);Check(reply.Kind==WorldReplyKind.Committed&&reply.Current!.Target.Hp==80,"pre-GUI real service priming commits but intentionally leaves outbox unacknowledged");}}
            }
            ui=new WorldRoot{DotnetPath=Arg("--dotnet"),ServiceApplication=Arg("--service-app"),ExactWorldPath=world,OwnedClientParent=client,ServiceWitness=Path.Combine(fixtures,phase+".service-witness.json")};AddChild(ui);await Idle();
            Check(ui.Session!.Snapshot is not null,"real service current world received");
            if(phase=="replay")
            {
                Check(ui.Session.Pending is not null&&ui.Session.Snapshot!.Target.Hp==80&&ui.Board.FeedbackCount==0,"GUI open with committed pending history has no synthetic hit flash");
                await Click(ui.RetryButton);Check(ui.Session.LastReply?.Kind==WorldReplyKind.Replay&&ui.Session.Pending is null&&ui.Session.Snapshot!.Target.Hp==80,"native Retry replays earlier service commit without HP loss");
                Check(ui.Board.FeedbackCount==0&&!ui.Board.FeedbackActive,"Replay does not emit new visual damage event");
                await Task.Delay(800);await Act(WorldAction.Attack);Check(ui.Session.Snapshot!.Target.Hp==60&&ui.Board.FeedbackCount==1&&ui.Board.FeedbackText=="-20","fresh Committed hit after Replay emits one actual20 cue");
                await Click(ui.ReadButton);Check(ui.Board.FeedbackCount==1,"Read after replay-followup hit does not duplicate cue");
            }
            else if(phase=="initial")
            {
                Check(ui.Session.Snapshot!.Target.Hp==100&&ui.Session.Snapshot.Revision==0,"initial GUI is fresh HP100 revision0");
                await Act(WorldAction.Left);Check(ui.Session.Snapshot!.OwnerPosition.X==-.5&&ui.Session.Snapshot.Revision==1,"native Left persisted service position minus0.5");
                await Task.Delay(300);await Act(WorldAction.Left);Check(ui.Session.Snapshot!.OwnerPosition.X==-1&&ui.Session.Snapshot.Revision==2,"second native Left persisted position minus1");
                await Act(WorldAction.Attack);Check(ui.Session.Snapshot!.Target.Hp==100&&ui.Session.Snapshot.Revision==2&&ui.Session.Pending is null,"outside NEW range rejected without HP or pending mutation");
                await Task.Delay(300);await Act(WorldAction.Right);Check(ui.Session.Snapshot!.OwnerPosition.X==-.5&&ui.Session.Snapshot.Revision==3,"native Right returns to range with movement revision");
                await Act(WorldAction.Attack);Check(ui.Session.Snapshot!.Target.Hp==80&&ui.Session.Snapshot.Revision==4,"real service native Attack commits damage20 andHP80");
                Check(ui.Board.FeedbackCount==1&&ui.Board.FeedbackActive&&ui.Board.FeedbackText=="-20"&&ui.Board.LastVisualRequestId==ui.Session.LastReply!.RequestId,"new acknowledged hit emits one visual cue bound to request");
                Check(ui.Receipt.Text.Contains("damage20")&&ui.State.Text.Contains("HP80/100"),"UI receipt and confirmed HP are separate live fields");
                await Click(ui.ReadButton);Check(ui.Session.Snapshot!.Target.Hp==80&&ui.Session.Snapshot.Revision==4,"Read never reapplies historical damage");Check(ui.Board.FeedbackCount==1,"Read of confirmed snapshot does not repeat cue");
                await Pointer(ui.Actions[WorldAction.Attack],true);ui.Notification((int)Control.NotificationWMWindowFocusOut);await Pointer(ui.Actions[WorldAction.Attack],false);await Idle();Check(ui.Session.Snapshot!.Revision==4,"simulated focus loss cancels held attack release");
                await Pointer(ui.Actions[WorldAction.Attack],true);var refresh=ui.Session.Read();ui.RefreshView();await refresh;ui.RefreshView();await Pointer(ui.Actions[WorldAction.Attack],false);await Idle();Check(ui.Session.Snapshot!.Revision==4,"intervening current-state read invalidates old held release");
                foreach(int width in new[]{960,640})
                {
                    GetTree().Root.Size=new Vector2I(width,720);await Frames(8);
                    foreach(var b in ui.Actions.Values.Concat(new[]{ui.RetryButton,ui.ReadButton,ui.ReconnectButton}))
                    {var r=b.GetGlobalRect();Check(r.Position.X>=0&&r.End.X<=width&&r.Position.Y>=0&&r.End.Y<=720,$"button geometry fits {width}x720: "+b.Text);}
                }
                await Task.Delay(800);Guid pending;
                using(var held=new FileStream(Path.Combine(world,"writer.lock"),FileMode.Open,System.IO.FileAccess.ReadWrite,FileShare.None))
                {
                    await Act(WorldAction.Attack);pending=ui.Session.Pending!.RequestId;
                    Check(ui.Actions.Values.All(b=>b.Disabled)&&!ui.RetryButton.Disabled,"real world lock refusal retains intent and disables new GUI actions");
                    await Click(ui.RetryButton);Check(ui.Session.Pending!.RequestId==pending,"native busy Retry preserves exact original ID");
                }
                await Click(ui.ReadButton);Check(ui.Session.Pending!.RequestId==pending&&ui.Session.Snapshot!.Target.Hp==80&&ui.Actions[WorldAction.Attack].Disabled,"successful native Read preserves unresolved command");
                Check(!await ui.Session.Act(WorldAction.Right),"direct facade action is also blocked by pending");Check(ui.Board.FeedbackCount==1,"busy Retry and successful Read do not create hit cues");
                string box=Path.Combine(client,WorldOutbox.Prefix+ui.Session.Snapshot!.WorldId.ToString("N"));
                var requests=Directory.GetFiles(box,"*.request.json").OrderBy(x=>x).ToArray();string retained=requests[^1];string reply=retained.Replace(".request.json",".reply.json");Check(!File.Exists(reply),"GUI pending request has no ack before close");
                File.Copy(retained,Path.Combine(fixtures,"pending-before-close.json"),false);File.WriteAllText(Path.Combine(fixtures,"handoff.json"),JsonSerializer.Serialize(new Handoff(world,client,pending)));
            }
            else if(phase=="reopen")
            {
                var prior=JsonSerializer.Deserialize<Handoff>(File.ReadAllText(Path.Combine(fixtures,"handoff.json")))!;
                Check(ui.Session.Pending?.RequestId==prior.Pending&&ui.Session.Snapshot!.Target.Hp==80&&ui.Session.Snapshot.Revision==4,"second real GUI restores exact pending ID and worldHP80 revision4");
                Check(ui.Actions.Values.All(b=>b.Disabled),"restored pending blocks new movement and attack");Check(ui.Board.FeedbackCount==0&&ui.Session.VisualEvent is null,"reopened old acknowledged Committed receipt does not flash as new");
                await Click(ui.ReconnectButton);Check(ui.Session.Pending?.RequestId==prior.Pending&&ui.Actions[WorldAction.Attack].Disabled,"native reconnect keeps pending identity");
                await Task.Delay(800);await Click(ui.RetryButton);
                Check(ui.Session.Pending is null&&ui.Session.LastReply?.RequestId==prior.Pending&&ui.Session.LastReply.Kind==WorldReplyKind.Committed,"second GUI resolves originally uncommitted identity exactly once");
                Check(ui.Session.Snapshot!.Target.Hp==60&&ui.Session.Snapshot.Revision==5,"pending resolution advances HP80to60 and revision4to5 once");Check(ui.Board.FeedbackCount==1&&ui.Board.LastVisualRequestId==prior.Pending,"newly resolved Committed pending request emits exactly one cue");
                await Click(ui.ReadButton);Check(ui.Session.Snapshot!.Target.Hp==60&&ui.Session.Snapshot.Revision==5,"reopened current-state Read has no second subtraction");Check(ui.Board.FeedbackCount==1,"reopened Read does not duplicate cue");await Task.Delay(800);Check(!ui.Board.FeedbackActive&&ui.Session.Snapshot!.Target.Hp==60,"presentation timer expires without mutating HP");
            }
            else throw new ArgumentException("phase");
            passed=true;
        }
        catch(Exception e){failure=e.ToString();GD.PrintErr(e);}
        finally
        {
            if(output.Length>0)File.WriteAllText(output,JsonSerializer.Serialize(new{passed,phase,assertions=checks,nativeClicks=clicks,names,failure,loaded=Loaded(),scope="NEW GUI/current world schematic and real local child service only; QA scene constructs Root, not Main route proof; no actual25/27 or old saves."},new JsonSerializerOptions{WriteIndented=true}));
            ui?.QueueFree();ui=null;await Frames(4);GC.Collect();GC.WaitForPendingFinalizers();await Frames(2);GetTree().Quit(passed?0:1);
        }
    }
}
