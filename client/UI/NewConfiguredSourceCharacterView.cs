using Godot;
namespace Jianxia2.Client.UI;

// Original RoleBagForm's character sub-form/art and close button. NEW plain-text
// read-only projection, not original growth/attributes or equipment mechanics.
public partial class NewConfiguredSourceCharacterView:Control
{
 private SourcePrefabView? source;
 private Label values=null!;
 private NewCharacterReadOwner? owner;
 public bool IsOpen=>owner is not null&&Visible;
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;Hide();}
 private void EnsureSource()
 {
  if(source is not null)return;
  source=SourcePrefabView.Create(this,"LegacyRoleBagForm",exclusiveTextureLifetime:true);
  source.RetainOnlySubtree("$RoleAttributeForm?");
  var panel=source.Object("$RoleAttributeForm?")??throw new InvalidDataException("source_character_form_missing");
  // The source is the left pane of a multi-pane bag. Center this retained pane
  // when shown alone; do not manufacture a substitute frame or sample equipment.
  panel.Position=new Vector2(0,panel.Position.Y);
  foreach(var (_,button) in source.Buttons()){button.Disabled=true;button.MouseFilter=MouseFilterEnum.Ignore;}
  foreach(var child in panel.GetChildren().OfType<Control>())
   if(child.HasMeta("unity_name")&&child.GetMeta("unity_name").AsString() is not ("bg_CloseBtn" or "btn"))child.Hide();
  foreach(var label in SourcePrefabView.Descendants(panel).OfType<Label>())label.Text="";
  var tabs=SourcePrefabView.ChildNamed(panel,"btn")??throw new InvalidDataException("source_character_tabs_missing");
  var title=SourcePrefabView.ChildNamed(tabs,"$RoleMessage")??throw new InvalidDataException("source_character_title_missing");title.Show();
  foreach(var label in SourcePrefabView.Descendants(title).OfType<Label>())SourcePrefabView.SetSourceText(label,"人物 · 只读");
  var close=SourcePrefabView.ChildNamed(tabs,"$CloseBtn")??throw new InvalidDataException("source_character_close_missing");close.Show();
  var closeButton=close.GetChildren().OfType<Button>().Single();closeButton.Name="SourceCharacterClose";closeButton.Disabled=false;closeButton.MouseFilter=MouseFilterEnum.Stop;closeButton.Pressed+=Close;
  values=new Label{Name="ConfirmedCharacterValues",Position=new Vector2(-260,-280),Size=new Vector2(520,550),
   MouseFilter=MouseFilterEnum.Ignore,AutowrapMode=TextServer.AutowrapMode.WordSmart,ZIndex=3990,ZAsRelative=false};
  values.AddThemeFontOverride("font",SourceFonts.Load("res://assets/ui/source/UTM CAFETA_98_04d2424978.ttf"));values.AddThemeFontSizeOverride("font_size",28);panel.AddChild(values);
 }
 public bool Open(NewConfiguredCharacterReadSnapshot snapshot)
 {
  Close();if(!snapshot.Valid)return false;EnsureSource();owner=snapshot.Owner;Show();Render(snapshot);return true;
 }
 // A refresh can never open a dismissed window, including a late same-owner reply.
 public void Present(NewConfiguredCharacterReadSnapshot? snapshot)
 {
  if(!IsOpen)return;
  if(snapshot is null||!snapshot.Valid||!owner!.Same(snapshot.Owner)){Close();return;}Render(snapshot);
 }
 private void Render(NewConfiguredCharacterReadSnapshot snapshot)
 {
  values.AddThemeFontSizeOverride("font_size",snapshot.TrainingDamageNegotiated?24:28);
  values.Text=$"服务端上次确认 · 只读\n\n等级：{snapshot.Level}\n\n累计获得经验：{snapshot.Earned}\n已花费经验：{snapshot.Spent}\n可用经验：{snapshot.Available}"+
   (snapshot.Hp is{} hp?$"\n\n生命：{hp} / {snapshot.MaxHp}":"")+(snapshot.TrainingDamageNegotiated?(snapshot.TrainingDamage is{} damage?$"\n\n训练水火棍：总持有 {damage.Owned} · {(damage.Equipped?"已装备":"未装备")}\n原物品资料外功：{damage.SourceMinimum}–{damage.SourceMaximum}\n服务端上次确认 NEW实际基础：{damage.BaseDamage}\n27为整次基础而非加27；末击不超剩余HP。":"\n\nNEW训练伤害：未确认（不推定为空手25）"):"")+"\n\nNEW账本/训练规则；非原版成长或GS公式。";
 }
 public void Close(){owner=null;if(values is not null)values.Text="";Hide();}
 public override void _UnhandledInput(InputEvent input)
 {
  if(!IsOpen)return;
  if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})Close();
  GetViewport().SetInputAsHandled();
 }
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut)Close();}
 public override void _ExitTree(){owner=null;}
}
