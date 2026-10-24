using System.Text;
using System.Security.Cryptography;
using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTest;

internal static class CombatTestSourcePrimaryPolicy
{
    internal const string Action="enable-source-primary-v1";
    internal const string Id="NEW-combat-test-level60-balanced-source-primary-v1";
    internal const string ExecutionKind="new-level60-source-type1-primary";
    // Every substitution is named. This is not complete native skill/state/cost/lifecycle parity.
    internal const string Definition="NEW-role60-route0-skill1;allocate-source333-equally-five-remainder-strength-dex-energy-vital-observe;base10NEW;"+
        "source-faction-bounce60-route0;NEW-zero-injury-cap-flat-percent-no-pet-no-state-owner;"+
        "NEW-template-weapon-range-no-native-quality-durability;source-zero-attack-projection-and-independent-sampling;"+
        "NEW-accuracy-projected-dex-dodge0-bonus0-reduction0-hitAB10-cap5..95;"+
        "NEW-fixed-defense-template-inner-percent0-penetration0;source-six-registry-XZ-and-41-amplifier-draw;"+
        "NEW-MP1-stamina1-cooldown1000-immediate-primary-only-no-native-state-missile-gas;"+
        "NEW-accepted-identity-sha256-separate-probability-and-external-seeds-v1";
    internal static readonly string Hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Id+";"+Definition+";registry="+Type1PrimaryExecutionRegistry.Sha256+";skills="+CombatTestCatalog.Sha256+";faction="+GsFoundation.PlayerBaseAttributes.OriginalFactionBounce.TableSha256))).ToLowerInvariant();
    internal static bool Supports(int skill,int level)=>level==1&&Type1PrimaryExecutionPlan.Find(skill) is not null;
    internal static CombatTestSourcePrimaryProfile Create(OnlineState state,uint id,string operation)
    {
        var a=state.Gameplay.Actors[id];var p=state.AdventurePlayers[id];var t=state.CombatTestWorld!.Players[id];
        if(a.Level!=60||p.Route!=0||p.Position.Map!=100||a.Potential!=333||t.Growth is null||t.Learned.Count!=CombatTestCatalog.Definitions.Count||t.SourcePrimary is not null)
            throw new InvalidOperationException("combat_test_source_primary_activation_domain");
        long before=a.Potential.Value;int[] allocations=Allocate(before);long spent=allocations.Sum(x=>(long)x);
        return new(Id,Hash,operation,t.Receipts.Count,t.Generation,before,spent,before-spent,allocations,allocations.Select(x=>checked(x+10)).ToArray(),
            new int[ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.Length],CombatTestCatalog.UpLevelSha256,CombatTestService.LearnedDigest(t));
    }
    private static int[] Allocate(long available)=>Enumerable.Range(0,5).Select(i=>checked((int)(available/5+(i<available%5?1:0)))).ToArray();
    internal static void Validate(StoredCombatTestPlayer t)
    {
        var p=t.SourcePrimary;var activations=t.Receipts.Where(r=>r.Action==Action).ToArray();
        if(p is null){if(activations.Length!=0)throw new InvalidDataException("combat_test_source_profile_missing");return;}
        if(p.PolicyId!=Id||p.DefinitionSha256!=Hash||p.CharacterGeneration!=t.Generation||p.PotentialBefore!=333||p.PotentialSpent!=333||p.PotentialAfter!=0||
            p.Allocations is null||!p.Allocations.SequenceEqual(Allocate(p.PotentialBefore))||p.Allocations.Sum(x=>(long)x)!=p.PotentialSpent||p.PotentialBefore-p.PotentialSpent!=p.PotentialAfter||p.NewBaseStats is null||!p.NewBaseStats.SequenceEqual(p.Allocations.Select(x=>checked(x+10)))||
            p.NewZeroAttackOwnerValues is null||p.NewZeroAttackOwnerValues.Length!=ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.Length||p.NewZeroAttackOwnerValues.Any(x=>x!=0)||
            p.GrowthSourceSha256!=CombatTestCatalog.UpLevelSha256||p.LearnedSha256!=CombatTestService.LearnedDigest(t)||t.Growth is null||
            p.ReceiptCursor<0||p.ReceiptCursor>=t.Receipts.Count||activations.Length!=1||t.Receipts[p.ReceiptCursor]!=activations[0]||activations[0].OperationId!=p.OperationId||
            !t.Receipts.Take(p.ReceiptCursor).Any(x=>x.Action=="level-60")||!t.Receipts.Take(p.ReceiptCursor).Any(x=>x.Action=="learn-all-skills"))
            throw new InvalidDataException("combat_test_source_profile_identity");
    }
    internal static ExplicitZeroAttackDomain Domain(CombatTestSourcePrimaryProfile profile)
        =>ExplicitZeroAttackDomain.Require(ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().Select((o,i)=>(o,v:profile.NewZeroAttackOwnerValues[i])).ToDictionary(x=>x.o,x=>x.v),true);
}
