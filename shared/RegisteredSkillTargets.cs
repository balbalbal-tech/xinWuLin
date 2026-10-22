using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Server-issued roster reference, not a registration or executable capability.
// UID+population digest resolves the immutable GS template/map/position descriptor.
public sealed record RegisteredTargetRef(uint Uid,string WorldEpoch,ulong WorldInstance,long CreationGeneration,
    string PopulationDigest,string HealthDomainId);
public static class RegisteredSkillTargets
{
    public const string Mode="gs-business-lua55-online-registered-root-targets-v1";
    public const string PolicyId="NEW-registered-root-primary3-107-110-source144-v1";
    public static readonly MobileBladeTargetHealthPolicy Health=new("NEW-registered-canonical24-source144-v1",1,144,1,144);
    public static string Sha256{get;}=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(PolicyId+"|"+MobileConfiguredSpawnCatalog.Digest+"|world-epoch-instance-generation|source144-native540|cold-new-life-pending-cancel|no-area-no-arbitrary-target|GS3-107-110"))).ToLowerInvariant();
    public static bool Allows(MobileBladeActionDefinition? d)=>d is not null&&
        (MobileBladeBladeBasicAttackContract.IsDefinitionShapeValid(d)||
         (d.SourceSkillId is 107 or 110)&&MobileBladeRootCombatContract.IsDefinitionShapeValid(d));
    public static bool AllowsDisplay(int id)=>id is 11017 or 11793 or 11798;
    public static bool Valid(RegisteredTargetRef? r)=>r is not null&&MobileConfiguredSpawnCatalog.IsMonster(r.Uid)&&
        r.PopulationDigest==MobileConfiguredSpawnCatalog.Digest&&MobileBladeObserverContract.IsEpoch(r.WorldEpoch)&&
        r.WorldInstance>0&&r.CreationGeneration>0&&r.HealthDomainId is{Length:64}&&r.HealthDomainId.All(char.IsAsciiHexDigit);
    public static bool Witness(MobileBladeRootImpactWitness? w)=>w is not null&&Valid(w.RegisteredTarget)&&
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
