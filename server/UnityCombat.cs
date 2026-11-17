using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Server;

/// <summary>Explicitly NEW host policy where the supplied Unity database has no original combat implementation.</summary>
public sealed record NativeCombatRules
{
    public int Version {get;init;}=1;public string Provenance {get;init;}="NEW_RECONSTRUCTION";public string Ruleset {get;init;}="native-basic-host-v1";
    public int NewPlayerBasicCooldownMs {get;init;}=1000;
    public int PlayerMaxHp {get;init;}=120;public int PlayerDefense {get;init;}public int PlayerBaseAttack {get;init;}public int UnarmedAttack {get;init;}=10;
    public int MonsterMaxHp {get;init;}=90;public int MonsterAttack {get;init;}=3;public int MonsterDefense {get;init;}
    public int PlayerHitPercent {get;init;}=100;public int MonsterHitPercent {get;init;}=100;
    public int RetaliationCooldownMs {get;init;}=1500;public int RetaliationImpactMs {get;init;}=500;public int RetaliationLockMs {get;init;}=1000;public int HurtLockMs {get;init;}=1000;public int DeathLockMs {get;init;}=1000;
    public string DamageFormula {get;init;}="flat-defense";public string WeaponDamageSelection {get;init;}="source-midpoint";
    public string AiPolicy {get;init;}="retaliate-only-no-aggro-no-chase";public string CorpseRespawnPolicy {get;init;}="respawn-replaces-corpse";
    public string ActionPriority {get;init;}="death-hurt-cast-idle";public string RevivePolicy {get;init;}="birth-after-death-lock";
}
public sealed partial class GameServer
{
    private NativeCombatRules _nativeCombatRules=new();
    private readonly Dictionary<uint,NativeRuntimeMonster> _nativeMonsters=[];
    private readonly List<(uint Map,NativeCombatEvent Event)> _nativeEvents=[];
    private JsonElement _nativeBasic;
    private int _nativeImpactMs,_nativeLockMs,_nativeRespawnMs,_nativeDisappearMs;
    private float _nativeBasicRange,_nativeRetaliationRange;
    private string _nativeAttackAnimation="",_nativeHitEffect="",_monsterAttackAnimation="",_monsterHurtAnimation="",_monsterDeathAnimation="",_playerHurtAnimation="",_playerDeathAnimation="";
    private sealed record NativePendingCast(uint TargetId,uint TargetGeneration,uint ActorGeneration,long ImpactAt,long EndsAt);
    private sealed class NativeRuntimeMonster
    {
        public uint Id,Entry,SourceMap,MapId,ModelId;public string Name="",ModelPath="";public Vec3 Position;public float Heading,ModelScale;public int Level;public bool Respawns,Quarantined;
        public NativeMonsterRecord State=new();public NativePendingCast? Cast;public uint Attacker;public long RetryAt;
    }
    private void LoadNativeCombatRules()
    {
        string path=_options.NativeCombatRulesPath??Path.Combine(UnityDataDirectory,"native_combat_rules.json");
        if(!File.Exists(path))throw new InvalidDataException("native_combat_rules_missing");
        _nativeCombatRules=WireJson.Decode<NativeCombatRules>(File.ReadAllBytes(path));var r=_nativeCombatRules;
        if(r.Version!=1||r.Provenance!="NEW_RECONSTRUCTION"||r.Ruleset.Length is <1 or >64||r.PlayerMaxHp is <1 or >1000000||r.MonsterMaxHp is <1 or >1000000||
            r.PlayerDefense is <0 or >1000000||r.MonsterDefense is <0 or >1000000||r.PlayerBaseAttack is <0 or >1000000||r.UnarmedAttack is <0 or >1000000||r.MonsterAttack is <0 or >1000000||
            r.PlayerHitPercent is <0 or >100||r.MonsterHitPercent is <0 or >100||r.RetaliationImpactMs is <1 or >10000||r.RetaliationCooldownMs<r.RetaliationLockMs||r.RetaliationCooldownMs>30000||r.RetaliationLockMs<r.RetaliationImpactMs||r.RetaliationLockMs is <1000 or >10000||r.HurtLockMs is <1000 or >10000||r.DeathLockMs is <1000 or >10000||r.NewPlayerBasicCooldownMs is <0 or >30000||
            r.DamageFormula!="flat-defense"||r.WeaponDamageSelection!="source-midpoint"||r.AiPolicy!="retaliate-only-no-aggro-no-chase"||r.CorpseRespawnPolicy!="respawn-replaces-corpse"||r.ActionPriority!="death-hurt-cast-idle"||r.RevivePolicy!="birth-after-death-lock")
            throw new InvalidDataException("invalid_new_native_combat_rules");
    }
    private void LoadUnityCombatWorld()
    {
        _nativeBasic=ReadUnityData("unity_skills.json").GetProperty("skills").EnumerateArray().Single(s=>U(s.GetProperty("native"),"spellID")==11017);
        var proto=_nativeBasic.GetProperty("native");var level=_nativeBasic.GetProperty("levels").EnumerateArray().Single();var cast=_nativeBasic.GetProperty("casts").EnumerateArray().Single();
        if(!UInts(_nativeRole.GetProperty("native"),"actionId5").Contains(11017)||!proto.GetProperty("spellFlags").GetProperty("isBasic").GetBoolean()||U(level,"spellCostMP")!=0||U(level,"spellCostHP")!=0)throw new InvalidDataException("native_basic_scope_invalid");
        var stages=level.GetProperty("spellStageTime").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
        if(!stages.SequenceEqual(new[]{0,500,500,0}))throw new InvalidDataException("native_basic_stage_unresolved");
        _nativeImpactMs=stages[0]+stages[1];_nativeLockMs=stages.Sum();_nativeBasicRange=F(level,"spellCastDistMax");
        _nativeAttackAnimation=S(cast,"animIdChant")+"_m1";_nativeHitEffect=S(cast,"spellHurtSfx");
        var script=ReadUnityData("unity_script_literals.json").GetProperty("scripts").EnumerateArray().Single(s=>S(s,"path")==S(proto,"spellLevelScript"));
        var factor=script.GetProperty("literalFunctions").GetProperty("attack1").GetProperty("X");
        if(factor.EnumerateArray().Any(pair=>pair[1].GetInt32()!=100))throw new InvalidDataException("native_basic_factor_unresolved");
        var monster=ReadUnityData("unity_monsters.json").GetProperty("monsters").EnumerateArray().Single(m=>U(m.GetProperty("prototype"),"charTypeId")==1087);var p=monster.GetProperty("prototype");
        _nativeRespawnMs=(int)U(p,"minRespawnTime");_nativeDisappearMs=(int)U(p,"deadDisappearTime");_nativeRetaliationRange=F(p,"combatRangeMax");
        if(_nativeRespawnMs!=U(p,"maxRespawnTime")||_nativeRespawnMs!=6000||_nativeDisappearMs!=24000||U(p,"aiScriptId")!=448)throw new InvalidDataException("native_monster_host_scope_invalid");
        var model=NativeModel(monster.GetProperty("model"))!;
        // Existing converted character manifest preserves source clip identities and duration.
        string manifestPath=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(_options.CatalogPath!)!,"../characters/manifest.json"));
        using(var manifest=JsonDocument.Parse(File.ReadAllBytes(manifestPath)))
        {
            if(S(manifest.RootElement,"source_commit")!=UnitySourceCommit)throw new InvalidDataException("native_animation_provenance");
            var animations=manifest.RootElement.GetProperty("models").EnumerateArray().Single(m=>S(m,"id")==model.ResourceName).GetProperty("animations");
            string Animation(string action){var a=animations.GetProperty(action);if(a.GetProperty("duration").GetDouble()>1)throw new InvalidDataException("native_animation_longer_than_lock");return Path.GetFileNameWithoutExtension(S(a,"source"));}
            _monsterAttackAnimation=Animation("attack");_monsterHurtAnimation=Animation("hurt");_monsterDeathAnimation=Animation("death");
        }
        string PlayerAnimation(uint type)=>S(_unityRoles.GetProperty("basicActions").EnumerateArray().Single(a=>U(a,"bodyType")==1&&U(a,"weaponTyps")==4&&U(a,"actionType")==type),"name");
        _playerHurtAnimation=PlayerAnimation(7);_playerDeathAnimation=PlayerAnimation(10);
        foreach(var spawn in monster.GetProperty("spawns").EnumerateArray())
        {
            uint id=U(spawn,"spawnId"),sourceMap=U(spawn,"map_id"),mapId=UnityClientMap(sourceMap);var pos=new Vec3(F(spawn,"x"),F(spawn,"y"),F(spawn,"z"));var nav=_worldZones[mapId].Navigation!;
            var state=_store.State.NativeMonsters.GetValueOrDefault(id)??new(){Hp=_nativeCombatRules.MonsterMaxHp};
            if(state.Generation==0||state.Hp<0)throw new InvalidDataException("native_monster_save_invalid");
            state=state with{Hp=Math.Min(state.Hp,_nativeCombatRules.MonsterMaxHp)};
            var m=new NativeRuntimeMonster{Id=id,Entry=U(spawn,"entry"),SourceMap=sourceMap,MapId=mapId,Position=pos,Heading=F(spawn,"o"),ModelScale=F(p,"modelScale"),Level=(int)(U(spawn,"level")==0?U(p,"level"):U(spawn,"level")),Respawns=spawn.GetProperty("flags").GetProperty("isRespawn").GetBoolean(),Quarantined=!nav.Contains(pos.X,pos.Z),Name=S(monster,"name"),ModelId=model.ModelId,ModelPath=model.ModelPath,State=state};
            _nativeMonsters.Add(id,m);_store.State.NativeMonsters[id]=state;
        }
        if(_nativeMonsters.Count!=210||_nativeMonsters.Values.Count(m=>m.Respawns)!=201)throw new InvalidDataException("native_monster_spawn_scope");
    }
    private void InitializeNativePlayerCombat(CharacterRecord c)
    {
        if(!c.NativeCombatInitialized){c.Hp=_nativeCombatRules.PlayerMaxHp;c.Mp=0;c.NativeGeneration=Math.Max(1,c.NativeGeneration);c.NativeCombatInitialized=true;}
    }
    private int NativePlayerAttack(CharacterRecord c)
    {
        var weapon=c.Inventory.SingleOrDefault(i=>i.Equipped&&i.Slot=="weapon");
        if(weapon==null)return _nativeCombatRules.UnarmedAttack;
        if(!_nativeItems.TryGetValue(weapon.NativeItemId,out var row))return 0;
        var equipment=row.GetProperty("equipment");double low=equipment.GetProperty("externalDamageMin").GetDouble(),high=equipment.GetProperty("externalDamageMax").GetDouble();
        return checked(_nativeCombatRules.PlayerBaseAttack+(int)Math.Floor((low+high)/2));
    }
    private bool NativeWeaponAllowed(CharacterRecord c)
    {
        var weapon=c.Inventory.SingleOrDefault(i=>i.Equipped&&i.Slot=="weapon");if(weapon==null||!_nativeItems.TryGetValue(weapon.NativeItemId,out var row))return false;
        uint weaponType=U(row.GetProperty("native"),"item3rdClass"),mask=U(_nativeBasic.GetProperty("native"),"spellLimitWeapons");return weaponType<32&&(mask&(1u<<(int)weaponType))!=0;
    }
    private SkillState NativeBasicSkill(CharacterRecord c)=>new(){Id="11017",Name=S(_nativeBasic.GetProperty("casts")[0],"castName"),MpCost=0,Range=_nativeBasicRange,ReadyAtUnixMs=c.Cooldowns.GetValueOrDefault("11017"),Rank=1,CanUpgrade=false};
    private NativeCombatInfo NativeCombatDiagnostics()=>new(){Enabled=true,Ruleset=_nativeCombatRules.Ruleset,SourceMonsterSpawns=_nativeMonsters.Count,SourceRespawnEnabled=_nativeMonsters.Values.Count(m=>m.Respawns),QuarantinedSpawnIds=_nativeMonsters.Values.Where(m=>m.Quarantined).Select(m=>m.Id).OrderBy(x=>x).ToList(),BasicImpactMs=_nativeImpactMs,BasicLockMs=_nativeLockMs,BasicRange=_nativeBasicRange,AiPolicy=_nativeCombatRules.AiPolicy,CorpseRespawnPolicy=_nativeCombatRules.CorpseRespawnPolicy};
    private List<MonsterState> NativeMonsterSnapshot(long now)=>_nativeMonsters.Values.Where(m=>m.MapId==ZoneRules.MapId&&!m.Quarantined&&(m.State.Hp>0||m.State.DisappearAt>now)).OrderBy(m=>m.Id).Select(m=>new MonsterState{Id=m.Id,SourceSpawnId=m.Id,SourceEntryId=m.Entry,SourceMapId=m.SourceMap,MapId=m.MapId,SourceKey=$"unity:{m.SourceMap}:{m.Id}",Position=m.Position,HeadingDegrees=m.Heading,Generation=m.State.Generation,Name=m.Name,ModelId=m.ModelId,ModelPath=m.ModelPath,ModelScale=m.ModelScale,SourceRespawnEnabled=m.Respawns,Level=m.Level,Hp=m.State.Hp,MaxHp=_nativeCombatRules.MonsterMaxHp,Dead=m.State.Hp<=0,RespawnAtUnixMs=m.State.RespawnAt,SourceRespawnMs=_nativeRespawnMs,SourceDeadDisappearMs=_nativeDisappearMs,CombatStatus="source-spawn-new-retaliation-host",LastAction=m.State.LastAction,LastActionSequence=m.State.ActionSequence,ActionUntilUnixMs=m.State.ActionUntil}).ToList();
    private List<NativeCombatEvent> NativeEventsForZone(long now)=>_nativeEvents.Where(x=>x.Map==ZoneRules.MapId&&x.Event.EndsAtUnixMs+2000>=now).TakeLast(32).Select(x=>x.Event).OrderBy(x=>x.Sequence).ToList();
    private NativeCombatEvent NewNativeEvent(string kind,string actorKind,uint actor,uint actorGeneration,string targetKind,uint target,uint targetGeneration,long now,long impact,long end,string animation="",string effect="",int damage=0,uint spell=0)=>new(){Sequence=_actionSequence=Math.Max(_actionSequence+1,now*1000),Kind=kind,ActorKind=actorKind,ActorId=actor,ActorGeneration=actorGeneration,TargetKind=targetKind,TargetId=target,TargetGeneration=targetGeneration,AtUnixMs=now,ImpactAtUnixMs=impact,EndsAtUnixMs=end,Animation=animation,Effect=effect,Damage=damage,SourceSpellId=spell};
    private void EmitNative(uint map,NativeCombatEvent e){_nativeEvents.Add((map,e));while(_nativeEvents.Count>128)_nativeEvents.RemoveAt(0);}
    private string ValidateNativeTarget(RuntimePlayer player,uint target,uint generation)
    {
        if(!_nativeMonsters.TryGetValue(target,out var m))return "invalid_target";
        if(m.Quarantined)return "target_quarantined_off_navigation";
        if(m.MapId!=player.Record.MapId)return "wrong_map";
        if(m.State.Generation!=generation)return "target_generation_mismatch";
        if(m.State.Hp<=0)return "target_dead";
        if(Vec3.Distance(player.Record.Position,m.Position)>_nativeBasicRange)return "out_of_range";
        if(_navigation==null||!_navigation.ContainsSegment(player.Record.Position,m.Position))return "line_of_sight_blocked";
        return "";
    }
    private void CastUnityBasic(Peer peer,RuntimePlayer player,CastRequest request,long now)
    {
        var c=player.Record;
        if(c.Hp<=0){Reply(peer,Op.Cast,false,"dead",request.RequestId);return;}
        if(c.NativeRoleId!=1011||request.SkillId!="11017"){Reply(peer,Op.Cast,false,"native_skill_not_enabled",request.RequestId);return;}
        if(player.NativeActionUntil>now){Reply(peer,Op.Cast,false,"action_locked",request.RequestId);return;}
        if(c.Cooldowns.GetValueOrDefault("11017")>now){Reply(peer,Op.Cast,false,"cooldown",request.RequestId);return;}
        if(!NativeWeaponAllowed(c)){Reply(peer,Op.Cast,false,"weapon_required",request.RequestId);return;}
        string error=ValidateNativeTarget(player,request.TargetId,request.TargetGeneration);if(error.Length>0){Reply(peer,Op.Cast,false,error,request.RequestId);return;}
        long prior=c.Cooldowns.GetValueOrDefault("11017");bool had=c.Cooldowns.ContainsKey("11017");c.Cooldowns["11017"]=now+_nativeCombatRules.NewPlayerBasicCooldownMs;
        try{SavePersistentState();}catch(Exception ex)when(ex is IOException or UnauthorizedAccessException){if(had)c.Cooldowns["11017"]=prior;else c.Cooldowns.Remove("11017");Reply(peer,Op.Cast,false,"storage_failed",request.RequestId);return;}
        player.NativeCast=new(request.TargetId,request.TargetGeneration,c.NativeGeneration,now+_nativeImpactMs,now+_nativeLockMs);player.NativeActionUntil=now+_nativeLockMs;player.Destination=c.Position;player.Waypoints.Clear();
        var e=NewNativeEvent("cast","player",c.Id,c.NativeGeneration,"monster",request.TargetId,request.TargetGeneration,now,now+_nativeImpactMs,now+_nativeLockMs,_nativeAttackAnimation,spell:11017);
        player.LastAction="11017";player.LastActionSequence=e.Sequence;EmitNative(c.MapId,e);Reply(peer,Op.Cast,true,"",request.RequestId);SendSnapshot(peer);
    }
    private void TickUnityCombat(long now)
    {
        foreach(var player in _players.Values.Where(InCurrentZone).OrderBy(p=>p.NativeCast?.ImpactAt??long.MaxValue).ThenBy(p=>p.Record.Id).ToArray())
        {
            var pending=player.NativeCast;if(pending==null||pending.ImpactAt>now)continue;player.NativeCast=null;
            string error=player.Record.Hp<=0||player.Record.NativeGeneration!=pending.ActorGeneration?"caster_unavailable":!NativeWeaponAllowed(player.Record)?"weapon_required":ValidateNativeTarget(player,pending.TargetId,pending.TargetGeneration);
            if(error.Length>0){EmitNative(player.Record.MapId,NewNativeEvent("cancelled","player",player.Record.Id,player.Record.NativeGeneration,"monster",pending.TargetId,pending.TargetGeneration,now,now,pending.EndsAt,spell:11017));continue;}
            ApplyNativePlayerHit(player,_nativeMonsters[pending.TargetId],now);
        }
        foreach(var monster in _nativeMonsters.Values.Where(m=>m.MapId==ZoneRules.MapId&&!m.Quarantined))
        {
            var state=monster.State;
            if(state.Hp<=0)
            {
                if(monster.Respawns&&state.RespawnAt>0&&state.RespawnAt<=now)RespawnNativeMonster(monster,now);
                continue;
            }
            // NEW priority: a full source-length hurt/death action cannot be replaced by retaliation in the same tick.
            if(state.LastAction=="hurt"&&state.ActionUntil>now)continue;
            if(monster.Cast is { } pending)
            {
                if(pending.ImpactAt>now)continue;monster.Cast=null;
                if(_players.TryGetValue(pending.TargetId,out var player)&&player.Record.NativeGeneration==pending.TargetGeneration&&ValidNativeRetaliation(monster,player))ApplyNativeRetaliation(monster,player,now);
                continue;
            }
            if(state.ActionUntil>now||monster.RetryAt>now||monster.Attacker==0)continue;
            if(!_players.TryGetValue(monster.Attacker,out var target)||!ValidNativeRetaliation(monster,target)){monster.Attacker=0;continue;}
            var e=NewNativeEvent("cast","monster",monster.Id,state.Generation,"player",target.Record.Id,target.Record.NativeGeneration,now,now+_nativeCombatRules.RetaliationImpactMs,now+_nativeCombatRules.RetaliationLockMs,_monsterAttackAnimation);
            monster.RetryAt=now+_nativeCombatRules.RetaliationCooldownMs;monster.Cast=new(target.Record.Id,target.Record.NativeGeneration,state.Generation,e.ImpactAtUnixMs,e.EndsAtUnixMs);monster.State=state with{LastAction="attack",ActionSequence=e.Sequence,ActionUntil=e.EndsAtUnixMs};_store.State.NativeMonsters[monster.Id]=monster.State;EmitNative(monster.MapId,e);
        }
        _nativeEvents.RemoveAll(x=>x.Event.EndsAtUnixMs+2000<now);
    }
    private bool ValidNativeRetaliation(NativeRuntimeMonster m,RuntimePlayer player)=>player.Record.Hp>0&&player.Record.MapId==m.MapId&&Vec3.Distance(player.Record.Position,m.Position)<=_nativeRetaliationRange&&_navigation!=null&&_navigation.ContainsSegment(m.Position,player.Record.Position);
    private void ApplyNativePlayerHit(RuntimePlayer player,NativeRuntimeMonster monster,long now)
    {
        var c=player.Record;var old=monster.State;
        if(RandomNumberGenerator.GetInt32(100)>=_nativeCombatRules.PlayerHitPercent){EmitNative(c.MapId,NewNativeEvent("miss","player",c.Id,c.NativeGeneration,"monster",monster.Id,old.Generation,now,now,now+500,spell:11017));return;}
        int damage=Math.Max(0,NativePlayerAttack(c)-_nativeCombatRules.MonsterDefense);int hp=Math.Max(0,old.Hp-damage);bool death=hp==0;
        var hitEvent=NewNativeEvent("hit","player",c.Id,c.NativeGeneration,"monster",monster.Id,old.Generation,now,now,now+500,effect:_nativeHitEffect,damage:Math.Min(old.Hp,damage),spell:11017);
        var action=NewNativeEvent(death?"death":"hurt","monster",monster.Id,old.Generation,"player",c.Id,c.NativeGeneration,now,now,now+(death?_nativeCombatRules.DeathLockMs:_nativeCombatRules.HurtLockMs),death?_monsterDeathAnimation:_monsterHurtAnimation);
        var next=old with{Hp=hp,LastAction=death?"death":"hurt",ActionSequence=action.Sequence,ActionUntil=action.EndsAtUnixMs,DeadAt=death?now:0,RespawnAt=death&&monster.Respawns?now+_nativeRespawnMs:0,DisappearAt=death?now+_nativeDisappearMs:0};
        string questKey=UnityQuestKey(1202);bool had=c.Quests.TryGetValue(questKey,out var prior);QuestProgressRecord? changed=null;
        if(death&&monster.Entry==1087&&had&&prior!.Accepted&&!prior.Claimed)
        {
            int required=ConditionRequired(_nativeQuests[1202].GetProperty("native").GetProperty("questConditions")[0]);
            changed=new(){Accepted=true,Claimed=false,Progress=Math.Min(required,prior.Progress+1)};c.Quests[questKey]=changed;
        }
        monster.State=next;_store.State.NativeMonsters[monster.Id]=next;
        try{SavePersistentState();}
        catch(Exception ex)when(ex is IOException or UnauthorizedAccessException)
        {
            monster.State=old;_store.State.NativeMonsters[monster.Id]=old;if(changed!=null)c.Quests[questKey]=prior!;
            if(_peers.TryGetValue(player.PeerId,out var peer))Reply(peer,Op.Cast,false,"storage_failed_at_impact","");return;
        }
        monster.Cast=null;monster.Attacker=death?0:c.Id;
        EmitNative(c.MapId,hitEvent);EmitNative(c.MapId,action);
    }
    private void ApplyNativeRetaliation(NativeRuntimeMonster monster,RuntimePlayer player,long now)
    {
        var c=player.Record;
        if(RandomNumberGenerator.GetInt32(100)>=_nativeCombatRules.MonsterHitPercent){EmitNative(c.MapId,NewNativeEvent("miss","monster",monster.Id,monster.State.Generation,"player",c.Id,c.NativeGeneration,now,now,now+500));return;}
        int oldHp=c.Hp,damage=Math.Max(0,_nativeCombatRules.MonsterAttack-_nativeCombatRules.PlayerDefense);c.Hp=Math.Max(0,oldHp-damage);bool death=c.Hp==0;
        var hitEvent=NewNativeEvent("hit","monster",monster.Id,monster.State.Generation,"player",c.Id,c.NativeGeneration,now,now,now+500,damage:Math.Min(oldHp,damage));
        var action=NewNativeEvent(death?"death":"hurt","player",c.Id,c.NativeGeneration,"monster",monster.Id,monster.State.Generation,now,now,now+(death?_nativeCombatRules.DeathLockMs:_nativeCombatRules.HurtLockMs),death?_playerDeathAnimation:_playerHurtAnimation);
        long oldUntil=c.NativeActionUntil,oldSequence=c.NativeLastActionSequence;string oldAction=c.NativeLastAction;
        c.NativeActionUntil=action.EndsAtUnixMs;c.NativeLastAction=death?"death":"hurt";c.NativeLastActionSequence=action.Sequence;
        try{SavePersistentState();}catch(Exception ex)when(ex is IOException or UnauthorizedAccessException){c.Hp=oldHp;c.NativeActionUntil=oldUntil;c.NativeLastActionSequence=oldSequence;c.NativeLastAction=oldAction;monster.RetryAt=now+1000;return;}
        player.NativeCast=null;player.NativeActionUntil=action.EndsAtUnixMs;player.LastAction=death?"death":"hurt";player.LastActionSequence=action.Sequence;player.Destination=c.Position;player.Waypoints.Clear();
        EmitNative(c.MapId,hitEvent);EmitNative(c.MapId,action);
        if(death){monster.Attacker=0;player.NativeTalk=null;}
    }
    private void RespawnNativeMonster(NativeRuntimeMonster monster,long now)
    {
        var old=monster.State;var next=new NativeMonsterRecord{Hp=_nativeCombatRules.MonsterMaxHp,Generation=checked(old.Generation+1)};
        monster.State=next;_store.State.NativeMonsters[monster.Id]=next;
        try{SavePersistentState();}catch(Exception ex)when(ex is IOException or UnauthorizedAccessException){monster.State=old;_store.State.NativeMonsters[monster.Id]=old;return;}
        monster.Cast=null;monster.Attacker=0;EmitNative(monster.MapId,NewNativeEvent("respawn","monster",monster.Id,next.Generation,"",0,0,now,now,now+1000));
    }
    private void CancelNativePlayerCombat(uint id)
    {
        foreach(var monster in _nativeMonsters.Values)if(monster.Attacker==id||monster.Cast?.TargetId==id){monster.Attacker=0;monster.Cast=null;}
    }
    private void ReviveUnityPlayer(Peer peer,RuntimePlayer player,string requestId)
    {
        var c=player.Record;if(c.Hp>0){Reply(peer,Op.Revive,false,"not_dead",requestId);return;}
        if(player.NativeActionUntil>Now){Reply(peer,Op.Revive,false,"death_action_locked",requestId);return;}
        long oldUntil=c.NativeActionUntil,oldSeq=c.NativeLastActionSequence;string oldAction=c.NativeLastAction;
        int oldHp=c.Hp;uint oldGeneration=c.NativeGeneration,oldMap=c.MapId;string oldZone=c.ZoneId;Vec3 oldPos=c.Position;
        c.Hp=_nativeCombatRules.PlayerMaxHp;c.NativeGeneration=checked(c.NativeGeneration+1);c.MapId=Rules.MapId;c.ZoneId="";c.Position=Rules.Spawn;c.NativeActionUntil=0;c.NativeLastAction="";c.NativeLastActionSequence=0;
        try{SavePersistentState();}catch(Exception ex)when(ex is IOException or UnauthorizedAccessException){c.Hp=oldHp;c.NativeGeneration=oldGeneration;c.MapId=oldMap;c.ZoneId=oldZone;c.Position=oldPos;c.NativeActionUntil=oldUntil;c.NativeLastAction=oldAction;c.NativeLastActionSequence=oldSeq;Reply(peer,Op.Revive,false,"storage_failed",requestId);return;}
        player.NativeTalk=null;player.NativeCast=null;player.NativeActionUntil=0;player.LastAction="";player.Destination=c.Position;player.Waypoints.Clear();CancelNativePlayerCombat(c.Id);Reply(peer,Op.Revive,true,"",requestId);SendSnapshot(peer);
    }
}
