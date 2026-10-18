using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// NEW opt-in population extension. The original configured spawn identities and
// positions come from the existing Field29 catalog; this grants no arbitrary NPC.
public static class MobileBladeRootFieldContract
{
    public const string RuntimeMode="new-mobile-blade-root-field-25-8-v1";
    public const string PolicyId="new-blade-root-field29-v1";
    public const int ActionCatalogVersion=MobileBladeRootCombatContract.ActionCatalogVersion;
    public const int MaximumTargets=29;
    public static readonly IReadOnlyList<MobileOrdinaryDefinition> TargetCatalog=Array.AsReadOnly(
        MobileOrdinaryDefinitions.ForMap(8,true,true,true,true,true).Where(d=>d.MapId==8&&d.PrototypeId==1183&&d.ModelId==4058).OrderBy(d=>d.SpawnId).ToArray());
    public static readonly string DirectoryDigest=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
        string.Join("|",TargetCatalog.Select(d=>FormattableString.Invariant($"{d.MapId}:{d.SpawnId}:{d.PrototypeId}:{d.ModelId}:{d.Name}:{BitConverter.SingleToInt32Bits(d.X)}:{BitConverter.SingleToInt32Bits(d.Y)}:{BitConverter.SingleToInt32Bits(d.Z)}:{BitConverter.SingleToInt32Bits(d.HeadingDegrees)}:{d.LeftWeapon}:{d.RightWeapon}"))))));
    public static bool IsTarget(uint uid)=>TargetCatalog.Count==MaximumTargets&&TargetCatalog.Any(d=>d.SpawnId==uid);
    public static bool IsCatalogShapeValid(IReadOnlyList<MobileBladeActionDefinition>? values)=>MobileBladeRootCombatContract.IsCatalogShapeValid(values);
    public static bool IsTargetsShapeValid(IReadOnlyList<MobileBladeRootFieldTarget>? values)=>values is not null&&values.Count<=MaximumTargets&&
        values.All(t=>t is not null&&IsTarget(t.Uid)&&t.CreationGeneration>0)&&
        values.Select(t=>t.Uid).SequenceEqual(values.Select(t=>t.Uid).Distinct().OrderBy(uid=>uid));
    public static bool IsWitnessShapeValid(MobileBladeRootImpactWitness? value)=>
        value is not null&&IsTarget(value.TargetUid)&&MobileBladeRootCombatContract.HasWitnessValues(value);
}
public sealed record MobileBladeRootFieldTarget(uint Uid,long CreationGeneration);
