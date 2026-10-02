using Jianxia2.Shared;
namespace Jianxia2.Server;
public sealed record DungeonRulesDocument
{
    public int Version {get;init;}=1;public string DungeonId {get;init;}="bandit_trial";public uint MapId {get;init;}=10003;
    public List<int> WaveCounts {get;init;}=[2,3,1];public float EnemyHpMultiplier {get;init;}=1;public float BossHpMultiplier {get;init;}=4;
    public int RewardGold {get;init;}=100;public int RewardExperience {get;init;}=60;public int MaximumActiveInstances {get;init;}=64;
}
public sealed partial class GameServer
{
    private DungeonRulesDocument _dungeonRules=new();
    private void LoadDungeonRules()
    {
        string? path=_options.DungeonRulesPath;
        if(path==null){string bundled=Path.Combine(AppContext.BaseDirectory,"data","dungeon_rules.json");if(File.Exists(bundled))path=bundled;}
        _dungeonRules=path!=null?WireJson.Decode<DungeonRulesDocument>(File.ReadAllBytes(path)):new();
        if(_dungeonRules.Version!=1||_dungeonRules.DungeonId!="bandit_trial"||_dungeonRules.WaveCounts.Count is <1 or >10||_dungeonRules.WaveCounts.Any(c=>c is <1 or >12)||!float.IsFinite(_dungeonRules.EnemyHpMultiplier)||_dungeonRules.EnemyHpMultiplier<=0||!float.IsFinite(_dungeonRules.BossHpMultiplier)||_dungeonRules.BossHpMultiplier<1||_dungeonRules.RewardGold<0||_dungeonRules.RewardExperience<0||_dungeonRules.MaximumActiveInstances is <1 or >256)throw new InvalidDataException("invalid_dungeon_rules");
    }
    private WorldZone CreateDungeonZone(DungeonRecord run)
    {
        if(!_worldZones.TryGetValue(run.MapId,out var source))throw new InvalidDataException("saved_dungeon_map_unavailable:"+run.MapId);
        return new(){Id=run.Id,Summary=source.Summary with{Name="府南剿匪·私人副本"},Rules=source.Rules,Navigation=source.Navigation,Configuration=source.Configuration,Dungeon=run};
    }
    private void RestoreDungeons()
    {
        foreach(var run in _store.State.Dungeons.Values)
        {
            if(run.Members.Count is <1 or >4||run.Members.Any(id=>!_store.State.Characters.ContainsKey(id))||run.Wave<1||run.Wave>run.TotalWaves||run.WaveCounts.Count!=run.TotalWaves)throw new InvalidDataException("invalid_saved_dungeon");
            var zone=CreateDungeonZone(run);
            foreach(var m in run.Enemies)
            {
                zone.Monsters.Add(new(){Id=m.Id,Spawn=m.Spawn,Position=m.Position,Hp=m.Hp,MaxHp=m.MaxHp,Attack=m.Attack,Experience=m.Experience,Gold=m.Gold,Level=m.Level,Boss=m.Boss,Name=m.Name,ModelPath=m.ModelPath});
                _nextMonster=Math.Max(_nextMonster,m.Id+1);
            }
            zone.Loot=run.Loot.ToDictionary(x=>x.Id);_zones[zone.Id]=zone;
        }
    }
    private void SnapshotDungeons()
    {
        foreach(var zone in _zones.Values)
        {
            var run=zone.Dungeon;if(run==null)continue;
            run.Enemies=zone.Monsters.Select(m=>new DungeonEnemyRecord{Id=m.Id,Spawn=m.Spawn,Position=m.Position,Hp=m.Hp,MaxHp=m.MaxHp,Attack=m.Attack,Experience=m.Experience,Gold=m.Gold,Level=m.Level,Boss=m.Boss,Name=m.Name,ModelPath=m.ModelPath}).ToList();run.Loot=zone.Loot.Values.ToList();
        }
    }
    private DungeonStatus? DungeonInfo(uint self)
    {
        var run=_contextZone.Dungeon;if(run==null)return null;
        return new(){InstanceId=run.Id,DungeonId=run.DungeonId,Wave=run.Wave,TotalWaves=run.TotalWaves,Completed=run.Completed,RewardClaimed=run.Claimed.Contains(self),RewardGold=run.RewardGold,RewardExperience=run.RewardExperience,ReturnMapId=run.Returns.GetValueOrDefault(self)?.MapId??Rules.MapId};
    }
    private void DungeonEnter(Peer peer,RuntimePlayer player,DungeonEnterRequest request)
    {
        if(request.DungeonId!=_dungeonRules.DungeonId){Reply(peer,Op.DungeonEnter,false,"unknown_dungeon",request.RequestId);return;}
        if(_contextZone.Dungeon is not null){Reply(peer,Op.DungeonEnter,true,"",request.RequestId);SendSnapshot(peer);return;}
        if(!IsPartyLeader(player.Record.Id)){Reply(peer,Op.DungeonEnter,false,"party_leader_required",request.RequestId);return;}
        var ids=GetPartyMembers(player.Record.Id).Distinct().ToList();var participants=new List<RuntimePlayer>();
        foreach(uint id in ids)
        {
            if(!_players.TryGetValue(id,out var member)||member.Record.Hp<=0||member.ZoneId!=player.ZoneId||Vec3.Distance(member.Record.Position,player.Record.Position)>6)
            {Reply(peer,Op.DungeonEnter,false,"party_member_not_ready",request.RequestId);return;}
            bool safe=ZoneRules.SpawnSafeRadius>0?InSafeZone(member.Record.Position):Vec3.Distance(member.Record.Position,ZoneRules.Spawn)<=6;
            if(!safe){Reply(peer,Op.DungeonEnter,false,"dungeon_requires_safe_zone",request.RequestId);return;}participants.Add(member);
        }
        if(participants.Count is <1 or >4){Reply(peer,Op.DungeonEnter,false,"invalid_party",request.RequestId);return;}
        if(_store.State.Dungeons.Count>=_dungeonRules.MaximumActiveInstances){Reply(peer,Op.DungeonEnter,false,"instance_capacity",request.RequestId);return;}
        uint mapId=_worldZones.ContainsKey(_dungeonRules.MapId)?_dungeonRules.MapId:Rules.MapId;int level=participants.Max(p=>p.Record.Level);int tier=Math.Clamp(1+(level-1)/5,1,7);
        var run=new DungeonRecord{Id="dungeon:"+Guid.NewGuid().ToString("N"),DungeonId=request.DungeonId,MapId=mapId,Level=level,Members=ids,Wave=1,TotalWaves=_dungeonRules.WaveCounts.Count,WaveCounts=_dungeonRules.WaveCounts.ToList(),EnemyHpMultiplier=_dungeonRules.EnemyHpMultiplier,BossHpMultiplier=_dungeonRules.BossHpMultiplier,RewardGold=_dungeonRules.RewardGold+20*level,RewardExperience=_dungeonRules.RewardExperience+20*level,RewardItems=[new(){DefinitionId="iron_ore",Quantity=5},new(){DefinitionId="charm_t"+tier}]};
        foreach(var member in participants)run.Returns[member.Record.Id]=new(){MapId=member.Record.MapId,Position=member.Record.Position};
        var zone=CreateDungeonZone(run);_zones.Add(zone.Id,zone);_store.State.Dungeons.Add(run.Id,run);
        try
        {
            using(var scope=EnterZone(zone))
            {
                SpawnDungeonWave(run);
                foreach(var member in participants){member.Record.ZoneId=zone.Id;member.Record.MapId=mapId;member.Record.Position=SafeSpawn(ZoneRules.Spawn);member.Destination=member.Record.Position;member.Waypoints.Clear();member.ProtectedUntil=Now+ZoneRules.ReviveProtectionMs;}
            }
            foreach(var member in participants)OnSocialZoneChange(member.Record.Id);
            SavePersistentState();Reply(peer,Op.DungeonEnter,true,"",request.RequestId);
            foreach(var member in participants)if(_peers.TryGetValue(member.PeerId,out var memberPeer))SendSnapshot(memberPeer);
        }
        catch
        {
            foreach(var member in participants){var back=run.Returns[member.Record.Id];member.Record.ZoneId="";member.Record.MapId=back.MapId;member.Record.Position=back.Position;member.Destination=back.Position;member.Waypoints.Clear();}
            _zones.Remove(zone.Id);_store.State.Dungeons.Remove(run.Id);throw;
        }
    }
    private void SpawnDungeonWave(DungeonRecord run)
    {
        _monsters.Clear();int count=run.WaveCounts[run.Wave-1]+Math.Max(0,run.Members.Count-1);bool final=run.Wave==run.TotalWaves;
        List<Vec3> points;
        if(_navigation!=null)points=_navigation.SampleSpawnPoints(ZoneRules.Spawn,count,Math.Max(ZoneRules.SpawnSafeRadius+4,7),30);
        else points=Enumerable.Range(0,count).Select(i=>SafeSpawn(ZoneRules.Spawn with{X=ZoneRules.Spawn.X+MathF.Cos(i*2*MathF.PI/count)*8,Z=ZoneRules.Spawn.Z+MathF.Sin(i*2*MathF.PI/count)*8})).ToList();
        if(points.Count<count)throw new InvalidDataException("insufficient_dungeon_spawn_points");
        float partyScale=1+.5f*(run.Members.Count-1);
        for(int i=0;i<count;i++)
        {
            bool boss=final&&i==0;int hp=Math.Max(1,(int)MathF.Round((Rules.MonsterHp+(run.Level-1)*15)*run.EnemyHpMultiplier*partyScale*(boss?run.BossHpMultiplier:1)));
            _monsters.Add(new(){Id=_nextMonster++,Spawn=points[i],Position=points[i],Hp=hp,MaxHp=hp,Attack=Math.Max(0,Rules.MonsterAttack+(run.Level-1)*2)*(boss?2:1),Level=run.Level,Boss=boss,Experience=(Rules.KillExperience+(run.Level-1)*5)*(boss?5:1),Gold=(Rules.LootGold+run.Level-1)*(boss?5:1),Name=boss?"副本寨主":"第"+run.Wave+"波·山寨守卫",ModelPath=boss?_contextZone.Configuration.BossModelPath:_contextZone.Configuration.MonsterModelPath});
        }
    }
    private void AdvanceDungeonIfCleared()
    {
        var run=_contextZone.Dungeon;if(run==null||run.Completed||_monsters.Any(m=>m.Hp>0))return;
        if(run.Wave>=run.TotalWaves){run.Completed=true;return;}
        run.Wave++;SpawnDungeonWave(run);
    }
    private void DungeonLeave(Peer peer,RuntimePlayer player,string requestId)
    {
        var run=_contextZone.Dungeon;if(run==null||!run.Members.Contains(player.Record.Id)){Reply(peer,Op.DungeonLeave,false,"not_in_dungeon",requestId);return;}
        var c=player.Record;var back=run.Returns[c.Id];var target=_worldZones.GetValueOrDefault(back.MapId,HomeZone);
        c.ZoneId="";c.MapId=target.Summary.MapId;using(var scope=EnterZone(target)){c.Position=SafeSpawn(back.Position);player.Destination=c.Position;player.Waypoints.Clear();player.ProtectedUntil=Now+ZoneRules.ReviveProtectionMs;}
        run.Left.Add(c.Id);OnSocialZoneChange(c.Id);
        if(run.Members.All(id=>run.Left.Contains(id))){_zones.Remove(run.Id);_store.State.Dungeons.Remove(run.Id);}
        SavePersistentState();Reply(peer,Op.DungeonLeave,true,"",requestId);SendSnapshot(peer);
    }
    private void DungeonClaim(Peer peer,RuntimePlayer player,EmptyRequest request)
    {
        var run=_contextZone.Dungeon;var c=player.Record;
        if(run==null||!run.Members.Contains(c.Id)||run.Left.Contains(c.Id)){Reply(peer,Op.DungeonClaim,false,"not_in_dungeon",request.RequestId);return;}
        if(!BeginEconomy(peer,c,Op.DungeonClaim,request,out string hash))return;
        if(!run.Completed){Reply(peer,Op.DungeonClaim,false,"dungeon_not_complete",request.RequestId);return;}
        if(run.Claimed.Contains(c.Id)){Reply(peer,Op.DungeonClaim,false,"reward_already_claimed",request.RequestId);return;}
        if(!AddItems(c.Inventory,run.RewardItems,out var inventory,out uint next)){Reply(peer,Op.DungeonClaim,false,"inventory_full",request.RequestId);return;}
        int gold=checked(c.Gold+run.RewardGold);var before=run.Claimed.ToHashSet();
        CommitEconomy(peer,c,Op.DungeonClaim,request,hash,()=>{c.Gold=gold;c.Inventory=inventory;_store.State.NextItemId=next;AwardExperience(c,run.RewardExperience);run.Claimed.Add(c.Id);},()=>run.Claimed=before);
    }
}
