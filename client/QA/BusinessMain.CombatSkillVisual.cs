using Godot;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private string _combatVisualOutput="";
    private readonly List<object> _combatVisualObservations=[];
    internal async Task StartCombatSkillVisualSession()
    {
        string pointer=System.Environment.GetEnvironmentVariable("COMBAT_VISUAL_PROFILE")??throw new InvalidOperationException("profile_required");
        _combatVisualOutput=System.Environment.GetEnvironmentVariable("COMBAT_VISUAL_OUTPUT")??throw new InvalidOperationException("output_required");
        using var doc=JsonDocument.Parse(File.ReadAllText(pointer));string credentials=doc.RootElement.GetProperty("credentialsFile").GetString()!;
        using var auth=JsonDocument.Parse(File.ReadAllText(credentials));
        // Only property names are diagnostic; secret values are never logged.
        string Read(string key)=>auth.RootElement.EnumerateObject().Single(p=>p.Name.Equals(key,StringComparison.OrdinalIgnoreCase)).Value.GetString()!;
        string username=Read("username"),password=Read("password");
        async Task Until(Func<bool> predicate)
        {var deadline=DateTime.UtcNow.AddSeconds(40);while(!predicate()){if(DateTime.UtcNow>deadline)throw new TimeoutException("production_session_timeout");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}}
        async Task Login()
        {
            Authenticate(username,password,false);await Until(()=>_authenticated&&_ui.Page=="characters");
            Send(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=1});
            await Until(()=>_inAdventure&&_adventureMovement is {Moving:false,Saved:true}&&_pendingAdventureMovement is null);
            OpenCombatSkills();await Until(()=>_combatSkillState is not null && _pendingCombatSkill is null);
        }
        CombatSkillObservedForQa=s=>{
            var observation=new{utc=DateTimeOffset.UtcNow,character=s.CharacterId,generation=s.Generation,revision=s.Revision,playerRevision=s.PlayerRevision,hp=s.Hp,maxHp=s.MaxHp,frame=s.SharedFrame,learned=s.Learned,active=s.PassiveActive,effects=s.EffectsEnabled,points=s.PointContribution,percent=s.PercentContribution,lastHealFrame=s.LastHealFrame,before=s.LastHealBefore,after=s.LastHealAfter,experience=s.Experience,cash=s.Cash,saved=s.Saved};
            _combatVisualObservations.Add(observation);File.WriteAllText(Path.Combine(_combatVisualOutput,"observations.json"),JsonSerializer.Serialize(_combatVisualObservations,new JsonSerializerOptions{WriteIndented=true}));
        };
        await Login();
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        IEnumerable<Node> Desc(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var child in Desc(c))yield return child;}
        var renderedLabel=Desc(_ui).OfType<Label>().Single(n=>n.Name=="CombatSkillState"&&!n.IsQueuedForDeletion());
        var quote=_combatSkillState!.Quote!;
        bool balance=renderedLabel.Text.Contains($"铜钱 {_combatSkillState.Cash}");
        bool fee=renderedLabel.Text.Contains($"消耗经验 {quote.ExperienceCost} / 铜钱 {quote.CashCost}");
        bool sourceFee=quote.ExperienceCost==90000 && quote.CashCost==45000;
        bool visible=renderedLabel.IsVisibleInTree() && renderedLabel.GetGlobalRect().Size.X>0 && renderedLabel.GetGlobalRect().Size.Y>0;
        bool noTaels=!renderedLabel.Text.Contains("银两");
        File.WriteAllText(Path.Combine(_combatVisualOutput,"rendered-currency-assertions.json"),JsonSerializer.Serialize(new{success=balance&&fee&&sourceFee&&visible&&noTaels,checks=new{actualBalanceUsesCopper=balance,actualLearningFeeUsesCopper=fee,originalAmountsUnchanged=sourceFee,renderedLabelVisible=visible,noIncorrectTaelLabel=noTaels},scope="Actual Godot Label after real production-host login and FramePostDraw",source="teacher/skill_tree.lua lines96/98: 个铜钱"},new JsonSerializerOptions{WriteIndented=true}));
        if(!balance||!fee||!sourceFee||!visible||!noTaels)throw new InvalidOperationException("rendered_currency_unit_assertion_failed");
        var qa=new HBoxContainer{Name="CombatVisualLifecycle",Position=new Vector2(30,150)};_ui.AddChild(qa);
        var reconnect=Jianxia2.Client.UI.Ui.Button("QA：退出并重登",async()=>{try{Logout();await Until(()=>!_authenticated&&!_logoutPending);await Login();}catch(Exception e){GD.PrintErr("RELOGIN_FAILED "+e.Message);}});qa.AddChild(reconnect);
        var restart=Jianxia2.Client.UI.Ui.Button("QA：冷重启并重登",async()=>{try{Logout();await Until(()=>!_authenticated&&!_logoutPending);File.WriteAllText(Path.Combine(_combatVisualOutput,"restart-request.json"),"{}");await Until(()=>File.Exists(Path.Combine(_combatVisualOutput,"restart-ready.json")));await Login();}catch(Exception e){GD.PrintErr("RESTART_FAILED "+e.Message);}});qa.AddChild(restart);
        var finish=Jianxia2.Client.UI.Ui.Button("结束录制",()=>GetTree().Quit(0));qa.AddChild(finish);
        GD.Print("COMBAT_VISUAL_READY");
        // This timer records rendered frames only. It cannot modify gameplay,
        // network messages, HP, progression, animation, or the server clock.
        int frame=0;var started=DateTime.UtcNow;double next=0;var timing=new List<object>();
        string frames=Path.Combine(_combatVisualOutput,"frames");Directory.CreateDirectory(frames);
        while(IsInsideTree() && (DateTime.UtcNow-started).TotalMinutes<10)
        {
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            double elapsed=(DateTime.UtcNow-started).TotalSeconds;if(elapsed<next)continue;next=elapsed+.1;
            using var pixels=GetViewport().GetTexture().GetImage();string name=$"{frame++:D6}.png";pixels.SavePng(Path.Combine(frames,name));timing.Add(new{file=name,seconds=elapsed});
            File.WriteAllText(Path.Combine(_combatVisualOutput,"frame-times.json"),JsonSerializer.Serialize(timing));
        }
    }
}
