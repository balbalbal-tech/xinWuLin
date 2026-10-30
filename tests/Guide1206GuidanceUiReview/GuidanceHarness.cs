using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
public partial class GuidanceHarness:Node
{
 readonly List<object> measurements=[];int checks;
 sealed class Tracker:INewSourceTaskTrackerAdapter{public NewSourceTaskTrackerSnapshot? Current{get;set;}public bool IsCurrent(NewSourceTaskTrackerSnapshot s)=>ReferenceEquals(Current,s);public bool CanInspect(NewSourceTaskTrackerSnapshot s)=>IsCurrent(s);public void RequestInspect(NewSourceTaskTrackerSnapshot s){}}
 void Check(bool x,string s){if(!x)throw new Exception(s);GD.Print("PASS "+(++checks)+" "+s);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
 static NewConfiguredEntityState Actor(NewTalkFamilyDisplayNpc n)=>new(new(n.EntityId,n.SpawnId,n.MapId,n.PrototypeId,0,n.Name,"Npc",n.X,n.Y,n.Z,n.Heading,"exact source fixture",false,null,null,null,null,"creature_spawn",n.SourceSha256),1,true);
 public override async void _Ready()
 {
  try
  {
   string config=System.Environment.GetEnvironmentVariable("JX2_GUIDE1206_QA_CONFIG")!;var binding=NewGuide1206BindingInput.Compile(File.ReadAllBytes(config+"/ordinary-guide1206-source-deployment.v1.json"),File.ReadAllBytes(config+"/npc-readonly-source.v1.json.gz"),File.ReadAllBytes(config+"/talk-family-source-dialogue.v1.json"),File.ReadAllBytes(config+"/talk-kill-source-dialogue.v1.json"));var d=binding.GuideDefinitions.Single();
   var pub=Actor(d.Publisher);var verifier=Actor(d.Verifier);var actors=new Dictionary<uint,NewConfiguredEntityState>{{pub.Entity.EntityId,pub},{verifier.Entity.EntityId,verifier}};NewGuide1206ClientContext context=null!;var sent=new List<NewGuide1206Request>();var coordinator=new NewGuide1206ClientCoordinator(()=>context,id=>actors.GetValueOrDefault(id),sent.Add);var tracker=new Tracker();coordinator.InspectionConfirmed+=(r,n)=>tracker.Current=r;
   var canvas=new CanvasLayer();AddChild(canvas);var task=new NewSourceTaskFormView();canvas.AddChild(task);var track=new NewSourceTaskTrackerView();canvas.AddChild(track);GetTree().Root.Size=new(1440,900);
   foreach(string phase in new[]{"Active","Ready"})
   {
    var npc=phase=="Active"?pub:verifier;context=new(new object(),1,"layout-owner",1,new(1,10001,1,1,npc.Entity.X,npc.Entity.Z),true);coordinator.Bind(binding,true,binding.Identity);coordinator.Activate(1206,npc);var request=sent.Last();
    coordinator.Receive(new(1,NewConfiguredGuide1206.Mode,binding.Identity,1206,request.RequestId,phase=="Ready"?"Capability":"Snapshot","ok",request.Scope with{RootRevision=10,RootSha256=new string('a',64)},new(1206,phase,phase=="Ready"?1:0,270,270,1,2,""),phase=="Ready"?new(1206,"Submit",new string('b',64),10000):null));
    Check(coordinator.Current is not null&&tracker.Current is not null,"actual candidate adapter exports admitted "+phase+" task and tracker");task.Show(coordinator);track.Show(tracker);for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
    var body=Nodes(track).OfType<Label>().Single(l=>l.Text.StartsWith("上次核验 · 非实时进度"));var font=body.GetThemeFont("font");int size=body.GetThemeFontSize("font_size");
    var condition=Nodes(task).OfType<RichTextLabel>().Single(l=>l.Name=="NewSourceTaskCondition");var scroll=Nodes(task).OfType<SourceScrollRegion>().Single(n=>n.Name=="NewSourceTaskTextScroll");
    string objective=tracker.Current!.ConfirmedObjective;string semantics="点击仅回访";int index=objective.IndexOf(semantics,StringComparison.Ordinal);string prefix=index<0?objective:objective[..index];float noWrapWidth=font.GetStringSize(prefix,HorizontalAlignment.Left,-1,size).X;
    float lineHeight=font.GetHeight(size);var wrapped=font.GetMultilineStringSize(body.Text,HorizontalAlignment.Left,body.Size.X,size);var semanticWrapped=font.GetMultilineStringSize("上次核验 · 非实时进度\n"+prefix,HorizontalAlignment.Left,body.Size.X,size);
    measurements.Add(new{phase,font=font.ResourcePath,fontDataSha256=font is FontFile ff?Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(ff.Data)).ToLowerInvariant():"non-file",size,bodySize=body.Size.ToString(),body.AutowrapMode,body.ClipText,lineHeight,totalWrappedHeight=wrapped.Y,semanticsPrefixWidth=noWrapWidth,semanticsStartWrappedHeight=semanticWrapped.Y,semanticsFullyVisibleConservative=index>=0&&semanticWrapped.Y+lineHeight<=body.Size.Y,objective,tooltip=body.TooltipText,conditionSize=condition.Size.ToString(),conditionContentHeight=condition.GetContentHeight(),conditionContentWidth=condition.GetContentWidth(),conditionText=condition.GetParsedText(),scrollPresent=scroll is not null,scrollMaximum=scroll!.Maximum});
    if(System.Environment.GetEnvironmentVariable("JX2_REQUIRE_VISIBLE")=="1")
    {
     string visiblePrefix=string.Join("\n",body.Text.Split('\n').Take(3));var bounds=font.GetMultilineStringSize(visiblePrefix,HorizontalAlignment.Left,body.Size.X,size);
     Check(objective.StartsWith("点击仅回访NPC："+npc.Entity.Name+"\n非地点导航，不自动接取或提交。",StringComparison.Ordinal),"visible prefix states exact NPC and no landmark navigation/no auto mutation "+phase);
     Check(bounds.Y<=body.Size.Y&&body.Text.Split('\n').Take(3).All(line=>font.GetStringSize(line,HorizontalAlignment.Left,-1,size).X<=body.Size.X),"complete three-line meaningful prefix fits original520x132 source-font geometry "+phase);
     measurements.Add(new{phase,visiblePrefix,visiblePrefixHeight=bounds.Y,sourceBodyHeight=body.Size.Y});
    }
    task.Hide();track.Show();var hoverAt=body.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=hoverAt,GlobalPosition=hoverAt},true);for(int frame=0;frame<3;frame++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);var hovered=GetViewport().GuiGetHoveredControl();
    measurements.Add(new{phase,bodyMouseFilter=body.MouseFilter.ToString(),hovered=hovered?.Name.ToString(),hoveredTooltip=hovered?.TooltipText,bodyTooltipReachable=ReferenceEquals(hovered,body)});
    Check(hovered is Button&&hovered.TooltipText.Contains("仅核验任务进度")&&hovered.TooltipText.Contains("不会自动接取、提交或发奖"),"actual hover row tooltip honestly states readonly NPC revisit semantics "+phase);task.Show();
    Check(body.TooltipText==objective&&objective.Contains(npc.Entity.Name),"tracker tooltip preserves complete source objective and actual inspected NPC "+phase);
    Check(condition.GetParsedText().Contains(d.Target.X.ToString("R",System.Globalization.CultureInfo.InvariantCulture))&&condition.GetParsedText().Contains(d.Target.Z.ToString("R",System.Globalization.CultureInfo.InvariantCulture)),"original TaskForm retains exact invariant source coordinates "+phase);
    Check(condition.GetContentHeight()<=condition.Size.Y+2,"expanded original TaskForm condition does not clip its own content "+phase);
    track.Hide();Check(scroll is not null&&scroll.Maximum>0,"long original task text has source scroll extent "+phase);float startOffset=scroll!.Offset;
    for(int wheel=0;wheel<30&&!scroll.AtBottom;wheel++)
    {
     var at=scroll.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.WheelDown,Pressed=true},true);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.WheelDown,Pressed=false},true);
    }
    Check(scroll.AtBottom&&scroll.Offset>startOffset,"actual wheel input reaches end of source task condition/reward text "+phase);track.Show();
    Check(Nodes(task).OfType<Button>().Any(b=>b.Name=="NewSourceTaskAction"&&b.IsVisibleInTree()&&!b.Disabled),"original task action remains present and enabled "+phase);
   }
   File.WriteAllText(ProjectSettings.GlobalizePath("res://measurements.json"),JsonSerializer.Serialize(new{checks,measurements,classification="actual original Godot controls/source-font geometry; synthetic admitted replies; no GPU screenshot claim"},new JsonSerializerOptions{WriteIndented=true}));GD.Print("PASS TOTAL "+checks+" GUIDANCE_ORIGINAL_GEOMETRY");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}
