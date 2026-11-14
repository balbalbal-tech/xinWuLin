using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // NEW test-service projection. The learned list is never inferred from the
    // Unity catalogue. Source JiBenPage/SpellChoseForm own the retained artwork.
    public event Action<int,int>? CombatTestSkillCastRequested;
    private readonly CombatTestSkillBook _combatTestSkillBook = new();
    private SourcePrefabView? _combatTestSkillPanel;
    private Control? _combatTestSkillPage, _combatTestChoice;
    private SourceScrollRegion? _combatTestRowsScroll, _combatTestLevelsScroll;
    private readonly List<Control> _combatTestSkillRows = [], _combatTestLevelRows = [];
    private readonly Dictionary<Button,Action> _combatTestPanelClicks = [];
    private bool _combatTestSkillSuspended = true;
    private long _combatTestRowsEpoch, _combatTestChoiceEpoch;
    public bool CombatTestSkillsAvailable => !_combatTestSkillSuspended && _combatTestSkillBook.Ready;
    public bool CombatTestSkillsOpen => _section == "combat-test-skills" && ModalOpen;
    public IReadOnlyList<CombatTestSkillBinding?> CombatTestSkillBindings => _combatTestSkillBook.Bindings;
    private static long CombatTestUiNow => (long)Time.GetTicksMsec();

    public bool ObserveCombatTestSkills(CombatTestSkillBookSnapshot snapshot)
    {
        var old = _combatTestSkillBook.Snapshot;
        if (!_combatTestSkillBook.Observe(snapshot)) return false;
        if (old is not null && (old.CharacterId != snapshot.CharacterId || old.Generation != snapshot.Generation || old.MovementSession != snapshot.MovementSession)) RetireCombatTestSkillHud();
        _combatTestSkillSuspended = !snapshot.Saved;
        RefreshCombatTestSkillsHud();
        if (CombatTestSkillsOpen) RenderCombatTestSkillRows();
        return true;
    }
    public bool UpdateCombatTestSkillGates(long revision, long sequence, IReadOnlyList<CombatTestSkillGate> gates, bool intentResolved)
    {
        if (!_combatTestSkillBook.UpdateGates(revision, sequence, gates, CombatTestUiNow, intentResolved)) return false;
        bool wasSuspended = _combatTestSkillSuspended;
        _combatTestSkillSuspended = false;
        if (wasSuspended && CombatTestSkillsOpen) RenderCombatTestSkillRows();
        RefreshCombatTestSkillsHud();
        return true;
    }
    public void SuspendCombatTestSkills()
    {
        if (_combatTestSkillSuspended) return;
        _combatTestSkillSuspended = true; _combatTestSkillBook.Suspend();
        if (_combatTestChoice is {} choice && GodotObject.IsInstanceValid(choice)) choice.Visible = false;
        RefreshCombatTestSkillsHud();
        if (CombatTestSkillsOpen) RenderCombatTestSkillRows();
    }
    public void ResetCombatTestSkills()
    {
        _combatTestSkillSuspended = true; _combatTestSkillBook.Clear();
        if (CombatTestSkillsOpen) CloseModal();
        _combatTestSkillPanel = null; _combatTestSkillPage = _combatTestChoice = null;
        _combatTestSkillRows.Clear(); _combatTestLevelRows.Clear(); _combatTestPanelClicks.Clear();
        _combatTestRowsScroll = _combatTestLevelsScroll = null;
        RetireCombatTestSkillHud();
    }
    private bool CombatTestPanelCurrent(SourcePrefabView panel) =>
        CombatTestSkillsOpen && ReferenceEquals(_sourcePanel, panel) && ReferenceEquals(_combatTestSkillPanel, panel) &&
        GodotObject.IsInstanceValid(panel) && !panel.IsQueuedForDeletion();
    private bool CombatTestPanelEpoch(SourcePrefabView panel, long epoch) =>
        CombatTestPanelCurrent(panel) && CombatTestSkillsAvailable && _combatTestSkillBook.Epoch == epoch;
    private void BindCombatTestPanelClick(Button button, Action action, string name)
    {
        if (_combatTestPanelClicks.Remove(button, out var old)) button.Pressed -= old;
        button.Name = name; button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
        button.Pressed += action; _combatTestPanelClicks[button] = action;
    }
    private static void CombatTestSourceCaption(Control control, string text)
    {
        foreach (var label in Tree(control).OfType<Label>()) SourcePrefabView.SetSourceText(label, text);
    }
    private static Texture2D? CombatTestKnownIcon(CombatTestSkillView? skill) => CombatTestSkillIcons.Get(skill);
    private static Texture2D? CombatTestDisplayIcon(CombatTestSkillView? skill) => skill is null ? null : CombatTestKnownIcon(skill) ?? CombatTestSkillIcons.GetUnmappedIcon();
    private static string CombatTestIconDescription(CombatTestSkillView skill) =>
        CombatTestSkillIcons.TryResolve(skill,out var identity) ? identity!.FamilyIcon
            ? "源系列图（GS"+identity.SourceGsSkillId+"）；当前派生技能无独立图标映射" : "已核原客户端技能图"
            : "原通用技能图；当前技能图标未对应";

    private static string CombatTestExecutionText(CombatTestSkillView skill) => skill.Passive ? "被动 · 仅已学习" :
        skill.Supported && CombatTestSkillBook.IsSourcePrimary(skill.SkillId,skill.ExecutionKind) ? (skill.SkillId==46 ? "六族源主伤害 · NEW回包后伏虎动作 · Hit未绑定" : "六族源主伤害 · NEW属性/MP1/耐力1 · 已接原资源表现") :
        skill.Supported && skill.SkillId == 2423 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW单体代理·原狂雷枪动作与伤害声·Hit未恢复" :
        skill.Supported && skill.SkillId == 2451 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW单体代理·原灭魂动作与伤害声·Hit未恢复" :
        skill.Supported && skill.SkillId == 2336 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW单体代理·原穷途动作与伤害声·Hit未恢复" :
        skill.Supported && skill.SkillId == 2328 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW单体代理·原动作与共用4层Hit兼容表现" :
        skill.Supported && skill.SkillId == 2360 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW单体代理·原动作与4层Hit兼容表现" :
        skill.Supported && skill.SkillId == 2440 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW单体代理·原扇形与关联脚本213未恢复" :
        skill.Supported && skill.SkillId == 2438 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW单体代理·原矩形与关联Aura未恢复" :
        skill.Supported && skill.SkillId == 2439 && skill.ExecutionKind == "test-proxy-circle-pulse" ? "NEW范围测试·半径6·最多3·原连锁未恢复" :
        skill.Supported && skill.ExecutionKind == "test-proxy-single-impact" ? "测试代理执行" : "仅已学习 · 未实现施放";

    public void ShowCombatTestSkills() => ShowOriginalSkillForm();
    private void RenderCombatTestSkillRows() => RenderOriginalSkillPage();
    private void RenderCombatTestSkillDetail(SourcePrefabView panel, Control page, CombatTestSkillView skill)
    {
        TextIn(page,"$SpellName",skill.Name+" · GS"+skill.SkillId);
        TextIn(page,"$SpellUseLevel",$"服务器已学习 {skill.Level}/{skill.MaximumLevel}级");
        TextIn(page,"$SpellDesc",CombatTestExecutionText(skill)+"\n武器要求："+skill.WeaponRequirement);
        TextIn(page,"$SpellDetail",$"门派{skill.Faction} · 路线{skill.Route}\n"+
            (CombatTestSkillBook.IsSourcePrimary(skill.SkillId,skill.ExecutionKind) ? "恢复的六族主伤害算术；NEW均衡分配属性、命中输入、模板武器范围与MP1/耐力1成本。原气成本、状态、飞弹和阶段未恢复。\n" : skill.SkillId == 2423 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW仍为单目标代理；原范围和脚本未恢复。原Hit缺真实mesh，不补造特效。\n" : skill.SkillId == 2451 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW仍为单目标代理；原范围、脚本及状态未恢复。原Hit五层缺真实mesh，不补造特效。\n" : skill.SkillId == 2336 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW仍为单目标代理；原连招、脚本及范围未恢复。Hit真实mesh缺失，暂不显示受击特效。\n" : skill.SkillId == 2328 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW仍为单目标代理；原连招及派生2332未恢复。原Hit和bwqC仅已保存非零伤害触发，Miss不播放。\n" : skill.SkillId == 2360 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW仍为单目标代理；原连招及派生2364未恢复。Hit只用于已保存非零伤害，Miss无Hit。\n" : skill.SkillId == 2440 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW仍为单目标物理代理；原Enemies/Sector[4,90,0,0]及Reference/RunAuraScript213尚未接通。\n" : skill.SkillId == 2438 && skill.ExecutionKind == "test-proxy-single-impact" ? "NEW仍为单目标物理代理；原Enemies/Rect[4,2,0]与Reference/AuraAttack尚未接通，不使用麒麟蛊圆范围。\n" : skill.SkillId == 2439 && skill.ExecutionKind == "test-proxy-circle-pulse" ? "NEW：主目标中心、XZ闭圆半径6地图单位、最多3个存活NPC；附目标需直线可达。一次费用/冷却；原Circle[2]单位、数量0语义与连锁未恢复。\n" : skill.Supported ? "NEW单次物理代理；未接原连招、飞弹、持续效果。\n" : "不可施放："+skill.UnavailableCode+"\n")+
            $"服务器资料标记：{skill.VisualCoverage}\n"+
            (CombatTestSkillBook.IsSourcePrimary(skill.SkillId,skill.ExecutionKind) ? (skill.SkillId==46 ? "46仅男1011原曲线，NEW已保存回包后起播；不推定原版阶段，不播放Shape19命中特效或音频。\n" : "35/36/38/39/41以已保存源主伤害回执复用客户端已有原动作/资源，不冒充代理伤害；保留原资源覆盖限制与NEW表现时钟，非完整原版。GUI表现待实际验收。服务器资料unbound不是客户端资源探测结果，无需额外手写资源。\n") : skill.SkillId == 2423 ? "客户端：男1011原杨家狂雷枪123轨，533毫秒Saved反馈；仅非零伤害播放原yjpfqB，Miss无声。原曲线保留至1066.6667毫秒，不按名义933毫秒截尾；原Hit和女性未绑定。\n" : skill.SkillId == 2451 ? "客户端：男1011原灭魂印126轨，400毫秒Saved反馈；仅非零伤害播放原dgz，Miss无声。原动作完整1秒，原Hit和女性未绑定。\n" : skill.SkillId == 2336 ? "客户端：男1011原穷途棍法126轨，166毫秒Saved反馈；仅非零伤害播放原qsgf，Miss无声。原动作按1倍速保留至833.3334毫秒；女性和Hit未绑定。\n" : skill.SkillId == 2328 ? "客户端：男1011原御龙动作与quan；566毫秒命中及原bwqC，复用4层sfx_ks_hit，仅10019/10025原$hit/1。空Sprite原点、随机/拉伸为明确NEW兼容，非逐像素原版。\n" : skill.SkillId == 2360 ? "客户端：男1011原动作与zmdf；500毫秒同步命中/死亡及4层原资源Hit，目前仅10019/10025原$hit/1挂点。前三层空Sprite采用NEW原点出生；随机、billboard/拉伸及调度为兼容实现，非逐像素原版。\n" : skill.SkillId == 2440 ? "客户端：男1011原踏影蛊动作与wgstA；866毫秒原声、966毫秒代理命中，动作1秒结束后保留独立自然音尾；其他体型未绑定，不补造扇形或状态特效。\n" : skill.SkillId == 2438 ? "客户端：男1011原魇蛊动作与fgA；按原effect的Channel866毫秒呈现代理命中，原Cast1732毫秒独立保留；其他体型未绑定，不补造矩形或状态特效。\n" : skill.SkillId == 2439 ? "客户端：男1011原麒麟蛊动作与fgA音频，1000毫秒统一目标反馈；其他体型未绑定，不补造特效。\n" : skill.SkillId is 35 or 36 ? "客户端表现：仅男1011；35/36对白兔10025接原动作/受击特效。其余四怪仅35动作实测，10001未验。\n" : skill.SkillId == 39 ? "客户端表现：男1011原动作；白兔10025原四层受击，采用NEW粒子调度/随机/旋转/mip兼容。动作按源StopTime1秒保留尾帧；未接原音效、连招与多击机制。\n" : "当前技能原动作/特效尚未绑定。\n")+CombatTestIconDescription(skill)+"\n"+
            "点已学等级，再点原九槽绑定。绑定仅本次会话；回城/重选需重绑。");
        ReflowOrdinarySkillDetails(panel,page);RenderCombatTestSelectedIcon(page,skill);
    }
    private static Rect2 CombatTestVisibleChoiceBounds(Control root)
    {
        bool found=false; Rect2 result=default;
        void Include(Rect2 r) { result=found?result.Merge(r):r; found=true; }
        void Visit(Control node,Transform2D transform)
        {
            if(!node.Visible)return;
            // A clipped level list contributes its authored viewport, never its
            // offscreen virtual rows. Otherwise 255 levels move the form away.
            if(node.ClipContents && node.Size.X>0 && node.Size.Y>0)
            { Include(transform*new Rect2(Vector2.Zero,node.Size)); return; }
            if(node is Label or RichTextLabel or SourcePrefabImage or Button && node.Size.X>0 && node.Size.Y>0)
                Include(transform*new Rect2(Vector2.Zero,node.Size));
            foreach(var child in node.GetChildren().OfType<Control>()) Visit(child,transform*child.GetTransform());
        }
        Visit(root,Transform2D.Identity);return result;
    }
    private void FitCombatTestChoice(Control choice)
    {
        // Unity opens this retained form dynamically; its serialized dormant
        // origin is offscreen. Translate the complete authored subtree only.
        var bounds=choice.GetGlobalTransform()*CombatTestVisibleChoiceBounds(choice);
        var screen=GetViewport().GetVisibleRect().Grow(-12);
        var delta=new Vector2(bounds.End.X>screen.End.X?screen.End.X-bounds.End.X:bounds.Position.X<screen.Position.X?screen.Position.X-bounds.Position.X:0,
            bounds.End.Y>screen.End.Y?screen.End.Y-bounds.End.Y:bounds.Position.Y<screen.Position.Y?screen.Position.Y-bounds.Position.Y:0);
        if(choice.GetParent() is Control parent)
        { var inverse=parent.GetGlobalTransform().AffineInverse(); choice.Position+=inverse*(bounds.Position+delta)-inverse*bounds.Position; }
    }
    private void ShowCombatTestSkillChoice(SourcePrefabView panel, CombatTestSkillView skill, long epoch)
    {
        if (_combatTestChoice is not {} choice || !CombatTestPanelEpoch(panel,epoch)) return;
        if (skill.Passive) { choice.Visible = false; return; }
        choice.Visible = true; long choiceToken=++_combatTestChoiceEpoch;
        var grid = SourcePrefabView.ChildNamed(choice,"$canUseSkillGrid?")!;
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("combat_test_skill_source_level_missing");
        if (_combatTestLevelRows.Count == 0)
        {
            foreach (var child in grid.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_file_id"))) child.Visible = false;
            _combatTestLevelRows.Add(template);
        }
        while (_combatTestLevelRows.Count < skill.Level) _combatTestLevelRows.Add(panel.CloneSubtree(template,grid));
        var cell = panel.GridCell(grid); var origin = template.Position;
        var equip = SourcePrefabView.ChildNamed(choice,"$equipSkillGrid?")!; equip.Visible = false;
        for (int i=0; i<_combatTestLevelRows.Count; i++)
        {
            var row = _combatTestLevelRows[i]; row.Visible = i < skill.Level; if (!row.Visible) continue;
            int level = i+1; row.Position = origin+new Vector2(i%5*cell.X,i/5*cell.Y);
            TextIn(row,"$level",level.ToString()); VisibleIn(row,"$level",true); VisibleIn(row,"$select",false);
            var icon=CombatTestDisplayIcon(skill); SpriteIn(row,"$icon",icon); VisibleIn(row,"$icon",icon is not null);
            foreach (var button in Tree(row).OfType<Button>())
            {
                button.Disabled=false;
                button.TooltipText=skill.Name+" · "+level+"级\n"+CombatTestIconDescription(skill);
                BindCombatTestPanelClick(button, () =>
                {
                    if (!CombatTestPanelEpoch(panel,epoch) || !choice.Visible || choiceToken!=_combatTestChoiceEpoch || !row.IsVisibleInTree() || !button.IsVisibleInTree() || !_combatTestSkillBook.Select(skill.SkillId,level)) return;
                    foreach(var levelRow in _combatTestLevelRows) VisibleIn(levelRow,"$select",ReferenceEquals(row,levelRow));
                    SelectCombatTestSkillRange(skill,level);
                    equip.Visible=true; FitCombatTestChoice(choice);
                }, "CombatTestSkillLevel"+level);
            }
        }
        VisibleIn(equip,"BaseSkill0",false);
        for (int i=0;i<CombatTestSkillBook.SlotCount;i++)
        {
            int slot=i; var cellOwner=SourcePrefabView.ChildNamed(equip,"BaseSkill"+(i+1)) ?? throw new InvalidDataException("combat_test_skill_source_bind_slot_missing");
            cellOwner.Visible=true;
            foreach(var button in Tree(cellOwner).OfType<Button>())
            {
                button.Disabled=false; button.TooltipText="绑定快捷槽"+(slot+1);
                BindCombatTestPanelClick(button, () =>
                {
                    if (!CombatTestPanelEpoch(panel,epoch) || !choice.Visible || choiceToken!=_combatTestChoiceEpoch || !equip.Visible || !button.IsVisibleInTree() || _combatTestSkillBook.SelectedSkillId!=skill.SkillId || !_combatTestSkillBook.Bind(slot)) return;
                    choice.Visible=false; RefreshCombatTestSkillsHud();
                },"CombatTestBindSlot"+(slot+1));
            }
        }
        _combatTestLevelsScroll?.RefreshBounds(); _combatTestLevelsScroll?.SetOffset(0); FitCombatTestChoice(choice);
    }
}
