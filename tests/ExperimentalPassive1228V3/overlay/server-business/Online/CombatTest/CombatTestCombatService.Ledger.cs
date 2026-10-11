using Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;
using System.Text.Json;
using Jianxia2.BusinessHost.CombatTestPassive;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.BusinessHost.CombatTestItems;
namespace Jianxia2.BusinessHost.CombatTest;

internal sealed partial class CombatTestCombatService
{
    // Replay the complete bounded command journal, interleaving the source-item
    // resource journal. Retained visual events are a projection, never history.
    private ICombatTestHpReplayCursor? ValidateLedger(OnlineState state,uint id,ICombatTestHpReplayCursor? injected=null)
    {
        var player=state.AdventurePlayers[id];var test=state.CombatTestWorld!.Players[id];var actual=test.Combat;
        var resolutions=actual?.Resolutions??[];
        var byOperation=resolutions.ToDictionary(r=>r.Intent.OperationId,StringComparer.Ordinal);
        if(byOperation.Count!=resolutions.Count||resolutions.Count>CombatTestService.MaximumReceipts)throw new InvalidDataException("combat_test_resolution_capacity");
        var projection=new StoredCombatTestCombat();bool hasCombat=false,learned=false;int level=1,hp=100,maxHp=100,mana=0,maxMana=0,stamina=0,maxStamina=0,currentMap=100;
        int resolutionCount=0;HashSet<long> issuedBefore=[];
        void Require(bool okay){if(!okay)throw new InvalidDataException("combat_test_resolution_replay_mismatch");}
        ICombatTestHpReplayCursor? passive=injected??(state.Passive1228World?.Owners.GetValueOrDefault(id) is{} owner?new CombatTestV2HpReplayAdapter(new(owner.Source,test,player,Passive1228Navigation??throw new InvalidDataException("passive1228_navigation_required"))):null);
        void ReplayOriginalReceipt(StoredCombatTestReceipt receipt)
        {
            if(receipt.Action is "grant-equipment" or "grant-potions")
            {
                var grant=test.Items?.Grants.SingleOrDefault(g=>g.OperationId==receipt.OperationId);Require(grant is not null);
                foreach(var delta in grant!.Deltas)issuedBefore.Add(delta.InstanceId);return;
            }
            if(receipt.Action=="level-60"){Require(level==1);level=60;hp+=2900;maxHp=3000;mana=maxMana=70;stamina=maxStamina=100;return;}
            if(receipt.Action=="learn-all-skills"){Require(!learned);learned=true;return;}
            if(receipt.Action=="use-potion")
            {
                var use=test.Items?.Uses.SingleOrDefault(u=>u.OperationId==receipt.OperationId);Require(use is not null);
                Require(use!.AcceptedUnixMs==receipt.AcceptedUnixMs&&use.HpBefore==hp&&use.ManaBefore==mana&&use.MaxHp==maxHp&&use.MaxMana==maxMana);
                hp=use.HpAfter;mana=use.ManaAfter;return;
            }
            if(receipt.Action is not("travel-out" or "travel-return" or "reset-monsters" or "cast-skill"))return;
            Require(byOperation.TryGetValue(receipt.OperationId,out var row));var q=row!.Intent;resolutionCount++;
            Require(q.RequestId==""&&q.MenuToken==""&&q.MovementSession==""&&q.Action==receipt.Action&&q.Generation==test.Generation&&
                q.ExpectedTestRevision==receipt.TestRevision-1&&q.ExpectedPlayerRevision==receipt.PlayerRevision-1&&q.ExpectedActorRevision==receipt.ActorRevision-1&&
                row.UnixMs==receipt.AcceptedUnixMs&&AdventureInitialPolicy.Digest(JsonSerializer.Serialize(q,BusinessStore.Json))==receipt.IntentSha256&&row.Position.Map==currentMap);
            if(q.Action=="travel-out")
            {
                Require(currentMap==100&&level==60&&learned&&hp>0&&q.TargetMap==105&&AdventureInitialPolicy.PositionDomain(row.Position));
                projection.SpawnGeneration=hasCombat?projection.SpawnGeneration+1:1;hasCombat=true;projection.Epoch=q.OperationId;
                projection.ReturnPosition=row.Position;projection.CooldownUntilMs=0;projection.RandomSeed=unchecked(id*2654435761u+(uint)projection.SpawnGeneration);
                if(projection.RandomSeed==0)projection.RandomSeed=1;Spawn(projection);currentMap=105;return;
            }
            Require(hasCombat&&currentMap==105);
            if(q.Action=="travel-return")
            {Require(q.TargetMap==100);currentMap=100;hp=maxHp;mana=maxMana;stamina=maxStamina;projection.Epoch=q.OperationId;projection.CooldownUntilMs=0;return;}
            if(q.Action=="reset-monsters")
            {Require(hp>0&&row.UnixMs>=projection.CooldownUntilMs);projection.SpawnGeneration++;Spawn(projection);return;}
            Require(hp>0&&learned&&q.CombatEpoch==projection.Epoch&&row.UnixMs>=projection.CooldownUntilMs&&
                mana>=rules.ManaCost&&stamina>=rules.StaminaCost&&CombatTestCatalog.TryGet(q.SkillId,out _));
            var skill=CombatTestCatalog.Definitions.Single(s=>s.SkillId==q.SkillId);
            Require(Executable(skill)&&q.SkillLevel>=1&&test.Learned.GetValueOrDefault(q.SkillId)>=q.SkillLevel&&
                projection.Monsters.TryGetValue(q.TargetId,out _));
            var target=projection.Monsters[q.TargetId];Require(target.Hp>0&&target.Generation==q.TargetGeneration&&target.Revision==q.ExpectedTargetRevision);
            var equipment=HistoricalEquipment(test,row.Equipment,issuedBefore);
            Require(WeaponAllowed(skill.WeaponRequirement,equipment.WeaponType)&&map.Navigation.Contains(row.Position)&&
                AdventureNavigation.Distance(CombatTestMapProfile.Project(row.Position),CombatTestMapProfile.Project(target.Position))<=Math.Clamp(skill.UseRange*rules.SourceRangeScale,.5,12)&&
                map.Navigation.ContainsSegment(row.Position,target.Position));
            int hpBefore=target.Hp,playerBefore=hp,manaBefore=mana;
            uint seed=projection.RandomSeed;bool hit=(int)(Next(ref seed)%100)<rules.HitPercent;
            int raw=checked((level*rules.LevelDamage+(equipment.PhysicalMin+equipment.PhysicalMax)/2)*(100+q.SkillLevel*rules.SkillLevelPercent)/100);
            int damage=hit?Math.Min(target.Hp,Math.Max(1,raw-Math.Max(0,target.OuterDefense))):0;
            target.Hp-=damage;target.Revision++;mana-=rules.ManaCost;stamina-=rules.StaminaCost;projection.RandomSeed=seed;projection.CooldownUntilMs=checked(row.UnixMs+rules.CooldownMs);
            Emit(projection,q,"Cast",0,hpBefore,hpBefore,playerBefore,playerBefore,manaBefore,mana,row.UnixMs);
            Emit(projection,q,hit?"Damage":"Miss",damage,hpBefore,target.Hp,playerBefore,playerBefore,manaBefore,mana,row.UnixMs);
            if(hit)Emit(projection,q,"Hurt",0,target.Hp,target.Hp,playerBefore,playerBefore,manaBefore,mana,row.UnixMs);
            if(target.Hp==0)Emit(projection,q,"Death",0,0,0,playerBefore,playerBefore,manaBefore,mana,row.UnixMs);
            else if(rules.MonsterRetaliates)
            {
                int retaliation=Math.Min(hp,Math.Max(1,(target.PhysicalMin+target.PhysicalMax)/2+target.Level-equipment.OuterDefense));hp-=retaliation;
                Emit(projection,q,hp==0?"PlayerDeath":"Retaliation",retaliation,target.Hp,target.Hp,playerBefore,hp,manaBefore,mana,row.UnixMs);
            }
            Emit(projection,q,"Completed",0,target.Hp,target.Hp,hp,hp,manaBefore,mana,row.UnixMs);
        }
        long ordinal=0;
        foreach(var receipt in test.Receipts)
        {
            ordinal++;
            if(passive is not null)hp=passive.BeforeReceipt(ordinal,hp,maxHp,currentMap);
            ReplayOriginalReceipt(receipt);
            passive?.AfterReceipt(ordinal,hp,maxHp,currentMap);
        }
        if(passive is not null)hp=passive.FinishHp(hp,maxHp,currentMap);

        Require(resolutionCount==resolutions.Count&&currentMap==player.Position.Map&&hp==player.Hp&&maxHp==player.MaxHp&&mana==test.Resources.Mana&&
            maxMana==test.Resources.MaxMana&&stamina==test.Resources.Stamina&&maxStamina==test.Resources.MaxStamina&&hasCombat==(actual is not null));
        if(actual is null){passive?.OriginalLedgerCompleted();return passive;}
        Require(actual.Epoch==projection.Epoch&&actual.ReturnPosition==projection.ReturnPosition&&actual.SpawnGeneration==projection.SpawnGeneration&&
            actual.RandomSeed==projection.RandomSeed&&actual.CooldownUntilMs==projection.CooldownUntilMs&&actual.LastEventId==projection.LastEventId&&
            actual.Events.SequenceEqual(projection.Events)&&actual.Monsters.Count==projection.Monsters.Count);
        foreach(var (key,m) in projection.Monsters)
            Require(actual.Monsters.TryGetValue(key,out var held)&&held.Generation==m.Generation&&held.Revision==m.Revision&&held.Hp==m.Hp);
        passive?.OriginalLedgerCompleted();return passive;
    }
    private static CombatTestEquipmentStats HistoricalEquipment(StoredCombatTestPlayer test,Dictionary<int,long> equipment,HashSet<long> issuedBefore)
    {
        int weapon=-1,pmin=0,pmax=0,mmin=0,mmax=0,outer=0,inner=0;
        if(equipment.Count>5||equipment.Values.Distinct().Count()!=equipment.Count)throw new InvalidDataException("combat_test_historical_equipment");
        foreach(var (slot,id) in equipment)
        {
            if(!issuedBefore.Contains(id)||test.Items?.Issued.TryGetValue(id,out var issue)!=true||issue is null||
                CombatTestItemPins.Items.SingleOrDefault(d=>d.Key==issue.ItemKey) is not{} item||
                item.IsPotion||item.EquipmentSlot!=slot)throw new InvalidDataException("combat_test_historical_equipment_source");
            if(item.IsWeapon){weapon=item.Detail;pmin=item.PhysicalMin;pmax=item.PhysicalMax;mmin=item.MagicMin;mmax=item.MagicMax;}
            outer=checked(outer+item.OuterDefense);inner=checked(inner+item.InnerDefense);
        }
        return new(weapon,pmin,pmax,mmin,mmax,outer,inner);
    }
}
