using Godot;
namespace Jianxia2.Client.UI;

// Original RoleBagForm's character sub-form/art and close button. NEW plain-text
// read-only projection, not original growth/attributes or equipment mechanics.
public partial class NewConfiguredSourceCharacterView:Control
{
 private SourcePrefabView? source;
 private Label values=null!;
 private Button equipment=null!;private long viewGeneration;
 private Func<bool> canEquipment=()=>false;private Action openEquipment=()=>{};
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
  var equip=SourcePrefabView.ChildNamed(tabs,"$RoleEquip")??throw new InvalidDataException("source_character_equipment_tab_missing");equip.Show();
  foreach(var label in SourcePrefabView.Descendants(equip).OfType<Label>())SourcePrefabView.SetSourceText(label,"装备页");
  equipment=equip.GetChildren().OfType<Button>().Single();equipment.Name="SourceCharacterEquipment";equipment.MouseFilter=MouseFilterEnum.Stop;
  equipment.TooltipText="NEW只读装备页：读取服务端登记的训练武器状态；空槽也可查看，不自动领取、装备或确认；不是原版多槽装备系统。";
  var close=SourcePrefabView.ChildNamed(tabs,"$CloseBtn")??throw new InvalidDataException("source_character_close_missing");close.Show();
  var closeButton=close.GetChildren().OfType<Button>().Single();closeButton.Name="SourceCharacterClose";closeButton.Disabled=false;closeButton.MouseFilter=MouseFilterEnum.Stop;closeButton.Pressed+=Close;
  values=new Label{Name="ConfirmedCharacterValues",Position=new Vector2(-260,-280),Size=new Vector2(520,550),
   MouseFilter=MouseFilterEnum.Ignore,AutowrapMode=TextServer.AutowrapMode.WordSmart,ZIndex=3990,ZAsRelative=false};
  values.AddThemeFontOverride("font",SourceFonts.Load("res://assets/ui/source/UTM CAFETA_98_04d2424978.ttf"));values.AddThemeFontSizeOverride("font_size",28);panel.AddChild(values);
 }
 public bool Open(NewConfiguredCharacterReadSnapshot snapshot,Func<bool>? equipmentAllowed=null,Action? equipmentOpen=null)
 {
  Close();if(!snapshot.Valid)return false;EnsureSource();owner=snapshot.Owner;canEquipment=equipmentAllowed??(()=>false);openEquipment=equipmentOpen??(()=>{});
  long own=viewGeneration;var captured=owner;
  // Each original tab callback belongs only to this view opening. Retired delegates
  // are disconnected; the generation/owner guard also rejects a detached late call.
  if(equipmentPressed is not null)equipment.Pressed-=equipmentPressed;
  equipmentPressed=()=>{if(own==viewGeneration&&IsOpen&&owner is not null&&captured.Same(owner)&&canEquipment())openEquipment();};equipment.Pressed+=equipmentPressed;
  Show();Render(snapshot);return true;
 }
 // A refresh can never open a dismissed window, including a late same-owner reply.
 public void Present(NewConfiguredCharacterReadSnapshot? snapshot)
 {
  if(!IsOpen)return;
  if(snapshot is null||!snapshot.Valid||!owner!.Same(snapshot.Owner)){Close();return;}Render(snapshot);
 }
 private Action? equipmentPressed;
 private void Render(NewConfiguredCharacterReadSnapshot snapshot)
 {
  equipment.Disabled=!canEquipment();
  values.AddThemeFontSizeOverride("font_size",snapshot.TrainingDamageNegotiated?24:28);
  values.TooltipText=NewConfiguredCharacterReadSnapshot.TrainingCareerExplanation;
  values.Text=$"服务端上次确认 · 只读\n"+(snapshot.TrainingCareer is{} career?$"NEW训练职业：{career} · 固定1011外观\n":"NEW训练职业：未确认\n")+$"等级：{snapshot.Level}\n\n累计获得经验：{snapshot.Earned}\n已花费经验：{snapshot.Spent}\n可用经验：{snapshot.Available}"+
   (snapshot.Hp is{} hp?$"\n\n生命：{hp} / {snapshot.MaxHp}":"")+(snapshot.TrainingDamageNegotiated?(snapshot.TrainingDamage is{} damage?$"\n\n训练水火棍：总持有 {damage.Owned} · {(damage.Equipped?"已装备":"未装备")}\n服务端NEW实际攻击区间：{damage.SourceMinimum}–{damage.SourceMaximum}\n下界：{damage.BaseDamage}\n装备区间为原实例贡献加NEW25；非相等区间上端不含，可能未命中；末击不超剩余HP。":"\n\nNEW训练伤害：未确认（不推定为空手25）"):"")+"\n\nNEW训练配置；非原职业、性别、属性或技能恢复。";
 }
 public void Close(){viewGeneration=checked(viewGeneration+1);owner=null;canEquipment=()=>false;openEquipment=()=>{};if(equipment is not null){equipment.Disabled=true;if(equipmentPressed is not null)equipment.Pressed-=equipmentPressed;}equipmentPressed=null;if(values is not null)values.Text="";Hide();}
 public override void _UnhandledInput(InputEvent input)
 {
  if(!IsOpen)return;
  if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})Close();
  GetViewport().SetInputAsHandled();
 }
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut)Close();}
 public override void _ExitTree(){viewGeneration=checked(viewGeneration+1);owner=null;canEquipment=()=>false;openEquipment=()=>{};equipmentPressed=null;}
}
