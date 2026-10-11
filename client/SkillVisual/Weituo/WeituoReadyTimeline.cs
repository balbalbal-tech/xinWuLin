namespace Jianxia2.Client.SkillVisual.Weituo;

/// <summary>Standalone NEW observation clock. Source has one burst, no shape or rate.
/// Angular velocity is radians/second; normalized curve integral is multiplied by lifetime.</summary>
public sealed class WeituoReadyTimeline
{
    private long _highWater;
    private bool _exited;
    public long LogicalOwner {get;private set;}
    public double Age {get;private set;}
    public bool Active {get;private set;}
    public bool AnimationActive=>Active&&Age<WeituoSourceData.SerializedStopTime;
    public bool ParticleVisible=>Active&&Age<WeituoSourceData.ParticleLifetime;
    public double SampleTime=>Math.Min(Age,WeituoSourceData.KeyExtent);
    public double RotationRadians=>ConstantRotation(WeituoSourceData.AngularVelocity,Age,WeituoSourceData.ParticleLifetime);
    public static double ConstantRotation(double radiansPerSecond,double age,double lifetime)
    {
        if(!double.IsFinite(radiansPerSecond)||!double.IsFinite(age)||age<0||!double.IsFinite(lifetime)||lifetime<=0)throw new ArgumentOutOfRangeException(nameof(age));
        double result=radiansPerSecond*Math.Min(age,lifetime);
        if(!double.IsFinite(result))throw new ArgumentOutOfRangeException(nameof(radiansPerSecond));return result;
    }
    public static double CurveRotation(UnitySourceCurve angularVelocity,double age,double lifetime)
    {
        ArgumentNullException.ThrowIfNull(angularVelocity);
        if(!double.IsFinite(age)||age<0||!double.IsFinite(lifetime)||lifetime<=0)throw new ArgumentOutOfRangeException(nameof(age));
        double result=lifetime*angularVelocity.Integral(Math.Min(age/lifetime,1));
        if(!double.IsFinite(result))throw new ArgumentOutOfRangeException(nameof(lifetime));return result;
    }
    public bool Begin(long owner)
    {
        if(_exited||owner<=_highWater)return false;
        _highWater=owner;LogicalOwner=owner;Age=0;Active=true;return true;
    }
    public bool Advance(long owner,double delta)
    {
        if(_exited||!Active||owner!=LogicalOwner||!double.IsFinite(delta)||delta<0||delta>60)return false;
        Age=Math.Min(WeituoSourceData.EffectDuration,Age+delta);if(Age>=WeituoSourceData.EffectDuration)Active=false;return true;
    }
    public bool Retire(long owner)
    {if(_exited||!Active||owner!=LogicalOwner)return false;Active=false;return true;}
    public void Exit(){_exited=true;Active=false;}
}
