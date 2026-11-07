using System.Buffers.Binary;
using System.Text;
using System.Security.Cryptography;
using XinWuLin.SourceAlignedDamage;

namespace XinWuLin.All31Combat;

// NEW ordinary-world adapter. Neither a source label nor this public pure function
// is authority: Store capture and adjacent-root replay must verify every binding.
public static class NewOrdinarySourceDamagePolicy
{
    public const string Id="NEW-ordinary-owned-instance-source-formula-v3";
    public const string Rules="NEW-base-attack25-equal-endpoints;NEW-hit100-dodge1-coefficients10-10-cap5-95;"+
        "NEW-defense0-percent0-penetration0-series0-critical0-destiny0-callers0-no-special-state;"+
        "actual-owned-target-hp;NEW-sha256-predecessor-root-target-life-probability-seed;"+
        "recovered-Type0-hit-override-factor-defense-series-critical-destiny-clipping;"+
        "equipped-NEW-base25-plus-recovered-instance-contribution-separate-domain;NEW-external-draw-root-instance-SHA256-nonnegative31;not-original-full-actor-or-dual-sampler;no-native-RNG-claim";
    public static string Sha256=>NewCombatPolicy.Hash(new{Id,Rules,Formula=PhysicalDamageResolver.PolicyId,Instance=NewOwnedTrainingWeaponPolicy.Sha256});
    public static DamageResolution Resolve(string predecessorHash,TargetState target,OwnedTrainingWeapon? weapon=null)
    {
        if(predecessorHash is not{Length:64}||!predecessorHash.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||
            target.Generation<1||target.Revision<1||target.Hp is <1 or >100)
            throw new InvalidDataException("source_damage_predecessor_target");
        string identity=FormattableString.Invariant($"{Id}|{predecessorHash}|{target.Identity.EntityId}|{target.Generation}|{target.Revision}");
        uint seed=BinaryPrimitives.ReadUInt32LittleEndian(SHA256.HashData(Encoding.UTF8.GetBytes(identity)));
        KnownNumber N(int value,string name)=>new(value,InputOrigin.NewTemporary,Id+":"+name);
        var pair=weapon is null?new InstanceSource.AttackPair(25,25):NewOwnedTrainingWeaponPolicy.Attack(weapon);
        string evidence=weapon is null?Id:Id+":"+NewCombatPolicy.Hash(weapon);
        var input=new DamageInput(weapon is null?PhysicalDamageDomain.KnownUnarmedNoSpecialStatesV1:PhysicalDamageDomain.NewOwnedWeaponProjectedActorV1,
            new(new(pair.Minimum,InputOrigin.NewTemporary,evidence+":projected-min"),new(pair.Maximum,InputOrigin.NewTemporary,evidence+":projected-max")),
            new(N(100,"hit"),N(1,"dodge"),N(0,"bonus"),N(0,"reduction"),N(10,"coefficient-a"),N(10,"coefficient-b"),N(5,"minimum-rate"),N(95,"maximum-rate")),
            new(N(0,"fixed-defense"),N(0,"percent-defense"),N(0,"penetration")),
            new(N(0,"attacker-series"),N(0,"target-series")),
            new(N(0,"critical-a"),N(0,"critical-b"),N(0,"critical-reduction"),N(0,"critical-damage-a"),N(0,"critical-damage-b"),N(0,"critical-damage-reduction")),
            new(N(0,"destiny-attacker"),N(0,"destiny-target")),
            new(N(0,"group-percent"),N(0,"caller-percent"),N(0,"caller-flat")),
            new(target.Hp,InputOrigin.ServerSnapshot,"owned-predecessor-target-hp"));
        var result=PhysicalDamageResolver.Resolve(input,new(seed,weapon is null?null:(int)(BinaryPrimitives.ReadUInt32LittleEndian(SHA256.HashData(Encoding.UTF8.GetBytes(identity+"|external|"+NewCombatPolicy.Hash(weapon))))&0x7fffffff)));
        if(!result.Accepted)throw new InvalidDataException("source_damage_formula_rejected:"+result.Code);
        return result;
    }
}
public sealed record OrdinarySourceDamageWitness(string PolicyId,string PolicySha256,TargetState TargetBefore,DamageResolution Resolution){public OwnedTrainingWeapon? Weapon {get;init;}}
