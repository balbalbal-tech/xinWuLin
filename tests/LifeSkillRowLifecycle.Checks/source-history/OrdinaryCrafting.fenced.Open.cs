using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public void OpenOrdinaryCrafting()
    {
        if (Page != "adventure") return;
        OrdinaryCraftingViewEpoch++; _craftingCount=1; _lifeSkillList=false;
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
        }, "OrdinaryCraftingLifeTab") is {} life) {life.Disabled=false;life.ButtonPressed=true;}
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
        foreach(string name in new[]{"$consumeGrid?","$DayGetValue","DayGet","youpinglv","$youpinValue","$expNumlabel"}) p.SetVisible(name,false);
        p.SetVisible("$ScTripbtn",true);if(p.Component<Button>("$ScTripbtn") is {} preview)preview.Disabled=true;
        p.SetVisible("$Scicon",true);SpriteIn(p,"$Scicon",SourceIcons.Get("UI_Item:food_001a0"));
        p.SetText("$itemname","窝头");p.SetText("$expNumlabel","—");p.SetText("$JingliValue","2");p.SetText("$JingqianValue","0");
        p.SetText("Needlable","无材料");p.SetText("$jingliAndJingduValue","正在同步…");
        BindOrdinaryCraftingQueueControls(p);
        // NEW: stop only remaining local intent; outside a queue retain server Cancel.
        if(p.Object("$MakeAllBtn") is {} cancel) TextIn(cancel,"lab","取消制造");
        if(p.Object("$MakeBtn") is {} start) start.TooltipText="消耗2精力 · 3秒（新增临时规则） · 服务端确认后入包";
    }
}
