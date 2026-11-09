namespace Jianxia2.Client.Business;

// NEW explicit near-target acquisition, not original skill/AI recovery or damage authority.
internal readonly record struct NewNearestAttackCandidate(uint Entity,long Generation,long Revision,int Hp,double X,double Z);
internal static class NewConfiguredNearestAttack
{
    // Mirrors NewCombatPolicy.Range and the existing click-attack contact check; server revalidates.
    internal const double Range=1.5;
    internal static bool Dispatch(bool admitted,double x,double z,IEnumerable<NewNearestAttackCandidate> candidates,Action<uint> attack)
    {
        if(!admitted||!double.IsFinite(x)||!double.IsFinite(z))return false;
        uint selected=0;double best=Range*Range;
        foreach(var candidate in candidates)
        {
            if(candidate.Entity==0||candidate.Generation<1||candidate.Revision<1||candidate.Hp<=0||!double.IsFinite(candidate.X)||!double.IsFinite(candidate.Z))continue;
            double dx=x-candidate.X,dz=z-candidate.Z,distance=dx*dx+dz*dz;
            if(distance<=best&&(selected==0||distance<best||candidate.Entity<selected)){best=distance;selected=candidate.Entity;}
        }
        if(selected==0)return false;
        attack(selected);return true;
    }
}
