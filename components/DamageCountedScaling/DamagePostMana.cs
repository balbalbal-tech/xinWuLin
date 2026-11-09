namespace Jianxia2.SourceComponents;
public sealed partial class DamageCountedScaling
{
    public bool PostManaStarted {get;private set;}
    public bool ReachedSeriesMatrix {get;private set;}
    public void ContinueTo5cb2f0(object? observedOwner340, ICountedDamageTarget target)
    {
        bool bypass=EquipmentCompleted && NextBoundary==DamageAfterRandom.BypassTo5cb2f0;
        if(Faulted||HeldStarted||PostManaStarted||(!bypass&&!ManaCompleted))
            throw new InvalidOperationException("Post-mana boundary not reached or already attempted.");
        PostManaStarted=true;
        try
        {
            if(!bypass)
            {
                // Actual null branch at5caa7b. Non-null must use the held/team continuation;
                // never treat an unavailable observation as known-null.
                if(observedOwner340 is not null)
                    throw new NotSupportedException("Non-null local340 must use the held and team continuation.");
                RestoreResourceAt5cb1bb(target);
            }
            ReachedSeriesMatrix=true;
        }
        catch{Faulted=true;throw;}
    }
    private void RestoreResourceAt5cb1bb(ICountedDamageTarget target)
    {
                if(target.ReadAttribute(0xb5)!=0)
                {
                    int delta=unchecked((int)(unchecked(Amount*(long)target.ReadAttribute(0xb5))/100));
                    if(delta==0)delta=1;
                    target.Write60abe0(0xf,delta,1);
                    int current=target.ReadAttribute(0xf);
                    int maximum=target.ReadAttribute(0xe);
                    if(current>maximum)
                        target.Write60abe0(0xf,target.ReadAttribute(0xe),0);
                }
    }

}
