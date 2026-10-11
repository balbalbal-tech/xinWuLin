using System.Numerics;

namespace Jianxia2.Client.SkillVisual.Wenshu;

/// <summary>NEW deterministic Godot compatibility schedule, not Unity native PRNG/capacity parity.
/// Preserves the original delay, burst, rate, duration, lifetime and capacity. Full slots retain
/// their living particle and discard that emission request; expired slots can be replenished.
/// No server events, HP, hits, collision or gameplay randomness are accepted here.</summary>
internal sealed class WenshuParticleTimeline
{
    internal const string Policy="NEW_retain_live_drop_full_fixed_seed_disk_v1";
    internal sealed record Definition(double Delay,double Duration,double Lifetime,int Capacity,double Rate,int BurstCount,uint Seed,double Radius);
    internal sealed record Sample(int Layer,bool Visible,int BirthOrdinal,double BirthTime,double ParticleAge,Vector3 ShapePosition);
    private Definition[] _layers=[];
    private long _highWater;
    private bool _retired;
    internal long Owner {get;private set;}
    internal double Age {get;private set;}
    internal bool Active {get;private set;}
    internal IReadOnlyList<Sample> Samples {get;private set;}=[];
    internal bool Begin(long owner,IEnumerable<Definition> definitions)
    {
        if(_retired||owner<=_highWater||definitions is null)return false;
        var layers=definitions.Take(6).ToArray();
        if(layers.Length!=5||layers.Any(d=>d is null||!Valid(d)))return false;
        _layers=layers;_highWater=owner;Owner=owner;Age=0;Active=true;Resample();return true;
    }
    private static bool Valid(Definition d)=>new[]{d.Delay,d.Duration,d.Lifetime,d.Rate,d.Radius}.All(double.IsFinite)&&
        d.Delay>=0&&d.Delay<=1.5&&d.Duration>0&&d.Duration<=5&&d.Lifetime>0&&d.Lifetime<=5&&
        d.Capacity is 0 or 1&&d.Rate>=0&&d.Rate<=60&&d.BurstCount is 0 or 1&&d.Radius>=0&&d.Radius<=1;
    internal bool Advance(long owner,double delta)
    {
        if(_retired||!Active||owner!=Owner||!double.IsFinite(delta)||delta<0||delta>60)return false;
        Age=Math.Min(1.5,Age+delta);
        if(Age>=1.5){Active=false;Samples=[];return true;}
        Resample();return true;
    }
    internal bool Retire(long owner)
    {if(_retired||owner!=Owner||!Active)return false;Active=false;Samples=[];return true;}
    internal void Exit(){_retired=true;Active=false;Samples=[];_layers=[];}
    private void Resample()
    {
        var result=new Sample[_layers.Length];
        for(int i=0;i<_layers.Length;i++)
        {
            var d=_layers[i];int ordinal=-1;double birth=-1;
            if(d.Capacity==0||Age<d.Delay-1e-10){result[i]=new(i,false,-1,-1,0,Vector3.Zero);continue;}
            // Requested births have a continuous-time clock independent of presentation-frame partition.
            // Burst comes first; rate starts after one original 1/rate interval. End is exclusive.
            var requests=new List<double>();if(d.BurstCount==1)requests.Add(d.Delay);
            if(d.Rate>0)for(int n=1;n<=300;n++)
            {double t=d.Delay+n/d.Rate;if(t>=d.Delay+d.Duration-1e-10)break;requests.Add(t);}
            int accepted=0;
            foreach(double t in requests)
            {
                if(t>Age+1e-10)break;
                if(birth>=0&&t<birth+d.Lifetime-1e-10)continue;
                birth=t;ordinal=accepted++;
            }
            bool visible=birth>=0&&Age<birth+d.Lifetime-1e-10;
            result[i]=new(i,visible,ordinal,birth,birth<0?0:Math.Max(0,Age-birth),birth<0?Vector3.Zero:Disk(d.Seed,ordinal,d.Radius));
        }
        Samples=result;
    }
    // Source fixed seed is preserved as an input. The xorshift sequence is explicitly NEW;
    // Unity's native particle PRNG and rejected-request seed consumption are not established.
    internal static Vector3 Disk(uint seed,int ordinal,double radius)
    {
        if(ordinal is <0 or >300||!double.IsFinite(radius)||radius<0||radius>1)throw new ArgumentOutOfRangeException(nameof(ordinal));
        uint state=seed==0?1:seed;double u=0,v=0;
        for(int i=0;i<=ordinal;i++){u=Next(ref state)/4294967296.0;v=Next(ref state)/4294967296.0;}
        double r=Math.Sqrt(u)*radius,theta=2*Math.PI*v;
        return new((float)(r*Math.Cos(theta)),(float)(r*Math.Sin(theta)),0);
    }
    private static uint Next(ref uint s){unchecked{s^=s<<13;s^=s>>17;s^=s<<5;return s;}}
    // General Unity Z-X-Y Euler convention, explicitly retained as a compatibility choice
    // until the particle-renderer-specific native rotation convention is independently verified.
    internal static Quaternion UnityEulerZxy(Vector3 radians)=>Quaternion.Normalize(
        Quaternion.CreateFromAxisAngle(Vector3.UnitY,radians.Y)*Quaternion.CreateFromAxisAngle(Vector3.UnitX,radians.X)*Quaternion.CreateFromAxisAngle(Vector3.UnitZ,radians.Z));
}
