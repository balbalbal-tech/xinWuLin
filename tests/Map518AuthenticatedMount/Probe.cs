using Godot;
using System.Reflection;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class Probe:Node
{
 public override async void _Ready()
 {
  NewConfiguredWorldMain? main=null;ConfiguredWorldMapView? view=null;Label? label=null;
  try
  {
   int checks=0;void Check(bool b,string why){checks++;if(!b)throw new Exception(why);}
   string P(string n)=>ProjectSettings.GlobalizePath("res://"+n);
   string[] launch={"--configured-world-profile",NewConfiguredWorldContract.Profile,"--configured-world-config",P("maps.json"),"--configured-world-population",P("population.json"),"--configured-world-token-file",P("not-read-token")};
   var input=NewConfiguredWorldClientInputs.Load(launch.Concat(new[]{"--configured-world-source-contract",P("selection.json")}).ToArray());
   if(OS.GetCmdlineUserArgs().Contains("--identity-only"))
   {
    var legacy=NewConfiguredWorldClientInputs.Load(launch);
    System.IO.File.WriteAllBytes(P("client-identity.json"),JsonSerializer.SerializeToUtf8Bytes(new{catalogIdentity=input.CatalogSha256,legacyIdentity=legacy.CatalogSha256,populationIdentity=input.Population.IdentitySha256,configurationSha256=Convert.ToHexString(SHA256.HashData(System.IO.File.ReadAllBytes(P("maps.json")))).ToLowerInvariant(),navigationIdentity=input.NavigationIdentities[67],clientInputSourceSha256=Convert.ToHexString(SHA256.HashData(System.IO.File.ReadAllBytes(P("source/client/Business/New_ConfiguredWorldClientInputs.cs")))).ToLowerInvariant()}));
    GD.Print("PASS_REAL_GODOT_CLIENT_INPUT_IDENTITY_ONLY_NO_NETWORK");GetTree().Quit(0);return;
   }
   using var handoff=JsonDocument.Parse(System.IO.File.ReadAllBytes(P("host-mount-handoff.json")));var h=handoff.RootElement;
   var joined=JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(h.GetProperty("result"),NewConfiguredWorldContract.Json)!;
   Check(NewConfiguredWorldIdentityGate.MatchesResult(joined,input.CatalogSha256)&&joined.Position is not null,"actual authenticated Host join accepted by client gate");
   Check(!NewConfiguredWorldIdentityGate.MatchesResult(joined with{CatalogSha256=new string('0',64)},input.CatalogSha256)&&!NewConfiguredWorldIdentityGate.MatchesResult(joined with{Position=null},input.CatalogSha256),"tampered handoff identity/position fails real gate");
   Check(h.GetProperty("navigationIdentity").GetString()==input.NavigationIdentities[67]&&h.GetProperty("populationIdentity").GetString()==input.Population.IdentitySha256,"handoff navigation/population identity matches freshly loaded client");
   var advertised=h.GetProperty("playableMapIds").EnumerateArray().Select(x=>x.GetUInt32()).ToHashSet();Check(advertised.SetEquals(new uint[]{67}),"actual server roster excludes518");

   Check(input.NavigationIdentities.Keys.SequenceEqual(new uint[]{67}),"only admitted67 captures navigation");
   var row=input.Configuration.Maps.Single(m=>m.ClientMapId==67);Check(input.Configuration.Maps.Single(m=>m.ClientMapId==518).Availability!=NewConfiguredWorldContract.NavigationReady,"518 stays disabled");
   main=new MountedMainFixture();AddChild(main);main.SetProcess(false);main.SetProcessInput(false);main.SetProcessUnhandledInput(false);view=new ConfiguredWorldMapView();label=new Label();
   var type=typeof(NewConfiguredWorldMain);void Set(string n,object v)=>type.GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(main,v);object? Get(string n)=>type.GetField(n,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(main);
   Check(type.Assembly==GetType().Assembly,"actual Main source");Check(main.IsInsideTree()&&((MountedMainFixture)main).FixtureReadyCalled,"actual owner in tree, fixture Ready only");
   Set("configuration",input.Configuration);Set("options",input.Options);Set("populationInfo",input.Population);Set("catalogHash",input.CatalogSha256);Set("navigationIdentities",input.NavigationIdentities);Set("playable",advertised);Set("worldMap",view);Set("status",label);Set("position",joined.Position!);
   type.GetMethod("Mount",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(main,null);
   var world=(Node3D)Get("world")!;var map=(MapLoader)Get("map")!;var hero=(ActorView)Get("hero")!;var camera=(Camera3D)Get("camera")!;
   Check((bool)Get("ready")!,"real Mount sets ready");Check(map.MapId==10067&&map.MapName=="10067_yurongfeng","actual source map identity");Check(map.BatchCount>0&&map.SourceSpriteCount==1990&&map.VisibleTileCellCount==1821,"real map geometry loaded");Check(hero.ModelPath=="res://assets/characters/player_unity_1011.gltf","real original hero");Check(camera.Size==map.CameraSize,"camera uses source map");Check((long)Get("mountedEpoch")! ==joined.Position!.MapEpoch,"epoch installed");Check(world.Visible&&world.GetParent()==main,"world installed by actual Main");Check(label.Text.Contains("已接入1图"),"real catalog/status completed");
   var catalog=(WorldMapCatalog)type.GetMethod("BuildWorldMapCatalog",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(main,null)!;
   Check(catalog.Maps.Select(m=>m.Id).Order().SequenceEqual(new uint[]{67,518}),"catalog retains configured rows including disabled518");
   Check(catalog.Npcs.Count==input.Population.Configuration.Entities.Count(e=>e.ClientMapId is 67 or 518),"all in-scope original NPC metadata retained");
   Check(catalog.Npcs.All(n=>n.MapId is 67 or 518)&&catalog.Portals.All(p=>(p.SourceMapId is 67 or 518)&&(p.TargetMapId is 67 or 518)),"no out-of-scope metadata");
   Check(input.Population.Configuration.Entities.Any(e=>e.ClientMapId!=67&&e.ClientMapId!=518),"negative source population genuinely includes other maps");
   var full=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(System.IO.File.ReadAllBytes(P("full-maps.json")),NewConfiguredWorldContract.Json)!;
   Set("configuration",full);var fullCatalog=(WorldMapCatalog)type.GetMethod("BuildWorldMapCatalog",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(main,null)!;
   Check(fullCatalog.Maps.Count==189&&fullCatalog.Npcs.Count==input.Population.Configuration.Entities.Length,"full189-map catalog retains all30177 original entities");
   Check(fullCatalog.Portals.Count==input.Population.Configuration.Entities.Count(e=>e.IsPortal&&e.DestinationMapId is not null&&full.Maps.Any(m=>m.ClientMapId==e.DestinationMapId.Value)),"full catalog preserves original portal count");Set("configuration",input.Configuration);
   // Actual Main owner is in tree; only its test subclass suppresses launch callbacks.
   await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   Check(world.IsInsideTree()&&hero.IsInsideTree(),"mounted subtree enters actual engine");Check(float.IsFinite(hero.Position.X)&&float.IsFinite(hero.Position.Z),"finite actor coordinates");
   world.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check(!GodotObject.IsInstanceValid(world),"mounted subtree retired");
   main.Free();main=null;view.Free();view=null;label.Free();label=null;SourceModelLoader.Clear();GD.Print(JsonSerializer.Serialize(new{status="PASS_AUTHENTICATED_HOST_HANDOFF_MAIN_MOUNT_NOT_518_OPEN",checks,mapId=67,map518Opened=false,mainReadyInvoked=false,mainNetworkInvoked=false,authenticatedHostHandoff=true,visualAcceptance=false}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);main?.Free();view?.Free();label?.Free();SourceModelLoader.Clear();GetTree().Quit(1);}
 }
}

public partial class MountedMainFixture:NewConfiguredWorldMain
{
 public bool FixtureReadyCalled{get;private set;}
 public override void _Ready(){FixtureReadyCalled=true;}
 // The fixture owns shutdown; production Connect and its session lifecycle were never started.
 public override void _ExitTree(){}
}
