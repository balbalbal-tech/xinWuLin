using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Server;
/// <summary>Original exported road MeshCollider triangles. This is not claimed to decode Unity NavMeshData.</summary>
internal sealed class NavigationSurface
{
    private readonly List<(Vec3 A,Vec3 B,Vec3 C)> _triangles=[];
    private readonly Dictionary<int,Dictionary<int,Vec3>> _neighbors=[];
    public static NavigationSurface Load(string path)
    {
        using var doc=JsonDocument.Parse(File.ReadAllBytes(path));var nav=doc.RootElement.GetProperty("navigation");
        float[] vertices=nav.GetProperty("vertices").EnumerateArray().Select(x=>x.GetSingle()).ToArray();
        int[] indices=nav.GetProperty("indices").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
        if(vertices.Length%2!=0||indices.Length%3!=0||vertices.Length>1000000||indices.Length>1000000||vertices.Any(x=>!float.IsFinite(x)))throw new InvalidDataException("invalid_navigation");
        var result=new NavigationSurface();
        Vec3 V(int i){if(i<0||i*2+1>=vertices.Length)throw new InvalidDataException("invalid_navigation_index");return new(vertices[i*2],0,vertices[i*2+1]);}
        for(int i=0;i<indices.Length;i+=3){var a=V(indices[i]);var b=V(indices[i+1]);var c=V(indices[i+2]);if(MathF.Abs(Cross(a,b,c))>0.00001f)result._triangles.Add((a,b,c));}
        if(result._triangles.Count==0)throw new InvalidDataException("empty_navigation");result.BuildAdjacency();return result;
    }
    private void BuildAdjacency()
    {
        var edges=new Dictionary<string,List<(int Triangle,Vec3 Midpoint)>>();
        static string Key(Vec3 p)=>$"{Math.Round(p.X*10000):0}:{Math.Round(p.Z*10000):0}";
        for(int i=0;i<_triangles.Count;i++)
        {
            _neighbors[i]=[];var(a,b,c)=_triangles[i];
            foreach(var(u,v)in new[]{(a,b),(b,c),(c,a)})
            {
                string ku=Key(u),kv=Key(v);string edge=string.CompareOrdinal(ku,kv)<0?ku+"/"+kv:kv+"/"+ku;
                if(!edges.TryGetValue(edge,out var list))edges[edge]=list=[];
                list.Add((i,new((u.X+v.X)/2,0,(u.Z+v.Z)/2)));
            }
        }
        foreach(var edge in edges.Values)foreach(var a in edge)foreach(var b in edge)if(a.Triangle!=b.Triangle)_neighbors[a.Triangle][b.Triangle]=a.Midpoint;
    }
    public List<Vec3>? FindPath(Vec3 from,Vec3 to)
    {
        if(ContainsSegment(from,to))return [to];
        var starts=Enumerable.Range(0,_triangles.Count).Where(i=>InTriangle(from,i)).ToHashSet();
        var ends=Enumerable.Range(0,_triangles.Count).Where(i=>InTriangle(to,i)).ToHashSet();
        if(starts.Count==0||ends.Count==0)return null;
        var open=new PriorityQueue<int,float>();var cost=new Dictionary<int,float>();var parent=new Dictionary<int,int>();var closed=new HashSet<int>();
        foreach(int i in starts){cost[i]=0;open.Enqueue(i,Vec3.Distance(Center(i),to));}
        int found=-1;
        while(open.TryDequeue(out int current,out _))
        {
            if(!closed.Add(current))continue;if(ends.Contains(current)){found=current;break;}
            foreach(int next in _neighbors[current].Keys)
            {
                float candidate=cost[current]+Vec3.Distance(Center(current),Center(next));
                if(candidate>=cost.GetValueOrDefault(next,float.MaxValue))continue;
                cost[next]=candidate;parent[next]=current;open.Enqueue(next,candidate+Vec3.Distance(Center(next),to));
            }
        }
        if(found<0)return null;
        var route=new List<int>{found};while(parent.TryGetValue(route[^1],out int previous))route.Add(previous);route.Reverse();
        var points=new List<Vec3>();for(int i=0;i+1<route.Count;i++)points.Add(_neighbors[route[i]][route[i+1]] with{Y=from.Y});points.Add(to);
        // Mid-edge portals lie inside their adjacent convex triangles. Greedy visibility
        // smoothing preserves walkability while avoiding a visibly jagged centroid path.
        var simplified=new List<Vec3>();Vec3 anchor=from;int at=0;
        while(at<points.Count)
        {
            int far=points.Count-1;while(far>at&&!ContainsSegment(anchor,points[far]))far--;
            if(!ContainsSegment(anchor,points[far]))return null;
            anchor=points[far];simplified.Add(anchor);at=far+1;
        }
        return simplified;
    }
    public List<Vec3> SampleSpawnPoints(Vec3 origin,int count,float minDistance,float maxDistance)
    {
        if(count<=0)return [];
        var candidates=Enumerable.Range(0,_triangles.Count).Select(Center).Select(p=>p with{Y=origin.Y}).Where(p=>Vec3.Distance(p,origin)>=minDistance).OrderBy(p=>Vec3.Distance(p,origin)).ToList();
        var chosen=new List<Vec3>();
        foreach(var p in candidates.Where(p=>Vec3.Distance(p,origin)<=maxDistance).Concat(candidates.Where(p=>Vec3.Distance(p,origin)>maxDistance)))
        {
            if(chosen.Any(q=>Vec3.Distance(p,q)<4)||FindPath(origin,p)==null)continue;chosen.Add(p);if(chosen.Count>=count)break;
        }
        return chosen;
    }
    private Vec3 Center(int i){var(a,b,c)=_triangles[i];return new((a.X+b.X+c.X)/3,0,(a.Z+b.Z+c.Z)/3);}
    private bool InTriangle(Vec3 p,int i)
    {
        var(a,b,c)=_triangles[i];float d1=Cross(p,a,b),d2=Cross(p,b,c),d3=Cross(p,c,a);
        return !((d1< -0.001f||d2< -0.001f||d3< -0.001f)&&(d1>0.001f||d2>0.001f||d3>0.001f));
    }
    public bool Contains(float x,float z)
    {
        var p=new Vec3(x,0,z);
        foreach(var(a,b,c)in _triangles)
        {
            float d1=Cross(p,a,b),d2=Cross(p,b,c),d3=Cross(p,c,a);
            if(!((d1< -0.001f||d2< -0.001f||d3< -0.001f)&&(d1>0.001f||d2>0.001f||d3>0.001f)))return true;
        }
        return false;
    }
    public Vec3 Closest(Vec3 p)
    {
        Vec3 best=p;float distance=float.MaxValue;
        foreach(var(a,b,c)in _triangles)
        foreach(var point in new[]{ClosestEdge(p,a,b),ClosestEdge(p,b,c),ClosestEdge(p,c,a)})
        {float d=Vec3.Distance(p,point);if(d<distance){distance=d;best=point;}}
        return best with{Y=p.Y};
    }
    public bool ContainsSegment(Vec3 from,Vec3 to)
    {
        // Clip the segment against every triangle and union its covered intervals.
        // Checking only destination points would allow skipping narrow holes between ticks.
        if(Vec3.Distance(from,to)<0.00001f)return Contains(to.X,to.Z);
        var intervals=new List<(float Start,float End)>();
        foreach(var(a,b,c)in _triangles)
        {
            float orientation=MathF.Sign(Cross(a,b,c));float start=0,end=1;bool inside=true;
            foreach(var(u,v)in new[]{(a,b),(b,c),(c,a)})
            {
                float atStart=orientation*Cross(u,v,from),atEnd=orientation*Cross(u,v,to),slope=atEnd-atStart;
                const float epsilon=0.00001f;
                if(MathF.Abs(slope)<epsilon){if(atStart< -epsilon){inside=false;break;}continue;}
                float crossing=(-epsilon-atStart)/slope;if(slope>0)start=Math.Max(start,crossing);else end=Math.Min(end,crossing);
                if(start>end){inside=false;break;}
            }
            if(inside&&start<=end&&end>=0&&start<=1)intervals.Add((Math.Max(0,start),Math.Min(1,end)));
        }
        float covered=0;foreach(var interval in intervals.OrderBy(x=>x.Start)){if(interval.Start>covered+0.0001f)return false;covered=Math.Max(covered,interval.End);if(covered>=0.9999f)return true;}return false;
    }
    private static Vec3 ClosestEdge(Vec3 p,Vec3 a,Vec3 b)
    {
        float dx=b.X-a.X,dz=b.Z-a.Z,den=dx*dx+dz*dz;float t=den<0.00001f?0:Math.Clamp(((p.X-a.X)*dx+(p.Z-a.Z)*dz)/den,0,1);
        return new(a.X+t*dx,p.Y,a.Z+t*dz);
    }
    private static float Cross(Vec3 a,Vec3 b,Vec3 c)=>(a.X-c.X)*(b.Z-c.Z)-(b.X-c.X)*(a.Z-c.Z);
}
