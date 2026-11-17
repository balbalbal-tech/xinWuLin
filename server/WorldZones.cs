using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Server;

public sealed record WorldRulesDocument { public int Version {get;init;}=1; public List<ZoneRule> Zones {get;init;}=[]; }
public sealed record ZoneRule
{
    public uint MapId {get;init;} public int RecommendedLevel {get;init;}=1; public int MinimumLevel {get;init;}=1;
    public int MonsterLevel {get;init;}=1; public int MonsterCount {get;init;}=4; public bool AddBoss {get;init;}=true;
    public string MonsterName {get;init;}="山野劫匪"; public string BossName {get;init;}="山寨首领";
    public string MonsterModelPath {get;init;}=""; public string BossModelPath {get;init;}="";
}
public sealed partial class GameServer
{
    private readonly Dictionary<string,WorldZone> _zones=[];
    private readonly Dictionary<uint,WorldZone> _worldZones=[];
    private WorldZone _contextZone=null!;
    private uint _nextMonster=1000001;
    private GameRules ZoneRules=>_contextZone.Rules;
    private WorldZone HomeZone=>_worldZones[Rules.MapId];
    private bool ExpandedWorld=>_options.CatalogPath!=null;
    private sealed class WorldZone
    {
        public required string Id; public required MapSummary Summary; public required GameRules Rules;
        public NavigationSurface? Navigation; public List<RuntimeMonster> Monsters=[]; public Dictionary<uint,LootState> Loot=[]; public Queue<ChatLine> Chat=[];
        public ZoneRule Configuration=new();
        public DungeonRecord? Dungeon;
    }
    private readonly struct ZoneScope : IDisposable
    {
        private readonly GameServer _owner;private readonly WorldZone _previous;
        public ZoneScope(GameServer owner,WorldZone zone){_owner=owner;_previous=owner._contextZone;owner._contextZone=zone;}
        public void Dispose()=>_owner._contextZone=_previous;
    }
    private ZoneScope EnterZone(WorldZone zone)=>new(this,zone);
    private WorldZone ZoneOf(CharacterRecord record)
    {
        if(record.ZoneId.Length>0&&_zones.TryGetValue(record.ZoneId,out var zone)&&zone.Dungeon is { } run&&run.Members.Contains(record.Id)&&!run.Left.Contains(record.Id))return zone;
        return _worldZones.GetValueOrDefault(record.MapId,HomeZone);
    }
    private WorldZone PeerZone(Peer peer)=>peer.CharacterId is uint id&&_players.TryGetValue(id,out var player)?ZoneOf(player.Record):HomeZone;
    private bool InCurrentZone(RuntimePlayer player)=>ZoneOf(player.Record).Id==_contextZone.Id;
    private void LoadZones(NavigationSurface? initialNavigation)
    {
        var home=new WorldZone{Id="world:"+Rules.MapId,Summary=new(){MapId=Rules.MapId,Name="武林盟",Spawn=Rules.Spawn,RecommendedLevel=1},Rules=Rules,Navigation=initialNavigation};
        _worldZones.Add(Rules.MapId,home);_zones.Add(home.Id,home);_contextZone=home;
        if(_options.CatalogPath==null){PopulateZone(home,null);return;}
        string catalogPath=Path.GetFullPath(_options.CatalogPath),root=Path.GetDirectoryName(catalogPath)!;
        var config=_options.WorldRulesPath is { } rulesPath&&File.Exists(rulesPath)?WireJson.Decode<WorldRulesDocument>(File.ReadAllBytes(rulesPath)):new();
        if(config.Version!=1)throw new InvalidDataException("unsupported_world_rules_version");
        using var document=JsonDocument.Parse(File.ReadAllBytes(catalogPath));int index=0;
        _worldZones.Clear();_zones.Clear();
        foreach(var entry in document.RootElement.GetProperty("maps").EnumerateArray())
        {
            if(entry.GetProperty("status").GetString()!="converted")continue;
            uint mapId=entry.GetProperty("id").GetUInt32();string asset=entry.GetProperty("path").GetString()??"";
            const string prefix="res://assets/maps/";if(!asset.StartsWith(prefix,StringComparison.Ordinal))throw new InvalidDataException("invalid_map_asset_path");
            string file=Path.GetFullPath(Path.Combine(root,asset[prefix.Length..]));
            if(!file.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.Ordinal)||!File.Exists(file))throw new InvalidDataException("catalog_map_missing:"+mapId);
            var nav=entry.GetProperty("navigation");var bounds=nav.GetProperty("bounds").EnumerateArray().Select(x=>x.GetSingle()).ToArray();var spawn=nav.GetProperty("spawn").EnumerateArray().Select(x=>x.GetSingle()).ToArray();
            if(bounds.Length!=4||spawn.Length!=2)throw new InvalidDataException("invalid_map_metadata");
            var surface=NavigationSurface.Load(file);
            if(surface.ValidatedSpawn is { } nativeSpawn)spawn=[nativeSpawn.X,nativeSpawn.Z];
            var rule=config.Zones.FirstOrDefault(z=>z.MapId==mapId)??new ZoneRule{MapId=mapId,RecommendedLevel=index+1,MonsterLevel=index+1};index++;
            if(rule.MonsterCount<0||rule.MonsterCount>20||rule.MonsterLevel<1||rule.MonsterLevel>100||rule.MinimumLevel<1)throw new InvalidDataException("invalid_zone_rules");
            var zr=Rules with{MapId=mapId,Spawn=new(spawn[0],0,spawn[1]),MinX=bounds[0],MinZ=bounds[1],MaxX=bounds[2],MaxZ=bounds[3],MonsterHp=Rules.MonsterHp+(rule.MonsterLevel-1)*15,MonsterAttack=Rules.MonsterAttack+(rule.MonsterLevel-1)*2,KillExperience=Rules.KillExperience+(rule.MonsterLevel-1)*5,LootGold=Rules.LootGold+rule.MonsterLevel-1};
            ValidateRules(zr);
            var zone=new WorldZone{Id="world:"+mapId,Summary=new(){MapId=mapId,Name=entry.GetProperty("displayName").GetString()??mapId.ToString(),AssetPath=asset,Spawn=zr.Spawn,RecommendedLevel=rule.RecommendedLevel,MinimumLevel=rule.MinimumLevel},Rules=zr,Navigation=surface,Configuration=rule};
            if(!zone.Navigation.Contains(zr.Spawn.X,zr.Spawn.Z))throw new InvalidDataException("catalog_spawn_not_walkable:"+mapId);
            _worldZones[mapId]=zone;_zones[zone.Id]=zone;PopulateZone(zone,rule);
        }
        if(!_worldZones.ContainsKey(Rules.MapId))throw new InvalidDataException("home_map_unavailable");
        _contextZone=HomeZone;
    }
    private void PopulateZone(WorldZone zone,ZoneRule? config)
    {
        using var scope=EnterZone(zone);int count=config==null?ZoneRules.MonsterSpawns.Count:config.MonsterCount+(config.AddBoss?1:0);
        var spawns=config==null?ZoneRules.MonsterSpawns:zone.Navigation!.SampleSpawnPoints(ZoneRules.Spawn,count,Math.Max(ZoneRules.SpawnSafeRadius+6,9),40);
        if(config!=null&&spawns.Count<count)throw new InvalidDataException("insufficient_reachable_monster_spawns:"+zone.Summary.MapId);
        for(int i=0;i<spawns.Count;i++)
        {
            bool boss=config?.AddBoss==true&&i==spawns.Count-1;bool elite=config!=null&&!boss&&i==Math.Max(0,spawns.Count-2);
            int hp=ZoneRules.MonsterHp*(boss?5:elite?2:1);int attack=ZoneRules.MonsterAttack*(boss?2:1);
            zone.Monsters.Add(new(){Id=_nextMonster++,Generation=1,Spawn=SafeSpawn(spawns[i]),Position=SafeSpawn(spawns[i]),Hp=hp,MaxHp=hp,Attack=attack,Level=config?.MonsterLevel??1,Boss=boss,Elite=elite,Experience=ZoneRules.KillExperience*(boss?5:elite?2:1),Gold=ZoneRules.LootGold*(boss?5:elite?2:1),Name=boss?config!.BossName:elite?"精英·"+config!.MonsterName:config?.MonsterName??"山野劫匪",ModelPath=boss?config!.BossModelPath:config?.MonsterModelPath??""});
        }
    }
    private void MapList(Peer peer,string requestId)=>Send(peer,Op.MapListResult,new MapListResult{RequestId=requestId,CurrentMapId=peer.CharacterId is uint id?_store.State.Characters[id].MapId:Rules.MapId,Maps=_worldZones.Values.OrderBy(z=>z.Summary.RecommendedLevel).ThenBy(z=>z.Summary.MapId).Select(z=>z.Summary with{OnlinePlayers=_players.Values.Count(p=>ZoneOf(p.Record).Id==z.Id)}).ToList()});
    private void Travel(Peer peer,RuntimePlayer player,TravelRequest request,long now)
    {
        var c=player.Record;
        if(_contextZone.Dungeon!=null){Reply(peer,Op.Travel,false,"leave_dungeon_first",request.RequestId);return;}
        if(c.Hp<=0){Reply(peer,Op.Travel,false,"dead",request.RequestId);return;}
        if(!_worldZones.TryGetValue(request.MapId,out var target)){Reply(peer,Op.Travel,false,"map_unavailable",request.RequestId);return;}
        if(c.Level<target.Summary.MinimumLevel){Reply(peer,Op.Travel,false,"level_required",request.RequestId);return;}
        bool safe=ZoneRules.SpawnSafeRadius>0?InSafeZone(c.Position):Vec3.Distance(c.Position,ZoneRules.Spawn)<=6;
        if(!safe){Reply(peer,Op.Travel,false,"travel_requires_safe_zone",request.RequestId);return;}
        if(now-player.LastTravel<1000){Reply(peer,Op.Travel,false,"travel_cooldown",request.RequestId);return;}
        if(target.Id!=_contextZone.Id)
        {
            OnSocialZoneChange(c.Id);
            c.MapId=target.Summary.MapId;c.ZoneId="";using var scope=EnterZone(target);c.Position=SafeSpawn(ZoneRules.Spawn);player.Destination=c.Position;player.Waypoints.Clear();player.ProtectedUntil=now+ZoneRules.ReviveProtectionMs;
        }
        player.LastTravel=now;SavePersistentState();Reply(peer,Op.Travel,true,"",request.RequestId);SendSnapshot(peer);
    }
    private void SavePersistentState(){SnapshotDungeons();_store.Save();}
}
