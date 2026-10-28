namespace GsAiStaticRecovery;

// Pure instruction-backed leaves; not native execution or a bound AI.
// ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.
public static class RecoveredHitFeedbackLeaves
{
    // 5e1f5c..5e2021. +84 DWORD * (+9c signed WORD + 100), wrapping BEFORE /100.
    public static int CandidateScore(int value, short modifier) =>
        unchecked(value * (modifier + 100)) / 100;

    public static int ChooseIndex(ReadOnlySpan<int> indexes, ReadOnlySpan<int> values,
                                  ReadOnlySpan<short> modifiers)
    {
        // Managed memory-safety contract, not an extra original GS branch.
        if (indexes.Length < 3 || values.Length < 3 || modifiers.Length < 3)
            throw new ArgumentException("Three native entries required.");
        int winner = -1, score = 0;
        for (int i = 0; i < 3; i++)
        {
            int candidate = CandidateScore(values[i], modifiers[i]);
            if (indexes[i] > 0 && candidate > score) { winner = i; score = candidate; }
        }
        return winner < 0 ? 0 : indexes[winner];
    }

    // e09d03..e09d32 only. Caller has already applied changed-target f60 write.
    public static int UpdateCounter(int priorF20, int currentF60, int oldF68) =>
        priorF20 > currentF60 ? unchecked(oldF68 + 1) : oldF68;

    // 5e15ca..5e172f ONLY, after native gates/side effects not translated here.
    public static bool RecordTail(Span<int> indexes, Span<int> values,
        Span<int> stamps, Span<short> modifiers, int sourceIndex, int amount,
        int incomingModifier, int frame)
    {
        if(indexes.Length<3 || values.Length<3 || stamps.Length<3 || modifiers.Length<3)
            throw new ArgumentException("Three native entries required.");
        int empty=-1;
        for(int i=0;i<3;i++)
        {
            if(indexes[i]==0) empty=i;
            else if(indexes[i]==sourceIndex)
            {
                values[i]=unchecked(values[i]+amount);
                if(modifiers[i]<incomingModifier)modifiers[i]=unchecked((short)incomingModifier);
                stamps[i]=frame;return true;
            }
        }
        if(empty<0)return false;
        indexes[empty]=sourceIndex;values[empty]=amount;stamps[empty]=frame;
        return true; // no modifier store in this native path
    }

    // 5e1e89..5e1eb8; no implicit unsigned subtraction or wall-time conversion.
    public static bool Expired(int frame,int stamp) => unchecked(frame-stamp)>270;

    // Bounded maintenance branch5b0f9b..5b0ff1, NOT all actor-frame gates.
    public static bool CleanupClockPhase(int frame) => frame%180==0;
}
