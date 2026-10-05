using Jianxia2.BusinessHost.Training;

/// <summary>
/// Pure managed training checks. The first 42 cases reproduce the independent expected constants in
/// docs/server-behavior/combat-evidence/static-vectors.json. They do not execute original GS or
/// certify actor defaults, target legality, whole-game RNG order, or original HP/death lifecycle.
/// The remaining checks concern the explicitly NEW training admission and settlement contract.
/// </summary>
internal static class TrainingArithmeticChecks
{
    public static int Run()
    {
        int assertions = 0;
        void Check(bool condition, string label)
        {
            assertions++;
            if (!condition) throw new Exception("training_arithmetic_assertion_failed:" + label);
        }
        void Equal<T>(T expected, T actual, string label) where T : IEquatable<T>
            => Check(expected.Equals(actual), label + $" expected={expected} actual={actual}");
        void Throws<T>(Action action, string label) where T : Exception
        {
            assertions++;
            try { action(); }
            catch (T) { return; }
            throw new Exception("training_arithmetic_missing_exception:" + label);
        }

        // hit-1..10, including truncation before B and the 2^24 float32 counterexample.
        (int H, int D, int Bonus, int Reduction, int Expected)[] hits =
        [
            (0,100,0,0,5), (9,100,0,0,5), (10,100,0,0,10), (50,100,0,0,50),
            (100,100,0,0,95), (60,100,3,8,55), (1,0,0,0,95), (59,100,0,0,50),
            (-1,3,40,0,10), (16777217,167772170,0,0,5)
        ];
        for (int i = 0; i < hits.Length; i++)
        {
            var v = hits[i];
            Equal(v.Expected, TrainingArithmetic.HitRate(new(v.H,v.D,v.Bonus,v.Reduction,10,10,5,95)), "hit-" + (i+1));
        }

        // attack-1..11: the external sample is never obtained from the probability LCG.
        (int Low, int High, int Mode, int Draw, AttackOverride Override, int Expected)[] attacks =
        [
            (100,110,0,0,AttackOverride.None,100), (100,110,0,9,AttackOverride.None,109),
            (100,110,0,10,AttackOverride.None,100), (100,110,0,21,AttackOverride.None,101),
            (100,110,0,1,AttackOverride.Maximum,110), (100,110,0,1,AttackOverride.Midpoint,105),
            (100,100,0,0,AttackOverride.None,100), (100,111,1,0,AttackOverride.None,100),
            (100,111,2,0,AttackOverride.None,111), (100,111,3,0,AttackOverride.None,105),
            (-10,10,0,0,AttackOverride.None,0)
        ];
        for (int i = 0; i < attacks.Length; i++)
        {
            var v = attacks[i];
            Equal(v.Expected, TrainingArithmetic.SampleAttack(new(v.Low,v.High,v.Mode,v.Draw,v.Override)), "attack-"+(i+1));
        }

        // factor-1..5: separate integer truncations, then the double level term.
        (FactorInput Input, int Expected)[] factors =
        [
            (new(new(3,3,0,0,0),new(50,50,0,0,0,0,0,50,0),0,0,1),3),
            (new(new(-3,0,0,0,0),new(50,0,0,0,0,0,0,0,0),0,0,1),-1),
            (new(new(0,0,0,0,0),new(0,0,0,0,0,0,100,0,0),123,0,1),123),
            (new(new(0,0,0,0,0),new(0,0,0,0,0,0,500,0,0),123,0,10),615),
            (new(new(0,0,0,0,0),new(0,0,0,0,0,50,0,0,7),0,3,1),8)
        ];
        for (int i = 0; i < factors.Length; i++)
            Equal(factors[i].Expected, TrainingArithmetic.Factor(factors[i].Input), "factor-"+(i+1));

        // probability-1..7: PA consumes Attack, PB*E is not divided by100, and P can exceed100.
        (ProbabilityInput Input, int Expected)[] probabilities =
        [
            (new(25,0,0,100,0,80,0,1),20), (new(0,50,0,100,0,80,1,1),50),
            (new(0,0,75,100,0,80,0,3),2), (new(25,7,75,50,3,80,2,3),21),
            (new(0,0,0,100,100,80,0,1),100), (new(0,0,0,100,-5,80,0,1),0),
            (new(0,0,0,100,150,80,0,1),150)
        ];
        for (int i = 0; i < probabilities.Length; i++)
            Equal(probabilities[i].Expected, TrainingArithmetic.Probability(probabilities[i].Input), "probability-"+(i+1));

        // cap-0, cap--1, cap-99. These are identity-adjustment cases only.
        Equal(100, TrainingArithmetic.ApplyIdentityCap(100,0), "cap-0");
        Equal(100, TrainingArithmetic.ApplyIdentityCap(100,-1), "cap--1");
        Equal(99, TrainingArithmetic.ApplyIdentityCap(100,99), "cap-99");

        // Six documented RNG cases, each with an independent literal next seed/draw/pass result.
        (int P, bool Expected)[] rngCases = [(73,false),(74,true),(0,false),(100,true),(-1,false),(101,true)];
        for (int i = 0; i < rngCases.Length; i++)
        {
            var result = TrainingArithmetic.DrawProbability(0,rngCases[i].P);
            Equal(29573u,result.NextSeed,"rng-seed-"+i);
            Equal(73,result.Draw,"rng-draw-"+i);
            Equal(rngCases[i].Expected,result.Passed,"rng-pass-"+i);
        }
        Equal(42, hits.Length+attacks.Length+factors.Length+probabilities.Length+3+rngCases.Length, "documented-vector-count");

        // Additional probability/float32 boundaries and checked integer admission.
        Equal(95, TrainingArithmetic.HitRate(new(int.MaxValue,int.MaxValue,0,0,10,10,5,95)), "hit-intmax-float-rounding");
        Equal(95, TrainingArithmetic.HitRate(new(1,int.MinValue,0,0,10,10,5,95)), "negative-dodge-clamps-one");
        Equal(95, TrainingArithmetic.HitRate(new(2147483520,1,0,0,100,1,5,95)), "last-float-below-intmax-admitted");
        Throws<OverflowException>(()=>TrainingArithmetic.HitRate(new(int.MaxValue,1,0,0,100,1,5,95)), "float-rounded-intmax-outside-int32");
        Throws<OverflowException>(()=>TrainingArithmetic.HitRate(new(int.MinValue,1,0,0,100,1,5,95)), "original-100-minus-overflow-not-simplified");
        Throws<OverflowException>(()=>TrainingArithmetic.HitRate(new(100000000,1,0,0,10,10,5,95)), "hit-quotient-times-B-overflow");
        Throws<OverflowException>(()=>TrainingArithmetic.HitRate(new(1,1,int.MaxValue,0,10,10,5,95)), "hit-bonus-overflow-before-clamp");
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.HitRate(new(1,1,0,0,0,10,5,95)), "hit-zero-A");
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.HitRate(new(1,1,0,0,10,10001,5,95)), "hit-config-B-upper-limit");
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.HitRate(new(1,1,0,0,10,10,96,95)), "hit-reversed-clamp");
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.HitRate(new(1,1,0,0,10,10,0,101)), "hit-max-rate-over100");

        Equal(-3, TrainingArithmetic.SampleAttack(new(-3,5,0,0,AttackOverride.None)), "attack-negative-min-positive-sum");
        Equal(0, TrainingArithmetic.SampleAttack(new(-20,-10,2,0,AttackOverride.Maximum)), "attack-negative-sum-precedes-mode-and-override");
        Equal(1, TrainingArithmetic.SampleAttack(new(1,2,0,int.MaxValue,AttackOverride.None)), "external-draw-intmax-admitted");
        Throws<OverflowException>(()=>TrainingArithmetic.SampleAttack(new(int.MaxValue,int.MaxValue,0,0,AttackOverride.None)), "attack-sum-overflow");
        Throws<OverflowException>(()=>TrainingArithmetic.SampleAttack(new(-1,int.MaxValue,0,0,AttackOverride.None)), "attack-width-overflow");
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.SampleAttack(new(2,1,0,0,AttackOverride.None)), "attack-reversed-range");
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.SampleAttack(new(1,2,0,-1,AttackOverride.None)), "attack-negative-external-draw");
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.SampleAttack(new(1,2,4,0,AttackOverride.None)), "attack-unknown-mode");
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.SampleAttack(new(1,2,0,0,(AttackOverride)99)), "attack-unknown-override");

        FactorInput ordinaryFactor = new(new(0,0,0,0,0),new(0,0,0,0,0,0,100,0,0),0,0,1);
        Equal(-1, TrainingArithmetic.Factor(new(new(-3,0,0,0,0),new(50,0,0,0,0,0,0,50,0),0,0,1)), "negative-double-truncates-toward-zero");
        Equal(int.MaxValue, TrainingArithmetic.Factor(ordinaryFactor with { Coefficients = new(0,0,0,0,0,0,0,0,int.MaxValue) }), "factor-intmax-final-admitted");
        Equal(int.MinValue, TrainingArithmetic.Factor(ordinaryFactor with { Coefficients = new(0,0,0,0,0,0,0,0,int.MinValue) }), "factor-intmin-final-admitted");
        Throws<OverflowException>(()=>TrainingArithmetic.Factor(ordinaryFactor with { Attack=int.MaxValue }), "factor-int32-product-before-divide");
        Throws<OverflowException>(()=>TrainingArithmetic.Factor(new(new(int.MaxValue,0,0,0,0),new(2,0,0,0,0,0,0,0,0),0,0,1)), "factor-stat-product-overflow");
        Throws<OverflowException>(()=>TrainingArithmetic.Factor(new(new(100,0,0,0,0),new(100,0,0,0,0,0,0,int.MaxValue,0),0,0,int.MaxValue)), "factor-double-outside-int32");
        Throws<OverflowException>(()=>TrainingArithmetic.Factor(ordinaryFactor with { Attack=1,Coefficients=new(0,0,0,0,0,0,100,0,int.MaxValue) }), "factor-double-final-overflow");

        Equal(2, TrainingArithmetic.Probability(new(0,0,-75,50,3,0,0,3)), "probability-negative-term-truncates");
        Equal(int.MaxValue, TrainingArithmetic.Probability(new(0,0,0,0,int.MaxValue,0,0,0)), "probability-does-not-clamp-over100");
        Throws<OverflowException>(()=>TrainingArithmetic.Probability(new(int.MaxValue,0,0,100,0,2,0,0)), "probability-PA-product-overflow");
        Throws<OverflowException>(()=>TrainingArithmetic.Probability(new(0,int.MaxValue,0,100,0,0,2,0)), "probability-PB-product-overflow");
        Throws<OverflowException>(()=>TrainingArithmetic.Probability(new(0,0,int.MaxValue,100,0,0,0,2)), "probability-PC-product-overflow");
        Throws<OverflowException>(()=>TrainingArithmetic.Probability(new(0,30000000,0,100,0,0,1,0)), "probability-PD-product-overflow");
        Throws<OverflowException>(()=>TrainingArithmetic.Probability(new(0,1,0,100,int.MaxValue,0,1,0)), "probability-PX-add-overflow");

        ProbabilityDraw wrapped = TrainingArithmetic.DrawProbability(uint.MaxValue,int.MaxValue);
        Equal(25696u,wrapped.NextSeed,"probability-uint32-explicit-wrap");
        Equal(96,wrapped.Draw,"probability-wrapped-draw");
        Equal(true,wrapped.Passed,"probability-intmax-passes");
        ProbabilityDraw zero = TrainingArithmetic.DrawProbability(0,0);
        ProbabilityDraw hundred = TrainingArithmetic.DrawProbability(zero.NextSeed,100);
        ProbabilityDraw negative = TrainingArithmetic.DrawProbability(hundred.NextSeed,int.MinValue);
        Equal(114684094u,hundred.NextSeed,"P0-consumption-preserves-second-state");
        Equal(94,hundred.Draw,"P100-second-draw");
        Equal(2248630523u,negative.NextSeed,"negative-probability-third-state");
        Equal(false,negative.Passed,"intmin-probability-fails-after-draw");

        // Every Series7 table cell is independently fixed from the evidence's 49 literal bytes.
        int[,] expectedTable =
        {
            {100,75,75,75,75,75,0}, {125,75,150,100,50,100,50},
            {125,50,75,100,100,150,50}, {125,100,100,75,150,50,50},
            {125,150,100,50,75,100,50}, {125,100,50,150,100,75,50},
            {150,125,125,125,125,125,75}
        };
        SettlementInput basis = new(TrainingArithmeticContract.NewTrainingNoSpecialStateV1,100,20,30,10,
            0,0,new(0,0,0,0,0,0),new(50,0),80,0,0,0);
        for (int a = 0; a < 7; a++)
            for (int t = 0; t < 7; t++)
            {
                Equal(expectedTable[a,t],TrainingArithmetic.SeriesFactor(a,t),$"series-table-{a}-{t}");
                var s = TrainingArithmetic.ResolveSettlement(basis with { FixedDefense=0,PercentDefense=0,
                    AttackerSeries=a,TargetSeries=t,Destiny=new(0,0),CurrentHp=1000 },0);
                Equal((long)expectedTable[a,t],s.DamageAfterSeries,$"series-settlement-{a}-{t}");
                Equal(Math.Max(expectedTable[a,t],1),s.Damage,$"series-minimum-{a}-{t}");
            }
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.SeriesFactor(-1,0), "series-negative-index");
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.SeriesFactor(0,7), "series-upper-index");

        var example = TrainingArithmetic.ResolveSettlement(basis,0);
        Equal(100,example.FactorValue,"settlement-X100");
        Equal(100,example.PreDefenseDamage,"settlement-pre-defense");
        Equal(18,example.FixedDefenseAfterPenetration,"settlement-penetration");
        Equal(30,example.PercentageDefense,"settlement-percent-defense");
        Equal(48,example.TotalDefense,"settlement-total-defense");
        Equal(48,example.AppliedDefense,"settlement-clamped-defense");
        Equal(52L,example.DamageAfterDefense,"settlement-post-defense");
        Equal(52L,example.DamageAfterSeries,"settlement-post-series");
        Equal(false,example.CriticalDraw.Passed,"settlement-zero-critical-fails");
        Equal(29573u,example.NextSeed,"settlement-zero-critical-still-consumes");
        Equal(1050,example.DestinyPerThousand,"settlement-destiny");
        Equal(54L,example.DamageAfterDestiny,"settlement-post-destiny");
        Equal(54,example.Damage,"settlement-capped-damage");
        Equal(26,example.HpAfter,"settlement-hp26-not-death-claim");

        var completeDefense = TrainingArithmetic.ResolveSettlement(basis with { FixedDefense=10000,PercentDefense=0 },0);
        Equal(100,completeDefense.AppliedDefense,"defense-clamps-to-F");
        Equal(0L,completeDefense.DamageAfterDefense,"complete-defense-zero-before-minimum");
        Equal(1,completeDefense.Damage,"post-destiny-minimum1");
        var negativeDefense = TrainingArithmetic.ResolveSettlement(basis with { FixedDefense=-20,PercentDefense=-30,Destiny=new(0,0),CurrentHp=180 },0);
        Equal(0,negativeDefense.AppliedDefense,"negative-defense-clamps0");
        Equal(100,negativeDefense.Damage,"negative-defense-not-healing-or-extra-damage");
        var overkill = TrainingArithmetic.ResolveSettlement(basis with { CurrentHp=5 },0);
        Equal(5,overkill.Damage,"current-HP-cap");
        Equal(0,overkill.HpAfter,"arithmetic-HP-zero");
        var alreadyZero = TrainingArithmetic.ResolveSettlement(basis with { CurrentHp=0 },0);
        Equal(0,alreadyZero.Damage,"zero-HP-cap-after-minimum1");
        Equal(0,alreadyZero.HpAfter,"zero-HP-remains-zero");
        var zeroCaller = TrainingArithmetic.ResolveSettlement(basis with { CallerPercent=100,FixedDefense=0,PercentDefense=0 },0);
        Equal(1,zeroCaller.PreDefenseDamage,"caller-reduction-minimum1-before-defense");
        var corrections = TrainingArithmetic.ResolveSettlement(basis with { GroupPercent=20,CallerPercent=10,CallerFlat=7,FixedDefense=0,PercentDefense=0,Destiny=new(0,0),CurrentHp=500 },0);
        Equal(103,corrections.PreDefenseDamage,"explicit-group-caller-arithmetic");
        Equal(1,TrainingArithmetic.ResolveSettlement(basis with { AttackValue=-2,FixedDefense=0,PercentDefense=0 },0).PreDefenseDamage,"negative-value-pre-defense-minimum");

        // Per-stage truncation matters: 103*.75=>77; *1.1=>84; *1.05=>88, not89.
        var critical = TrainingArithmetic.ResolveSettlement(basis with { AttackValue=103,FixedDefense=0,
            PercentDefense=0,AttackerSeries=0,TargetSeries=1,Critical=new(50,0,0,0,0,0),CurrentHp=200 },2);
        Equal(27,critical.CriticalDraw.Draw,"critical-explicit-draw");
        Equal(true,critical.CriticalDraw.Passed,"critical-draw-below50");
        Equal(10,critical.CriticalBonus,"critical-default-bonus10");
        Equal(77L,critical.DamageAfterSeries,"critical-series-before-critical");
        Equal(84L,critical.DamageAfterCritical,"critical-truncation");
        Equal(88L,critical.DamageAfterDestiny,"destiny-after-critical-truncation");
        Equal(112,critical.HpAfter,"critical-final-HP");
        Equal(50,TrainingArithmetic.CriticalChance(new(1000,0,0,0,0,0)),"critical-chance-upper50");
        Equal(0,TrainingArithmetic.CriticalChance(new(-1,0,0,0,0,0)),"critical-chance-lower0");
        Equal(300,TrainingArithmetic.CriticalDamageBonus(new(0,0,0,1000,0,0)),"critical-bonus-upper300");
        Equal(0,TrainingArithmetic.CriticalDamageBonus(new(0,0,0,-100,0,0)),"critical-bonus-lower0");
        Equal(600,TrainingArithmetic.DestinyPerThousand(new(-1000,0)),"destiny-lower600");
        Equal(1150,TrainingArithmetic.DestinyPerThousand(new(1000,0)),"destiny-upper1150");
        Throws<OverflowException>(()=>TrainingArithmetic.CriticalChance(new(int.MaxValue,1,0,0,0,0)),"critical-chance-overflow-before-clamp");
        Throws<OverflowException>(()=>TrainingArithmetic.CriticalDamageBonus(new(0,0,0,int.MaxValue,0,0)),"critical-bonus-overflow-before-clamp");
        Throws<OverflowException>(()=>TrainingArithmetic.DestinyPerThousand(new(int.MaxValue,0)),"destiny-overflow-before-clamp");

        // NEW admission rejects out-of-domain inputs before any external state can be changed.
        Throws<ArgumentException>(()=>TrainingArithmetic.ResolveSettlement(basis with { Contract=TrainingArithmeticContract.Unspecified },0),"explicit-contract-required");
        Throws<ArgumentException>(()=>TrainingArithmetic.ResolveSettlement(basis with { Contract=(TrainingArithmeticContract)99 },0),"unknown-contract-rejected");
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.ResolveSettlement(basis with { CurrentHp=-1 },0),"negative-HP-rejected");
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.ResolveSettlement(basis with { CallerPercent=101 },0),"caller-percent-invalid");
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.ResolveSettlement(basis with { CallerFlat=-1 },0),"caller-flat-invalid");
        Throws<ArgumentOutOfRangeException>(()=>TrainingArithmetic.ResolveSettlement(basis with { AttackerSeries=7 },0),"settlement-series-invalid");
        Throws<OverflowException>(()=>TrainingArithmetic.ResolveSettlement(basis with { AttackValue=21474837 },0),"X100-product-overflow");
        Throws<OverflowException>(()=>TrainingArithmetic.ResolveSettlement(basis with { GroupPercent=int.MaxValue },0),"group-add-overflow");
        Throws<OverflowException>(()=>TrainingArithmetic.ResolveSettlement(basis with { GroupPercent=30000000 },0),"correction-product-overflow");
        Throws<OverflowException>(()=>TrainingArithmetic.ResolveSettlement(basis with { AttackValue=-2,CallerFlat=int.MaxValue },0),"caller-flat-subtract-overflow");
        Throws<OverflowException>(()=>TrainingArithmetic.ResolveSettlement(basis with { PenetrationPercent=int.MinValue },0),"penetration-subtract-overflow");
        Throws<OverflowException>(()=>TrainingArithmetic.ResolveSettlement(basis with { FixedDefense=int.MaxValue },0),"fixed-defense-product-overflow");
        Throws<OverflowException>(()=>TrainingArithmetic.ResolveSettlement(basis with { PercentDefense=214749 },0),"percentage-second-product-not-algebraically-simplified");
        Throws<OverflowException>(()=>TrainingArithmetic.ResolveSettlement(basis with { Critical=new(50,0,0,int.MaxValue,0,0) },2),"critical-hit-bonus-overflow");
        Equal(false,TrainingArithmetic.ResolveSettlement(basis with { Critical=new(0,0,0,int.MaxValue,0,0) },2).CriticalDraw.Passed,"unused-critical-bonus-not-evaluated");
        var maximumFinite = TrainingArithmetic.ResolveSettlement(basis with { AttackValue=21474836,
            FixedDefense=0,PercentDefense=0,AttackerSeries=6,TargetSeries=0,Critical=new(50,0,0,290,0,0),Destiny=new(150,0),CurrentHp=int.MaxValue },2);
        Equal(148176368L,maximumFinite.DamageAfterDestiny,"checked-int32-inputs-with-signed64-later-scaling");
        Equal(1999307279,maximumFinite.HpAfter,"large-finite-HP-subtraction");

        // Example of the parent's NEW replay schedule, explicitly not original complete consumption order.
        var miss = TrainingArithmetic.DrawProbability(0,50);
        Equal(false,miss.Passed,"NEW-miss-consumes-only-hit");
        Equal(29573u,miss.NextSeed,"NEW-miss-next-seed");
        var hit = TrainingArithmetic.DrawProbability(0,95);
        var factorProbability = TrainingArithmetic.DrawProbability(hit.NextSeed,100);
        var scheduledSettlement = TrainingArithmetic.ResolveSettlement(basis,factorProbability.NextSeed);
        Equal(2248630523u,scheduledSettlement.NextSeed,"NEW-hit-factor100-critical0-three-draws");
        Equal(23,scheduledSettlement.CriticalDraw.Draw,"NEW-critical-third-draw");
        Equal(73,hit.Draw,"NEW-hit-first-draw");
        Equal(94,factorProbability.Draw,"NEW-factor-second-draw");
        return assertions;
    }
}
