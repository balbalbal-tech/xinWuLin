namespace Jianxia2.Server.GS.WalkStep;
public readonly record struct NewNpcHandlerRandObservation(bool Claimed,bool Released,uint[] Seeds,int DrawAttempts,int[] Draws);
/// <summary>NEW private seed/draw execution adapter. It preserves the bounded original
/// call sequence, not GLIBC's algorithm, process-global state, side effects or sequence.
/// Independent from the earlier weighted-selection random owner.</summary>
public sealed class NewOwnedNpcHandlerRand
{
    private readonly object gate=new();private object? owner;private bool released,seeded;
    private readonly int[]? samples;private Random? random;private int attempts;
    private readonly List<uint> seeds=[];private readonly List<int> draws=[];
    private NewOwnedNpcHandlerRand(int[]? values){samples=values;}
    public static NewOwnedNpcHandlerRand NewSystemRandomAdaptation()=>new(null);
    public static NewOwnedNpcHandlerRand NewUnpublishedSamples(params int[] values)
    {
        ArgumentNullException.ThrowIfNull(values);
        if(values.Length>1||values.Any(x=>x<0))throw new ArgumentOutOfRangeException(nameof(values),"This bounded seed/draw accepts zero or one nonnegative int32 sample.");
        return new((int[])values.Clone());
    }
    internal void NewClaim(object exactOwner)
    {lock(gate){if(released||owner is not null)throw new InvalidOperationException("Handler random owner already claimed/released.");owner=exactOwner;}}
    private void Exact(object exactOwner)
    {if(released||!ReferenceEquals(owner,exactOwner))throw new InvalidOperationException("Same live handler random owner required.");}
    internal void NewSeed(object exactOwner,uint seed)
    {
        lock(gate)
        {
            Exact(exactOwner);if(seeded)throw new InvalidOperationException("Bounded handler seed already consumed.");
            seeds.EnsureCapacity(1);
            //Explicit NEW uint32 bit-pattern mapping into modern System.Random seed.
            if(samples is null)random=new Random(unchecked((int)seed));
            seeds.Add(seed);seeded=true;
        }
    }
    internal bool NewDraw(object exactOwner,out int value)
    {
        lock(gate)
        {
            Exact(exactOwner);if(!seeded||attempts!=0)throw new InvalidOperationException("One seed then one draw attempt required.");
            draws.EnsureCapacity(1);attempts++;value=0;
            if(samples is not null&&samples.Length==0)return false;
            value=samples is not null?samples[0]:checked((int)random!.NextInt64(0,1L<<31));draws.Add(value);return true;
        }
    }
    internal void NewRelease(object exactOwner){lock(gate){Exact(exactOwner);released=true;random=null;}}
    public NewNpcHandlerRandObservation Inspect(){lock(gate)return new(owner is not null,released,seeds.ToArray(),attempts,draws.ToArray());}
}
