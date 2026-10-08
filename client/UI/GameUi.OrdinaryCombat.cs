using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? OrdinarySkillsOpenRequested,OrdinaryCombatLearnRequested,OrdinaryCombatCastRequested;
    public event Action<StarterStoryMenu>? OrdinaryCombatLessonRequested;
    private SourcePrefabView? _ordinarySkillBar,_ordinarySkillPanel;
    private Control? _ordinarySkillSlot;
    private readonly List<Button> _ordinarySkillButtons=[];
    private OrdinaryCombatState? _ordinaryCombatUi;
    private bool _ordinarySkillOwned,_ordinarySkillCanCast;
    private long _ordinaryCooldownSequence,_ordinaryCooldownDuration;
    public bool OrdinarySkillsOpen=>_section=="ordinary-skills"&&(WantedEnvelopeProbeOnly||_modal.Visible);
    internal bool OrdinaryCombatCastEnabled=>_ordinarySkillOwned&&_ordinarySkillCanCast;
    internal string OrdinaryCombatText{get;private set;}="";
    private void BindOrdinaryCombatHud()
    {
        if(WantedEnvelopeProbeOnly)return;
        _ordinarySkillBar=SourcePrefabView.Create(_page,"LegacyMainWindow");
        // The UGUI MainWindow has no authored skill slots. Retain this exact
        // original NGUI slot and ancestor transforms, never a second HUD.
        _ordinarySkillBar.RetainOnlySubtree("BaseSkill1");
        _ordinarySkillSlot=_ordinarySkillBar.Object("BaseSkill1")!;
        _ordinarySkillSlot.Name="OrdinaryCombatSourceSlot";
        foreach(var (_,button) in _ordinarySkillBar.Buttons())button.Disabled=true;
        foreach(string name in new[]{"SpellJoyStick","$OnClicksfx","$SpellCD","BackGround"})VisibleIn(_ordinarySkillSlot,name,false);
        SpriteIn(_ordinarySkillSlot,"$Icon",SourceIcons.Get("UI_Skill:luo_han_quan"));
        _ordinarySkillButtons.Clear();
        foreach(var button in Tree(_ordinarySkillSlot).OfType<Button>())
        {
            button.Name="OrdinaryCombatCast"+_ordinarySkillButtons.Count;
            button.MouseFilter=MouseFilterEnum.Stop;button.Pressed+=()=>{if(OrdinaryCombatCastEnabled)OrdinaryCombatCastRequested?.Invoke();};
            _ordinarySkillButtons.Add(button);
        }
        _ordinarySkillSlot.Visible=false;
    }
    public void ObserveOrdinaryCombat(OrdinaryCombatState? state)
    {
        _ordinaryCombatUi=state;_ordinarySkillOwned=OrdinaryCombatEnvelope.Owned(state);
        if(_ordinarySkillSlot is {} slot&&GodotObject.IsInstanceValid(slot))slot.Visible=_ordinarySkillOwned;
        // Existing isolated verification controls remain available on old hosts.
        // An explicit ordinary service snapshot removes them from ordinary play.
        if(state?.Enabled==true)
            foreach(string name in new[]{"ActiveSkillsOpen","CombatSkillsOpen"})
                foreach(var button in Tree(_page).OfType<Button>().Where(b=>b.Name==name))button.Visible=false;
        if(OrdinarySkillsOpen)RenderOrdinarySkills();
    }
    public void ShowOrdinarySkills()
    {
        if(Page!="adventure")return;
        if(WantedEnvelopeProbeOnly){_section="ordinary-skills";return;}
        _ordinarySkillPanel=OpenRetainedPanel("LegacySkillForm","ordinary-skills");
        var p=_ordinarySkillPanel;p.SetLegacyLayerOffset(1500);
        foreach(var (_,button) in p.Buttons())button.Disabled=true;
        foreach(string name in new[]{"$jinJiePage?","$miJiPage?","$fuMiJiPage?","$shengHuoPage?"})p.SetVisible(name,false);
        p.SetVisible("$jiBenPage?",true);
        foreach(var close in p.Objects("$closeBtn"))if(FirstButton(close)is {} b)b.Disabled=false;
        if(p.Bind("$jiBenBtn",()=>{},"OrdinaryCombatBasicTab") is {} basic){basic.Disabled=false;basic.ButtonPressed=true;}
        if(p.Bind("$shengHuoBtn",()=>OrdinaryCraftingOpenRequested?.Invoke(),"OrdinaryCombatLifeTab") is {} life)life.Disabled=false;
        RenderOrdinarySkills();
    }
    private void RenderOrdinarySkills()
    {
        if(!OrdinarySkillsOpen||_ordinarySkillPanel is not {} p||!GodotObject.IsInstanceValid(p)||p.Object("$jiBenPage?") is not {} page)return;
        VisibleIn(page,"$icon",false);VisibleIn(page,"$SpellChoseForm?",false);VisibleIn(page,"$SpellSkillTable",false);VisibleIn(page,"$NextDetail",false);VisibleIn(page,"$UpdataNeed",false);
        string empty=_ordinaryCombatUi is {Saved:false}?"保存待确认":_ordinaryCombatUi is {Enabled:false}?"普通教学未开放":"尚未学习武功";
        TextIn(page,"$info",_ordinarySkillOwned?"武功 · 本地教学":empty);
        if(SourcePrefabView.ChildNamed(page,"$skillGrid?") is {} grid&&p.GridTemplate(grid) is {} row)
        {
            row.Visible=_ordinarySkillOwned;
            if(_ordinarySkillOwned)
            {
                TextIn(row,"$skillName","罗汉拳 · 1级");TextIn(row,"$skillInfo","NEW本地教学 · 已保存\n点击查看，原技能栏施放");
                SpriteIn(row,"$skillIcon",SourceIcons.Get("UI_Skill:luo_han_quan"));
                if(FirstButton(row)is {} b)
                {
                    b.Name="OrdinaryCombatOwned35";b.Disabled=false;b.TooltipText="服务器已学习 GS35 · 原客户端11069 · 原图标30089\nNEW学习与技能栏适配；177/178仅逻辑阶段，子特效待恢复";
                    if(!b.HasMeta("ordinary_bound")){b.SetMeta("ordinary_bound",true);b.Pressed+=()=>{VisibleIn(page,"$Tips",true);};}
                }
            }
        }
        VisibleIn(page,"$Tips",_ordinarySkillOwned);
        TextIn(page,"$SpellName","罗汉拳");TextIn(page,"$SpellUseLevel","1级 · 已学习");
        TextIn(page,"$SpellDesc","NEW本地教学\n选中目标后，点击技能栏施放。");
        TextIn(page,"$SpellDetail","男性体型1 · 原动作\n35主段：原动作与受击效果\n177/178：仅逻辑阶段\n子技能特效尚未绑定\nNEW练习怒气：每次消耗1\n练习怒气不会自动补充");
        ReflowOrdinarySkillDetails(p,page);
    }
    private static void ReflowOrdinarySkillDetails(SourcePrefabView panel,Control page)
    {
        if(SourcePrefabView.ChildNamed(page,"$infoTable") is not {} table)return;
        // JiBenPage.ShowWuGongInfo calls the authored one-column UITable.Reposition.
        // Preserve each source label's X, width/font and the original one-unit
        // table padding; only adapt vertical flow to the bound text's height.
        string[] names=["$SpellName","$SpellDesc","$SpellUseLevel","$SpellDetail"];
        var labels=names.Select(name=>SourcePrefabView.ChildComponent<Label>(table,name)).OfType<Label>().ToArray();
        foreach(var unused in SourcePrefabView.Descendants(table).OfType<Label>().Except(labels))unused.Visible=false;
        float nextY=1;
        foreach(var label in labels)
        {
            var owner=(Control)label.GetParent();
            var component=panel.SerializedNode(owner).GetProperty("components").EnumerateArray().First(c=>c.TryGetProperty("kind",out var kind)&&kind.GetString()=="text");
            var rect=component.GetProperty("rect");float width=rect[2].GetSingle();
            int fontSize=component.GetProperty("fontSize").GetInt32();label.AddThemeFontSizeOverride("font_size",fontSize);
            label.Size=new Vector2(width,label.Size.Y);
            int lines=label.GetLineCount();float shapedHeight=0;
            for(int line=0;line<lines;line++)shapedHeight+=label.GetLineHeight(line);
            shapedHeight+=Math.Max(0,lines-1)*Math.Max(0,label.GetThemeConstant("line_spacing"))+2;
            float height=Math.Max(rect[3].GetSingle(),shapedHeight);
            var size=new Vector2(width,height);label.SetMeta("unity_bound_text_rect",size);
            label.VerticalAlignment=VerticalAlignment.Top;label.ClipText=true;label.Size=size;
            label.Position=new Vector2(rect[0].GetSingle(),rect[1].GetSingle());
            owner.Position=new Vector2(owner.Position.X,nextY-label.Position.Y);nextY+=height+1;
        }
    }
    public void UpdateOrdinaryCombatCast(ActiveSkillState? state,long remaining,bool selected,bool canCast,string notice,ActiveSkillTarget? selectedTarget=null)
    {
        _ordinarySkillCanCast=canCast;
        var target=selectedTarget??state?.Target;
        OrdinaryCombatText=(state is null?"等待战斗状态同步":$"罗汉拳1级 · 练习怒气 {state.Gas}/{state.MaxGas} · {(target?.RabbitTarget is not null?"小白兔":"练习目标")} {target?.Hp}/{target?.MaxHp}")+"\n"+notice;
        if(_ordinarySkillSlot is not {} slot||!GodotObject.IsInstanceValid(slot))return;
        slot.Visible=_ordinarySkillOwned;slot.TooltipText=OrdinaryCombatText+"\nNEW本地教学 · 点击目标选中，再点击技能图标\n177/178子特效未恢复";
        TextIn(slot,"$level","1");TextIn(slot,"$CDTime",remaining>0?$"{Math.Ceiling(remaining/100d)/10:0.0}":"");
        VisibleIn(slot,"$SpellCD",remaining>0);
        if(state is not null)
        {
            if(_ordinaryCooldownSequence!=state.NextCastSequence){_ordinaryCooldownSequence=state.NextCastSequence;_ordinaryCooldownDuration=0;}
            long start=state.Events.LastOrDefault(e=>e.Kind=="Cast")?.ServerTimeMs??state.ServerTimeMs;
            _ordinaryCooldownDuration=Math.Max(_ordinaryCooldownDuration,Math.Max(remaining,state.CooldownUntilMs-start));
        }
        if(SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$SpellCD") is {} cd)
        {cd.Fill=_ordinaryCooldownDuration>0?(float)Math.Clamp(remaining/(double)_ordinaryCooldownDuration,0,1):0;cd.QueueRedraw();}
        foreach(var button in _ordinarySkillButtons){button.Disabled=!canCast;button.TooltipText=slot.TooltipText;}
        if(SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon") is {} icon)icon.Modulate=canCast?Colors.White:new Color(.45f,.45f,.45f,1);
    }
    public void ShowOrdinaryCombatLesson(StarterStoryMenu menu,OrdinaryCombatState? state,bool busy,string notice)
    {
        if(Page!="adventure")return;
        _starterMenu=menu;_starterBusy=busy;
        string text="罗汉拳基础练习（NEW本地教学）\n完成基础训练后可免费学习1级，仅当前男性体型1。此教学不加入门派，也不替代原少林学习路线。\n"+notice;
        var options=new List<(string Text,string Name,Action Action,bool Available)>();
        if(OrdinaryCombatEnvelope.Owned(state))options.Add(("查看已学武功","OrdinaryCombatViewOwned",()=>OrdinarySkillsOpenRequested?.Invoke(),true));
        else options.Add(("学习罗汉拳1级（免费）","OrdinaryCombatLearn",()=>OrdinaryCombatLearnRequested?.Invoke(),!busy&&state is {CanLearn:true,Saved:true}));
        options.Add(("离开","OrdinaryCombatLessonClose",CloseModal,true));
        RenderStarterDialogue(menu,text,options);
    }
    public void ResetOrdinaryCombatUi()
    {
        if(_ordinarySkillSlot is {} slot&&GodotObject.IsInstanceValid(slot))slot.Visible=false;
        foreach(var button in _ordinarySkillButtons.Where(GodotObject.IsInstanceValid))button.Disabled=true;
        _ordinaryCombatUi=null;_ordinarySkillOwned=_ordinarySkillCanCast=false;_ordinaryCooldownSequence=_ordinaryCooldownDuration=0;_ordinarySkillButtons.Clear();
        _ordinarySkillBar=null;_ordinarySkillSlot=null;_ordinarySkillPanel=null;OrdinaryCombatText="";
    }
}
