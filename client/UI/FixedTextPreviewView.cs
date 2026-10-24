using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

// NEW read-only source text. Label.Text deliberately does not interpret markup or callbacks.
public partial class FixedTextPreviewView : PanelContainer
{
    private object? identity;
    private VBoxContainer? content;
    public void Present(MobileFixedTextPreviewSnapshot snapshot,Action<object> close)
    {
        identity=snapshot.ViewIdentity;
        if(content is not null){RemoveChild(content);content.QueueFree();}
        content=new VBoxContainer();AddChild(content);
        content.AddChild(new Label{Text="GS 原文只读预览（NEW）\n非原 Talk 状态机；无任务、交易或脚本回调。",AutowrapMode=TextServer.AutowrapMode.WordSmart});
        var scroll=new ScrollContainer{CustomMinimumSize=new Vector2(520,320),SizeFlagsVertical=SizeFlags.ExpandFill};
        scroll.AddChild(new Label{Text=snapshot.Body,AutowrapMode=TextServer.AutowrapMode.WordSmart,SizeFlagsHorizontal=SizeFlags.ExpandFill});content.AddChild(scroll);
        var dismiss=new Button{Text="关闭预览"};content.AddChild(dismiss);
        dismiss.Pressed+=()=>{if(ReferenceEquals(identity,snapshot.ViewIdentity)){identity=null;Hide();close(snapshot.ViewIdentity);}};
        Show();
    }
}
