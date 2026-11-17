using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? OrdinarySkillsOpenRequested,OrdinaryCombatLearnRequested,OrdinaryCombatCastRequested;
    public event Action<StarterStoryMenu>? OrdinaryCombatLessonRequested,Ordinary35UpgradeOpenRequested;
    public event Action? Ordinary35UpgradeRequested;
    public event Action<StarterStoryMenu>? Ordinary36UpgradeOpenRequested;
    public event Action? Ordinary36UpgradeRequested;
    public event Action<StarterStoryMenu,int>? OrdinaryCombatSkillLessonRequested;
    public event Action<int>? OrdinaryCombatSkillCastRequested;
    private SourcePrefabView? _ordinarySkillBar,_ordinarySkillPanel;
    private Control? _ordinarySkillSlot,_ordinaryJiayeSlot;
    private readonly List<Button> _ordinaryJiayeButtons=[];
    private readonly List<Control> _ordinaryExtraSkillRows=[];
    private int _ordinaryDetailSkill=35;
    private readonly List<Button> _ordinarySkillButtons=[];
    private OrdinaryCombatState? _ordinaryCombatUi;
    private bool _ordinarySkillOwned,_ordinarySkillCanCast,_ordinaryJiayeCanCast;
    private long _ordinaryCooldownSequence,_ordinaryCooldownDuration;
    private readonly ActiveSkillTargetStatusClock _ordinaryFetterClock=new(()=>checked((long)Time.GetTicksMsec()));
    private ActiveSkillState? _ordinaryHudCastState;
    private string _ordinaryHudCastId="";
    private long _ordinaryHudCastServerBase;
    private ulong _ordinaryHudCastLocalBase;
    public bool OrdinarySkillsOpen=>_section=="ordinary-skills"&&(WantedEnvelopeProbeOnly||_modal.Visible);
    internal bool OrdinaryCombatCastEnabled=>_ordinarySkillOwned&&_ordinarySkillCanCast;
    internal string OrdinaryCombatText{get;private set;}="";
    private void BindOrdinaryCombatHud()
    {
        if(WantedEnvelopeProbeOnly)return;
        _ordinarySkillBar=SourcePrefabView.Create(_page,"LegacyMainWindow");
        // The UGUI MainWindow has no authored skill slots. Retain this exact
        // original NGUI slot and ancestor transforms, never a second HUD.
        _ordinarySkillBar.RetainOnlySubtrees("BaseSkill1","BaseSkill2");
        _ordinarySkillSlot=_ordinarySkillBar.Object("BaseSkill1")!;
        _ordinarySkillSlot.Name="OrdinaryCombatSourceSlot";
        foreach(var (_,button) in _ordinarySkillBar.Buttons())button.Disabled=true;
        foreach(string name in new[]{"SpellJoyStick","$OnClicksfx","$SpellCD","BackGround"})VisibleIn(_ordinarySkillSlot,name,false);
        SpriteIn(_ordinarySkillSlot,"$Icon",SourceIcons.Get("UI_Skill:luo_han_quan"));
        _ordinarySkillButtons.Clear();
        foreach(var button in Tree(_ordinarySkillSlot).OfType<Button>())
        {
            button.Name="OrdinaryCombatCast"+_ordinarySkillButtons.Count;
            var boundSlot=_ordinarySkillSlot;
            button.MouseFilter=MouseFilterEnum.Stop;button.Pressed+=()=>{if(ReferenceEquals(_ordinarySkillSlot,boundSlot)&&!button.Disabled&&boundSlot.IsVisibleInTree()&&OrdinaryCombatCastEnabled)OrdinaryCombatCastRequested?.Invoke();};
            _ordinarySkillButtons.Add(button);
        }
        _ordinarySkillSlot.Visible=false;
        _ordinaryJiayeSlot=_ordinarySkillBar.Object("BaseSkill2")!;
        _ordinaryJiayeSlot.Name="OrdinaryCombatSourceSlot36";
        foreach(string name in new[]{"SpellJoyStick","$OnClicksfx","$SpellCD","BackGround"})VisibleIn(_ordinaryJiayeSlot,name,false);
        SpriteIn(_ordinaryJiayeSlot,"$Icon",SourceIcons.Get("UI_Skill:jia_ye_tui"));
        _ordinaryJiayeButtons.Clear();
        foreach(var button in Tree(_ordinaryJiayeSlot).OfType<Button>())
        {
            button.Name="OrdinaryCombatCast36_"+_ordinaryJiayeButtons.Count;
            var boundSlot=_ordinaryJiayeSlot;
            button.MouseFilter=MouseFilterEnum.Stop;button.Pressed+=()=>{if(ReferenceEquals(_ordinaryJiayeSlot,boundSlot)&&!button.Disabled&&boundSlot.IsVisibleInTree()&&_ordinaryJiayeCanCast)OrdinaryCombatSkillCastRequested?.Invoke(36);};
            _ordinaryJiayeButtons.Add(button);
        }
        _ordinaryJiayeSlot.Visible=false;
    }
    public void ObserveOrdinaryCombat(OrdinaryCombatState? state)
    {
        if (CombatTestSkillHudOwnsSlots) return;
        ObserveOrdinaryDummyRenewal(state);
        ObserveOrdinaryGasRecovery(state);
        _ordinaryCombatUi=state;_ordinarySkillOwned=OrdinaryCombatEnvelope.Owned(state);
        if(!_ordinarySkillOwned)UpdateOrdinaryCombatCast(null,0,false,false,"等待战斗状态同步");
        if(_ordinarySkillSlot is {} slot&&GodotObject.IsInstanceValid(slot))slot.Visible=_ordinarySkillOwned;
        if(_ordinaryJiayeSlot is {} jiaye&&GodotObject.IsInstanceValid(jiaye))jiaye.Visible=OrdinaryCombatEnvelope.Learned(state,36);
        // Existing isolated verification controls remain available on old hosts.
        // An explicit ordinary service snapshot removes them from ordinary play.
        if(state?.Enabled==true)
            foreach(string name in new[]{"ActiveSkillsOpen","CombatSkillsOpen"})
                foreach(var button in Tree(_page).OfType<Button>().Where(b=>b.Name==name))button.Visible=false;
        if(OrdinarySkillsOpen)RenderOrdinarySkills();
    }
    // Only an explicit lesson/upgrade "view learned skill" click changes detail intent.
    // The existing render path still checks ownership and falls back from unavailable 36.
    private void OpenOrdinaryLearnedSkill(int skillId)
    {
        _ordinaryDetailSkill=skillId==36?36:35;
        OrdinarySkillsOpenRequested?.Invoke();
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
        TextIn(page,"$info",_ordinarySkillOwned?OrdinaryCastCapacityText(_ordinaryCombatUi?.Combat,true):empty);
        if(SourcePrefabView.ChildNamed(page,"$skillGrid?") is {} grid&&p.GridTemplate(grid) is {} row)
        {
            foreach(var extra in _ordinaryExtraSkillRows){if(GodotObject.IsInstanceValid(extra)){extra.GetParent()?.RemoveChild(extra);extra.QueueFree();}}
            _ordinaryExtraSkillRows.Clear();
            row.Visible=_ordinarySkillOwned;
            if(_ordinarySkillOwned)
            {
                TextIn(row,"$skillName",$"罗汉拳 · {_ordinaryCombatUi?.Upgrade35?.CurrentLevel??1}级");TextIn(row,"$skillInfo","NEW本地教学 · 已保存\n点击查看，原技能栏施放");
                SpriteIn(row,"$skillIcon",SourceIcons.Get("UI_Skill:luo_han_quan"));
                if(FirstButton(row)is {} b)
                {
                    b.Name="OrdinaryCombatOwned35";b.Disabled=false;b.TooltipText="服务器已学习 GS35 · 原客户端11069 · 原图标30089\n临时：177/178派发时重播主招动作，确认命中复用主招特效/声音；独立子招资源未绑定";
                    if(!b.HasMeta("ordinary_bound")){b.SetMeta("ordinary_bound",true);b.Pressed+=()=>{_ordinaryDetailSkill=35;RenderOrdinarySkillDetail(p,page);};}
                }
            }
        }
        if(OrdinaryCombatEnvelope.Learned(_ordinaryCombatUi,36)&&SourcePrefabView.ChildNamed(page,"$skillGrid?") is {} extraGrid&&p.GridTemplate(extraGrid) is {} template)
        {
            var secondRow=p.CloneSubtree(template,extraGrid);_ordinaryExtraSkillRows.Add(secondRow);
            // Original UIGrid's source cell extent owns placement of the second row.
            var cell=p.GridCell(extraGrid);secondRow.Position=template.Position+new Vector2(0,cell.Y);
            TextIn(secondRow,"$skillName",$"迦叶腿 · {_ordinaryCombatUi?.Upgrade36?.CurrentLevel??1}级");TextIn(secondRow,"$skillInfo","NEW第二课 · 已保存\n点击查看，原技能栏施放");
            SpriteIn(secondRow,"$skillIcon",SourceIcons.Get("UI_Skill:jia_ye_tui"));
            if(FirstButton(secondRow) is {} button){button.Name="OrdinaryCombatOwned36";button.Disabled=false;button.Pressed+=()=>{_ordinaryDetailSkill=36;RenderOrdinarySkillDetail(p,page);};button.TooltipText="GS36 · 原客户端11070 · 原图标30098\nNEW免费第二课；临时：179/180派发时重播主招动作、命中复用主招效果；独立子招资源未绑定";}
        }
        if(_ordinaryDetailSkill==36&&!OrdinaryCombatEnvelope.Learned(_ordinaryCombatUi,36))_ordinaryDetailSkill=35;
        RenderOrdinarySkillDetail(p,page);
    }
    private void RenderOrdinarySkillDetail(SourcePrefabView p,Control page)
    {
        VisibleIn(page,"$Tips",_ordinarySkillOwned);
        if(_ordinaryDetailSkill==36)
        {
            TextIn(page,"$SpellName","迦叶腿");TextIn(page,"$SpellUseLevel",$"{_ordinaryCombatUi?.Upgrade36?.CurrentLevel??1}级 · 已学习");
            TextIn(page,"$SpellDesc","NEW免费第二课\n选中目标后，点击迦叶腿图标。");
            TextIn(page,"$SpellDetail","男性体型1 · 原腿法动作\n36主段：原受击效果与音效\nNEW临时：179/180派发时重播主招动作，确认命中复用主段效果/音效\n独立子招资源未绑定；共用怒气和冷却\n每次消耗1，学习不补充怒气");
            ReflowOrdinarySkillDetails(p,page);return;
        }
        TextIn(page,"$SpellName","罗汉拳");TextIn(page,"$SpellUseLevel",$"{_ordinaryCombatUi?.Upgrade35?.CurrentLevel??1}级 · 已学习");
        TextIn(page,"$SpellDesc","NEW本地教学\n选中目标后，点击技能栏施放。");
        TextIn(page,"$SpellDetail","男性体型1 · 原动作\n35主段：原动作与受击效果\nNEW临时：177/178派发时重播主招动作，确认命中复用主段效果/音效\n独立子招资源未绑定\nNEW练习怒气：每次消耗1；练习怒气不会自动补充");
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
    // Read-only projection of the admitted owner-wide sequence, not a cast permission.
    private string OrdinaryCastCapacityText(ActiveSkillState? state,bool compact=false)
    {
        if(state is null||_ordinaryCombatUi is not {Saved:true} shown||
            shown.CharacterId!=state.CharacterId||shown.Generation!=state.Generation||
            shown.MovementSession!=state.MovementSession||!ActiveSkillEnvelope.Ordinary(state)||
            state.NextCastSequence is <1 or >33)
            return compact?"施放记录：待同步":"当前角色施放记录：等待状态同步";
        long used=state.NextCastSequence-1,left=33-state.NextCastSequence;
        string count=$"上次确认：已用{used}/32，余{left}"+(left==0?"（上限）":"");
        return compact?count:"当前角色35/36合计已接受施放 · "+count+
            "\nNEW有限记录；升级/恢复怒气不重置，剩余不代表当前可施放。";
    }
    public void UpdateOrdinaryCombatCast(ActiveSkillState? state,long remaining,bool selected,bool canCast,string notice,ActiveSkillTarget? selectedTarget=null)
        =>UpdateOrdinaryCombatCastFeedback(state,remaining,selected,canCast,notice,notice,selectedTarget??state?.Target);
    // This production controller entry preserves its exact selected target;
    // a retired rabbit cannot silently display the unrelated training target.
    private long _ordinaryFeedbackRender;
    public void UpdateOrdinaryCombatCastFeedback(ActiveSkillState? state,long remaining,bool selected,bool canCast,string notice,string jiayeNotice,ActiveSkillTarget? target,Func<bool>? current=null,ActiveSkillRootRangeHint? range35=null,ActiveSkillRootRangeHint? range36=null)
    {
        long render=++_ordinaryFeedbackRender;
        var shown=_ordinaryCombatUi;var heldSlot=_ordinarySkillSlot;var heldJiaye=_ordinaryJiayeSlot;
        bool Current()=>render==_ordinaryFeedbackRender&&ReferenceEquals(shown,_ordinaryCombatUi)&&
            ReferenceEquals(heldSlot,_ordinarySkillSlot)&&ReferenceEquals(heldJiaye,_ordinaryJiayeSlot)&&
            (heldSlot is null||GodotObject.IsInstanceValid(heldSlot)&&!heldSlot.IsQueuedForDeletion())&&(heldJiaye is null||GodotObject.IsInstanceValid(heldJiaye)&&!heldJiaye.IsQueuedForDeletion())&&
            !CombatTestSkillHudOwnsSlots&&(current?.Invoke()??true);
        if(!Current())return;
        ObserveOrdinaryHudCast(state);
        _ordinarySkillCanCast=canCast&&OrdinarySkillRangeHintGate.CanAttempt(35,range35)&&selected&&_ordinarySkillOwned&&state is not null&&ActiveSkillEnvelope.Owns(state,35);
        _ordinaryJiayeCanCast=canCast&&OrdinarySkillRangeHintGate.CanAttempt(36,range36)&&selected&&OrdinaryCombatEnvelope.Learned(_ordinaryCombatUi,36)&&state is not null&&ActiveSkillEnvelope.Owns(state,36);
        if(state is null){remaining=0;_ordinaryCooldownSequence=_ordinaryCooldownDuration=0;}
        // NEW identity from the exact admitted target; never infer a next target or round.
        string targetName=target?.PracticeTarget is{} practice?$"技能练功目标 #{practice.LocalId} · 第{practice.RoundGeneration}轮":
            target?.RabbitTarget is not null?"小白兔":"练习目标";
        string targetText=target is null?"当前目标不可用":$"{(selected?"已选中":"未选中")} · {targetName} {target.Hp}/{target.MaxHp}";
        // Confirmed selected-target snapshot only. Countdown is a NEW client
        // projection of the Host deadline, not the source game's timer owner.
        long fetterRemaining=0;
        if(state is{} status&&target is{} statusTarget&&selected&&statusTarget is {Lifecycle:"alive",Hp:>0,FetterCount:>0,StateFlags:2})
            fetterRemaining=_ordinaryFetterClock.Observe(status.CharacterId,status.Generation,statusTarget.EntityId,statusTarget.Generation,
                statusTarget.FetterCount,statusTarget.FetterDeadlineMs,status.ServerTimeMs);
        else _ordinaryFetterClock.Reset();
        if(selected&&target is {Lifecycle:"alive",Hp:>0,FetterCount:>0,StateFlags:2})
            targetText+=fetterRemaining>0?$" · 定身剩余 {Math.Ceiling(fetterRemaining/100d)/10d:0.0} 秒（NEW计时）":" · 定身状态待服务器更新";
        string capacity=OrdinaryCastCapacityText(state);
        OrdinaryCombatText=(state is null?"等待战斗状态同步":$"罗汉拳{state.SkillLevel}级 · 练习怒气 {state.Gas}/{state.MaxGas} · {targetText}")+"\n"+notice+"\n"+capacity;
        if(_ordinarySkillSlot is not {} slot||!GodotObject.IsInstanceValid(slot))return;
        slot.Visible=_ordinarySkillOwned;if(!Current())return;slot.TooltipText=OrdinaryCombatText+"\nNEW本地教学 · 点击目标选中，再点击技能图标或按1\n临时规则：177/178派发时重播主招动作，命中复用主招效果；独立子招资源未绑定";if(!Current())return;
        TextIn(slot,"$level",(state?.SkillLevel??1).ToString());if(!Current())return;TextIn(slot,"$CDTime",remaining>0?$"{Math.Ceiling(remaining/100d)/10:0.0}":"");if(!Current())return;
        var castProgress35=CurrentOrdinaryHudCast(35);
        VisibleIn(slot,"$SpellCD",remaining>0||castProgress35 is not null);if(!Current())return;
        if(state is not null)
        {
            if(_ordinaryCooldownSequence!=state.NextCastSequence){_ordinaryCooldownSequence=state.NextCastSequence;_ordinaryCooldownDuration=0;}
            long start=state.Events.LastOrDefault(e=>e.Kind=="Cast")?.ServerTimeMs??state.ServerTimeMs;
            _ordinaryCooldownDuration=Math.Max(_ordinaryCooldownDuration,Math.Max(remaining,state.CooldownUntilMs-start));
        }
        if(SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$SpellCD") is {} cd)
        {cd.Fill=castProgress35 is{} active?active.Fraction:_ordinaryCooldownDuration>0?(float)Math.Clamp(remaining/(double)_ordinaryCooldownDuration,0,1):0;if(!Current())return;cd.QueueRedraw();if(!Current())return;}
        if(castProgress35 is{} cast35)
        {TextIn(slot,"$CDTime",cast35.Label);if(!Current())return;slot.TooltipText+="\n施放进度按服务器时限估算；命中结果以服务器回执为准";}
        foreach(var button in _ordinarySkillButtons.ToArray()){if(!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion()||!_ordinarySkillButtons.Contains(button))return;button.Disabled=!_ordinarySkillCanCast;if(!Current()||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion()||!_ordinarySkillButtons.Contains(button))return;button.TooltipText=slot.TooltipText;if(!Current())return;}
        if(SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon") is {} icon)icon.Modulate=_ordinarySkillCanCast?Colors.White:new Color(.45f,.45f,.45f,1);
        if(!Current())return;
        if(_ordinaryJiayeSlot is {} jiaye&&GodotObject.IsInstanceValid(jiaye))
        {
            bool owned=OrdinaryCombatEnvelope.Learned(_ordinaryCombatUi,36);
            bool available=_ordinaryJiayeCanCast;
            string detail=(state is null?"等待战斗状态同步":$"迦叶腿{_ordinaryCombatUi?.Upgrade36?.CurrentLevel??1}级 · 练习怒气 {state.Gas}/{state.MaxGas} · {targetText}")+"\n"+jiayeNotice+"\n"+capacity;
            jiaye.Visible=owned;if(!Current())return;jiaye.TooltipText=detail+"\nNEW第二课 · 选中目标后按2或点击图标\n与罗汉拳共用怒气、施放状态及冷却\n临时规则：179/180派发时重播主招动作，命中复用主招效果；独立子招资源未绑定";if(!Current())return;
            var castProgress36=CurrentOrdinaryHudCast(36);
            TextIn(jiaye,"$level",(_ordinaryCombatUi?.Upgrade36?.CurrentLevel??1).ToString());if(!Current())return;TextIn(jiaye,"$CDTime",remaining>0?$"{Math.Ceiling(remaining/100d)/10:0.0}":"");if(!Current())return;VisibleIn(jiaye,"$SpellCD",remaining>0||castProgress36 is not null);if(!Current())return;
            if(SourcePrefabView.ChildComponent<SourcePrefabImage>(jiaye,"$SpellCD") is {} mask){mask.Fill=castProgress36 is{} active?active.Fraction:_ordinaryCooldownDuration>0?(float)Math.Clamp(remaining/(double)_ordinaryCooldownDuration,0,1):0;if(!Current())return;mask.QueueRedraw();if(!Current())return;}
            if(castProgress36 is{} cast36)
            {TextIn(jiaye,"$CDTime",cast36.Label);if(!Current())return;jiaye.TooltipText+="\n施放进度按服务器时限估算；命中结果以服务器回执为准";}
            foreach(var button in _ordinaryJiayeButtons.ToArray()){if(!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion()||!_ordinaryJiayeButtons.Contains(button))return;button.Disabled=!available;if(!Current()||!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion()||!_ordinaryJiayeButtons.Contains(button))return;button.TooltipText=jiaye.TooltipText;if(!Current())return;}
            if(SourcePrefabView.ChildComponent<SourcePrefabImage>(jiaye,"$Icon") is {} picture)picture.Modulate=available?Colors.White:new Color(.45f,.45f,.45f,1);
        }
    }
    private void ObserveOrdinaryHudCast(ActiveSkillState? state)
    {
        if(state is null||state.PendingCastId.Length==0||state.PendingImpactAtMs<=0)
        {_ordinaryHudCastState=null;_ordinaryHudCastId="";_ordinaryHudCastServerBase=0;_ordinaryHudCastLocalBase=0;return;}
        ulong local=Time.GetTicksMsec();
        if(_ordinaryHudCastId!=state.PendingCastId||state.ServerTimeMs<_ordinaryHudCastServerBase)
        {_ordinaryHudCastId=state.PendingCastId;_ordinaryHudCastServerBase=state.ServerTimeMs;_ordinaryHudCastLocalBase=local;}
        else if(state.ServerTimeMs>_ordinaryHudCastServerBase)
        {_ordinaryHudCastServerBase=state.ServerTimeMs;_ordinaryHudCastLocalBase=local;}
        _ordinaryHudCastState=state;
    }
    private SkillCastHudProgress? CurrentOrdinaryHudCast(int skillId)
    {
        if(_ordinaryHudCastState is not{} state||_ordinaryHudCastId.Length==0)return null;
        ulong local=Time.GetTicksMsec();ulong elapsed=local>=_ordinaryHudCastLocalBase?local-_ordinaryHudCastLocalBase:0;
        long estimated=checked(_ordinaryHudCastServerBase+(long)Math.Min(elapsed,(ulong)long.MaxValue));
        return SkillCastHudProgress.TryCreate(state,estimated,out var progress)&&progress.SkillId==skillId?progress:null;
    }
    private void UpdateOrdinarySkillCastHudProgress()
    {
        if(_ordinaryHudCastState is null||!_ordinarySkillOwned)return;
        var progress35=CurrentOrdinaryHudCast(35);
        if(progress35 is{} p35&&_ordinarySkillSlot is{} slot&&GodotObject.IsInstanceValid(slot)&&!slot.IsQueuedForDeletion())
        {
            TextIn(slot,"$CDTime",p35.Label);
            if(SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$SpellCD") is{} image){image.Fill=p35.Fraction;image.QueueRedraw();}
        }
        var progress36=CurrentOrdinaryHudCast(36);
        if(progress36 is{} p36&&_ordinaryJiayeSlot is{} jiaye&&GodotObject.IsInstanceValid(jiaye)&&!jiaye.IsQueuedForDeletion())
        {
            TextIn(jiaye,"$CDTime",p36.Label);
            if(SourcePrefabView.ChildComponent<SourcePrefabImage>(jiaye,"$SpellCD") is{} image){image.Fill=p36.Fraction;image.QueueRedraw();}
        }
    }
    public void ShowOrdinaryCombatLesson(StarterStoryMenu menu,OrdinaryCombatState? state,bool busy,string notice,int lessonSkillId=35)
    {
        if(Page!="adventure")return;
        _starterMenu=menu;_starterBusy=busy;
        string text="罗汉拳基础练习（NEW本地教学）\n完成基础训练后可免费学习1级，仅当前男性体型1。此教学不加入门派，也不替代原少林学习路线。\n"+notice;
        if(lessonSkillId==36)text="迦叶腿第二课（NEW免费本地教学）\n需完成基础训练并已学罗汉拳1级，仅当前男性体型1。学习不补充怒气。本课不替代原少林等级、经验和银两条件。\n"+notice;
        var options=new List<(string Text,string Name,Action Action,bool Available)>();
        if(OrdinaryCombatEnvelope.Learned(state,lessonSkillId))options.Add(("查看已学武功","OrdinaryCombatViewOwned",()=>OpenOrdinaryLearnedSkill(lessonSkillId),true));
        else options.Add((lessonSkillId==36?"学习迦叶腿1级（免费）":"学习罗汉拳1级（免费）",lessonSkillId==36?"OrdinaryCombatLearn36":"OrdinaryCombatLearn",()=>OrdinaryCombatLearnRequested?.Invoke(),!busy&&state is {CanLearn:true,Saved:true}&&state.OfferedSkillId==(lessonSkillId==36?36:null)));
        if(lessonSkillId==35&&OrdinaryCombatEnvelope.Learned(state,36)&&state?.Upgrade35 is {Completed:false})
            options.Add(("查看罗汉拳2级教学","Ordinary35UpgradeOpen",()=>Ordinary35UpgradeOpenRequested?.Invoke(menu),!busy));
        if(lessonSkillId==36&&OrdinaryCombatEnvelope.Learned(state,36)&&state?.Upgrade35 is {Completed:true})
            options.Add(("查看迦叶腿2级教学（NEW）","Ordinary36UpgradeOpen",()=>Ordinary36UpgradeOpenRequested?.Invoke(menu),!busy));
        options.Add(("离开","OrdinaryCombatLessonClose",CloseModal,true));
        text+="\n\n"+OrdinaryPracticeProgressGuide(state,lessonSkillId);
        RenderStarterDialogue(menu,text,options);
    }
    // Read-only directions from this lesson's confirmed snapshot. Never opens an action or computes eligibility.
    private static string OrdinaryPracticeProgressGuide(OrdinaryCombatState? state,int lessonSkillId)
    {
        const string title="NEW练功进度与入口（上次确认）\n";
        const string practice="练功与一次性补助：离开对话后查看普通练功卡；开轮、技能新轮及领取均须另行点击，以卡片当前服务器状态为准。此处未读取轮次或补助状态。";
        if(state is not {Enabled:true,Saved:true}||!OrdinaryCombatEnvelope.Valid(state))
            return title+"尚无可用的已保存教学快照，不能据此判断是否已学习或可付费。\n"+practice;
        bool learned35=OrdinaryCombatEnvelope.Learned(state,35),learned36=OrdinaryCombatEnvelope.Learned(state,36);
        string levels=(learned35?$"罗汉拳：{state.Upgrade35?.CurrentLevel??1}级":"罗汉拳：此快照未记录学习")+"；"+
            (learned36?$"迦叶腿：{state.Upgrade36?.CurrentLevel??1}级":"迦叶腿：此快照未记录学习");
        string next;
        if(!learned35)next="入口位置：武师的罗汉拳基础练习页；实际能否学习以该页服务器结果为准。";
        else if(!learned36)next="入口位置：重新与武师交谈，选择‘迦叶腿第二课’；这里不代替学习条件检查。";
        else if(state.Upgrade35 is {Completed:false})next=lessonSkillId==35?
            "本页‘查看罗汉拳2级教学’可查看条件；查看不会付款。":
            "入口位置：武师的罗汉拳基础练习页 → ‘查看罗汉拳2级教学’；查看不会付款。";
        else if(state.Upgrade35 is {Completed:true}&&state.Upgrade36 is {Completed:false})next=lessonSkillId==36?
            "本页‘查看迦叶腿2级教学（NEW）’可查看条件；查看不会付款。":
            "入口位置：武师的迦叶腿第二课页 → ‘查看迦叶腿2级教学（NEW）’；查看不会付款。";
        else if(state.Upgrade35 is {Completed:true}&&state.Upgrade36 is {Completed:true})
            next="两项2级教学均有已保存确认；可用‘查看已学武功’查看，不表示其他武功已开放。";
        else next="升级详情未完整提供；请查看现有教学页，不据缺失记录推断资格。";
        return title+levels+"\n"+next+"\n"+practice+"\n以上是入口指引，不保证完整成长及多轮存档容量已实机验证。";
    }
    public void ShowOrdinary35Upgrade(StarterStoryMenu menu,OrdinaryCombatState? state,bool busy,string notice)
    {
        if(Page!="adventure")return;
        _starterMenu=menu;_starterBusy=busy;
        string text="罗汉拳2级（NEW有限教学）\n先完成罗汉拳和迦叶腿两课；角色15级，消耗经验1500、现金750。\n此入口替代原Route4教师路径，不加入门派，不开放其他技能升级；已有NEW练功经验来源，但完整成长过程及保存容量尚未实机验收。\n"+notice;
        text+=OrdinaryUpgradeExplanation(menu,state,35);
        var options=new List<(string Text,string Name,Action Action,bool Available)>();
        if(state?.Upgrade35 is {Completed:true})options.Add(("查看已学武功","Ordinary35UpgradeOwned",()=>OpenOrdinaryLearnedSkill(35),true));
        else options.Add(("确认消耗并升至2级","Ordinary35UpgradeCommit",()=>Ordinary35UpgradeRequested?.Invoke(),!busy&&state is {Saved:true,Upgrade35:{CanUpgrade:true}}));
        options.Add(("离开","Ordinary35UpgradeClose",CloseModal,true));
        RenderStarterDialogue(menu,text,options);
    }
    public void ShowOrdinary36Upgrade(StarterStoryMenu menu,OrdinaryCombatState? state,bool busy,string notice)
    {
        if(Page!="adventure")return;
        _starterMenu=menu;_starterBusy=busy;
        string text="迦叶腿2级（NEW有限教学）\n需已完成两课及罗汉拳2级；角色18级，消耗经验2000、现金1000。\n这是泉州武师的NEW本地入口，不表示原Route4或技能34已开放，也不要求先领取练功补助。升级不重置32次施放上限、不补充怒气。是否可升级以服务器本次确认状态为准；结果未知时等待权威状态，不重复付款。\n"+notice;
        text+=OrdinaryUpgradeExplanation(menu,state,36);
        var options=new List<(string Text,string Name,Action Action,bool Available)>();
        if(state is {Saved:true,Upgrade36:{Completed:true}})
            options.Add(("查看已学武功","Ordinary36UpgradeOwned",()=>OpenOrdinaryLearnedSkill(36),!busy));
        else options.Add(("确认消耗2000经验、1000现金并升至2级","Ordinary36UpgradeCommit",()=>Ordinary36UpgradeRequested?.Invoke(),!busy&&state is {Saved:true,Upgrade36:{Completed:false,CanUpgrade:true}}));
        options.Add(("离开","Ordinary36UpgradeClose",CloseModal,true));
        RenderStarterDialogue(menu,text,options);
    }
    public void ResetOrdinaryCombatUi()
    {
        if(_ordinarySkillSlot is {} slot&&GodotObject.IsInstanceValid(slot))slot.Visible=false;
        if(_ordinaryJiayeSlot is {} jiaye&&GodotObject.IsInstanceValid(jiaye))jiaye.Visible=false;
        foreach(var button in _ordinaryJiayeButtons.Where(GodotObject.IsInstanceValid))button.Disabled=true;
        _ordinaryJiayeButtons.Clear();_ordinaryExtraSkillRows.Clear();_ordinaryDetailSkill=35;
        foreach(var button in _ordinarySkillButtons.Where(GodotObject.IsInstanceValid))button.Disabled=true;
        _ordinaryCombatUi=null;_ordinarySkillOwned=_ordinarySkillCanCast=_ordinaryJiayeCanCast=false;_ordinaryCooldownSequence=_ordinaryCooldownDuration=0;_ordinarySkillButtons.Clear();
        _ordinarySkillBar=null;_ordinarySkillSlot=_ordinaryJiayeSlot=null;_ordinarySkillPanel=null;OrdinaryCombatText="";
    }
}
