using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;

namespace Jianxia2.BusinessHost;

internal sealed record MobilePracticeTargetStamp([property:JsonRequired] string SessionEpoch,[property:JsonRequired] uint TargetUid,[property:JsonRequired] long CreationGeneration,[property:JsonRequired] long Revision,[property:JsonRequired] int Hp,[property:JsonRequired] int MaxHp,[property:JsonRequired] int TargetLevel)
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? PopulationDigest{get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? WorldIdentity{get;init;}
}
internal sealed record MobilePracticeLearnReceipt([property:JsonRequired] string OperationId,[property:JsonRequired] long LearnedMs,[property:JsonRequired] int CharacterGeneration,[property:JsonRequired] int ActualLevel,[property:JsonRequired] int SkillId,[property:JsonRequired] int SkillLevel,[property:JsonRequired] string SourceSha256,[property:JsonRequired] string ProfileSha256,[property:JsonRequired] uint ProbabilitySeed,[property:JsonRequired] uint ByteSeed);
internal sealed record MobilePracticeImpactReceipt([property:JsonRequired] int StageSkill,[property:JsonRequired] long ResolvedMs,[property:JsonRequired] MobilePracticeTargetStamp TargetBefore,[property:JsonRequired] int HpAfter,[property:JsonRequired] int Damage,[property:JsonRequired] LuohanImpactTrace Trace,[property:JsonRequired] LuohanSubTrace? Sub)
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public DaxumiImpactTrace? Daxumi {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileEquipmentCombatImpact? EquipmentCombat {get;init;}
}
internal sealed record MobilePracticeRootReceipt([property:JsonRequired] long Sequence,[property:JsonRequired] string OperationId,[property:JsonRequired] long AcceptedMs,[property:JsonRequired] MobilePracticeTargetStamp Target,[property:JsonRequired] int GasBefore,[property:JsonRequired] int GasAfter,[property:JsonRequired] int GasCost,[property:JsonRequired] long CooldownUntilMs,[property:JsonRequired] int NextStage,[property:JsonRequired] string Status,[property:JsonRequired] IReadOnlyList<MobilePracticeImpactReceipt> Impacts)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileEquipmentCombatWeapon? EquipmentCombatWeapon {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? RootSkill {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? DaxumiSourceSequence {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobilePracticeManaReceipt? Mana {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public LuohanSubTrace? RootSub {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileWenshuLedger? MissileLedger {get;init;}
}
internal sealed record StoredMobilePracticeSkill
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredMobileEquipmentCombatRng? EquipmentCombatRng {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobilePracticeDaxumiLearningReceipt? DaxumiLearning {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public uint? DaxumiSelectionSeed {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobilePracticeSecondLearningReceipt? SecondLearning {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobilePracticeFuhuLearningReceipt? FuhuLearning {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobilePracticeWenshuLearningReceipt? WenshuLearning {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public uint? SelectionSeed {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobilePracticeWeituoLearningReceipt? WeituoLearning {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public uint? WeituoSelectionSeed {get;init;}
    [JsonRequired] public required string Policy {get;init;}
    [JsonRequired] public required MobilePracticeLearnReceipt Learning {get;init;}
    [JsonRequired] public required int Gas {get;init;}
    [JsonRequired] public required uint ProbabilitySeed {get;init;}
    [JsonRequired] public required uint ByteSeed {get;init;}
    [JsonRequired] public required IReadOnlyList<MobilePracticeRootReceipt> Casts {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<MobilePracticeSupplyReceipt>? Supplies {get;init;}
}
internal static partial class MobilePracticeSkillPolicy
{
    internal const string Id="new-mobile-l2-practice-gs35-v1";
    internal const string SourcePins="gs5988037:35=89b36bfea8d85595879d0c98f68e0df9b5d726eb;177=7110747eeff492ee95bee1f97f88152a2911b892;178=49393adf726a7234863749ed19af367a9f80894c";
    internal static string SourceSha256=>AdventureInitialPolicy.Digest(SourcePins);
    // Explicit NEW practice inputs. Table columns4/3/0 are not claimed to be
    // the final native recalc attributes. EffectiveLevelDifference0 is NEW,
    // independent of the recorded actual caster2 and target9 identities.
    internal static LuohanQaProfile Profile {get;}=new()
    {
        Policy=Id,Attack=100,Hit=100,Dodge=0,FixedDefense=4,PercentDefense=3,Penetration=10,
        EffectiveLevelDifference=0,GasPercent=0,GasReduction=0,SubAttribute9f=0,SubAdd105=0,SubAddE3=0,
        SubRecordSigned16=0,SubByteBonus=0,Child178Available=true,FetterImmunity=0,TargetMaxHp=144,
        Admit177=true,Admit178=true,Clock=new(){Version="new-mobile-practice35-clock-v1",FirstImpactMs=400,
            MainSpacingMs=500,ChildOneMainMs=900,ChildTwoMainMs=1400,CooldownMs=2000,FetterMs=2000,
            CancelOnMovement=true,CancelOnLogout=true}
    };
    internal static string ProfileSha256=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(Profile,BusinessStore.Json));
    internal static LuohanQaProfile ProfileFor(OnlineState state)=>state.MobileEquipmentCombatWorld is null?Profile:MobileEquipmentCombatPolicy.Profile;
    internal static string ProfileHashFor(OnlineState state)=>state.MobileEquipmentCombatWorld is null?ProfileSha256:MobileEquipmentCombatPolicy.ProfileHash;
    internal static bool ValidOperation(string value)=>value is{Length:>=1 and <=64}&&value.All(c=>char.IsAsciiLetterOrDigit(c)||c is '-' or '_');
    internal static void RequireTarget(MobilePracticeTargetStamp t)
    {
        if(t is null||!ValidOperation(t.SessionEpoch)||!Jianxia2.Shared.MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,t.TargetUid,includeCombatDensity:true,includeCombatField:true)||t.CreationGeneration<=0||t.Revision<=0||
            t.Hp is <1 or >144||t.MaxHp!=144||t.TargetLevel!=9)throw new InvalidDataException("mobile_practice_target");
    }
    internal static void RequireOwner(OnlineState s,uint id,int generation)
    {
        if(!s.MobileMetricRecords.TryGetValue(id,out var m)||m.GrowthPolicy!=MobileMetricGrowthPolicy.Id||
            !s.AdventurePlayers.TryGetValue(id,out var p)||p.CharacterGeneration!=generation||
            !s.Gameplay.Actors.TryGetValue(id,out var a)||a.Generation!=generation||a.Level!=2||a.Potential!=3||
            !MobileMetricGrowthPolicy.Eligible(s,id)||p.OrdinaryGrowth?.Receipts is not{Count:1}||
            p.OrdinaryGrowth.Receipts[0].Cost!=10||p.OrdinaryGrowth.Receipts[0].TargetLevel!=2)
            throw new InvalidDataException("mobile_practice_actual_level2_growth_required");
    }
    internal static void Validate(OnlineState s)
    {
        foreach(var (id,m) in s.MobileMetricRecords)
        {
            if(m?.PracticeSkill is not {} v)continue;
            ValidateSkill(s,id,m,v);
        }
    }
    private static void ValidateSkill(OnlineState s,uint id,StoredMobileMetric m,StoredMobilePracticeSkill v,int lessonDepth=0)
    {
            if(lessonDepth>5)throw new InvalidDataException("mobile_practice_lesson_depth");
            RequireOwner(s,id,checked((int)m.CharacterGeneration));
            var l=v.Learning;var profile=ProfileFor(s);
            if(v.Policy!=profile.Policy||l is null||!ValidOperation(l.OperationId)||l.LearnedMs<s.AdventurePlayers[id].CreatedUtc.ToUnixTimeMilliseconds()||
                l.LearnedMs<s.AdventurePlayers[id].OrdinaryGrowth!.Receipts[0].AcceptedUnixMs||l.LearnedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||
                l.CharacterGeneration!=m.CharacterGeneration||l.ActualLevel!=2||l.SkillId!=35||l.SkillLevel!=1||
                l.SourceSha256!=SourceSha256||l.ProfileSha256!=ProfileHashFor(s)||l.ByteSeed>0xffffff||v.Casts is null||v.Casts.Count>(v.Supplies is null&&v.FuhuLearning is null&&v.WenshuLearning is null&&v.WeituoLearning is null&&v.DaxumiLearning is null?10:32)||
                v.Supplies is {Count:<1 or >31})
                throw new InvalidDataException("mobile_practice_learning_receipt");
            MobileEquipmentCombatPolicy.RequireSkillDomain(s,v);
            var equipmentRng=v.EquipmentCombatRng is {} initial?MobileEquipmentCombatPolicy.Initial(initial):null;
            ValidateSecondLearning(s,id,m,v,lessonDepth);
            ValidateFuhuLearning(s,id,m,v,lessonDepth);
            ValidateWenshuLearning(s,id,m,v,lessonDepth);
            ValidateWeituoLearning(s,id,m,v,lessonDepth);
            ValidateDaxumiLearning(s,id,m,v,lessonDepth);
            uint probability=l.ProbabilitySeed,bytes=l.ByteSeed;int gas=10;long priorTime=l.LearnedMs,sequence=0,cooldown=0;
            var operations=new HashSet<string>{l.OperationId};
            if(v.SecondLearning is {} second&&!operations.Add(second.OperationId))throw new InvalidDataException("mobile_practice_second_operation");
            if(v.FuhuLearning is {} fuhu&&!operations.Add(fuhu.OperationId))throw new InvalidDataException("mobile_practice_fuhu_operation");
            if(v.WenshuLearning is {} wenshu&&!operations.Add(wenshu.OperationId))throw new InvalidDataException("mobile_practice_wenshu_operation");
            if(v.WeituoLearning is {} weituo&&!operations.Add(weituo.OperationId))throw new InvalidDataException("mobile_practice_weituo_operation");
            if(v.DaxumiLearning is {} daxumi&&!operations.Add(daxumi.OperationId))throw new InvalidDataException("mobile_practice_daxumi_operation");
            uint selection=v.WenshuLearning?.SelectionSeed??0,weituoSelection=v.WeituoLearning?.SelectionSeed??0,daxumiSelection=v.DaxumiLearning?.SelectionSeed??0;
            int supplyIndex=0;
            void ConsumeSupplies(long afterSequence)
            {
                while(v.Supplies is {} supplies&&supplyIndex<supplies.Count)
                {
                    var supply=supplies[supplyIndex];
                    if(supply is null)throw new InvalidDataException("mobile_practice_null_supply");
                    if(supply.AfterCastSequence!=afterSequence)break;
                    RequireSupplyContact(supply.Contact);
                    if(supply.Sequence!=supplyIndex+1||afterSequence<1||afterSequence>=32||afterSequence>v.Casts.Count||
                        v.Casts[checked((int)afterSequence-1)].Status=="pending"||
                        !ValidOperation(supply.OperationId)||!operations.Add(supply.OperationId)||
                        supply.AcceptedMs<priorTime||supply.AcceptedMs<cooldown||
                        supply.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||
                        gas is <0 or >=10||supply.GasBefore!=gas||supply.GasAdded!=10-gas||supply.GasAfter!=10)
                        throw new InvalidDataException("mobile_practice_supply_receipt");
                    gas=supply.GasAfter;priorTime=supply.AcceptedMs;supplyIndex++;
                }
            }
            foreach(var c in v.Casts)
            {
                ConsumeSupplies(sequence);
                if(c is not null)ValidateDaxumiChain(v,c);
                if(c is not null&&MobilePracticeMissileSource.IsMissileRoot(RootSkill(c)))
                {
                    if(c.Sequence!=++sequence||!ValidOperation(c.OperationId)||!operations.Add(c.OperationId)||
                        c.AcceptedMs<priorTime||c.AcceptedMs<cooldown||c.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||c.CooldownUntilMs!=c.AcceptedMs+2000||
                        c.GasBefore!=gas||c.GasCost!=2||c.GasAfter!=gas-2||c.GasAfter<0||c.Impacts is null||
                        !MissileLessonCovers(v,c)||
                        c.Status=="pending"&&sequence!=v.Casts.Count)throw new InvalidDataException("wenshu_root_receipt");
                    RequireTarget(c.Target);
                    int missileRoot=RootSkill(c);
                    var replay=ReplayWenshu(c,probability,bytes,missileRoot==41?daxumiSelection:missileRoot==38?weituoSelection:selection,m.Revision);
                    probability=replay.Probability;bytes=replay.Bytes;
                    if(missileRoot==41)daxumiSelection=replay.Selection;else if(missileRoot==38)weituoSelection=replay.Selection;else selection=replay.Selection;
                    priorTime=replay.LastMs;
                    gas=c.GasAfter;cooldown=c.CooldownUntilMs;continue;
                }
                if(c is null||c.Sequence!=++sequence||!ValidOperation(c.OperationId)||!operations.Add(c.OperationId)||
                    c.MissileLedger is not null||c.AcceptedMs<priorTime||c.AcceptedMs<cooldown||c.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||
                    c.GasBefore!=gas||c.GasCost!=(RootSkill(c)==46?0:ActiveSkillArithmetic.GasCost(1,0,0,gas))||c.GasAfter!=gas-c.GasCost||c.GasAfter<0||
                    c.CooldownUntilMs!=c.AcceptedMs+CooldownMs(RootSkill(c))||c.Impacts is null||c.Impacts.Count>StageCount(c)||c.NextStage!=c.Impacts.Count||
                    c.Status is not("pending" or "resolved" or "cancelled" or "dead")||
                    c.Status=="pending"&&(sequence!=v.Casts.Count||c.NextStage>=StageCount(c))||
                    c.Status=="resolved"&&c.NextStage!=StageCount(c)||c.Status=="cancelled"&&c.NextStage>=StageCount(c))
                    throw new InvalidDataException("mobile_practice_cast_receipt");
                int rootSkill=RootSkill(c);
                if(equipmentRng is not null)MobileEquipmentCombatPolicy.RequireWeapon(s,id,c.EquipmentCombatWeapon!,c.AcceptedMs);
                if(rootSkill==36&&(v.SecondLearning is not {} learned||c.Sequence<=learned.Prefix.Casts.Count||c.AcceptedMs<learned.LearnedMs))
                    throw new InvalidDataException("mobile_practice_second_unlearned");
                ValidateFuhuRoot(v,c,ref bytes);
                if(c.Mana is {} mana&&mana.MetricRevisionAfter>m.Revision)throw new InvalidDataException("mobile_practice_mana_revision");
                RequireTarget(c.Target);int hp=c.Target.Hp;long revision=c.Target.Revision;
                for(int n=0;n<c.Impacts.Count;n++)
                {
                    var impact=c.Impacts[n];if(impact is null)throw new InvalidDataException("mobile_practice_null_impact");RequireTarget(impact.TargetBefore);
                    if(impact.TargetBefore.SessionEpoch!=c.Target.SessionEpoch||impact.TargetBefore.TargetUid!=c.Target.TargetUid||
                        impact.TargetBefore.CreationGeneration!=c.Target.CreationGeneration||impact.TargetBefore.Revision<revision||
                        impact.TargetBefore.Hp!=hp||impact.ResolvedMs<c.AcceptedMs+ImpactDelayMs(c,n)||impact.ResolvedMs<priorTime)
                        throw new InvalidDataException("mobile_practice_impact_identity");
                    LuohanSubTrace? sub=n==0?null:LuohanSubSelection.Resolve(PlayableSkillRegistry.Row(PlayableSkillRegistry.Child(rootSkill),1),profile,bytes);
                    int skill=sub?.SelectedSkill??rootSkill;
                    LuohanImpactTrace trace;
                    if(equipmentRng is not null)
                    {
                        var recovered=MobileEquipmentCombatPolicy.Replay(s,id,skill,hp,probability,impact,equipmentRng);
                        trace=recovered.Trace;equipmentRng=recovered.Next;
                    }
                    else trace=skill==46?FuhuSource.Resolve(Profile,hp,probability):LuohanSource.Resolve(PlayableSkillRegistry.Row(skill,1),Profile,hp,probability);
                    int after=trace.Damage?.HpAfter??hp,damage=trace.Damage?.Damage??0;
                    if(equipmentRng is not null&&impact.EquipmentCombat?.Weapon!=c.EquipmentCombatWeapon||impact.Daxumi is not null||impact.Sub!=sub||impact.StageSkill!=skill||impact.Trace!=trace||impact.HpAfter!=after||impact.Damage!=damage)
                        throw new InvalidDataException("mobile_practice_impact_arithmetic");
                    probability=trace.SeedAfter;if(sub is not null)bytes=sub.SeedAfter;
                    hp=after;revision=impact.TargetBefore.Revision;priorTime=impact.ResolvedMs;
                }
                if((c.Status=="dead")!=(hp==0))throw new InvalidDataException("mobile_practice_dead_receipt");
                gas=c.GasAfter;priorTime=Math.Max(priorTime,c.AcceptedMs);cooldown=c.CooldownUntilMs;
            }
            ConsumeSupplies(sequence);
            if(equipmentRng!=v.EquipmentCombatRng||supplyIndex!=(v.Supplies?.Count??0)||v.Gas!=gas||v.ProbabilitySeed!=probability||v.ByteSeed!=bytes||v.WenshuLearning is not null&&v.SelectionSeed!=selection||v.WeituoLearning is not null&&v.WeituoSelectionSeed!=weituoSelection||v.DaxumiLearning is not null&&v.DaxumiSelectionSeed!=daxumiSelection)
                throw new InvalidDataException("mobile_practice_resource_balance");
    }
}

internal sealed partial class BusinessStore
{
    internal bool MobilePracticeEnabled {get;private set;}
    internal void ConfigureMobilePractice(bool enabled)
    {
        if(enabled&&!MobileGrowthEnabled)throw new InvalidOperationException("mobile_practice_requires_growth");
        MobilePracticeEnabled=enabled;
    }
    private StoredMobileMetric RequireMobilePracticeProposal(OnlineState next,uint id,int generation,long now)
    {
        if(!MobilePracticeEnabled||ReferenceEquals(next,State))throw new InvalidOperationException("mobile_practice_private_proposal_required");
        MobilePracticeSkillPolicy.RequireOwner(next,id,generation);
        if(now<next.AdventurePlayers[id].CreatedUtc.ToUnixTimeMilliseconds()||now>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000)
            throw new InvalidDataException("mobile_practice_clock_domain");
        return next.MobileMetricRecords[id];
    }
    private static void PutMobilePractice(OnlineState next,uint id,StoredMobileMetric metric,StoredMobilePracticeSkill skill)
    {
        var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];
        if(p.Revision>=AdventureInitialPolicy.MaximumRevision||metric.Revision>=AdventureInitialPolicy.MaximumRevision||a.Revision==long.MaxValue)
            throw new InvalidOperationException("mobile_practice_revision_capacity");
        p.Revision++;a.Revision++;
        next.MobileMetricRecords[id]=metric with{Revision=metric.Revision+1,PracticeSkill=skill};
        MobilePracticeSkillPolicy.Validate(next);
    }
    internal MobilePracticeLearnReceipt StageMobilePracticeLearn(OnlineState next,uint id,int generation,string operationId,
        long now,uint probabilitySeed,uint byteSeed)
    {
        var m=RequireMobilePracticeProposal(next,id,generation,now);
        if(!MobilePracticeSkillPolicy.ValidOperation(operationId)||byteSeed>0xffffff)throw new InvalidDataException("mobile_practice_learning_input");
        if(m.PracticeSkill is {} old)
        {
            if(old.Learning.OperationId!=operationId)throw new InvalidOperationException("mobile_practice_already_learned");
            MobilePracticeSkillPolicy.Validate(next);return old.Learning;
        }
        var receipt=new MobilePracticeLearnReceipt(operationId,now,generation,2,35,1,
            MobilePracticeSkillPolicy.SourceSha256,MobilePracticeSkillPolicy.ProfileHashFor(next),probabilitySeed,byteSeed);
        PutMobilePractice(next,id,m,new(){Policy=MobilePracticeSkillPolicy.ProfileFor(next).Policy,Learning=receipt,Gas=10,
            EquipmentCombatRng=next.MobileEquipmentCombatWorld is null?null:MobileEquipmentCombatPolicy.NewRng(),
            ProbabilitySeed=probabilitySeed,ByteSeed=byteSeed,Casts=Array.Empty<MobilePracticeRootReceipt>()});
        return receipt;
    }
    internal MobilePracticeRootReceipt StageMobilePracticeRoot(OnlineState next,uint id,int generation,string operationId,
        long now,MobilePracticeTargetStamp target,int rootSkill=35,long? daxumiSourceSequence=null)
    {
        var m=RequireMobilePracticeProposal(next,id,generation,now);
        if(m.BasicAttack?.Casts.LastOrDefault()?.Status=="pending")throw new InvalidOperationException("mobile_basic_pending");
        var v=m.PracticeSkill??throw new InvalidOperationException("mobile_practice_not_learned");
        MobilePracticeSkillPolicy.Validate(next);MobilePracticeSkillPolicy.RequireTarget(target);
        if(!MobilePracticeSkillPolicy.OwnsRoot(v,rootSkill))throw new InvalidOperationException("mobile_practice_root_unlearned");
        if(next.MobileEquipmentCombatWorld is not null)
        {
            if(rootSkill!=35)throw new InvalidOperationException("mobile_equipment_combat_only_gs35");
            _=MobileEquipmentCombatPolicy.CaptureWeapon(next,id);
        }
        if(!MobilePracticeSkillPolicy.ValidOperation(operationId)||operationId==v.Learning.OperationId||operationId==v.SecondLearning?.OperationId||operationId==v.FuhuLearning?.OperationId||operationId==v.WenshuLearning?.OperationId||operationId==v.WeituoLearning?.OperationId||operationId==v.DaxumiLearning?.OperationId||
            v.Supplies?.Any(r=>r.OperationId==operationId)==true)
            throw new InvalidDataException("mobile_practice_operation");
        if(v.Casts.FirstOrDefault(c=>c.OperationId==operationId) is {} prior)
        {
            if(prior.DaxumiSourceSequence!=daxumiSourceSequence||MobilePracticeSkillPolicy.RootSkill(prior)!=rootSkill||prior.Target.SessionEpoch!=target.SessionEpoch||prior.Target.TargetUid!=target.TargetUid||prior.Target.CreationGeneration!=target.CreationGeneration)
                throw new InvalidOperationException("mobile_practice_replay_conflict");
            return prior;
        }
        var last=v.Casts.LastOrDefault();
        if(last?.Status=="pending")throw new InvalidOperationException("mobile_practice_pending");
        if(v.DaxumiLearning is {} daxumi&&now<daxumi.LearnedMs||v.WeituoLearning is {} weituo&&now<weituo.LearnedMs||v.WenshuLearning is {} wenshu&&now<wenshu.LearnedMs||now<v.Learning.LearnedMs||v.FuhuLearning is {} fuhu&&now<fuhu.LearnedMs||v.SecondLearning is {} second&&now<second.LearnedMs||v.Supplies?.Any(r=>now<r.AcceptedMs)==true||
            last is not null&&(now<last.CooldownUntilMs||last.Impacts.Any(i=>now<i.ResolvedMs)||last.MissileLedger?.Events.Any(e=>now<e.AcceptedMs)==true))
            throw new InvalidOperationException("mobile_practice_cooldown_or_clock");
        if(MobilePlayerDeathPolicy.IsDead(m))throw new InvalidOperationException("mobile_practice_dead");
        int cost=rootSkill==46?0:MobilePracticeMissileSource.IsMissileRoot(rootSkill)?2:ActiveSkillArithmetic.GasCost(1,0,0,v.Gas);
        if(v.Casts.Count>=(v.Supplies is null&&v.FuhuLearning is null&&v.WenshuLearning is null&&v.WeituoLearning is null&&v.DaxumiLearning is null?10:32))throw new InvalidOperationException("mobile_practice_history_capacity");
        if(cost>v.Gas)throw new InvalidOperationException("mobile_practice_gas_insufficient");
        var root=new MobilePracticeRootReceipt(v.Casts.Count+1L,operationId,now,target,v.Gas,v.Gas-cost,cost,
            checked(now+MobilePracticeSkillPolicy.CooldownMs(rootSkill)),0,"pending",Array.Empty<MobilePracticeImpactReceipt>()){RootSkill=rootSkill==35?null:rootSkill,DaxumiSourceSequence=daxumiSourceSequence,MissileLedger=MobilePracticeMissileSource.IsMissileRoot(rootSkill)?new(MobilePracticeMissileSource.LedgerPolicy(rootSkill),Array.Empty<MobileWenshuEvent>()):null};
        if(next.MobileEquipmentCombatWorld is not null)root=root with{EquipmentCombatWeapon=MobileEquipmentCombatPolicy.CaptureWeapon(next,id)};
        MobilePracticeSkillPolicy.ValidateDaxumiChain(v,root);
        if(rootSkill==46)
        {
            if(m.Resources.Mp<8)throw new InvalidOperationException("mobile_practice_mana_insufficient");
            root=root with{Mana=new(m.Resources.Mp,m.Resources.MaxMp,m.Resources.Mp-8,8,m.Revision,m.Revision+1),RootSub=FuhuSource.Select(v.ByteSeed)};
            m=m with{Resources=m.Resources with{Mp=m.Resources.Mp-8}};
        }
        PutMobilePractice(next,id,m,v with{Gas=root.GasAfter,ByteSeed=root.RootSub?.SeedAfter??v.ByteSeed,Casts=v.Casts.Append(root).ToArray()});return root;
    }
    internal MobilePracticeImpactReceipt StageMobilePracticeImpact(OnlineState next,uint id,int generation,long sequence,
        long now,MobilePracticeTargetStamp target)
    {
        var m=RequireMobilePracticeProposal(next,id,generation,now);
        var v=m.PracticeSkill??throw new InvalidOperationException("mobile_practice_not_learned");
        MobilePracticeSkillPolicy.Validate(next);MobilePracticeSkillPolicy.RequireTarget(target);
        var root=v.Casts.LastOrDefault()??throw new InvalidOperationException("mobile_practice_no_cast");
        if(MobilePracticeMissileSource.IsMissileRoot(MobilePracticeSkillPolicy.RootSkill(root)))throw new InvalidOperationException("wenshu_requires_collision_proof");
        int before=root.Impacts.LastOrDefault()?.HpAfter??root.Target.Hp;
        long revision=root.Impacts.LastOrDefault()?.TargetBefore.Revision??root.Target.Revision;
        if(root.Sequence!=sequence||root.Status!="pending"||root.NextStage>=MobilePracticeSkillPolicy.StageCount(root)||
            target.SessionEpoch!=root.Target.SessionEpoch||target.TargetUid!=root.Target.TargetUid||
            target.CreationGeneration!=root.Target.CreationGeneration||target.Revision<revision||target.Hp!=before)
            throw new InvalidOperationException("mobile_practice_target_or_phase_changed");
        int rootSkill=MobilePracticeSkillPolicy.RootSkill(root);
        long due=checked(root.AcceptedMs+MobilePracticeSkillPolicy.ImpactDelayMs(root,root.NextStage));
        if(now<due||root.Impacts.Any(i=>now<i.ResolvedMs)||root.MissileLedger?.Events.Any(e=>now<e.AcceptedMs)==true)throw new InvalidOperationException("mobile_practice_not_due");
        LuohanSubTrace? sub=root.NextStage==0?null:LuohanSubSelection.Resolve(PlayableSkillRegistry.Row(PlayableSkillRegistry.Child(rootSkill),1),MobilePracticeSkillPolicy.ProfileFor(next),v.ByteSeed);
        int skill=sub?.SelectedSkill??rootSkill;
        LuohanImpactTrace trace;MobileEquipmentCombatImpact? equipment=null;
        if(v.EquipmentCombatRng is {} rng)
        {
            if(MobileEquipmentCombatPolicy.CaptureWeapon(next,id)!=root.EquipmentCombatWeapon)
                throw new InvalidOperationException("mobile_equipment_combat_cast_weapon_changed");
            var recovered=MobileEquipmentCombatPolicy.Resolve(next,id,skill,before,v.ProbabilitySeed,now,rng,
                MobileEquipmentCombatPolicy.CaptureWeapon(next,id),next.Gameplay.Actors[id].Level,next.AdventurePlayers[id].Route);
            trace=recovered.Trace;equipment=recovered.Receipt;v=v with{EquipmentCombatRng=equipment.After};
        }
        else trace=skill==46?FuhuSource.Resolve(MobilePracticeSkillPolicy.Profile,before,v.ProbabilitySeed):LuohanSource.Resolve(PlayableSkillRegistry.Row(skill,1),MobilePracticeSkillPolicy.Profile,before,v.ProbabilitySeed);
        var result=new MobilePracticeImpactReceipt(skill,now,target,trace.Damage?.HpAfter??before,trace.Damage?.Damage??0,trace,sub){EquipmentCombat=equipment};
        int stage=root.NextStage+1;
        var updated=root with{NextStage=stage,Status=result.HpAfter==0?"dead":stage==MobilePracticeSkillPolicy.StageCount(root)?"resolved":"pending",Impacts=root.Impacts.Append(result).ToArray()};
        PutMobilePractice(next,id,m,v with{ProbabilitySeed=trace.SeedAfter,ByteSeed=sub?.SeedAfter??v.ByteSeed,
            Casts=v.Casts.Take(v.Casts.Count-1).Append(updated).ToArray()});return result;
    }
    internal bool StageMobilePracticeCancel(OnlineState next,uint id,int generation,long now)
    {
        var m=RequireMobilePracticeProposal(next,id,generation,now);
        var v=m.PracticeSkill;if(v is null)return false;
        MobilePracticeSkillPolicy.Validate(next);
        var root=v.Casts.LastOrDefault();if(root?.Status!="pending")return false;
        if(now<root.AcceptedMs||root.Impacts.Any(i=>now<i.ResolvedMs)||root.MissileLedger?.Events.Any(e=>now<e.AcceptedMs)==true)throw new InvalidOperationException("mobile_practice_cancel_clock");
        PutMobilePractice(next,id,m,v with{Casts=v.Casts.Take(v.Casts.Count-1).Append(MobilePracticeSkillPolicy.CancelMissileRoot(root,now,m.Revision,"scope_or_movement")).ToArray()});
        return true;
    }
}
