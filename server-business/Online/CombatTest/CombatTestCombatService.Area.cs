using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.BusinessHost.CombatTestItems;
namespace Jianxia2.BusinessHost.CombatTest;

internal sealed partial class CombatTestCombatService
{
    // Strict server-owned spawn identity. Neither request nor foreign dictionary
    // entries can create another affected target, change its map or move its center.
    private bool AreaBound(StoredCombatTestCombat combat,long key,StoredCombatTestMonster m)
    {
        var spawn=map.GetSpawnPlan(combat.DeploymentId).SingleOrDefault(s=>s.Id==key);
        if(spawn is null||m.EntityId!=key||m.Hp<=0||m.Hp>m.MaxHp||m.RespawnDueUnixMs is not null||
            m.Revision<1||m.Revision>AdventureInitialPolicy.MaximumRevision||
            (Field(combat)?m.Generation<combat.SpawnGeneration||m.Generation>1_000_000:m.Generation!=combat.SpawnGeneration))return false;
        var d=spawn.Definition;
        return PositionBound(combat,m,spawn.Position)&&map.Navigation.Contains(m.Position)&&m.TemplateKey==d.Template&&
            m.SourceKey==SpawnSourceKey(spawn,combat.DeploymentId)&&m.Name==d.Name&&m.ModelResource==VisualResource(d)&&
            m.Level==d.TemplateLevel&&m.MaxHp==d.MaxHp&&m.PhysicalMin==d.PhysicalBonusMin&&m.PhysicalMax==d.PhysicalBonusMax&&
            m.OuterDefense==d.PhysicalDefense&&m.InnerDefense==d.InnerDefense;
    }
    private StoredCombatTestMonster[] SelectAreaTargets(StoredCombatTestCombat combat,StoredCombatTestMonster main)
    {
        var center=CombatTestMapProfile.Project(main.Position);
        return new[]{main}.Concat(combat.Monsters.Where(kv=>kv.Key!=main.EntityId&&AreaBound(combat,kv.Key,kv.Value))
            .Select(kv=>(Target:kv.Value,Distance:CombatTestAreaPolicy.DistanceSquaredXZ(center,CombatTestMapProfile.Project(kv.Value.Position))))
            .Where(x=>CombatTestAreaPolicy.WithinRadius(center,CombatTestMapProfile.Project(x.Target.Position))&&
                map.Navigation.ContainsSegment(main.Position,x.Target.Position))
            .OrderBy(x=>x.Distance).ThenBy(x=>x.Target.EntityId)
            .Take(CombatTestAreaPolicy.MaximumTargets-1).Select(x=>x.Target)).ToArray();
    }
    // Runtime and cold ledger replay use the same routine and RNG order. Caller
    // owns full-snapshot atomic publish/save; no target is independently committed.
    private string ApplyArea(StoredCombatTestCombat combat,CombatTestActionRequest q,long now,int level,
        CombatTestEquipmentStats equipment,ref int hp,ref int mana,ref int stamina)
    {
        if(q.SkillId!=CombatTestAreaPolicy.SkillId||!CombatTestDeployment.Known(combat.DeploymentId)||
            !combat.Monsters.TryGetValue(q.TargetId,out var main)||!AreaBound(combat,q.TargetId,main))return "combat_test_area_target_invalid";
        var targets=SelectAreaTargets(combat,main);
        if(rules.RetainedEvents<6)return "combat_test_area_event_capacity";
        if(combat.LastEventId>AdventureInitialPolicy.MaximumRevision-6||
            targets.Any(t=>t.Revision>=AdventureInitialPolicy.MaximumRevision-1))return "combat_test_history_capacity";
        int mainBefore=main.Hp,playerBefore=hp,manaBefore=mana;
        int raw=checked((level*rules.LevelDamage+(equipment.PhysicalMin+equipment.PhysicalMax)/2)*(100+q.SkillLevel*rules.SkillLevelPercent)/100);
        uint seed=combat.RandomSeed;
        mana-=rules.ManaCost;stamina-=rules.StaminaCost;
        combat.CooldownUntilMs=checked(now+rules.CooldownMs);
        Emit(combat,q,"Cast",0,mainBefore,mainBefore,playerBefore,playerBefore,manaBefore,mana,now);
        foreach(var target in targets)
        {
            int before=target.Hp;bool hit=(int)(Next(ref seed)%100)<rules.HitPercent;
            int damage=hit?Math.Min(before,Math.Max(1,raw-Math.Max(0,target.OuterDefense))):0;
            target.Hp-=damage;target.Revision++;ObserveDeath(combat,target,now);
            // AreaDamage with HpAfter==0 is lethal; no extra Hurt/Death entries.
            Emit(combat,q with{TargetId=target.EntityId,TargetGeneration=target.Generation},hit?"AreaDamage":"AreaMiss",
                damage,before,target.Hp,playerBefore,playerBefore,manaBefore,mana,now);
        }
        combat.RandomSeed=seed;
        if(main.Hp>0&&rules.MonsterRetaliates)
        {
            int retaliation=rules.RetaliationDamage(hp,main.PhysicalMin,main.PhysicalMax,main.Level,equipment.OuterDefense);
            hp-=retaliation;Emit(combat,q,hp==0?"PlayerDeath":"Retaliation",retaliation,main.Hp,main.Hp,playerBefore,hp,manaBefore,mana,now);
        }
        Emit(combat,q,"Completed",0,main.Hp,main.Hp,hp,hp,manaBefore,mana,now);
        return "";
    }
}
