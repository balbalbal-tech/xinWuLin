using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;
// Explicit synthetic presentation checks. This scene grants no accounts or game state.
public partial class OrdinaryCombatUiChecks:Node
{
    private int _checks;
    private void Check(bool good,string name){if(!good)throw new Exception(name);_checks++;GD.Print("PASS ORDINARY_COMBAT_UI "+name);}
    private static IEnumerable<Node> Nodes(Node n)=>new[]{n}.Concat(n.GetChildren().SelectMany(Nodes));
    private async Task Capture(string name)
    {
        string output=OS.GetEnvironment("ORDINARY_COMBAT_UI_OUTPUT");if(output.Length==0||DisplayServer.GetName()=="headless")return;
        for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        System.IO.Directory.CreateDirectory(output);var result=GetViewport().GetTexture().GetImage().SavePng(System.IO.Path.Combine(output,name+".png"));
        if(result!=Error.Ok)throw new Exception("capture_failed:"+result);
    }
    public override async void _Ready()
    {
        try
        {
            var ui=new GameUi();AddChild(ui);var actor=new BusinessActorState{CharacterId=1,Generation=1,Revision=1,Saved=true,Name="原界面验证",Level=1};
            ui.ShowAdventureWorld(actor);ui.ShowOrdinarySkills();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            var empty=new OrdinaryCombatState{CharacterId=1,Generation=1,ActorRevision=1,PlayerRevision=1,Saved=true,Enabled=true,PolicyId=OrdinaryCombatContract.Policy,
                CombatNamespace=OrdinaryCombatContract.Namespace,MovementSession=new('a',OrdinaryCombatContract.MovementSessionHexLength),PositionRevision=1};
            ui.ObserveOrdinaryCombat(empty);
            Check(!Nodes(ui).OfType<Button>().Any(b=>b.Name=="OrdinaryCombatOwned35"&&b.IsVisibleInTree()),"unlearned owns no visible combat row");
            Check(!Nodes(ui).OfType<Button>().Any(b=>b.Name.ToString().StartsWith("OrdinaryCombatCast")&&b.IsVisibleInTree()),"unlearned hides source skill slot");await Capture("01-unlearned");
            var combat=new ActiveSkillState{CharacterId=1,Generation=1,Revision=1,PlayerRevision=2,Enabled=true,Saved=true,CompatibilityPolicy=OrdinaryCombatContract.Policy,
                Hp=100,MaxHp=100,Gas=10,MaxGas=10,SkillId=35,SkillLevel=1,NextCastSequence=1,MovementSession=new('a',OrdinaryCombatContract.MovementSessionHexLength),PositionRevision=2,
                Target=new(3500000001,1,1,10001,120,120,"alive",new(),0,0,0)};
            var owned=empty with{ActorRevision=2,PlayerRevision=2,PositionRevision=2,Learned=[new(35,1,1)],Combat=combat};
            ui.ObserveOrdinaryCombat(owned);ui.UpdateOrdinaryCombatCast(combat,0,false,false,"请先选中练习目标");
            var slot=Nodes(ui).OfType<Control>().Single(n=>n.Name=="OrdinaryCombatSourceSlot");
            Check(slot.IsVisibleInTree(),"saved combat ownership shows authored BaseSkill1 slot");
            Check(Nodes(ui).OfType<Button>().Single(b=>b.Name=="OrdinaryCombatOwned35").IsVisibleInTree(),"saved learned row uses original normal spell template");
            Check(!ui.OrdinaryCombatCastEnabled,"no selected target no cast");
            Check(Nodes(slot).OfType<SourcePrefabImage>().Any(i=>i.Texture is AtlasTexture a&&a.Region==new Rect2(618,702,48,48)),"exact original luohan atlas icon region");
            Check(Nodes(ui).OfType<Label>().Any(l=>l.IsVisibleInTree()&&l.Text.Contains("NEW本地教学")),"NEW lesson provenance visible");
            var panel=Nodes(ui).OfType<SourcePrefabView>().Single(v=>v.Name=="UnityLegacySkillForm"&&v.IsVisibleInTree());var basic=panel.Object("$jiBenPage?")!;
            var details=new[]{"$SpellName","$SpellDesc","$SpellUseLevel","$SpellDetail"}.Select(n=>SourcePrefabView.ChildComponent<Label>(basic,n)!).ToArray();
            Check(details.Zip(details.Skip(1),(a,b)=>a.GetGlobalRect().End.Y<=b.GetGlobalRect().Position.Y+.1f).All(x=>x),"bound source detail labels do not overlap");
            Check(!Nodes(SourcePrefabView.ChildNamed(basic,"$infoTable")!).OfType<Label>().Any(l=>l.IsVisibleInTree()&&l.Text=="使用等级"),"unbound original usage-level prefix hidden");
            var last=details[^1];Check(last.Text.EndsWith("练习怒气不会自动补充")&&last.GetVisibleLineCount()==last.GetLineCount(),"complete male-only child-gap and finite-gas lines fit authored detail width");
            await Capture("02-owned-basic");
            ui.CloseModal();int casts=0;ui.OrdinaryCombatCastRequested+=()=>casts++;
            ui.UpdateOrdinaryCombatCast(combat,0,true,true,"已选中练习目标");
            var button=Nodes(slot).OfType<Button>().First();button.EmitSignal(Button.SignalName.Pressed);
            Check(casts==1&&ui.OrdinaryCombatCastEnabled,"source slot sends one explicit cast intent");
            ui.UpdateOrdinaryCombatCast(combat with{Gas=9},1900,true,false,"冷却中");button.EmitSignal(Button.SignalName.Pressed);
            Check(casts==1&&!ui.OrdinaryCombatCastEnabled,"cooldown does not queue or repeat cast");
            Check(Nodes(slot).OfType<Label>().Any(l=>l.IsVisibleInTree()&&l.Text=="1.9"),"source cooldown text shows authoritative projection");await Capture("03-cooldown-slot");
            var bound=combat with{ServerTimeMs=10000,Target=combat.Target! with{FetterCount=1,StateFlags=2,FetterDeadlineMs=12000}};
            ui.UpdateOrdinaryCombatCast(bound,0,true,false,"定身已确认");
            Check(ui.OrdinaryCombatText.Contains("定身剩余")&&ui.OrdinaryCombatText.Contains("NEW计时"),"confirmed fetter target shows labeled deadline countdown");
            ui.ObserveOrdinaryCombat(owned with{Saved=false});Check(!slot.IsVisibleInTree(),"unsaved authority hides actionable slot");
            ui.ObserveOrdinaryCombat(owned with{Learned=[new(3,1,1)]});Check(!slot.IsVisibleInTree(),"life ID cannot display combat slot");
            ui.ObserveOrdinaryCombat(owned);ui.ShowOrdinarySkills();ui.CloseModal();ui.ShowOrdinarySkills();
            Check(Nodes(ui).OfType<Button>().Count(b=>b.Name=="OrdinaryCombatOwned35"&&b.IsVisibleInTree())==1,"close and reopen has one visible ownership row");
            ui.ObserveOrdinaryCombat(null);Check(!slot.IsVisibleInTree(),"owner retirement hides previous skill");
            ui.ResetAdventureWorld();Check(!ui.OrdinaryCombatCastEnabled,"retirement clears cast gate");
            GD.Print("ORDINARY_COMBAT_UI_PASS "+_checks);GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr("ORDINARY_COMBAT_UI_FAIL "+e);GetTree().Quit(1);}
    }
}
