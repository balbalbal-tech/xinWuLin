using System.Numerics;

namespace Jianxia2.Client.SkillVisual.Bawang;
using Jianxia2.Client.SkillVisual.Wubu;

/// <summary>NEW bounded observation schedule; no Unity PRNG, native emission-boundary or gameplay claim.</summary>
public sealed class BawangSphereHitTimeline
{
    public const double RootDuration=1.5,MaximumDelta=60,TimeTolerance=1e-12;
    public const int LayerCount=1,MaximumAllocatedParticles=11;
    public const string Policy="NEW_bawang_SphereOnly_strictEnd_rate_hashUniformSphere_v1;Local_follow;Shape19_disabled";
    public readonly record struct Sample(int Layer,int Slot,bool Visible,int BirthOrdinal,double BirthTime,
        double ParticleAge,Vector3 ShapePosition,Vector3 Velocity,float SizeMultiplier);
    private sealed record Birth(int Layer,int Slot,int Ordinal,double Time,Vector3 Position,Vector3 Velocity,float Size);
    private WubuHitTimeline.Definition[] _definitions=[];
    private Birth[] _births=[];
    private long _highWater;
    private bool _exited;
    private double _compensation;
    public long Owner {get;private set;}
    public double Age {get;private set;}
    public bool Active {get;private set;}
    public int AllocatedParticleCount=>_births.Length;
    public IReadOnlyList<Sample> Samples {get;private set;}=Array.AsReadOnly(Array.Empty<Sample>());
    public bool Begin(long owner,IEnumerable<WubuHitTimeline.Definition>? definitions,uint seed)
    {
        if(_exited||owner<=_highWater||definitions is null)return false;
        var d=definitions.Take(LayerCount+1).ToArray();
        if(d.Length!=LayerCount||d.Where((x,i)=>!Valid(x,i)).Any())return false;
        var births=new List<Birth>(MaximumAllocatedParticles);
        for(int layer=0;layer<d.Length;layer++)
        {
            var item=d[layer];var requests=new List<(double Time,int Ordinal)>();
            for(int n=0;n<item.BurstCount;n++)requests.Add((item.Delay,n));
            // NEW first rate request is 1/rate; the source duration's right edge is excluded.
            for(int n=1;n<=2;n++)
            {double t=n/item.Rate;if(t>=item.Duration-TimeTolerance)break;requests.Add((item.Delay+t,item.BurstCount+n-1));}
            var active=new List<double>();
            foreach(var request in requests)
            {
                active.RemoveAll(t=>t+item.Lifetime<=request.Time+TimeTolerance);
                if(active.Count>=item.Capacity)continue;
                active.Add(request.Time);
                var (position,velocity,size)=BirthShape(item,layer,request.Ordinal,seed);
                births.Add(new(layer,births.Count,request.Ordinal,request.Time,position,velocity,size));
            }
        }
        if(births.Count!=MaximumAllocatedParticles)return false;
        _definitions=d;_births=births.ToArray();_highWater=owner;Owner=owner;Age=0;_compensation=0;Active=true;Resample();return true;
    }
    private static bool Valid(WubuHitTimeline.Definition? d,int layer)
    {
        if(d is null||new[]{d.Delay,d.Duration,d.Lifetime,d.Rate,d.Radius,d.MinimumSize,d.MaximumSize,d.Speed}.Any(x=>!double.IsFinite(x)))return false;
        return d.Delay==0&&d.Duration==.2&&d.Lifetime==.2&&
            d.Capacity==20&&d.Rate==10&&d.BurstCount==10&&
            d.ShapeType==0&&d.Radius==.22&&d.Speed==2&&
            d.MinimumSize>0&&d.MaximumSize>=d.MinimumSize&&d.MaximumSize<=1;
    }
    public bool Advance(long owner,double delta)
    {
        if(_exited||!Active||owner!=Owner||!double.IsFinite(delta)||delta<0||delta>MaximumDelta)return false;
        double corrected=delta-_compensation,next=Age+corrected;_compensation=(next-Age)-corrected;
        if(next>=RootDuration-TimeTolerance){Age=RootDuration;_compensation=0;Active=false;}else Age=next;
        Resample();return true;
    }
    public bool Retire(long owner)
    {if(_exited||owner!=Owner||!Active)return false;Active=false;Resample();return true;}
    public void Exit(){_exited=true;Active=false;Resample();}
    private void Resample()
    {
        Samples=Array.AsReadOnly(_births.Select(b=>new Sample(b.Layer,b.Slot,
            Active&&Age+TimeTolerance>=b.Time&&Age<b.Time+_definitions[b.Layer].Lifetime-TimeTolerance,
            b.Ordinal,b.Time,Math.Max(0,Age-b.Time),b.Position,b.Velocity,b.Size)).ToArray());
    }
    private static (Vector3 Position,Vector3 Velocity,float Size) BirthShape(WubuHitTimeline.Definition d,int layer,int ordinal,uint seed)
    {
        // No null-Sprite branch exists. Only original fourth-layer Sphere is admitted.
        uint key=unchecked(seed^4u*0x9E3779B9u^(uint)(ordinal+1)*0x85EBCA6Bu);
        double z=2*Unit(key^0xA341316Cu)-1,angle=Math.Tau*Unit(key^0xC8013EA4u),xy=Math.Sqrt(Math.Max(0,1-z*z));
        var direction=new Vector3((float)(xy*Math.Cos(angle)),(float)(xy*Math.Sin(angle)),(float)z);
        float radius=(float)(d.Radius*Math.Cbrt(Unit(key^0xAD90777Du)));
        float size=d.MinimumSize+(d.MaximumSize-d.MinimumSize)*(float)Unit(key^0x7E95761Eu);
        return (direction*radius,direction*d.Speed,size);
    }
    private static double Unit(uint v)=>(Mix(v)+.5)/4294967296.0;
    private static uint Mix(uint v){unchecked{v^=v>>16;v*=0x7FEB352Du;v^=v>>15;v*=0x846CA68Bu;return v^(v>>16);}}
}
