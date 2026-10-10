using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _sourcePanel,_sourceItemTip;
    private string _sourcePanelSignature="";
    private int _sourceInventoryPage;
    private static IEnumerable<Control> Tree(Control root)=>new[]{root}.Concat(SourcePrefabView.Descendants(root));
    private static void TextIn(Control root,string name,string value){if(SourcePrefabView.ChildComponent<Label>(root,name)is {} label)SourcePrefabView.SetSourceText(label,value);}
    private static void VisibleIn(Control root,string name,bool visible){foreach(var c in Tree(root).Where(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString()==name))c.Visible=visible;}
    private static void SpriteIn(Control root,string name,Texture2D? texture){if(SourcePrefabView.ChildComponent<SourcePrefabImage>(root,name)is {} image){image.Texture=texture;image.QueueRedraw();}}
    private static Button? FirstButton(Control root){var button=root.GetChildren().OfType<Button>().FirstOrDefault()??Tree(root).OfType<Button>().FirstOrDefault();if(button!=null)button.MouseFilter=MouseFilterEnum.Stop;return button;}
    private static Label? FirstLabel(Control root)=>Tree(root).OfType<Label>().FirstOrDefault();
    private SourcePrefabView OpenRetainedPanel(string form,string section,bool exclusiveTextureLifetime=false)
    {
        CloseModal();_section=section;_modal.Visible=true;_sourcePanel=SourcePrefabView.Create(_modal,form,exclusiveTextureLifetime);_sourcePanel.ShowRoot();_sourcePanel.MouseFilter=MouseFilterEnum.Stop;_sourcePanelSignature=ViewSignature();
        var panel=_sourcePanel;
        foreach(var (name,button)in panel.Buttons())if(name is "$closeBtn" or "$CloseBtn" or "$backBtn")
        {button.MouseFilter=MouseFilterEnum.Stop;button.Pressed+=()=>{if(ReferenceEquals(_sourcePanel,panel)&&GodotObject.IsInstanceValid(panel)&&GodotObject.IsInstanceValid(button)&&!button.HasMeta("combat_test_choice_close"))CloseModal();};}
        return _sourcePanel;
    }
    private void OpenSourceInventory()
    {
        var panel=OpenRetainedPanel("LegacyRoleBagForm","source-inventory");if(_self==null)return;
        panel.SetText("$dollarTxt",UnityRuntimeEnabled?"—":_self.Gold.ToString());foreach(string name in new[]{"$glodTxt","$silverTxt","$copperTxt","$bindGoldTxt"})panel.SetText(name,"—");panel.SetText("$NeedExpLabel",UnityRuntimeEnabled?"待恢复":_self.NextLevelExperience.ToString());panel.SetText("$PresentExpLabel",UnityRuntimeEnabled?_self.NativeExperience.ToString():_self.Experience.ToString());
        foreach(string name in new[]{"$MaIntensify","$ma","$hideFashion?","$ManuallevelupBtn"})panel.SetVisible(name,false);
        foreach(var grid in panel.Objects("$bagGrid?"))
        {
            var template=panel.GridTemplate(grid);if(template==null)continue;template.Visible=false;var cell=panel.GridCell(grid);bool secondary=grid.GetParent()?.GetParent()==panel.Object("$SubBagForm?");int offset=secondary?30+_sourceInventoryPage*30:0;int count=secondary?Math.Clamp(_self.InventoryCapacity-offset,0,30):Math.Min(_self.InventoryCapacity,30);
            for(int i=0;i<count;i++)
            {
                int index=offset+i;var slot=panel.CloneSubtree(template,grid);slot.Position=new Vector2(i%5*cell.X,i/5*cell.Y);var item=index<_self.Inventory.Count?_self.Inventory[index]:null;
                foreach(string name in new[]{"$lock","$don","$careerLimitObj","$attLimitObj","$bindObj","$flag","select"})VisibleIn(slot,name,false);VisibleIn(slot,"$itemObj",item!=null);var button=FirstButton(slot);if(button==null)continue;
                if(item==null){button.Disabled=true;continue;}button.Name="InventoryItem_"+item.InstanceId;button.TooltipText=item.Name+"\n"+ItemStats(item);SpriteIn(slot,"$icon",SourceIcons.Get(ItemIcon(item)));TextIn(slot,"$num",item.Quantity.ToString());button.Pressed+=()=>OpenSourceItem(item);
            }
        }
        panel.SetText("$pageLbl",(_sourceInventoryPage+1).ToString());panel.Bind("$pageNext",()=>{if(60+_sourceInventoryPage*30<_self.InventoryCapacity){_sourceInventoryPage++;OpenSourceInventory();}});panel.Bind("$pagePervious",()=>{if(_sourceInventoryPage>0){_sourceInventoryPage--;OpenSourceInventory();}});
        if(panel.Object("$EquipGrid?")is {} equipment)
            foreach(var slot in equipment.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_name")))
            {
                string kind=slot.GetMeta("unity_name").AsString()switch{"wuqi"=>"weapon","kuijia"=>"armor","jiezi"=>"accessory",_=>""};var item=_self.Inventory.FirstOrDefault(i=>i.Equipped&&i.Kind==kind);VisibleIn(slot,"$icon",item!=null);VisibleIn(slot,"$bgCover",false);
                if(item!=null){SpriteIn(slot,"$icon",SourceIcons.Get(ItemIcon(item)));if(FirstButton(slot)is {} button){button.TooltipText=item.Name;button.Pressed+=()=>OpenSourceItem(item);}}
            }
        panel.Bind("$tradeBtn",()=>{_socialTab="trade";OpenSocial();},"OpenTrade");panel.Bind("$glodBtn",OpenShop,"OpenShop");
    }
    private void OpenSourceItem(InventoryItem item)
    {
        if(_sourceItemTip!=null&&GodotObject.IsInstanceValid(_sourceItemTip))_sourceItemTip.QueueFree();var tip=SourcePrefabView.Create(_modal,"LegacyItemTips");_sourceItemTip=tip;tip.ShowRoot();tip.SetLegacyLayerOffset(1500);tip.MouseFilter=MouseFilterEnum.Stop;
        tip.GuiInput+=e=>{if(e is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true}){tip.QueueFree();_sourceItemTip=null;}};
        tip.SetText("$itemName",item.Name);tip.SetText("$itemClass",KindName(item.Kind));tip.SetText("$itemDurable","—");tip.SetText("$itemCount_Bag",item.Quantity.ToString());tip.SetText("$itemCount_Bank","—");tip.SetText("$itemStack",item.Quantity.ToString());tip.SetText("$itemDes",ItemStats(item));tip.SetText("$itemFlagInfo",item.Equipped?"已装备":"独立服务器物品");tip.SetText("$gold",item.SellPrice.ToString());tip.SetText("$sliver","—");tip.SetText("$coin","—");SpriteIn(tip,"$itemIcon",SourceIcons.Get(ItemIcon(item)));tip.SetVisible("$miJiAttr",false);tip.SetVisible("$LinshiEquipInfo",false);
        var grid=tip.Object("$btnGrid?");if(grid==null)return;var template=tip.GridTemplate(grid)??grid.GetChildren().OfType<Control>().FirstOrDefault(c=>c.HasMeta("unity_name"));if(template==null)return;template.Visible=false;
        if(IsEquipment(item)||item.HealHp>0)
        {
            var action=tip.CloneSubtree(template,grid);TextIn(action,"$name",IsEquipment(item)?item.Equipped?"卸下":"装备":"使用");if(FirstButton(action)is {} button){button.Name=(IsEquipment(item)?"EquipItem_":"UseItem_")+item.InstanceId;button.Disabled=_self?.Dead==true||IsEquipment(item)&&!item.Equipped&&_self?.Level<item.RequiredLevel;button.Pressed+=()=>{if(IsEquipment(item))Request?.Invoke(Op.Equip,new EquipRequest{InstanceId=item.InstanceId,Equip=!item.Equipped});else Request?.Invoke(Op.UseItem,new UseItemRequest{InstanceId=item.InstanceId});tip.QueueFree();_sourceItemTip=null;};}
        }
    }
    private void RefreshSourcePanel(){if(_sourcePanel==null||_self==null||!_modal.Visible)return;string signature=ViewSignature();if(signature==_sourcePanelSignature)return;_sourcePanelSignature=signature;if(_section=="source-inventory")OpenSourceInventory();else if(_section=="source-npc"&&_sourceNpcDialogue is {} dialogue)ShowSourceNpcMenu(dialogue);else if(_section=="source-quests")BuildSourceQuests(true,false);}
}
