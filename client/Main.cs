using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Text.Json;

namespace Jianxia2.Client;
public partial class Main : Node
{
    partial void QaReady();
    partial void QaObservePacket(Packet packet);
    partial void QaProcess(double delta);
    partial void QaObserveMoveRequested(Vec3 point);
    private readonly GameConnection _connection=new();
    private GameUi _ui=null!;
    private GameAudio _audio=null!;
    private CombatFx _fx=null!;
    private readonly Dictionary<string,(string Kind,Vector3 Position)> _castEffects=[];
    private readonly Dictionary<uint,int> _levels=[];
    private Node3D _world=null!,_actorsRoot=null!;
    private Camera3D _camera=null!;
    private MapLoader? _map;
    private WorldSnapshot? _snapshot;
    private readonly Dictionary<uint,ActorView> _actors=[];
    private readonly Dictionary<uint,Label3D> _loot=[];
    private readonly Dictionary<uint,int> _hp=[];
    private readonly Dictionary<uint,long> _castTimes=[];
    private readonly Dictionary<uint,long> _actionSequences=[];
    private string _token="",_username="",_host="127.0.0.1",_zoneId="";
    private int _port=9001;
    private uint _selfId,_selectedTarget;
    private double _moveTick,_pingTick,_autoTick;
    private bool _autoAttack,_quitting;
    private bool _awaitingResume,_authPending;
    private double _authTimeout;
    // Camera2DController: half-height3.5, feet offset4, near-10/far10.
    // Shift the orthographic camera/slab to represent negative Unity near in Godot.
    private const float SourceCameraOffset=14.001f;
    private float _cameraSize=7f;
    private string? _pendingSkill;
    private long _lastServerMs;
    private bool _mapLoading,_forceWorldEnter;
    private readonly SourceClickGesture _clickGesture=new();
    private WorldSnapshot? _pendingMapSnapshot;
    private int _presentationGeneration;
    private object? _mapLoadOwner;
    private int _localCloseGeneration=-1;
    private bool _transportDisposed,_treeExited;
    private bool NativePresentation=>_snapshot is not null&&SourceActorBindings.IsNative(_snapshot);
    public override void _Ready()
    {
        foreach(var arg in OS.GetCmdlineUserArgs())
        {if(arg.StartsWith("--server=")){var value=arg[9..].Split(':');_host=value[0];if(value.Length>1&&int.TryParse(value[1],out var port))_port=port;}}
        _audio=new GameAudio{Name="OriginalAudio"};AddChild(_audio);
        _world=new Node3D{Name="OnlineWorld",Visible=false};AddChild(_world);
        var env=new WorldEnvironment{Environment=new Godot.Environment{BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=new Color("203c3c"),AmbientLightSource=Godot.Environment.AmbientSource.Color,AmbientLightColor=Colors.White,AmbientLightEnergy=1}};_world.AddChild(env);
        _actorsRoot=new Node3D{Name="ServerEntities"};_world.AddChild(_actorsRoot);
        _fx=new CombatFx{Name="OriginalCombatEffects"};_world.AddChild(_fx);
        _camera=new Camera3D{Name="SourceOrthographicCamera",Projection=Camera3D.ProjectionType.Orthogonal,Size=_cameraSize,Near=.001f,Far=20.001f,Position=new Vector3(0,SourceCameraOffset,0),RotationDegrees=new Vector3(-90,0,0),Current=true};_world.AddChild(_camera);
        var canvas=new CanvasLayer{Name="Interface"};AddChild(canvas);_ui=new GameUi{Name="GameUi"};canvas.AddChild(_ui);
        _ui.Authenticate+=Authenticate;
        _ui.Request+=(op,value)=>{_ = _connection.SendAsync(op,value);};
        _ui.Logout+=Logout;
        _ui.Reconnect+=Resume;
        _ui.WorldAction+=WorldAction;
        GetTree().AutoAcceptQuit=false;
        GD.Print("Jianxia2 Godot client ready; connect only to the configured development server.");
        QaReady();
    }
    private async void Authenticate(string username,string password,bool register)
    {
        if(_quitting||_authPending)return;_authPending=true;_authTimeout=12;_username=username;
        RetirePendingMapLoad(unloadInFlight:true);
        var connecting=_connection.ConnectAsync(_host,_port);
        var owner=_connection.CaptureReceiveLease();
        if(!await connecting || !_connection.IsReceiveGeneration(owner.Generation) || _quitting)return;
        await _connection.SendAsync(register?Op.AuthRegister:Op.AuthLogin,new AuthRequest{Username=username,Password=password,RequestId="auth"});
    }
    private async void Resume()
    {
        if(_quitting)return;
        if(string.IsNullOrEmpty(_token)){Logout();return;}
        _awaitingResume=true;_ui.SetStatus("正在恢复会话…");
        RetirePendingMapLoad(unloadInFlight:true);
        var connecting=_connection.ConnectAsync(_host,_port);
        var owner=_connection.CaptureReceiveLease();
        if(await connecting && _connection.IsReceiveGeneration(owner.Generation) && !_quitting)
            await _connection.SendAsync(Op.AuthResume,new ResumeRequest{Token=_token,RequestId="resume"});
    }
    private async void Logout()
    {
        if(_quitting)return;
        var owner=_connection.CaptureReceiveLease();
        RetirePendingMapLoad();_forceWorldEnter=false;_clickGesture.Cancel();_token="";_selfId=0;
        _ui.HideSourceLoading();_map?.UnloadMap();
        if(_connection.Connected)await _connection.SendAsync(Op.Logout,new EmptyRequest());
        if(!_connection.IsReceiveGeneration(owner.Generation))return;
        _authPending=false;int closed=CloseLocalConnection();if(!_connection.IsReceiveGeneration(closed))return;_token="";_selfId=0;_selectedTarget=0;_pendingSkill=null;_snapshot=null;
        _world.Visible=false;_audio.StopAmbient();_ui.ShowLogin();
        ClearNativeCombatNumbers();_nativeCombatEventCursor=0;foreach(var a in _actors.Values)a.QueueFree();_actors.Clear();foreach(var l in _loot.Values)l.QueueFree();_loot.Clear();_hp.Clear();_castTimes.Clear();_levels.Clear();_actionSequences.Clear();_castEffects.Clear();_fx.Clear();
        SourceModelLoader.Clear();
    }
    public override void _Notification(int what)
    {if(what==NotificationWMCloseRequest)_=QuitCleanlyAsync();else if(what==NotificationWMWindowFocusOut)_clickGesture.Cancel();}
    public async Task QuitCleanlyAsync(int exitCode=0)
    {
        if(_quitting)return;var tree=GetTree();_quitting=true;
        CloseLocalConnection(dispose:true,updateLoadingUi:false);_audio.StopAudio();SourceModelLoader.Clear();
        // Audio playback releases on the mixer thread; flush before destroying the tree.
        if(_treeExited||!GodotObject.IsInstanceValid(tree))return;
        await ToSignal(tree.CreateTimer(.25),SceneTreeTimer.SignalName.Timeout);
        if(_treeExited||!GodotObject.IsInstanceValid(this)||!IsInsideTree()||!ReferenceEquals(GetTree(),tree))return;
        tree.Quit(exitCode);
    }
    public override void _Process(double delta)
    {
        if(_quitting)return;
        if(!_mapLoading)QaProcess(delta);
        if(!_connection.Notices.IsEmpty){ReceiveConnectionClosed();return;}
        if(_authPending&&(_authTimeout-=delta)<=0){_authPending=false;int closed=CloseLocalConnection();if(!_connection.IsReceiveGeneration(closed))return;_ui.SetStatus("登录响应超时，请检查服务端后重试",true);}
        var received=ConnectionReceiveDispatcher.Drain(_connection,()=>!_quitting,
            packet=>{QaObservePacket(packet);HandlePacket(packet);},ReceiveConnectionClosed,
            maximumPackets:80,
            rejected:e=>{int closed=CloseLocalConnection();if(!_connection.IsReceiveGeneration(closed))return;_ui.SetStatus("收到无效服务器数据，已关闭连接",true);GD.PushWarning("Server packet rejected: "+e.GetType().Name);},
            rejectException:e=>e is JsonException or IOException or InvalidDataException or ArgumentException or InvalidOperationException);
        if(received.Stop is ReceiveDrainStop.Closed or ReceiveDrainStop.OwnerChanged or ReceiveDrainStop.Rejected)return;
        if(_mapLoading||_token.Length==0||_ui.Page!="world"||_snapshot is null)return;
        if(_actors.TryGetValue(_selfId,out var actor))
        {
            _audio.UpdateListener(actor.Position);
            var desired=new Vector3(actor.Position.X,actor.Position.Y+SourceCameraOffset,actor.Position.Z);_camera.Position=_camera.Position.Lerp(desired,Mathf.Min(1,(float)delta*7));
        }
        _moveTick+=delta;_pingTick+=delta;
        if(_connection.Connected&&_pingTick>5){_pingTick=0;_=_connection.SendAsync(Op.Ping,new EmptyRequest());}
        if(!_connection.Connected||_ui.ModalOpen||_ui.TextFocused)return;
        _autoTick+=delta;if(_autoAttack&&_autoTick>=.8){_autoTick=0;WorldAction("strike");}
        var self=_snapshot.Players.FirstOrDefault(p=>p.Id==_selfId);if(self is null||self.Dead)return;
        if(_moveTick>.12)
        {
            _moveTick=0;
            if(_pendingSkill is not null)
            {
                var target=_snapshot.Monsters.FirstOrDefault(m=>m.Id==_selectedTarget&&!m.Dead);var skill=self.Skills.FirstOrDefault(s=>s.Id==_pendingSkill);
                if(target is null){_pendingSkill=null;}
                else if(!self.InSafeZone&&Vec3.Distance(self.Position,target.Position)<=Math.Max(1,skill?.Range??4)*.95f)
                {var id=_pendingSkill;_pendingSkill=null;SendMove(self.Position);SendCastIntent(id,target.Id,target.Position);}
            }
        }
    }
    // One owner-thread local-close boundary. State is retired before transport
    // cancellation; optional renderer cleanup happens only after the socket closes.
    private int CloseLocalConnection(bool dispose=false,bool updateLoadingUi=true)
    {
        bool wasLoading=_mapLoading;
        bool needsRetire=_mapLoadOwner is not null||_mapLoading||_pendingMapSnapshot is not null;
        if(needsRetire)RetirePendingMapLoad();
        int generation=_connection.CaptureReceiveLease().Generation;
        if(!_transportDisposed&&(dispose||generation!=_localCloseGeneration))
        {
            if(dispose){_transportDisposed=true;_connection.Dispose();}
            else _connection.Disconnect(false);
            _localCloseGeneration=_connection.CaptureReceiveLease().Generation;
        }
        int closedGeneration=_localCloseGeneration;
        if(updateLoadingUi&&wasLoading)
        {
            _map?.UnloadMap();
            if(_connection.IsReceiveGeneration(closedGeneration))_ui.HideSourceLoading();
        }
        return closedGeneration;
    }
    public override void _ExitTree()
    {
        _treeExited=true;_quitting=true;
        // Children may already have exited. Do not access UI, map, audio or FX.
        CloseLocalConnection(dispose:true,updateLoadingUi:false);
    }
    private void ReceiveConnectionClosed()
    {
        var notices=new List<string>();
        while(_connection.Notices.TryDequeue(out var notice))notices.Add(notice);
        // Retire/clear the old transport before UI callbacks can request Resume.
        int closed=CloseLocalConnection();if(!_connection.IsReceiveGeneration(closed))return;
        _authPending=false;_clickGesture.Cancel();SourceModelLoader.Clear();
        if(notices.Count==0)notices.Add("连接已断开，状态与保存结果需重新向服务器确认");
        foreach(var notice in notices){if(!_connection.IsReceiveGeneration(closed))return;_ui.Disconnected(notice,_token!="");}
    }
    private void HandlePacket(Packet p)
    {
        if(_ui.HandlePacket(p))return;
        switch(p.Opcode)
        {
            case Op.AuthResult:
                _authPending=false;var auth=p.Json<AuthResult>();
                if(!auth.Success){_awaitingResume=false;_ui.SetStatus(Translate(auth.Error),true);return;}
                _token=auth.Token;_username=auth.Username;
                if(_awaitingResume&&_selfId!=0){_awaitingResume=false;_=_connection.SendAsync(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=_selfId});}
                else{_world.Visible=false;_audio.StopAmbient();_ui.ShowCharacters(auth.Characters,_username,auth.ArchivedCharacters);}
                break;
            case Op.CharacterListResult:
                var list=p.Json<CharacterListResult>();if(!list.Success){_ui.SetStatus(Translate(list.Error),true);return;}
                _world.Visible=false;_audio.StopAmbient();_ui.ShowCharacters(list.Characters,_username,list.ArchivedCharacters);break;
            case Op.WorldSnapshot: ApplySnapshot(p.Json<WorldSnapshot>());break;
            case Op.Result:
                var result=p.Json<ActionResult>();
                if(!result.Success)_ui.SetStatus(Translate(result.Error),true);
                else if(!string.IsNullOrEmpty(result.Message))_ui.SetStatus(result.Message);
                if(result.RequestOpcode==Op.Cast&&_castEffects.Remove(result.RequestId,out var effect)&&result.Success&&!NativePresentation){_fx.Play(effect.Kind,effect.Position);if(_actors.TryGetValue(_selfId,out var caster))caster.Action("attack");if(effect.Kind!="heal")_audio.Combat();}
                break;
            case Op.NpcDialogue:
                var dialogue=p.Json<NpcDialogue>();_ui.SetStatus(dialogue.Title+"："+dialogue.Text);break;
        }
    }
    private void ApplySnapshot(WorldSnapshot snapshot)
    {
        if(_quitting||string.IsNullOrEmpty(_token))return;
        if(snapshot.Version!=1)throw new InvalidDataException("Unsupported protocol version");
        SourceActorBindings.ValidateIds(snapshot);
        if(snapshot.Tick<(_snapshot?.Tick??-1)&&snapshot.ServerUnixMs<=_lastServerMs)return;
        if(_pendingMapSnapshot is { } pending && snapshot.Tick<pending.Tick && snapshot.ServerUnixMs<=pending.ServerUnixMs)return;
        if(_mapLoading||_map is null||_map.MapId!=snapshot.MapId)
        {
            _pendingMapSnapshot=snapshot;
            if(!_mapLoading)_=LoadPendingMapAsync();
            return;
        }
        bool entered=_forceWorldEnter||_ui.Page!="world"||_map is null||_map.MapId!=snapshot.MapId||_zoneId!=snapshot.ZoneId||_snapshot?.RuntimeMode!=snapshot.RuntimeMode;
        _forceWorldEnter=false;
        if(entered){_pendingSkill=null;_autoAttack=false;foreach(var a in _actors.Values)a.QueueFree();_actors.Clear();foreach(var l in _loot.Values)l.QueueFree();_loot.Clear();_hp.Clear();_castTimes.Clear();_levels.Clear();_actionSequences.Clear();_castEffects.Clear();_fx.Clear();}
        if(entered)SourceModelLoader.Clear();
        _zoneId=snapshot.ZoneId;
        _snapshot=snapshot;_selfId=snapshot.SelfId;_lastServerMs=snapshot.ServerUnixMs;
        if(entered)
        {
            _world.Visible=true;_ui.ShowWorld();
            var self=snapshot.Players.FirstOrDefault(x=>x.Id==_selfId);
            _audio.EnterMap(snapshot.MapId,self is null?Vector3.Zero:RenderPosition(self.Position));
            if(self is not null)_camera.Position=new Vector3(self.Position.X,self.Position.Y+SourceCameraOffset,-self.Position.Z);
        }
        var alive=new HashSet<uint>();
        foreach(var player in snapshot.Players)
        {
            alive.Add(player.Id);var path=NativePresentation?SourceActorBindings.PlayerPath(player):player.Gender=="female"?(player.AppearanceId==2012?"player_w2.gltf":"player_w1.gltf"):(player.AppearanceId==1012?"player_m1.gltf":"player_m2.gltf");
            var actor=GetActor(player.Id,player.Name,path,player.Id==_selfId?Ui.Gold:Ui.Jade);
            actor.UpdateState(RenderActorPosition(player.Position),player.Moving,player.Dead,entered);
            actor.SetMounted(player.Mounted);
            var weapon=player.Inventory.FirstOrDefault(i=>i.Equipped&&i.Kind=="weapon");
            if(NativePresentation)actor.SetNativeEquippedWeapon(weapon);else actor.SetWeapon(weapon?.DefinitionId??"",weapon?.ModelPath??"");
            if(!NativePresentation&&_actionSequences.TryGetValue(player.Id,out long actionSeq)&&player.LastActionSequence>actionSeq&&player.Id!=_selfId)
            {actor.Action("attack");_fx.Play(player.LastAction is "heal" or "power"?player.LastAction:"strike",actor.Position);}
            _actionSequences[player.Id]=player.LastActionSequence;
            if(!NativePresentation&&player.LastActionSequence==0&&_castTimes.TryGetValue(player.Id,out var oldCast)&&player.CastReadyAtUnixMs>oldCast&&player.CastReadyAtUnixMs>snapshot.ServerUnixMs)actor.Action("attack");
            if(!NativePresentation&&_levels.TryGetValue(player.Id,out int oldLevel)&&player.Level>oldLevel)_fx.Play("levelup",actor.Position);_levels[player.Id]=player.Level;
            _castTimes[player.Id]=player.CastReadyAtUnixMs;ShowDamage(player.Id,player.Hp,actor);
        }
        foreach(var monster in snapshot.Monsters)
        {
            alive.Add(monster.Id);var model=NativePresentation?monster.ModelPath:SafeModelFilename(monster.ModelPath,monster.Id%2==0?"monster_10001.gltf":"monster_10005.gltf");
            if(NativePresentation&&string.IsNullOrEmpty(model))throw new InvalidDataException("Native monster model binding missing");
            var actor=GetActor(monster.Id,monster.Name+(monster.Boss?" · 首领":monster.Elite?" · 精英":""),model,new Color("eca884"));
            bool moving=actor.DesiredPosition.DistanceSquaredTo(RenderActorPosition(monster.Position))>.0001f;
            actor.UpdateState(RenderActorPosition(monster.Position),moving,monster.Dead,entered);actor.SetSelected(monster.Id==_selectedTarget);
            ShowDamage(monster.Id,monster.Hp,actor);
            if(monster.Dead&&monster.Id==_selectedTarget){_selectedTarget=0;_pendingSkill=null;}
        }
        foreach(var npc in snapshot.Npcs)
        {
            alive.Add(npc.Id);var npcModel=NativePresentation?SourceActorBindings.NpcPath(npc):npc.Role switch{"shop"=>"npc_10030.gltf","forge"=>"npc_10050.gltf",_=>"npc_10006.gltf"};
            var actor=GetActor(npc.Id,NativePresentation?npc.Name:npc.Name+" [F]",npcModel,new Color("88d4be"));actor.UpdateState(RenderActorPosition(npc.Position),false,false,entered);
            if(NativePresentation){actor.SetSourceHeading(npc.HeadingDegrees);actor.SetSourceScale(npc.ModelScale);actor.SetSourceProps(npc.LeftProp,npc.RightProp);}
            // Source AnimationComponent chooses stand. The converted exact idle
            // binding handles stand/sole relax; saved default walk/die is not idle.
        }
        foreach(var id in _actors.Keys.Where(id=>!alive.Contains(id)).ToList()){_actors[id].QueueFree();_actors.Remove(id);_hp.Remove(id);_castTimes.Remove(id);}
        ObserveNativeCombatEvents(snapshot,entered);
        if(!NativePresentation)UpdateLoot(snapshot.Loot);
        _ui.UpdateWorld(snapshot,_selectedTarget);
    }
    private void RetirePendingMapLoad(bool unloadInFlight=false)
    {
        bool wasLoading=_mapLoading;
        ++_presentationGeneration;_mapLoadOwner=null;_mapLoading=false;_pendingMapSnapshot=null;
        if(unloadInFlight&&wasLoading){_map?.UnloadMap();_ui.HideSourceLoading();}
    }
    // Production still waits for the same engine ProcessFrame boundaries. The
    // protected seam lets an in-engine fixture delay/fail a boundary explicitly.
    protected virtual async Task WaitSourceMapFrameAsync()
    { await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame); }
    private async Task LoadPendingMapAsync()
    {
        var owner=new object();var connectionOwner=_connection.CaptureReceiveLease();
        _mapLoadOwner=owner;_mapLoading=true;int generation=_presentationGeneration;
        bool OwnsLoad()=>!_quitting&&ReferenceEquals(_mapLoadOwner,owner)&&
            generation==_presentationGeneration&&_connection.IsReceiveGeneration(connectionOwner.Generation);
        try
        {
            while(OwnsLoad()&&_pendingMapSnapshot is { } next)
            {
                _pendingMapSnapshot=null;
                string? folder=DirAccess.GetDirectoriesAt("res://assets/maps").FirstOrDefault(n=>n.StartsWith(next.MapId+"_",StringComparison.Ordinal));
                if(folder is null)throw new InvalidDataException("Server selected a map without source assets");
                string path="res://assets/maps/"+folder+"/map.json";
                _clickGesture.Cancel();_pendingSkill=null;_autoAttack=false;
                _world.Visible=false;_audio.StopAmbient();_ui.CloseModal();_ui.ShowSourceLoading(0,"正在释放上一场景");
                foreach(var actor in _actors.Values)actor.QueueFree();_actors.Clear();
                foreach(var loot in _loot.Values)loot.QueueFree();_loot.Clear();
                _hp.Clear();_castTimes.Clear();_levels.Clear();_actionSequences.Clear();_castEffects.Clear();_fx.Clear();
                SourceModelLoader.Clear();
                _map?.UnloadMap();
                // Let the engine retire the previous frame's rendering resources
                // before allocating the next map's textures and native meshes.
                await WaitSourceMapFrameAsync();
                if(!OwnsLoad()||!_connection.Connected)return;
                _ui.UpdateSourceLoading(.25f,"正在载入原场景");
                if(_map is null){_map=new MapLoader{Name="OriginalSourceMap"};_world.AddChild(_map);}
                _map.LoadMap(path);_camera.Size=_cameraSize;
                _ui.UpdateSourceLoading(1,"场景载入完成");
                await WaitSourceMapFrameAsync();
                if(!OwnsLoad()||!_connection.Connected)return;
                if(_pendingMapSnapshot is { } newer)
                {
                    if(newer.MapId!=next.MapId)continue;
                    next=newer;_pendingMapSnapshot=null;
                }
                _mapLoading=false;_forceWorldEnter=true;_ui.HideSourceLoading();ApplySnapshot(next);
            }
        }
        catch(Exception e)
        {
            if(!OwnsLoad())return; // An old failed load cannot close a resumed socket.
            int closed=CloseLocalConnection();if(!_connection.IsReceiveGeneration(closed))return;_world.Visible=false;
            _ui.SetStatus("原场景加载失败，请重新连接",true);
            GD.PushError("Source map load failed: "+e);
        }
        finally {if(OwnsLoad()){_mapLoadOwner=null;_mapLoading=false;}}
    }
    private static string SafeModelFilename(string path,string fallback)
    {
        string name=System.IO.Path.GetFileName(path);
        if(name.EndsWith(".gltf",StringComparison.Ordinal)&&name.All(c=>char.IsLetterOrDigit(c)||c is '_' or '.' or '-')&&Godot.FileAccess.FileExists("res://assets/characters/"+name))return name;
        return fallback;
    }
    private static Vector3 RenderPosition(Vec3 p)=>new(p.X,p.Y,-p.Z);
    private Vector3 RenderActorPosition(Vec3 p)=>_map?.RenderActorPosition(p)??RenderPosition(p);
    private ActorView GetActor(uint id,string name,string filename,Color color)
    {
        string path=filename.StartsWith("res://",StringComparison.Ordinal)?filename:"res://assets/characters/"+filename;
        if(_actors.TryGetValue(id,out var existing))
        {
            if(existing.MatchesPresentation(id,path,NativePresentation))return existing;
            _actors.Remove(id);existing.GetParent().RemoveChild(existing);existing.QueueFree();
        }
        var actor=new ActorView();_actorsRoot.AddChild(actor);
        try{actor.Initialize(id,name,path,color,NativePresentation);_actors[id]=actor;return actor;}
        catch{actor.QueueFree();throw;}
    }
    private void ShowDamage(uint id,int hp,ActorView actor)
    {
        if(NativePresentation){_hp[id]=hp;return;} // No invented label, hurt action or generic FX from HP deltas.
        if(_hp.TryGetValue(id,out var prev)&&hp!=prev)
        {
            var label=new Label3D{Text=(hp>prev?"+":"")+Math.Abs(prev-hp).ToString(),Font=SourceFonts.Load("res://assets/fonts/simhei.ttf"),FontSize=44,PixelSize=.012f,OutlineSize=8,
              Modulate=hp>prev?new Color("7dddac"):id==_selfId?new Color("ef7463"):new Color("ffe59b"),Billboard=BaseMaterial3D.BillboardModeEnum.Enabled,NoDepthTest=true,RenderPriority=110,OutlineRenderPriority=109,Position=actor.Position+new Vector3(0,1,-.5f)};
            _world.AddChild(label);var tween=CreateTween();tween.SetParallel();tween.TweenProperty(label,"position",label.Position+new Vector3(0,0,-.65f),.85);tween.TweenProperty(label,"modulate:a",0f,.85);tween.Chain().TweenCallback(Callable.From(label.QueueFree));
            if(hp<prev){if(!actor.Dead)actor.Action("hurt",.25);_fx.Play("strike",actor.Position);}else _fx.Play("heal",actor.Position);
        }
        _hp[id]=hp;
    }
    private void UpdateLoot(IReadOnlyList<LootState> loot)
    {
        foreach(var item in loot)
        {
            if(!_loot.TryGetValue(item.Id,out var label))
            {label=new Label3D{Text="◆ "+item.Name,Font=SourceFonts.Load("res://assets/fonts/simhei.ttf"),FontSize=28,PixelSize=.01f,OutlineSize=7,Modulate=Ui.Gold,Billboard=BaseMaterial3D.BillboardModeEnum.Enabled,NoDepthTest=true,RenderPriority=110,OutlineRenderPriority=109};_world.AddChild(label);_loot[item.Id]=label;_fx.Play("loot",RenderPosition(item.Position));}
            label.Position=RenderPosition(item.Position)+new Vector3(0,.06f,0);
        }
        var ids=loot.Select(l=>l.Id).ToHashSet();foreach(var id in _loot.Keys.Where(id=>!ids.Contains(id)).ToList()){_loot[id].QueueFree();_loot.Remove(id);}
    }
    public override void _Input(InputEvent e)=>_clickGesture.Observe(e,GetViewport().GetScreenTransform());
    public override void _UnhandledInput(InputEvent e)
    {
        if(e is InputEventKey capture&&capture.Pressed&&!capture.Echo&&capture.PhysicalKeycode==Key.F12){CaptureEvidence();return;}
        if(_mapLoading||_token.Length==0||_ui.Page!="world"||_snapshot is null)return;
        if(e is InputEventKey key&&key.Pressed&&!key.Echo)
        {
            if(key.Keycode==Key.Escape){_ui.CloseModal();GetViewport().SetInputAsHandled();return;}
            if(_ui.TextFocused)return;
            switch(key.PhysicalKeycode)
            {
                case Key.Key1: WorldAction("strike");break;case Key.Key2:WorldAction("power");break;case Key.Key3:WorldAction("heal");break;
                case Key.O:_ui.OpenSocial();break;case Key.M:_ui.OpenTravel();break;case Key.J:_ui.OpenJournal();break;case Key.K:_ui.OpenSkills();break;
                case Key.Key4:WorldAction("auto");break;case Key.R:WorldAction("mount");break;case Key.I:_ui.ToggleInventory();break;case Key.E:WorldAction("pickup");break;case Key.F:WorldAction("interact");break;
                case Key.Enter:_ui.FocusChat();break;case Key.Tab:SelectNearestTarget();break;
            }
        }
        if(e is not InputEventMouseButton mouse||_ui.ModalOpen)return;
        if(mouse.Pressed&&mouse.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown){_cameraSize=Mathf.Clamp(_cameraSize+(mouse.ButtonIndex==MouseButton.WheelUp?-.2f:.2f),2,8.4f);_camera.Size=_cameraSize;return;}
        if(mouse.ButtonIndex!=MouseButton.Left&&mouse.ButtonIndex!=MouseButton.Right)return;
        if(SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position)){_clickGesture.Cancel();return;}
        if(mouse.Pressed){_clickGesture.Begin(mouse,GetViewport().GetScreenTransform());return;}
        if(!_clickGesture.TryRelease(mouse))return;
        if(mouse.ButtonIndex==MouseButton.Left)
        {
            var target=_snapshot.Monsters.Where(m=>!m.Dead&&_actors.ContainsKey(m.Id)).Select(m=>(Monster:m,Distance:_camera.UnprojectPosition(_actors[m.Id].Position).DistanceTo(mouse.Position))).OrderBy(x=>x.Distance).FirstOrDefault();
            if(target.Monster is not null&&target.Distance<55){_selectedTarget=target.Monster.Id;_ui.UpdateWorld(_snapshot,_selectedTarget);return;}
            var other=_snapshot.Players.Where(p=>p.Id!=_selfId&&_actors.ContainsKey(p.Id)).FirstOrDefault(p=>_camera.UnprojectPosition(_actors[p.Id].Position).DistanceTo(mouse.Position)<45);
            if(other is not null){_ui.UpdateSelection(other.Id,other.Name);_ui.OpenSocial();return;}
            var npc=_snapshot.Npcs.Where(n=>_actors.ContainsKey(n.Id)).FirstOrDefault(n=>_camera.UnprojectPosition(_actors[n.Id].Position).DistanceTo(mouse.Position)<45);
            if(npc is not null){_=_connection.SendAsync(Op.Interact,new InteractRequest{NpcId=npc.Id});return;}
        }
        var origin=_camera.ProjectRayOrigin(mouse.Position);var direction=_camera.ProjectRayNormal(mouse.Position);if(Mathf.Abs(direction.Y)<.001f)return;
        var point=origin+direction*(-origin.Y/direction.Y);_pendingSkill=null;SendMove(new Vec3(point.X,0,-point.Z));
    }
    private void SendMove(Vec3 point)
    {
        if(_map is not null&&!_map.IsWalkable(new Vector2(point.X,point.Z))){_ui.SetStatus("前方不可通行");return;}
        QaObserveMoveRequested(point);
        _=_connection.SendAsync(Op.Move,new MoveRequest{Target=point});
    }
    private void SelectNearestTarget()
    {
        var self=_snapshot?.Players.FirstOrDefault(p=>p.Id==_selfId);if(self is null||_snapshot is null)return;
        _selectedTarget=_snapshot.Monsters.Where(m=>!m.Dead).OrderBy(m=>Vec3.Distance(m.Position,self.Position)).FirstOrDefault()?.Id??0;
    }
    private void SendCastIntent(string skill,uint targetId,Vec3 position)
    {
        string requestId=Guid.NewGuid().ToString("N");
        if(_castEffects.Count>=64)_castEffects.Clear();
        _castEffects[requestId]=(skill,RenderPosition(position));
        uint targetGeneration=0;
        if(skill!="heal"&&targetId!=_selfId)
        {
            var target=_snapshot?.Monsters.FirstOrDefault(m=>m.Id==targetId&&!m.Dead);
            if(target is null){_castEffects.Remove(requestId);_ui.SetStatus("目标已失效，请重新选择",true);return;}
            targetGeneration=target.Generation;
        }
        _=_connection.SendAsync(Op.Cast,new CastRequest{SkillId=skill,TargetId=targetId,TargetGeneration=targetGeneration,RequestId=requestId});
    }
    private void WorldAction(string action)
    {
        if(action=="toggle_music"){_audio.ToggleMute();_ui.SetStatus(_audio.Muted?"音乐与音效已静音":"音乐与音效已开启");return;}
        if(_mapLoading||_token.Length==0||_snapshot is null)return;var self=_snapshot.Players.FirstOrDefault(p=>p.Id==_selfId);if(self is null)return;
        if(action=="mount"){_=_connection.SendAsync(Op.Mount,new MountRequest{Mounted=!self.Mounted});return;}
        if(action=="auto"){_autoAttack=!_autoAttack;_ui.SetStatus(_autoAttack?"自动普攻已开启，按4关闭":"自动普攻已关闭");return;}
        if(action=="characters"){_autoAttack=false;_=_connection.SendAsync(Op.CharacterLeave,new EmptyRequest());_world.Visible=false;return;}
        if(action=="pickup")
        {var item=_snapshot.Loot.OrderBy(l=>Vec3.Distance(l.Position,self.Position)).FirstOrDefault();if(item is null){_ui.SetStatus("附近没有战利品");return;}_=_connection.SendAsync(Op.Pickup,new PickupRequest{LootId=item.Id});return;}
        if(action=="interact")
        {var npc=_snapshot.Npcs.OrderBy(n=>Vec3.Distance(n.Position,self.Position)).FirstOrDefault();if(npc is not null)_=_connection.SendAsync(Op.Interact,new InteractRequest{NpcId=npc.Id});return;}
        if(self.Dead)return;
        if(action=="heal"){SendCastIntent(action,_selfId,self.Position);return;}
        if(_selectedTarget==0)SelectNearestTarget();
        var target=_snapshot.Monsters.FirstOrDefault(m=>m.Id==_selectedTarget&&!m.Dead);if(target is null){_ui.SetStatus("没有可攻击的目标");return;}
        var skill=self.Skills.FirstOrDefault(s=>s.Id==action);
        if(self.InSafeZone||Vec3.Distance(self.Position,target.Position)>(skill?.Range??4))
        {_pendingSkill=action;SendMove(target.Position);_ui.SetStatus("正在接近目标…");return;}
        SendCastIntent(action,target.Id,target.Position);
        if(_actors.TryGetValue(_selfId,out var actor)&&_actors.TryGetValue(target.Id,out var enemy))actor.FacePoint(enemy.Position);
    }
    private async void CaptureEvidence()
    {
        if(_quitting||_treeExited||!IsInsideTree())return;
        var tree=GetTree();var owner=_connection.CaptureReceiveLease();int presentation=_presentationGeneration;
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        if(_quitting||_treeExited||!GodotObject.IsInstanceValid(this)||!IsInsideTree()||
            !ReferenceEquals(GetTree(),tree)||presentation!=_presentationGeneration||!_connection.IsReceiveGeneration(owner.Generation))return;
        var dir=ProjectSettings.GlobalizePath("user://evidence");System.IO.Directory.CreateDirectory(dir);
        string path=System.IO.Path.Combine(dir,$"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{_ui.Page}.png");
        GetViewport().GetTexture().GetImage().SavePng(path);GD.Print("QA_CAPTURE "+path);
    }
    private static string Translate(string value)=>value switch
    {
        "target_not_online"=>"对方当前不在线", "invitation_expired"=>"邀请已过期", "party_full"=>"队伍人数已满", "trade_out_of_range"=>"请靠近对方后交易", "trade_revision_changed"=>"交易物品已变化，请重新确认", "trade_not_active"=>"交易已结束或已取消", "same_account_trade"=>"同一账号角色不可互相交易", "insufficient_gold"=>"银两不足", "inventory_full"=>"行囊已满", "level_required"=>"角色等级不足",
        "invalid_credentials"=>"账号或密码不正确", "username_taken"=>"账号已存在，请直接登录", "invalid_username"=>"账号请使用3–24位字母、数字或下划线",
        "weak_password"=>"测试密码至少8位", "not_authenticated"=>"请先登录", "not_owner"=>"无法操作其他玩家的角色", "cooldown"=>"技能尚未冷却",
        "target_generation_mismatch"=>"目标已刷新，请重新选择",
        "cast_in_progress"=>"技能蓄力中，请稍候",
        "cast_interrupted"=>"移动已取消蓄力，内力与冷却不退还",
        "cast_interrupted_damage"=>"受击打断蓄力，内力与冷却不退还",
        "invalid_target"=>"目标已失效，请重新选择",
        "out_of_range"=>"距离太远，请先靠近", "line_of_sight_blocked"=>"技能目标被地形遮挡", "line_of_sight_unavailable"=>"服务器缺少视线地形，技能未施放", "insufficient_mp"=>"内力不足", "not_walkable"=>"此处不可通行", "out_of_bounds"=>"已到地图边界",
        "dead"=>"角色已倒下，请先复活", "safe_zone"=>"请离开营地安全区后战斗", "no_path"=>"道路不连通，请选择另一处目的地", "item_not_usable"=>"现在无法使用此物品", "quest_incomplete"=>"历练尚未完成", "chat_rate_limited"=>"发言太快，请稍候", "already_online"=>"此角色已经在线",
        _=>string.IsNullOrEmpty(value)?"操作未完成":value
    };
}
