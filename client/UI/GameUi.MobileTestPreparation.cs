using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileTestPreparationPanel;
    internal bool MobileTestPreparationOpen=>_section=="mobile-test-preparation"&&ModalOpen&&
        _mobileTestPreparationPanel is {} p&&GodotObject.IsInstanceValid(p)&&ReferenceEquals(p,_sourcePanel);
    internal void CloseMobileTestPreparation()
    {if(MobileTestPreparationOpen)CloseModal();_mobileTestPreparationPanel=null;}
    internal void ShowMobileTestPreparation(MobileTestPreparationSnapshot snapshot,Action close)
    {
        if(Page!="adventure"||ModalOpen&&!MobileTestPreparationOpen)return;
        var panel=OpenRetainedPanel("LegacyNpcMainWindow","mobile-test-preparation",exclusiveTextureLifetime:true);
        _mobileTestPreparationPanel=panel;panel.Bind("$bgBtn",()=>{});
        var grid=panel.Object("$selectGrid?")??throw new InvalidDataException("test_preparation_source_grid");
        var template=panel.GridTemplate(grid)??throw new InvalidDataException("test_preparation_source_template");template.Visible=false;
        string text="野叟\nNEW一键准备当前已开放测试\n范围：原任务261、真实2级、当前已开放技能1级。不是60级或全门派教学。\n"+
            snapshot.Step+(snapshot.Error.Length>0?"\n停止原因："+snapshot.Error:"")+"\n服务器已确认：\n"+
            (snapshot.Confirmed.Count==0?"尚无确认":string.Join("\n",snapshot.Confirmed.Select(s=>"· "+s)))+
            "\n可随时停止。已保存项目保留；已发出的单项仍由服务器裁决，不会后台重试。";
        var rich=panel.SetRichText("$connectLbl",GsText(text),"野叟");
        float row=panel.GridCell(grid).Y;Rect2? original=panel.PanelClip(grid);Rect2 bounds=original??default;
        if(rich is not null&&original is Rect2 clip)
        {
            var owner=(Control)rich.GetParent();var labelRect=SourcePrefabView.BoundsIn(rich,(Control)grid.GetParent());
            float bottom=grid.Position.Y+clip.End.Y;float shown=Math.Min(rich.Size.Y,Math.Max(30,bottom-labelRect.Position.Y-17-row));
            var content=new Control{Name="MobileTestPreparationText",Position=rich.Position,MouseFilter=MouseFilterEnum.Ignore};
            owner.AddChild(content);rich.Reparent(content,false);rich.Position=Vector2.Zero;
            var scroll=panel.MakeScroll(owner,new(content.Position,new(rich.Size.X,shown)),content,"MobileTestPreparationTextScroll");scroll.ZIndex=rich.ZIndex;scroll.ZAsRelative=false;
            float top=labelRect.Position.Y+shown+17-grid.Position.Y;bounds=new(clip.Position.X,top,clip.Size.X,Math.Max(0,clip.End.Y-top));
        }
        var item=panel.CloneSubtree(template,grid);item.Position=template.Position+new Vector2(0,bounds.Position.Y-(original?.Position.Y??0));
        TextIn(item,"$nameLbl",snapshot.Status==MobileTestPreparationStatus.Running?"停止并关闭":"关闭");
        var button=FirstButton(item)??throw new InvalidDataException("test_preparation_source_button");button.Name="MobileTestPreparationCancel";
        button.Pressed+=()=>{if(MobileTestPreparationOpen&&ReferenceEquals(panel,_mobileTestPreparationPanel))close();};
        if(original is not null)
        {
            var options=new Control{Name="MobileTestPreparationOptions",MouseFilter=MouseFilterEnum.Ignore};grid.AddChild(options);
            var position=item.Position;item.Reparent(options,false);item.Position=position;panel.MakeScroll(grid,bounds,options,"MobileTestPreparationOptionsScroll");
        }
        grid.GetParent().MoveChild(grid,-1);
    }
}
