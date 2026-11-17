using Godot;
using Jianxia2.Client.Business;

namespace Jianxia2.Client.UI;

// Read-only last-confirmed status; has no buttons and grants no task action.
internal sealed partial class NewDefault1267VerifiedStatusView:Control
{
    private NewDefault1267VerifiedStatus? model;
    private PanelContainer? panel;
    private Label? label;

    public void Configure(NewDefault1267VerifiedStatus value)
    {
        model=value;
        MouseFilter=MouseFilterEnum.Ignore;
        panel=new(){Name="VerifiedTaskPanel",Theme=Ui.MakeTheme(),MouseFilter=MouseFilterEnum.Ignore,
            AnchorLeft=1,AnchorRight=1,AnchorTop=0,AnchorBottom=0,
            OffsetLeft=-370,OffsetRight=-12,OffsetTop=112,OffsetBottom=164,
            GrowHorizontal=GrowDirection.Begin};
        AddChild(panel);
        label=new(){Name="VerifiedTaskText",AutowrapMode=TextServer.AutowrapMode.WordSmart,
            HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center,
            SizeFlagsHorizontal=SizeFlags.ExpandFill,MouseFilter=MouseFilterEnum.Ignore};
        panel.AddChild(label);
        Refresh();
    }

    public void Refresh()
    {
        var snapshot=model?.Current;
        Visible=snapshot is not null;
        if(panel is not null)panel.Visible=Visible;
        if(label is not null)label.Text=snapshot?.Text??"";
    }
}
