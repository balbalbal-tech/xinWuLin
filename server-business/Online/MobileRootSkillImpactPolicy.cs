using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.BusinessHost;

// Existing NEW bounded host range, not an original GS skill-range formula.
// Ordinary attacks retain their source-cell missile collision geometry.
internal static class MobileRootSkillImpactPolicy
{
    internal static bool CanDispatch(bool ordinary,Vector3f caster,Vector3f target)
    {
        if(ordinary)return true;
        double x=caster.X-target.X,z=caster.Z-target.Z;
        return double.IsFinite(x)&&double.IsFinite(z)&&Math.Abs(caster.Y-target.Y)<1&&x*x+z*z<=1.2*1.2;
    }
}
