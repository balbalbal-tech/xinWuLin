namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Synthetic navigation and slot only. No Host, Core, journal or sockets.
internal sealed record Settings(double Leash=10);
internal sealed record Identity(double X=0,double Z=0);
internal sealed record Target(Identity Identity);
internal sealed class Slot {internal Settings? Settings=new();internal Target Target=new(new());internal double X,Z;internal long PoseRevision=1;}
internal sealed record Point(double X,double Z);
internal sealed class Navigation {
 internal Func<double,double,double,double,List<Point>?> Route=(x,z,tx,tz)=>new(){new(tx,tz)};
 internal Func<double,double,double,double,bool> Segment=(x,z,tx,tz)=>true;
 internal List<Point>? FindAuthoritativePath(uint map,double x,double z,double tx,double tz)=>Route(x,z,tx,tz);
 internal bool ContainsSegment(uint map,double x,double z,double tx,double tz)=>Segment(x,z,tx,tz);
}
