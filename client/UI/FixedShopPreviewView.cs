using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

// NEW source-data preview, not a Unity shop or purchasing form. No item icon,
// localized item name, price, currency or inventory quantity is inferred.
public partial class FixedShopPreviewView : PanelContainer
{
    private object? identity;
    private VBoxContainer? content;
    public void Present(MobileFixedShopPreviewSnapshot snapshot,Func<int,object,bool> requestPage,Action<object> close)
    {
        identity=snapshot.ViewIdentity;
        if(content is not null){RemoveChild(content);content.QueueFree();}
        content=new VBoxContainer();AddChild(content);
        content.AddChild(new Label{Text="GS 商店来源预览（只读）\n价格与货币未知；源数量参数不代表库存；购买和交易未启用。",AutowrapMode=TextServer.AutowrapMode.WordSmart});
        var scroll=new ScrollContainer{CustomMinimumSize=new Vector2(520,320),SizeFlagsVertical=SizeFlags.ExpandFill};
        var rows=new VBoxContainer{SizeFlagsHorizontal=SizeFlags.ExpandFill};scroll.AddChild(rows);content.AddChild(scroll);
        foreach(var row in snapshot.Offers)
        {
            string annotation=row.SourceAnnotation.Length==0?"（原注释为空）":row.SourceAnnotation;
            rows.AddChild(new Label{Text=$"来源槽 {row.SourceSlot} · goods 引用 {row.GoodsReference}\n原字段 {row.SourceColumn1}/{row.SourceColumn2}/{row.SourceColumn3}/{row.SourceColumn4}；原等级 {(row.SourceLevel?.ToString()??"未知")}\n源数量参数 {row.SourceQuantityParameter}{(row.SourceQuantityParameterWasDefaulted?"（原空值默认）":"")}；价格：未知；货币：未知\n原表注释（非已验证物品名）：{annotation}",AutowrapMode=TextServer.AutowrapMode.WordSmart});
        }
        if(snapshot.Offers.Count==0)rows.AddChild(new Label{Text="此页无来源条目。"});
        int pages=Math.Max(1,(snapshot.TotalOffers+19)/20);
        var footer=new HBoxContainer();content.AddChild(footer);
        var previous=new Button{Text="上一页",Disabled=snapshot.PageIndex==0};
        var next=new Button{Text="下一页",Disabled=snapshot.PageIndex+1>=pages};
        var dismiss=new Button{Text="关闭"};
        footer.AddChild(previous);footer.AddChild(new Label{Text=$"{snapshot.PageIndex+1}/{pages}"});footer.AddChild(next);footer.AddChild(dismiss);
        void Page(int index)
        {
            if(!ReferenceEquals(identity,snapshot.ViewIdentity))return;
            if(requestPage(index,snapshot.ViewIdentity)){previous.Disabled=true;next.Disabled=true;}
        }
        previous.Pressed+=()=>Page(snapshot.PageIndex-1);next.Pressed+=()=>Page(snapshot.PageIndex+1);
        dismiss.Pressed+=()=>{if(ReferenceEquals(identity,snapshot.ViewIdentity)){Clear();close(snapshot.ViewIdentity);}};
        Show();
    }
    public void Clear(){identity=null;Hide();}
}
