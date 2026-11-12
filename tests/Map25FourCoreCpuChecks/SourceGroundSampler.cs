using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.World;

/// <summary>Presentation-only source GroundMask rays. Never supplies walkability or changes network state.
/// Locatable.GetNetPosition4Ground: origin=(X,Y+1,Z), direction down, length 10,
/// first source-collider hit; Unity query policy includes triggers and excludes backfaces.</summary>
public sealed class SourceGroundSampler
{
    public const int GroundMask=(1<<0)|(1<<21)|(1<<28);
    private const double Cell=8,Limit=100000,Epsilon=1e-7;
    private readonly Dictionary<(int,int),List<Surface>> _grid=new();
    private int _entries;
    public int ShapeCount {get;private set;}
    public int SurfaceCount {get;private set;}
    private readonly record struct Point(double X,double Y,double Z)
    {
        public static Point operator -(Point a,Point b)=>new(a.X-b.X,a.Y-b.Y,a.Z-b.Z);
        public static Point Cross(Point a,Point b)=>new(a.Y*b.Z-a.Z*b.Y,a.Z*b.X-a.X*b.Z,a.X*b.Y-a.Y*b.X);
    }
    private sealed record Surface(int Layer,Point Min,Point Max,Point A,Point B,Point C,double[][]? Planes);
    private static double Number(JsonElement e){double n=e.GetDouble();if(!double.IsFinite(n)||Math.Abs(n)>Limit)throw new InvalidDataException("ground_coordinate_bounds");return n;}
    private static Point PointAt(JsonElement e,int i)=>new(Number(e[i]),Number(e[i+1]),Number(e[i+2]));
    public static SourceGroundSampler FromJson(JsonElement root)
    {
        if(root.GetProperty("schemaVersion").GetInt32()!=1||root.GetProperty("mask").GetInt32()!=GroundMask||!root.GetProperty("queriesHitTriggers").GetBoolean()||root.GetProperty("queriesHitBackfaces").GetBoolean())throw new InvalidDataException("ground_source_query_policy");
        var sampler=new SourceGroundSampler();var shapes=root.GetProperty("shapes");
        if(shapes.GetArrayLength()>50000)throw new InvalidDataException("ground_shape_budget");
        foreach(var shape in shapes.EnumerateArray())
        {
            int layer=shape.GetProperty("layer").GetInt32();if(layer<0||layer>31||(GroundMask&(1<<layer))==0)throw new InvalidDataException("ground_layer");
            _=shape.GetProperty("trigger").GetBoolean();sampler.ShapeCount++;
            string kind=shape.GetProperty("kind").GetString()!;
            if(kind=="mesh")
            {
                var vertices=shape.GetProperty("vertices");var indices=shape.GetProperty("indices");
                if(vertices.GetArrayLength()%3!=0||vertices.GetArrayLength()>1500000||indices.GetArrayLength()%3!=0||indices.GetArrayLength()>300000)throw new InvalidDataException("ground_mesh_budget");
                var v=new Point[vertices.GetArrayLength()/3];for(int i=0;i<v.Length;i++)v[i]=PointAt(vertices,i*3);
                for(int i=0;i<indices.GetArrayLength();i+=3)
                {
                    int ia=indices[i].GetInt32(),ib=indices[i+1].GetInt32(),ic=indices[i+2].GetInt32();
                    if(ia<0||ib<0||ic<0||ia>=v.Length||ib>=v.Length||ic>=v.Length)throw new InvalidDataException("ground_mesh_index");
                    var a=v[ia];var b=v[ib];var c=v[ic];
                    if(Point.Cross(b-a,c-a).Y<=1e-12)continue; // Original upward winding only; source disables ray backfaces.
                    sampler.Add(new(layer,new(Math.Min(a.X,Math.Min(b.X,c.X)),Math.Min(a.Y,Math.Min(b.Y,c.Y)),Math.Min(a.Z,Math.Min(b.Z,c.Z))),new(Math.Max(a.X,Math.Max(b.X,c.X)),Math.Max(a.Y,Math.Max(b.Y,c.Y)),Math.Max(a.Z,Math.Max(b.Z,c.Z))),a,b,c,null));
                }
            }
            else if(kind is "box" or "convex")
            {
                var bounds=shape.GetProperty("bounds");if(bounds.GetArrayLength()!=6)throw new InvalidDataException("ground_bounds");var min=PointAt(bounds,0);var max=PointAt(bounds,3);
                if(min.X>max.X||min.Y>max.Y||min.Z>max.Z)throw new InvalidDataException("ground_bounds_order");
                var planes=shape.GetProperty("planes");if(planes.GetArrayLength()<4||planes.GetArrayLength()>512)throw new InvalidDataException("ground_plane_budget");
                var ps=planes.EnumerateArray().Select(p=>{if(p.GetArrayLength()!=4)throw new InvalidDataException("ground_plane");var a=p.EnumerateArray().Select(Number).ToArray();double length=a[0]*a[0]+a[1]*a[1]+a[2]*a[2];if(Math.Abs(length-1)>1e-5)throw new InvalidDataException("ground_plane_normal");return a;}).ToArray();
                sampler.Add(new(layer,min,max,default,default,default,ps));
            }
            else throw new InvalidDataException("ground_shape_kind");
        }
        return sampler;
    }
    private void Add(Surface s)
    {
        if(++SurfaceCount>100000)throw new InvalidDataException("ground_surface_budget");
        int x0=(int)Math.Floor((s.Min.X-Epsilon)/Cell),x1=(int)Math.Floor((s.Max.X+Epsilon)/Cell),z0=(int)Math.Floor((s.Min.Z-Epsilon)/Cell),z1=(int)Math.Floor((s.Max.Z+Epsilon)/Cell);
        long count=(long)(x1-x0+1)*(z1-z0+1);if(count>2000000||_entries+count>2000000)throw new InvalidDataException("ground_grid_budget");_entries+=(int)count;
        for(int x=x0;x<=x1;x++)for(int z=z0;z<=z1;z++){if(!_grid.TryGetValue((x,z),out var list))_grid[(x,z)]=list=new();list.Add(s);}
    }
    /// <summary>Returns original source collider Y without the character's +0.29 compensation.
    /// A miss leaves sourceY equal to the unmodified network Y.</summary>
    public bool TrySampleActorGround(Vec3 networkPosition,out float sourceY)
    {
        sourceY=networkPosition.Y;if(!networkPosition.IsFinite||Math.Abs(networkPosition.X)>Limit||Math.Abs(networkPosition.Y)>Limit||Math.Abs(networkPosition.Z)>Limit)return false;
        if(!TryRaycastDownCore(networkPosition.X,(double)networkPosition.Y+1,networkPosition.Z,10,GroundMask,out float hitY))return false;
        sourceY=hitY;return true;
    }
    /// <summary>Read-only query in original Unity XYZ. No .29 presentation offset or Z reflection.
    /// Only layers present in this verified ground export are supported; other masks fail explicitly.
    /// Positive infinity is allowed for the second PlayerController ground ray.</summary>
    public bool TryRaycastDown(Vec3 origin,float maximumDistance,int layerMask,out Vec3 hit)
    {
        if(!origin.IsFinite||Math.Abs(origin.X)>Limit||Math.Abs(origin.Y)>Limit||Math.Abs(origin.Z)>Limit||
            float.IsNaN(maximumDistance)||maximumDistance<0)
            throw new InvalidDataException("ground_ray_domain");
        if((layerMask&~GroundMask)!=0)throw new InvalidDataException("ground_ray_unavailable_layers");
        hit=origin;
        if(!TryRaycastDownCore(origin.X,origin.Y,origin.Z,maximumDistance,layerMask,out float y))return false;
        hit=new(origin.X,y,origin.Z);return true;
    }
    private bool TryRaycastDownCore(double x,double origin,double z,double maximumDistance,int layerMask,out float sourceY)
    {
        sourceY=(float)origin;
        double best=double.PositiveInfinity;
        if(!_grid.TryGetValue(((int)Math.Floor(x/Cell),(int)Math.Floor(z/Cell)),out var surfaces))return false;
        foreach(var s in surfaces)
        {
            if((layerMask&(1<<s.Layer))==0)continue;
            if(x<s.Min.X-Epsilon||x>s.Max.X+Epsilon||z<s.Min.Z-Epsilon||z>s.Max.Z+Epsilon||s.Min.Y>origin+Epsilon||s.Max.Y<origin-maximumDistance-Epsilon)continue;
            double t;
            if(s.Planes is null)
            {
                var a=s.A;var b=s.B;var c=s.C;double det=(b.Z-c.Z)*(a.X-c.X)+(c.X-b.X)*(a.Z-c.Z);
                double u=((b.Z-c.Z)*(x-c.X)+(c.X-b.X)*(z-c.Z))/det,v=((c.Z-a.Z)*(x-c.X)+(a.X-c.X)*(z-c.Z))/det;
                if(u< -Epsilon||v< -Epsilon||u+v>1+Epsilon)continue;t=origin-(u*a.Y+v*b.Y+(1-u-v)*c.Y);
            }
            else
            {
                double enter=double.NegativeInfinity,leave=double.PositiveInfinity,maxDistance=double.NegativeInfinity;bool rejected=false;
                foreach(var p in s.Planes)
                {
                    double distance=p[0]*x+p[1]*origin+p[2]*z+p[3],denominator=-p[1];maxDistance=Math.Max(maxDistance,distance);
                    if(Math.Abs(denominator)<1e-12){if(distance>Epsilon){rejected=true;break;}continue;}
                    double planeT=-distance/denominator;if(denominator<0)enter=Math.Max(enter,planeT);else leave=Math.Min(leave,planeT);
                }
                // Unity raycasts do not report the containing collider when the origin is inside it.
                if(rejected||maxDistance< -Epsilon||enter>leave+Epsilon)continue;t=enter;
            }
            if(t>=-Epsilon&&t<=maximumDistance+Epsilon&&t<best)best=Math.Max(0,t);
        }
        if(!double.IsFinite(best))return false;sourceY=(float)(origin-best);return true;
    }
    public Vec3 ResolveActorPosition(Vec3 networkPosition)=>TrySampleActorGround(networkPosition,out float y)?new(networkPosition.X,y+.29f,networkPosition.Z):networkPosition;
}
