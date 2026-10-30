using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;

// NEW bounded endpoint selection only. This is not source-GS navigation or server contact authority.
internal sealed class NewConfiguredNpcApproachPlan
{
    internal const int MaximumCandidates=16,MaximumCorners=4096;
    internal const double StopDistance=1.15,MaximumPathDistance=256,LocalContactLimit=1.8,ArrivalTolerance=.08;
    private readonly NavigationMesh navigation;
    internal NewConfiguredEntityState Target {get;}
    internal double FromX {get;} internal double FromZ {get;}
    internal double X {get;} internal double Z {get;}
    internal double PathDistance {get;} internal int PathCorners {get;} internal double ContactLimit {get;}
    private NewConfiguredNpcApproachPlan(NavigationMesh navigation,NewConfiguredEntityState target,NewConfiguredWorldPosition from,Vec3 destination,double distance,int corners,double contactLimit)
    {this.navigation=navigation;Target=target;FromX=from.X;FromZ=from.Z;X=destination.X;Z=destination.Z;PathDistance=distance;PathCorners=corners;ContactLimit=contactLimit;}
    internal static bool ValidTarget(NewConfiguredEntityState? target)=>target is{Alive:true,Generation:>0,Entity:{ } e}&&e.IsNpc&&e.EntityId>0&&e.SourceId>0&&e.PrototypeId>0&&e.ClientMapId>0&&double.IsFinite(e.X)&&double.IsFinite(e.Y)&&double.IsFinite(e.Z)&&e.SourceRecordSha256 is{Length:64} hash&&hash.All(char.IsAsciiHexDigit);
    internal static bool TryCreate(NavigationMesh? navigation,NewConfiguredWorldPosition position,NewConfiguredEntityState target,out NewConfiguredNpcApproachPlan? plan)
        =>TryCreateWithinContact(navigation,position,target,LocalContactLimit,out plan);
    internal static bool TryCreateWithinContact(NavigationMesh? navigation,NewConfiguredWorldPosition position,NewConfiguredEntityState target,double contactLimit,out NewConfiguredNpcApproachPlan? plan)
    {
        plan=null;
        if(!double.IsFinite(contactLimit)||contactLimit<1.5||contactLimit>LocalContactLimit)return false;
        if(navigation is null||!navigation.IsNative||!ValidTarget(target)||position.ClientMapId!=target.Entity.ClientMapId||!double.IsFinite(position.X)||!double.IsFinite(position.Z))return false;
        var from=new Vec3((float)position.X,0,(float)position.Z);var npc=new Vec3((float)target.Entity.X,0,(float)target.Entity.Z);
        // Preserve the ordinary 1.8 float-native classification. The stricter family
        // path compares original doubles, exactly as Main and server contact do, so
        // float rounding cannot recreate the just-outside-1.5 direct-Open gap.
        double dxStart=position.X-target.Entity.X,dzStart=position.Z-target.Entity.Z;
        bool alreadyContact=contactLimit==LocalContactLimit?Distance(from,npc)<=LocalContactLimit:dxStart*dxStart+dzStart*dzStart<=contactLimit*contactLimit;
        if(!from.IsFinite||!npc.IsFinite||alreadyContact||!navigation.Contains(from.X,from.Z)||!navigation.Contains(npc.X,npc.Z))return false;
        var toNpc=navigation.FindPath(from,npc);if(toNpc is null||toNpc.Count is 0 or >MaximumCorners)return false;
        var previous=from;for(int i=toNpc.Count-1;i>=0;i--)if(Distance(toNpc[i],npc)>.00001){previous=toNpc[i];break;}
        double dx=(double)previous.X-npc.X,dz=(double)previous.Z-npc.Z,length=Math.Sqrt(dx*dx+dz*dz);if(!double.IsFinite(length)||length<=.00001)return false;
        double ux=dx/length,uz=dz/length;
        for(int attempt=0;attempt<MaximumCandidates;attempt++)
        {
            int step=attempt==0?0:((attempt+1)/2)*(attempt%2==1?1:-1);double angle=step*Math.PI/8,c=Math.Cos(angle),s=Math.Sin(angle);
            var point=new Vec3((float)(npc.X+StopDistance*(ux*c-uz*s)),0,(float)(npc.Z+StopDistance*(ux*s+uz*c)));
            double contact=Distance(point,npc);
            if(!point.IsFinite||Math.Abs(contact-StopDistance)>.01||!navigation.Contains(point.X,point.Z)||!navigation.ContainsSegment(point,npc))continue;
            var path=navigation.FindPath(from,point);if(path is null||path.Count is 0 or >MaximumCorners)continue;
            var anchor=from;double distance=0;bool valid=true;
            foreach(var corner in path)
            {if(!corner.IsFinite||!navigation.ContainsSegment(anchor,corner)){valid=false;break;}distance+=Distance(anchor,corner);if(!double.IsFinite(distance)||distance>MaximumPathDistance){valid=false;break;}anchor=corner;}
            if(!valid||Distance(anchor,point)>.0001)continue;
            plan=new(navigation,target,position,point,distance,path.Count,contactLimit);return true;
        }
        return false;
    }
    internal bool MatchesStart(NewConfiguredWorldPosition position,NewConfiguredEntityState target)=>target==Target&&position.ClientMapId==Target.Entity.ClientMapId&&Distance(position.X,position.Z,FromX,FromZ)<=.001;
    internal bool HasNativeArrival(NewConfiguredWorldPosition position)
    {
        var at=new Vec3((float)position.X,0,(float)position.Z);var npc=new Vec3((float)Target.Entity.X,0,(float)Target.Entity.Z);
        return at.IsFinite&&Distance(position.X,position.Z,X,Z)<=ArrivalTolerance&&Distance(at,npc)<=ContactLimit&&navigation.Contains(at.X,at.Z)&&navigation.ContainsSegment(at,npc);
    }
    private static double Distance(Vec3 a,Vec3 b)=>Distance(a.X,a.Z,b.X,b.Z);
    private static double Distance(double ax,double az,double bx,double bz){double dx=ax-bx,dz=az-bz;return Math.Sqrt(dx*dx+dz*dz);}
}
