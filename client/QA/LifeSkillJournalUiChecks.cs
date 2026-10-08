using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;
// Synthetic presentation fixtures only. No account/GS mutation, no claim of TCP acceptance.
public partial class LifeSkillJournalUiChecks:Node
{
    private int checks;
    private void Check(bool value,string description){if(!value)throw new Exception(description);checks++;GD.Print("PASS "+description);}
    private async Task Capture(string name)
    {
        string output=OS.GetEnvironment("LIFE_SKILL_JOURNAL_SCREENSHOTS");if(output.Length==0)return;
        for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        System.IO.Directory.CreateDirectory(output);
        var image=GetViewport().GetTexture().GetImage();var result=image.SavePng(System.IO.Path.Combine(output,name+".png"));
        if(result!=Error.Ok)throw new Exception("screenshot "+result);
    }
    public override async void _Ready()
    {
        try
        {
            var ui=new GameUi();AddChild(ui);
            var actor=new BusinessActorState{CharacterId=1,Generation=1,Revision=0,Saved=true,Name="界面验证",Level=1};
            ui.ShowAdventureWorld(actor);ui.OpenOrdinaryCrafting();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            IEnumerable<Node> Nodes(Node root)=>new[]{root}.Concat(root.GetChildren().SelectMany(Nodes));
            Button B(string name)=>Nodes(ui).OfType<Button>().Single(b=>b.Name==name);
            void Press(string name)=>B(name).EmitSignal(Button.SignalName.Pressed);
            int Rows()=>Nodes(ui).OfType<Button>().Count(b=>b.Name.ToString().StartsWith("LifeSkillJournal_"));
            ui.ObserveLifeSkillJournal(actor,true);Press("OrdinaryCraftingLifeTab");Check(Rows()==0,"empty authority makes no learned rows");
            Check(Nodes(ui).OfType<Label>().Any(l=>l.IsVisibleInTree()&&l.Text=="未学习"&&l.TooltipText=="尚未学习生活技能"),"original empty-state title visible");await Capture("empty");
            actor=actor with{Revision=1,Skills=new[]{new BusinessSkill(3,1,79)}};ui.ObserveLifeSkillJournal(actor,true);
            Check(Rows()==1&&B("LifeSkillJournal_3").IsVisibleInTree(),"learned source slot visible");
            Check(B("LifeSkillJournal_3").TooltipText.Contains("1 / 79"),"exact server max level in detail");Press("LifeSkillJournal_3");
            Check(Nodes(ui).OfType<Label>().Any(l=>l.IsVisibleInTree()&&l.Text=="桑耕"&&l.TooltipText=="桑耕 · 1级 / 上限79"),"selected source detail title");
            actor=actor with{Revision=2,Skills=new[]{new BusinessSkill(3,1,99)}};ui.ObserveLifeSkillJournal(actor,true);Check(B("LifeSkillJournal_3").TooltipText.Contains("1 / 99"),"upgrade updates visible row");Check(Nodes(ui).OfType<Label>().Any(l=>l.IsVisibleInTree()&&l.Text=="桑耕"&&l.TooltipText=="桑耕 · 1级 / 上限99"),"selected detail refreshes with maximum");
            ui.ObserveLifeSkillJournal(actor,false);Check(Rows()==0,"stale authority clears actionable rows");ui.ObserveLifeSkillJournal(actor,true);
            actor=actor with{Revision=3,Skills=new[]{new BusinessSkill(1,1,1),new BusinessSkill(3,1,99)}};ui.ObserveLifeSkillJournal(actor,true,true);Check(Rows()==2,"two owned families");await Capture("learned");
            Press("LifeSkillJournal_1");ui.ShowOrdinaryCrafting(null,false,false,"正在同步…");Check(B("OrdinaryCraftingStart").IsVisibleInTree(),"family selection returns to existing recipe controls");
            Check(Rows()==0,"reopening recipe releases cloned journal rows");for(int settle=0;settle<8;settle++){ui.ShowOrdinaryCrafting(null,false,false,"正在同步…");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}await Capture("recipe-return");Press("OrdinaryCraftingLifeTab");Check(Rows()==2,"repeat tab preserves authoritative learned rows");
            Check(B("LifeSkillJournalNext").Disabled&&B("LifeSkillJournalPrevious").Disabled,"admitted two-family domain cannot fabricate extra pages");
            actor=actor with{Revision=4,Skills=new[]{new BusinessSkill(1228,1,1)}};ui.ObserveLifeSkillJournal(actor,true);
            Check(Rows()==0&&Nodes(ui).OfType<Label>().Any(l=>l.IsVisibleInTree()&&l.Text=="待核实"&&l.TooltipText=="生活技能来源待核实"),"unclosed ID is unknown rather than a combat learned row");
            actor=actor with{Revision=5,Skills=Array.Empty<BusinessSkill>()};ui.ObserveLifeSkillJournal(actor,true);Check(Rows()==0,"forget removes last learned rows");
            ui.CloseModal();Check(!ui.ModalOpen,"close clears modal");ui.ResetOrdinaryCrafting();ui.OpenOrdinaryCrafting();Press("OrdinaryCraftingLifeTab");Check(Rows()==0,"reset cannot resurrect previous character skills");
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            GD.Print($"LIFE_SKILL_JOURNAL_UI_PASS {checks}");GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr("LIFE_SKILL_JOURNAL_UI_FAIL "+e);GetTree().Quit(1);}
    }
}
