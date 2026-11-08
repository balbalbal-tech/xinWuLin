namespace Jianxia2.SourceComponents;

// Reached KSpecialAttribute::AddDamageAgainstGhost, original71ee7c.
// Finite source attribute owner, not an installed live-NPC effect.
public sealed class DamageAgainstGhost(int observedAttribute94)
{
    public int Attribute94 {get;private set;}=observedAttribute94;
    public void ApplyReachedEffect(int value,int mode)
    {
        int delta=mode==0?value:unchecked(-value);
        int old=Attribute94;
        int result=unchecked(old+delta);
        // Exact selected60abe0 additive path, including wrapping negation of INT_MIN.
        if(old>0&&delta>0&&result<=0)result=int.MaxValue;
        else if(old<0&&delta<0&&result>=0)result=int.MinValue;
        Attribute94=result;
        // Attribute94 skips all special post-write branches of60abe0.
    }
}
