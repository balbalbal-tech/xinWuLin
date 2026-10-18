using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileTestSupplyPanel;
    internal bool MobileTestSupplyOpen=>_section=="mobile-test-supply"&&ModalOpen&&
        _mobileTestSupplyPanel is {} p&&GodotObject.IsInstanceValid(p)&&ReferenceEquals(p,_sourcePanel);
    internal void CloseMobileTestSupply()
    {if(MobileTestSupplyOpen)CloseModal();_mobileTestSupplyPanel=null;}
    internal void ShowMobileTestSupply(MobileTestSupplySnapshot snapshot,Action close)
    {
        if(Page!="adventure"||ModalOpen&&!MobileTestSupplyOpen)return;
        var panel=OpenRetainedPanel("LegacyNpcMainWindow","mobile-test-supply",exclusiveTextureLifetime:true);
        _mobileTestSupplyPanel=panel;panel.Bind("$bgBtn",()=>{});
        var grid=panel.Object("$selectGrid?")??throw new InvalidDataException("test_supply_source_grid");
        var template=panel.GridTemplate(grid)??throw new InvalidDataException("test_supply_source_template");template.Visible=false;
        string text="野叟\nNEW领取当前测试补给\n范围：当前已协商HP/MP药各一次99个、铁枪/竹木弓/水火棍/判官笔/柳叶双刀/飞鱼手/柳叶刀/黑铁爪/新手匕首各一件。药品需真实2级且已学罗汉拳。旧6件创建时已给；不升级、不学技能、不换装、不传送。\n"+
            snapshot.Step+(snapshot.Error.Length>0?"\n停止原因："+snapshot.Error:"")+"\n服务器已确认：\n"+
            (snapshot.Confirmed.Count==0?"尚无确认":string.Join("\n",snapshot.Confirmed.Select(s=>"· "+s)))+
            "\n可随时停止。已保存项目保留；已发出的单项仍由服务器裁决，不会后台重试。";
        var rich=panel.SetRichText("$connectLbl",GsText(text),"野叟");
        float row=panel.GridCell(grid).Y;Rect2? original=panel.PanelClip(grid);Rect2 bounds=original??default;
        if(rich is not null&&original is Rect2 clip)
        {
            var owner=(Control)rich.GetParent();var labelRect=SourcePrefabView.BoundsIn(rich,(Control)grid.GetParent());
            float bottom=grid.Position.Y+clip.End.Y;float shown=Math.Min(rich.Size.Y,Math.Max(30,bottom-labelRect.Position.Y-17-row));
            var content=new Control{Name="MobileTestSupplyText",Position=rich.Position,MouseFilter=MouseFilterEnum.Ignore};
            owner.AddChild(content);rich.Reparent(content,false);rich.Position=Vector2.Zero;
            var scroll=panel.MakeScroll(owner,new(content.Position,new(rich.Size.X,shown)),content,"MobileTestSupplyTextScroll");scroll.ZIndex=rich.ZIndex;scroll.ZAsRelative=false;
            float top=labelRect.Position.Y+shown+17-grid.Position.Y;bounds=new(clip.Position.X,top,clip.Size.X,Math.Max(0,clip.End.Y-top));
        }
        var item=panel.CloneSubtree(template,grid);item.Position=template.Position+new Vector2(0,bounds.Position.Y-(original?.Position.Y??0));
        TextIn(item,"$nameLbl",snapshot.Status==MobileTestPreparationStatus.Running?"停止并关闭":"关闭");
        var button=FirstButton(item)??throw new InvalidDataException("test_supply_source_button");button.Name="MobileTestSupplyCancel";
        button.Pressed+=()=>{if(MobileTestSupplyOpen&&ReferenceEquals(panel,_mobileTestSupplyPanel))close();};
        if(original is not null)
        {
            var options=new Control{Name="MobileTestSupplyOptions",MouseFilter=MouseFilterEnum.Ignore};grid.AddChild(options);
            var position=item.Position;item.Reparent(options,false);item.Position=position;panel.MakeScroll(grid,bounds,options,"MobileTestSupplyOptionsScroll");
        }
        grid.GetParent().MoveChild(grid,-1);
    }
}
