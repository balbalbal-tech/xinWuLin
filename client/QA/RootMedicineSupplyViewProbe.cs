using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Reflection;
namespace Jianxia2.Client.QA;
// Actual original retained K controls, synthetic eligible views and callbacks.
// TCP separately verifies server-issued proof, expiry, grants and persistence.
public partial class RootMedicineSupplyViewProbe:Node
{
 private const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
 private int checks;
 private void Check(bool value,string label){if(!value)throw new InvalidDataException(label);checks++;GD.Print("MEDICINE_VIEW_UI_PASS "+label);}
 private static void Set(object value,string name,object x)=>value.GetType().GetField(name,Flags)!.SetValue(value,x);
 private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 private async Task Frames(int count=3){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 public override async void _Ready()
 {
  try
  {
   GetWindow().Size=new(960,600);GetWindow().ContentScaleSize=Vector2I.Zero;
   var ui=new GameUi{WantedEnvelopeProbeOnly=true,MouseFilter=Control.MouseFilterEnum.Ignore};AddChild(ui);ui.SetProcess(false);
   typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly",Flags)!.SetValue(ui,false);typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui,"adventure");ui.Theme=Ui.MakeTheme();Ui.Fill(ui);
   var page=new Control{MouseFilter=Control.MouseFilterEnum.Ignore};var modal=new Control{Visible=false,MouseFilter=Control.MouseFilterEnum.Stop};ui.AddChild(page);Ui.Fill(page);ui.AddChild(modal);Ui.Fill(modal);Set(ui,"_page",page);Set(ui,"_modal",modal);
   object owner=new(),hero=new();int reads=0,claims=0;
   var root=new MobileTumoDemoView(true,[],0,"",100,true,true,false,false,"",false,false,"",RootCombat:true,CurrentHp:100,CurrentMaxHp:105,CurrentMaxMp:110);
   var state=new MobileRootMedicineState{CharacterId=42,Generation=1,MovementSession=new('a',32),MapId=25,StateSequence=1,Revision=0,PlayerRevision=1,PositionRevision=1,Saved=true,CanSupply=true,Hp=100,MaxHp=105,Mp=100,MaxMp=110};
   RootMedicineSnapshot snapshot=new(MobileMedicineLoadState.Ready,state,false,"");
   void Observe()=>ui.ObserveMobileRootMedicine(owner,hero,owner,snapshot,!snapshot.Pending&&state.CanSupply,100,105,100,110,_=>false,()=>{claims++;snapshot=snapshot with{Pending=true,State=MobileMedicineLoadState.Loading};Observe();return true;},(_,_)=>false);
   ui.MobileTumoDemoRefreshRequested+=()=>{reads++;snapshot=snapshot with{Pending=true,State=MobileMedicineLoadState.Loading};Observe();};
   ui.ObserveMobileTumoDemo(owner,root);Observe();Check(ui.ToggleMobileTumoDemo(),"original K opens");await Frames();
   Button Claim()=>Nodes(ui).OfType<Button>().Single(x=>x.Name=="MobileRootMedicineSupply"&&!x.IsQueuedForDeletion());
   Check(reads==1&&claims==0&&Claim().Disabled,"explicit K refresh makes pending supply disabled, never grants");
   ui.CloseMobileTumoDemo();await Frames();Check(reads==1&&claims==0,"close does not read or grant");
   Check(ui.ToggleMobileTumoDemo(),"K reopen");await Frames();Check(reads==2&&claims==0&&Claim().Disabled,"each open emits only explicit read event");
   snapshot=new(MobileMedicineLoadState.Ready,state,false,"root_medicine_view_expired");Observe();await Frames();Check(Claim().TooltipText.Contains("重新打开K")&&Claim().TooltipText.Contains("过期"),"expiry has actionable refresh reason");
   snapshot=snapshot with{Error="root_medicine_view_required"};Observe();await Frames();Check(Claim().TooltipText.Contains("当前药品状态"),"unissued view has separate named reason");
   Check(!GameUi.RootMedicineReason("/private/error").Contains("/private"),"unknown error is sanitized");
   snapshot=new(MobileMedicineLoadState.Ready,state,false,"");Observe();await Frames();Check(!Claim().Disabled&&claims==0,"fresh confirmed eligibility enables one explicit claim");
   var button=Claim();var point=button.GetGlobalTransformWithCanvas()*(button.Size/2);Check(GetViewport().GetVisibleRect().HasPoint(point),"original claim visible");
   foreach(bool down in new[]{true,false}){GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=down,Position=point,GlobalPosition=point,ButtonMask=down?MouseButtonMask.Left:0},true);await Frames(1);}
   Check(claims==1&&button.Disabled,"actual pointer emits one claim then pending");button.EmitSignal(Button.SignalName.Pressed);Check(claims==1,"repeat click cannot grant twice");
   ui.CloseMobileTumoDemo();button.EmitSignal(Button.SignalName.Pressed);Check(claims==1,"closed captured button revoked");
   ui.QueueFree();await Frames();GD.Print("MEDICINE_VIEW_UI_FINALPASS "+checks);GetTree().Quit(0);
  }catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
 }
}
