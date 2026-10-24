using Jianxia2.Shared;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.CombatTestItems;
namespace Jianxia2.BusinessHost.CombatTest;
internal sealed partial class CombatTestCombatService
{
    internal string SourcePrimaryRulesCode=>rules.ManaCost==1&&rules.StaminaCost==1&&rules.CooldownMs==1000?"":"combat_test_source_rules_domain";
    private CombatTestSourcePrimaryAccepted ApplySourcePrimary(StoredCombatTestCombat combat,CombatTestActionRequest q,long now,
        CombatTestSourcePrimaryProfile profile,CombatTestSourcePrimarySnapshot snapshot,CombatTestEquipmentStats equipment,
        ref int playerHp,ref int mana,ref int stamina)
    {
        if(rules.ManaCost!=1||rules.StaminaCost!=1||rules.CooldownMs!=1000||!CombatTestSourcePrimaryPolicy.Supports(q.SkillId,q.SkillLevel))
            throw new InvalidDataException("combat_test_source_rules_domain");
        var target=combat.Monsters[q.TargetId];int hpBefore=target.Hp,playerBefore=playerHp,manaBefore=mana;
        if(snapshot.TargetHp!=target.Hp||snapshot.TargetMaxHp!=target.MaxHp)throw new InvalidDataException("combat_test_source_target_hp");
        var seeds=CombatTestSourcePrimaryProducer.Seeds(snapshot,q,now);
        var projected=CombatTestSourcePrimaryProducer.Project(snapshot,profile);
        var k=Type1PrimaryKernel.Resolve(Type1PrimaryExecutionPlan.Require(q.SkillId,q.SkillLevel),projected,
            CombatTestSourcePrimaryPolicy.Domain(profile),hpBefore,seeds.Probability,seeds.External,
            new(snapshot.NewAccuracy,0,0,0,10,10,5,95),snapshot.TargetFixedInnerDefense,0,0,0);
        int damage=k.Settlement?.Damage??0;bool hit=k.Outcome=="hit";
        target.Hp-=damage;target.Revision++;ObserveDeath(combat,target,now);
        mana-=rules.ManaCost;stamina-=rules.StaminaCost;combat.CooldownUntilMs=checked(now+rules.CooldownMs);
        // NEW per-accept streams never mutate the legacy proxy stream. A repeated request
        // is handled by the owning receipt gate, not by drawing again here.
        Emit(combat,q,"Cast",0,hpBefore,hpBefore,playerBefore,playerBefore,manaBefore,mana,now);
        Emit(combat,q,hit?"Damage":"Miss",damage,hpBefore,target.Hp,playerBefore,playerBefore,manaBefore,mana,now);
        if(hit)Emit(combat,q,"Hurt",0,target.Hp,target.Hp,playerBefore,playerBefore,manaBefore,mana,now);
        if(target.Hp==0)Emit(combat,q,"Death",0,0,0,playerBefore,playerBefore,manaBefore,mana,now);
        else if(rules.MonsterRetaliates)
        {
            int retaliation=Math.Min(playerHp,Math.Max(1,(target.PhysicalMin+target.PhysicalMax)/2+target.Level-equipment.OuterDefense));
            playerHp-=retaliation;Emit(combat,q,playerHp==0?"PlayerDeath":"Retaliation",retaliation,target.Hp,target.Hp,playerBefore,playerHp,manaBefore,mana,now);
        }
        Emit(combat,q,"Completed",0,target.Hp,target.Hp,playerHp,playerHp,manaBefore,mana,now);
        return new(snapshot,seeds.Identity,seeds.Probability,seeds.External,k);
    }
}
