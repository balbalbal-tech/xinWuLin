using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;

// Explicit schema16-only projection inside the original bag prefab. Never attached
// by default, never adopts schema14 inventory keys or original sample item slots.
public partial class NewCombinedSourceBagView:Control
{
 SourcePrefabView source=null!;NewCombinedBagController? controller;VBoxContainer body=null!;Label description=null!;HBoxContainer actions=null!,slots=null!;
 NewCombinedBagDisplay? rendered;readonly CancellationTokenSource lifetime=new();
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Stop;Hide();}
 public void Bind(NewCombinedSelectedClient client)
 {
  if(controller is not null)throw new InvalidOperationException("combined_bag_bind_once");
  controller=new(client);source=SourcePrefabView.Create(this,"LegacyRoleBagForm",exclusiveTextureLifetime:true);source.RetainOnlySubtree("$MainBagForm?");
  var bag=source.Object("$MainBagForm?")??throw new InvalidDataException("source_main_bag_missing");
  foreach(var (_,button) in source.Buttons()){button.Disabled=true;button.MouseFilter=MouseFilterEnum.Stop;}
  foreach(string child in new[]{"panel","right"})foreach(var control in bag.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString()==child))control.Hide();
  foreach(var label in SourcePrefabView.Descendants(bag).OfType<Label>())label.Text="";
  var title=SourcePrefabView.ChildComponent<Label>(bag,"lisu_title");if(title is not null)SourcePrefabView.SetSourceText(title,"背包 · 独立装备");
  var close=source.At<Button>("$MainBagForm?/topRightBtns/$CloseBtn")??throw new InvalidDataException("source_bag_close_missing");close.Disabled=false;close.Pressed+=()=>{if(IsVisibleInTree())_=CloseAsync();};
  body=new VBoxContainer{Theme=Ui.MakeTheme(),Name="CombinedOwnedProjection",Position=new(-220,-220),Size=new(440,500),ZIndex=4090,ZAsRelative=false,MouseFilter=MouseFilterEnum.Stop};bag.AddChild(body);
  description=new Label{Name="CombinedOwnedDescription",AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new(440,245)};description.AddThemeFontSizeOverride("font_size",20);body.AddChild(description);
  slots=new HBoxContainer{Name="CombinedOwnedSlots"};body.AddChild(slots);
  actions=new HBoxContainer{Name="CombinedConfirmedActions"};body.AddChild(actions);
 }
 public void Open(){(controller??throw new InvalidOperationException("combined_bag_unbound")).Open();Render();}
 public async Task CloseAsync(){if(controller is null)return;Hide();await controller.CloseAsync(lifetime.Token);if(GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion())Render();}
 public override void _Process(double delta){if(controller is not null)Render();}
 void Render()
 {
  var shown=controller!.Read();Visible=shown.Open;if(rendered==shown)return;rendered=shown;
  var item=shown.Root?.Equipment;
  description.Text="独立 schema16 装备测试；尚未启用额外战斗属性。\n"+(item is null?"可领取一件临时训练水火棍，每角色一次。领取需再次确认，不增加额外战斗属性。":$"{NewCombinedEquipmentSource.TrainingName} × 1\n{NewCombinedEquipmentSource.SourceLabel}\n位置：{(item.Location=="worn:2"?"武器位（原槽位2）":"背包位置0")}\n实例：{item.InstanceId}\n服务端存档版本：{item.StoreRevision}")+"\n\n"+shown.Status;
  foreach(var old in slots.GetChildren()){slots.RemoveChild(old);old.QueueFree();}
  // Only confirmed owned locations are interactive. Empty cells are not grants
  // and no other original equipment slots are fabricated by this profile.
  void Slot(string name,string title,string location,bool enabled,NewCombinedAction action)
  {
   bool occupied=item?.Location==location;
   var b=new Button{Name=name,Text=title+"\n"+(occupied?NewCombinedEquipmentSource.TrainingName:"空"),Disabled=!enabled,
    CustomMinimumSize=new(214,64),TooltipText=occupied?$"实例：{item!.InstanceId}\n{NewCombinedEquipmentSource.SourceLabel}\n原行hash：{NewCombinedEquipmentSource.RowSha256}\n位置：{location}\n存档版本：{item.StoreRevision}\n点击核验，仍需确认本次操作。":"此槽没有服务端已确认实例。"};
   slots.AddChild(b);
   b.Pressed+=async()=>
   {
    if(!GodotObject.IsInstanceValid(this)||IsQueuedForDeletion()||!IsVisibleInTree()||!GodotObject.IsInstanceValid(b)||b.IsQueuedForDeletion()||b.Disabled)return;
    _=await controller.PrepareAsync(shown,action,lifetime.Token);
    if(GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion())Render();
   };
  }
  Slot("CombinedBagSlot0","背包位置 0","bag:0",shown.CanEquip,NewCombinedAction.Equip);
  Slot("CombinedWeaponSlot2","武器 · 原槽位 2","worn:2",shown.CanUnequip,NewCombinedAction.Unequip);
  foreach(var old in actions.GetChildren()){actions.RemoveChild(old);old.QueueFree();}
  void Button(string text,bool enabled,Func<Task> callback)
  {
   var b=new Button{Text=text,Disabled=!enabled};actions.AddChild(b);
   b.Pressed+=async()=>{if(!GodotObject.IsInstanceValid(this)||IsQueuedForDeletion()||!IsVisibleInTree()||!GodotObject.IsInstanceValid(b)||b.IsQueuedForDeletion()||b.Disabled)return;await callback();if(GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion())Render();};
  }
  Button("核验领取",shown.CanClaim,async()=>{_=await controller.PrepareAsync(shown,NewCombinedAction.Claim,lifetime.Token);});
  Button("核验穿戴",shown.CanEquip,async()=>{_=await controller.PrepareAsync(shown,NewCombinedAction.Equip,lifetime.Token);});
  Button("核验卸下",shown.CanUnequip,async()=>{_=await controller.PrepareAsync(shown,NewCombinedAction.Unequip,lifetime.Token);});
  Button("确认本次",shown.CanConfirm,async()=>{_=await controller.ConfirmAsync(shown,lifetime.Token);});
  Button("关闭",true,CloseAsync);
 }
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut&&Visible)_=CloseAsync();}
 public override void _ExitTree(){lifetime.Cancel();if(controller is not null)_=controller.CloseAsync(CancellationToken.None);}
}
