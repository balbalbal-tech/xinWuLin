using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
using SourceAttack = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

// Explicit synthetic source fixture. This never inserts a weapon, inventory,
// actor, attribute witness, grant or journal into an ordinary world.
internal static class MingjingFixture
{
    internal static LuohanMagicAttackSnapshot Create()
    {
        var item = GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
            MobileTumoEquipmentPolicy.StaffTemplate, 123456, 1000);
        var attrs = BladeRootCombatArithmetic.ProjectTestAttributes(1, 0);
        var domain = ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets
            .ToArray().ToDictionary(x => x, _ => 0), true);
        var attack = SourceAttack.Project(new(5, 0, attrs,
            new(true, 1, true, 8, 70, 1, item.PhysicalPacked, item.MagicPacked), item.Series), domain);
        return new(1, 1, 123, 123, 3, 1, 123456, 1000, 8, 70,
            item.PhysicalPacked, item.MagicPacked, item.Series, 1, 0, attrs, attack.Physical, attack.Magic);
    }

    internal static void ValidateStaff(Action<bool,string> check, Action<Action,string> reject)
    {
        var s = Create();
        MingjingRootCombatArithmetic.ValidatePreparedStaff(s);
        check(true, "mingjing source-rebuilt staff fixture exact identity accepted; not an ordinary instance");
        foreach(var bad in new[] {
            s with {Version=2}, s with {InventoryRevision=0}, s with {PlayerLevel=2},
            s with {PlayerRoute=1}, s with {Detail=3}, s with {Durability=69},
            s with {WeaponGuid=0}, s with {WeaponSerial=124}, s with {SourceInstanceId=8},
            s with {SourceGeneration=2}, s with {PhysicalPacked=s.PhysicalPacked^1},
            s with {MagicPacked=s.MagicPacked^1}, s with {WeaponSeries=5},
            s with {Physical=default}, s with {Magic=default},
            s with {Attributes=s.Attributes with {Strength18=11}}
        }) reject(()=>MingjingRootCombatArithmetic.ValidatePreparedStaff(bad), "mingjing rejects altered staff identity or source projection");
    }

    internal static void ValidateActualArithmetic(Action<bool,string> check, Action<Action,string> reject)
    {
        var s=Create(); var health=MobileBladeRootEnduranceContract.TargetHealth;
        BladeRootCombatTrace? positive=null, miss=null;
        for(uint seed=0;seed<10000&&(positive is null||miss is null);seed++)
        {
            var t=MingjingRootCombatArithmetic.Resolve(s,1440,seed,456,health,null);
            if(t.Outcome=="hit")positive??=t;
            else if(t.Outcome=="miss")miss??=t;
        }
        check(positive is not null&&miss is not null,"mingjing actual bounded Lua permits source arithmetic hit and miss fixtures");
        var hit=positive!;
        check(hit.RawFactor==125&&hit.Damage==119&&hit.HpAfter==1321,"mingjing five256 raw125 Type1 fixed3 plus percent3 damage119");
        check(hit.DrawCount==3&&hit.MagicAttack is {ExternalDrawCount:0,ExternalSeedBefore:456,ExternalSeedAfter:456},"mingjing 3 probability draws and unchanged external stream");
        check(hit.MagicAttack is {SampledAttack:null,SampledWeapon:null,AttackExternalDraw:null,WeaponExternalDraw:null,MaximumOverrideDraw:null,MidpointOverrideDraw:null},"mingjing no fabricated attack or weapon sample");
        check(hit.MagicAttack?.Type1Settlement is {Factor:125,PreDefense:125,Defense.Fixed:3,Defense.Percent:3,Damage:119},"mingjing explicit Type1 trace");
        check(miss is {DrawCount:1,Damage:0,HpAfter:1440,Settlement:null}&&miss.MagicAttack?.Type1Settlement is null,"mingjing miss stops before factor and critical; no damage");
        var repeat=MingjingRootCombatArithmetic.Resolve(s,1440,hit.SeedBefore,456,health,null);
        check(repeat==hit,"mingjing same explicit source inputs deterministic trace");
        var cap=MingjingRootCombatArithmetic.Resolve(s,10,hit.SeedBefore,456,health,null);
        check(cap.Damage==10&&cap.HpAfter==0,"mingjing damage capped to current life");
        reject(()=>MingjingRootCombatArithmetic.Resolve(s,0,hit.SeedBefore,456,health,null),"mingjing dead target rejected");
        reject(()=>MingjingRootCombatArithmetic.Resolve(s,1441,hit.SeedBefore,456,health,null),"mingjing HP beyond policy rejected");
        reject(()=>MingjingRootCombatArithmetic.Resolve(s,1440,hit.SeedBefore,456,health with {MaxHp=9999},null),"mingjing unknown health policy rejected");
        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new {FixtureOnly=true,OrdinaryAdmission=false,Hit=hit,Miss=miss}));
    }
}
