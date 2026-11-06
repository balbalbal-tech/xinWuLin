using Godot;
using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.NewCombatProcess;
using XinWuLin.NewCombatJournal;
using XinWuLin.NewCombatArena;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;

namespace XinWuLin.NewCombatDemo;

/// <summary>Only the explicitly selected ServiceQa scene executes these synthetic fixtures.</summary>
public partial class ServiceQa : Node
{
    private ServiceRoot? ui;
    private int checks,clicks;
    private readonly List<string> names=new();
    private void Check(bool value,string name)
    {if(!value)throw new InvalidOperationException(name);checks++;names.Add(name);GD.Print("PASS "+name);}
    private async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Pointer(Button b,bool down)
    {
        var p=b.GetGlobalRect().GetCenter();Input.ParseInputEvent(new InputEventMouseMotion{Position=p,GlobalPosition=p});await Frames(1);
        Input.ParseInputEvent(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=down,ButtonMask=down?MouseButtonMask.Left:(MouseButtonMask)0});await Frames(2);
    }
    private async Task Idle()
    {
        var time=System.Diagnostics.Stopwatch.StartNew();
        while(ui!.Session!.Busy){if(time.ElapsedMilliseconds>12000)throw new TimeoutException("UI operation did not finish");await Frames(1);}
        await Frames(2);
    }
    private async Task Click(Button b)
    {Check(!b.Disabled,"enabled native click: "+b.Text);await Pointer(b,true);await Pointer(b,false);clicks++;await Idle();}
    private async Task Create(int level=1,int seed=0)
    {
        ui!.FirstLevel.Value=level;ui.SecondLevel.Value=1;ui.Seed.Select(seed);await Click(ui.CreateButton);
        Check(ui.Session!.Snapshot is {Revision:0},"fresh independent scenario");
    }
    private object[] Loaded()
    {
        var assemblies=new[]{typeof(ServiceRoot).Assembly,typeof(LocalService).Assembly,typeof(JournalStore).Assembly,typeof(TestArena).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly};
        return assemblies.Select(a=>
        {
            string path=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/"+a.GetName().Name+".dll");
            return (object)new{name=a.GetName().Name,mvid=a.ManifestModule.ModuleVersionId,location=a.Location,persistedPath=path,
                persistedSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant()};
        }).ToArray();
    }
    public override async void _Ready()
    {
        var args=OS.GetCmdlineUserArgs();string Arg(string key)=>args[Array.IndexOf(args,key)+1];
        string output="",phase="",parent="";bool passed=false;string? failure=null;
        try
        {
            foreach(string key in new[]{"--qa-result","--phase","--owned-parent","--dotnet","--service-app"})if(!args.Contains(key))throw new ArgumentException("Missing "+key);
            output=Arg("--qa-result");phase=Arg("--phase");parent=Arg("--owned-parent");
            GetTree().Root.Size=new Vector2I(960,700);
            ui=new ServiceRoot{OwnedParent=parent,DotnetPath=Arg("--dotnet"),ServiceApplication=Arg("--service-app")};AddChild(ui);await Frames(8);
            Check(ui.Session is not null,"session initialized");
            if(phase=="reopen")
            {
                var handoff=JsonSerializer.Deserialize<Handoff>(File.ReadAllText(Path.Combine(parent,"ui-handoff.json")))!;
                Check(ui.Session!.Pending?.RequestId==handoff.Request,"second UI process recovered exact durable request");
                Check(ui.Session.Snapshot is null,"startup does not present cached HP as current");
                Check(ui.CreateButton.Disabled&&ui.OpenButton.Disabled&&ui.FirstAttack.Disabled&&ui.SecondAttack.Disabled,"reopened pending blocks unrelated actions");
                Check(!await ui.Session.Create(2,1,0)&&!await ui.Session.Open(Guid.NewGuid())&&!await ui.Session.Attack(0),"direct methods also retain pending gate");
                await Click(ui.RetryButton);
                Check(ui.Session.Pending is null&&ui.Session.LastReceiptReply?.Receipt?.Command.CommandId==handoff.Request,"second native UI retry acknowledges original identity");
                Check(ui.Session.LastReceiptReply!.Kind==ReplyKind.Replay&&ui.Session.Snapshot!.Revision==1&&ui.Session.Snapshot.Actors[1].CurrentHp==80,"reopened UI replay does not apply another hit");
                Check(ui.Result.Text.Contains("HISTORICAL REPLAY")&&ui.Result.Text.Contains("damage 20"),"historical receipt labelled separately");
                await Task.Delay(800);await Click(ui.FirstAttack);
                Check(ui.Session.Snapshot!.Revision==2&&ui.Session.Snapshot.Actors[1].CurrentHp==60,"new explicit action after real cooldown deals next hit");
            }
            else if(phase=="crash")
            {
                await Create();
                ui.Session!.BeforeAcknowledgmentForTest=reply=>
                {
                    Check(reply.Kind==ReplyKind.Committed&&reply.Receipt is not null,"exit seam follows actual service commit");
                    Check(ui.Session.Pending?.RequestId==reply.RequestId,"durable request remains before ack");
                    Check(reply.Snapshot!.Revision==1&&reply.Snapshot.Actors[1].CurrentHp==80,"service committed HP80 before UI exit");
                    File.WriteAllText(Path.Combine(parent,"ui-handoff.json"),JsonSerializer.Serialize(new Handoff(reply.ScenarioId,reply.RequestId)));
                    File.WriteAllText(output,JsonSerializer.Serialize(new{passed=true,phase,assertions=checks,nativeClicks=clicks,names,expectedExit=93,loaded=Loaded()},new JsonSerializerOptions{WriteIndented=true}));
                    System.Environment.Exit(93);
                };
                await Click(ui.FirstAttack);throw new InvalidOperationException("expected process exit did not occur");
            }
            else if(phase=="initial")
            {
                Check(ui.FirstAttack.Disabled&&ui.SecondAttack.Disabled&&ui.RetryButton.Disabled,"empty startup has no invented snapshot");
                await Create();await Click(ui.FirstAttack);
                Check(ui.Session!.Snapshot!.Revision==1&&ui.Session.Snapshot.Actors[1].CurrentHp==80,"native service attack commits20 and currentHP80");
                Check(ui.Result.Text.Contains("COMMITTED RECEIPT")&&ui.Result.Text.Contains("damage 20"),"display consumes actual service receipt");
                await Click(ui.FirstAttack);
                Check(ui.Session.Status=="Rejected: cooldown_pending"&&ui.Session.Snapshot!.Revision==1&&ui.Session.Snapshot.Actors[1].CurrentHp==80,"rapid second native attack rejected by service clock");
                Check(ui.Session.Pending is null,"known cooldown rejection is acknowledged without damage");
                await Task.Delay(800);await Click(ui.FirstAttack);
                Check(ui.Session.Snapshot!.Revision==2&&ui.Session.Snapshot.Actors[1].CurrentHp==60,"elapsed real cooldown admits next hit");
                await Click(ui.SecondAttack);Check(ui.Session.Snapshot!.Actors[0].CurrentHp==80&&ui.Session.Snapshot.Revision==3,"other actor attack uses its own ready time and current revisions");
                await Click(ui.ReadButton);Check(ui.Session.Snapshot!.Revision==3&&ui.Session.Snapshot.Actors[1].CurrentHp==60,"read refresh never applies receipt damage again");
                await Create(2);await Click(ui.FirstAttack);Check(ui.Result.Text.Contains("damage 23")&&ui.Session.Snapshot!.Actors[1].CurrentHp==77,"service level2 damage23");
                await Create(1,1);await Click(ui.FirstAttack);Check(ui.Result.Text.Contains("CRITICAL")&&ui.Result.Text.Contains("damage 30"),"service critical30");
                await Create(1,2);await Click(ui.FirstAttack);Check(ui.Result.Text.Contains("MISS")&&ui.Result.Text.Contains("damage 0")&&ui.Session.Snapshot!.Actors[1].CurrentHp==100,"service miss0 no HP change");
                await Create();await Pointer(ui.FirstAttack,true);
                Task<bool> switched=ui.Session!.Create(1,1,0);ui.RefreshView();await switched;ui.RefreshView();await Pointer(ui.FirstAttack,false);await Idle();
                Check(ui.Session.Snapshot!.Revision==0,"old held release cannot attack replacement scenario");
                await Pointer(ui.FirstAttack,true);ui.Notification((int)Control.NotificationWMWindowFocusOut);await Pointer(ui.FirstAttack,false);await Idle();
                Check(ui.Session.Snapshot!.Revision==0,"simulated focus loss cancels held release");
                await Click(ui.FirstAttack);Check(ui.Session.Snapshot!.Revision==1,"fresh press remains functional");
                foreach(int width in new[]{960,640})
                {
                    GetTree().Root.Size=new Vector2I(width,700);await Frames(8);
                    foreach(var b in new[]{ui.CreateButton,ui.OpenButton,ui.ReadButton,ui.ReconnectButton,ui.FirstAttack,ui.SecondAttack,ui.RetryButton})
                    {var r=b.GetGlobalRect();Check(r.Position.X>=0&&r.End.X<=width&&r.Position.Y>=0&&r.End.Y<=700,$"button fits {width}x700: "+b.Text);}
                }
                // A real held writer causes an unresolved request, never a fake known absence.
                Guid scenario=ui.Session.Snapshot!.ScenarioId;
                string lockPath=Path.Combine(parent,JournalStore.DirectoryPrefix+scenario.ToString("N"),"writer.lock");
                Guid pending;
                using(var held=new FileStream(lockPath,FileMode.Open,System.IO.FileAccess.ReadWrite,FileShare.None))
                {
                    await Click(ui.ReadButton);pending=ui.Session.Pending!.RequestId;
                    Check(ui.Session.Snapshot is null&&ui.CreateButton.Disabled&&ui.OpenButton.Disabled&&ui.FirstAttack.Disabled,"unavailable request retains pending and clears current HP");
                    await Click(ui.RetryButton);Check(ui.Session.Pending!.RequestId==pending,"busy retry preserves exact durable identity");
                }
                await Click(ui.ReconnectButton);Check(ui.Session.Pending!.RequestId==pending&&ui.FirstAttack.Disabled,"reconnect does not discard pending identity");
                await Click(ui.RetryButton);Check(ui.Session.Pending is null&&ui.Session.Snapshot!.Revision==1,"same pending read resolves without combat mutation");
            }
            else throw new ArgumentException("Unknown phase");
            passed=true;
        }
        catch(Exception e){failure=e.ToString();GD.PrintErr(e);}
        finally
        {
            if(output.Length>0)File.WriteAllText(output,JsonSerializer.Serialize(new{passed,phase,assertions=checks,nativeClicks=clicks,names,failure,loaded=Loaded(),
                scope="Real Godot native control events and child service in trusted local NEW files. No Host, old saves, OS focus, pixels, device or external authentication."},new JsonSerializerOptions{WriteIndented=true}));
            ui?.QueueFree();ui=null;await Frames(3);GC.Collect();GC.WaitForPendingFinalizers();await Frames(2);GetTree().Quit(passed?0:1);
        }
    }
    private sealed record Handoff(Guid Scenario,Guid Request);
}
