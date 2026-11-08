namespace Jianxia2.SourceComponents;
public sealed partial class HeldEffectActivation
{
    // Reached60b3c6 only. The caller supplies an already queried family, including zero.
    // 60b5cc selects by ID under its own gates, NOT by the node selected here.
    public void EnforceReachedDcCapacity60b3c6(int incomingFamily,Func<int,int> queryFamily6166da,Action<int> removeBySkill60b5cc)
    {
        if(busy||Faulted)throw new InvalidOperationException("NEW live non-reentrant owner required.");
        ArgumentNullException.ThrowIfNull(queryFamily6166da);ArgumentNullException.ThrowIfNull(removeBySkill60b5cc);
        busy=true;
        try
        {
            int count=0;
            var current=lists[(int)HeldEffectList.A98].First;
            while(current is not null)
            {
                var held=current.Value;
                if(held.FlagDC!=0)
                {
                    if(queryFamily6166da(held.Skill18)==incomingFamily)return;
                    count=unchecked(count+1);
                }
                current=current.Next; // Original reads next after the family query.
            }
            if(count<=3)return;
            current=lists[(int)HeldEffectList.A98].First;
            while(current is not null)
            {
                if(current.Value.FlagDC!=0)
                {
                    removeBySkill60b5cc(current.Value.Skill18);
                    return; // No success test, repeated removal, or assumed unlink.
                }
                current=current.Next;
            }
        }
        catch{Faulted=true;throw;}
        finally{busy=false;}
    }
}
