using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

// Explicitly mounted only after the optional schema15 Join has succeeded.
// Does not authenticate, select characters, own the stream, or install a default route.
public partial class NewMultiPartBagEntry:Control
{
 NewMultiPartSelectedClient? client;NewMultiPartSourceBagView? bag;Button? button;bool toggling,retired;
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;}
 public void Bind(NewMultiPartSelectedClient joined)
 {
  ArgumentNullException.ThrowIfNull(joined);
  if(client is not null||!IsInsideTree())throw new InvalidOperationException("multipart_entry_bind_once_in_tree");
  if(joined.IsClosed||joined.NeedsResync||joined.State is null)throw new InvalidOperationException("multipart_entry_join_required");
  client=joined;
  bag=new NewMultiPartSourceBagView{Name="OptionalMultiPartBag"};AddChild(bag);bag.Bind(joined);
  button=new Button{Name="OptionalMultiPartBagButton",Text="独立装备背包 [B]",Position=new(16,16),CustomMinimumSize=new(200,44)};AddChild(button);
  button.Pressed+=async()=>await ToggleAsync();
 }
 bool Available=>!retired&&client is{IsClosed:false,NeedsResync:false,State:not null};
 async Task ToggleAsync()
 {
  if(!Available||toggling||bag is null||!IsVisibleInTree())return;
  toggling=true;
  try{if(bag.Visible)await bag.CloseAsync();else bag.Open();}
  finally{toggling=false;}
 }
 public override void _UnhandledKeyInput(InputEvent e)
 {
  if(e is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.B} key||key.CtrlPressed||key.AltPressed||key.MetaPressed||key.ShiftPressed||!Available||!IsVisibleInTree())return;
  if(GetViewport().GuiGetFocusOwner() is LineEdit or TextEdit)return;
  GetViewport().SetInputAsHandled();_=ToggleAsync();
 }
 public override void _Process(double delta)
 {
  if(button is null)return;
  button.Disabled=!Available||toggling;
  if(!Available&&bag is{Visible:true})_=bag.CloseAsync();
 }
 public override void _ExitTree(){retired=true;if(bag is not null)_=bag.CloseAsync();}
}
