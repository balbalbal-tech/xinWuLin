using Godot;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// The normal Business scene routes here only for the separate NEW profile.
// This is a playable controller, not a QA scene: actual TCP, movement, saved travel, entities and world-map UI.
public partial class NewConfiguredWorldMain:Node
{
    private GameConnection connection=new();private NewConfiguredWorldClientOptions? options;
    private NewConfiguredWorldPopulationInfo? populationInfo;private NewConfiguredWorldConfiguration? configuration;private string catalogHash="";
    private NewConfiguredWorldPosition? position;private NewConfiguredPortalStatus[] portals=[];
    private readonly List<NewConfiguredEntityState> roster=[];private HashSet<uint> playable=[];
    private int nextPage,pages,generation;private long mountedEpoch;private bool exiting,connecting,ready;
    private Node3D? world;private MapLoader? map;private ActorView? hero;private Camera3D? camera;
    private NewConfiguredWorldPresentation? presentation;private ConfiguredWorldMapView worldMap=null!;
    private Label status=null!;private string? pendingPortal;private bool travelSent;
    private (double X,double Z)? queuedMove;private long? commandRevision;private long commandEpoch;
    private double noStateSeconds;
    private NewConfiguredNpcSourceCatalog? npcSource;private NewConfiguredNpcReadView npcView=null!;
    private readonly NewConfiguredNpcReadClientState npcClient=new();
    public override void _Ready()
    {
        var canvas=new CanvasLayer{Name="ConfiguredWorldInterface"};AddChild(canvas);
        var header=new HBoxContainer{Position=new Vector2(12,12),Theme=Ui.MakeTheme()};canvas.AddChild(header);
        status=new Label{Text="NEW 独立测试世界 · 连接中…"};header.AddChild(status);
        var mapButton=new Button{Text="世界地图 (M)"};header.AddChild(mapButton);mapButton.Pressed+=()=>{if(ready){CloseNpc();worldMap.Toggle();}};
        var reconnect=new Button{Text="重新连接"};header.AddChild(reconnect);reconnect.Pressed+=Connect;
        var quit=new Button{Text="退出"};header.AddChild(quit);quit.Pressed+=()=>GetTree().Quit();
        worldMap=new ConfiguredWorldMapView();canvas.AddChild(worldMap);worldMap.PortalWalkRequested+=SelectPortal;
        npcView=new NewConfiguredNpcReadView();canvas.AddChild(npcView);npcView.Closed+=npcClient.Cancel;
        Connect();
    }
    private static byte[] ReadBounded(string path,int maximum)
    {using var f=System.IO.File.OpenRead(path);if(f.Length is <1||f.Length>maximum)throw new InvalidDataException("configured_world_input_budget");var b=new byte[(int)f.Length];f.ReadExactly(b);return b;}
    private async void Connect()
    {
        if(exiting||connecting)return;
        connecting=true;int own=++generation;ready=false;pendingPortal=null;travelSent=false;queuedMove=null;commandRevision=null;position=null;roster.Clear();worldMap.Close();ClearWorld();
        connection.Dispose();connection=new();var transport=connection;
        status.Text="NEW 独立存档 · 正在连接本机服务器…";
        try
        {
            // A repaired catalog/population file must be reread on every explicit retry.
            // Publish only a complete local input snapshot, never the partially loaded _Ready state.
            configuration=null;populationInfo=null;catalogHash="";
            var inputs=NewConfiguredWorldClientInputs.Load(OS.GetCmdlineUserArgs());
            options=inputs.Options;configuration=inputs.Configuration;populationInfo=inputs.Population;catalogHash=inputs.CatalogSha256;npcSource=inputs.NpcSource;npcClient.Reset();
            string token=System.Text.Encoding.ASCII.GetString(ReadBounded(options.TokenFile,128)).Trim();
            if(token.Length!=64||token.Any(c=>!char.IsAsciiHexDigit(c)))throw new InvalidDataException("configured_world_token_shape");
            if(!await transport.ConnectAsync("127.0.0.1",options.Port))throw new IOException("无法连接 NEW 世界服务器");
            if(exiting||own!=generation||!ReferenceEquals(transport,connection))return;
            await transport.SendAsync(NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"local","新侠客",catalogHash,token,npcSource?.IdentitySha256));
        }
        catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e)){if(own==generation)Fail(e.Message);}
        finally{if(own==generation)connecting=false;}
    }
    private static T Decode<T>(Packet packet)=>JsonSerializer.Deserialize<T>(packet.Payload,NewConfiguredWorldContract.Json)??throw new InvalidDataException("configured_world_packet_null");
    public override void _Process(double delta)
    {
        if(exiting||configuration is null)return;
        if(connection.Notices.TryDequeue(out var notice)){while(connection.Notices.TryDequeue(out _)){}Fail("连接已断开："+notice);return;}
        if(connection.Connected)
        {
            int own=generation;var transport=connection;
            ConnectionReceiveDispatcher.Drain(transport,()=>!exiting&&own==generation&&ReferenceEquals(transport,connection),Receive,
                ()=>Fail("连接已断开"),maximumPackets:64,rejected:e=>Fail("数据被拒绝："+e.Message),
                rejectException:NewConfiguredWorldClientInputs.IsRecoverable);
        }
        if(!ready||position is null||hero is null||camera is null||map is null)return;
        if(npcClient.Expire()){CloseNpc();status.Text="NEW NPC 来源菜单已过期，请重新点击NPC";}
        if(map.UsesExperimentalPointRoad)
        {
            var visual=map.AdvanceConfiguredRoadPresentation(delta);
            if(visual.Moving)hero.FacePoint(visual.Point);
            // Frame-by-frame source-validated doubles already interpolate; bypass ActorView's unverified chord lerp only for the explicitly selected NEW source-road maps.
            hero.UpdateState(visual.Point,visual.Moving,false,true);
        }
        camera.Position=hero.Position+new Vector3(0,14.001f,0);
        noStateSeconds+=delta;
        if(noStateSeconds>.3&&!map.UsesExperimentalPointRoad)hero.UpdateState(map.RenderConfiguredActorPosition(position.X,position.Z),false,false);
        if(pendingPortal is{ } key&&!travelSent&&commandRevision is null&&queuedMove is null)
        {
            var p=portals.FirstOrDefault(s=>s.Portal.Key==key&&s.Available)?.Portal;
            if(p is null){pendingPortal=null;return;}
            double dx=position.X-p.X,dz=position.Z-p.Z;
            if(dx*dx+dz*dz<=1.8*1.8)
            {travelSent=true;_ =connection.SendAsync(NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(position.MapEpoch,position.Revision,key));}
        }
    }
    private void Receive(Packet packet)
    {
        switch(packet.Opcode)
        {
            case NewConfiguredWorldContract.JoinResult:
                var join=Decode<NewConfiguredWorldJoinResult>(packet);
                if(!join.Accepted||join.CatalogSha256!=catalogHash||join.Position is null||(join.NpcSourceSha256??"")!=(npcSource?.IdentitySha256??""))throw new InvalidDataException("configured_world_join_rejected:"+join.Code);
                AcceptPosition(join.Position);status.Text="已连接 NEW 世界 · 等待地图与实体…";break;
            case NewConfiguredWorldContract.State:
                AcceptPosition(Decode<NewConfiguredWorldState>(packet).Position);break;
            case NewConfiguredWorldContract.Roster:
                AcceptRoster(Decode<NewConfiguredWorldRosterPage>(packet));break;
            case NewConfiguredNpcReadProtocol.Result:
                AcceptNpc(Decode<NewConfiguredNpcReadResult>(packet));break;
            case NewConfiguredWorldContract.Rejected:
                var rejected=Decode<NewConfiguredWorldRejected>(packet);
                if(rejected.NpcRequestId is not null)
                {if(npcClient.Reject(rejected)){CloseNpc();status.Text="NPC操作未完成（需重新点击）："+rejected.Code;}break;}
                if(position is not null&&rejected.MapEpoch==position.MapEpoch)
                {commandRevision=null;if(queuedMove is null)pendingPortal=null;travelSent=false;status.Text="操作未完成："+rejected.Code;}
                break;
            default:throw new InvalidDataException("configured_world_unexpected_opcode");
        }
    }
    private void AcceptPosition(NewConfiguredWorldPosition next)
    {
        NewConfiguredWorldContract.Validate(next);
        var configuredRow=configuration!.Maps.SingleOrDefault(m=>m.ClientMapId==next.ClientMapId)??throw new InvalidDataException("configured_world_unknown_map");
        NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(configuredRow,options!.NavigationUse);
        if(position is{ } before)
        {
            if(next.MapEpoch<before.MapEpoch||next.Revision<before.Revision)throw new InvalidDataException("configured_world_stale_state");
            if(next.MapEpoch==before.MapEpoch&&next.ClientMapId!=before.ClientMapId)throw new InvalidDataException("configured_world_map_epoch");
        }
        if(commandRevision is long revision&&commandEpoch==next.MapEpoch&&next.Revision>revision)commandRevision=null;
        bool changed=position?.MapEpoch!=next.MapEpoch;
        bool moving=position is{ } previous&&(Math.Abs(previous.X-next.X)+Math.Abs(previous.Z-next.Z)>.00001);
        position=next;noStateSeconds=0;
        if(changed){ready=false;pendingPortal=null;travelSent=false;queuedMove=null;commandRevision=null;roster.Clear();nextPage=pages=0;worldMap.Close();ClearWorld();}
        if(ready&&map is not null&&hero is not null)
        {if(map.UsesExperimentalPointRoad)map.TargetConfiguredRoadPresentation(next.X,next.Z);else hero.UpdateState(map.RenderConfiguredActorPosition(next.X,next.Z),moving,false);worldMap.SetLocation(next.ClientMapId,next.X,next.Z,next.MapEpoch);FlushMove();}
    }
    private void AcceptRoster(NewConfiguredWorldRosterPage page)
    {
        if(position is null||page.MapEpoch!=position.MapEpoch||page.Page!=nextPage||page.Pages is <1 or >NewConfiguredWorldEntryProtocol.MaximumRosterPages||
            page.Page>=page.Pages||page.Entities is null||page.Entities.Length>NewConfiguredWorldEntryProtocol.EntitiesPerPage||page.Portals is null||page.Portals.Length>NewConfiguredWorldEntryProtocol.EntitiesPerPage||page.PlayableMapIds is null)throw new InvalidDataException("configured_world_roster_scope");
        if(page.Page==0){if(page.PopulationSha256!=populationInfo?.IdentitySha256)throw new InvalidDataException("configured_world_population_server_identity");NewConfiguredWorldNavigationPolicy.ValidateRuntimeMapSet(configuration!,page.PlayableMapIds,options!.NavigationUse);pages=page.Pages;roster.Clear();portals=[];playable=page.PlayableMapIds.ToHashSet();}
        else if(page.Pages!=pages||page.PlayableMapIds.Length!=0||page.PopulationSha256.Length!=0)throw new InvalidDataException("configured_world_roster_sequence");
        if(page.Entities.Any(e=>e.Entity.ClientMapId!=position.ClientMapId||e.Entity.EntityId==0||e.Generation<1))throw new InvalidDataException("configured_world_roster_entity");
        roster.AddRange(page.Entities);portals=portals.Concat(page.Portals).ToArray();nextPage++;
        if(nextPage==pages)
        {
            if(roster.Count>NewConfiguredPopulationContract.MaximumEntitiesPerMap||roster.Select(e=>e.Entity.EntityId).Distinct().Count()!=roster.Count||portals.Select(p=>p.Portal.Key).Distinct().Count()!=portals.Length)throw new InvalidDataException("configured_world_roster_duplicate");
            Mount();
        }
        _ =connection.SendAsync(NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(page.MapEpoch,page.Page));
    }
    private void Mount()
    {
        if(position is null||!playable.Contains(position.ClientMapId))throw new InvalidDataException("configured_world_assets_not_admitted");
        var row=configuration!.Maps.Single(m=>m.ClientMapId==position.ClientMapId);
        NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row,options!.NavigationUse);
        var candidate=new Node3D{Name="ConfiguredWorld_"+row.ClientMapId,Visible=false};AddChild(candidate);
        try
        {
            candidate.AddChild(new WorldEnvironment{Environment=new Godot.Environment{BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=new Color("203c3c"),AmbientLightSource=Godot.Environment.AmbientSource.Color,AmbientLightColor=Colors.White,AmbientLightEnergy=1}});
            var loader=new MapLoader();candidate.AddChild(loader);if(row.ExperimentalNavigation is not null)loader.LoadConfiguredWorldRoadMap(row,configuration.Profile,configuration.UnityRevision,options.NavigationUse);else loader.LoadConfiguredWorldMap(row.ResourceDirectory+"/map.json");
            loader.ResetConfiguredRoadPresentation(position.X,position.Z);
            var avatar=new ActorView();candidate.AddChild(avatar);avatar.Initialize(1,"新侠客",TrainingAssets.Model,Colors.White);avatar.UpdateState(loader.RenderConfiguredActorPosition(position.X,position.Z),false,false,true);
            var view=new NewConfiguredWorldPresentation();candidate.AddChild(view);
            long epoch=position.MapEpoch;
            view.Mount(loader,row.ClientMapId,epoch,
                roster.Where(e=>!e.Entity.IsPortal).Select(s=>{var e=s.Entity;var resource=NewConfiguredPresentationPolicy.KnownResource(e.PrototypeId,e.ModelId);return new NewConfiguredEntityPresentation(e.EntityId,e.ClientMapId,e.PrototypeId,e.ModelId,e.Name,e.Role,e.X,e.Y,e.Z,e.Heading,resource??"",resource is not null,false,e.SourceId,s.Generation,s.Alive);}),
                portals.Select(s=>{var p=s.Portal;var source=roster.FirstOrDefault(e=>e.Entity.IsPortal&&e.Entity.SourceId==p.SpawnId)?.Entity;return new NewConfiguredPortalPresentation(p.Key,p.SourceClientMapId,p.SpawnId,p.PrototypeId,p.Name,p.X,source?.Y??0,p.Z,source?.Heading??0,p.TargetClientMapId,s.Available,s.Code);}),
                expected=>!exiting&&position?.MapEpoch==expected);
            var cam=new Camera3D{Name="ConfiguredWorldCamera",Projection=Camera3D.ProjectionType.Orthogonal,Size=loader.CameraSize,Near=.001f,Far=20.001f,RotationDegrees=new Vector3(-90,0,0),Current=true,Position=avatar.Position+new Vector3(0,14.001f,0)};candidate.AddChild(cam);
            world=candidate;map=loader;hero=avatar;camera=cam;presentation=view;mountedEpoch=epoch;candidate.Visible=true;ready=true;
            var catalog=BuildWorldMapCatalog();
            worldMap.SetCatalog(catalog);worldMap.SetLocation(position.ClientMapId,position.X,position.Z,position.MapEpoch);
            status.Text=$"{row.DisplayName} · NEW 世界：已接入{playable.Count}图；配置目录{configuration.Maps.Length}条（非实装总数） · 点击行走 / 传送NPC / M世界地图"+(row.ExperimentalNavigation is null?"":$" · NEW{row.ClientMapId} 点角色 radius=0；非原NavMesh；未恢复半径/高度/动态障碍");
        }
        catch{candidate.QueueFree();throw;}
    }
    private WorldMapCatalog BuildWorldMapCatalog()
    {
        var ids=configuration!.Maps.Select(m=>m.ClientMapId).ToHashSet();
        var detail=new Dictionary<string,WorldMapCatalogPortal>(StringComparer.Ordinal);
        foreach(var e in populationInfo!.Configuration.Entities.Where(e=>e.IsPortal&&e.DestinationMapId is not null&&ids.Contains(e.DestinationMapId.Value)))
        {
            string key="NEW-source-portal:"+e.ClientMapId+":"+e.SourceId;
            detail[key]=new(key,e.ClientMapId,e.SourceId,e.Name,e.X,e.Z,e.DestinationMapId!.Value,e.PlacementPolicy,false,"只读资料；当前地图尚未接入此传送点");
        }
        foreach(var source in configuration.Maps.Where(m=>playable.Contains(m.ClientMapId)))
        foreach(var target in configuration.Maps.Where(m=>playable.Contains(m.ClientMapId)&&m.ClientMapId!=source.ClientMapId))
        {
            string key=$"NEW-guide:{source.ClientMapId}:{target.ClientMapId}";
            detail[key]=new(key,source.ClientMapId,0xE0000000u+source.ClientMapId,"四海传送使",NewConfiguredWorldNavigationPolicy.ConfiguredEntry(source).X,NewConfiguredWorldNavigationPolicy.ConfiguredEntry(source).Z,target.ClientMapId,"NEW-configured-map-guide-network-v1",false,"需先进入来源地图");
        }
        foreach(var s in portals.Where(s=>ids.Contains(s.Portal.TargetClientMapId)))
        {var p=s.Portal;detail[p.Key]=new(p.Key,p.SourceClientMapId,p.SpawnId,p.Name,p.X,p.Z,p.TargetClientMapId,p.Rule,s.Available,s.Code);}
        return new WorldMapCatalog(catalogHash,
            configuration.Maps.Select(m=>new WorldMapCatalogMap(m.ClientMapId,m.DisplayName,0,playable.Contains(m.ClientMapId)?(m.ExperimentalNavigation is null?"NEW 已接入（原GS映射未恢复）":$"NEW{m.ClientMapId} 隔离点角色实验；radius=0，非原NavMesh，未恢复高度/动态阻挡"):m.ExperimentalNavigation is not null?$"NEW {m.ClientMapId}源道路点角色候选；非原NavMesh，待引擎验收（未接入）":"当前资源集未匹配；配置参考（未接入）")),
            detail.Values,
            populationInfo.Configuration.Entities.Select(e=>new WorldMapCatalogNpc(e.ClientMapId,e.SourceId,e.Name,e.X,e.Z,e.IsMonster,e.IsPortal?"传送点；缺少目的地时不可通行":"模型未确认时用无赖占位")));
    }
    private void SelectPortal(WorldMapPortalSelection selection)
    {
        CloseNpc();
        if(!ready||travelSent||position is null||selection.OwnerEpoch!=mountedEpoch||selection.SourceMapId!=position.ClientMapId)return;
        var portal=portals.FirstOrDefault(s=>s.Available&&s.Portal.Key==selection.Key&&s.Portal.SpawnId==selection.SpawnId);
        if(portal is null)return;
        worldMap.Close();pendingPortal=portal.Portal.Key;travelSent=false;queuedMove=null;
        var p=portal.Portal;double dx=position.X-p.X,dz=position.Z-p.Z;
        if(dx*dx+dz*dz>1.8*1.8)Move(p.X,p.Z,preservePortal:true);
    }
    private void Move(double x,double z,bool preservePortal=false)
    {
        CloseNpc();
        if(!ready||travelSent||position is null)return;
        if(!preservePortal)pendingPortal=null;
        queuedMove=(x,z);FlushMove();
    }
    private void FlushMove()
    {
        if(!ready||travelSent||position is null||commandRevision is not null||queuedMove is not{ } target)return;
        queuedMove=null;commandRevision=position.Revision;commandEpoch=position.MapEpoch;
        _=connection.SendAsync(NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(position.MapEpoch,position.Revision,target.X,target.Z));
    }
    public override void _UnhandledInput(InputEvent input)
    {
        if(!ready||position is null||camera is null||presentation is null)return;
        if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}&&npcClient.Pending is not null){CloseNpc();GetViewport().SetInputAsHandled();return;}
        if(npcView.IsOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){CloseNpc();GetViewport().SetInputAsHandled();}return;}
        if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.M}){CloseNpc();worldMap.Toggle();GetViewport().SetInputAsHandled();return;}
        if(worldMap.IsOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){worldMap.Close();GetViewport().SetInputAsHandled();}return;}
        if(input is not InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left} click)return;
        if(presentation.TryPickPortal(camera,click.Position,out var key))
        {
            var p=portals.Single(s=>s.Portal.Key==key).Portal;
            if(portals.Count(s=>s.Portal.SpawnId==p.SpawnId)>1){CloseNpc();worldMap.Open();status.Text="四海传送使：在世界地图当前地图详情中选择目的地（NEW 临时路线）";}
            else SelectPortal(new(key,p.SourceClientMapId,p.SpawnId,position.MapEpoch));
        }
        else if(npcSource is not null&&presentation.TryPickNpc(camera,click.Position,out uint npcId))OpenNpc(npcId);
        else
        {
            var origin=camera.ProjectRayOrigin(click.Position);var direction=camera.ProjectRayNormal(click.Position);
            if(Math.Abs(direction.Y)>.000001){float t=-origin.Y/direction.Y;if(t>=0){var p=origin+direction*t;Move(p.X,-p.Z);}}
        }
        GetViewport().SetInputAsHandled();
    }
    private void CloseNpc(){npcClient.Cancel();npcView?.Close();}
    private void OpenNpc(uint id)
    {
        if(!ready||position is null||npcSource is null||travelSent||commandRevision is not null)return;
        var state=roster.SingleOrDefault(x=>x.Entity.EntityId==id&&x.Entity.IsNpc&&x.Alive);if(state is null)return;
        CloseNpc();pendingPortal=null;queuedMove=null;
        _=connection.SendAsync(NewConfiguredNpcReadProtocol.Open,npcClient.Open(position,state));
        status.Text="NEW NPC：正在核验来源身份与距离；只读资料，不接取/完成任务";
    }
    private void ReadNpc(string key,int page)
    {
        if(!ready||position is null||npcClient.Pending is not null||npcClient.Menu is null)return;
        if(npcClient.Expire()){CloseNpc();return;}
        npcView.SetPending(true);_=connection.SendAsync(NewConfiguredNpcReadProtocol.Read,npcClient.Read(position,key,page));
    }
    private void AcceptNpc(NewConfiguredNpcReadResult value)
    {
        // Full issued target/key/page correlation; late canceled/retired requests cannot reopen any panel.
        if(!ready||position is null||npcSource is null)return;
        if(!npcClient.Accept(value,position,roster,npcSource))
        {if(npcClient.Pending is null&&npcClient.Menu is null)CloseNpc();return;}
        worldMap.Close();npcView.Show(value,ReadNpc);
        status.Text=value.NpcName+" · NEW 来源只读交互：任务条件/接取/完成/奖励未实现";
    }
    private void ClearWorld()
    {
        CloseNpc();
        presentation?.Clear();
        if(world is{ } retired&&GodotObject.IsInstanceValid(retired))
        {retired.Visible=false;retired.GetParent()?.RemoveChild(retired);retired.QueueFree();}
        world=null;map=null;hero=null;camera=null;presentation=null;mountedEpoch=0;ready=false;
    }
    private void Fail(string reason)
    {generation++;connecting=false;ready=false;position=null;pendingPortal=null;travelSent=false;queuedMove=null;commandRevision=null;connection.Disconnect(false);worldMap?.Close();ClearWorld();status.Text="NEW 世界未就绪："+reason;GD.PushWarning(status.Text);}
    public override void _ExitTree(){exiting=true;generation++;connection.Dispose();presentation?.Clear();SourceModelLoader.Clear();}
}
