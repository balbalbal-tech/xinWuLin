using Jianxia2.Shared;
namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class ConfiguredSkillManaDebit
{
    public static string DomainSourceDigest=>MobileSkillRuntimeConfiguration.Current.Identity;
    // Instances are closed over the immutable, validated local startup snapshot.
    // No client cost argument or deserialized capability can create an instance.
    private static readonly DomainDebitEntry[] DomainEntries=MobileSkillRuntimeConfiguration.Current.Rows.Where(row=>row.Cost.ConsumerKind=="mp").Select(row=>new DomainDebitEntry(MobileSkillCostDomains.NewDomain,DomainSourceDigest,new(row.SourceSkillId,row.DisplaySkillId,row.Level,row.ManaCost,true))).ToArray();
}
