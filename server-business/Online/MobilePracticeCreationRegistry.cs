using System.Runtime.CompilerServices;

namespace Jianxia2.BusinessHost;

// NEW host-session receipt identity bookkeeping, not an original GS lifecycle.
// A completed respawn must not keep every retired identity alive for the entire
// host session. Still-referenced old identities retain their exact generation,
// including references held by terminal cast contexts. Collection never reuses
// a generation: persisted receipts are scoped by the separate world epoch.
internal sealed class MobilePracticeCreationRegistry
{
    private sealed record Generation(long Value);
    private readonly ConditionalWeakTable<object,Generation> generations=new();
    private readonly object gate=new();
    private long lastGeneration;

    internal long GetOrCreate(object identity)
    {
        ArgumentNullException.ThrowIfNull(identity);
        lock(gate)
        {
            if(generations.TryGetValue(identity,out var held))return held.Value;
            long next=checked(lastGeneration+1);
            generations.Add(identity,new(next));
            lastGeneration=next;
            return next;
        }
    }

    internal bool TryGetValue(object identity,out long value)
    {
        ArgumentNullException.ThrowIfNull(identity);
        lock(gate)
        {
            if(generations.TryGetValue(identity,out var held))
            {value=held.Value;return true;}
            value=0;
            return false;
        }
    }
}
