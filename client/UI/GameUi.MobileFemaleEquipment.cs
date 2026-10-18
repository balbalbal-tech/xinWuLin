using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _femaleEquipmentPanel;
    private object? _femaleEquipmentToken;
    private readonly List<Button> _femaleEquipmentButtons=[];
    internal bool MobileFemaleEquipmentOpen=>_section=="mobile-female-equipment"&&ModalOpen&&_femaleEquipmentPanel is {} p&&
        GodotObject.IsInstanceValid(p)&&ReferenceEquals(p,_sourcePanel);
    internal bool MobileFemaleEquipmentCurrent(object token)=>MobileFemaleEquipmentOpen&&ReferenceEquals(token,_femaleEquipmentToken);
    internal void CloseMobileFemaleEquipment()
    {if(MobileFemaleEquipmentOpen)CloseModal();_femaleEquipmentPanel=null;_femaleEquipmentToken=null;_femaleEquipmentButtons.Clear();}
    private void DisableFemaleEquipmentButtons(){foreach(var b in _femaleEquipmentButtons)if(GodotObject.IsInstanceValid(b))b.Disabled=true;}
    internal void ShowMobileFemaleEquipmentError(string message)
    {if(!MobileFemaleEquipmentOpen||_femaleEquipmentPanel is not {} panel)return;panel.SetRichText("$connectLbl",GsText(message),"野叟");DisableFemaleEquipmentButtons();}
    internal void ShowMobileFemaleEquipment(MobileFemaleEquipmentSnapshot snapshot,object token,string actor,bool contactQueued,Func<uint,bool> claim,Action close)
    {
        if(Page!="adventure"||ModalOpen&&!MobileFemaleEquipmentOpen)return;
        var panel=OpenRetainedPanel("LegacyNpcMainWindow","mobile-female-equipment",exclusiveTextureLifetime:true);
        _femaleEquipmentPanel=panel;_femaleEquipmentToken=token;_femaleEquipmentButtons.Clear();panel.Bind("$bgBtn",()=>{});
        var grid=panel.Object("$selectGrid?")??throw new InvalidDataException("female_equipment_source_grid");
        var template=panel.GridTemplate(grid)??throw new InvalidDataException("female_equipment_source_template");template.Visible=false;
        var state=snapshot.Value;
        string status=snapshot.State switch
        {MobileFemaleEquipmentLoadState.Loading=>"正在等待服务器…",MobileFemaleEquipmentLoadState.Error=>"操作未完成："+snapshot.Error,
            MobileFemaleEquipmentLoadState.Ready=>"服务器已同步领取记录。",_=>"领取状态尚未取得。"};
        string text="野叟\n女侠三武器（NEW外观测试）\n"+status+
            "\n玉韵琴、短笛、白羽各限领一件；单次交谈只领一件，领后重谈可选另一件。\nI键或背包按钮可装备/卸下，显示原女站、走、跑与手持模型。\n本档仅泉州外观与移动，不启用技能/战斗，不代表获得原门派资格。";
        var rich=panel.SetRichText("$connectLbl",GsText(text),"野叟",actor);
        float row=panel.GridCell(grid).Y;Rect2? original=panel.PanelClip(grid);Rect2 bounds=original??default;
        if(rich is not null&&original is Rect2 clip)
        {
            var owner=(Control)rich.GetParent();var rect=SourcePrefabView.BoundsIn(rich,(Control)grid.GetParent());
            float shown=Math.Min(rich.Size.Y,Math.Max(30,grid.Position.Y+clip.End.Y-rect.Position.Y-17-row*4));
            var content=new Control{Name="FemaleEquipmentText",Position=rich.Position,MouseFilter=MouseFilterEnum.Ignore};
            owner.AddChild(content);rich.Reparent(content,false);rich.Position=Vector2.Zero;
            var scroll=panel.MakeScroll(owner,new(content.Position,new(rich.Size.X,shown)),content,"FemaleEquipmentTextScroll");
            scroll.ZIndex=rich.ZIndex;scroll.ZAsRelative=false;
            float top=rect.Position.Y+shown+17-grid.Position.Y;bounds=new(clip.Position.X,top,clip.Size.X,Math.Max(0,clip.End.Y-top));
        }
        int index=0;
        foreach(var entry in MobileFemaleEquipmentCatalog.Entries)
        {
            var supplied=state?.Items.SingleOrDefault(x=>x.Type==entry.Type);
            bool allowed=contactQueued&&snapshot.State==MobileFemaleEquipmentLoadState.Ready&&state is {Enabled:true,Saved:true,ContactToken.Length:>0}&&supplied is {CanClaim:true,Claimed:false};
            Add(supplied is {Claimed:true}?entry.Name+"已领取":"领取"+entry.Name+"一件",entry.Type.ToString(),index++,allowed,
                ()=>{if(claim(entry.Type))DisableFemaleEquipmentButtons();},true);
        }
        Add("离开","Close",index,true,close,false);
        if(original is not null)
        {
            var content=new Control{Name="FemaleEquipmentOptions",MouseFilter=MouseFilterEnum.Ignore};grid.AddChild(content);
            foreach(var child in grid.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_file_id")).ToArray())
            {var position=child.Position;child.Reparent(content,false);child.Position=position;}
            panel.MakeScroll(grid,bounds,content,"FemaleEquipmentOptionsScroll").BindOptionButtonDrag();
        }
        grid.GetParent().MoveChild(grid,-1);
        void Add(string label,string key,int ordinal,bool enabled,Action action,bool primary)
        {
            var item=panel.CloneSubtree(template,grid);item.Position=template.Position+new Vector2(0,bounds.Position.Y-(original?.Position.Y??0)+ordinal*row);
            TextIn(item,"$nameLbl",label);var button=FirstButton(item)??throw new InvalidDataException("female_equipment_source_button");
            button.Name="FemaleEquipment"+key;button.Disabled=!enabled;
            button.Pressed+=()=>{if(MobileFemaleEquipmentCurrent(token)&&!button.Disabled)action();};if(primary)_femaleEquipmentButtons.Add(button);
        }
    }
}
