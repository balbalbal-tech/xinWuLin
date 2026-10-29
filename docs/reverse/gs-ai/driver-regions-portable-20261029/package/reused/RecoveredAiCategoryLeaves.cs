// Pure projections of pinned Phase8 instructions, NOT a runtime AI implementation.
namespace GsAiStaticRecovery;
public static class RecoveredAiCategoryLeaves
{
    // 5add51..5ae045. -2 means this block leaves current/baseline untouched;
    // -1 means it installs a null pointer, NOT registry slot0.
    public static int TemplateRegistry(int actor1840,int actorKind,short tableAi)
    {
        if(actor1840>=0)return -2;
        if(actorKind<0 || actorKind>4)return actorKind==6?0:-1;
        return tableAi switch {1=>1,2=>5,3=>6,4=>4,5=>3,6=>7,7=>10,8=>22,_=>-1};
    }
    // The original tests a member-pointer image, not an enum/class-name string.
    // Applies to the confirmed constructor images; mutation of member pairs is unknown.
    public static bool FirstTargetPolicyExemption(ulong token,long adjustor)
        => token==0x41 && adjustor==0;
    // e0aa72 / e0ab36: this draw is libc rand, distinct from f628c6's LCG.
    public static bool WanderGate(int suppliedLibcDraw)=> (suppliedLibcDraw&15)==0;
    public static bool AnchorWanderGate(int suppliedLibcDraw,int width)
        => WanderGate(suppliedLibcDraw)&&width>0;
    // 6412b4. Supplied draws are outputs of two unsigned-bound LCG calls.
    // width0 takes no draws. No clamping, path validation, or RNG-state access here.
    public static (int X,int Y) WanderPoint(int x,int y,int width,uint drawX,uint drawY)
        => width==0?(x,y):(unchecked(x-(width>>1)+(int)drawX),unchecked(y-(width>>1)+(int)drawY));
    // e0a338..e0a397: distance is actor-to-target, NOT actor-to-anchor.
    public static bool AreaRequestsAnchor(int suppliedNativeDistance,int vision)
        => suppliedNativeDistance>vision;
    // Local 5afb1a slice only: exact equality, not >= or elapsed wall-clock time.
    public static bool DisengageCounterMatures(int oldCounter,int config126F84)
        => unchecked(oldCounter+1)==unchecked(config126F84*2);
    // 5b0a60..5b0af6, no assertion about reaching this branch or actual HP delta.
    public static int DisengageRecoveryIncrement(int maxValue,int config126F80)
        => maxValue>200000?unchecked((maxValue/10000)*config126F80):unchecked(maxValue*config126F80)/10000;
}
