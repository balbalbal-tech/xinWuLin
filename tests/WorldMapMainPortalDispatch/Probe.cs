using Godot;
using System.Reflection;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.UI;
using System.Text.Json;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
public partial class Probe:Node
{
 ConfiguredWorldMapView view=null!;int checks;readonly List<WorldMapPortalSelection> requests=[];
 void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var d in Nodes(c))yield return d;}
 T? Find<T>(string name)where T:Node=>Nodes(view).OfType<T>().FirstOrDefault(n=>n.Name==name);
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Click(Button b){for(Node? n=b.GetParent();n is not null;n=n.GetParent())if(n is ScrollContainer scroll){scroll.EnsureControlVisible(b);await Frames();}var p=b.GetGlobalRect().GetCenter();for(Node? n=b.GetParent();n is not null;n=n.GetParent())if(n is ScrollContainer scroll)Check(scroll.GetGlobalRect().HasPoint(p),"pointer inside ancestor scroll clip: "+b.Name);Check(b.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(p)&&!b.Disabled,"pointer target inside viewport and enabled: "+b.Name);GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 uint[] Order()=>Nodes(view).OfType<Button>().Where(b=>b.Name.ToString().StartsWith("WorldMapPortal_")).Select(b=>uint.Parse(b.Name.ToString()[15..])).ToArray();
 public override async void _Ready(){try{
  using var receipt=JsonDocument.Parse(System.IO.File.ReadAllText(ProjectSettings.GlobalizePath("res://receipt.json")));
  string module=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/Map518ClientMountAdmission");
  using var pe=new PEReader(System.IO.File.OpenRead(module+".dll"));var metadata=pe.GetMetadataReader();Check(typeof(Probe).Assembly.ManifestModule.ModuleVersionId==metadata.GetGuid(metadata.GetModuleDefinition().Mvid),"loaded module matches fresh compiled PE");
  using var pdb=MetadataReaderProvider.FromPortablePdbStream(System.IO.File.OpenRead(module+".pdb"));var reader=pdb.GetMetadataReader();var docs=reader.Documents.Select(h=>reader.GetDocument(h)).Select(d=>(Path:reader.GetString(d.Name).Replace('\\','/'),Hash:Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant())).ToArray();
  var cv=pe.ReadCodeViewDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView));Check(cv.Guid==new Guid(reader.DebugMetadataHeader!.Id.Take(16).ToArray()),"PDB belongs to fresh compiled PE");
  foreach(var row in receipt.RootElement.GetProperty("currentSources").EnumerateObject())Check(docs.Any(d=>d.Path.EndsWith("/"+row.Name)&&d.Hash==row.Value.GetString()),"current compiled source "+row.Name);
  Check(typeof(ConfiguredWorldMapView).Assembly==typeof(Probe).Assembly&&typeof(WorldMapCatalog).Assembly==typeof(Probe).Assembly,"actual view and catalog compiled together");
  GetTree().Root.Size=new(1920,1080);GetTree().Root.ContentScaleSize=new(1920,1080);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
  var canvas=new CanvasLayer();AddChild(canvas);view=new();canvas.AddChild(view);view.PortalWalkRequested+=r=>requests.Add(r);
  Check(typeof(GameConnection).Assembly==typeof(Probe).Assembly,"current GameConnection compiled in same source module");
  using var endpoint=JsonDocument.Parse(System.IO.File.ReadAllText(System.Environment.GetEnvironmentVariable("MAP_TCP_ENDPOINT")!));
  uint startMap=endpoint.RootElement.GetProperty("startMap").GetUInt32(),endMap=endpoint.RootElement.GetProperty("endMap").GetUInt32();
  Check((startMap==8&&endMap==25)||(startMap==22&&endMap==36)||(startMap==29&&endMap is 41 or 34)||(startMap==14&&endMap is 86 or 12 or 35)||(startMap==86&&endMap==93)||(startMap==12&&endMap==39)||(startMap==39&&endMap==41)||(startMap==67&&endMap is 134 or 4)||(startMap==3&&endMap is 4 or 2)||(startMap==9&&endMap==25)||(startMap==71&&endMap==37),"known independent original portal fixture");
  uint[] itinerary=endpoint.RootElement.GetProperty("itinerary").EnumerateArray().Select(x=>x.GetUInt32()).ToArray();
  Check(itinerary.SequenceEqual(new uint[]{startMap,endMap,startMap})||itinerary.SequenceEqual(new uint[]{3,2,3,4,3}),"explicit original itinerary only");
  var selectedMaps=itinerary.Distinct().Order().ToArray();
  using var connection=new GameConnection();Check(await connection.ConnectAsync("127.0.0.1",endpoint.RootElement.GetProperty("port").GetInt32()),"real GameConnection TCP connect");
  var main=new PortalMainFixture();AddChild(main);main.SetProcess(false);main.SetProcessInput(false);main.SetProcessUnhandledInput(false);
  var type=typeof(NewConfiguredWorldMain);Check(type.Assembly==typeof(Probe).Assembly,"actual current production Main source");
  void Set(string n,object? v)=>type.GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(main,v);
  object? Get(string n)=>type.GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(main);
  void Call(string n,params object[] a)=>type.GetMethod(n,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(main,a);
  var config=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(System.IO.File.ReadAllBytes(ProjectSettings.GlobalizePath("res://maps.json")),NewConfiguredWorldContract.Json)!;
  var options=new NewConfiguredWorldClientOptions("unused-config","unused-population","unused-token",1);
  var npcView=new NewConfiguredNpcReadView();var label=new Label();
  Set("configuration",config);Set("options",options);Set("worldMap",view);Set("connection",connection);Set("npcView",npcView);Set("status",label);
  view.PortalWalkRequested+=r=>Call("SelectPortal",r);
  var lease=connection.CaptureReceiveLease();int states=0,pages=0;long rosterEpoch=0;var portals=new Dictionary<string,NewConfiguredPortalStatus>();
  var deadline=DateTime.UtcNow.AddSeconds(30);
  async Task<Packet> Read(){while(DateTime.UtcNow<deadline){var status=connection.TakeIncoming(out var p,lease.Generation);if(status==ReceiveQueueStatus.Packet){
   if(p!.Opcode==NewConfiguredWorldContract.Roster){var page=JsonSerializer.Deserialize<NewConfiguredWorldRosterPage>(p.Payload,NewConfiguredWorldContract.Json)!;pages++;if(page.Page==0){portals.Clear();Check(page.PlayableMapIds.SequenceEqual(selectedMaps),"actual Host roster excludes518");}foreach(var row in page.Portals)portals[row.Portal.Key]=row;await connection.SendAsync(NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(page.MapEpoch,page.Page));if(page.Page==page.Pages-1)rosterEpoch=page.MapEpoch;}return p;
   }Check(status==ReceiveQueueStatus.Empty,"same receive owner remains live");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
   throw new TimeoutException("bounded actual Host response");}
  async Task<NewConfiguredWorldPosition> State(Func<NewConfiguredWorldPosition,bool> accept){while(true){var p=await Read();if(p.Opcode==NewConfiguredWorldContract.Rejected)throw new Exception("unexpected server rejection");if(p.Opcode!=NewConfiguredWorldContract.State)continue;states++;var pos=JsonSerializer.Deserialize<NewConfiguredWorldState>(p.Payload,NewConfiguredWorldContract.Json)!.Position;Call("AcceptPosition",pos);view.SetLocation(pos.ClientMapId,pos.X,pos.Z,pos.MapEpoch);if((bool)Get("ready")!&&(long)Get("mountedEpoch")! ==pos.MapEpoch)Call("TickPortalTravel");if(rosterEpoch==pos.MapEpoch&&accept(pos))return pos;}}
  await connection.SendAsync(NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"fixture","fixture",endpoint.RootElement.GetProperty("identity").GetString()!,endpoint.RootElement.GetProperty("token").GetString()!));
  var joinedPacket=await Read();Check(joinedPacket.Opcode==NewConfiguredWorldContract.JoinResult,"actual authenticated join result");var joined=JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(joinedPacket.Payload,NewConfiguredWorldContract.Json)!;Check(joined.Accepted,"Host accepts fixture credential and real catalog");
  Set("position",joined.Position);
  var current=await State(p=>p==joined.Position);
  for(int leg=0;leg<itinerary.Length-1;leg++){
   uint source=itinerary[leg],target=itinerary[leg+1];Check(current.ClientMapId==source,"continuous live itinerary source");
   var row=portals.Values.Single(p=>p.Portal.SourceClientMapId==source&&p.Portal.TargetClientMapId==target);var portal=row.Portal;
   var catalog=new WorldMapCatalog("actual-host-roster",selectedMaps.Select(id=>new WorldMapCatalogMap(id,config.Maps.Single(m=>m.ClientMapId==id).DisplayName)),portals.Values.Select(s=>new WorldMapCatalogPortal(s.Portal.Key,s.Portal.SourceClientMapId,s.Portal.SpawnId,s.Portal.Name,s.Portal.X,s.Portal.Z,s.Portal.TargetClientMapId,Available:s.Available)),[]);
   var map=new MapLoader();AddChild(map);var mapRow=config.Maps.Single(m=>m.ClientMapId==source);
   string navPath=System.IO.Path.Combine("/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/client/assets/maps",mapRow.ResourceName,"navigation.json.gz");Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.IO.File.ReadAllBytes(navPath))).ToLowerInvariant()==mapRow.NavigationSha256,"QA source navigation identity");var nav=Jianxia2.Shared.NavigationMesh.Load(navPath);Check(nav.IsNative,"actual native source navigation fixture");
   typeof(MapLoader).GetField("_navigation",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(map,nav);
   Set("map",map);Set("portals",portals.Values.ToArray());Set("mountedEpoch",current.MapEpoch);Set("ready",true);
   view.SetCatalog(catalog);Check(view.Open(),"open actual roster map window");await Frames();await Click(Find<Button>("WorldMapSelect_"+source)!);await Frames();
   Call("SelectPortal",new WorldMapPortalSelection(portal.Key,source,portal.SpawnId,current.MapEpoch-1));Check(Get("pendingPortal") is null&&Get("commandRevision") is null,"actual Main rejects retired portal epoch before command");
   Call("SelectPortal",new WorldMapPortalSelection(portal.Key,source,portal.SpawnId+1,current.MapEpoch));Check(Get("pendingPortal") is null&&Get("commandRevision") is null,"actual Main rejects mismatched original spawn");
   int before=requests.Count;var button=Find<Button>("WorldMapPortal_"+portal.SpawnId)!;await Click(button);Check(requests.Count==before+1,"actual pointer emits one original portal intent for leg "+leg+" spawn "+portal.SpawnId);var intent=requests[^1];Check(intent==new WorldMapPortalSelection(portal.Key,source,portal.SpawnId,current.MapEpoch),"pointer preserves live Host portal and epoch");
   Check(!view.IsOpen&&(string?)Get("pendingPortal")==portal.Key,"production SelectPortal closes map and retains original intent");
   Check(Get("commandRevision") is long&&Get("queuedMove") is null,"production Move/FlushMove admitted ordinary command");
   var old=current;int priorStates=states;
   current=await State(p=>p.MapEpoch==old.MapEpoch+1&&p.ClientMapId==portal.TargetClientMapId);
   Check(states>priorStates+1,"actual Main waited for authoritative motion before automatic travel");
   Check(current.X==portal.TargetX&&current.Z==portal.TargetZ&&current.Revision==old.Revision+2,"production Main automatic travel yields exact source arrival");
   Check(!view.IsOpen&&connection.IsReceiveGeneration(lease.Generation),"same actual transport across Main travel");
   Check(!(bool)Get("ready")!&&Get("pendingPortal") is null&&!(bool)Get("travelSent")!,"actual AcceptPosition retires old mount and travel intent");map.Free();
  }
  main.Free();npcView.Free();label.Free();view.Free();canvas.Free();
  var result=JsonSerializer.Serialize(new{checks,startMap,endMap,itinerary,states,rosterPages=pages,currentSourceFiles=receipt.RootElement.GetProperty("currentSources").EnumerateObject().Count(),actualCurrentView=true,actualGameConnection=true,realPointerEvents=true,actualHostTcp=true,sameConnection=true,mainPortalMethodsInvoked=true,productionReadyInvoked=false,fullMapMounted=false,driverRoutesIntent=false,nativeNavigationFixture=true,map518Opened=false,visualAccepted=false,finalPosition=current});System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),result+"\n");GD.Print(result);GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}

public partial class PortalMainFixture:NewConfiguredWorldMain
{
 public override void _Ready(){} // Fixture provides already-authenticated/roster-owned boundary.
 public override void _ExitTree(){} // Fixture owns transport and source navigation lifetime.
}
