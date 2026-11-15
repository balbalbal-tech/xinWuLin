using Godot;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private Label? _ordinaryPreinputLabel;
    private long _ordinaryPreinputRender;
    // Separate local-input status: never overwrite an authoritative cast result.
    public void SetOrdinarySkillPreinputStatus(string text,Func<bool> current)
    {
        long render=++_ordinaryPreinputRender;var page=_page;string pageName=Page;
        bool PageCurrent()=>render==_ordinaryPreinputRender&&ReferenceEquals(page,_page)&&pageName==Page&&
            GodotObject.IsInstanceValid(page)&&!page.IsQueuedForDeletion()&&current();
        if(WantedEnvelopeProbeOnly||!PageCurrent())return;
        var label=_ordinaryPreinputLabel;
        if(label is null||!GodotObject.IsInstanceValid(label)||label.IsQueuedForDeletion()||label.GetParent()!=page)
        {
            // Retire the old field before callbacks; never tail-write a successor.
            _ordinaryPreinputLabel=null;
            if(label is not null&&GodotObject.IsInstanceValid(label)&&!label.IsQueuedForDeletion())label.Visible=false;
            if(!PageCurrent()||text.Length==0)return;
            label=new Label{Name="NewOrdinarySkillPreinput",Position=new Vector2(430,540),
                Size=new Vector2(520,56),AutowrapMode=TextServer.AutowrapMode.WordSmart,MouseFilter=Control.MouseFilterEnum.Ignore};
            _ordinaryPreinputLabel=label;
            page.AddChild(label);
        }
        bool Current()=>PageCurrent()&&ReferenceEquals(label,_ordinaryPreinputLabel)&&
            GodotObject.IsInstanceValid(label)&&!label.IsQueuedForDeletion()&&label.GetParent()==page;
        if(!Current())return;
        if(label.Text!=text)label.Text=text;
        if(!Current())return;
        label.Visible=text.Length>0&&pageName=="adventure";
    }
}
