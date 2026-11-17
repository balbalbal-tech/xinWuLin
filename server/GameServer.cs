using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using Jianxia2.Shared;
namespace Jianxia2.Server;

public sealed record ServerOptions
{
    public bool UnityCombat {get;init;}
    public string? NativeCombatRulesPath {get;init;}
    public bool UnityRuntime {get;init;}
    public string? UnityDataDirectory {get;init;}
    public int Port {get;init;}=9001;
    public string ListenAddress {get;init;}="127.0.0.1";
    public bool AllowInsecureNetwork {get;init;}=false;
    public string DataDirectory {get;init;}=Path.Combine(AppContext.BaseDirectory,"runtime");
    public string? RulesPath {get;init;}
    public string? NavigationPath {get;init;}
    public string? CatalogPath {get;init;}
    public string? WorldRulesPath {get;init;}
    public string? EconomyRulesPath {get;init;}
    public string? DungeonRulesPath {get;init;}
}
public sealed partial class GameServer : IAsyncDisposable
{
    private readonly ServerOptions _options;
    private readonly StateStore _store;
    private readonly object _gate=new();
    private readonly Dictionary<long,Peer> _peers=[];
    private readonly Dictionary<string,Ticket> _tickets=[];
    private readonly Dictionary<uint,RuntimePlayer> _players=[];
    private List<RuntimeMonster> _monsters=>_contextZone.Monsters;
    private Dictionary<uint,LootState> _loot=>_contextZone.Loot;
    private Queue<ChatLine> _chat=>_contextZone.Chat;
    private readonly ConcurrentDictionary<long,Task> _clientTasks=[];
    private readonly CancellationTokenSource _stop=new();
    private NavigationSurface? _navigation=>_contextZone.Navigation;
    private const int InventoryCapacity=100;
    private TcpListener? _listener;
    private Task? _acceptTask,_tickTask;
    private long _nextPeer,_tick,_chatSequence,_actionSequence;
    private long _lastSave,_lastRegen;
    private bool _started,_stopped;
    public GameRules Rules {get;}
    public int Port=>_listener is null?0:((IPEndPoint)_listener.LocalEndpoint).Port;

    public GameServer(ServerOptions options)
    {
        _options=options;
        if(options.UnityCombat&&!options.UnityRuntime)throw new InvalidDataException("unity_combat_requires_unity_runtime");
        Rules=options.RulesPath is { } p&&File.Exists(p)?WireJson.Decode<GameRules>(File.ReadAllBytes(p)):new();
        if(options.UnityRuntime)Rules=LoadUnityRuntime(Rules);
        ValidateRules(Rules);
        var initialNavigation=options.NavigationPath is { } nav?NavigationSurface.Load(nav):null;
        _store=new(options.DataDirectory,options.UnityRuntime?"unity-source":"demo-fixture");
        if(options.UnityRuntime&&!options.UnityCombat&&(_store.State.NativeMonsters.Count>0||_store.State.Characters.Values.Any(c=>c.NativeCombatInitialized)))throw new InvalidDataException("native_combat_save_requires_combat_mode");
        if(options.UnityRuntime){LoadUnityZones();if(options.UnityCombat)LoadUnityCombatWorld();}
        else {LoadEconomyRules();LoadZones(initialNavigation);LoadDungeonRules();RestoreDungeons();}
    }
    public Task StartAsync(CancellationToken cancellationToken=default)
    {
        if(_started)throw new InvalidOperationException("server_already_started");_started=true;
        cancellationToken.Register(()=>_stop.Cancel());
        if(!IPAddress.TryParse(_options.ListenAddress,out var listen))throw new ArgumentException("listen_address_must_be_ip_literal");
        if(!IPAddress.IsLoopback(listen)&&!_options.AllowInsecureNetwork)throw new InvalidOperationException("non_loopback_requires_allow_insecure_network");
        _listener=new TcpListener(listen,_options.Port);_listener.Start();
        _acceptTask=AcceptLoop();_tickTask=TickLoop();return Task.CompletedTask;
    }
    public async Task StopAsync()
    {
        if(_stopped)return;_stopped=true;_stop.Cancel();_listener?.Stop();
        lock(_gate)foreach(var peer in _peers.Values.ToArray())peer.Close();
        var tasks=_clientTasks.Values.ToList();if(_acceptTask!=null)tasks.Add(_acceptTask);if(_tickTask!=null)tasks.Add(_tickTask);
        try{await Task.WhenAll(tasks);}catch(OperationCanceledException){}catch(SocketException){}catch(ObjectDisposedException){}
        lock(_gate)SavePersistentState();
    }
    public async ValueTask DisposeAsync(){await StopAsync();_stop.Dispose();}
    private async Task AcceptLoop()
    {
        try
        {
            while(!_stop.IsCancellationRequested)
            {
                var client=await _listener!.AcceptTcpClientAsync(_stop.Token);client.NoDelay=true;
                long id=Interlocked.Increment(ref _nextPeer);Peer peer=new(id,client);
                lock(_gate)
                {
                    if(_peers.Count>=Rules.MaxPlayers*2){client.Dispose();continue;}
                    _peers.Add(id,peer);
                }
                var task=RunPeer(peer);_clientTasks[id]=task;
                _=task.ContinueWith(_=>_clientTasks.TryRemove(id,out var unused),TaskScheduler.Default);
            }
        }
        catch(OperationCanceledException){}catch(SocketException)when(_stop.IsCancellationRequested){}catch(ObjectDisposedException)when(_stop.IsCancellationRequested){}
    }
    private async Task RunPeer(Peer peer)
    {
        using var linked=CancellationTokenSource.CreateLinkedTokenSource(_stop.Token,peer.Closed.Token);
        Task writer=peer.WriteLoop(linked.Token);
        try
        {
            while(!linked.IsCancellationRequested)
            {
                using var timeout=CancellationTokenSource.CreateLinkedTokenSource(linked.Token);timeout.CancelAfter(TimeSpan.FromMinutes(5));
                Packet? packet=await FrameCodec.ReadAsync(peer.Stream,timeout.Token);if(packet==null)break;
                long now=Now;
                lock(_gate)
                {
                    if(now-peer.WindowStart>=1000){peer.WindowStart=now;peer.WindowCount=0;}
                    if(++peer.WindowCount>60){peer.Close();break;}
                    Handle(peer,packet,now);
                }
            }
        }
        catch(Exception ex)when(ex is IOException or SocketException or OperationCanceledException or ObjectDisposedException or InvalidDataException){}
        finally
        {
            lock(_gate){RemovePlayer(peer);_peers.Remove(peer.Id);SavePersistentState();}
            peer.Close();try{await writer;}catch(Exception ex)when(ex is IOException or SocketException or OperationCanceledException or ObjectDisposedException){}
            peer.Client.Dispose();
        }
    }
    private void Handle(Peer peer,Packet packet,long now)
    {
        string requestId="";
        try
        {
            using var zoneScope=EnterZone(PeerZone(peer));
            peer.CurrentOp=packet.Opcode;
            if(packet.Opcode<1000){HandleLegacy(peer,packet);return;}
            var metadata=packet.Json<Versioned>();requestId=metadata.RequestId??"";
            if(requestId.Length>64){Reply(peer,packet.Opcode,false,"request_id_too_long","");return;}
            if(metadata.Version!=1){Reply(peer,packet.Opcode,false,"unsupported_version",requestId);return;}
            if(requestId.Length>0&&peer.Replies.TryGetValue(requestId,out var prior))
            {
                if(prior.Op!=packet.Opcode)peer.Enqueue(FrameCodec.EncodeJson(Op.Result,new ActionResult{RequestOpcode=packet.Opcode,Success=false,Error="request_id_reused",RequestId=requestId}));else peer.Enqueue(prior.Frame);
                return;
            }
            switch(packet.Opcode)
            {
                case Op.AuthRegister: Authenticate(peer,packet.Json<AuthRequest>(),true,now);return;
                case Op.AuthLogin: Authenticate(peer,packet.Json<AuthRequest>(),false,now);return;
                case Op.AuthResume: Resume(peer,packet.Json<ResumeRequest>(),now);return;
                case Op.Logout: Logout(peer,requestId);return;
                case Op.Ping: Send(peer,Op.Pong,new ActionResult{RequestOpcode=Op.Ping,Success=true,RequestId=requestId});return;
            }
            if(peer.Account==null){Reply(peer,packet.Opcode,false,"authentication_required",requestId);return;}
            if(_options.UnityRuntime&&BlockUnsupportedUnityOperation(peer,packet.Opcode,requestId))return;
            if(HandleSocial(peer,packet,now,requestId))return;
            switch(packet.Opcode)
            {
                case Op.MapList: MapList(peer,requestId);return;
                case Op.CharacterCreate: CreateCharacter(peer,packet.Json<CharacterCreateRequest>());return;
                case Op.CharacterList: SendCharacters(peer,requestId);return;
                case Op.CharacterSelect: SelectCharacter(peer,packet.Json<CharacterSelectRequest>());return;
                case Op.CharacterLeave: RemovePlayer(peer);SavePersistentState();Reply(peer,Op.CharacterLeave,true,"",requestId);SendCharacters(peer,"");return;
                case Op.CharacterArchive: CharacterLifecycle(peer,packet.Json<CharacterLifecycleRequest>(),true);return;
                case Op.CharacterRestore: CharacterLifecycle(peer,packet.Json<CharacterLifecycleRequest>(),false);return;
            }
            if(peer.CharacterId==null||!_players.TryGetValue(peer.CharacterId.Value,out var player)){Reply(peer,packet.Opcode,false,"character_required",requestId);return;}
            switch(packet.Opcode)
            {
                case Op.Travel: Travel(peer,player,packet.Json<TravelRequest>(),now);break;
                case Op.ShopCatalog: ShopCatalog(peer,player,packet.Json<ShopRequest>());break;
                case Op.ShopBuy: ShopBuy(peer,player,packet.Json<ShopBuyRequest>());break;
                case Op.ShopSell: ShopSell(peer,player,packet.Json<ShopSellRequest>());break;
                case Op.Forge: Forge(peer,player,packet.Json<ForgeRequest>());break;
                case Op.SkillUpgrade: SkillUpgrade(peer,player,packet.Json<SkillUpgradeRequest>());break;
                case Op.DungeonEnter: DungeonEnter(peer,player,packet.Json<DungeonEnterRequest>());break;
                case Op.DungeonLeave: DungeonLeave(peer,player,requestId);break;
                case Op.DungeonClaim: DungeonClaim(peer,player,packet.Json<EmptyRequest>());break;
                case Op.Move: Move(peer,player,packet.Json<MoveRequest>());break;
                case Op.Cast: Cast(peer,player,packet.Json<CastRequest>(),now);break;
                case Op.Revive: Revive(peer,player,requestId);break;
                case Op.Equip: Equip(peer,player,packet.Json<EquipRequest>());break;
                case Op.Mount: Mount(peer,player,packet.Json<MountRequest>());break;
                case Op.UseItem: UseItem(peer,player,packet.Json<UseItemRequest>());break;
                case Op.Pickup: Pickup(peer,player,packet.Json<PickupRequest>());break;
                case Op.Quest: Quest(peer,player,packet.Json<QuestRequest>());break;
                case Op.Interact: Interact(peer,player,packet.Json<InteractRequest>());break;
                case Op.ChatSend: Chat(peer,player,packet.Json<ChatRequest>(),now);break;
                default: Reply(peer,packet.Opcode,false,"unsupported_opcode",requestId);break;
            }
        }
        catch(Exception ex)when(ex is JsonException or InvalidDataException or ArgumentException or OverflowException)
        {Reply(peer,packet.Opcode,false,"malformed_payload",requestId);}
    }
    private void HandleLegacy(Peer peer,Packet packet)
    {
        var reader=new LegacyReader(packet.Payload);
        switch(packet.Opcode)
        {
            case 1:
                int version=reader.I32();reader.RequireEnd();peer.Enqueue(FrameCodec.Encode(2,new LegacyWriter().I32(version==1?0:1).ToArray()));break;
            case 3:
                reader.RequireEnd();peer.Enqueue(FrameCodec.Encode(4,new LegacyWriter().I64(Now).ToArray()));break;
            case 22:
                // Intentionally do not misrepresent the source's empty credential fields as authentication.
                peer.Enqueue(FrameCodec.Encode(23,new LegacyWriter().U32(0).I32(1).String16("Use reconstruction protocol v1 authentication").Bytes16([]).ToArray()));break;
            default: Reply(peer,packet.Opcode,false,"legacy_operation_not_enabled","");break;
        }
    }
    private void Reply(Peer peer,ushort op,bool success,string error,string requestId,string message="")=>Send(peer,Op.Result,new ActionResult{RequestOpcode=op,Success=success,Error=error,RequestId=requestId,Message=message});
    private void Send<T>(Peer peer,ushort op,T value)where T:Versioned
    {
        byte[] frame=FrameCodec.EncodeJson(op,value);peer.Enqueue(frame);
        if(value.RequestId is {Length:>0})
        {
            if(peer.Replies.Count>=128)peer.Replies.Remove(peer.Replies.Keys.First());
            peer.Replies[value.RequestId]=(peer.CurrentOp,frame);
        }
    }
    private static long Now=>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    private sealed record Ticket(string Account,long ExpiresAt);
    private sealed class RuntimePlayer {public UnityTalkChallenge? NativeTalk;public NativePendingCast? NativeCast;public DemoPendingCast? PendingDemoCast;public long NativeActionUntil;public required CharacterRecord Record;public Vec3 Destination;public Queue<Vec3> Waypoints=new();public long PeerId;public long LastChat;public long LastPotion;public long ProtectedUntil;public long LastTravel;public string LastAction="";public long LastActionSequence;public string ZoneId=>Record.ZoneId.Length>0?Record.ZoneId:"world:"+Record.MapId;}
    private sealed record DemoPendingCast(string SkillId,uint TargetId,uint TargetGeneration,long ImpactAtUnixMs,long PeerId,string RequestId);
    private sealed class RuntimeMonster {public uint Id,Generation=1;public Vec3 Spawn,Position;public int Hp,MaxHp,Attack,Experience,Gold,Level=1;public bool Elite,Boss;public string Name="山野劫匪",ModelPath="";public long RespawnAt,AttackReadyAt;}
    private sealed class Peer
    {
        public readonly long Id;public readonly TcpClient Client;public readonly NetworkStream Stream;public readonly CancellationTokenSource Closed=new();
        private readonly Channel<byte[]> _out=Channel.CreateBounded<byte[]>(new BoundedChannelOptions(128){SingleReader=true,SingleWriter=false,FullMode=BoundedChannelFullMode.Wait});
        public string? Account;public uint? CharacterId;public string? TokenHash;public int AuthAttempts,WindowCount;public long AuthWindow,WindowStart;public ushort CurrentOp;
        public readonly Dictionary<string,(ushort Op,byte[] Frame)> Replies=[];
        public Peer(long id,TcpClient client){Id=id;Client=client;Stream=client.GetStream();}
        public void Enqueue(byte[] frame){if(!_out.Writer.TryWrite(frame))Close();}
        public void Close(){if(Closed.IsCancellationRequested)return;Closed.Cancel();_out.Writer.TryComplete();Client.Close();}
        public async Task WriteLoop(CancellationToken ct){await foreach(var frame in _out.Reader.ReadAllAsync(ct))await Stream.WriteAsync(frame,ct);}
    }
    private static void ValidateRules(GameRules r)
    {
        if(!r.Spawn.IsFinite||!float.IsFinite(r.MinX)||!float.IsFinite(r.MaxX)||!float.IsFinite(r.MinZ)||!float.IsFinite(r.MaxZ)||r.MinX>=r.MaxX||r.MinZ>=r.MaxZ||r.Spawn.X<r.MinX||r.Spawn.X>r.MaxX||r.Spawn.Z<r.MinZ||r.Spawn.Z>r.MaxZ)throw new InvalidDataException("invalid_world_bounds");
        if(!float.IsFinite(r.TickSeconds)||r.TickSeconds<0.03f||r.TickSeconds>1||!float.IsFinite(r.MoveSpeed)||r.MoveSpeed<=0||r.MoveSpeed>50||r.MaxPlayers<1||r.MaxPlayers>32||r.PlayerMaxHp<1||r.PlayerMaxMp<1||r.MonsterHp<1||r.ChatMaxLength<1||r.ChatMaxLength>500||r.Skills.Count==0)throw new InvalidDataException("invalid_game_rules");
        if(r.Skills.Any(s=>string.IsNullOrEmpty(s.Id)||s.MpCost<0||s.CooldownMs<0||s.CastTimeMs<0||s.CastTimeMs>5000||s.CastTimeMs>0&&s.HealAmount>0||(s.InterruptOnMove||s.InterruptOnDamage)&&s.CastTimeMs==0||!float.IsFinite(s.Range)||s.Range<0||!float.IsFinite(s.DamageMultiplier)||s.DamageMultiplier<0||s.HealAmount<0))throw new InvalidDataException("invalid_skill_rules");
        if(!float.IsFinite(r.SpawnSafeRadius)||r.SpawnSafeRadius<0||r.ReviveProtectionMs<0)throw new InvalidDataException("invalid_protection_rules");
        if(r.VisiblePlayerLimit<1||r.VisiblePlayerLimit>32||!float.IsFinite(r.AoiRadius)||r.AoiRadius<0)throw new InvalidDataException("invalid_aoi_rules");
        if(!float.IsFinite(r.MountSpeedMultiplier)||r.MountSpeedMultiplier<=0||r.MountSpeedMultiplier>5)throw new InvalidDataException("invalid_mount_rules");
    }
}
