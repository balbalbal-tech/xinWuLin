namespace Jianxia2.Server.GS.WalkStep;

public readonly record struct NewNpcRandObservation(bool Claimed,bool Released,int Attempts,int[] Draws);
/// <summary>NEW exclusively owned adaptation for external libc rand(), never the
/// recovered original LCG, libc seed, state or sequence. Only unpublished pairs use it.</summary>
public sealed class NewOwnedNpcRand
{
    private readonly object gate=new();private object? owner;private bool released;
    private readonly Random? random;private readonly int[]? samples;private int position,attempts;
    private readonly List<int> draws=[];
    private NewOwnedNpcRand(Random? random,int[]? samples){this.random=random;this.samples=samples;}
    public static NewOwnedNpcRand NewSeededAdaptation(int seed)=>new(new Random(seed),null);
    public static NewOwnedNpcRand NewUnpublishedSamples(params int[] samples)
    {
        ArgumentNullException.ThrowIfNull(samples);
        if(samples.Any(n=>n<0))throw new ArgumentOutOfRangeException(nameof(samples),"External-rand-shaped samples must be nonnegative int32.");
        return new(null,(int[])samples.Clone());
    }
    internal void NewClaim(object exactOwner)
    {lock(gate){if(released||owner is not null)throw new InvalidOperationException("Random adaptation already owned or released.");owner=exactOwner;}}
    internal bool NewDraw(object exactOwner,out int value)
    {
        lock(gate)
        {
            if(released||!ReferenceEquals(owner,exactOwner))throw new InvalidOperationException("Actual random owner required.");
            attempts++;value=0;
            if(samples is not null&&position==samples.Length)return false;
            // Reserve before consuming state; an allocation exception cannot silently consume a draw.
            draws.EnsureCapacity(draws.Count+1);
            value=samples is not null?samples[position++]:checked((int)random!.NextInt64(0,1L<<31));
            draws.Add(value);return true;
        }
    }
    internal void NewRelease(object exactOwner)
    {lock(gate){if(!ReferenceEquals(owner,exactOwner))throw new InvalidOperationException("Actual random owner required.");released=true;}}
    public NewNpcRandObservation Inspect(){lock(gate)return new(owner is not null,released,attempts,draws.ToArray());}
}
