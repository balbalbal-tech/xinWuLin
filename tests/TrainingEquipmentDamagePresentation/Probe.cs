using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

// Actual native View and current protocol source; synthetic legal snapshots, no Host/save/main claim.
public partial class Probe:Node
{
 int checks,callbacks;
 void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;GD.Print("PASS "+name);}
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.ContentScaleSize=Vector2I.Zero;
   GetTree().Root.Size=new(1280,720);
   var view=new NewTrainingEquipmentView();AddChild(view);
   await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   string H(char c)=>new(c,64);
   var owner=new NewTrainingEquipmentOwner("synthetic-owner",1,25,1,1,1);
   var empty=new NewTrainingEquipmentSnapshot(owner,NewTrainingEquipmentProtocol.SchemaVersion,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.PolicySha256,7,H('a'),H('b'),NewTrainingEquipmentProtocol.RawKey,1009,0,false,false,"","",NewTrainingEquipmentProtocol.DamagePolicySha256,25,25,25);
   var held=empty with{OwnedQuantity=1,Claimed=true,ClaimReceiptSha256=H('c')};
   var equipped=held with{Equipped=true,StoreRevision=8,BaseDamage=43,SourceWeaponMinimum=43,SourceWeaponMaximum=61};
   Label Body()=>(Label)view.FindChild("NewTrainingEquipmentBody",true,false);
   Button Claim()=>(Button)view.FindChild("NewTrainingEquipmentClaim",true,false);
   void Present(long generation,NewTrainingEquipmentSnapshot? snapshot,bool allowed=false,bool visible=true)=>view.Present(visible,generation,"fixture status",snapshot,true,allowed,false,false,false,NewTrainingEquipmentAction.None,()=>{},_=>callbacks++,()=>{},()=>{});
   Check(NewTrainingEquipmentProtocol.SchemaVersion==14,"current_schema14_source");
   foreach(var state in new[]{empty,held,equipped})Check(NewTrainingEquipmentProtocol.SnapshotShape(state),"fixture_shape_"+state.StoreRevision+"_"+state.OwnedQuantity+"_"+state.Equipped);
   Present(1,null);
   Check(Body().Text.Contains(NewTrainingEquipmentProtocol.Notice),"current_protocol_notice_visible");
   Check(Body().Text.Contains("状态未确认")&&!Body().Text.Contains("服务端确认攻击输入："),"unknown_has_no_invented_input");
   Check(Claim().Text=="核验一次领取水火棍"&&Claim().Disabled,"claim_label_fix_preserved");
   Claim().EmitSignal(Button.SignalName.Pressed);Check(callbacks==0,"unknown_disabled_no_callback");
   Present(2,empty,true);var retired=Claim();
   Check(Body().Text.Contains("固定输入 25"),"unarmed_fixed_input_not_empty_interval");
   Check(!Body().Text.Contains("基础27")&&!Body().Text.Contains("18–36中值")&&!Body().Text.Contains("原物品资料：外功"),"obsolete_damage_claims_removed");
   retired.EmitSignal(Button.SignalName.Pressed);Check(callbacks==1,"authorized_claim_callback_unchanged");
   Present(3,equipped);
   Check(Body().Text.Contains("43 至 61（上端不含）"),"equipped_uses_confirmed_range");
   Check(Body().Text.Contains("攻击输入不等于最终伤害")&&Body().Text.Contains("可能未命中"),"input_not_guaranteed_damage");
   Check(Body().Text.Contains("存档版本 8")&&Body().Text.Contains("已装备（同一件，占用1）"),"version_and_equipment_facts_preserved");
   retired.EmitSignal(Button.SignalName.Pressed);Claim().EmitSignal(Button.SignalName.Pressed);Check(callbacks==1,"retired_and_disabled_no_callback");
   foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(480,640)})
   {
    GetTree().Root.Size=size;
    for(int frame=0;frame<8;frame++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
    var viewport=GetViewport().GetVisibleRect();
    var panel=(PanelContainer)view.FindChild("NewTrainingEquipmentPanel",true,false);
    var close=(Button)view.FindChild("NewTrainingEquipmentClose",true,false);
    var panelRect=panel.GetGlobalTransform()*new Rect2(Vector2.Zero,panel.Size);
    var closeRect=close.GetGlobalTransform()*new Rect2(Vector2.Zero,close.Size);
    GD.Print($"LAYOUT window={GetTree().Root.Size} viewport={viewport} view={view.Size} panel={panelRect} close={closeRect}");
    Check(viewport.Size.IsEqualApprox(new Vector2(size.X,size.Y)),"actual_viewport_resized_"+size);
    Check(view.Size.IsEqualApprox(viewport.Size),"view_fills_actual_viewport_"+size);
    Check(panel.IsVisibleInTree()&&panelRect.Size.X>0&&panelRect.Size.Y>0&&viewport.Grow(.5f).Encloses(panelRect),"panel_inside_actual_viewport_"+size);
    Check(close.IsVisibleInTree()&&!close.Disabled&&closeRect.Size.X>0&&closeRect.Size.Y>0&&viewport.Grow(.5f).Encloses(closeRect)&&panelRect.Grow(.5f).Encloses(closeRect),"close_inside_panel_and_viewport_"+size);
   }
   Present(4,held);
   Check(Body().Text.Contains("固定输入 25")&&Body().Text.Contains("总持有 1")&&Body().Text.Contains("未装备"),"unequipped_retains_ownership_and_fixed_input");
   var current=Claim();view.Retire();current.EmitSignal(Button.SignalName.Pressed);Check(callbacks==1&&!view.Visible,"retire_suppresses_callback");
   Present(5,null,false,false);current.EmitSignal(Button.SignalName.Pressed);Check(callbacks==1&&!view.Visible,"hidden_suppresses_callback");
   GD.Print("TRAINING_EQUIPMENT_DAMAGE_PRESENTATION PASS "+checks);GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}
