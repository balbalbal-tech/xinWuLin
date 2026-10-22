using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileStarter261Panel;
    private object? _mobileStarter261PanelToken;
    private readonly List<Button> _mobileStarter261Buttons = [];
    internal bool MobileStarter261Open => _section == "mobile-starter261" && ModalOpen &&
        _mobileStarter261Panel is { } panel && GodotObject.IsInstanceValid(panel) && ReferenceEquals(panel, _sourcePanel);
    internal bool MobileStarter261Current(object token) => MobileStarter261Open && ReferenceEquals(token, _mobileStarter261PanelToken);
    internal void CloseMobileStarter261()
    {
        if (MobileStarter261Open) CloseModal();
        _mobileStarter261Panel = null; _mobileStarter261PanelToken = null; _mobileStarter261Buttons.Clear();
    }
    internal void ShowMobileStarter261LocalError(string message)
    {
        if (!MobileStarter261Open || _mobileStarter261Panel is not { } panel) return;
        panel.SetRichText("$connectLbl", GsText(message), "野叟");
        foreach (var button in _mobileStarter261Buttons)
            if (GodotObject.IsInstanceValid(button)) button.Disabled = true;
    }
    internal void ShowMobileStarter261(MobileStarter261Snapshot snapshot, object token, string actor, Func<bool, bool> choose, Action close, Action? practice = null, Action? secondPractice = null, Action? fuhuPractice = null, Action? wenshuPractice = null, Action? medicine = null, Action? weituoPractice = null, Action? ironSpear = null, Action? daxumiPractice = null, bool weaponSupply = false, Action? equipmentInspection = null, Action? testPreparation = null, Action? testSupply = null, Action? mapGuide = null, Func<long,bool,bool>? equipItem = null, IReadOnlyList<SourceItemGrantCapability>? taskItemCapabilities = null)
    {
        if (Page != "adventure" || ModalOpen && !MobileStarter261Open) return;
        var panel = OpenRetainedPanel("LegacyNpcMainWindow", "mobile-starter261", exclusiveTextureLifetime: true);
        _mobileStarter261Panel = panel; _mobileStarter261PanelToken = token; _mobileStarter261Buttons.Clear();
        panel.Bind("$bgBtn", () => { });
        var grid = panel.Object("$selectGrid?") ?? throw new InvalidDataException("mobile_starter261_source_grid");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("mobile_starter261_source_template");
        template.Visible = false;
        var reply = snapshot.Reply;
        var menu = reply?.Menu;
        var tasks = menu?.Tasks ?? reply?.State?.Tasks;
        var task = reply?.TaskFlowVersion == MobileTaskFlowContract.Version ? tasks?.FirstOrDefault(t => t.CanFinish || t.CanAccept) ?? tasks?.FirstOrDefault(t => t.Accepted) ?? tasks?.LastOrDefault(t=>t.Completed) ?? tasks?.FirstOrDefault() : tasks?.SingleOrDefault(t => t.TaskId == 261);
        bool ready = snapshot.State == MobileStarter261LoadState.Ready && reply is { Accepted: true } && menu is not null;
        string name = menu?.NpcName ?? "野叟";
        string status = snapshot.State switch
        {
            MobileStarter261LoadState.Loading => "正在查询服务器任务状态…",
            MobileStarter261LoadState.Error => "任务操作未完成：" + snapshot.Error,
            MobileStarter261LoadState.Ready when task is { Completed: true } => "任务已完成（服务器记录）",
            MobileStarter261LoadState.Ready when task is { Accepted: true } => "任务已接受（服务器记录）",
            MobileStarter261LoadState.Ready when task is not null => "任务尚未接受",
            _ => "任务状态尚未取得"
        };
        // Text and eligibility come from the real 2107 receipt. This is a NEW
        // finite adapter, not a reconstructed 241 RPC option list or task journal.
        string sourceTalk = task is null ? "" : string.Join("\n", task.Accepted ? task.FinishDialogue : task.AcceptDialogue);
        string text = name + "\n" + (task?.Name ?? (reply?.TaskFlowVersion==MobileTaskFlowContract.Version?"当前任务":"任务261")) + "\n" + status;
        if (sourceTalk.Length > 0) text += "\n" + sourceTalk;
        text += reply?.TaskFlowVersion == MobileTaskFlowContract.Version ? "\nNEW：按当前服务器任务能力开放；奖励、等级和经验由服务器确认" : "\nNEW：仅任务261；奖励、等级和经验由服务器确认";
        if(reply?.TaskFlowVersion==MobileTaskFlowContract.Version && reply.State is {} inventory)
        {
            text+=$"\n铜钱：{inventory.Cash}（服务器账户）\n任务物品：";
            text+=inventory.Items.Count==0?"空":string.Join("；",inventory.Items.OrderBy(i=>i.BagCell).Select(i=>$"{i.Name} ×{i.Quantity}（{(i.EquipmentSlot>0?"武器位已装备":"背包格"+(i.BagCell+1))}，重量{i.Weight}）"));
            text+=equipItem is null?"\nNEW：当前仅查看来源物品；装备功能未启用。":"\nNEW：仅真实背包/武器位交换；无战斗属性、使用或伪刀外观。";
        }
        var rich = panel.SetRichText("$connectLbl", GsText(text.Replace("\\n", "\n")), name, actor);
        Rect2? original = panel.PanelClip(grid); Rect2 bounds = original ?? default;
        float row = panel.GridCell(grid).Y;
        if (rich is not null && original is Rect2 clip)
        {
            var owner = (Control)rich.GetParent();
            var labelRect = SourcePrefabView.BoundsIn(rich, (Control)grid.GetParent());
            float bottom = grid.Position.Y + clip.End.Y, maximum = Math.Max(30, bottom - labelRect.Position.Y - 17 - row);
            float shown = Math.Min(rich.Size.Y, maximum);
            var content = new Control { Name = "MobileStarter261Text", Position = rich.Position, MouseFilter = MouseFilterEnum.Ignore };
            owner.AddChild(content); rich.Reparent(content, false); rich.Position = Vector2.Zero;
            var scroll = panel.MakeScroll(owner, new(content.Position, new(rich.Size.X, shown)), content, "MobileStarter261TextScroll");
            scroll.ZIndex = rich.ZIndex; scroll.ZAsRelative = false;
            float top = labelRect.Position.Y + shown + 17 - grid.Position.Y;
            bounds = new(clip.Position.X, top, clip.Size.X, Math.Max(0, clip.End.Y - top));
        }
        int index = 0;
        Add("接受任务", "MobileStarter261Accept", ready && task is { CanAccept: true, Accepted: false, Completed: false }, () => choose(false), task?.AcceptCode ?? "任务尚未同步", true);
        Add("完成任务", "MobileStarter261Finish", ready && task is { CanFinish: true, Accepted: true, Completed: false }, () => choose(true), task?.FinishCode ?? "任务尚未同步", true);
        if(equipItem is not null&&reply?.State is {} equipmentState&&reply.InventoryContext is not null&&reply.Menu is not null)
            foreach(var item in equipmentState.Items.Where(i=>taskItemCapabilities?.Any(c=>c.CanEquip&&c.DefinitionIdentity==i.SourceCatalogSha256)==true))
            {
                bool equip=item.EquipmentSlot==0;
                Add((equip?"装备 ":"卸下 ")+item.Name,"MobileTaskEquipment"+item.InstanceId,
                    snapshot.State==MobileStarter261LoadState.Ready&&reply.Accepted,()=>equipItem(item.InstanceId,equip),
                    "NEW：服务器验证真实实例、来源资格与当前会话；只改变所在背包/武器位，不授予战斗属性",false);
            }
        if (testPreparation is not null)
            Add("一键准备已开放测试（NEW）", "MobileTestPreparationEntry", ready, () => { testPreparation(); return false; }, "逐项确认原261任务、真实2级及当前已开放技能；不升60、不领取药品装备，停止后保留已保存项目", false);
        if (testSupply is not null)
            Add("领取当前测试补给（NEW）", "MobileTestSupplyEntry", ready, () => { testSupply(); return false; }, "按当前能力逐项领取HP/MP药、铁枪、竹木弓、水火棍、判官笔、柳叶双刀、飞鱼手、柳叶刀、黑铁爪与新手匕首；每种一次，已领跳过，不升级、不换装、不传送", false);
        if (practice is not null)
            Add("练习罗汉拳（NEW）", "MobileCombatPracticeLesson", ready, () => { practice(); return false; }, "明确的本地练习教学；服务器确认后才能获得技能", false);
        if (secondPractice is not null)
            Add("练习迦叶腿（NEW）", "MobileCombatSecondLesson", ready, () => { secondPractice(); return false; }, "明确的第二招练习教学；需服务器实际确认并保存", false);
        if (fuhuPractice is not null)
            Add("练习伏虎气功（NEW）", "MobileCombatFuhuLesson", ready, () => { fuhuPractice(); return false; }, "真实学习记录后开放第三栏；消耗MP8，命中粒子形状尚未恢复", false);
        if (wenshuPractice is not null)
            Add("练习文殊出云腿（NEW）", "MobileCombatWenshuLesson", ready, () => { wenshuPractice(); return false; }, "需真实已学罗汉拳与服务器保存39；消耗Gas2，逐条实际命中反馈", false);
        if (daxumiPractice is not null)
            Add("练习大须弥掌（NEW）", "MobileCombatDaxumiLesson", ready, () => { daxumiPractice(); return false; }, "需真实已学韦陀拳；发动窗口和Gas均由服务器确认", false);
        if (weituoPractice is not null)
            Add("练习韦陀拳（NEW）", "MobileCombatWeituoLesson", ready, () => { weituoPractice(); return false; }, "需真实已学罗汉拳与服务器保存38；消耗Gas2，逐条实际命中反馈", false);
        if (equipmentInspection is not null)
            Add("查看测试属性（NEW只读）", "MobileEquipmentInspectionEntry", ready, () => { equipmentInspection(); return false; }, "服务器当前实例与物攻/魔攻投影；不采样、不改变装备或战斗记录", false);
        if (ironSpear is not null)
            Add(equipmentInspection is not null ? "领取武器（NEW实例测试）" : weaponSupply?"领取武器（铁枪/竹木弓/水火棍/判官笔/柳叶双刀/飞鱼手/柳叶刀/黑铁爪/新手匕首，NEW外观）":"领取铁枪（NEW外观测试）", "MobileIronSpearEntry", ready, () => { ironSpear(); return false; }, equipmentInspection is not null ? "实例属性由服务器投影；罗汉拳魔攻不随物攻武器增加，不扩弓箭射程" : weaponSupply?"每件一次领取，原背包支持实际换装；不增加攻击数值或弓箭射程":"此角色一次领取原铁枪外观，不改变攻击数值；实际服务器背包与装备交换", false);
        if (medicine is not null)
            Add("领取练习药品（NEW）", "MobileMedicineClaimEntry", ready, () => { medicine(); return false; }, "查看服务器允许领取的练习药品，每种一次99个，以实际背包为准", false);
        if (mapGuide is not null)
            Add("地图与返回说明（只读）", "MobileMapTravelGuideEntry", true, () => { mapGuide(); return false; }, "查看当前地图、原门户位置与返回角色列表的方法；不会移动或传送", false);
        Add("离开", "MobileStarter261Close", true, () => { close(); return false; }, "关闭当前交谈", false);
        if (original is not null)
        {
            var content = new Control { Name = "MobileStarter261Options", MouseFilter = MouseFilterEnum.Ignore }; grid.AddChild(content);
            foreach (var child in grid.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")).ToArray())
            { var position = child.Position; child.Reparent(content, false); child.Position = position; }
            panel.MakeScroll(grid, bounds, content, "MobileStarter261OptionsScroll").BindOptionButtonDrag();
        }
        grid.GetParent().MoveChild(grid, -1);
        void Add(string label, string qa, bool enabled, Func<bool> action, string hint, bool gameplay)
        {
            var slot = panel.CloneSubtree(template, grid);
            slot.Position = template.Position + new Vector2(0, bounds.Position.Y - (original?.Position.Y ?? 0) + index++ * row);
            TextIn(slot, "$nameLbl", label);
            var button = FirstButton(slot) ?? throw new InvalidDataException("mobile_starter261_source_button");
            button.Name = qa; button.Disabled = !enabled; button.TooltipText = hint;
            button.Pressed += () =>
            {
                if (!MobileStarter261Current(token) || button.Disabled) return;
                if (action()) foreach (var pending in _mobileStarter261Buttons)
                    if (GodotObject.IsInstanceValid(pending)) pending.Disabled = true;
            };
            if (gameplay) _mobileStarter261Buttons.Add(button);
        }
    }
}
