using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private FixedTextPreviewView? _fixedTextPreviewView;
    private object? _fixedTextPreviewIdentity;
    internal bool FixedTextPreviewOpen=>_section=="fixed-source-text-preview"&&ModalOpen&&_fixedTextPreviewView is {} view&&GodotObject.IsInstanceValid(view)&&view.Visible;
    internal bool FixedTextPreviewCurrent(object identity)=>FixedTextPreviewOpen&&ReferenceEquals(identity,_fixedTextPreviewIdentity);
    internal bool ShowFixedTextPreview(MobileFixedTextPreviewSnapshot snapshot,Action<object> close)
    {
        if(Page!="adventure"||ModalOpen&&!FixedTextPreviewOpen)return false;
        if(!FixedTextPreviewOpen)
        {
            CloseModal();_section="fixed-source-text-preview";_modal.Visible=true;
            var shade=new ColorRect{Color=new Color(0,0,0,.55f),MouseFilter=MouseFilterEnum.Stop};_modal.AddChild(shade);Ui.Fill(shade);
            _fixedTextPreviewView=new();_modal.AddChild(_fixedTextPreviewView);
            Ui.Anchor(_fixedTextPreviewView,LayoutPreset.Center,new Vector2(-280,-230),new Vector2(560,460));
        }
        _fixedTextPreviewIdentity=snapshot.ViewIdentity;
        _fixedTextPreviewView!.Present(snapshot,identity=>{CloseFixedTextPreview();close(identity);});return true;
    }
    internal void CloseFixedTextPreview()
    {if(_section=="fixed-source-text-preview"&&ModalOpen)CloseModal();_fixedTextPreviewView=null;_fixedTextPreviewIdentity=null;}
}
