using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action? OrdinaryCraftingOpenRequested, OrdinaryCraftingStartRequested, OrdinaryCraftingCancelRequested;
    private SourcePrefabView? _craftingPanel;
    private Button? _craftingStart, _craftingCancel;
    private Control? _craftingFamily, _craftingRecipe;
    public bool OrdinaryCraftingOpen => _section == "ordinary-crafting" && (WantedEnvelopeProbeOnly || _modal?.Visible == true);
    public string OrdinaryCraftingText { get; private set; } = "";
    private void BindOrdinaryCraftingHud()
    {
        if (_adventureHud?.Bind("$skillFormBtn",()=>OrdinarySkillsOpenRequested?.Invoke(),"OrdinarySkillsOpen") is {} b)
        { b.Disabled=false; b.TooltipText="技能 · 基本 / 生活 · F5"; }
    }
    public void OpenOrdinaryCrafting()
    {
        if (Page != "adventure") return;
        if (WantedEnvelopeProbeOnly) { _section="ordinary-crafting"; return; }
        var p = OpenRetainedPanel("LegacySkillForm","ordinary-crafting"); _craftingPanel=p; p.SetLegacyLayerOffset(1500);
        // Source prefab geometry, atlas images and text components are retained.
        // Only the bounded life branch is bound; other tabs are not fabricated.
        foreach(var (_,b) in p.Buttons()) b.Disabled=true;
        foreach(string page in new[]{"$jiBenPage?","$jinJiePage?","$miJiPage?","$fuMiJiPage?"}) p.SetVisible(page,false);
        p.SetVisible("$shengHuoPage?",true); p.SetVisible("$ShengHuoFuskillPage?",true); p.SetVisible("$SkiiShengcanPage?",true); p.SetVisible("$SkiiCaijiPage?",false);
        p.SetVisible("$caijiDashi?",false); p.SetVisible("$shengchanDashi?",false);
        foreach (var close in p.Objects("$closeBtn")) if (FirstButton(close) is {} b) { b.Disabled=false; }
        if (p.Bind("$shengHuoBtn",OpenLifeSkillJournal,"OrdinaryCraftingLifeTab") is {} life) {life.Disabled=false;life.ButtonPressed=true;}
        BindLifeSkillJournal(p);
        if(p.Bind("$jiBenBtn",()=>OrdinarySkillsOpenRequested?.Invoke(),"OrdinaryCombatBasicTab") is {} basic)basic.Disabled=false;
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
            { recipe.Visible=true;_craftingRecipe=recipe;TextIn(recipe,"$name","窝头");if(FirstButton(recipe) is {} b){b.Disabled=false;b.Name="OrdinaryCraftingRecipe1";} }
        }
        foreach(string name in new[]{"$consumeGrid?","$InputCountObj?","$DayGetValue","DayGet","youpinglv","$youpinValue","$expNumlabel"}) p.SetVisible(name,false);
        p.SetVisible("$ScTripbtn",true);if(p.Component<Button>("$ScTripbtn") is {} preview)preview.Disabled=true;
        p.SetVisible("$Scicon",true);SpriteIn(p,"$Scicon",SourceIcons.Get("UI_Item:food_001a0"));
        p.SetText("$itemname","窝头");p.SetText("$expNumlabel","—");p.SetText("$JingliValue","2");p.SetText("$JingqianValue","0");
        p.SetText("Needlable","无材料");p.SetText("$jingliAndJingduValue","正在同步…");
        _craftingStart=p.Bind("$MakeBtn",()=>OrdinaryCraftingStartRequested?.Invoke(),"OrdinaryCraftingStart");
        // NEW: one-item-only policy repurposes the source batch button as Cancel.
        _craftingCancel=p.Bind("$MakeAllBtn",()=>OrdinaryCraftingCancelRequested?.Invoke(),"OrdinaryCraftingCancel");
        if(p.Object("$MakeAllBtn") is {} cancel) TextIn(cancel,"lab","取消制造");
        if(p.Object("$MakeBtn") is {} start) start.TooltipText="消耗2精力 · 3秒（新增临时规则） · 服务端确认后入包";
    }
    public void ShowOrdinaryCrafting(OrdinaryCraftingState? state,bool busy,bool fresh,string notice)
    {
        string status=busy?"等待服务器确认…":!fresh?notice.Length>0?notice:"正在同步…":state?.Pending is {} pending?
            $"制造中 · {Math.Max(0,(pending.DueUnixMs-DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())/1000d):0.0}秒":notice.Length>0?notice:state?.CanStart==true?state.Adopted?"3秒制造（新增规则）":"初始开放 · 3秒（新增）":state?.Recipe.KnownLevel==0?"尚未学习":"条件不足";
        OrdinaryCraftingText=$"家传技艺 · 窝头\n精力 {state?.AvailableStamina.ToString()??"—"}/{state?.MaximumStamina.ToString()??"—"} · 消耗2\n{status}";
        if(!OrdinaryCraftingOpen || _craftingPanel is not {} p || !GodotObject.IsInstanceValid(p)) return;
        p.SetText("$JingliValue",state is null?"2 / —":$"2 / {state.AvailableStamina}");
        p.SetText("getexp","经验 +"+(state?.Recipe.ExperienceGain.ToString()??"—"));
        p.SetText("$jingliAndJingduValue",status);
        FitCraftingButton(p,"$MakeBtn"); FitCraftingButton(p,"$MakeAllBtn");
        FitCraftingRow(p,"$JingliValue","jingli");FitCraftingRow(p,"$JingqianValue","jingqian");
        if(!_lifeSkillList && _craftingFamily is {} family && GodotObject.IsInstanceValid(family))TextIn(family,"$skillLevel",state is null?"—":$"{state.Recipe.KnownLevel}级");
        if(_craftingStart is not null) {_craftingStart.Disabled=busy||!fresh||state?.CanStart!=true;_craftingStart.TooltipText=OrdinaryCraftingText+"\n3秒为新增临时规则；服务端完成后入包。";}
        if(_craftingCancel is not null) _craftingCancel.Disabled=busy||!fresh||state?.Pending is null;
        foreach(string action in new[]{"$MakeBtn","$MakeAllBtn"})
            if(p.Object(action) is {} owner && p.Component<Button>(action) is {} button) owner.Modulate=button.Disabled?new Color(.48f,.48f,.48f,1):Colors.White;
        if(p.Object("$JingliAndjingduSlider") is {} slider) slider.TooltipText=OrdinaryCraftingText;
        p.SetFill("$JingliAndjingduSlider/shulian",state is null||state.MaximumStamina<=0?0:state.AvailableStamina/(double)state.MaximumStamina);
    }
    private static void FitCraftingRow(SourcePrefabView p,string value,string caption)
    {
        if(p.Component<Label>(value) is not {} label || p.Component<Label>(caption) is not {} heading)return;
        var owner=(Control)label.GetParent();var space=((Control)owner.GetParent()).GetGlobalTransform().AffineInverse();
        var desired=new Vector2(label.GetGlobalRect().GetCenter().X,heading.GetGlobalRect().GetCenter().Y);
        owner.Position += space*desired - space*label.GetGlobalRect().GetCenter();
    }
    private static void FitCraftingButton(SourcePrefabView p,string name)
    {
        if(p.Object(name) is not {} root || p.Component<Button>(name) is not {} button || SourcePrefabView.ChildComponent<Label>(root,"lab") is not {} label)return;
        label.AutowrapMode=TextServer.AutowrapMode.Off;label.Size=button.Size;
        label.HorizontalAlignment=HorizontalAlignment.Center;label.VerticalAlignment=VerticalAlignment.Center;
        var owner=(Control)label.GetParent();var space=((Control)owner.GetParent()).GetGlobalTransform().AffineInverse();
        owner.Position += space * button.GetGlobalRect().GetCenter() - space * label.GetGlobalRect().GetCenter();
    }
    public void ResetOrdinaryCrafting()
    {
        if (WantedEnvelopeProbeOnly && _section == "ordinary-crafting") _section = "";
        else if(OrdinaryCraftingOpen)CloseModal();
        ResetLifeSkillJournal();
        _craftingPanel=null;_craftingStart=_craftingCancel=null;_craftingFamily=_craftingRecipe=null;OrdinaryCraftingText="";
    }
}
