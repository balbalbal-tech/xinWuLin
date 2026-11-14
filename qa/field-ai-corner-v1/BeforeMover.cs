namespace Jianxia2.BusinessHost.ConfiguredWorld;
internal sealed class BeforeMover(Navigation nav) {
 private readonly Navigation navigation=nav;private readonly uint mapId=93;
 private static double Distance(double x,double z,double a,double b)=>Math.Sqrt((x-a)*(x-a)+(z-b)*(z-b));
 private static void Bump(Slot s){s.PoseRevision++;}
    internal bool TryMove(Slot slot,double tx,double tz,double budget)
    {
        if(slot.Settings is not {} settings)return false;
        var route=navigation.FindAuthoritativePath(mapId,slot.X,slot.Z,tx,tz);
        if(route is null||route.Count is <1 or >256)return false;
        // Verify the entire route before mutating even one runtime coordinate. Leash is convex;
        // every waypoint/segment endpoint must remain in the source-spawn disk.
        double x=slot.X,z=slot.Z,length=0;
        foreach(var p in route)
        {
            if(!double.IsFinite(p.X)||!double.IsFinite(p.Z)||Distance(p.X,p.Z,slot.Target.Identity.X,slot.Target.Identity.Z)>settings.Leash||
                !navigation.ContainsSegment(mapId,x,z,p.X,p.Z))return false;
            length+=Distance(x,z,p.X,p.Z);if(length>settings.Leash*4)return false;x=p.X;z=p.Z;
        }
        if(Distance(x,z,tx,tz)>0.001)return false;
        x=slot.X;z=slot.Z;
        foreach(var p in route)
        {
            double d=Distance(x,z,p.X,p.Z);if(d<=budget){x=p.X;z=p.Z;budget-=d;}
            else {if(d>0){x+=(p.X-x)*budget/d;z+=(p.Z-z)*budget/d;}break;}
        }
        if(!navigation.ContainsSegment(mapId,slot.X,slot.Z,x,z))return false;
        if(x!=slot.X||z!=slot.Z){slot.X=x;slot.Z=z;Bump(slot);}return true;
    }
}
