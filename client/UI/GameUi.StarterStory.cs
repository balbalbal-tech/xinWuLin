using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? StarterStoryInventoryRequested, StarterStoryCloseRequested;
    public event Action<StarterStoryMenu, StarterStoryTaskState, bool>? StarterStoryTaskRequested;
    public event Action<StarterStoryMenu>? StarterTeacherOtherRequested;
    public event Action<StarterStoryMenu, bool>? StarterTeamRequested;
    public event Action<StarterStoryInventoryContext, StarterStoryItemState, bool>? StarterStoryEquipmentRequested;
    public event Action<StarterStoryMenu,int>? StarterMenuJournalRequested;
    private Action<StarterStoryMenu>? _journalTalkReturn;
    public void SetJournalTalkReturn(Action<StarterStoryMenu>? action)
    { if(_journalTalkReturn!=action)_journalTalkReturn=action; }
    private StarterStoryMenu? _starterMenu;
    private StarterTownStoryState? _starterTown;
    private StarterStoryMenu? _starterProgressMenu;
    private StarterStoryState? _starterProgressState;
    private StarterStoryState? _starterInventory;
    private StarterStoryInventoryContext? _starterInventoryContext;
    private readonly List<Button> _starterButtons = [];
    private bool _starterRendering, _starterBusy;
    private string _starterActorName = "";
    private int _starterBagPage;
    private long _starterDialogueEpoch;
    public string StarterStoryText { get; private set; } = "";
    public int StarterStoryTaskId { get; private set; }
    public int StarterStoryDialoguePage { get; private set; } = -1;
    private void BindStarterStoryHud(SourcePrefabView hud)
    {
        void Bind(string name, Action action, string qa, string hint)
        { if (hud.Bind(name, action, qa) is { } button) { button.Disabled = false; button.TooltipText = hint; } }
        Bind("$bagBtn", () => StarterStoryInventoryRequested?.Invoke(), "StarterOpenInventory", "背包 · F4 / I");
        Bind("$AttributeBtn", () => StarterStoryInventoryRequested?.Invoke(), "StarterOpenEquipment", "装备 · F3");
        Bind("$taskBtn", () => StarterJournalRequested?.Invoke(), "StarterOpenJournal", "任务日志 · F6（NEW快捷键）；附近交谈 · E");
    }
    private long _starterBusyUpdate;
    public void SetStarterStoryBusy(bool busy)
    {
        long update=++_starterBusyUpdate,dialogue=_starterDialogueEpoch;
        var panel=_sourcePanel;var menu=_starterMenu;string section=_section;
        _starterBusy = busy;
        bool Current()=>update==_starterBusyUpdate&&dialogue==_starterDialogueEpoch&&_starterBusy==busy&&
            ReferenceEquals(panel,_sourcePanel)&&ReferenceEquals(menu,_starterMenu)&&section==_section;
        foreach (var button in _starterButtons.ToArray())
        {
            if(!Current())return;
            if(!GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion()||!_starterButtons.Contains(button))continue;
            button.Disabled=busy||button.HasMeta("starter_unavailable");
            if(!Current())return;
        }
        if(!Current())return;
        RefreshOrdinaryGrowthHud();
        if(!Current())return;
        if(_section=="starter-inventory")RefreshStarterBagKeyboard();
    }
    public void ShowStarterStoryMenu(StarterStoryMenu menu, string actor, StarterTownStoryState? town = null, StarterStoryState? confirmedState = null)
    {
        if (Page != "adventure") return;
        // Preserve an uncommitted page on identical server publication. A Changed
        // echo must not restart reading after every successful reply.
        if (ReferenceEquals(menu, _starterMenu) || _starterMenu?.Session == menu.Session && _section == "starter-npc") return;
        if(confirmedState is not null)
        {
            _starterProgressMenu=menu;
            _starterProgressState=confirmedState.CharacterId==menu.CharacterId&&confirmedState.Generation==menu.Generation&&confirmedState.Revision==menu.Revision?confirmedState:null;
        }
        else if(!ReferenceEquals(menu,_starterProgressMenu)){_starterProgressMenu=null;_starterProgressState=null;}
        _starterMenu = menu; _starterTown = town; _starterActorName = actor; StarterStoryTaskId = 0; StarterStoryDialoguePage = -1;
        var options = new List<(string Text, string Name, Action Action, bool Available)>();
        foreach (var task in menu.Tasks)
        {
            if (task.Completed) continue;
            bool finish = task.Accepted;
            if ((finish ? task.ToNpcKey : task.FromNpcKey) != menu.NpcKey || !finish && !task.CanAccept) continue;
            string text = task.Name + (finish ? task.CanFinish ? "（完成）" : "（进行中）" : "（接受）");
            if(finish&&!task.CanFinish)text+=" · 上次确认未满足："+StarterTaskFinishReason(task.FinishCode);
            if(task.TaskId==279&&task.Accepted&&!task.Completed&&ReferenceEquals(menu,_starterProgressMenu)&&
                _starterProgressState is {} progress&&progress.NoviceHunting?.HeldVerifiedTailCount is int held&&held is >=0 and <=5&&
                progress.Tasks.Any(t=>t.TaskId==279&&t.Accepted==task.Accepted&&t.Completed==task.Completed&&t.ObjectiveMet==task.ObjectiveMet))
                text+=" · 上次确认兔尾 "+held+"/5（修订"+progress.Revision+"）";
            options.Add((text, "StarterTask_" + task.TaskId, () => BeginStarterDialogue(menu, task, finish), finish ? task.CanFinish : task.CanAccept));
            if(task.Accepted&&task.TaskId is not (283 or 294 or 295))
                options.Add(("NEW 查看任务记录："+task.Name,"StarterTaskJournal_"+task.TaskId,
                    ()=>StarterMenuJournalRequested?.Invoke(menu,task.TaskId),true));
        }
        if (town?.Adopted == true)
        {
            if (menu.NpcKey == "martial-teacher" && menu.Tasks.Any(t => t.TaskId == 274 && t.Accepted && !t.ObjectiveMet))
                options.Add(("我要处理其他事", "StarterTeacherOther", () => StarterTeacherOtherRequested?.Invoke(menu), true));
            options.Add((town.Team is null ? "建立队伍" : "解散队伍（1人）", "StarterTeamChange", () => StarterTeamRequested?.Invoke(menu, town.Team is null), true));
        }
        if(menu.NpcKey=="martial-teacher")options.Add(("罗汉拳基础练习（NEW本地教学）", "OrdinaryCombatLessonOpen", ()=>OrdinaryCombatLessonRequested?.Invoke(menu), true));
        if(menu.NpcKey=="martial-teacher"&&OrdinaryCombatEnvelope.Owned(_ordinaryCombatUi))options.Add(("迦叶腿第二课（NEW本地教学）","OrdinaryCombatLessonOpen36",()=>OrdinaryCombatSkillLessonRequested?.Invoke(menu,36),true));
        if(OrdinaryStorageNpcIdentity.IsKeeperKey(menu.NpcKey))options.Add(("打开储物箱（NEW物品存取）", "OrdinaryStorageNpcOpen", ()=>OrdinaryStorageOpenRequested?.Invoke(menu), true));
        if (menu.NpcKey == Quest283Contract.Yesou && !menu.Tasks.Any(t => t.TaskId == 283) && OffersQuest283(menu))
            options.Add((Quest283Contract.TaskName, "Quest283Open", () => Quest283Requested?.Invoke(menu), true));
        options.Add(("离开", "StarterDialogueClose", CloseModal, true));
        RenderStarterDialogue(menu, "", options);
    }
    // NEW read-only explanation of the current NPC menu's server judgement.
    // Do not use this for journal StateRequest: its absent NPC context can yield wrong_npc.
    private static string StarterTaskFinishReason(string code)=>code switch
    {
        "starter_npc_contact_required"=>"尚未满足交谈距离，请靠近后重新交谈",
        "starter_wrong_npc"=>"需与交付人物交谈",
        "novice_actual_items_required"=>"当前任务物品未满足交付要求，请核对任务记录与行囊",
        "starter_inventory_reserve"=>"行囊空位不足，请整理后重新交谈",
        "starter_equipment_required"=>"任务交付条件尚未满足，请核对任务详情和装备",
        "starter_training_objective_required"=>"练功木桩目标尚未完成",
        "starter_teacher_visit_required"=>"尚未完成任务要求的师父交谈",
        "starter_team_required"=>"队伍条件尚未满足",
        "starter_task_not_accepted"=>"尚未接取此任务",
        "starter_task_completed"=>"此任务已有完成记录",
        ""=>"服务器未提供具体原因，请重新交谈核对",
        _=>"服务器原因："+code
    };

    private void BeginStarterDialogue(StarterStoryMenu menu, StarterStoryTaskState task, bool finish)
    {
        if (_starterBusy || !ReferenceEquals(menu, _starterMenu)) return;
        var pages = finish ? task.FinishDialogue : task.AcceptDialogue;
        StarterStoryTaskId = task.TaskId;
        if (pages.Count == 0)
        {
            // Empty source finish_talk remains empty. Completion is acknowledged
            // only by a server status after the action, never invented narration.
            StarterStoryDialoguePage = -1; StarterStoryTaskRequested?.Invoke(menu, task, finish); return;
        }
        ShowPage(0);
        void ShowPage(int index)
        {
            if (_starterBusy || !ReferenceEquals(menu, _starterMenu)) return;
            StarterStoryDialoguePage = index;
            bool last = index == pages.Count - 1;
            var choices = new List<(string Text, string Name, Action Action, bool Available)> {
                (last ? finish ? "完成任务" : "接受任务" : "继续", "StarterDialogueContinue", () => {
                    if (_starterBusy || !ReferenceEquals(menu, _starterMenu)) return;
                    if (last) StarterStoryTaskRequested?.Invoke(menu, task, finish); else ShowPage(index + 1);
                }, true),
                ("返回", "StarterDialogueBack", () => { _starterMenu = null; ShowStarterStoryMenu(menu, _starterActorName, _starterTown); }, true) };
            if(index>0)choices.Insert(1,("上一页", "StarterDialoguePrevious", () => ShowPage(index-1), true));
            RenderStarterDialogue(menu, pages[index], choices);
        }
    }
    private void RenderStarterDialogue(StarterStoryMenu menu, string sourceText, IReadOnlyList<(string Text, string Name, Action Action, bool Available)> options)
    {
        var returnToJournal=_journalTalkReturn;
        if(returnToJournal is not null)
        {
            var withReturn=options.ToList();
            withReturn.Add(("返回任务记录（重新确认状态）","StarterReturnToJournal",()=>
            {
                if(ReferenceEquals(returnToJournal,_journalTalkReturn)&&ReferenceEquals(menu,_starterMenu))returnToJournal(menu);
            },true));
            options=withReturn;
        }
        long renderedEpoch = ++_starterDialogueEpoch;
        bool OwnerCurrent()=>renderedEpoch==_starterDialogueEpoch&&Page=="adventure"&&ReferenceEquals(menu,_starterMenu);
        if(!OwnerCurrent())return;
        StarterStoryText = sourceText;
        if (WantedEnvelopeProbeOnly) return;
        _starterRendering = true;
        try
        {
            var panel = OpenRetainedPanel("LegacyNpcMainWindow", "starter-npc");
            bool Live(Control node)=>GodotObject.IsInstanceValid(node)&&!node.IsQueuedForDeletion()&&node.IsInsideTree();
            bool Current()=>OwnerCurrent()&&_section=="starter-npc"&&ReferenceEquals(panel,_sourcePanel)&&Live(panel)&&panel.IsVisibleInTree();
            if(!Current())return;
            _starterButtons.Clear();panel.Bind("$bgBtn",()=>{});
            if(!Current())return;
            var grid = panel.Object("$selectGrid?") ?? throw new InvalidDataException("starter_source_npc_grid");
            var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("starter_source_npc_option"); template.Visible = false;if(!Current())return;
            var rich = panel.SetRichText("$connectLbl", GsText(sourceText), menu.NpcName, _starterActorName);
            if(!Current())return;
            Rect2? original = panel.PanelClip(grid); Rect2 bounds = original ?? default; float row = panel.GridCell(grid).Y;
            if (rich is not null && original is Rect2 clip)
            {
                rich.Name = "StarterDialogueText";if(!Current()||!Live(rich))return; var owner = (Control)rich.GetParent();
                var rect = SourcePrefabView.BoundsIn(rich, (Control)grid.GetParent());
                float maximum = Math.Max(30, grid.Position.Y + clip.End.Y - rect.Position.Y - 17 - row);
                float shown = Math.Min(rich.Size.Y, maximum);
                var content = new Control { Name = "StarterDialogueTextContent", Position = rich.Position, MouseFilter = MouseFilterEnum.Ignore };
                owner.AddChild(content);if(!Current()||!Live(content)||!Live(rich))return; rich.Reparent(content, false);if(!Current()||!Live(rich))return; rich.Position = Vector2.Zero;if(!Current())return;
                var scroll = panel.MakeScroll(owner, new Rect2(content.Position, new Vector2(rich.Size.X, shown)), content, "StarterDialogueScroll");
                if(!Current()||!Live(scroll)||!Live(rich))return;
                scroll.ZIndex = rich.ZIndex;if(!Current()||!Live(scroll))return; scroll.ZAsRelative = false;if(!Current())return;
                float top = rect.Position.Y + shown + 17 - grid.Position.Y;
                bounds = new Rect2(clip.Position.X, top, clip.Size.X, Math.Max(0, clip.End.Y - top));
            }
            for (int index = 0; index < options.Count; index++)
            {
                var option = options[index]; var slot = panel.CloneSubtree(template, grid);
                if(!Current()||!Live(slot)||!ReferenceEquals(slot.GetParent(),grid))return;
                slot.Position = template.Position + new Vector2(0, bounds.Position.Y - (original?.Position.Y ?? 0) + index * row);if(!Current()||!Live(slot))return;
                TextIn(slot, "$nameLbl", option.Text);if(!Current()||!Live(slot))return;
                var button = FirstButton(slot) ?? throw new InvalidDataException("starter_source_npc_button");
                if(!Current()||!Live(button))return;button.Name = option.Name;if(!Current()||!Live(button))return;
                if (!option.Available) button.SetMeta("starter_unavailable", true);
                if(!Current()||!Live(button))return;
                button.TooltipText = option.Text;if(!Current()||!Live(button))return;
                button.Pressed += () => { if (Current()&&!_starterBusy&&option.Available&&Live(button)&&button.IsVisibleInTree()&&!button.Disabled&&panel.IsAncestorOf(button)&&_starterButtons.Contains(button)) option.Action(); };
                _starterButtons.Add(button);
            }
            if (original is not null)
            {
                var content = new Control { Name = "StarterDialogueOptions", MouseFilter = MouseFilterEnum.Ignore }; grid.AddChild(content);if(!Current()||!Live(content))return;
                foreach (var child in grid.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_file_id")).ToArray())
                { if(!Current()||!Live(child)||!Live(content))return;var position = child.Position; child.Reparent(content, false);if(!Current()||!Live(child))return; child.Position = position;if(!Current())return; }
                panel.MakeScroll(grid, bounds, content, "StarterOptionsScroll");if(!Current())return;
            }
            if(!Current())return;
            SetStarterStoryBusy(_starterBusy);
        }
        finally { if(renderedEpoch==_starterDialogueEpoch)_starterRendering = false; }
    }
    private StarterStoryInventoryContext? _starterCraftReturnContext;
    private Action? _starterCraftReturn;
    private int _starterCraftReturnRecipe;
    private void ClearStarterCraftReturn(){_starterCraftReturnContext=null;_starterCraftReturn=null;_starterCraftReturnRecipe=0;}
    public void ShowStarterInventory(StarterStoryState state, StarterStoryInventoryContext context,long locateInstanceId=0,int returnRecipeId=0,Action? returnToCrafting=null)
    {
        if (Page != "adventure") return;
        if(!ReferenceEquals(context,_starterCraftReturnContext))ClearStarterCraftReturn();
        if(returnToCrafting is not null&&returnRecipeId is 1 or 2){_starterCraftReturnContext=context;_starterCraftReturn=returnToCrafting;_starterCraftReturnRecipe=returnRecipeId;}
        _starterInventory = state; _starterInventoryContext = context; _starterMenu = null;
        var located=locateInstanceId>0?state.Items.SingleOrDefault(i=>i.InstanceId==locateInstanceId&&(i.BagCell>=0||StarterCanEquip(i)&&i.EquipmentSlot==2||i.BagCell==-1&&i.EquipmentSlot==16)):null;
        if(located is {BagCell:>=0})_starterBagPage=OrdinaryCraftingProductLocation.Page(located.BagCell);
        if (WantedEnvelopeProbeOnly) return;
        _starterRendering = true;
        try
        {
            var panel = OpenRetainedPanel("LegacyRoleBagForm", "starter-inventory"); _starterButtons.Clear();
            _starterBagPanel=panel;_starterBagKeyboardEpoch++;_starterBagNavigation.Clear();_starterBagDetailsReturn=null;
            long keyboardEpoch=_starterBagKeyboardEpoch;
            foreach (var (_, button) in panel.Buttons()) { button.Disabled = true; button.TooltipText = "此入口尚未开放"; }
            foreach (string name in new[] { "$CloseBtn", "$closeBtn" }) foreach (var close in panel.Objects(name)) if (FirstButton(close) is { } button) { button.Disabled = false; button.Name = "StarterBagClose"; button.TooltipText = "关闭背包 · Esc";RegisterStarterBagNavigation(button); }
            foreach (string name in new[] { "$MaIntensify", "$ma", "$hideFashion?", "$RoleModel", "$sfx", "$moneyPageObj?", "$moneyPageTgt" }) panel.SetVisible(name, false);
            foreach (var label in SourcePrefabView.Descendants(panel).OfType<Label>())
                if (label.GetParent() is Control owner && owner.HasMeta("unity_name") && owner.GetMeta("unity_name").AsString().StartsWith('$')) SourcePrefabView.SetSourceText(label, "—");
            // Bind only the source dollar row that displays canonical GS Cash.
            // Its original static 金币 label is not the GS copper unit.
            var cashRow = panel.Object("$dollarTxt")?.GetParent() as Control ?? throw new InvalidDataException("starter_cash_source_row_missing");
            var cashUnit = SourcePrefabView.ChildComponent<Label>(cashRow, "text") ?? throw new InvalidDataException("starter_cash_source_unit_missing");
            if (!cashRow.HasMeta("unity_file_id") || cashRow.GetMeta("unity_file_id").AsString() != "1221704662047443" ||
                cashUnit.GetParent() is not Control cashUnitOwner || !cashUnitOwner.HasMeta("unity_file_id") || cashUnitOwner.GetMeta("unity_file_id").AsString() != "1099811731364760")
                throw new InvalidDataException("starter_cash_source_unit_binding");
            cashUnit.Name = "StarterCashUnit"; SourcePrefabView.SetSourceText(cashUnit, "铜钱：");
            panel.SetText("$dollarTxt", state.Cash.ToString()); panel.SetText("$PresentExpLabel", state.Experience.ToString()); panel.SetText("$NeedExpLabel", "—");
            int capacity = state.FreeCells + state.Items.Count(i => i.BagCell >= 0);
            foreach (var grid in panel.Objects("$bagGrid?"))
            {
                var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("starter_source_bag_template"); template.Visible = false;
                var cell = panel.GridCell(grid); bool secondary = grid.GetParent()?.GetParent() == panel.Object("$SubBagForm?");
                int offset = secondary ? 30 + _starterBagPage * 30 : 0, count = secondary ? Math.Clamp(capacity - offset, 0, 30) : Math.Min(capacity, 30);
                for (int index = 0; index < count; index++)
                {
                    var slot = panel.CloneSubtree(template, grid); slot.Position = new(index % 5 * cell.X, index / 5 * cell.Y);
                    var item = state.Items.SingleOrDefault(i => i.BagCell == offset + index);
                    foreach (string name in new[] { "$lock", "$don", "$careerLimitObj", "$attLimitObj", "$bindObj", "$flag", "select", "$quality", "$icon" }) VisibleIn(slot, name, false);
                    VisibleIn(slot, "$itemObj", item is not null);
                    var button = FirstButton(slot); if (button is null) continue;
                    button.Disabled = item is null;
                    if (item is null) continue;
                    if(StarterVerifiedIcon(item) is {} icon){VisibleIn(slot,"$icon",true);SpriteIn(slot,"$icon",SourceIcons.Get(icon));}
                    BindStarterItemButton(button, item, context, "StarterBagItem_"); TextIn(slot, "$num", item.Quantity.ToString());
                    if(item.InstanceId==located?.InstanceId)
                    { VisibleIn(slot,"select",true);button.TooltipText="已定位物品 · "+button.TooltipText;button.FocusMode=FocusModeEnum.All;button.GrabFocus(); }
                    VisibleIn(slot, "$num", item.Quantity > 1);
                }
            }
            panel.SetText("$pageLbl", (_starterBagPage + 1).ToString());
            var next = panel.Bind("$pageNext", () => { if (!_starterBusy && CurrentStarterBag(panel,context,keyboardEpoch) && 60 + _starterBagPage * 30 < capacity) { _starterBagPage++; ShowStarterInventory(state, context); } }, "StarterBagNext");
            var previous = panel.Bind("$pagePervious", () => { if (!_starterBusy && CurrentStarterBag(panel,context,keyboardEpoch) && _starterBagPage > 0) { _starterBagPage--; ShowStarterInventory(state, context); } }, "StarterBagPrevious");
            if (next is not null){ next.Disabled = 60 + _starterBagPage * 30 >= capacity;RegisterStarterBagNavigation(next);}
            if (previous is not null){ previous.Disabled = _starterBagPage == 0;RegisterStarterBagNavigation(previous);}
            // Use the retained equipment grid as a container. A text-only owned
            // item occupies the original weapon control; no Unity item icon or
            // weapon model is asserted to represent the GS 0/0/10015 reward.
            if (panel.Object("$EquipGrid?") is { } equipment)
                foreach (var slot in equipment.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_name")))
                {
                    // The prefab's bg_0038 is an inactive green cover, not an
                    // empty socket. Keep it inactive and do not substitute an
                    // unproven Unity item image for this GS-owned item.
                    VisibleIn(slot, "$icon", false); VisibleIn(slot, "$bgCover", false); VisibleIn(slot,"select",false);
                    if (slot.GetMeta("unity_name").AsString() != "wuqi" || state.Items.SingleOrDefault(i => i.EquipmentSlot == 2) is not { } item || FirstButton(slot) is not { } button) continue;
                    BindStarterItemButton(button, item, context, "StarterEquippedItem_");
                    if(item.InstanceId==located?.InstanceId)
                    {VisibleIn(slot,"select",true);button.TooltipText="已定位刚确认的装备 · "+button.TooltipText;button.FocusMode=FocusModeEnum.All;button.GrabFocus();}
                }
            SetStarterStoryBusy(_starterBusy); BindOrdinaryGrowthBag(panel, state); BindRoleBagPreview(panel);
            BindStarterBagSearch(panel,state,context);
            // Read-only snapshot summary; not a new inventory capacity or admission rule.
            var countedItems=state.Items.Where(i=>i.BagCell>=0).ToArray();
            if(CurrentStarterBag(panel,context,keyboardEpoch)&&ReferenceEquals(state,_starterInventory)&&
                state.FreeCells is >=0 and <=64&&countedItems.Length<=64&&state.FreeCells+countedItems.Length<=64&&
                countedItems.All(i=>i.BagCell<64&&i.InstanceId>0)&&
                countedItems.Select(i=>i.BagCell).Distinct().Count()==countedItems.Length&&
                countedItems.Select(i=>i.InstanceId).Distinct().Count()==countedItems.Length&&
                panel.Object("$MainBagForm?") is {} summaryAnchor)
            {
                var summary=new Label{Name="StarterBagSpaceSummary",Position=new(-225,-518),Size=new(450,44),
                    Text=$"上次确认：空格 {state.FreeCells} · 占用 {countedItems.Length}\n快照合计 {state.FreeCells+countedItems.Length}（计算值，非可写额度）",
                    MouseFilter=MouseFilterEnum.Ignore,AutowrapMode=TextServer.AutowrapMode.WordSmart};
                summaryAnchor.AddChild(summary);
                if(!CurrentStarterBag(panel,context,keyboardEpoch)||!ReferenceEquals(state,_starterInventory))
                {if(GodotObject.IsInstanceValid(summary)&&!summary.IsQueuedForDeletion())summary.QueueFree();return;}
            }
            if(CurrentStarterBag(panel,context,keyboardEpoch)&&ReferenceEquals(state,_starterInventory)&&panel.Object("$MainBagForm?") is{} loafAnchor)
            {
                var loaf=new Button{Name="StarterBagLoafDiscard",Text="NEW 额外窝头丢弃 / 核对原请求",Position=new(-225,-470),Size=new(450,38),Disabled=_starterBusy,FocusMode=FocusModeEnum.All};
                loaf.TooltipText="只打开读取/核对面板，不自动丢弃。完成282后额外自制窝头才可能合格；永久整件零返还。";
                loafAnchor.AddChild(loaf);
                if(!CurrentStarterBag(panel,context,keyboardEpoch)||!ReferenceEquals(state,_starterInventory))
                {if(GodotObject.IsInstanceValid(loaf)&&!loaf.IsQueuedForDeletion())loaf.QueueFree();return;}
                _starterButtons.Add(loaf);RegisterStarterBagNavigation(loaf);
                loaf.Pressed+=()=>{if(CurrentStarterBag(panel,context,keyboardEpoch)&&ReferenceEquals(state,_starterInventory)&&StarterLoafDiscardPanelSourceCurrent(context))StarterLoafDiscardPanelRequested?.Invoke(context);};
            }
            if(ReferenceEquals(context,_starterCraftReturnContext)&&_starterCraftReturn is {} returnAction&&_starterCraftReturnRecipe is 1 or 2&&panel.Object("$MainBagForm?") is {} returnAnchor)
            {
                var back=new Button{Name="StarterBagReturnToCrafting",Text="返回离开前配方："+OrdinaryCraftingDefinitions.Recipe(_starterCraftReturnRecipe).Name,
                    Position=new(-225,-426),Size=new(450,38),Disabled=_starterBusy,FocusMode=FocusModeEnum.All};
                back.TooltipText="只重新读取制作状态；数量重置为1，不开始制作或恢复队列";
                returnAnchor.AddChild(back);
                if(!CurrentStarterBag(panel,context,keyboardEpoch)||!ReferenceEquals(state,_starterInventory)||!ReferenceEquals(returnAction,_starterCraftReturn))
                {if(GodotObject.IsInstanceValid(back)&&!back.IsQueuedForDeletion())back.QueueFree();return;}
                _starterButtons.Add(back);RegisterStarterBagNavigation(back);
                back.Pressed+=()=>
                {
                    if(_starterBusy||!CurrentStarterBag(panel,context,keyboardEpoch)||!ReferenceEquals(state,_starterInventory)||
                        !ReferenceEquals(context,_starterCraftReturnContext)||!ReferenceEquals(returnAction,_starterCraftReturn)||
                        context.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())return;
                    ClearStarterCraftReturn();returnAction();
                };
            }
            Button? locatedCapButton=null;
            // NEW supplemental row, not a claim that the source prefab has a GS slot16.
            if(panel.Object("$EquipGrid?") is Control oldCapGrid)
                foreach(var old in oldCapGrid.GetChildren().OfType<Button>().Where(b=>b.Name.ToString()=="NewHeadgearFocusSlot16").ToArray())
                {oldCapGrid.RemoveChild(old);old.QueueFree();}
            if(state.Items.SingleOrDefault(i=>i.EquipmentSlot==16) is{} cap && panel.Object("$EquipGrid?") is Control capGrid)
            {
                float bottom=capGrid.GetChildren().OfType<Control>().Select(c=>c.Position.Y+c.Size.Y).DefaultIfEmpty(0).Max();
                var capButton=new Button{Name="NewHeadgearFocusSlot16",Text="NEW位置16："+cap.Name+" · 核对/卸下",Position=new Vector2(0,bottom+4),CustomMinimumSize=new Vector2(240,44)};
                capGrid.AddChild(capButton);capButton.Disabled=_starterBusy;
                capButton.Pressed+=()=>{if(!_starterBusy&&CurrentStarterBag(panel,context,keyboardEpoch))HeadgearFocusRequested?.Invoke(context,cap);};
                RegisterStarterBagNavigation(capButton);_starterButtons.Add(capButton);
                if(cap.InstanceId==located?.InstanceId){capButton.TooltipText="已定位装备 · "+cap.Name+" · 位置16（只定位，尚未操作）";locatedCapButton=capButton;}
            }
            RefreshStarterBagKeyboard();
            if(located is null&&!_starterBusy)_starterBagNavigation.FirstOrDefault(StarterBagCanFocus)?.GrabFocus();
            else if(locatedCapButton is not null&&!_starterBusy&&CurrentStarterBag(panel,context,keyboardEpoch)&&ReferenceEquals(state,_starterInventory)&&StarterBagCanFocus(locatedCapButton))locatedCapButton.GrabFocus();
        }
        finally { _starterRendering = false; }
    }
    public event Action<StarterStoryInventoryContext,StarterStoryItemState>? StarterHeadgearRequested;
    public event Action<StarterStoryInventoryContext,StarterStoryItemState>? HeadgearFocusRequested;
    private static bool StarterCanUseHeadgear(StarterStoryItemState i)=>i.BagCell>=0&&i.Genre==2&&i.Detail==96&&i.Particular==79&&i.Quantity==1&&i.SourceCatalogSha256=="3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3";
    private static bool StarterCanEquip(StarterStoryItemState item) => item.Genre == 0 && item.Detail == 0 && item.Particular == 10015 &&
        item.SourceCatalogSha256 == "a75fd44be6a86cf01f2ff8c41b9fa851c09b335d0d8d40411f11ae534dc19eec";
    private static string? StarterVerifiedIcon(StarterStoryItemState item)=>(item.Genre,item.Detail,item.Particular,item.SourceCatalogSha256) switch
    {
        (1,1,1,"fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812")=>"UI_Item:food_001a0",
        (2,1,2,"3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3")=>"UI_Item:coll_002a0",
        // Exact GS tuple + cap-source hash. All male client candidates share this icon; no prototype ID is selected.
        (0,103,2,"d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439")=>"UI_Item:man1_cap_002a0",
        (0,103,38,"d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439")=>"UI_Item:fm1_cap_002a0",
        _=>null
    };
    private void BindStarterItemButton(Button button, StarterStoryItemState item, StarterStoryInventoryContext context, string prefix)
    {
        var panel=_starterBagPanel;long epoch=_starterBagKeyboardEpoch;RegisterStarterBagNavigation(button);
        button.Name = prefix + item.InstanceId; button.Disabled = false; button.TooltipText = item.Name + (item.EquipmentSlot > 0 ? " · 已装备" : StarterCanEquip(item) ? " · 点击查看，右键装备" : " · 点击查看");
        int slotDepth = button.GetParent() is Control owner
            ? SourcePrefabView.Descendants(owner).OfType<CanvasItem>().Select(c => c.ZIndex).DefaultIfEmpty(button.ZIndex).Max() : button.ZIndex;
        var label = new Label { Name = "StarterOwnedItemName", Text = item.Quantity > 1 ? item.Name + "\n×" + item.Quantity : item.Name, MouseFilter = MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, AutowrapMode = TextServer.AutowrapMode.Arbitrary,
            ZAsRelative = false, ZIndex = Math.Min(4000, slotDepth + 1) };
        label.AddThemeFontSizeOverride("font_size", 28); label.AddThemeColorOverride("font_color", Ui.Gold);
        label.AddThemeColorOverride("font_outline_color", Colors.Black); label.AddThemeConstantOverride("outline_size", 4);
        button.AddChild(label); Ui.Fill(label); if(StarterVerifiedIcon(item) is not null)label.Visible=false;
        button.Pressed += () => { if (!_starterBusy && CurrentStarterBag(panel,context,epoch)) { _starterBagDetailsReturn=button;OpenStarterItem(item, context); } };
        button.GuiInput += input => { if (StarterCanEquip(item) && input is InputEventMouseButton { ButtonIndex: MouseButton.Right, Pressed: true } && !_starterBusy && CurrentStarterBag(panel,context,epoch)) StarterStoryEquipmentRequested?.Invoke(context, item, item.EquipmentSlot == 0); };
        _starterButtons.Add(button);
    }
    public event Action<StarterStoryInventoryContext,StarterStoryItemState>? StarterBandageReadRequested;
    // Description matching only makes a read shortcut discoverable; the server proves ownership/use eligibility.
    private static bool StarterBandageReadDescription(StarterStoryItemState item) =>
        item is {InstanceId:>0,Generation:1,Genre:1,Detail:0,Particular:1,Quantity:1,BagCell:>=0 and<64,EquipmentSlot:0};
    public bool StarterBandageReadSourceCurrent(StarterStoryInventoryContext context,StarterStoryItemState item) =>
        !_starterBusy&&CurrentStarterBag(_starterBagPanel,context,_starterBagKeyboardEpoch,true)&&
        context.ExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()&&StarterBandageReadDescription(item)&&
        _starterInventory is {} state&&state.CharacterId==context.CharacterId&&state.Generation==context.Generation&&state.Revision==context.Revision&&
        state.Items.Any(x=>ReferenceEquals(x,item))&&state.Items.Count(x=>x.InstanceId==item.InstanceId)==1;
    public event Action<StarterStoryInventoryContext>? StarterLoafDiscardPanelRequested;
    public bool StarterLoafDiscardPanelSourceCurrent(StarterStoryInventoryContext context)=>
        !_starterBusy&&CurrentStarterBag(_starterBagPanel,context,_starterBagKeyboardEpoch,true)&&
        context.ExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()&&_starterInventory is{} state&&
        state.CharacterId==context.CharacterId&&state.Generation==context.Generation&&state.Revision==context.Revision;
    public event Action<StarterStoryInventoryContext,StarterStoryItemState>? StarterLoafDiscardReadRequested;
    // Description matching only makes a read shortcut discoverable; the server proves ownership/use eligibility.
    private static bool StarterLoafDiscardReadDescription(StarterStoryItemState item) =>
        item is {InstanceId:>0,Generation:1,Genre:1,Detail:1,Particular:1,Quantity:1,BagCell:>=0 and<64,EquipmentSlot:0};
    public bool StarterLoafDiscardReadSourceCurrent(StarterStoryInventoryContext context,StarterStoryItemState item) =>
        !_starterBusy&&CurrentStarterBag(_starterBagPanel,context,_starterBagKeyboardEpoch,true)&&
        context.ExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()&&StarterLoafDiscardReadDescription(item)&&
        _starterInventory is {} state&&state.CharacterId==context.CharacterId&&state.Generation==context.Generation&&state.Revision==context.Revision&&
        state.Items.Any(x=>ReferenceEquals(x,item))&&state.Items.Count(x=>x.InstanceId==item.InstanceId)==1;
    private void OpenStarterItem(StarterStoryItemState item, StarterStoryInventoryContext context)
    {
        if (_sourceItemTip is not null && GodotObject.IsInstanceValid(_sourceItemTip)) _sourceItemTip.QueueFree();
        var tip = SourcePrefabView.Create(_modal, "LegacyItemTips"); _sourceItemTip = tip; tip.ShowRoot(); tip.SetLegacyLayerOffset(1500); tip.MouseFilter = MouseFilterEnum.Stop;
        long epoch=_starterBagKeyboardEpoch;var origin=_starterBagDetailsReturn;
        bool TipCurrent() => CurrentStarterBag(_starterBagPanel,context,epoch,true)&&
            ReferenceEquals(tip,_sourceItemTip)&&GodotObject.IsInstanceValid(tip)&&!tip.IsQueuedForDeletion()&&tip.IsVisibleInTree();
        var back=tip.Bind("$closeBg",()=>{if(!TipCurrent())return;CloseStarterBagDetails(tip,context,epoch,origin);},"StarterItemDetailsBack")
            ??throw new InvalidDataException("starter_source_item_close");
        back.Disabled=false;back.TooltipText="返回背包 · Esc（不使用或变更物品）";
        // Return owns initial focus. The training-weapon action and the explicit bandage read
        // shortcut join its modal keyboard cycle; other gear stays unchanged.
        foreach(var (_,b) in tip.Buttons())b.FocusMode=FocusModeEnum.None;
        back.FocusMode=FocusModeEnum.All;back.FocusNext=back.GetPath();back.FocusPrevious=back.GetPath();
        RefreshStarterBagKeyboard();back.GrabFocus();
        tip.SetText("$itemName", item.Name); tip.SetText("$itemClass", item.Genre == 0 ? "装备" : item.Genre == 1 ? "药品" : "物品"); tip.SetText("$itemDurable", "—"); tip.SetText("$itemCount_Bag", (item.BagCell >= 0 ? item.Quantity : 0).ToString()); tip.SetText("$itemCount_Bank", "—");
        tip.SetText("$itemStack", item.Quantity.ToString()); tip.SetText("$itemDes", item.Genre == 0 ? $"需要等级 {item.RequiredLevel}\n负重 {item.Weight}" : $"数量 {item.Quantity}\n负重 {item.Weight}"); tip.SetText("$itemFlagInfo", item.EquipmentSlot > 0 ? "已装备" : "在背包中");
        foreach (string name in new[] { "$gold", "$sliver", "$coin" }) tip.SetText(name, "—");
        foreach (string name in new[] { "$itemIcon", "$miJiAttr", "$LinshiEquipInfo" }) tip.SetVisible(name, false);
        if(StarterVerifiedIcon(item) is {} verified){tip.SetVisible("$itemIcon",true);SpriteIn(tip,"$itemIcon",SourceIcons.Get(verified));}
        var grid = tip.Object("$btnGrid?") ?? throw new InvalidDataException("starter_source_item_actions");
        var template = tip.GridTemplate(grid) ?? grid.GetChildren().OfType<Control>().First(c => c.HasMeta("unity_name")); template.Visible = false;
        if(StarterBandageReadDescription(item))
        {
            tip.SetText("$itemFlagInfo","核对后仍需明确选择并确认使用");
            var readAction=tip.CloneSubtree(template,grid);TextIn(readAction,"$name","核对使用绷带（不消耗）");
            var readButton=FirstButton(readAction)??throw new InvalidDataException("starter_bandage_read_button");
            readButton.Name="StarterReadBandage_"+item.InstanceId;
            var panel=_starterBagPanel;var state=_starterInventory;
            readButton.Pressed+=()=>
            {
                if(!TipCurrent()||!StarterBandageReadSourceCurrent(context,item))return;
                CloseStarterBagDetails(tip,context,epoch,origin);
                // Closing returns keyboard focus and may synchronously replace the inventory.
                if(!CurrentStarterBag(panel,context,epoch)||!ReferenceEquals(state,_starterInventory)||!StarterBandageReadSourceCurrent(context,item))return;
                StarterBandageReadRequested?.Invoke(context,item);
            };
            readButton.FocusMode=FocusModeEnum.All;
            readButton.FocusNext=back.GetPath();readButton.FocusPrevious=back.GetPath();
            back.FocusNext=readButton.GetPath();back.FocusPrevious=readButton.GetPath();
            readButton.TooltipText="只读取当前绷带资格，不消耗、不自动确认使用 · Tab切换，Enter/Space核对";
            _starterButtons.Add(readButton);SetStarterStoryBusy(_starterBusy);return;
        }
        if(StarterLoafDiscardReadDescription(item))
        {
            tip.SetText("$itemFlagInfo","NEW 完成282后可核对额外自制窝头；永久丢弃零返还");
            var readAction=tip.CloneSubtree(template,grid);TextIn(readAction,"$name","核对窝头丢弃资格（不消耗）");
            var readButton=FirstButton(readAction)??throw new InvalidDataException("starter_loaf_discard_read_button");
            readButton.Name="StarterReadLoafDiscard_"+item.InstanceId;
            var panel=_starterBagPanel;var state=_starterInventory;
            readButton.Pressed+=()=>
            {
                if(!TipCurrent()||!StarterLoafDiscardReadSourceCurrent(context,item))return;
                CloseStarterBagDetails(tip,context,epoch,origin);
                // Closing returns keyboard focus and may synchronously replace the inventory.
                if(!CurrentStarterBag(panel,context,epoch)||!ReferenceEquals(state,_starterInventory)||!StarterLoafDiscardReadSourceCurrent(context,item))return;
                StarterLoafDiscardReadRequested?.Invoke(context,item);
            };
            readButton.FocusMode=FocusModeEnum.All;
            readButton.FocusNext=back.GetPath();readButton.FocusPrevious=back.GetPath();
            back.FocusNext=readButton.GetPath();back.FocusPrevious=readButton.GetPath();
            readButton.TooltipText="只读取当前窝头丢弃资格，不消耗、不自动确认丢弃 · Tab切换，Enter/Space核对";
            _starterButtons.Add(readButton);SetStarterStoryBusy(_starterBusy);return;
        }
        if(StarterCanUseHeadgear(item))
        {
            tip.SetText("$itemDes","NEW固定基础，不自动装备\n限外观1011/10212；原资料不直接加成\n原Body及额外参数待证");
            var use=tip.CloneSubtree(template,grid);TextIn(use,"$name","使用");
            var useButton=FirstButton(use)??throw new InvalidDataException("headgear_source_use_button");useButton.Name="StarterUseHeadgear_"+item.InstanceId;
            useButton.Pressed+=()=>{if(_starterBusy||!TipCurrent())return;StarterHeadgearRequested?.Invoke(context,item);tip.QueueFree();_sourceItemTip=null;};
            useButton.FocusMode=FocusModeEnum.All;
            useButton.FocusNext=back.GetPath();useButton.FocusPrevious=back.GetPath();
            back.FocusNext=useButton.GetPath();back.FocusPrevious=useButton.GetPath();
            _starterButtons.Add(useButton);SetStarterStoryBusy(_starterBusy);return;
        }
        if(item.Genre==0&&item.Detail==103&&item.Particular==2&&item.SourceCatalogSha256=="d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439")
        {
            tip.SetText("$itemDes","原资料外防12/内防4，未接玩家受击效果。\nNEW头饰位置16仅限明确选择的新角色；核对后可请求装备。\n+5是限定训练/已开放技能兔链的攻击输入，不是固定HP伤害。");
            var headgearAction=tip.CloneSubtree(template,grid);TextIn(headgearAction,"$name","核对NEW头饰");
            var headgearButton=FirstButton(headgearAction)??throw new InvalidDataException("headgear_focus_button");
            headgearButton.Pressed+=()=>{if(_starterBusy||!TipCurrent())return;HeadgearFocusRequested?.Invoke(context,item);tip.QueueFree();_sourceItemTip=null;};
            headgearButton.FocusMode=FocusModeEnum.All;
            headgearButton.FocusNext=back.GetPath();headgearButton.FocusPrevious=back.GetPath();
            back.FocusNext=headgearButton.GetPath();back.FocusPrevious=headgearButton.GetPath();
            headgearButton.TooltipText="只核对当前NEW头饰状态，不自动装备 · Tab切换，Enter/Space核对";
            _starterButtons.Add(headgearButton);SetStarterStoryBusy(_starterBusy);return;
        }
        if(item.Genre==0&&item.Detail==103)tip.SetText("$itemDes","NEW固定基础，暂不装备\n等级8 负重5 耐久25\n源外防12 内防4，均未生效");
        if (!StarterCanEquip(item))
        { tip.SetText("$itemFlagInfo", item.Genre==0&&item.Detail==103 ? "NEW可存仓 · 暂不装备" : item.Genre == 0 ? "装备暂未开放" : "使用暂未开放"); return; }
        var action = tip.CloneSubtree(template, grid); bool equip = item.EquipmentSlot == 0; TextIn(action, "$name", equip ? "装备" : "卸下");
        var button = FirstButton(action) ?? throw new InvalidDataException("starter_source_item_button"); button.Name = "StarterEquipItem_" + item.InstanceId;
        button.Pressed += () => { if (_starterBusy || !TipCurrent()) return; StarterStoryEquipmentRequested?.Invoke(context, item, equip); tip.QueueFree(); _sourceItemTip = null; };
        button.FocusMode=FocusModeEnum.All;
        button.FocusNext=back.GetPath();button.FocusPrevious=back.GetPath();
        back.FocusNext=button.GetPath();back.FocusPrevious=button.GetPath();
        button.TooltipText=(equip?"装备":"卸下")+"当前训练武器 · Tab切换，Enter/Space确认";
        _starterButtons.Add(button); SetStarterStoryBusy(_starterBusy);
    }
    private void StarterStoryModalClosing()
    {
        if (_starterRendering || _section is not ("starter-npc" or "starter-inventory" or "starter-journal")) return;
        // Clear the local identity before notifying the controller; its local
        // close may reenter CloseModal without recursively requesting a close.
        _journalTalkReturn=null;ClearStarterCraftReturn();_starterProgressMenu=null;_starterProgressState=null;
        if (_section == "starter-journal") ClearTaskJournalSearch();
        _starterRendering = true;
        try { RetireStarterBagKeyboard();_starterMenu = null; _starterTown = null; _starterInventory = null; _starterInventoryContext = null; _starterButtons.Clear(); StarterStoryCloseRequested?.Invoke(); }
        finally { _starterRendering = false; }
    }
    public void CloseStarterStoryLocally()
    {
        _journalTalkReturn=null;ClearStarterCraftReturn();_starterProgressMenu=null;_starterProgressState=null;
        bool wasRendering = _starterRendering;
        if (_section == "starter-journal" && !wasRendering) ClearTaskJournalSearch();
        _starterRendering = true;
        try
        {
            if (_section is "starter-npc" or "starter-inventory" or "starter-journal") CloseModal();
            RetireStarterBagKeyboard();_starterMenu = null; _starterTown = null; _starterInventory = null; _starterInventoryContext = null; _starterButtons.Clear(); StarterStoryText = ""; StarterStoryTaskId = 0; StarterStoryDialoguePage = -1;
        }
        finally { _starterRendering = wasRendering; }
    }
    public void ResetStarterStoryUi() { CloseStarterStoryLocally(); ResetTaskJournal(); _starterBusy = false; _starterActorName = ""; _starterBagPage = 0; }
}
