using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
public partial class QuestResourceHarness:Node
{
 private NewConfiguredQuest1201Client client=null!;
 private readonly NewConfiguredWorldPosition position=new(1,1000001,10,20,0,0);
 private readonly List<(ushort Code,NewConfiguredQuest1201Request Request)> sent=[];
 private readonly List<string> messages=[];
 private NewConfiguredQuest1201Scope scope=null!;
 private int checks,clicks,token;
 private static string H(char c)=>new(c,64);
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.Size=new(1920,1080);var canvas=new CanvasLayer();AddChild(canvas);
   var reconnect=new Button{Text="Reconnect",Position=new(1500,20),Size=new(200,50)};canvas.AddChild(reconnect);reconnect.Pressed+=()=>clicks++;
   client=new();canvas.AddChild(client);client.Configure((c,r)=>{sent.Add((c,r));return Task.CompletedTask;},()=>position,messages.Add);await Frames();
   // Only private fixture assets are temporarily changed; originals in repository remain untouched.
   foreach(string kind in new[]{"missing-task-texture","malformed-task-json","missing-task-control"})
   {
    string relative=kind=="missing-task-texture"?"UI_BG_9edae7ec1a.png":"LegacyTaskForm.json";
    string path=ProjectSettings.GlobalizePath("res://assets/ui/source/"+relative);byte[] original=System.IO.File.ReadAllBytes(path);
    var reply=Snapshot();Exception? escaped=null;
    try
    {
     if(kind=="missing-task-texture")System.IO.File.Move(path,path+".held");
     else if(kind=="malformed-task-json")System.IO.File.WriteAllText(path,"{");
     else System.IO.File.WriteAllText(path,System.Text.Encoding.UTF8.GetString(original).Replace("$helpBtn","$missingHelp"));
     try{client.Receive(reply);}catch(Exception e){escaped=e;}
    }
    finally{if(System.IO.File.Exists(path+".held"))System.IO.File.Move(path+".held",path);else System.IO.File.WriteAllBytes(path,original);}
    Check(escaped is null,kind+" must not escape to Main packet rejection/ClearWorld: "+escaped?.Message);
    await Frames();Check(!client.IsOpen&&client.GetChildren().OfType<Control>().All(c=>c.MouseFilter==Control.MouseFilterEnum.Ignore),kind+" retires local UI and mouse blockers");
    Check(sent[^1].Code==NewConfiguredQuest1201Protocol.Cancel,kind+" sends cancellation only");
    int before=sent.Count;client.Receive(reply);Check(sent.Count==before&&!client.IsOpen,kind+" late snapshot cannot reopen");
    int clicksBefore=clicks;await Click(reconnect);Check(clicks==clicksBefore+1,kind+" reconnect remains pointer reachable");
    client.Receive(Snapshot());await Frames();Check(client.IsOpen&&Find<Button>("NewQuest1201BeginTalk") is not null,kind+" explicit fresh interaction works after asset restored");client.Invalidate();await Frames();
   }
   client.Receive(Snapshot());await Frames();await Click(Find<Button>("NewQuest1201BeginTalk")!);
   Check(sent[^1].Code==NewConfiguredQuest1201Protocol.BeginTalk,"real authored button issues pending BeginTalk before resource failure");
   var page=Page(sent[^1].Request);string dialogue=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacyDialogueForm.json");System.IO.File.Move(dialogue,dialogue+".held");Exception? pageError=null;
   try{try{client.Receive(page);}catch(Exception e){pageError=e;}}finally{System.IO.File.Move(dialogue+".held",dialogue);}
   Check(pageError is null,"missing dialogue must not escape to Main world failure");await Frames();Check(!client.IsOpen,"missing dialogue closes and invalidates capability");
   Check(sent.All(x=>x.Code!=NewConfiguredQuest1201Protocol.Acknowledge&&x.Code!=NewConfiguredQuest1201Protocol.Execute),"resource failures never ACK execute or grant progress");
   int count=sent.Count;client.Receive(page);Check(count==sent.Count&&!client.IsOpen,"late page remains retired");
   var invalid=Snapshot() with{Mode="invalid"};bool rejected=false;try{client.Receive(invalid);}catch(InvalidDataException){rejected=true;}Check(rejected,"invalid server profile still escapes fail closed");client.Invalidate();
   invalid=Snapshot();invalid=invalid with{Scope=invalid.Scope! with{EntityId=999}};rejected=false;try{client.Receive(invalid);}catch(InvalidDataException){rejected=true;}Check(rejected,"wrong server entity still escapes fail closed");client.Invalidate();
   invalid=Snapshot();invalid=invalid with{Snapshot=invalid.Snapshot! with{Capability=new("BeginTalk","bad",30)}};rejected=false;try{client.Receive(invalid);}catch(InvalidDataException){rejected=true;}Check(rejected,"invalid server capability still escapes fail closed");client.Invalidate();
   client.Receive(Snapshot());await Frames();await Click(Find<Button>("NewQuest1201BeginTalk")!);Check(sent[^1].Code==NewConfiguredQuest1201Protocol.BeginTalk,"fresh unique capability issues second BeginTalk for invalid-page test");var invalidPage=Page(sent[^1].Request);invalidPage=invalidPage with{Page=invalidPage.Page! with{SourceText="not source dialogue"}};rejected=false;try{client.Receive(invalidPage);}catch(InvalidDataException){rejected=true;}Check(rejected,"invalid server dialogue source still escapes fail closed");client.Invalidate();
   foreach(string invalidKind in new[]{"checkpoint","receipt"})
   {
    invalid=Snapshot();
    invalid=invalidKind=="checkpoint"?invalid with{Scope=invalid.Scope! with{CheckpointSha256=H('z')}}:
     invalid with{Snapshot=invalid.Snapshot! with{Receipt=new("Accept",99,H('e'),H('f'),0,0,true)}};
    string png=ProjectSettings.GlobalizePath("res://assets/ui/source/UI_BG_9edae7ec1a.png");System.IO.File.Move(png,png+".held");rejected=false;
    try{try{client.Receive(invalid);}catch(InvalidDataException){rejected=true;}}finally{System.IO.File.Move(png+".held",png);}
    Check(rejected,"missing asset cannot hide invalid server "+invalidKind);client.Invalidate();
   }
   Check(messages.Any(m=>m.Contains("界面资源")),"resource failure reports repairable local UI status");
   GD.Print($"PASS {checks} local quest resource boundary checks; original widgets and private fixture faults, synthetic server DTOs, no TCP/Main/GPU claim.");GetTree().Quit(0);
  }catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
 }
 private NewConfiguredQuest1201Result Snapshot()
 {
  var entity=new NewConfiguredEntityState(new(100013420,13420,1,1002,1001,"原NPC","Npc",0,0,0,0,"test",false,null,null,null,null,"NPC",NewQuest1201ViewSource.VerifierRecordSha256),1,true);
  client.Activate(entity,position);var r=sent[^1].Request;
  scope=new(H('a')[..32],1,r.ClientMapId,r.MapEpoch,r.WorldRevision,r.EntityId,r.SourceSpawnId,r.PrototypeId,r.Generation,NewQuest1201ViewSource.VerifierRecordSha256,1,H('c'));
  return new(1,r.RequestId,NewConfiguredQuest1201Protocol.Mode,NewConfiguredQuest1201Protocol.PolicySha256,1201,"Snapshot","ok",scope,new("Active",0,0,new("BeginTalk",(++token).ToString("x64"),30),null));
 }
 private NewConfiguredQuest1201Result Page(NewConfiguredQuest1201Request r)=>new(1,r.RequestId,NewConfiguredQuest1201Protocol.Mode,NewConfiguredQuest1201Protocol.PolicySha256,1201,"PageIssued","ok",scope,null,new(Guid.NewGuid().ToString("N"),1201200,1201200,0,1,NewQuest1201ConditionModel.SourceText,NewQuest1201ConditionModel.SourceTextSha256,Guid.NewGuid().ToString("N")+"abcdefghijk",DateTimeOffset.UtcNow.AddSeconds(20)));
 private T? Find<T>(string name)where T:Node=>Nodes(client).OfType<T>().FirstOrDefault(n=>n.Name==name);
 private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var child in n.GetChildren())foreach(var x in Nodes(child))yield return x;}
 private async Task Frames(int count=2){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 private async Task Click(Button b){var p=b.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 private void Check(bool ok,string text){checks++;if(!ok)throw new Exception("FAIL "+text);GD.Print("PASS "+text);}
}
