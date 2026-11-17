using Jianxia2.Shared;
namespace Jianxia2.Server;
public sealed partial class GameServer
{
    private async Task TickLoop()
    {
        using var timer=new PeriodicTimer(TimeSpan.FromSeconds(Rules.TickSeconds));
        try
        {
            while(await timer.WaitForNextTickAsync(_stop.Token))
            {
                lock(_gate)
                {
                    long now=Now;_tick++;
                    // Fixed bounded step: lag cannot turn into a large teleport.
                    float dt=Rules.TickSeconds;
                    foreach(var zone in _zones.Values.ToArray())
                    {
                    using var zoneScope=EnterZone(zone);
                    foreach(var player in _players.Values.Where(InCurrentZone))
                    {
                        var c=player.Record;
                        if(c.Hp<=0){player.Destination=c.Position;player.Waypoints.Clear();c.Mounted=false;continue;}
                        float budget=MoveSpeed(c)*dt;
                        while(player.Waypoints.Count>0&&budget>0.00001f)
                        {
                            Vec3 waypoint=player.Waypoints.Peek();float distance=Vec3.Distance(c.Position,waypoint);var next=Step(c.Position,waypoint,budget);
                            if(!ValidPoint(next)||(_navigation!=null&&!_navigation.ContainsSegment(c.Position,next))){player.Waypoints.Clear();player.Destination=c.Position;break;}
                            c.Position=next;budget-=Math.Min(budget,distance);
                            if(Vec3.Distance(c.Position,waypoint)<0.001f)player.Waypoints.Dequeue();else break;
                        }
                        if(player.Waypoints.Count==0)player.Destination=c.Position;
                    }
                    if(_options.UnityCombat)TickUnityCombat(now);
                    else TickDemoSkillCasts(now);
                    foreach(var monster in _monsters)
                    {
                        if(monster.Hp<=0)
                        {
                            if(_contextZone.Dungeon==null&&now>=monster.RespawnAt){monster.Generation=checked(monster.Generation+1);monster.Hp=monster.MaxHp;monster.Position=monster.Spawn;monster.AttackReadyAt=now+ZoneRules.MonsterAttackCooldownMs;monster.RespawnAt=0;}
                            continue;
                        }
                        var target=_players.Values.Where(p=>InCurrentZone(p)&&p.Record.Hp>0&&!InSafeZone(p.Record.Position)&&p.ProtectedUntil<=now).OrderBy(p=>Vec3.Distance(monster.Position,p.Record.Position)).FirstOrDefault();
                        if(target==null||Vec3.Distance(monster.Position,target.Record.Position)>ZoneRules.MonsterAggroRange)
                        {
                            var next=MonsterStep(monster.Position,monster.Spawn,ZoneRules.MonsterMoveSpeed*dt);
                            // A leash reset prevents an enemy stranded by the camp exclusion circle
                            // from waiting next to the revive point forever.
                            monster.Position=Vec3.Distance(next,monster.Position)<0.0001f&&Vec3.Distance(monster.Position,monster.Spawn)>0.01f?monster.Spawn:next;continue;
                        }
                        float distance=Vec3.Distance(monster.Position,target.Record.Position);
                        if(distance>ZoneRules.MonsterAttackRange)monster.Position=MonsterStep(monster.Position,target.Record.Position,ZoneRules.MonsterMoveSpeed*dt);
                        else if(now>=monster.AttackReadyAt)
                        {
                            int previousHp=target.Record.Hp;target.Record.Hp=Math.Max(0,target.Record.Hp-(monster.Attack<=0?0:Math.Max(1,monster.Attack-Defense(target.Record))));monster.AttackReadyAt=now+ZoneRules.MonsterAttackCooldownMs;
                            if(target.Record.Hp<previousHp&&target.PendingDemoCast is { } pending&&ZoneRules.Skills.FirstOrDefault(s=>s.Id==pending.SkillId)?.InterruptOnDamage==true)InterruptDemoCast(target,"cast_interrupted_damage");
                            if(target.Record.Hp==0){target.Destination=target.Record.Position;target.Waypoints.Clear();target.Record.Mounted=false;}
                        }
                    }
                    foreach(var id in _loot.Where(x=>x.Value.ExpiresAtUnixMs<=now).Select(x=>x.Key).ToArray())_loot.Remove(id);
                    }
                    if(now-_lastRegen>=1000)
                    {
                        _lastRegen=now;foreach(var player in _players.Values)if(player.Record.Hp>0)player.Record.Mp=Math.Min(MaxMp(player.Record),player.Record.Mp+2);
                    }

                    foreach(var token in _tickets.Where(x=>x.Value.ExpiresAt<=now).Select(x=>x.Key).ToArray())_tickets.Remove(token);
                    TickSocial(now);
                    foreach(var peer in _peers.Values.Where(p=>p.CharacterId!=null))SendSnapshot(peer);
                    if(now-_lastSave>=1000&&_players.Count>0){_lastSave=now;SavePeriodicState();}
                }
            }
        }
        catch(OperationCanceledException){}
    }
    private void SendSnapshot(Peer peer)
    {
        if(peer.CharacterId is not uint self)return;
        using var zoneScope=EnterZone(PeerZone(peer));
        var own=_players[self];var present=_players.Values.Where(InCurrentZone).ToList();
        var visible=present.Where(p=>p.Record.Id==self||ZoneRules.AoiRadius<=0||Vec3.Distance(p.Record.Position,own.Record.Position)<=ZoneRules.AoiRadius).OrderBy(p=>p.Record.Id==self?0:1).ThenBy(p=>Vec3.Distance(p.Record.Position,own.Record.Position)).ThenBy(p=>p.Record.Id).Take(ZoneRules.VisiblePlayerLimit).ToList();
        var snapshot=new WorldSnapshot
        {
            Configuration=_options.UnityRuntime?_runtimeConfiguration:null,RuntimeMode=_options.UnityRuntime?"unity-source":"demo-fixture",Tick=_tick,ServerUnixMs=Now,SelfId=self,MapId=ZoneRules.MapId,Rules=ZoneRules,ZoneId=_contextZone.Id,MapName=_contextZone.Summary.Name,MapAssetPath=_contextZone.Summary.AssetPath,
            Players=visible.Select(p=>PlayerInfo(p,p.Record.Id==self)).ToList(),OnlinePlayerCount=present.Count,VisibilityLimited=visible.Count<present.Count,
            NativeCombat=_options.UnityCombat?NativeCombatDiagnostics():null,NativeCombatEvents=_options.UnityCombat?NativeEventsForZone(Now):[],
            Monsters=_options.UnityCombat?NativeMonsterSnapshot(Now):_monsters.Select(m=>new MonsterState{Id=m.Id,Generation=m.Generation,Name=m.Name,Position=m.Position,Hp=m.Hp,MaxHp=m.MaxHp,Level=m.Level,Elite=m.Elite,Boss=m.Boss,ModelPath=m.ModelPath,Dead=m.Hp<=0,RespawnAtUnixMs=m.RespawnAt}).ToList(),
            Loot=_loot.Values.OrderBy(l=>Vec3.Distance(l.Position,own.Record.Position)).ThenBy(l=>l.Id).Take(32).ToList(),Chat=_chat.ToList(),Npcs=ZoneNpcs(),Dungeon=DungeonInfo(self)
        };
        // Bound optional history before serialization; a configured long chat history must
        // never terminate the simulation by exceeding the recovered u16 frame budget.
        byte[] payload=WireJson.Encode(snapshot);
        while(payload.Length>FrameCodec.MaxPayload&&snapshot.Chat.Count>0)
        {
            snapshot=snapshot with{Chat=snapshot.Chat.Skip(Math.Max(1,snapshot.Chat.Count/2)).ToList()};
            payload=WireJson.Encode(snapshot);
        }
        while(payload.Length>FrameCodec.MaxPayload&&snapshot.Players.Count>1)
        {
            snapshot=snapshot with{Players=snapshot.Players.Take(snapshot.Players.Count-1).ToList(),VisibilityLimited=true};payload=WireJson.Encode(snapshot);
        }
        while(payload.Length>FrameCodec.MaxPayload&&snapshot.Loot.Count>0)
        {
            snapshot=snapshot with{Loot=snapshot.Loot.Take(snapshot.Loot.Count/2).ToList(),VisibilityLimited=true};payload=WireJson.Encode(snapshot);
        }
        while(payload.Length>FrameCodec.MaxPayload&&snapshot.Monsters.Count>0)
        {
            snapshot=snapshot with{Monsters=snapshot.Monsters.OrderBy(m=>Vec3.Distance(m.Position,own.Record.Position)).Take(snapshot.Monsters.Count/2).ToList(),VisibilityLimited=true};payload=WireJson.Encode(snapshot);
        }
        if(payload.Length>FrameCodec.MaxPayload){Reply(peer,Op.WorldSnapshot,false,"world_snapshot_too_large","");return;}
        peer.Enqueue(FrameCodec.Encode(Op.WorldSnapshot,payload));
    }
    private PlayerState PlayerInfo(RuntimePlayer player,bool includePrivate=true)
    {
        if(_options.UnityRuntime)return UnityPlayerInfo(player,includePrivate);
        var c=player.Record;
        return new()
        {
            Id=c.Id,Name=c.Name,AppearanceId=c.AppearanceId,Archetype=c.Archetype,Gender=c.Gender,MapId=ZoneRules.MapId,
            Position=c.Position,Destination=player.Destination,Moving=c.Hp>0&&Vec3.Distance(c.Position,player.Destination)>0.01f,MoveSpeed=MoveSpeed(c),Mounted=c.Mounted,
            Hp=c.Hp,MaxHp=MaxHp(c),Mp=c.Mp,MaxMp=MaxMp(c),Dead=c.Hp<=0,Level=c.Level,Experience=includePrivate?c.Experience:0,Gold=includePrivate?c.Gold:0,Attack=Attack(c),Defense=Defense(c),NextLevelExperience=includePrivate?c.Level*30:0,InventoryCapacity=includePrivate?InventoryCapacity:0,
            CastReadyAtUnixMs=c.Cooldowns.GetValueOrDefault("strike"),Inventory=includePrivate?c.Inventory.ToList():c.Inventory.Where(i=>i.Equipped).Take(3).Select(i=>i with{InstanceId=0,Name="",Quantity=1,SellPrice=0}).ToList(),Quest=includePrivate?QuestInfo(c):new(){Id="",Name="",Required=0,RewardGold=0},Quests=includePrivate?VisibleQuests(c):[],
            ProtectedUntilUnixMs=player.ProtectedUntil,InSafeZone=InSafeZone(c.Position),
            LastAction=player.LastAction,LastActionSequence=player.LastActionSequence,
            Skills=includePrivate?ZoneRules.Skills.Select(s=>SkillInfo(c,s)).ToList():[]
        };
    }
    private Vec3 NpcPosition=>SafeSpawn(ZoneRules.Spawn with{X=ZoneRules.Spawn.X+2.5f});
    private bool InSafeZone(Vec3 p)=>ZoneRules.SpawnSafeRadius>0&&Vec3.Distance(p with{Y=ZoneRules.Spawn.Y},ZoneRules.Spawn)<=ZoneRules.SpawnSafeRadius;
    private bool ValidPoint(Vec3 p)=>p.IsFinite&&p.X>=ZoneRules.MinX&&p.X<=ZoneRules.MaxX&&p.Z>=ZoneRules.MinZ&&p.Z<=ZoneRules.MaxZ&&MathF.Abs(p.Y-ZoneRules.Spawn.Y)<=2;
    private Vec3 SafeSpawn(Vec3 p)
    {
        if(!ValidPoint(p))p=ZoneRules.Spawn;p=p with{Y=ZoneRules.Spawn.Y};
        return _navigation==null||_navigation.Contains(p.X,p.Z)?p:_navigation.Closest(p);
    }
    private Vec3 WalkableStep(Vec3 from,Vec3 to,float distance)
    {
        var next=Step(from,to,distance);return ValidPoint(next)&&(_navigation==null||_navigation.ContainsSegment(from,next))?next:from;
    }
    private Vec3 MonsterStep(Vec3 from,Vec3 to,float distance)
    {
        Vec3 waypoint=to;
        if(_navigation!=null&&!_navigation.ContainsSegment(from,to))
        {
            var path=_navigation.FindPath(from,to);if(path==null||path.Count==0)return from;waypoint=path[0];
        }
        var next=WalkableStep(from,waypoint,distance);
        if(ZoneRules.SpawnSafeRadius>0)
        {
            float dx=next.X-from.X,dz=next.Z-from.Z,length=dx*dx+dz*dz;
            float t=length<0.000001f?0:Math.Clamp(((ZoneRules.Spawn.X-from.X)*dx+(ZoneRules.Spawn.Z-from.Z)*dz)/length,0,1);
            var closest=new Vec3(from.X+dx*t,ZoneRules.Spawn.Y,from.Z+dz*t);
            if(InSafeZone(closest))return from;
        }
        return next;
    }
    private static Vec3 Step(Vec3 from,Vec3 to,float distance)
    {
        float length=Vec3.Distance(from,to);if(length<=distance||length<0.001f)return to;
        float t=distance/length;return new(from.X+(to.X-from.X)*t,from.Y+(to.Y-from.Y)*t,from.Z+(to.Z-from.Z)*t);
    }
}
