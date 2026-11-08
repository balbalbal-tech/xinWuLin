using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
public sealed partial class HeldEffectActivation
{
    // Exact60b252 comparison, not the entire60b4ae registration policy.
    public bool HasStrongerReached60b252(ActivationRecord candidate,Func<int,int> queryFamily6166da)
    {
        if(busy||Faulted)throw new InvalidOperationException("NEW live non-reentrant owner required.");
        ArgumentNullException.ThrowIfNull(candidate);ArgumentNullException.ThrowIfNull(queryFamily6166da);
        busy=true;
        try
        {
            int skill=candidate.Skill18;
            int family=queryFamily6166da(skill);
            var current=lists[(int)HeldEffectList.A98].First;
            while(current is not null)
            {
                var held=current.Value;
                // Deliberately preserve both native family lookups and their short circuit order.
                bool related=held.Skill18==skill||held.Skill18==family||queryFamily6166da(held.Skill18)==skill||queryFamily6166da(held.Skill18)==family;
                if(related)
                {
                    if(held.Items3C.Length<160||candidate.Items3C.Length<160)throw new ArgumentException("NEW all20 value fields must be observable, regardless of count.");
                    for(int i=0;i<20;i++)
                    {
                        int existing=BinaryPrimitives.ReadInt32LittleEndian(held.Items3C.Span.Slice(i*8+4,4));
                        int incoming=BinaryPrimitives.ReadInt32LittleEndian(candidate.Items3C.Span.Slice(i*8+4,4));
                        if(existing>incoming)return true;
                        if(existing<incoming)return false;
                    }
                    return unchecked((uint)held.Deadline2C)>unchecked((uint)candidate.Deadline2C);
                }
                current=current.Next;
            }
            return false;
        }
        catch{Faulted=true;throw;}
        finally{busy=false;}
    }
}
