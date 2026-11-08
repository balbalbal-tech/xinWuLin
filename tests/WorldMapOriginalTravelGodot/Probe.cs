using Godot;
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
 async Task Click(Button b){var p=b.GetGlobalRect().GetCenter();Check(b.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(p)&&!b.Disabled,"pointer target inside viewport and enabled: "+b.Name);GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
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
  using var connection=new GameConnection();Check(await connection.ConnectAsync("127.0.0.1",endpoint.RootElement.GetProperty("port").GetInt32()),"real GameConnection TCP connect");
  var lease=connection.CaptureReceiveLease();int states=0,pages=0;long rosterEpoch=0;var portals=new Dictionary<string,NewConfiguredPortalStatus>();
  var deadline=DateTime.UtcNow.AddSeconds(30);
  async Task<Packet> Read(){while(DateTime.UtcNow<deadline){var status=connection.TakeIncoming(out var p,lease.Generation);if(status==ReceiveQueueStatus.Packet){
   if(p!.Opcode==NewConfiguredWorldContract.Roster){var page=JsonSerializer.Deserialize<NewConfiguredWorldRosterPage>(p.Payload,NewConfiguredWorldContract.Json)!;pages++;if(page.Page==0){portals.Clear();Check(page.PlayableMapIds.SequenceEqual(new uint[]{8,25}),"actual Host roster excludes518");}foreach(var row in page.Portals)portals[row.Portal.Key]=row;await connection.SendAsync(NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(page.MapEpoch,page.Page));if(page.Page==page.Pages-1)rosterEpoch=page.MapEpoch;}return p;
   }Check(status==ReceiveQueueStatus.Empty,"same receive owner remains live");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
   throw new TimeoutException("bounded actual Host response");}
  async Task<NewConfiguredWorldPosition> State(Func<NewConfiguredWorldPosition,bool> accept){while(true){var p=await Read();if(p.Opcode==NewConfiguredWorldContract.Rejected)throw new Exception("unexpected server rejection");if(p.Opcode!=NewConfiguredWorldContract.State)continue;states++;var pos=JsonSerializer.Deserialize<NewConfiguredWorldState>(p.Payload,NewConfiguredWorldContract.Json)!.Position;view.SetLocation(pos.ClientMapId,pos.X,pos.Z,pos.MapEpoch);if(rosterEpoch==pos.MapEpoch&&accept(pos))return pos;}}
  await connection.SendAsync(NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"fixture","fixture",endpoint.RootElement.GetProperty("identity").GetString()!,endpoint.RootElement.GetProperty("token").GetString()!));
  var joinedPacket=await Read();Check(joinedPacket.Opcode==NewConfiguredWorldContract.JoinResult,"actual authenticated join result");var joined=JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(joinedPacket.Payload,NewConfiguredWorldContract.Json)!;Check(joined.Accepted,"Host accepts fixture credential and real catalog");
  var current=await State(p=>p==joined.Position);
  foreach(uint source in new uint[]{8,25}){
   var row=portals.Values.Single(p=>p.Portal.SourceClientMapId==source);var portal=row.Portal;
   var catalog=new WorldMapCatalog("actual-host-roster",[new(8,"泉州府西"),new(25,"泉州")],portals.Values.Select(s=>new WorldMapCatalogPortal(s.Portal.Key,s.Portal.SourceClientMapId,s.Portal.SpawnId,s.Portal.Name,s.Portal.X,s.Portal.Z,s.Portal.TargetClientMapId,Available:s.Available)),[]);
   view.SetCatalog(catalog);Check(view.Open(),"open actual roster map window");await Frames();await Click(Find<Button>("WorldMapSelect_"+source)!);await Frames();
   int before=requests.Count;var button=Find<Button>("WorldMapPortal_"+portal.SpawnId)!;await Click(button);Check(requests.Count==before+1,"actual pointer emits one original portal intent");var intent=requests[^1];Check(intent==new WorldMapPortalSelection(portal.Key,source,portal.SpawnId,current.MapEpoch),"pointer preserves live Host portal and epoch");
   view.Close();var old=current;
   await connection.SendAsync(NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(intent.OwnerEpoch,current.Revision,portal.X,portal.Z));
   int priorStates=states;current=await State(p=>p.ClientMapId==source&&p.Revision>old.Revision&&Math.Abs(p.X-portal.X)<.001&&Math.Abs(p.Z-portal.Z)<.001);Check(states>priorStates+1,"real intermediate movement received by GameConnection");
   old=current;await connection.SendAsync(NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(intent.OwnerEpoch,current.Revision,intent.Key));
   current=await State(p=>p.MapEpoch==old.MapEpoch+1&&p.ClientMapId==portal.TargetClientMapId);Check(current.X==portal.TargetX&&current.Z==portal.TargetZ&&current.Revision==old.Revision+1,"actual Host exact source arrival");
   Check(!view.IsOpen&&connection.IsReceiveGeneration(lease.Generation),"map transition on same connection and retired map view");
  }
  view.Free();canvas.Free();
  var result=JsonSerializer.Serialize(new{checks,states,rosterPages=pages,currentSourceFiles=receipt.RootElement.GetProperty("currentSources").EnumerateObject().Count(),actualCurrentView=true,actualGameConnection=true,realPointerEvents=true,actualHostTcp=true,sameConnection=true,mainInvoked=false,driverRoutesIntent=true,map518Opened=false,visualAccepted=false,finalPosition=current});System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://PASS.json"),result+"\n");GD.Print(result);GetTree().Quit(0);
 }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
