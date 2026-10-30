using Godot;
using Jianxia2.Client.UI;
public partial class CareerCreationHarness:Node
{
 sealed record Lease(int Value);
 sealed class Adapter:INewSourceCareerCreationAdapter
 {
  public NewCareerCreationSnapshot? Current{get;set;}
  public bool Valid=true,Allowed=true;public int Creates,Cancels,LastCareer;public string LastName="";
  public HashSet<NewCareerCreationSnapshot> Settled=new(ReferenceEqualityComparer.Instance);
  public bool IsCurrent(NewCareerCreationSnapshot s)=>Valid&&ReferenceEquals(Current,s);
  public bool CanCreate(NewCareerCreationSnapshot s,int c,string n)=>Allowed&&IsCurrent(s)&&c is 1 or 2;
  public void RequestCreate(NewCareerCreationSnapshot s,int c,string n){if(!CanCreate(s,c,n))throw new Exception("bad request");Creates++;LastCareer=c;LastName=n;}
  public bool HasDefinitiveOutcome(NewCareerCreationSnapshot s)=>Settled.Contains(s);
  public void CancelPresentation(NewCareerCreationSnapshot s)=>Cancels++;
 }
 NewSourceCareerCreationView view=null!;int checks;
 void Check(bool ok,string name){if(!ok)throw new Exception("FAIL "+name);GD.Print("PASS "+(++checks)+" "+name);}
 NewCareerCreationSnapshot Snap(object? owner=null,long rev=1,NewCareerCreationPhase phase=NewCareerCreationPhase.Ready)=>new(owner??new(),rev,phase,"组件测试：创建结果须服务器确认；尚未接默认登录",NewNamedCharacterNamePolicy.Id);
 public override async void _Ready()
 {
  try{
   string? Result(Func<string,string> validate,string value){try{return "OK:"+validate(value);}catch(InvalidDataException e){return e.Message;}}
   var cases=new[]{"新侠客","A","0","A 1","é","𐐀侠客2",string.Concat(Enumerable.Repeat("𐐀",16)),new string('甲',16),"", " ","  A","A ","A  B","A\tB","A\nB","A\0B","a\u0301","\u0301","😀","A-B","A_B","A\u200DB","A\u200BB","A\u00A0B","A\ud800","\udc00A",string.Concat(Enumerable.Repeat("𐐀",17)),new string('甲',17),new string('甲',16)+"!","!"+new string('甲',17),"A\u200EB","１２３","𝟠","𐐨","甲乙 丙丁"};
   Check(NewNamedCharacterNamePolicy.Id==XinWuLin.NewQuest1201.QuestModel.FreshNamedCharacterPolicyId,"client named identity matches actual frozen Store policy");
   foreach(var name in cases){var client=Result(NewNamedCharacterNamePolicy.Validate,name);var store=Result(XinWuLin.NewQuest1201.QuestModel.ValidateFreshCharacterName,name);Check(client==store,"actual Store validator exact acceptance/raw/error-order differential "+Convert.ToHexString(System.Text.Encoding.Unicode.GetBytes(name)));}
   var layer=new CanvasLayer();AddChild(layer);view=new();layer.AddChild(view);var a=new Adapter{Current=Snap()};view.Show(a);await Frames();
   Check(Nodes(view).OfType<SourcePrefabView>().Single().SourcePath=="Assets/Resources/RoleCreatorForm.prefab","original retained RoleCreatorForm controls");
   Check(Nodes(view).OfType<Button>().Count(b=>b.Name.ToString().StartsWith("SourceCareerChoice"))==2,"only explicit supported careers1/2, no hidden all-career action");
   foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(1920,1080),new Vector2I(2560,1440)}){GetTree().Root.Size=size;await Frames();Check(new Rect2(Vector2.Zero,size).Encloses(B("SourceCareerCreate").GetGlobalRect())&&new Rect2(Vector2.Zero,size).Encloses(B("SourceCareerBack").GetGlobalRect()),"create/back visible at "+size);}
   Check(a.Creates==0,"show/resize never creates or joins");await Click(B("SourceCareerChoice2"));Input().Text="  新角色乙  ";await Frames();Check(B("SourceCareerCreate").Disabled&&Input().Text=="  新角色乙  "&&Feedback().Contains("fresh_character_name_whitespace"),"original input preserves raw spaces and shows precise error without Trim");Input().Text="a\u0301";await Frames();Check(B("SourceCareerCreate").Disabled&&Input().Text=="a\u0301"&&Feedback().Contains("fresh_character_name_requires_nfc_no_automatic_rename"),"original input shows NFC rejection without silently normalizing");Input().Text=string.Concat(Enumerable.Repeat("𐐀",16));await Frames();Check(!B("SourceCareerCreate").Disabled&&Input().Text.Length==32,"sixteen supplementary scalars accepted despite32 UTF16 units");Input().Text=string.Concat(Enumerable.Repeat("𐐀",17));await Frames();Check(B("SourceCareerCreate").Disabled&&Input().Text.Length==34&&Feedback().Contains("fresh_character_name_scalar_length_1_16"),"seventeen scalars rejected explicitly without old32unit truncation");Input().Text="😀";await Frames();Check(B("SourceCareerCreate").Disabled&&Feedback().Contains("fresh_character_name_letters_digits_internal_space_only"),"emoji rejected with exact policy error in original label");Input().Text="";Input().GrabFocus();foreach(uint rune in new uint[]{0x10400,0x4fa0,0x5ba2,0x32}){GetViewport().PushInput(new InputEventKey{Unicode=rune,Pressed=true},true);GetViewport().PushInput(new InputEventKey{Unicode=rune,Pressed=false},true);await Frames();}Check(Input().Text=="𐐀侠客2","original input accepts supplementary-plane letter through real key events");await Click(B("SourceCareerCreate"));Check(a.Creates==1&&a.LastCareer==2&&a.LastName=="𐐀侠客2","real original create passes exact valid raw Unicode name");
   B("SourceCareerCreate").EmitSignal(Godot.Button.SignalName.Pressed);Check(a.Creates==1&&B("SourceCareerCreate").Disabled,"duplicate create blocked");
   var first=a.Current!;view.Clear();view.Show(a);await Frames();Check(B("SourceCareerCreate").Disabled,"same issued snapshot cannot retry after close");
   a.Current=Snap(first.DisplayOwner,2);view.Show(a);await Frames();Check(B("SourceCareerCreate").Disabled,"new ready snapshot cannot erase old unknown creation");
   a.Settled.Add(first);await Frames();Check(!B("SourceCareerCreate").Disabled,"exact old definitive receipt permits fresh controller admission");
   var old=B("SourceCareerCreate");var b=new Adapter{Current=Snap()};view.Show(b);old.EmitSignal(Godot.Button.SignalName.Pressed);await Frames();Check(a.Creates==1&&b.Creates==0,"old presentation callback retired before queued free");
   Input().Text="  ";await Frames();Check(B("SourceCareerCreate").Disabled,"blank name blocked locally");Input().Text="合法名称";await Frames();Check(!B("SourceCareerCreate").Disabled,"valid name restores readiness without request");
   b.Allowed=false;await Frames();B("SourceCareerCreate").EmitSignal(Godot.Button.SignalName.Pressed);Check(b.Creates==0&&B("SourceCareerCreate").Disabled,"controller denial cannot be overridden by view");b.Allowed=true;
   var wait=Snap(b.Current!.DisplayOwner,3,NewCareerCreationPhase.Waiting);b.Current=wait;view.Show(b);await Frames();Check(B("SourceCareerCreate").Disabled&&!Input().Editable,"server waiting snapshot disables edits and execution");b.Current=Snap(wait.DisplayOwner,4);view.Show(b);await Frames();Check(B("SourceCareerCreate").Disabled,"direct waiting-to-ready replacement preserves unresolved request");b.Settled.Add(wait);await Frames();Check(!B("SourceCareerCreate").Disabled,"exact waiting result confirmed before ready usable");
   await Click(B("SourceCareerBack"));Check(b.Cancels==1&&b.Creates==0,"original back cancels presentation only");
   view.Show(b);await Frames();b.Valid=false;await Frames();Check(!Nodes(view).OfType<SourcePrefabView>().Any(),"account/connection retirement clears creation window");b.Valid=true;await Frames();Check(!Nodes(view).OfType<SourcePrefabView>().Any(),"restored local state cannot resurrect retired callback");
   var path=ProjectSettings.GlobalizePath("res://assets/ui/source/LegacySupportedCareerCreator.json");var bytes=System.IO.File.ReadAllBytes(path);try{System.IO.File.Delete(path);var invalid=new Adapter{Current=Snap() with{DisplayRevision=-1}};bool model=false;try{view.Show(invalid);}catch(InvalidDataException e){model=e.Message=="source_career_snapshot";}Check(model,"invalid owner model rejected before missing local resource");bool typed=false;try{view.Show(b);}catch(NewSourceCareerCreationResourceException){typed=true;}Check(typed&&!Nodes(view).OfType<SourcePrefabView>().Any(),"missing asset typed local failure leaves no source nodes");}finally{System.IO.File.WriteAllBytes(path,bytes);}
   view.Show(b);await Frames();Check(!B("SourceCareerCreate").Disabled,"restored original resources usable after local failure");await Click(B("SourceCareerChoice1"));await Click(B("SourceCareerCreate"));Check(b.Creates==1&&b.LastCareer==1,"real default career1 creation callback remains supported");await Click(B("SourceCareerBack"));view.Show(b);await Frames();Check(B("SourceCareerCreate").Disabled&&b.Cancels==2&&b.Creates==1,"back after sent creation does not cancel or unlock its unknown result");var c=new Adapter{Current=Snap(new Lease(7))};view.Show(c);await Frames();await Click(B("SourceCareerCreate"));Check(c.Creates==1,"first opaque lease owns an unresolved creation");var d=new Adapter{Current=Snap(new Lease(7))};view.Show(d);await Frames();Check(!B("SourceCareerCreate").Disabled,"equal-value but distinct opaque lease is not old owner identity");view.Show(c);await Frames();Check(B("SourceCareerCreate").Disabled,"returning to exact old lease still preserves its unresolved request");view.Show(b);await Frames();var exit=B("SourceCareerCreate");layer.RemoveChild(view);exit.EmitSignal(Godot.Button.SignalName.Pressed);Check(b.Creates==1,"exit retires callback before queued free");view.Free();await Frames();GD.Print($"PASS TOTAL {checks} ORIGINAL_NAMED_CAREER_COMPONENT_ONLY; no public RPC/root creation");GetTree().Quit();
  }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 Button B(string name)=>Nodes(view).OfType<Button>().Single(b=>b.Name==name);
 string Feedback()=>Nodes(view).OfType<SourcePrefabView>().Single().Component<Label>("$miaosu")!.Text;
 LineEdit Input()=>Nodes(view).OfType<LineEdit>().Single();
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Click(Button b){var p=b.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
}
