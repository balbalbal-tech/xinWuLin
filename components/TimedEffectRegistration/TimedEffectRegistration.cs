namespace Jianxia2.SourceComponents;
public enum TimedRegistrationOutcome { ReleasedByComparison, ForwardedToRegistration }
// Single reached60b4ae invocation. Full60b7d0 is an explicit dependency, not assumed success.
public sealed class TimedEffectRegistration
{
    public bool Started {get;private set;}
    public bool Completed {get;private set;}
    public TimedRegistrationOutcome Run(HeldEffectActivation owner,ActivationRecord candidate,BuffLevelRules rules,
        int argument18,int argument20,Func<int,int> family6166da,Action<int> remove60b5cc,
        Action<ActivationRecord> releaseVirtual8,Action<ActivationRecord,int,int> registerA98At60b7d0)
    {
        if(Started)throw new InvalidOperationException("NEW no replay of a partially executed registration.");
        ArgumentNullException.ThrowIfNull(owner);ArgumentNullException.ThrowIfNull(candidate);ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(family6166da);ArgumentNullException.ThrowIfNull(remove60b5cc);
        ArgumentNullException.ThrowIfNull(releaseVirtual8);ArgumentNullException.ThrowIfNull(registerA98At60b7d0);
        Started=true;
        int family=family6166da(candidate.Skill18);
        int key=family==0?candidate.Skill18:family;
        if(rules.Contains(key)&&owner.HasStrongerReached60b252(candidate,family6166da))
        {
            releaseVirtual8(candidate);
            Completed=true;return TimedRegistrationOutcome.ReleasedByComparison;
        }
        if(candidate.FlagDC!=0)owner.EnforceReachedDcCapacity60b3c6(family,family6166da,remove60b5cc);
        registerA98At60b7d0(candidate,argument18,argument20);
        Completed=true;return TimedRegistrationOutcome.ForwardedToRegistration;
    }
}
