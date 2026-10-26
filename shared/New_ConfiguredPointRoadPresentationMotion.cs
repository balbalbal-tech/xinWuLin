namespace Jianxia2.Shared.ConfiguredWorld;

/// <summary>Explicit registered NEW point-road presentation-only double motion, not authority/prediction. Each step remains on the pinned point surface.
/// Replans to received authoritative endpoints through true shared edges; never lerps a chord across a concave corner.</summary>
public sealed class NewConfiguredPointRoadPresentationMotion
{
    private readonly NewConfiguredWorldRoadNavigationAdapter navigation;
    private readonly Queue<NewConfiguredWorldPathPoint> path=new();
    private double targetX,targetZ;
    public NewConfiguredWorldPathPoint Position{get;private set;}
    public bool Moving=>path.Count>0;
    public NewConfiguredPointRoadPresentationMotion(NewConfiguredWorldRoadNavigationAdapter navigation,double x,double z)
    {
        this.navigation=navigation??throw new ArgumentNullException(nameof(navigation));Reset(x,z);
    }
    public void Reset(double x,double z)
    {
        if(!navigation.TryResolvePointStep(x,z,x,z,out var p))throw new InvalidDataException($"NEW{navigation.ClientMapId}_presentation_reset_outside");
        Position=new(p.X,p.Y,p.Z);targetX=x;targetZ=z;path.Clear();
    }
    public void Retarget(double x,double z)
    {
        if(x==targetX&&z==targetZ)return;
        var route=navigation.FindPath(Position.X,Position.Z,x,z)??throw new InvalidDataException($"NEW{navigation.ClientMapId}_presentation_target_no_source_path");
        path.Clear();foreach(var p in route)if(p.X!=Position.X||p.Z!=Position.Z)path.Enqueue(new(p.X,p.Y,p.Z));
        targetX=x;targetZ=z;
    }
    public NewConfiguredWorldPathPoint Advance(double deltaSeconds)
    {
        if(!double.IsFinite(deltaSeconds)||deltaSeconds<0)throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
        // NEW bounded real-time visual policy. Authority coordinates are never modified by this class.
        double remaining=Math.Min(.1,deltaSeconds)*NewConfiguredWorldContract.Speed;
        while(path.TryPeek(out var target)&&remaining>0)
        {
            double dx=target.X-Position.X,dz=target.Z-Position.Z,length=Math.Sqrt(dx*dx+dz*dz);
            bool arrived=length<=remaining;
            double x=arrived?target.X:Position.X+dx/length*remaining,z=arrived?target.Z:Position.Z+dz/length*remaining;
            if(!navigation.TryResolvePointStep(Position.X,Position.Z,x,z,out var resolved))throw new InvalidDataException($"NEW{navigation.ClientMapId}_presentation_step_outside");
            Position=new(resolved.X,resolved.Y,resolved.Z);
            if(arrived)path.Dequeue();
            // Stop at a true path corner for this frame. Carrying residual time across legs would create an unverified displayed chord.
            remaining=0;
        }
        return Position;
    }
}
