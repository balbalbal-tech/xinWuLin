using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost;

// Parses the exact GS data before any real-current-role issuance. The runtime
// cooldown and immediate-effect arithmetic are supplied by the source policy,
// never inferred from the old CombatTest fixture's timing.
internal sealed record MobileMedicineDefinition(int Genre,int Detail,int Particular,string Name,
    int Weight,int Price,int MaximumStack,int SourceGrade,int SourceCooldown,int SourceEffect,
    int ManaPercent,string SourceSha256);
internal static class MobileMedicineSource
{
    internal const string Sha256="3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7";
    internal const string GitBlob="55597aab9f4d748a925bdc056cccb6c22c6d3dcb";
    // Original 714216 AddNeiLiPercent: signed32 multiplication/division, then
    // clamp the increment to the missing MP. The current profile is exactly100.
    // The legacy Max100 entry now consumes the same pinned source definition;
    // its original finite resource domain and rejection behavior are unchanged.
    private static readonly Lazy<ImmediateMedicineDefinition> Current=new(()=>MobileImmediateMedicineCatalog.Load(
        Path.Combine(AppContext.BaseDirectory,"MobileMedicine","Resources","usable.txt")).Require(1,0,45,ImmediateMedicineEffect.ManaPercent));
    internal static int RestoreMana(int before,int maximum)
    {
        if(maximum!=100||before<0||before>=maximum)
            throw new InvalidOperationException("mobile_medicine_mana_domain_or_full");
        return Current.Value.Restore(before,maximum);
    }
    // One verified definition feeds enablement, inventory construction and validation.
    // Callers still own the closed v1 grant quantity, wire identity and resource domain.
    internal static MobileMedicineDefinition Definition=>Project(Current.Value);
    private static MobileMedicineDefinition Project(ImmediateMedicineDefinition d)=>new(
        d.Genre,d.Detail,d.Particular,d.Name,d.Weight,d.Price,d.MaximumStack,d.SourceGrade,d.SourceCooldown,d.SourceEffect,d.Percent,d.SourceSha256);
    internal static MobileMedicineDefinition Load(string path)=>Project(
        MobileImmediateMedicineCatalog.Load(path).Require(1,0,45,ImmediateMedicineEffect.ManaPercent));
}
