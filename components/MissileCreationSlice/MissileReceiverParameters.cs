namespace Jianxia2.SourceComponents;
public readonly record struct ReachedReceiverParameters(int ParameterE8, int NonnegativeEC, int ClampedLocalStep);
public sealed partial class MissileCreationSlice
{
    // Reached e26669, AFTER eligibility, history filtering, AI notification and NPC+95 write.
    // This is parameter/state preparation, not damage computation or admission.
    public ReachedReceiverParameters PrepareReachedReceiverParameters(int index, int observedLocalStep)
    {
        RequireLive();
        if(index<=0||index>=bodies.Length||Read(bodies[index],0x2c)!=index)
            throw new InvalidOperationException("Held active missile required");
        var body=bodies[index];
        int value=Math.Clamp(Read(body,0xe8),0,100), extra=Math.Max(Read(body,0xec),0);
        Write(body,0xe8,value); Write(body,0xec,extra);
        return new(value,extra,Math.Clamp(observedLocalStep,0,100));
    }
    // Explicit e26887 entry: receiver has returned normally from the nonzero raw+6C branch.
    // No receiver-success argument. Reread actual E8; do not clamp the sum until next preparation.
    // Step is the already clamped local observed at e266fa, not the raw selector45 value.
    public int AdvanceReachedSequentialReceiverParameter(int index,int clampedLocalStep)
    {
        RequireLive();
        if(index<=0||index>=bodies.Length||Read(bodies[index],0x2c)!=index)
            throw new InvalidOperationException("Held active missile required");
        if(clampedLocalStep<0||clampedLocalStep>100)
            throw new ArgumentOutOfRangeException(nameof(clampedLocalStep));
        var body=bodies[index];
        // NEW boundary guard. Does not prove which branch an external callback previously took.
        if(body[0x6c]==0)throw new InvalidOperationException("Sequential nonzero-byte branch required");
        int next=unchecked(Read(body,0xe8)+clampedLocalStep);Write(body,0xe8,next);return next;
    }
}
