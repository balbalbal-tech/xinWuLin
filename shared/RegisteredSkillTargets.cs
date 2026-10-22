using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Server-issued roster reference, not a registration or executable capability.
// UID+population digest resolves the immutable GS template/map/position descriptor.
public sealed record RegisteredTargetRef(uint Uid,string WorldEpoch,ulong WorldInstance,long CreationGeneration,
    string PopulationDigest,string HealthDomainId);
public static class RegisteredSkillTargets
{
    public const string Mode="gs-business-lua55-online-registered-root-targets-v2";
    public const string PolicyId="NEW-registered-root-primary3-24-27-107-110-source144-v2";
    // Routing metadata only. Membership is considered AFTER the complete current
    // runtime-cost Endurance definition is validated below. No registration API,
    // source-ID-only approval or reinterpretation of producer definition pins.
    private sealed record Primary(int Source,int Display,string Mechanism);
    private static readonly IReadOnlyList<Primary> Primaries=Array.AsReadOnly(new[]
    {
        new Primary(24,11036,"finite-physical-source24-primary"),
        new Primary(27,11037,"finite-physical-source27-primary"),
        new Primary(107,11793,"native-bawang-primary"),
        new Primary(110,11798,"native-liuhe-primary")
    });
    public static readonly MobileBladeTargetHealthPolicy Health=new("NEW-registered-canonical24-source144-v1",1,144,1,144);
    public static string Sha256{get;}=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(PolicyId+"|"+MobileConfiguredSpawnCatalog.Digest+
        "|world-epoch-instance-generation|source144-native540|cold-new-life-pending-cancel|no-area-no-arbitrary-target|"+
        "GS3-native-blade-basic|exact-current-runtime-cost-Endurance-definition-before-membership|ordinal1-no-followup-no-Qi|"+
        string.Join("|",Primaries.Select(p=>$"{p.Source}:{p.Display}:{p.Mechanism}"))))).ToLowerInvariant();
    public static bool Allows(MobileBladeActionDefinition? d)
    {
        if(d is null||d.Level!=1||d.Followup is not null||d.AggregatedQiCost is not null)return false;
        // GS3 retains its separate innate source-missile definition and the
        // existing exact Host/current-state producer checks. It is not an MP row.
        if(MobileBladeBladeBasicAttackContract.IsDefinitionShapeValid(d))return true;
        if(!MobileSkillCostDomains.MatchesWorldDefinition(d,MobileBladeRootEnduranceContract.RuntimeMode)||
            MobileBladeRootCombatContract.ExpectedImpactCount(d)!=1)return false;
        return Primaries.Any(p=>p.Source==d.SourceSkillId&&p.Display==d.DisplaySkillId);
    }
    // Bounded syntax only. MobileWorldProtocol owns an independent narrow list;
    // the compiled parity test checks both, without a circular assembly link.
    public static bool AllowsDisplay(int id)=>id is 11017 or 11036 or 11037 or 11793 or 11798;
    public static bool Valid(RegisteredTargetRef? r)=>r is not null&&MobileConfiguredSpawnCatalog.IsMonster(r.Uid)&&
        r.PopulationDigest==MobileConfiguredSpawnCatalog.Digest&&MobileBladeObserverContract.IsEpoch(r.WorldEpoch)&&
        r.WorldInstance>0&&r.CreationGeneration>0&&r.HealthDomainId is{Length:64}&&r.HealthDomainId.All(char.IsAsciiHexDigit);
    public static bool Witness(MobileBladeRootImpactWitness? w,MobileBladeActionDefinition? definition)=>
        Allows(definition)&&w is not null&&w.DefinitionId==definition!.DefinitionId&&Valid(w.RegisteredTarget)&&
        w.TargetUid==w.RegisteredTarget!.Uid&&w.TargetCreationGeneration==w.RegisteredTarget.CreationGeneration&&
        w.TargetHealth==Health&&w.MaximumHp==Health.MaxHp&&w.Ordinal==1&&w.FollowupSkipReason is null&&
        w.CastSerial>0&&w.CastInstance>0&&w.HpBefore is>0 and<=144&&w.HpAfter>=0&&w.HpAfter<=w.HpBefore&&
        w.Damage==w.HpBefore-w.HpAfter&&w.AttackResult is 1 or 2&&(w.AttackResult!=1||w.Damage==0);
    public static bool Roster(MobileTumoDemoState s)=>s.RegisteredTargets is{} rows&&rows.Length<=MobileConfiguredSpawnCatalog.Population&&
        rows.All(Valid)&&rows.Select(x=>x.Uid).Distinct().Count()==rows.Length&&rows.Select(x=>x.WorldEpoch).Distinct().Count()<=1&&
        s.TargetUid==0&&!s.TargetKnown&&s.TargetCreationGeneration==0&&s.Targets is not null&&s.Targets.Length==rows.Length&&
        s.Targets.Zip(rows).All(x=>x.First.Uid==x.Second.Uid&&x.First.CreationGeneration==x.Second.CreationGeneration)&&
        (s.MapId==8||rows.Length==0)&&s.TargetHealth==Health;
}

// Pure CLI parsing is a separate type so opting out does not initialize the
// registered population/source catalog merely to read command-line arguments.
public static class RegisteredSkillTargetsLaunch
{
    public const string Option="--mobile-registered-skill-targets";
    public static bool ParseArguments(IReadOnlyList<string> args)
    {
        bool enabled=false,seen=false;
        for(int i=0;i<args.Count;i++)
        {
            string argument=args[i];
            if(!argument.StartsWith(Option,StringComparison.Ordinal))continue;
            if(argument!=Option)throw new InvalidDataException("registered_targets_option_unsupported");
            if(seen)throw new InvalidDataException("registered_targets_duplicate_option");
            seen=true;
            if(i+1>=args.Count||args[i+1].StartsWith("--",StringComparison.Ordinal))throw new InvalidDataException("registered_targets_boolean_missing");
            enabled=args[++i] switch {"true"=>true,"false"=>false,_=>throw new InvalidDataException("registered_targets_boolean")};
        }
        return enabled;
    }
}
