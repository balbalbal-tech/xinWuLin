using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
public partial class Probe:Node
{
 int checks,requests;ConfiguredWorldMapView map=null!;
 void Check(bool yes,string why){checks++;if(!yes)throw new Exception(why);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var p in Nodes(c))yield return p;}
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 void Click(Button button)
 {
  var p=button.GetGlobalRect().GetCenter();Check(button.IsVisibleInTree()&&!button.Disabled&&GetViewport().GetVisibleRect().HasPoint(p),"actual visible source button");
  GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);
  GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);
  GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);
 }
 static NewTalkFamilyBindingInput Load()
 {
  string config="/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/config/new-configured-world";
  return NewGuide1206BindingInput.Compile(File.ReadAllBytes(Path.Combine(config,"ordinary-guide1206-1209-source-deployment.v2.json")),
   File.ReadAllBytes(Path.Combine(config,"npc-readonly-source.v1.json.gz")),File.ReadAllBytes(Path.Combine(config,"talk-family-source-dialogue.v1.json")),
   File.ReadAllBytes(Path.Combine(config,"talk-kill-source-dialogue.v1.json"))).FourTaskPresentation.TalkInput;
 }
 public override async void _Ready(){try{
  GD.Print("RETRY640_STAGE probe-enter");
  string module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/WorldMapRuntimePointNative");
  using var pe=new PEReader(File.OpenRead(module+".dll"));var md=pe.GetMetadataReader();
  Check(GetType().Assembly.ManifestModule.ModuleVersionId==md.GetGuid(md.GetModuleDefinition().Mvid),"loaded probe PE");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();
  var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  using var pins=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://source-pins.json")));
  foreach(var p in pins.RootElement.EnumerateObject())Check(docs.Any(d=>d.Path==p.Name&&d.Hash==p.Value.GetString()),"PDB source "+p.Name);
  using var deps=JsonDocument.Parse(File.ReadAllText(ProjectSettings.GlobalizePath("res://dependency-pins.json")));
  string shared=deps.RootElement.EnumerateObject().Single(x=>x.Name.EndsWith(".dll")).Name;
  using var spe=new PEReader(File.OpenRead(shared));var smd=spe.GetMetadataReader();
  Check(typeof(NewGuide1206BindingInput).Assembly.ManifestModule.ModuleVersionId==smd.GetGuid(smd.GetModuleDefinition().Mvid),"actual loaded pinned Shared identity");
  GD.Print("RETRY640_STAGE exact-dependencies-verified before-production-binding-compile");
  var binding=Load();
  GD.Print("RETRY640_STAGE production-binding-compile-complete");
  var faults=new[]{"transport","receive","local","server","character","career","binding","catalog","map","epoch","life","dead","lifeowner","unknown","move","command","travel","ready","journal","training","character-ui","inventory","npc","npcpending","manual","quest","quest1202","guide","talk","family","kill","published","ack","lease","hp"};
  var cases=new List<(int Width,int Career,string Phase,string Fault)>();
  foreach(int width in new[]{1280,960})foreach(int career in new[]{1,2,3})cases.Add((width,career,"positive",""));
  foreach(string fault in faults){if(fault!="life")cases.Add((1280,2,"before",fault));cases.Add((960,2,"deferred",fault));}
  int stageCase=0;
  foreach(var c in cases)
  {
   stageCase++;if(stageCase<=6||stageCase%10==0)GD.Print($"RETRY640_STAGE case-start {stageCase}/{cases.Count} width={c.Width} career={c.Career} phase={c.Phase} fault={c.Fault}");
   GetWindow().Size=new(c.Width,720);await Frames();var canvas=new CanvasLayer();AddChild(canvas);map=new();canvas.AddChild(map);
   map.PointWalkRequested+=_=>requests++;map.NpcWalkRequested+=_=>requests++;map.PortalWalkRequested+=_=>requests++;
   var source=NewFirstTaskSource.Read(binding,c.Career)!;Check(source is not null,"actual career source compiled");
   var row=new WorldMapCatalogNpc(source!.MapId,source.SpawnId,source.NpcName,source.X,source.Z,SourceNpc:true,EntityId:source.EntityId,PrototypeId:source.PrototypeId,SourceRecordSha256:source.NpcSourceSha256);
   var catalog=new WorldMapCatalog("first-source",[new(1,"新手村武林盟"),new(2,"成都")],[],[row]);map.SetCatalog(catalog);map.SetLocation(2,50,50,1);
   var main=new NewConfiguredWorldMain(map,catalog,binding,c.Career,canvas);await Frames();
   var button=Nodes(canvas).OfType<Button>().Single(x=>x.Name=="FirstTaskSourceMap");
   Check(main.InitialOwner&&main.OriginalClosedMapGates,"verbatim initial owner and closed-map gates pass");
   Check(button.Text.Contains(source.QuestId.ToString())&&button.TooltipText.Contains("不自动走近或传送"),"actual career button describes read-only exact location");
   if(c.Phase=="before")main.Fault(c.Fault);
   if(c.Phase=="deferred")map.OpenChanged+=opened=>{if(opened)Callable.From(()=>main.Fault(c.Fault)).CallDeferred();};
   map.OpenChanged+=opened=>{if(opened)main.Present();}; // Actual map open naturally hides the source HUD.
   Click(button);await Frames();
   bool highlight=Nodes(map).OfType<Control>().Any(n=>n.Name=="WorldMapEntityPointPreview"&&n.Visible);
   if(c.Phase=="positive")
   {
    Check(map.IsOpen&&!main.OriginalClosedMapGates&&!button.IsVisibleInTree(),"map open invalidates original UI gates and hides source HUD");
    Check(highlight,"independent owner gate still completes source location");
    Check(Nodes(map).OfType<LineEdit>().Single(n=>n.Name=="WorldMapEntitySearch").Text=="#13154","exact Xuanci spawn query");
    Check(Nodes(map).OfType<Label>().Single(n=>n.Name=="WorldMapSourcePointNotice").Text.Contains("少林方丈玄慈"),"actual named source-point API outcome");
    Check(main.Cancels==1&&main.Closes==1,"original explicit-entry cancellation retained once");
   }
   else if(c.Phase=="before")Check(!map.IsOpen&&!highlight,"first-click blocker rejects before map UI "+c.Fault);
   else Check(map.IsOpen&&!highlight,"deferred true owner/action blocker denies positioning "+c.Fault);
   Check(requests==0,"HUD to source point emits zero gameplay request");canvas.Free();await Frames();
  }
  GD.Print($"RETRY640_STAGE all-cases-complete checks={checks} requests={requests}");
  File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),JsonSerializer.Serialize(new{checks,requests,combinations=cases.Count,scope="actual HUD/Read/Main caller + verbatim gates + SourcePoint API; container/transport/life fixtures; not fullMain/socket/server"})+"\n");GetTree().Quit();
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
