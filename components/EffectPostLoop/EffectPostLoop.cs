namespace Jianxia2.SourceComponents;

// Reached 710a25 only. Dependencies are actual call boundaries, not simulated success.
public interface IEffectPostLoopCalls
{
    int QuerySkillFamily5d740e(int skill);
    int ReadGlobalFrame1C();
    object? ResolveTarget5ffb94();
    void Notify70f7a0(int skill, object target, int mode, int remaining);
    void Dispatch5ab1b0(int command, long packed, int arg3, int arg4, int arg5, int arg6);
    void ApplyRules6c278a(int skill, int level);
}
public sealed class EffectPostLoop
{
    public bool Started { get; private set; }
    public bool Completed { get; private set; }
    // NEW one-shot guard: exceptions retain earlier effects and cannot replay them.
    public void ExecuteReached(int skill, int level, int deadline, IEffectPostLoopCalls calls)
    {
        if(Started) throw new InvalidOperationException("Post-loop cannot be replayed.");
        ArgumentNullException.ThrowIfNull(calls);
        Started=true;
        if(calls.QuerySkillFamily5d740e(skill)!=0)
        {
            int frame=calls.ReadGlobalFrame1C(); // original reads even for deadline -1
            if(deadline>frame || deadline==-1) // SIGNED gate
            {
                object? resolved=calls.ResolveTarget5ffb94();
                if(resolved is not null)
                {
                    int remaining=deadline==-1 ? -1 : unchecked(deadline-calls.ReadGlobalFrame1C());
                    calls.Notify70f7a0(skill,resolved,1,remaining);
                }
                long packed=unchecked((int)((level<<16)+skill)); // sign extend wrapped DWORD
                calls.Dispatch5ab1b0(11,packed,1,0,1,0); // even when lookup returned null
            }
        }
        // New read after callbacks, UNSIGNED gate, independent of family result.
        if(unchecked((uint)calls.ReadGlobalFrame1C())<unchecked((uint)deadline))
            calls.ApplyRules6c278a(skill,level);
        Completed=true;
    }
}
