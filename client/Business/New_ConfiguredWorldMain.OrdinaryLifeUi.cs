using Godot;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewConfiguredOrdinaryLifeView? ordinaryPlayerLifeView;
 private NewOrdinaryLifeUiSnapshot? CurrentOrdinaryLifeUi=>OrdinaryPlayerLifeEnabled&&CurrentOrdinaryPlayerLifeDisplay is{} state?
  new(connection,generation,state,OrdinaryPlayerLifeCanRevive,OrdinaryPlayerLifeRevivePending,OrdinaryPlayerLifeReviveUnconfirmed):null;
 private void CreateOrdinaryPlayerLifeView(CanvasLayer canvas,Theme? theme)
 {ordinaryPlayerLifeView=new(){Theme=theme};canvas.AddChild(ordinaryPlayerLifeView);ordinaryPlayerLifeView.Configure(()=>CurrentOrdinaryLifeUi,RequestOrdinaryPlayerRevive,Connect);}
 private void RefreshOrdinaryPlayerLifeView()=>ordinaryPlayerLifeView?.Render();
 private void RetireOrdinaryPlayerLifeView()=>ordinaryPlayerLifeView?.Retire();
}
