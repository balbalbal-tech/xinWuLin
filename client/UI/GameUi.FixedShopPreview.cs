using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private FixedShopPreviewView? _fixedShopPreviewView;
    private object? _fixedShopPreviewIdentity;
    internal bool FixedShopPreviewOpen=>_section=="fixed-gs-shop-preview"&&ModalOpen&&_fixedShopPreviewView is {} view&&GodotObject.IsInstanceValid(view)&&view.Visible;
    internal bool FixedShopPreviewCurrent(object identity)=>FixedShopPreviewOpen&&ReferenceEquals(identity,_fixedShopPreviewIdentity);
    internal bool ShowFixedShopPreview(MobileFixedShopPreviewSnapshot snapshot,Func<int,object,bool> page,Action<object> close)
    {
        if(Page!="adventure"||ModalOpen&&!FixedShopPreviewOpen)return false;
        if(!FixedShopPreviewOpen)
        {
            CloseModal();_section="fixed-gs-shop-preview";_modal.Visible=true;
            var shade=new ColorRect{Color=new Color(0,0,0,.55f),MouseFilter=MouseFilterEnum.Stop};_modal.AddChild(shade);Ui.Fill(shade);
            _fixedShopPreviewView=new();_modal.AddChild(_fixedShopPreviewView);
            Ui.Anchor(_fixedShopPreviewView,LayoutPreset.Center,new Vector2(-280,-230),new Vector2(560,460));
        }
        _fixedShopPreviewIdentity=snapshot.ViewIdentity;
        _fixedShopPreviewView!.Present(snapshot,page,identity=>{CloseFixedShopPreview();close(identity);});return true;
    }
    internal void CloseFixedShopPreview()
    {if(_section=="fixed-gs-shop-preview"&&ModalOpen)CloseModal();_fixedShopPreviewView=null;_fixedShopPreviewIdentity=null;}
}
