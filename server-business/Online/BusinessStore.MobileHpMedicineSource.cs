using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessHost;

internal sealed record MobileHpMedicineDefinition(int Genre,int Detail,int Particular,string Name,int Weight,int Price,
    int MaximumStack,int SourceGrade,int SourceCooldown,int SourceEffect,int LifePercent,string SourceSha256);
internal static class MobileHpMedicineSource
{
    internal const string Sha256=MobileMedicineSource.Sha256;
    // 713F58: the <=10000 source branch multiplies then truncates signed /100.
    // Its >10000 branch divides first; this finite actual profile stays MaxHP100.
    // 713D2C checks attr9B==6 and reverses into damage. The runtime capability
    // explicitly refuses that branch; medicine must never revive a dead Player.
    // The legacy Max100 entry now consumes the same pinned source definition;
    // its original finite resource domain and rejection behavior are unchanged.
    private static readonly Lazy<ImmediateMedicineDefinition> Current=new(()=>MobileImmediateMedicineCatalog.Load(
        Path.Combine(AppContext.BaseDirectory,"MobileMedicine","Resources","usable.txt")).Require(1,0,42,ImmediateMedicineEffect.LifePercent));
    internal static int RestoreLife(int before,int maximum)
    {
        if(maximum!=100||before<1||before>=maximum)throw new InvalidOperationException("mobile_hp_medicine_health_domain_or_full");
        return Current.Value.Restore(before,maximum);
    }
    // One verified definition feeds enablement, inventory construction and validation.
    // Callers still own the closed v1 grant quantity, wire identity and resource domain.
    internal static MobileHpMedicineDefinition Definition=>Project(Current.Value);
    private static MobileHpMedicineDefinition Project(ImmediateMedicineDefinition d)=>new(
        d.Genre,d.Detail,d.Particular,d.Name,d.Weight,d.Price,d.MaximumStack,d.SourceGrade,d.SourceCooldown,d.SourceEffect,d.Percent,d.SourceSha256);
    internal static MobileHpMedicineDefinition Load(string path)=>Project(
        MobileImmediateMedicineCatalog.Load(path).Require(1,0,42,ImmediateMedicineEffect.LifePercent));
}
