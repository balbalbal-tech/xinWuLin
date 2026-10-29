using Godot;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class TargetHudProbe:Node
{
 private readonly List<string> checks=[];private string output="";private SubViewport viewport=null!;
 private void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);checks.Add(name);GD.Print("PASS "+name);}
 private async Task Frames(int count=3){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 private static Rect2 Rect(Control c)=>c.GetGlobalTransform()*new Rect2(Vector2.Zero,c.Size);
 public override async void _Ready()
 {
  try
  {
   output=OS.GetEnvironment("TARGET_HUD_OUTPUT");if(output=="")throw new InvalidDataException("output_required");
   Check(typeof(NewConfiguredSourceHudView).Assembly.ManifestModule.ModuleVersionId.ToString()==OS.GetEnvironment("TARGET_HUD_CLIENT_MVID"),"actual_client_mvid");
   Check(typeof(NewConfiguredEntity).Assembly.ManifestModule.ModuleVersionId.ToString()==OS.GetEnvironment("TARGET_HUD_SHARED_MVID"),"actual_shared_mvid");
   viewport=new SubViewport{Size=new(1440,900),Disable3D=true,GuiDisableInput=false,HandleInputLocally=true,RenderTargetUpdateMode=SubViewport.UpdateMode.Always};AddChild(viewport);var canvas=new CanvasLayer();viewport.AddChild(canvas);int worldClicks=0;var world=new ColorRect{MouseFilter=Control.MouseFilterEnum.Stop};canvas.AddChild(world);world.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);world.GuiInput+=e=>{if(e is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left})worldClicks++;};
   var hud=new NewConfiguredSourceHudView();canvas.AddChild(hud);hud.Configure(()=>{},()=>{});hud.Present(true,null,null,false,false);hud.PresentTarget(null);await Frames();var source=hud.GetChildren().OfType<SourcePrefabView>().Single();var target=source.Object("$OtherPlayerHead?")!;var panel=SourcePrefabView.ChildNamed(target,"$SecondHeadIcon")!;const string path="$OtherPlayerHead?/$SecondHeadIcon";var label=source.At<Label>(path+"/Name")!;var hpText=source.At<Label>(path+"/Hp/HPLabel")!;var hpFill=source.At<SourcePrefabImage>(path+"/Hp/fg")!;
   Check(source.SourcePath=="Assets/Resources/MainWindow.prefab"&&target.GetMeta("unity_file_id").AsString()=="1780516079441820"&&!target.Visible&&label.Text==""&&hpText.Text=="","original_target_panel_unknown_hidden");
   var transport=new object();var owner=new NewTargetHudOwner(transport,1,1,1,1000001,2,new string('a',32));var selected=new NewTargetHudSelection(owner,100013186,1);var entity=new NewConfiguredEntity(100013186,13186,1,1087,4000,"无赖","Monster",60.6,0,-25.09,0,"controlled source",true,null,null,null,null);var health=new NewConfiguredAll31HealthRow(100013186,1,$"{owner.InstanceId}:100013186:1",1,75,100);
   var value=NewConfiguredTargetHudProjection.FromConfirmed(owner,selected,entity,health,true,true,false);hud.PresentTarget(value);await Frames();Check(value is not null&&target.IsVisibleInTree()&&label.Text=="无赖"&&hpText.Text=="75/100"&&Math.Abs(hpFill.Fill-.75f)<.00001,"confirmed_monster_name_hp_and_fill");
   Check(NewConfiguredTargetHudProjection.FromConfirmed(owner,selected,entity,health,true,false,false) is null&&NewConfiguredTargetHudProjection.FromConfirmed(owner,selected,entity with{Role="Npc"},health,true,true,false) is null,"partial_health_or_friendly_source_not_admitted");
   Check(NewConfiguredTargetHudProjection.FromConfirmed(owner with{Transport=new object()},selected,entity,health,true,true,false) is null&&NewConfiguredTargetHudProjection.FromConfirmed(owner with{ReceiveGeneration=2},selected,entity,health,true,true,false) is null&&NewConfiguredTargetHudProjection.FromConfirmed(owner with{MapEpoch=3},selected,entity,health,true,true,false) is null,"changed_transport_receive_or_epoch_not_admitted");
   Check(NewConfiguredTargetHudProjection.FromConfirmed(owner,selected,entity,health with{Generation=2,LifeId=$"{owner.InstanceId}:100013186:2"},true,true,false) is null,"respawned_life_does_not_reuse_selection");
   Check(SourcePrefabView.ChildNamed(panel,"Mp") is{Visible:false}&&SourcePrefabView.ChildNamed(panel,"HeadIcon") is{Visible:false}&&SourcePrefabView.ChildNamed(panel,"PlayerLevel") is{Visible:false}&&source.Component<Label>("$mpLbl")!.Text=="未接入"&&source.Component<Label>("$hpLbl")!.Text=="未同步","unknown_target_and_player_fields_not_fabricated");
   hud.PresentTarget(value! with{AwaitingConfirmation=true});Check(panel.TooltipText.Contains("上次服务器完整确认")&&hpText.Text=="75/100","waiting_keeps_only_last_complete_hp_explicitly");
   Vector2 at=Rect(hpFill).GetCenter();Check(new Rect2(Vector2.Zero,new Vector2(1440,900)).HasPoint(at)&&SourcePrefabView.Descendants(target).All(c=>c.MouseFilter==Control.MouseFilterEnum.Ignore),"target_display_inside_viewport_and_mouse_ignore");
   viewport.PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();viewport.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,Pressed=true,ButtonIndex=MouseButton.Left},true);await Frames();viewport.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,Pressed=false,ButtonIndex=MouseButton.Left},true);await Frames();Check(worldClicks==1,"real_pointer_over_target_display_passes_to_world");
   hud.PresentTarget(NewConfiguredTargetHudProjection.FromConfirmed(owner,selected,entity,health with{Hp=0},true,true,false));Check(!target.Visible&&label.Text==""&&hpText.Text==""&&hpFill.Fill==0,"dead_target_clears_samples_and_bar");
   hud.PresentTarget(value);hud.Present(false,null,null,false,false);hud.PresentTarget(value);Check(!target.IsVisibleInTree()&&label.Text==""&&hpText.Text=="","hidden_world_or_modal_retires_target_display");
   hud.QueueFree();await Frames();File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Actual native target HUD + controlled projection guards; not Main/TCP/Windows/raster"}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);if(output!="")File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="FAIL",checks,error=e.ToString()}));GetTree().Quit(1);}
 }
}
