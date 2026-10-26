using System.Text.Json;
using System.IO.Compression;
namespace Jianxia2.Shared;

/// <summary>Bounded 2D queries over source-native convex polygons and their portals.
/// Source coordinates remain Unity X/Z; no renderer depth enters collision.</summary>
public sealed class NavigationMesh
{
    private const double Epsilon = 0.0001; // physical world units; accommodates source float tile seams
    private const float CellSize = 8;
    private const int MaxPolygons = 100000, MaxVertices = 500000, MaxQueryNodes = 20000;
    private readonly Vec3[] _vertices;
    private readonly int[][] _polygons;
    private readonly Vec3[] _centers;
    private readonly List<(int To, Vec3 Point)>[] _links;
    private readonly Dictionary<(int X,int Z),List<int>> _grid = new();
    private readonly int[] _components;
    private int _minX=int.MaxValue,_minZ=int.MaxValue,_maxX=int.MinValue,_maxZ=int.MinValue;
    public int PolygonCount => _polygons.Length;
    public bool IsNative { get; }
    // Conservative full-disk proof within one actual convex source polygon.
    public bool ContainsDisk(float x,float z,double radius)
    {
        if(!float.IsFinite(x)||!float.IsFinite(z)||!double.IsFinite(radius)||radius<=0)return false;
        foreach(var polygon in _polygons)
        {
            double area=0;for(int i=0;i<polygon.Length;i++){var a=_vertices[polygon[i]];var b=_vertices[polygon[(i+1)%polygon.Length]];area+=(double)a.X*b.Z-(double)a.Z*b.X;}
            double sign=Math.Sign(area),distance=double.PositiveInfinity;
            for(int i=0;i<polygon.Length;i++){var a=_vertices[polygon[i]];var b=_vertices[polygon[(i+1)%polygon.Length]];double dx=(double)b.X-a.X,dz=(double)b.Z-a.Z,length=Math.Sqrt(dx*dx+dz*dz);if(length==0)continue;distance=Math.Min(distance,sign*(dx*(z-a.Z)-dz*(x-a.X))/length);}
            if(distance>=radius)return true;
        }
        return false;
    }

    public static NavigationMesh Load(string path)
    {
        using var doc=JsonDocument.Parse(ReadPayload(path));
        return FromJson(doc.RootElement.GetProperty("navigation"));
    }
    public static byte[] ReadPayload(string path)
    {
        using var input=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        return DecodePayload(ReadBoundedPayload(input),path.EndsWith(".gz",StringComparison.OrdinalIgnoreCase));
    }
    // One handle and one captured length; growth cannot drive an unbounded allocation.
    // This detects length changes, not same-length concurrent rewrites/atomic content identity.
    private static byte[] ReadBoundedPayload(Stream input)
    {
        long capturedLength=input.Length;
        if(capturedLength<0||capturedLength>64L*1024*1024)throw new InvalidDataException("navigation_payload_too_large");
        byte[] bytes=new byte[(int)capturedLength];
        try { input.ReadExactly(bytes); }
        catch(EndOfStreamException error) { throw new InvalidDataException("navigation_payload_changed",error); }
        if(input.ReadByte()!=-1)throw new InvalidDataException("navigation_payload_changed");
        return bytes;
    }
    public static byte[] DecodePayload(byte[] data,bool compressed)
    {
        const int limit=64*1024*1024;
        if(data.Length>limit)throw new InvalidDataException("navigation_payload_too_large");
        if(!compressed)return data;
        using var input=new MemoryStream(data,false);using var zip=new GZipStream(input,CompressionMode.Decompress);using var output=new MemoryStream();
        byte[] buffer=new byte[81920];int count;
        while((count=zip.Read(buffer))>0){if(output.Length+count>limit)throw new InvalidDataException("navigation_expansion_limit");output.Write(buffer,0,count);}
        return output.ToArray();
    }
    public static NavigationMesh FromJson(JsonElement nav) => new(nav);
    private NavigationMesh(JsonElement nav)
    {
        var raw=nav.GetProperty("vertices");
        if(raw.GetArrayLength()%2!=0||raw.GetArrayLength()==0||raw.GetArrayLength()>MaxVertices*2)throw new InvalidDataException("invalid_navigation_vertices");
        _vertices=new Vec3[raw.GetArrayLength()/2];
        for(int i=0;i<_vertices.Length;i++)
        {
            var p=new Vec3(raw[i*2].GetSingle(),0,raw[i*2+1].GetSingle());
            if(!p.IsFinite||Math.Abs(p.X)>100000||Math.Abs(p.Z)>100000)throw new InvalidDataException("invalid_navigation_coordinate");
            _vertices[i]=p;
        }
        IsNative=nav.TryGetProperty("kind",out var kind)&&kind.GetString()=="unity-native-navmesh-v16";
        var polys=new List<int[]>();
        if(IsNative)
        {
            var records=nav.GetProperty("polygons");if(records.GetArrayLength()>MaxPolygons)throw new InvalidDataException("navigation_polygon_limit");
            foreach(var p in records.EnumerateArray())
            {
                int[] ids=p.GetProperty("vertices").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
                if(ids.Length<3||ids.Length>6)throw new InvalidDataException("invalid_native_polygon");
                ValidateIndices(ids);polys.Add(ids);
            }
        }
        else
        {
            var ix=nav.GetProperty("indices");if(ix.GetArrayLength()%3!=0||ix.GetArrayLength()>MaxPolygons*3)throw new InvalidDataException("navigation_index_limit");
            for(int i=0;i<ix.GetArrayLength();i+=3)
            {
                int[] ids=[ix[i].GetInt32(),ix[i+1].GetInt32(),ix[i+2].GetInt32()];ValidateIndices(ids);
                if(Math.Abs(Cross(_vertices[ids[0]],_vertices[ids[1]],_vertices[ids[2]]))>1e-8)polys.Add(ids);
            }
        }
        if(polys.Count==0)throw new InvalidDataException("empty_navigation");
        _polygons=polys.ToArray();_centers=new Vec3[polys.Count];_links=new List<(int,Vec3)>[polys.Count];_components=new int[polys.Count];
        int entries=0;
        for(int i=0;i<polys.Count;i++)
        {
            _links[i]=new();var points=polys[i].Select(id=>_vertices[id]).ToArray();
            _centers[i]=new(points.Average(p=>p.X),0,points.Average(p=>p.Z));
            double area=0;for(int j=0;j<points.Length;j++)area+=Cross(default,points[j],points[(j+1)%points.Length]);
            if(Math.Abs(area)<1e-8)throw new InvalidDataException("degenerate_navigation_polygon");
            // Convexity is a source-format invariant and required by segment clipping.
            for(int j=0;j<points.Length;j++)if(Math.Sign(area)*Cross(points[j],points[(j+1)%points.Length],points[(j+2)%points.Length])< -1e-6)throw new InvalidDataException("nonconvex_navigation_polygon");
            int x0=Cell(points.Min(p=>p.X)),x1=Cell(points.Max(p=>p.X)),z0=Cell(points.Min(p=>p.Z)),z1=Cell(points.Max(p=>p.Z));
            long count=(long)(x1-x0+1)*(z1-z0+1);if(count>65536||(entries+=checked((int)count))>2000000)throw new InvalidDataException("navigation_spatial_limit");
            _minX=Math.Min(_minX,x0);_maxX=Math.Max(_maxX,x1);_minZ=Math.Min(_minZ,z0);_maxZ=Math.Max(_maxZ,z1);
            for(int x=x0;x<=x1;x++)for(int z=z0;z<=z1;z++){if(!_grid.TryGetValue((x,z),out var list))_grid[(x,z)]=list=new();list.Add(i);}
        }
        if(IsNative)
        {
            var ports=nav.GetProperty("portals");if(ports.GetArrayLength()>MaxPolygons*6)throw new InvalidDataException("navigation_portal_limit");
            foreach(var p in ports.EnumerateArray())
            {
                if(p.GetArrayLength()!=6)throw new InvalidDataException("invalid_navigation_portal");
                int a=p[0].GetInt32(),b=p[1].GetInt32();
                if(a<0||b<0||a>=polys.Count||b>=polys.Count||a==b)throw new InvalidDataException("invalid_portal_index");
                Vec3 midpoint=new((p[2].GetSingle()+p[4].GetSingle())*.5f,0,(p[3].GetSingle()+p[5].GetSingle())*.5f);
                if(!midpoint.IsFinite||!Inside(midpoint,a)||!Inside(midpoint,b))throw new InvalidDataException("portal_outside_polygons");
                Connect(a,b,midpoint);
            }
        }
        else BuildTriangleLinks();
        Array.Fill(_components,-1);int component=0;
        for(int i=0;i<polys.Count;i++)
        {
            if(_components[i]>=0)continue;var q=new Queue<int>();q.Enqueue(i);_components[i]=component;
            while(q.TryDequeue(out var at))foreach(var link in _links[at])if(_components[link.To]<0){_components[link.To]=component;q.Enqueue(link.To);}
            component++;
        }
    }
    private void ValidateIndices(int[] ids){foreach(int id in ids)if((uint)id>=(uint)_vertices.Length)throw new InvalidDataException("invalid_navigation_index");}
    private void Connect(int a,int b,Vec3 p){_links[a].Add((b,p));_links[b].Add((a,p));}
    private void BuildTriangleLinks()
    {
        var edges=new Dictionary<(long,long,long,long),List<(int,Vec3)>>();
        for(int i=0;i<_polygons.Length;i++)for(int j=0;j<_polygons[i].Length;j++)
        {
            Vec3 a=_vertices[_polygons[i][j]],b=_vertices[_polygons[i][(j+1)%_polygons[i].Length]];
            var u=((long)Math.Round(a.X*10000),(long)Math.Round(a.Z*10000));var v=((long)Math.Round(b.X*10000),(long)Math.Round(b.Z*10000));
            if(u.CompareTo(v)>0)(u,v)=(v,u);var key=(u.Item1,u.Item2,v.Item1,v.Item2);
            if(!edges.TryGetValue(key,out var list))edges[key]=list=new();
            if(list.Count>=8)throw new InvalidDataException("nonmanifold_navigation_edge");
            var mid=new Vec3((a.X+b.X)*.5f,0,(a.Z+b.Z)*.5f);foreach(var item in list)Connect(i,item.Item1,mid);list.Add((i,mid));
        }
    }
    private static bool Valid(Vec3 p)=>p.IsFinite&&Math.Abs(p.X)<=100000&&Math.Abs(p.Z)<=100000;
    private static int Cell(float p)=>(int)Math.Floor(p/CellSize);
    private IEnumerable<int> Candidates(Vec3 a,Vec3 b)
    {
        if(!Valid(a)||!Valid(b))yield break;
        int x0=Math.Max(_minX,Cell(Math.Min(a.X,b.X)-(float)Epsilon)),x1=Math.Min(_maxX,Cell(Math.Max(a.X,b.X)+(float)Epsilon));
        int z0=Math.Max(_minZ,Cell(Math.Min(a.Z,b.Z)-(float)Epsilon)),z1=Math.Min(_maxZ,Cell(Math.Max(a.Z,b.Z)+(float)Epsilon));
        if((long)(x1-x0+1)*(z1-z0+1)>1000000)yield break;
        var seen=new HashSet<int>();
        for(int x=x0;x<=x1;x++)for(int z=z0;z<=z1;z++)if(_grid.TryGetValue((x,z),out var list))foreach(int i in list)if(seen.Add(i))yield return i;
    }
    private bool Inside(Vec3 p,int poly)
    {
        bool positive=false,negative=false;var ids=_polygons[poly];
        for(int j=0;j<ids.Length;j++)
        {
            Vec3 a=_vertices[ids[j]],b=_vertices[ids[(j+1)%ids.Length]];double cross=Cross(a,b,p),eps=Epsilon*Length(a,b);
            positive|=cross>eps;negative|=cross< -eps;if(positive&&negative)return false;
        }
        return true;
    }
    public bool Contains(float x,float z)
    {
        var p=new Vec3(x,0,z);return Valid(p)&&Candidates(p,p).Any(i=>Inside(p,i));
    }
    public Vec3 Closest(Vec3 p)
    {
        if(!Valid(p))throw new ArgumentException("nonfinite point",nameof(p));
        if(Contains(p.X,p.Z))return p;
        Vec3 best=p;double distance=double.MaxValue;
        foreach(var ids in _polygons)for(int j=0;j<ids.Length;j++)
        {
            var q=ClosestEdge(p,_vertices[ids[j]],_vertices[ids[(j+1)%ids.Length]]);double d=DistanceSquared(p,q);
            if(d<distance){distance=d;best=q;}
        }
        return best;
    }
    public bool ContainsSegment(Vec3 from,Vec3 to)
    {
        if(!Valid(from)||!Valid(to))return false;
        double length=Length(from,to);if(length<1e-8)return Contains(to.X,to.Z);
        var intervals=new List<(double Start,double End)>();
        foreach(int poly in Candidates(from,to))
        {
            var ids=_polygons[poly];double area=0;for(int j=0;j<ids.Length;j++)area+=Cross(default,_vertices[ids[j]],_vertices[ids[(j+1)%ids.Length]]);
            double sign=Math.Sign(area),lo=0,hi=1;
            for(int j=0;j<ids.Length&&lo<=hi;j++)
            {
                Vec3 a=_vertices[ids[j]],b=_vertices[ids[(j+1)%ids.Length]];
                double start=sign*Cross(a,b,from),end=sign*Cross(a,b,to),slope=end-start,epsilon=Epsilon*Length(a,b);
                if(Math.Abs(slope)<1e-12){if(start< -epsilon)lo=2;continue;}
                double hit=(-epsilon-start)/slope;if(slope>0)lo=Math.Max(lo,hit);else hi=Math.Min(hi,hit);
            }
            if(lo<=hi&&hi>=0&&lo<=1)intervals.Add((Math.Max(0,lo),Math.Min(1,hi)));
        }
        intervals.Sort((a,b)=>a.Start.CompareTo(b.Start));double covered=0;
        foreach(var interval in intervals){if(interval.Start>covered+1e-9)return false;covered=Math.Max(covered,interval.End);if(covered>=1)return true;}
        return false;
    }
    public List<Vec3>? FindPath(Vec3 from,Vec3 to)
    {
        if(!Valid(from)||!Valid(to))return null;
        if(ContainsSegment(from,to))return [to];
        var starts=Candidates(from,from).Where(i=>Inside(from,i)).ToArray();var ends=Candidates(to,to).Where(i=>Inside(to,i)).ToHashSet();
        if(starts.Length==0||ends.Count==0||!starts.Any(s=>ends.Any(e=>_components[e]==_components[s])))return null;
        var open=new PriorityQueue<int,double>();var costs=new Dictionary<int,double>();var parent=new Dictionary<int,(int Previous,Vec3 Portal)>();var closed=new HashSet<int>();
        foreach(int i in starts){costs[i]=0;open.Enqueue(i,Length(_centers[i],to));}
        int found=-1;
        while(open.TryDequeue(out int current,out _))
        {
            if(!closed.Add(current))continue;if(closed.Count>MaxQueryNodes)return null;if(ends.Contains(current)){found=current;break;}
            foreach(var next in _links[current])
            {
                double candidate=costs[current]+Length(_centers[current],_centers[next.To]);
                if(candidate>=costs.GetValueOrDefault(next.To,double.MaxValue))continue;
                costs[next.To]=candidate;parent[next.To]=(current,next.Point);open.Enqueue(next.To,candidate+Length(_centers[next.To],to));
            }
        }
        if(found<0)return null;
        var points=new List<Vec3>{to};int node=found;
        while(parent.TryGetValue(node,out var step)){points.Add(step.Portal with{Y=from.Y});node=step.Previous;if(points.Count>MaxQueryNodes)return null;}
        points.Reverse();var result=new List<Vec3>();Vec3 anchor=from;int at=0;
        while(at<points.Count)
        {
            int far=Math.Min(points.Count-1,at+32);while(far>at&&!ContainsSegment(anchor,points[far]))far--;
            if(!ContainsSegment(anchor,points[far]))return null;anchor=points[far];result.Add(anchor);at=far+1;
        }
        return result;
    }
    // NEW API contract: XZ radius bounds are inclusive. Empty requests retain the
    // legacy no-op behavior; positive requests reject nonfinite/negative/reversed radii.
    // No feasible candidate returns an empty list; existing count/path/attempt budgets remain.
    public List<Vec3> SampleSpawnPoints(Vec3 origin,int count,float minDistance,float maxDistance)
    {
        if(count<=0)return [];if(count>1000)throw new ArgumentOutOfRangeException(nameof(count));
        if(!float.IsFinite(minDistance)||minDistance<0)throw new ArgumentOutOfRangeException(nameof(minDistance));
        if(!float.IsFinite(maxDistance)||maxDistance<0||maxDistance<minDistance)throw new ArgumentOutOfRangeException(nameof(maxDistance));
        var components=Candidates(origin,origin).Where(i=>Inside(origin,i)).Select(i=>_components[i]).ToHashSet();
        // Length already subtracts/multiplies in double; do not square float radii.
        var candidates=Enumerable.Range(0,_polygons.Length).Where(i=>components.Contains(_components[i])).Select(i=>_centers[i] with{Y=origin.Y})
            .Select(p=>(Point:p,Distance:Length(p,origin))).Where(p=>p.Distance>=minDistance&&p.Distance<=maxDistance)
            .OrderBy(p=>p.Distance).Select(p=>p.Point);
        var chosen=new List<Vec3>();int attempts=0;
        foreach(var p in candidates)
        {
            if(chosen.Any(q=>Length(p,q)<4))continue;if(++attempts>2048)break;if(FindPath(origin,p)==null)continue;
            chosen.Add(p);if(chosen.Count>=count)break;
        }
        return chosen;
    }
    private static Vec3 ClosestEdge(Vec3 p,Vec3 a,Vec3 b)
    {
        double dx=(double)b.X-a.X,dz=(double)b.Z-a.Z,den=dx*dx+dz*dz,t=den<1e-15?0:Math.Clamp((((double)p.X-a.X)*dx+((double)p.Z-a.Z)*dz)/den,0,1);
        return new((float)(a.X+t*dx),p.Y,(float)(a.Z+t*dz));
    }
    private static double Cross(Vec3 a,Vec3 b,Vec3 c)=>((double)b.X-a.X)*((double)c.Z-a.Z)-((double)b.Z-a.Z)*((double)c.X-a.X);
    private static double DistanceSquared(Vec3 a,Vec3 b)=>((double)a.X-b.X)*((double)a.X-b.X)+((double)a.Z-b.Z)*((double)a.Z-b.Z);
    private static double Length(Vec3 a,Vec3 b)=>Math.Sqrt(DistanceSquared(a,b));
}
