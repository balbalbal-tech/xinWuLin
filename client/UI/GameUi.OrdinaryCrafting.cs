using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action? OrdinaryCraftingProductRequested;
    private Button? _craftingProduct;
    public event Action? OrdinaryCraftingOpenRequested, OrdinaryCraftingStartRequested, OrdinaryCraftingCancelRequested;
    private SourcePrefabView? _craftingPanel;
    private Button? _craftingStart, _craftingCancel, _craftingAdd, _craftingSubtract;
    private int _craftingCount=1, _craftingQueueCompleted, _craftingQueueRequested, _craftingQueueRecipeId=1;
    private bool _craftingQueueActive;
    private int _craftingSelectionLimit;
    private OrdinaryCraftingState? _craftingQuantitySnapshot;
    private long _craftingCountBindingEpoch;
    private long _craftingRenderGeneration;
    private readonly List<(Button Button,Control.GuiInputEventHandler Handler)> _craftingCountKeyBindings=[];
    private string _craftingCountAdjustment="";
    private string _craftingQueueStatus="";
    public int OrdinaryCraftingCount => _craftingCount;
    public int OrdinaryCraftingRecipeId { get; private set; } = 1;
    private readonly Dictionary<int,Button> _craftingRecipeButtons = [];
    public bool OrdinaryCraftingQueueView => OrdinaryCraftingOpen && !_lifeSkillList;
    public long OrdinaryCraftingViewEpoch { get; private set; }
    private Control? _craftingFamily, _craftingRecipe;
    public bool OrdinaryCraftingOpen => _section == "ordinary-crafting" && (WantedEnvelopeProbeOnly || _modal?.Visible == true);
    public string OrdinaryCraftingText { get; private set; } = "";
    private void BindOrdinaryCraftingHud()
    {
        if (_adventureHud?.Bind("$skillFormBtn",()=>OrdinarySkillsOpenRequested?.Invoke(),"OrdinarySkillsOpen") is {} b)
        { b.Disabled=false; b.TooltipText="技能 · 基本 / 生活 · F5"; }
    }
    public void OpenOrdinaryCrafting(int recipeId=1)
    {
        if (Page != "adventure" || recipeId is not (1 or 2)) return;
        _craftingRenderGeneration++;
        RetireCraftingCountKeys();
        OrdinaryCraftingViewEpoch++; _craftingQuantitySnapshot=null; _craftingCount=1; _craftingSelectionLimit=0;_craftingCountAdjustment=""; _lifeSkillList=false; OrdinaryCraftingRecipeId=recipeId; _craftingRecipeButtons.Clear();
        if (WantedEnvelopeProbeOnly) { _section="ordinary-crafting"; return; }
        var p = OpenRetainedPanel("LegacySkillForm","ordinary-crafting"); _craftingPanel=p; p.SetLegacyLayerOffset(1500);
        // Source prefab geometry, atlas images and text components are retained.
        // Only the bounded life branch is bound; other tabs are not fabricated.
        foreach(var (_,b) in p.Buttons()) b.Disabled=true;
        foreach(string page in new[]{"$jiBenPage?","$jinJiePage?","$miJiPage?","$fuMiJiPage?"}) p.SetVisible(page,false);
        p.SetVisible("$shengHuoPage?",true); p.SetVisible("$ShengHuoFuskillPage?",true); p.SetVisible("$SkiiShengcanPage?",true); p.SetVisible("$SkiiCaijiPage?",false);
        p.SetVisible("$caijiDashi?",false); p.SetVisible("$shengchanDashi?",false);
        foreach (var close in p.Objects("$closeBtn")) if (FirstButton(close) is {} b) { b.Disabled=false; }
        if (p.Bind("$shengHuoBtn", () =>
        {
            // A retained old delegate must not reset a newer panel's selection.
            // Entry from the recipe page is valid even before list mode starts.
            if (OrdinaryCraftingOpen && ReferenceEquals(_craftingPanel, p) &&
                ReferenceEquals(_sourcePanel, p) && GodotObject.IsInstanceValid(p) &&
                !p.IsQueuedForDeletion() && p.IsInsideTree() && p.IsVisibleInTree())
                OpenLifeSkillJournal();
        }, "OrdinaryCraftingLifeTab") is {} life) {life.Disabled=false;life.ButtonPressed=true;life.FocusMode=FocusModeEnum.All;}
        BindLifeSkillJournal(p);
        if(p.Bind("$jiBenBtn", () =>
        {
            // A retired crafting tab must not toggle or replace a newer skills panel.
            if (OrdinaryCraftingOpen && ReferenceEquals(_craftingPanel, p) &&
                ReferenceEquals(_sourcePanel, p) && GodotObject.IsInstanceValid(p) &&
                !p.IsQueuedForDeletion() && p.IsInsideTree() && p.IsVisibleInTree())
                OrdinarySkillsOpenRequested?.Invoke();
        }, "OrdinaryCombatBasicTab") is {} basic) {basic.Disabled=false;basic.FocusMode=FocusModeEnum.All;}
        var familyGrid=p.Object("$fuSkillGrid?");
        if(familyGrid is not null && p.GridTemplate(familyGrid) is {} family)
        {
            family.Visible=true; _craftingFamily=family;
            TextIn(family,"$skillName","家传技艺"); TextIn(family,"$skillLevel","—"); TextIn(family,"$skillValue","任务称：江湖技艺");
            VisibleIn(family,"$ShulianSlider",false); VisibleIn(family,"$skillIcon",false);
            if (FirstButton(family) is {} b) { b.Name="OrdinaryCraftingFamily1";b.Disabled=false;b.TooltipText="家传技艺（任务称江湖技艺） · family 1"; }
        }
        if(p.Object("$ShengHuoFuskillPage?") is {} details) TextIn(details,"$titleName","家传技艺");
        if(p.Object("$PeifangListTable?") is {} table && p.GridTemplate(table) is {} category)
        {
            category.Visible=true; TextIn(category,"$name","家传技艺");
            if(SourcePrefabView.ChildNamed(category,"$Grid?") is {} recipes && p.GridTemplate(recipes) is {} recipe)
            {
                _craftingRecipe=recipe;
                var secondRecipe=p.CloneSubtree(recipe,recipes);
                foreach(int id in new[]{1,2})
                {
                    var row=id==1?recipe:secondRecipe;row.Visible=true;
                    if(id==2)row.Position=recipe.Position+new Vector2(0,p.GridCell(recipes).Y);
                    TextIn(row,"$name",OrdinaryCraftingDefinitions.Recipe(id).Name);
                    if(FirstButton(row) is {} button)
                    {
                        _craftingRecipeButtons.Add(id,button);button.Disabled=false;button.FocusMode=FocusModeEnum.All;
                        button.Name="OrdinaryCraftingRecipe"+id;
                        button.TooltipText="NEW 选择配方；焦点在配方行时可按↑↓切换。仅停止未提交的后续件，不取消当前制造";
                        button.Pressed+=()=>SelectCraftingRecipe(p,button,id,false);
                        BindCraftingRecipeKeys(p,button,id);
                    }
                }
            }
        }
        foreach(string name in new[]{"$consumeGrid?","$DayGetValue","DayGet","youpinglv","$youpinValue","$expNumlabel"}) p.SetVisible(name,false);
        p.SetVisible("$ScTripbtn",true);
        _craftingProduct=p.Bind("$ScTripbtn",()=>{if(CurrentCraftingPanel(p)&&_craftingProduct?.Disabled==false)OrdinaryCraftingProductRequested?.Invoke();},"OrdinaryCraftingLastProduct");
        if(_craftingProduct is not null){_craftingProduct.Disabled=true;_craftingProduct.FocusMode=FocusModeEnum.All;_craftingProduct.Text="查看\n上次成品";_craftingProduct.AddThemeFontSizeOverride("font_size",22);_craftingProduct.TooltipText="查看上次已确认成品；只定位，不使用或转移";}
        p.SetVisible("$Scicon",false); // NEW explicit text action, not an unverified product image.
        p.SetText("$itemname","窝头");p.SetText("$expNumlabel","—");p.SetText("$JingliValue","2");p.SetText("$JingqianValue","0");
        p.SetText("Needlable","无材料");p.SetText("$jingliAndJingduValue","正在同步…");
        BindOrdinaryCraftingQueueControls(p);
        BindOrdinaryRestControls(p);
        // NEW: stop only remaining local intent; outside a queue retain server Cancel.
        if(p.Object("$MakeAllBtn") is {} cancel) TextIn(cancel,"lab","取消制造");
        if(p.Object("$MakeBtn") is {} start) start.TooltipText="消耗2精力 · 3秒（新增临时规则） · 服务端确认后入包";
    }
    public void ShowOrdinaryCrafting(OrdinaryCraftingState? state,bool busy,bool fresh,string notice)
    {
        long render=++_craftingRenderGeneration;
        _craftingQuantitySnapshot=!busy && fresh ? state : null;
        var resources=OrdinaryCraftingResourceDisplay.From(state,busy,fresh,OrdinaryCraftingRecipeId);
        bool countLocked=busy||!fresh||state?.Pending is not null||_craftingQueueActive;
        _craftingSelectionLimit=!countLocked && state?.Recipe.Id==OrdinaryCraftingRecipeId
            ? Business.OrdinaryCraftingQueue.SelectionLimit(state) : 0;
        // Never rewrite an in-flight queue; only narrow the next unsent selection.
        if (_craftingSelectionLimit>0 && _craftingCount>_craftingSelectionLimit)
        {
            _craftingCountAdjustment=$"NEW 已按确认精力将本次数量从{_craftingCount}调整为{_craftingSelectionLimit}件";
            _craftingCount=_craftingSelectionLimit;
        }
        string status=busy?"等待服务器确认…":!fresh?notice.Length>0?notice:"正在同步…":state?.Pending is {} pending?
            $"制造中 · {OrdinaryCraftingDefinitions.Recipe(pending.RecipeId).Name} · {Math.Max(0,(pending.DueUnixMs-DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())/1000d):0.0}秒":notice.Length>0?notice:state?.CanStart==true?state.Adopted?"3秒制造（新增规则）":"初始开放 · 3秒（新增）":state?.Recipe.KnownLevel==0?"尚未学习":"条件不足";
        string displayStatus=status;
        if (_craftingQueueRequested > 0)
        {
            string current=busy||!fresh?"待确认":state?.Pending is not null?"制造中":state?.LastReceipt is {Status:"completed"}?"已入包":state?.CanStart==true?"可制造":"条件不足";
            displayStatus=_craftingQueueActive?$"NEW {OrdinaryCraftingDefinitions.Recipe(_craftingQueueRecipeId).Name} {_craftingQueueCompleted}/{_craftingQueueRequested} · 当前{current}":
                _craftingQueueCompleted==_craftingQueueRequested?$"NEW {OrdinaryCraftingDefinitions.Recipe(_craftingQueueRecipeId).Name} 已完成{_craftingQueueCompleted}/{_craftingQueueRequested}":$"NEW {OrdinaryCraftingDefinitions.Recipe(_craftingQueueRecipeId).Name} 后续停止 · 当前{current}";
            status=$"NEW {(_craftingQueueActive||_craftingQueueCompleted==_craftingQueueRequested?"":"停止前确认 ")}{_craftingQueueCompleted}/{_craftingQueueRequested} · {_craftingQueueStatus}\n{status}";
        }
        if (_craftingCount>1 && fresh && state is not null && !Business.OrdinaryCraftingQueue.Known(state))
        { displayStatus="NEW队列不支持当前规则"; status=displayStatus+"\n"+status; }
        // A successful read can still report a known current eligibility block.
        // Preserve prior result/queue text; this is not a request or permission.
        string? unavailable = !busy && fresh && state is { CanStart: false, Pending: null }
            ? state.Code switch
            {
                "craft_inventory_full" => "当前不可制作：行囊已满",
                "craft_stamina_insufficient" => "当前不可制作：精力不足",
                "craft_history_capacity" => "当前不可制作：制造记录已达上限",
                "craft_weight_exceeded" => "当前不可制作：行囊负重超限",
                "craft_item_identity_exhausted" => "当前不可制作：物品编号已达上限",
                _ => null
            } : null;
        if (unavailable is not null)
        {
            displayStatus = unavailable + "\n" + displayStatus;
            status = unavailable + "\n" + status;
        }
        // A terminal receipt is history, not a current availability decision.
        // Preserve notice/queue text; do not infer a refund or interruption cause.
        string? cancelled = !busy && fresh && state is { Pending: null,
            LastReceipt: { Status: "cancelled", ItemInstanceId: 0 } receipt }
            ? receipt.Code switch
            {
                "craft_cancelled" => "上次制造已取消",
                "craft_interrupted" => "上次制造已取消：制造中断",
                "craft_inventory_full" => "上次制造已取消：行囊已满",
                "craft_weight_exceeded" => "上次制造已取消：行囊负重超限",
                "craft_item_identity_exhausted" => "上次制造已取消：物品编号已达上限",
                _ => null
            } : null;
        if (cancelled is not null)
        {
            cancelled += " · "+OrdinaryCraftingDefinitions.Recipe(state!.LastReceipt!.RecipeId).Name;
            displayStatus += "\n" + cancelled;
            status += "\n" + cancelled;
        }
        // Historical completion from this confirmed snapshot, never an inventory location claim.
        if (!busy && fresh && !_craftingQueueActive && state is { Pending: null,
            LastReceipt: { Status: "completed", Code: "", ItemInstanceId: > 0 } completed } &&
            OrdinaryCraftingDefinitions.KnownId(completed.RecipeId) &&
            completed.CraftRequestId is { Length: > 0 and <= 128 })
        {
            string history=$"上次确认制作完成 · {OrdinaryCraftingDefinitions.Recipe(completed.RecipeId).Name} · 实例{completed.ItemInstanceId}\n历史记录，不代表当前仍在行囊";
            displayStatus += "\n" + history;
            status += "\n" + history;
        }
        if (_craftingCountAdjustment.Length>0)
        { displayStatus=_craftingCountAdjustment+"\n"+displayStatus; status=_craftingCountAdjustment+"\n"+status; }
        // This field belongs to this admitted crafting reply; never borrow a storage view.
        string bagSpace=!busy&&fresh&&state?.BagFreeCells is >=0 and <=64
            ? $"上次确认行囊空格 {state.BagFreeCells} · 不保证后续成品可入包"
            : "行囊空格待确认";
        displayStatus+="\n"+bagSpace;status+="\n"+bagSpace;
        OrdinaryCraftingText=$"家传技艺 · {OrdinaryCraftingDefinitions.Recipe(OrdinaryCraftingRecipeId).Name}\n精力 {resources.Stamina} · 消耗{OrdinaryCraftingDefinitions.Recipe(OrdinaryCraftingRecipeId).StaminaCost}\n{status}"+"\n"+OrdinaryCraftingRecipeInfo(state,busy,fresh);
        if(!OrdinaryCraftingOpen || _craftingPanel is not {} p || !GodotObject.IsInstanceValid(p)) return;
        long epoch=OrdinaryCraftingViewEpoch;
        var snapshot=_craftingQuantitySnapshot;
        var productButton=_craftingProduct;var startButton=_craftingStart;var cancelButton=_craftingCancel;
        var family=_craftingFamily;var recipes=_craftingRecipeButtons.ToArray();
        bool Live() => _craftingRenderGeneration==render && OrdinaryCraftingViewEpoch==epoch &&
            OrdinaryCraftingOpen && ReferenceEquals(_craftingPanel,p) && ReferenceEquals(_sourcePanel,p) &&
            ReferenceEquals(_craftingQuantitySnapshot,snapshot) && GodotObject.IsInstanceValid(p) && !p.IsQueuedForDeletion();
        bool ButtonLive(Button button) => Live() && GodotObject.IsInstanceValid(button) && !button.IsQueuedForDeletion();
        if(!Live())return;
        if(productButton is not null && ButtonLive(productButton))
        {
            var product=!busy&&fresh&&!_craftingQueueActive?Business.OrdinaryCraftingProductLocation.From(state):null;
            productButton.Disabled=product is null;
            if(!ButtonLive(productButton))return;
            productButton.TooltipText=product is null?"暂无可定位的已确认成品":"查看上次成品："+OrdinaryCraftingDefinitions.Recipe(product.RecipeId).Name+" · 读取当前行囊后定位，不使用或转移";
            if(!Live())return;
        }
        var selectedRecipe=OrdinaryCraftingDefinitions.Recipe(OrdinaryCraftingRecipeId);
        p.SetText("$JingliValue",resources.CostAndAvailable);if(!Live())return;
        p.SetText("$itemname",selectedRecipe.Name);if(!Live())return;
        p.SetVisible("$Scicon",false);if(!Live())return;
        foreach(var (id,button) in recipes)
        {
            if(!Live())return;
            if(!ButtonLive(button))continue;
            button.ButtonPressed=id==OrdinaryCraftingRecipeId;if(!Live())return;
        }
        p.SetText("getexp",resources.Experience);if(!Live())return;
        p.SetText("$jingliAndJingduValue",displayStatus);if(!Live())return;
        FitCraftingButton(p,"$MakeBtn",Live);if(!Live())return;
        FitCraftingButton(p,"$MakeAllBtn",Live);if(!Live())return;
        FitCraftingRow(p,"$JingliValue","jingli");if(!Live())return;
        FitCraftingRow(p,"$JingqianValue","jingqian");if(!Live())return;
        if(!_lifeSkillList && family is not null && GodotObject.IsInstanceValid(family))
        {TextIn(family,"$skillLevel",resources.KnownLevel);if(!Live())return;}
        if(startButton is not null && ButtonLive(startButton))
        {
            startButton.Disabled=_craftingQueueActive||busy||!fresh||state?.CanStart!=true||(_craftingCount>1&&!Business.OrdinaryCraftingQueue.Known(state));
            if(!ButtonLive(startButton))return;
            startButton.TooltipText=OrdinaryCraftingText+"\nNEW 数量"+_craftingCount+"：逐件确认后继续，并非一次批量事务。关闭、失焦、移动或结果待确认会停止后续；当前件仍由服务器确认。3秒为新增临时规则。";
            if(!Live())return;
        }
        if(cancelButton is not null && ButtonLive(cancelButton))
        {
            cancelButton.Disabled=!_craftingQueueActive&&(busy||!fresh||state?.Pending is null);
            if(!ButtonLive(cancelButton))return;
            cancelButton.TooltipText=_craftingQueueActive?"只停止尚未提交的后续件；当前件仍由服务器完成或确认。停止后可另行取消已确认的当前制造。":"取消服务器当前制造；退款以已保存回执为准。";
            if(!Live())return;
        }
        if(p.Object("$MakeAllBtn") is {} cancel)
        {TextIn(cancel,"lab",_craftingQueueActive?"停止后续":"取消制造");if(!Live())return;}
        UpdateCraftingCount(p,countLocked||_craftingSelectionLimit==0,Live);if(!Live())return;
        foreach(string action in new[]{"$MakeBtn","$MakeAllBtn"})
            if(p.Object(action) is {} owner && p.Component<Button>(action) is {} button)
            {owner.Modulate=button.Disabled?new Color(.48f,.48f,.48f,1):Colors.White;if(!Live())return;}
        if(p.Object("$JingliAndjingduSlider") is {} slider)
        {slider.TooltipText=OrdinaryCraftingText;if(!Live())return;}
        p.SetFill("$JingliAndjingduSlider/shulian",resources.Fill);
    }
    // NEW read-only detail: the existing exact policy/recipe gate supplies identity.
    // Fresh is the controller's saved/current view; never show old values while a request is pending.
    private static string OrdinaryCraftingRecipeInfo(OrdinaryCraftingState? state,bool busy,bool fresh)
    {
        if(busy||!fresh||!Business.OrdinaryCraftingQueue.Known(state))
            return "配方详情待确认；不显示旧配方数值。";
        var recipe=state!.Recipe;
        return $"已确认配方：{recipe.Name} · {recipe.FamilyName}\n"+
            $"已学等级 {recipe.KnownLevel} / 配方要求 {recipe.RequiredLevel}\n"+
            $"每件消耗精力 {recipe.StaminaCost} · 经验增加 {recipe.ExperienceGain}\n"+
            $"当前耗时 {recipe.DurationMs} 毫秒（NEW规则）\n"+
            $"原表 MakeTime {recipe.SourceMakeTime}：单位未知，不换算为秒\n"+
            $"产物重量 {recipe.OutputWeight} · 原表最大叠加 {recipe.OutputMaximumStack}\n"+
            "当前NEW规则逐件入包，不合并堆叠；原表上限不代表当前堆叠能力。\n"+
            "材料明细未随当前合同提供；说明不改变制造资格，以服务器确认为准。";
    }
    private bool CurrentCraftingPanel(SourcePrefabView panel) => OrdinaryCraftingQueueView && ReferenceEquals(_craftingPanel,panel) &&
        GodotObject.IsInstanceValid(panel) && !panel.IsQueuedForDeletion();
    private void BindOrdinaryCraftingQueueControls(SourcePrefabView p)
    {
        RetireCraftingCountKeys();
        _craftingAdd=_craftingSubtract=null;
        _craftingStart=p.Bind("$MakeBtn",()=>{if(CurrentCraftingPanel(p))OrdinaryCraftingStartRequested?.Invoke();},"OrdinaryCraftingStart");
        _craftingCancel=p.Bind("$MakeAllBtn",()=>{if(CurrentCraftingPanel(p))OrdinaryCraftingCancelRequested?.Invoke();},"OrdinaryCraftingCancel");
        if(_craftingStart is not null)_craftingStart.FocusMode=FocusModeEnum.All;
        if(_craftingCancel is not null)_craftingCancel.FocusMode=FocusModeEnum.All;
        p.SetVisible("$InputCountObj?",true);
        if (p.Object("$InputCountObj?") is not {} count) return;
        // Retain original +/- geometry. No arbitrary numeric editing is enabled.
        foreach(var input in count.FindChildren("*","LineEdit",true,false).OfType<LineEdit>())
        {input.Editable=false;input.FocusMode=Control.FocusModeEnum.None;input.MouseFilter=Control.MouseFilterEnum.Ignore;}
        if(SourcePrefabView.ChildNamed(count,"$addBtn") is {} add && FirstButton(add) is {} plus)
        { _craftingAdd=plus;plus.FocusMode=FocusModeEnum.All;plus.Name="OrdinaryCraftingCountAdd";plus.Pressed+=()=>{if(CurrentCraftingPanel(p)&&!plus.Disabled){_craftingCountAdjustment="";_craftingCount=Math.Min(_craftingSelectionLimit,_craftingCount+1);UpdateCraftingCount(p,false);}}; }
        if(SourcePrefabView.ChildNamed(count,"$subBtn") is {} sub && FirstButton(sub) is {} minus)
        { _craftingSubtract=minus;minus.FocusMode=FocusModeEnum.All;minus.Name="OrdinaryCraftingCountSubtract";minus.Pressed+=()=>{if(CurrentCraftingPanel(p)&&!minus.Disabled){_craftingCountAdjustment="";_craftingCount=Math.Max(1,_craftingCount-1);UpdateCraftingCount(p,false);}}; }
        if(_craftingAdd is {} addKeys) BindCraftingCountKeys(p,addKeys);
        if(_craftingSubtract is {} subtractKeys) BindCraftingCountKeys(p,subtractKeys);
        count.TooltipText="数量加减按钮获得焦点时：Home选1件，End选当前确认上限；不自动制造。NEW 顺序制造：最多10件，并按已确认精力限制本次数量，默认1。该上限不保证行囊空间或最终完成。每件收到已保存完成回执后才提交下一件；关闭、失焦、移动或结果待确认会停止后续。并非一次批量事务。";
        if(_craftingAdd is not null)_craftingAdd.TooltipText=count.TooltipText;
        if(_craftingSubtract is not null)_craftingSubtract.TooltipText=count.TooltipText;
        UpdateCraftingCount(p,true);
    }
    private void RetireCraftingCountKeys()
    {
        _craftingCountBindingEpoch++;
        var retired=_craftingCountKeyBindings.ToArray();
        _craftingCountKeyBindings.Clear();
        foreach(var binding in retired)
            if(GodotObject.IsInstanceValid(binding.Button)) binding.Button.GuiInput-=binding.Handler;
    }
    private void BindCraftingCountKeys(SourcePrefabView panel,Button button)
    {
        long bindingEpoch=_craftingCountBindingEpoch;
        Control.GuiInputEventHandler handler = input =>
        {
            if(input is not InputEventKey { Pressed:true, Echo:false } key ||
                key.CtrlPressed || key.AltPressed || key.ShiftPressed || key.MetaPressed ||
                (key.Keycode!=Key.Home && key.Keycode!=Key.End)) return;
            var snapshot=_craftingQuantitySnapshot;
            long epoch=OrdinaryCraftingViewEpoch;
            int limit=_craftingSelectionLimit;
            bool Live() => snapshot is { CharacterId:>0, Generation:>0 } &&
                ReferenceEquals(_craftingQuantitySnapshot,snapshot) && OrdinaryCraftingViewEpoch==epoch &&
                _craftingCountBindingEpoch==bindingEpoch &&
                CurrentCraftingPanel(panel) && ReferenceEquals(_sourcePanel,panel) &&
                panel.IsInsideTree() && panel.IsVisibleInTree() &&
                GodotObject.IsInstanceValid(button) && !button.IsQueuedForDeletion() &&
                (ReferenceEquals(_craftingAdd,button)||ReferenceEquals(_craftingSubtract,button)) &&
                !_craftingQueueActive && limit is >=1 and <=10 && _craftingSelectionLimit==limit;
            if(!Live() || button.Disabled || !button.HasFocus() || !button.IsVisibleInTree()) return;
            _craftingCountAdjustment="";
            _craftingCount=key.Keycode==Key.Home?1:limit;
            // Setters may synchronously close/replace the panel or publish a newer owner snapshot.
            UpdateCraftingCount(panel,false,Live);
            if(Live()) button.AcceptEvent();
        };
        _craftingCountKeyBindings.Add((button,handler));
        button.GuiInput+=handler;
    }
    private void UpdateCraftingCount(SourcePrefabView p,bool locked,Func<bool>? stillCurrent=null)
    {
        var budgetSnapshot=_craftingQuantitySnapshot;int budgetCount=_craftingCount;
        long budgetRender=_craftingRenderGeneration,budgetEpoch=OrdinaryCraftingViewEpoch;
        bool BudgetCurrent()=>stillCurrent?.Invoke()!=false&&CurrentCraftingPanel(p)&&ReferenceEquals(_sourcePanel,p)&&
            budgetRender==_craftingRenderGeneration&&budgetEpoch==OrdinaryCraftingViewEpoch&&
            ReferenceEquals(budgetSnapshot,_craftingQuantitySnapshot)&&budgetCount==_craftingCount;
        if(p.Object("$InputCountObj?") is {} count)
        {
            TextIn(count,"$countLbl",_craftingCount.ToString());
            if(stillCurrent?.Invoke()==false)return;
            foreach(var input in count.FindChildren("*","LineEdit",true,false).OfType<LineEdit>())
            { input.Text=_craftingCount.ToString();if(stillCurrent?.Invoke()==false)return; }
        }
        if(p.Object("$MakeBtn") is {} start)TextIn(start,"lab",_craftingCount==1?"制造1件":$"制造{_craftingCount}件 NEW");
        if(stillCurrent?.Invoke()==false)return;
        if(_craftingAdd is not null)_craftingAdd.Disabled=locked||_craftingCount>=_craftingSelectionLimit;
        if(stillCurrent?.Invoke()==false)return;
        if(_craftingSubtract is not null)_craftingSubtract.Disabled=locked||_craftingCount<=1;
        if(!BudgetCurrent())return;
        bool budgetKnown=!locked&&!_craftingQueueActive&&budgetCount is >=1 and <=10&&budgetCount<=_craftingSelectionLimit&&
            budgetSnapshot is not null&&budgetSnapshot.Recipe.StaminaCost>0&&
            Business.OrdinaryCraftingQueue.Known(budgetSnapshot)&&budgetSnapshot!.Recipe.Id==OrdinaryCraftingRecipeId;
        string budgetNotice="本地所选数量的精力合计待确认；不是正在执行队列的剩余量，不沿用旧快照。";
        if(budgetKnown)
        {
            long total=(long)budgetSnapshot!.Recipe.StaminaCost*budgetCount;
            p.SetText("$JingliValue",$"合计{total} / {budgetSnapshot.AvailableStamina}");
            if(!BudgetCurrent())return;
            budgetNotice=$"NEW 本地选择{budgetCount}件 · 合计精力{total} / 上次确认可用{budgetSnapshot.AvailableStamina}。每件消耗{budgetSnapshot.Recipe.StaminaCost}；逐件确认，不预扣合计，不保证全部完成。";
        }
        else
        {
            p.SetText("$JingliValue","合计待确认");
            if(!BudgetCurrent())return;
        }
        FitCraftingRow(p,"$JingliValue","jingli");
        if(!BudgetCurrent())return;
        if(p.Object("$JingliValue") is {} budgetLabel)budgetLabel.TooltipText=budgetNotice;
        // No state writes after the final synchronous UI setter.
    }
    public void ObserveOrdinaryCraftingQueue(bool active,int completed,int requested,string status,int recipeId=1)
    { _craftingQueueActive=active;_craftingQueueCompleted=completed;_craftingQueueRequested=requested;_craftingQueueStatus=status;_craftingQueueRecipeId=recipeId; }
    private static void FitCraftingRow(SourcePrefabView p,string value,string caption)
    {
        if(p.Component<Label>(value) is not {} label || p.Component<Label>(caption) is not {} heading)return;
        var owner=(Control)label.GetParent();var space=((Control)owner.GetParent()).GetGlobalTransform().AffineInverse();
        var desired=new Vector2(label.GetGlobalRect().GetCenter().X,heading.GetGlobalRect().GetCenter().Y);
        owner.Position += space*desired - space*label.GetGlobalRect().GetCenter();
    }
    private static void FitCraftingButton(SourcePrefabView p,string name,Func<bool>? stillCurrent=null)
    {
        if(p.Object(name) is not {} root || p.Component<Button>(name) is not {} button || SourcePrefabView.ChildComponent<Label>(root,"lab") is not {} label)return;
        label.AutowrapMode=TextServer.AutowrapMode.Off;if(stillCurrent?.Invoke()==false)return;
        label.Size=button.Size;if(stillCurrent?.Invoke()==false)return;
        label.HorizontalAlignment=HorizontalAlignment.Center;if(stillCurrent?.Invoke()==false)return;
        label.VerticalAlignment=VerticalAlignment.Center;if(stillCurrent?.Invoke()==false)return;
        var owner=(Control)label.GetParent();var space=((Control)owner.GetParent()).GetGlobalTransform().AffineInverse();
        owner.Position += space * button.GetGlobalRect().GetCenter() - space * label.GetGlobalRect().GetCenter();
    }
    public void ResetOrdinaryCrafting()
    {
        long retired=++_craftingRenderGeneration;
        RetireCraftingCountKeys();
        if (WantedEnvelopeProbeOnly && _section == "ordinary-crafting") _section = "";
        else if(OrdinaryCraftingOpen)CloseModal();
        if(_craftingRenderGeneration!=retired)return;
        ResetLifeSkillJournal();
        if(_craftingRenderGeneration!=retired)return;
        _craftingProduct=null;_craftingPanel=null;_craftingStart=_craftingCancel=_craftingAdd=_craftingSubtract=null;
        _craftingCountBindingEpoch++;_craftingQuantitySnapshot=null;_craftingCount=1;_craftingSelectionLimit=0;_craftingCountAdjustment="";OrdinaryCraftingRecipeId=1;_craftingRecipeButtons.Clear();_craftingQueueActive=false;_craftingQueueCompleted=_craftingQueueRequested=0;_craftingQueueStatus="";OrdinaryCraftingViewEpoch++;_craftingFamily=_craftingRecipe=null;OrdinaryCraftingText="";
    }
}
