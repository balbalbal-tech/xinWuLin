using Godot;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.NewCombatJournal;
using XinWuLin.NewCombatArena;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;

namespace XinWuLin.NewCombatDemo;

/// <summary>Explicit Qa.tscn only; never auto-runs from the ordinary Main scene.</summary>
public partial class DemoQa : Node
{
    private int checks, clicks;
    private readonly List<string> names=new();
    private DemoRoot? ui;
    private void Check(bool value,string name)
    {if(!value)throw new InvalidOperationException(name);checks++;names.Add(name);GD.Print("PASS "+name);}
    private async Task Frames(int count=3)
    {for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Pointer(Button button,bool down)
    {
        var position=button.GetGlobalRect().GetCenter();
        Input.ParseInputEvent(new InputEventMouseMotion{Position=position,GlobalPosition=position});await Frames(1);
        Input.ParseInputEvent(new InputEventMouseButton{Position=position,GlobalPosition=position,ButtonIndex=MouseButton.Left,
            Pressed=down,ButtonMask=down?MouseButtonMask.Left:(MouseButtonMask)0});await Frames(3);
    }
    private async Task Click(Button button)
    {Check(!button.Disabled,"native click enabled: "+button.Text);await Pointer(button,true);await Pointer(button,false);clicks++;}
    private async Task Create(int a=1,int b=1,int seedIndex=0)
    {
        ui!.FirstLevel.Value=a;ui.SecondLevel.Value=b;ui.Seed.Select(seedIndex);await Click(ui.CreateButton);
        Check(ui.Session.Snapshot is {Revision:0},"new scenario revision zero");
    }
    public override async void _Ready()
    {
        string[] args=OS.GetCmdlineUserArgs();string Arg(string key)=>args[Array.IndexOf(args,key)+1];
        string fixture="",output="",phase="";string? failure=null;bool passed=false;
        try
        {
            if(!args.Contains("--qa-dir")||!args.Contains("--qa-result")||!args.Contains("--phase"))throw new ArgumentException("explicit QA paths/phase required");
            fixture=Path.GetFullPath(Arg("--qa-dir"));output=Path.GetFullPath(Arg("--qa-result"));phase=Arg("--phase");
            if(!Directory.Exists(fixture))throw new ArgumentException("QA parent must exist");
            GetTree().Root.Size=new Vector2I(960,820);
            ui=new DemoRoot{JournalParent=fixture};AddChild(ui);await Frames(8);
            if(phase=="reopen")
            {
                var h=JsonSerializer.Deserialize<Handoff>(File.ReadAllText(Path.Combine(fixture,"handoff.json")))!;
                ui.PathInput.Text=h.Store;await Click(ui.OpenButton);
                Check(ui.Session.Snapshot!.Revision==h.Revision,"second process revision restored");
                Check(ui.Session.Snapshot.Actors[1].CurrentHp==h.TargetHp,"second process HP restored, not fresh");
                Check(ui.Health.Text.Contains($"{h.TargetHp}/100"),"restored HP displayed");
                Check(!ui.Session.CanRetry,"new process does not invent old client command identity");
                await Click(ui.FirstAttack);
                Check(ui.Session.Snapshot!.Revision==h.Revision+1,"second process new action advances one revision");
                Check(ui.Session.Snapshot.Actors[1].CurrentHp==h.TargetHp-20,"second process attacks current HP");
            }
            else if(phase=="initial")
            {
                Check(ui.FirstAttack.Disabled&&ui.RetryButton.Disabled,"no attacks before creation");
                await Create();string original=ui.Session.StorePath;
                Check(ui.Session.Snapshot!.Actors[1].CurrentHp==100,"fresh NEW HP");
                await Click(ui.FirstAttack);
                Check(ui.Session.Snapshot!.Actors[1].CurrentHp==80&&ui.Session.Snapshot.Revision==1,"native attack commits HP80 revision1");
                Check(ui.Result.Text.Contains("damage 20")&&ui.Result.Text.Contains("COMMITTED"),"receipt damage20 displayed");
                await Click(ui.RecoverButton);Check(ui.Session.Snapshot!.Actors[1].CurrentHp==80,"recover preserves damaged HP");
                await Click(ui.RetryButton);Check(ui.Session.Snapshot!.Actors[1].CurrentHp==80&&ui.Session.Snapshot.Revision==1,"exact UI retry no double damage");
                Check(ui.Result.Text.Contains("REPLAY (no new damage)"),"replay visually distinguished");
                await Click(ui.FirstAttack);Check(ui.Session.Snapshot!.Actors[1].CurrentHp==60,"second committed action HP60");
                File.WriteAllText(Path.Combine(fixture,"handoff.json"),JsonSerializer.Serialize(new Handoff(original,2,60)));
                await Create(2,1);await Click(ui.FirstAttack);
                Check(ui.Result.Text.Contains("damage 23")&&ui.Session.Snapshot!.Actors[1].CurrentHp==77,"L2 to L1 uses23 not hardcoded25");
                Check(JournalStore.OpenExisting(original).Snapshot!.Actors[1].CurrentHp==60,"creating separate scenario leaves earlier data unchanged");
                await Create(1,1,1);await Click(ui.FirstAttack);
                Check(ui.Result.Text.Contains("CRITICAL")&&ui.Result.Text.Contains("damage 30"),"critical30 from receipt");
                await Create(1,1,2);await Click(ui.FirstAttack);
                Check(ui.Result.Text.Contains("MISS")&&ui.Result.Text.Contains("damage 0"),"miss0 from receipt");
                Check(ui.Session.Snapshot!.Actors[1].CurrentHp==100&&ui.Session.Snapshot.Revision==1,"miss persists action without HP decrement");
                await Create();
                await Pointer(ui.FirstAttack,true);
                Check(ui.Session.Create(fixture,1,1,0),"replace scenario while old attack held");ui.RefreshView();
                await Pointer(ui.FirstAttack,false);
                Check(ui.Session.Snapshot!.Revision==0,"old held release cannot attack replacement scenario");
                await Click(ui.FirstAttack);Check(ui.Session.Snapshot!.Revision==1,"fresh press works after retirement");
                await Pointer(ui.FirstAttack,true);ui.Notification((int)Control.NotificationWMWindowFocusOut);await Pointer(ui.FirstAttack,false);
                Check(ui.Session.Snapshot!.Revision==1,"simulated focus notification cancels held release");
                foreach(int width in new[]{960,640})
                {
                    GetTree().Root.Size=new Vector2I(width,820);await Frames(8);
                    foreach(var button in new[]{ui.CreateButton,ui.FirstAttack,ui.SecondAttack,ui.RetryButton,ui.OpenButton,ui.RecoverButton})
                    {var r=button.GetGlobalRect();Check(r.Position.X>=0&&r.End.X<=width&&r.Position.Y>=0&&r.End.Y<=820,$"button fits {width}: "+button.Text);}
                }
                // Invalid explicit open must not replace the known current store.
                string current=ui.Session.StorePath;ui.PathInput.Text=Path.Combine(fixture,"not-an-old-save-to-search");await Click(ui.OpenButton);
                Check(ui.Session.StorePath==current&&ui.Session.Snapshot!.Revision==1,"failed open preserves prior session");
                using(var held=new FileStream(Path.Combine(current,"writer.lock"),FileMode.Open,System.IO.FileAccess.ReadWrite,FileShare.None))
                {await Click(ui.RecoverButton);Check(ui.Session.NeedsRecovery&&ui.Session.Snapshot is null&&ui.FirstAttack.Disabled,"unverified current state disables attack");}
                await Click(ui.RecoverButton);Check(ui.Session.CanAttack&&ui.Session.Snapshot!.Revision==1,"recovery restores known state without reset");
                // Obscure one successful local receipt after the actual journal operation. This
                // models a lost acknowledgment at the session boundary, not a power-cut test.
                await Create();Guid originalCommand=Guid.Empty;
                ui.Session.ObserveResultForTest=result=>
                {
                    Check(result.Outcome==JournalOutcome.Committed,"unknown injection follows actual committed attack");
                    originalCommand=result.Receipt!.Command.CommandId;ui.Session.ObserveResultForTest=null;
                    return new(JournalOutcome.OutcomeUnknown,"test_lost_acknowledgment",null,null);
                };
                await Click(ui.FirstAttack);string uncertainStore=ui.Session.StorePath;
                Check(ui.Session.NeedsRecovery&&ui.Session.Snapshot is null,"unknown does not assert HP");
                Check(ui.FirstAttack.Disabled&&ui.CreateButton.Disabled&&ui.OpenButton.Disabled,"unknown blocks new attack and switching");
                await Click(ui.RecoverButton);
                Check(ui.Session.Snapshot!.Revision==1&&ui.Session.Snapshot.Actors[1].CurrentHp==80,"unknown recovery reads actual committed HP80");
                Check(ui.FirstAttack.Disabled&&ui.CreateButton.Disabled&&ui.OpenButton.Disabled&&!ui.RetryButton.Disabled,"recovery alone does not resolve identity");
                using(var held=new FileStream(Path.Combine(uncertainStore,"writer.lock"),FileMode.Open,System.IO.FileAccess.ReadWrite,FileShare.None))
                {
                    await Click(ui.RetryButton);
                    Check(ui.Session.Status=="writer_lock_unavailable"&&ui.Session.NeedsRecovery,"retained retry encounters actual writer lock");
                }
                await Click(ui.RecoverButton);
                Check(!ui.Session.CanAttack&&!ui.Session.CanSwitch&&ui.Session.CanRetry,"unknown remains unresolved after lock failure and successful read");
                Check(ui.FirstAttack.Disabled&&ui.CreateButton.Disabled&&ui.OpenButton.Disabled,"buttons remain blocked after retry lock failure");
                Check(!ui.Session.Create(fixture,1,1,0)&&!ui.Session.Open(original),"direct calls cannot discard retained unknown request");
                Check(ui.Session.StorePath==uncertainStore&&ui.Session.Snapshot!.Revision==1,"failed switching preserves pending store and state");
                string manifest=Path.Combine(uncertainStore,"manifest.json"),backup=Path.Combine(fixture,"manifest-io-fixture-backup.json");
                File.Move(manifest,backup,false);
                try
                {
                    await Click(ui.RetryButton);
                    Check(ui.Session.NeedsRecovery&&ui.Session.Status=="attack_not_committed:FileNotFoundException","retained retry actual missing-manifest rejection");
                }
                finally{File.Move(backup,manifest,false);}
                await Click(ui.RecoverButton);
                Check(!ui.Session.CanAttack&&!ui.Session.CanSwitch&&ui.Session.CanRetry,"storage rejection also preserves unresolved identity");
                Guid replayed=Guid.Empty;ui.Session.ObserveResultForTest=result=>{replayed=result.Receipt!.Command.CommandId;return result;};
                await Click(ui.RetryButton);ui.Session.ObserveResultForTest=null;
                Check(replayed==originalCommand&&originalCommand!=Guid.Empty,"successful retry uses original command identity");
                Check(ui.Result.Text.Contains("REPLAY (no new damage)")&&ui.Session.Snapshot!.Revision==1&&ui.Session.Snapshot.Actors[1].CurrentHp==80,"known receipt resolves without double damage");
                Check(ui.Session.CanAttack&&ui.Session.CanSwitch,"successful matching receipt releases unresolved gate");
                await Click(ui.FirstAttack);Check(ui.Session.Snapshot!.Revision==2&&ui.Session.Snapshot.Actors[1].CurrentHp==60,"only subsequent explicit new attack deals next damage");
            }
            else throw new ArgumentException("unknown phase");
            passed=true;
        }
        catch(Exception e){failure=e.ToString();GD.PrintErr(e);}
        finally
        {
            var assemblies=new[]{typeof(DemoRoot).Assembly,typeof(JournalStore).Assembly,typeof(TestArena).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly};
            var loaded=assemblies.Select(a=>
            {
                // Godot may memory-load the project DLL. Record loaded MVID plus the built output hash.
                string file=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/"+a.GetName().Name+".dll");
                return new{name=a.GetName().Name,mvid=a.ManifestModule.ModuleVersionId,location=a.Location,persistedPath=file,
                    persistedSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant()};
            }).ToArray();
            if(output.Length>0)File.WriteAllText(output,JsonSerializer.Serialize(new{passed,phase,assertions=checks,nativeClicks=clicks,names,failure,loaded,
                scope="Native headless Godot controls + NEW journal only. Simulated focus notification; no visual pixels, OS focus, Host, network or existing gameplay."},new JsonSerializerOptions{WriteIndented=true}));
            ui?.QueueFree();ui=null;await Frames(3);GC.Collect();GC.WaitForPendingFinalizers();await Frames(2);
            GetTree().Quit(passed?0:1);
        }
    }
    private sealed record Handoff(string Store,long Revision,int TargetHp);
}
