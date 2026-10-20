using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _rootWeaponsPanel;
    private object? _rootWeaponsToken;
    private readonly List<Button> _rootWeaponsButtons=[];
    internal bool MobileRootWeaponsOpen=>_section=="mobile-root-weapons"&&ModalOpen&&_rootWeaponsPanel is {} p&&
        GodotObject.IsInstanceValid(p)&&ReferenceEquals(p,_sourcePanel);
    internal bool MobileRootWeaponsCurrent(object token)=>MobileRootWeaponsOpen&&ReferenceEquals(token,_rootWeaponsToken);
    internal void CloseMobileRootWeapons()
    {if(MobileRootWeaponsOpen)CloseModal();_rootWeaponsPanel=null;_rootWeaponsToken=null;_rootWeaponsButtons.Clear();}
    private void DisableRootWeaponsButtons(){foreach(var b in _rootWeaponsButtons)if(GodotObject.IsInstanceValid(b))b.Disabled=true;}
    internal void ShowMobileRootWeaponsError(string message)
    {if(!MobileRootWeaponsOpen||_rootWeaponsPanel is not {} panel)return;panel.SetRichText("$connectLbl",GsText(message),"野叟");DisableRootWeaponsButtons();}
    internal void ShowMobileRootWeapons(RootWeaponSupplySnapshot snapshot,object token,string actor,Func<bool> claim,Action close)
    {
        if(Page!="adventure"||ModalOpen&&!MobileRootWeaponsOpen)return;
        var panel=OpenRetainedPanel("LegacyNpcMainWindow","mobile-root-weapons",exclusiveTextureLifetime:true);
        _rootWeaponsPanel=panel;_rootWeaponsToken=token;_rootWeaponsButtons.Clear();panel.Bind("$bgBtn",()=>{});
        var grid=panel.Object("$selectGrid?")??throw new InvalidDataException("root_weapons_source_grid");
        var template=panel.GridTemplate(grid)??throw new InvalidDataException("root_weapons_source_template");template.Visible=false;
        var state=snapshot.Value;
        string status=snapshot.Pending?"正在等待服务器…":snapshot.Error.Length>0?"操作未完成："+snapshot.Error:state?.HasExtension==true?"两件兵器已领取，不会重复发放。":"请确认领取。";
        string text="野叟\n普通角色兵器补给（NEW规则）\n"+status+
            "\n水火棍和铁枪各一件，整批领取，需两个空背包格与70负重。\nI键背包可装备、卸下。采用原物品身份与模型。\n本次不提升等级，不自动学习或开放棍枪技能。";
        var rich=panel.SetRichText("$connectLbl",GsText(text),"野叟",actor);
        float row=panel.GridCell(grid).Y;Rect2? original=panel.PanelClip(grid);Rect2 bounds=original??default;
        if(rich is not null&&original is Rect2 clip)
        {
            var owner=(Control)rich.GetParent();var rect=SourcePrefabView.BoundsIn(rich,(Control)grid.GetParent());
            float shown=Math.Min(rich.Size.Y,Math.Max(30,grid.Position.Y+clip.End.Y-rect.Position.Y-17-row*2));
            var content=new Control{Name="RootWeaponsText",Position=rich.Position,MouseFilter=MouseFilterEnum.Ignore};
            owner.AddChild(content);rich.Reparent(content,false);rich.Position=Vector2.Zero;
            var scroll=panel.MakeScroll(owner,new(content.Position,new(rich.Size.X,shown)),content,"RootWeaponsTextScroll");
            scroll.ZIndex=rich.ZIndex;scroll.ZAsRelative=false;
            float top=rect.Position.Y+shown+17-grid.Position.Y;bounds=new(clip.Position.X,top,clip.Size.X,Math.Max(0,clip.End.Y-top));
        }
        bool allowed=!snapshot.Pending&&snapshot.Error.Length==0&&state is{CanGrant:true,HasExtension:false,ContactToken.Length:64};
        Add(state?.HasExtension==true?"水火棍与铁枪已领取":"NEW领取水火棍与铁枪","Pair",0,allowed,()=>{if(claim())DisableRootWeaponsButtons();},true);
        Add("离开","Close",1,true,close,false);
        if(original is not null)
        {
            var content=new Control{Name="RootWeaponsOptions",MouseFilter=MouseFilterEnum.Ignore};grid.AddChild(content);
            foreach(var child in grid.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_file_id")).ToArray())
            {var position=child.Position;child.Reparent(content,false);child.Position=position;}
            panel.MakeScroll(grid,bounds,content,"RootWeaponsOptionsScroll").BindOptionButtonDrag();
        }
        grid.GetParent().MoveChild(grid,-1);
        void Add(string label,string key,int ordinal,bool enabled,Action action,bool primary)
        {
            var item=panel.CloneSubtree(template,grid);item.Position=template.Position+new Vector2(0,bounds.Position.Y-(original?.Position.Y??0)+ordinal*row);
            TextIn(item,"$nameLbl",label);var button=FirstButton(item)??throw new InvalidDataException("root_weapons_source_button");
            button.Name="RootWeapons"+key;button.Disabled=!enabled;
            button.Pressed+=()=>{if(MobileRootWeaponsCurrent(token)&&!button.Disabled)action();};if(primary)_rootWeaponsButtons.Add(button);
        }
    }
}
