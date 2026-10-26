using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessHost.FactionTravel;
namespace Jianxia2.BusinessHost.CombatTest;

// Mutates ONLY an unpublished full-snapshot proposal. The owning CombatTestService
// authenticates/replays/revalidates and durably publishes the entire transaction.
internal sealed partial class CombatTestCombatService(CombatTestMapCatalog map,CombatTestCombatRules rules)
{
    internal const string PolicyId="new-source-monster-single-impact-five-models-v2";
    internal CombatTestMapCatalog Map=>map;
    internal static bool Executable(CombatTestSkillSource s)=>!s.IsDerived&&s.Type==1&&s.TargetType==2&&s.DamageType is 0 or 1 or 2&&s.UseRange>0;
    internal static string UnsupportedCode(CombatTestSkillSource s)=>Executable(s)?"":s.IsDerived?"combat_test_derived_not_castable":
        s.Type==3?"combat_test_passive_not_implemented":s.TargetType!=2?"combat_test_target_mode_not_implemented":"combat_test_skill_family_not_implemented";
    internal static bool WeaponAllowed(int mask,int type)=>mask==-1||type is >=0 and <=14&&(mask&(1<<type))!=0||type==-1&&(mask&(1<<15))!=0;
    internal string? Apply(OnlineState state,uint id,CombatTestActionRequest request,long now)
    {
        if(state.CombatTestWorld?.Players.GetValueOrDefault(id) is not{} test||!state.AdventurePlayers.TryGetValue(id,out var p)||
            !state.Gameplay.Actors.TryGetValue(id,out var actor))return "combat_test_actor_missing";
        if(request.Action!="cast-skill"&&(request.CombatEpoch!=""||request.SkillId!=0||request.SkillLevel!=0||request.TargetId!=0||
            request.TargetGeneration!=0||request.ExpectedTargetRevision!=0||request.ItemInstanceId!=0||request.ItemGeneration!=0||request.EquipmentSlot!=0))
            return "combat_test_unused_fields";
        if(request.Action=="reset-monsters"&&request.TargetMap!=0)return "combat_test_unused_fields";
        if(test.Combat?.Resolutions.Count >= CombatTestService.MaximumReceipts-(request.Action=="travel-return"?0:1))return "combat_test_history_capacity";
        var position=p.Position;var equipment=p.Inventory.Equipment.ToDictionary(x=>x.Key,x=>x.Value);
        CombatTestSourcePrimaryAccepted? sourceAccepted=null;
        string? code=request.Action switch
        {
            "travel-out"=>Depart(state,id,request,now),
            "travel-return"=>Return(state,id,request),
            "reset-monsters"=>Reset(state,id,request,now),
            "cast-skill"=>Cast(state,id,request,now,out sourceAccepted),
            _=>null
        };
        if(code==""&&test.Combat is{} combat)
        {
            var row=new StoredCombatTestResolution{SourcePrimary=sourceAccepted,Intent=request with{RequestId="",MenuToken="",MovementSession=""},UnixMs=now,Position=position,Equipment=equipment,
                DeploymentId=request.Action is "travel-out" or "reset-monsters"?combat.DeploymentId:null,
                AreaPolicyId=request.Action=="cast-skill"&&request.SkillId==CombatTestAreaPolicy.SkillId?CombatTestAreaPolicy.LedgerId:null};
            if(request.Action=="travel-return"&&System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(row,BusinessStore.Json).Length>4096)
                throw new InvalidDataException("combat_test_return_resolution_budget");
            combat.Resolutions.Add(row);
        }
        return code;
    }
    private string Depart(OnlineState state,uint id,CombatTestActionRequest request,long now)
    {
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var test=state.CombatTestWorld!.Players[id];
        if(request.TargetMap!=CombatTestMapProfile.GsMap||p.Position.Map!=100||p.Hp<=0)return "combat_test_depart_invalid";
        if(a.Level!=60||test.Learned.Count==0)return "combat_test_training_required";
        int generation=NextFullGeneration(test.Combat,CombatTestDeployment.HumanoidDense);
        var history=test.Combat;
        test.Combat=new(){Epoch=request.OperationId,RulesSha256=rules.Sha256,SourceCatalogSha256=CombatTestMapCatalog.SourceNpcSha256,
            DeploymentId=CombatTestDeployment.HumanoidDense,
            ReturnPosition=p.Position,RandomSeed=unchecked(id*2654435761u+(uint)generation),SpawnGeneration=generation,
            Resolutions=history?.Resolutions??[],Events=history?.Events??[],LastEventId=history?.LastEventId??0,Respawns=history?.Respawns??[],PopulationUpgrade=history?.PopulationUpgrade,
            Moves=rules.Approach is null?null:history?.Moves??[]};
        if(history is not null&&history.DeploymentId!=CombatTestDeployment.HumanoidDense)test.Combat.Events.Clear();
        if(test.Combat.RandomSeed==0)test.Combat.RandomSeed=1;
        Spawn(test.Combat);
        SetPosition(p,a,CombatTestMapProfile.Arrival,CombatTestMapProfile.Id,CombatTestMapProfile.Revision,1);
        return "";
    }
    private string Return(OnlineState state,uint id,CombatTestActionRequest request)
    {
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var test=state.CombatTestWorld!.Players[id];
        if(request.TargetMap!=100||p.Position.Map!=CombatTestMapProfile.GsMap||test.Combat is not{} combat)return "combat_test_return_invalid";
        var destination=combat.ReturnPosition;
        if(!AdventureInitialPolicy.PositionDomain(destination))return "combat_test_return_position_invalid";
        SetPosition(p,a,destination,AdventureNavigation.PolicyId,AdventureNavigation.PolicyVersion,0);
        // Explicit NEW safe test return also revives/refills the isolated actor.
        p.Hp=p.MaxHp;test.Resources.Mana=test.Resources.MaxMana;test.Resources.Stamina=test.Resources.MaxStamina;
        combat.Epoch=request.OperationId;combat.CooldownUntilMs=0;return "";
    }
    private string Reset(OnlineState state,uint id,CombatTestActionRequest request,long now)
    {
        var p=state.AdventurePlayers[id];var test=state.CombatTestWorld!.Players[id];
        if(p.Position.Map!=CombatTestMapProfile.GsMap||test.Combat is not{} combat||p.Hp<=0)return "combat_test_field_required";
        if(now<combat.CooldownUntilMs)return "combat_test_cooldown";
        if(combat.DeploymentId!=CombatTestDeployment.HumanoidDense)combat.Events.Clear();
        combat.SpawnGeneration=NextFullGeneration(combat,CombatTestDeployment.HumanoidDense);
        combat.DeploymentId=CombatTestDeployment.HumanoidDense;combat.Respawns??=[];Spawn(combat);return "";
    }
    private static void SetPosition(StoredAdventurePlayer p,Jianxia2.BusinessScripts.LearningActor a,AdventurePosition destination,string profile,int revision,int fight)
    {p.Position=destination;p.MovementProfileId=profile;p.MovementProfileRevision=revision;a.Map=destination.Map;a.X=destination.ScriptX;a.Y=destination.ScriptY;a.Travel!.FightState=fight;}
    private void Spawn(StoredCombatTestCombat combat)
    {
        var spawns=map.GetSpawnPlan(combat.DeploymentId);
        if(spawns.Count>(Field(combat)?CombatTestDeployment.Count(combat.DeploymentId):rules.MaximumTargets))throw new InvalidDataException("combat_test_spawn_budget");
        combat.Monsters=spawns.ToDictionary(s=>(long)s.Id,s=>new StoredCombatTestMonster
        {
            EntityId=s.Id,Generation=combat.SpawnGeneration,SourceKey=SpawnSourceKey(s,combat.DeploymentId),TemplateKey=s.Definition.Template,
            Name=s.Definition.Name,ModelResource=VisualResource(s.Definition),Position=s.Position,Level=s.Definition.TemplateLevel,
            Hp=s.Definition.MaxHp,MaxHp=s.Definition.MaxHp,PhysicalMin=s.Definition.PhysicalBonusMin,PhysicalMax=s.Definition.PhysicalBonusMax,
            OuterDefense=s.Definition.PhysicalDefense,InnerDefense=s.Definition.InnerDefense
        });
    }
    private static string SpawnSourceKey(CombatTestMonsterSpawn spawn,string? deploymentId)
    {
        if(!CombatTestDeployment.TryBinding(deploymentId,spawn.Id,out var template,out var source,out var model)||
            template!=spawn.Definition.Template||model!=VisualResource(spawn.Definition))
            throw new InvalidDataException("combat_test_deployment_source_binding");
        return source;
    }
    // Exact GS template identity remains in the wire. Client-side model mappings
    // must be verified separately; an absent mapping is never a fake monster.
    private static string VisualResource(CombatTestMonsterDefinition source)=>source.Template switch
    {
        "小白兔"=>"monster_10025","小灰兔"=>"monster_10026","小黑兔"=>"monster_10027","无赖"=>"monster_10019","小野猪"=>"monster_10023",
        _=>throw new InvalidDataException("combat_test_visual_template_unbound")
    };
    private string Cast(OnlineState state,uint id,CombatTestActionRequest request,long now,out CombatTestSourcePrimaryAccepted? sourceAccepted)
    {
        sourceAccepted=null;
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var test=state.CombatTestWorld!.Players[id];
        if(p.Position.Map!=CombatTestMapProfile.GsMap||test.Combat is not{} combat)return "combat_test_field_required";
        if(combat.RulesSha256!=rules.Sha256)return "combat_test_rules_changed";
        if(request.CombatEpoch!=combat.Epoch)return "combat_test_epoch_stale";
        if(p.Hp<=0)return "combat_test_caster_dead";
        if(!CombatTestCatalog.TryGet(request.SkillId,out var skill)||!Executable(skill))return "combat_test_skill_family_not_implemented";
        if(!test.Learned.TryGetValue(request.SkillId,out int learned)||request.SkillLevel<1||request.SkillLevel>learned)return "combat_test_skill_not_learned";
        if(!combat.Monsters.TryGetValue(request.TargetId,out var target)||target.Generation!=request.TargetGeneration||
            target.Revision!=request.ExpectedTargetRevision)return "combat_test_target_stale";
        if(target.Hp<=0)return "combat_test_target_dead";
        if(now<combat.CooldownUntilMs)return "combat_test_cooldown";
        var equipped=CombatTestItemPolicy.EquippedStats(p);
        if(!WeaponAllowed(skill.WeaponRequirement,equipped.WeaponType))return "combat_test_weapon_required";
        double range=rules.TargetRangeLimit(skill.UseRange);
        if(!map.Navigation.Contains(p.Position)||!map.Navigation.Contains(target.Position)||
            AdventureNavigation.Distance(CombatTestMapProfile.Project(p.Position),CombatTestMapProfile.Project(target.Position))>range||
            !map.Navigation.ContainsSegment(p.Position,target.Position))return "combat_test_out_of_range";
        if(test.Resources.Mana<rules.ManaCost||test.Resources.Stamina<rules.StaminaCost)return "combat_test_resource_insufficient";
        if(combat.LastEventId>AdventureInitialPolicy.MaximumRevision-6||target.Revision>=AdventureInitialPolicy.MaximumRevision-1)return "combat_test_history_capacity";
        if(test.SourcePrimary is{} profile&&CombatTestSourcePrimaryPolicy.Supports(request.SkillId,request.SkillLevel))
        {
            var snapshot=CombatTestSourcePrimaryProducer.Capture(state,id,p.Inventory.Equipment.ToDictionary(x=>x.Key,x=>x.Value),target);
            int hp=p.Hp,mana=test.Resources.Mana,stamina=test.Resources.Stamina;
            sourceAccepted=ApplySourcePrimary(combat,request,now,profile,snapshot,equipped,ref hp,ref mana,ref stamina);
            p.Hp=hp;test.Resources.Mana=mana;test.Resources.Stamina=stamina;return "";
        }
        if(request.SkillId==CombatTestAreaPolicy.SkillId)
        {
            int hp=p.Hp,mana=test.Resources.Mana,stamina=test.Resources.Stamina;
            string result=ApplyArea(combat,request,now,a.Level,equipped,ref hp,ref mana,ref stamina);
            if(result!="")return result;
            p.Hp=hp;test.Resources.Mana=mana;test.Resources.Stamina=stamina;return "";
        }
        int hpBefore=target.Hp,playerBefore=p.Hp,manaBefore=test.Resources.Mana;
        uint seed=combat.RandomSeed;int roll=(int)(Next(ref seed)%100);bool hit=roll<rules.HitPercent;
        // NEW physical proxy for the admitted targeted-attack family. This does
        // not treat the source DamageType flag as a proved native formula.
        int weapon=(equipped.PhysicalMin+equipped.PhysicalMax)/2;
        int raw=checked((a.Level*rules.LevelDamage+weapon)*(100+request.SkillLevel*rules.SkillLevelPercent)/100);
        int damage=hit?Math.Min(target.Hp,Math.Max(1,raw-Math.Max(0,target.OuterDefense))):0;
        target.Hp-=damage;target.Revision++;ObserveDeath(combat,target,now);
        test.Resources.Mana-=rules.ManaCost;test.Resources.Stamina-=rules.StaminaCost;
        combat.CooldownUntilMs=checked(now+rules.CooldownMs);combat.RandomSeed=seed;
        Emit(combat,request,"Cast",0,hpBefore,hpBefore,playerBefore,playerBefore,manaBefore,test.Resources.Mana,now);
        Emit(combat,request,hit?"Damage":"Miss",damage,hpBefore,target.Hp,playerBefore,playerBefore,manaBefore,test.Resources.Mana,now);
        if(hit)Emit(combat,request,"Hurt",0,target.Hp,target.Hp,playerBefore,playerBefore,manaBefore,test.Resources.Mana,now);
        if(target.Hp==0)Emit(combat,request,"Death",0,0,0,playerBefore,playerBefore,manaBefore,test.Resources.Mana,now);
        else if(rules.MonsterRetaliates)
        {
            // Original values are attack BONUSES. Their use as finite test attack
            // plus template level is expressly NEW and not native stat parity.
            int retaliation=rules.RetaliationDamage(p.Hp,target.PhysicalMin,target.PhysicalMax,target.Level,equipped.OuterDefense);
            p.Hp-=retaliation;Emit(combat,request,p.Hp==0?"PlayerDeath":"Retaliation",retaliation,target.Hp,target.Hp,playerBefore,p.Hp,manaBefore,test.Resources.Mana,now);
        }
        Emit(combat,request,"Completed",0,target.Hp,target.Hp,p.Hp,p.Hp,manaBefore,test.Resources.Mana,now);
        return "";
    }
    private void Emit(StoredCombatTestCombat combat,CombatTestActionRequest q,string kind,int damage,int before,int after,int playerBefore,int playerAfter,int manaBefore,int manaAfter,long now)
    {
        combat.Events.Add(new(++combat.LastEventId,q.OperationId,kind,q.SkillId,q.SkillLevel,q.TargetId,q.TargetGeneration,
            damage,before,after,playerBefore,playerAfter,manaBefore,manaAfter,now));
        while(combat.Events.Count>rules.RetainedEvents)combat.Events.RemoveAt(0);
    }
    private static uint Next(ref uint seed)
    {unchecked{seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;}return seed;}
    internal CombatTestCombatSnapshot? Snapshot(OnlineState state,uint id,long now)
    {
        if(state.CombatTestWorld?.Players.GetValueOrDefault(id)?.Combat is not{} combat)return null;
        bool away=state.AdventurePlayers[id].Position.Map==CombatTestMapProfile.GsMap;
        var view=new CombatTestCombatSnapshot{Epoch=combat.Epoch,RulesSha256=combat.RulesSha256,SourceCatalogSha256=combat.SourceCatalogSha256,DeploymentId=combat.DeploymentId,
            GsMap=away?CombatTestMapProfile.GsMap:100,ClientMap=away?CombatTestMapProfile.ClientMap:10025,ServerTimeMs=now,
            CooldownUntilMs=combat.CooldownUntilMs,LastEventId=combat.LastEventId,Events=(Field(combat)?combat.Events.TakeLast(NewCombatTestMonsterFieldPolicy.Current.EventTail):combat.Events).ToArray(),
            Monsters=away?combat.Monsters.Values.OrderBy(m=>m.EntityId).Select(m=>new CombatTestMonsterSnapshot
            {EntityId=m.EntityId,Generation=m.Generation,Revision=m.Revision,TemplateKey=m.TemplateKey,SourceKey=m.SourceKey,
                Name=m.Name,ModelResource=m.ModelResource,Position=CombatTestMapProfile.Project(m.Position),Level=m.Level,Hp=m.Hp,MaxHp=m.MaxHp,Lifecycle=m.Hp>0?"alive":"dead"}).ToArray():[]};
        if(rules.Approach is not null)view=view with{Differences=view.Differences+"NEW默认关闭的离散靠近测试已显式启用；限频、限步数、出生点范围内直线nav段，仅快照位置跳变，非原版AI/行走动画；复活保持已提交位置，重置回出生点。"};
        return Field(combat)?view with{Differences=view.Differences+CombatTestAreaPolicy.Differences+(combat.DeploymentId==CombatTestDeployment.HumanoidDense?
            "NEW全图80人形测试目标与10秒服务端重生；旧测试图自动版本升级，不改角色装备技能。离线到期上线就绪后各补一次，非原版刷怪。":
            "NEW全图40测试目标（36无赖）与10秒服务端重生；离线到期只在上线就绪后各补一次，不是原版刷怪。")}:view;
    }
    internal void Validate(OnlineState state,uint id)
    {
        var p=state.AdventurePlayers[id];var test=state.CombatTestWorld!.Players[id];
        if(state.CombatTestWorld.ApproachRulesSha256!=(rules.Approach is null?null:rules.Sha256))
            throw new InvalidDataException("combat_test_approach_fresh_history_required");
        if(test.Combat is{} marked && ((rules.Approach is null)!=(marked.Moves is null)))
            throw new InvalidDataException("combat_test_approach_journal_required");
        if(test.SourcePrimary is not null&&SourcePrimaryRulesCode!="")throw new InvalidDataException(SourcePrimaryRulesCode);
        ValidateLedger(state,id);
        if(test.Combat is not{} combat){if(p.Position.Map!=100)throw new InvalidDataException("combat_test_missing_travel");return;}
        if(combat.PolicyId!=PolicyId||!CombatTestDeployment.Known(combat.DeploymentId)||combat.Epoch.Length!=32||!combat.Epoch.All(char.IsAsciiHexDigit)||combat.RandomSeed==0||
            combat.RulesSha256!=rules.Sha256||combat.SourceCatalogSha256!=CombatTestMapCatalog.SourceNpcSha256||
            !AdventureInitialPolicy.PositionDomain(combat.ReturnPosition)||combat.SpawnGeneration is <1 or >1_000_000||
            combat.Events.Count>rules.RetainedEvents||combat.LastEventId<0||combat.CooldownUntilMs<0||
            (Field(combat)?combat.Respawns is null:combat.Respawns is not null)||
            combat.Monsters.Count!=map.GetSpawnPlan(combat.DeploymentId).Count)throw new InvalidDataException("combat_test_combat_header");
        foreach(var spawn in map.GetSpawnPlan(combat.DeploymentId))
        {
            var d=spawn.Definition;
            if(!combat.Monsters.TryGetValue(spawn.Id,out var m)||m.EntityId!=spawn.Id||(Field(combat)?m.Generation<combat.SpawnGeneration||m.Generation>1_000_000:m.Generation!=combat.SpawnGeneration)||m.Revision<1||m.Revision>AdventureInitialPolicy.MaximumRevision||
                (Field(combat)?(m.Hp==0)!=(m.RespawnDueUnixMs is not null):m.RespawnDueUnixMs is not null)||
                m.TemplateKey!=d.Template||m.SourceKey!=SpawnSourceKey(spawn,combat.DeploymentId)||m.Name!=d.Name||m.ModelResource!=VisualResource(d)||
                !PositionBound(combat,m,spawn.Position)||m.Level!=d.TemplateLevel||m.MaxHp!=d.MaxHp||m.Hp<0||m.Hp>m.MaxHp||
                m.PhysicalMin!=d.PhysicalBonusMin||m.PhysicalMax!=d.PhysicalBonusMax||m.OuterDefense!=d.PhysicalDefense||m.InnerDefense!=d.InnerDefense)
                throw new InvalidDataException("combat_test_monster_source_mismatch");
        }
        if(combat.Events.Any(e=>e.EventId<1||e.EventId>combat.LastEventId||e.HpAfter<0||e.HpBefore<e.HpAfter&&!(Field(combat)&&e.Kind=="Respawn"&&e.SkillId==0&&e.SkillLevel==0&&e.Damage==0&&e.HpBefore==0&&e.PlayerHpBefore==e.PlayerHpAfter&&e.ManaBefore==e.ManaAfter)||e.Damage<0||e.OperationId.Length!=32)||
            combat.Events.Zip(combat.Events.Skip(1),(a,b)=>b.EventId!=a.EventId+1).Any(x=>x))throw new InvalidDataException("combat_test_event_history");
    }
}
