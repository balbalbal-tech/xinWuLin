using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared.ConfiguredWorld;
using System.Collections.Immutable;
public partial class InventoryDetailsHarness:Node
{
 NewConfiguredSourceInventoryView view=null!;readonly NewConfiguredInventoryReadClientState state=new();
 NewInventoryClientOwner? owner=new(new object(),1,1,new("confirmed-character",10,25,1,2));
 int checks,requests,closes;string path="";byte[] bytes=[];
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.Size=new(1920,1080);var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);
   view.Configure(state,()=>owner,()=>requests++,()=>closes++);Confirm();view.Open();await Frames();
   Check(view.IsVisibleInTree()&&Texts().Contains("unknown-item-00")&&Texts().Contains("13"),"original bag shows confirmed unknown-key rows without invented item identity");
   var bag=Nodes(view).OfType<SourcePrefabView>().Single();Check(bag.SourcePath=="Assets/Resources/RoleBagForm.prefab"&&bag.Object("$MainBagForm?")!.IsVisibleInTree(),"actual original bag subtree mounted");
   path=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacyItemTips.json");bytes=System.IO.File.ReadAllBytes(path);System.IO.File.Delete(path);
   await Click(Find<Button>("ReadonlyItemDetails0")!);
   Check(Nodes(view).OfType<SourcePrefabView>().Count()==1&&!view.DetailOpen,"missing detail JSON does not leave an untracked original-form root");
   Check(state.Status=="Confirmed"&&state.Display(owner)!.Entries.Length==13&&view.Visible&&bag.Visible,"local detail failure preserves admitted inventory and visible bag");
   Check(Texts().Contains("详情资源不可用"),"detail resource failure remains visible after render frames");
   await Click(Find<Button>("ReadonlyItemDetails0")!);Check(Nodes(view).OfType<SourcePrefabView>().Count()==1,"repeated missing-resource clicks allocate no orphan roots");
   System.IO.File.WriteAllText(path,"{");await Click(Find<Button>("ReadonlyItemDetails0")!);
   Check(!view.DetailOpen&&Nodes(view).OfType<SourcePrefabView>().Count()==1&&Texts().Contains("详情资源不可用"),"syntactically broken detail JSON remains local before native allocation");
   System.IO.File.WriteAllBytes(path,bytes);await Click(Find<Button>("ReadonlyItemDetails0")!);
   Check(view.DetailOpen&&!bag.Visible,"same-session resource restore allows actual item-row click to open original tips");
   var detail=Nodes(view).OfType<SourcePrefabView>().Single(v=>v!=bag);Check(detail.SourcePath.Contains("ItemTips")&&Texts().Contains("未接入"),"original tips retains explicit read-only unknown item provenance");
   await Click(Find<Button>("ReadonlyItemDetailsBack")!);Check(!view.DetailOpen&&bag.Visible&&state.IsOpen&&!Texts().Contains("详情资源不可用"),"original close returns to same confirmed bag without obsolete error");
   var next=Nodes(view).OfType<Button>().Single(b=>b.Text=="下一页");await Click(next);Check(Texts().Contains("第 2/2 页"),"actual next-page control still works");
   await Click(Find<Button>("ReadonlyItemDetails0")!);Check(view.DetailOpen,"second page item opens original details");
   owner=owner! with{ReceiveGeneration=2};view.Render();Check(!state.IsOpen&&!view.Visible&&!view.DetailOpen,"owner replacement retires bag and detail rather than retaining data");
   Confirm();view.Open();await Frames();var stale=Find<Button>("ReadonlyItemDetails0")!;System.IO.File.Delete(path);owner=owner! with{ReceiveGeneration=3};stale.EmitSignal(Button.SignalName.Pressed);view.Render();
   Check(!state.IsOpen&&!view.DetailOpen&&Nodes(view).OfType<SourcePrefabView>().Count()==1,"changed-owner click plus missing resource cannot allocate or show old inventory");
   Confirm();view.Open();await Frames();var request=state.Refresh(owner!)!;bool protocolRejected=false;
   var invalid=new NewInventoryReadReply(1,NewConfiguredInventoryRead.Mode,request.RequestId,request.Owner with{CharacterId="wrong-character"},"Rejected","not_ready");
   try{state.Receive(new(owner!.Transport,owner.LocalGeneration,owner.ReceiveGeneration),owner,true,NewConfiguredInventoryRead.EncodeReply(invalid));}catch(InvalidDataException){protocolRejected=true;}
   view.Render();Check(protocolRejected&&state.Status=="Faulted"&&!view.Visible,"invalid server owner plus missing local resource still rejects and retires model");
   System.IO.File.WriteAllBytes(path,bytes);Confirm();view.Open();await Frames();
   Check(!Texts().Contains("详情资源不可用"),"new admitted session does not inherit prior detail resource notice");
   await Click(bag.At<Button>("$MainBagForm?/topRightBtns/$CloseBtn")!);
   Check(!view.Visible&&!state.IsOpen&&!view.DetailOpen&&closes==1,"original bag close retires modal and confirmed model");
   Check(requests==0,"detail and paging issue no read request or gameplay action");
   await Frames();GD.Print($"PASS TOTAL {checks} ORIGINAL_INVENTORY_DETAILS");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
  finally{if(path.Length>0&&bytes.Length>0)System.IO.File.WriteAllBytes(path,bytes);}
 }
 void Confirm()
 {
  state.Activate(owner!,NewConfiguredInventoryRead.Mode);var r=state.Refresh(owner!)!;
  var rows=Enumerable.Range(0,13).Select(i=>new NewInventoryReadRow("unknown-item-"+i.ToString("D2"),i+1)).ToImmutableArray();
  var s=owner!.Source;var scope=new NewInventoryReadScope(s.CharacterId,s.ConnectionGeneration,s.MapId,s.MapEpoch,s.WorldRevision,1,new string('a',64),NewConfiguredInventoryRead.InventorySha256(rows));
  var reply=new NewInventoryReadReply(1,NewConfiguredInventoryRead.Mode,r.RequestId,r.Owner,"Page","ok",scope,new(13,0,1,rows));
  state.Receive(new(owner.Transport,owner.LocalGeneration,owner.ReceiveGeneration),owner,true,NewConfiguredInventoryRead.EncodeReply(reply));
 }
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var child in n.GetChildren())foreach(var x in Nodes(child))yield return x;}
 T? Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().FirstOrDefault(n=>n.Name==name);
 string Texts()=>string.Join("\n",Nodes(view).OfType<Label>().Where(n=>n.IsVisibleInTree()).Select(n=>n.Text));
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Click(Button b){var p=b.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 void Check(bool ok,string m){if(!ok)throw new Exception("FAIL "+m);checks++;GD.Print("PASS "+checks+" "+m);}
}
