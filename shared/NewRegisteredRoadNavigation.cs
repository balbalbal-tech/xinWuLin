using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.Experimental.SourceRoad;

/// <summary>Explicit NEW point-agent rules over registry-pinned original road triangles.
/// Not NavigationMesh, not an original bake, and not a production admission decision.</summary>
public sealed class NewRegisteredRoadNavigation
{
    public const string Kind="NEW-source-road-point-navigation-v1";
    public const string Rule="NEW-point-agent-on-source-road-v1";
    private const double Epsilon=1e-10,MaximumHeightSpan=1e-6,MaximumSlopeDegrees=1;
    public SourceRoadPin? Identity {get;private set;}
    public int ClientMapId=>Identity?.ClientMapId??0;
    public string ResourceName=>Identity?.ResourceName??"TEST_FIXTURE_ONLY";
    public bool IsOriginalNativeNavMesh=>false;
    public bool ExperimentalPointPolicySupported=>true;
    public string ProductionAdmission=>"pending-root-render-and-complete-server-client-validation";
    public double SupportedAgentRadius=>0;
    public int TriangleCount=>_triangles.Length;
    public int ComponentCount {get;}
    public int BoundaryEdgeCount=>_boundary.Count;
    public RoadPoint EntryCandidate {get; private set;}
    private readonly RoadPoint[] _vertices,_centers;
    private readonly int[][] _triangles;
    private readonly List<(int To,RoadPoint Portal)>[] _links;
    private readonly List<(RoadPoint A,RoadPoint B)> _boundary=[];
    private readonly int[] _components;
    private readonly double[] _minX,_maxX,_minZ,_maxZ;

    public readonly record struct RoadPoint(double X,double Y,double Z)
    {
        public bool IsFinite=>double.IsFinite(X)&&double.IsFinite(Y)&&double.IsFinite(Z);
    }
    private static InvalidDataException Error(string message)=>new("NEW-road:"+message);
    private static void Require(bool ok,string reason){if(!ok)throw Error(reason);}
    private static bool Valid(double x,double z)=>double.IsFinite(x)&&double.IsFinite(z)&&Math.Abs(x)<=100000&&Math.Abs(z)<=100000;
    private static double Cross(RoadPoint a,RoadPoint b,RoadPoint p)=>(b.X-a.X)*(p.Z-a.Z)-(b.Z-a.Z)*(p.X-a.X);
    private static double Distance(RoadPoint a,RoadPoint b)=>Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z));
    private static RoadPoint Mix(RoadPoint a,RoadPoint b,double t)=>new(a.X+(b.X-a.X)*t,a.Y+(b.Y-a.Y)*t,a.Z+(b.Z-a.Z)*t);
    private static void PointPolicy(double radius,bool requireHeightClearance)
    {
        if(!double.IsFinite(radius)||radius<0)throw new ArgumentOutOfRangeException(nameof(radius));
        if(radius!=0||requireHeightClearance)throw new NotSupportedException("NEW point-agent only: positive radius and height clearance are not verified.");
    }

    private static void RejectDuplicateProperties(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object){var keys=new HashSet<string>(StringComparer.Ordinal);foreach(var p in value.EnumerateObject()){Require(keys.Add(p.Name),"duplicate_json_property");RejectDuplicateProperties(p.Value);}}
        else if(value.ValueKind==JsonValueKind.Array)foreach(var x in value.EnumerateArray())RejectDuplicateProperties(x);
    }
    public static NewRegisteredRoadNavigation LoadRegisteredCandidate(int expectedClientMapId,string path)
    {
        _=SourceRoadRegistry.Require(expectedClientMapId);
        using var stream=File.OpenRead(path);Require(stream.Length>0&&stream.Length<=2*1024*1024,"payload_budget");
        long capturedLength=stream.Length;byte[] payload=new byte[(int)capturedLength];
        try{stream.ReadExactly(payload);}catch(EndOfStreamException){throw Error("payload_changed");}
        Require(stream.ReadByte()==-1,"payload_changed");return LoadRegisteredCandidate(expectedClientMapId,(ReadOnlyMemory<byte>)payload);
    }
    /// <summary>Budget then owned clone. Hash a caller-owned single read snapshot; do not mutate its buffer concurrently.</summary>
    public static NewRegisteredRoadNavigation LoadRegisteredCandidate(int expectedClientMapId,ReadOnlyMemory<byte> snapshot)
    {
        var pin=SourceRoadRegistry.Require(expectedClientMapId);Require(snapshot.Length>0&&snapshot.Length<=2*1024*1024,"payload_budget");byte[] payload=snapshot.ToArray();
        using var doc=JsonDocument.Parse(payload,new JsonDocumentOptions{MaxDepth=32});var root=doc.RootElement;RejectDuplicateProperties(root);
        Require(root.GetProperty("schemaVersion").GetInt32()==1&&root.GetProperty("artifactKind").GetString()==Kind,"schema_or_kind");
        Require(root.GetProperty("clientMapId").GetInt32()==pin.ClientMapId&&root.GetProperty("resourceName").GetString()==pin.ResourceName,"registered_map_identity");
        Require(!root.TryGetProperty("navigation",out _)&&!root.TryGetProperty("kind",out _),"native_schema_forbidden");
        var source=root.GetProperty("source");
        Require(source.GetProperty("revision").GetString()==pin.Revision&&source.GetProperty("scene").GetProperty("sha256").GetString()==pin.SceneSha256,"scene_identity");
        Require(source.GetProperty("mesh").GetProperty("sha256").GetString()==pin.MeshSha256&&source.GetProperty("meshMeta").GetProperty("sha256").GetString()==pin.MeshMetaSha256,"mesh_and_meta_identity");
        Require(source.GetProperty("meshGuid").GetString()==pin.MeshGuid&&source.GetProperty("colliderFileId").GetInt32()==pin.ColliderFileId&&source.GetProperty("gameObjectFileId").GetInt32()==pin.GameObjectFileId,"collider_identity");
        Require(source.GetProperty("layer").GetInt32()==28&&source.GetProperty("tag").GetString()=="RoadCol"&&source.GetProperty("enabled").GetBoolean()&&!source.GetProperty("trigger").GetBoolean()&&!source.GetProperty("convex").GetBoolean(),"explicit_road_state");
        var chain=source.GetProperty("activeParentChain").EnumerateArray().ToArray();
        Require(chain.Length>0&&chain.All(p=>p.GetProperty("activeSelf").GetBoolean())&&string.Join(",",chain.Select(p=>p.GetProperty("transformFileId").GetInt32()))==pin.AncestorTransformIds&&string.Join(",",chain.Select(p=>p.GetProperty("gameObjectFileId").GetInt32()))==pin.AncestorGameObjectIds,"exact_active_ancestry");
        Require(source.GetProperty("originalNativeNavMeshGuid").GetString()==pin.OriginalMissingNativeGuid&&!source.GetProperty("originalNativeNavMeshRecovered").GetBoolean()&&!source.GetProperty("sceneSettingsAreVerifiedBakeParameters").GetBoolean(),"native_source_claim_forbidden");
        var matrix=source.GetProperty("worldMatrix3x4");Require(matrix.GetArrayLength()==12,"world_matrix_length");using(var bytes=new MemoryStream()){using(var w=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true)){foreach(var item in matrix.EnumerateArray()){double x=item.GetDouble();Require(double.IsFinite(x),"world_matrix_finite");w.Write(x);}}Require(Convert.ToHexString(SHA256.HashData(bytes.ToArray())).ToLowerInvariant()==pin.WorldMatrixSha256,"world_matrix_identity");}
        var policy=root.GetProperty("policy");Require(policy.GetProperty("id").GetString()==Rule&&policy.GetProperty("agentRadius").GetDouble()==0&&!policy.GetProperty("heightClearanceVerified").GetBoolean()&&!policy.GetProperty("originalNativeEquivalent").GetBoolean(),"point_policy_required");
        Require(policy.GetProperty("maximumAcceptedHeightSpan").GetDouble()==MaximumHeightSpan&&policy.GetProperty("maximumAcceptedSlopeDegrees").GetDouble()==MaximumSlopeDegrees,"unsupported_geometry_policy");
        Require(policy.GetProperty("productionAdmission").GetString()=="pending-root-render-and-complete-server-client-validation","external_admission_gate_required");
        Require(root.GetProperty("obstacleEvidence").GetProperty("staticInventory").GetProperty("unknownObstacleRecords").GetArrayLength()==0,"unknown_static_obstacles");
        var geometry=root.GetProperty("geometry");var vv=geometry.GetProperty("verticesUnityXYZ");var ii=geometry.GetProperty("triangleIndices");Require(vv.GetArrayLength()==pin.VertexCount*3&&ii.GetArrayLength()==pin.TriangleCount*3,"pinned_geometry_counts");
        var vertices=new RoadPoint[pin.VertexCount];var indices=new int[pin.TriangleCount*3];using var buffer=new MemoryStream();using(var writer=new BinaryWriter(buffer,System.Text.Encoding.UTF8,true)){
            for(int i=0;i<vertices.Length;i++){var p=new RoadPoint(vv[i*3].GetDouble(),vv[i*3+1].GetDouble(),vv[i*3+2].GetDouble());vertices[i]=p;writer.Write(p.X);writer.Write(p.Y);writer.Write(p.Z);}
            for(int i=0;i<indices.Length;i++){indices[i]=ii[i].GetInt32();writer.Write(indices[i]);}
        }
        string hash=Convert.ToHexString(SHA256.HashData(buffer.ToArray())).ToLowerInvariant();Require(hash==pin.GeometrySha256&&geometry.GetProperty("sha256Float64LEThenInt32LE").GetString()==hash,"pinned_world_geometry_hash");
        var result=new NewRegisteredRoadNavigation(vertices,indices){Identity=pin};var entry=root.GetProperty("entryCandidate");Require(entry.GetProperty("classification").GetString()=="NEW-max-triangle-inradius-entry-v1-not-original-spawn"&&!entry.GetProperty("productionConfigured").GetBoolean(),"entry_is_NEW_only");
        var ep=entry.GetProperty("xyz");var point=new RoadPoint(ep[0].GetDouble(),ep[1].GetDouble(),ep[2].GetDouble());Require(result.TryGetHeight(point.X,point.Z,out double y)&&Math.Abs(point.Y-y)<=Epsilon,"entry_outside_source_surface");result.EntryCandidate=point;return result;
    }

    // Internal only: synthetic validation fixtures do not weaken the public explicit-registry loader.
#if SOURCE_ROAD_TEST_FIXTURES
    internal static NewRegisteredRoadNavigation CreateFixture(RoadPoint[] vertices,int[] indices)=>new(vertices,indices);
#endif
    private NewRegisteredRoadNavigation(RoadPoint[] vertices,int[] indices)
    {
        Require(vertices.Length>=3&&vertices.Length<=1000&&indices.Length>0&&indices.Length%3==0&&indices.Length<=3000,"geometry_budget");
        Require(vertices.All(p=>p.IsFinite&&Valid(p.X,p.Z)&&Math.Abs(p.Y)<=100000),"nonfinite_or_out_of_bounds");
        Require(vertices.Distinct().Count()==vertices.Length,"duplicate_coordinate_vertices_not_stitched");
        Require(vertices.Max(p=>p.Y)-vertices.Min(p=>p.Y)<=MaximumHeightSpan,"multilayer_or_height_span_refused");
        Require(indices.All(i=>i>=0&&i<vertices.Length),"index_bounds");
        _vertices=(RoadPoint[])vertices.Clone();_triangles=Enumerable.Range(0,indices.Length/3).Select(i=>indices.Skip(i*3).Take(3).ToArray()).ToArray();
        int count=TriangleCount;_centers=new RoadPoint[count];_links=Enumerable.Range(0,count).Select(_=>new List<(int,RoadPoint)>()).ToArray();_components=new int[count];
        _minX=new double[count];_maxX=new double[count];_minZ=new double[count];_maxZ=new double[count];
        var edges=new Dictionary<(int,int),List<int>>();
        for(int i=0;i<count;i++){
            var p=Points(i);var a=p[0];var b=p[1];var c=p[2];double upward=-Cross(a,b,c);
            Require(upward>1e-12,"degenerate_or_downward_triangle");
            double nx=(b.Y-a.Y)*(c.Z-a.Z)-(b.Z-a.Z)*(c.Y-a.Y),nz=(b.X-a.X)*(c.Y-a.Y)-(b.Y-a.Y)*(c.X-a.X);
            Require(Math.Atan2(Math.Sqrt(nx*nx+nz*nz),upward)*180/Math.PI<=MaximumSlopeDegrees,"slope_not_supported");
            _centers[i]=new(p.Average(v=>v.X),p.Average(v=>v.Y),p.Average(v=>v.Z));_minX[i]=p.Min(v=>v.X);_maxX[i]=p.Max(v=>v.X);_minZ[i]=p.Min(v=>v.Z);_maxZ[i]=p.Max(v=>v.Z);
            for(int j=0;j<3;j++){int u=_triangles[i][j],v=_triangles[i][(j+1)%3];var edge=u<v?(u,v):(v,u);if(!edges.TryGetValue(edge,out var list))edges[edge]=list=[];list.Add(i);Require(list.Count<=2,"nonmanifold_edge");}
        }
        for(int i=0;i<count;i++)for(int j=i+1;j<count;j++){
            if(_maxX[i]<=_minX[j]||_maxX[j]<=_minX[i]||_maxZ[i]<=_minZ[j]||_maxZ[j]<=_minZ[i])continue;
            Require(OverlapArea(Points(i),Points(j))<=1e-8,"overlapping_surfaces");
        }
        foreach(var (edge,list) in edges){var a=_vertices[edge.Item1];var b=_vertices[edge.Item2];if(list.Count==1){_boundary.Add((a,b));continue;}var mid=Mix(a,b,.5);_links[list[0]].Add((list[1],mid));_links[list[1]].Add((list[0],mid));}
        Array.Fill(_components,-1);int component=0;
        for(int i=0;i<count;i++){if(_components[i]>=0)continue;var queue=new Queue<int>();queue.Enqueue(i);_components[i]=component;while(queue.TryDequeue(out int at))foreach(var link in _links[at])if(_components[link.To]<0){_components[link.To]=component;queue.Enqueue(link.To);}component++;}
        ComponentCount=component;
    }
    private RoadPoint[] Points(int triangle)=>_triangles[triangle].Select(i=>_vertices[i]).ToArray();
    private static double OverlapArea(RoadPoint[] subject,RoadPoint[] clip)
    {
        var polygon=subject.ToList();
        for(int i=0;i<3&&polygon.Count>0;i++){
            var a=clip[i];var b=clip[(i+1)%3];var output=new List<RoadPoint>();var previous=polygon[^1];double before=-Cross(a,b,previous);
            foreach(var current in polygon){double after=-Cross(a,b,current);if((after>=0)!=(before>=0))output.Add(Mix(previous,current,before/(before-after)));if(after>=0)output.Add(current);previous=current;before=after;}polygon=output;
        }
        double area=0;for(int i=0;i<polygon.Count;i++)area+=polygon[i].X*polygon[(i+1)%polygon.Count].Z-polygon[i].Z*polygon[(i+1)%polygon.Count].X;return Math.Abs(area)*.5;
    }
    private bool Inside(RoadPoint point,int triangle)
    {
        if(point.X<_minX[triangle]-Epsilon||point.X>_maxX[triangle]+Epsilon||point.Z<_minZ[triangle]-Epsilon||point.Z>_maxZ[triangle]+Epsilon)return false;
        var ids=_triangles[triangle];for(int i=0;i<3;i++){var a=_vertices[ids[i]];var b=_vertices[ids[(i+1)%3]];if(Cross(a,b,point)>Epsilon*Distance(a,b))return false;}return true;
    }
    private int[] Containing(RoadPoint point)=>Enumerable.Range(0,TriangleCount).Where(i=>Inside(point,i)).ToArray();
    public bool Contains(double x,double z,double agentRadius=0,bool requireHeightClearance=false)
    {
        PointPolicy(agentRadius,requireHeightClearance);return Valid(x,z)&&Containing(new(x,0,z)).Length>0;
    }
    public bool TryGetHeight(double x,double z,out double y)
    {
        y=0;if(!Valid(x,z))return false;var point=new RoadPoint(x,0,z);bool found=false;
        foreach(int i in Containing(point)){
            var p=Points(i);double den=Cross(p[0],p[1],p[2]);double a=Cross(p[1],p[2],point)/den,b=Cross(p[2],p[0],point)/den,c=1-a-b;
            double value=a*p[0].Y+b*p[1].Y+c*p[2].Y;if(found&&Math.Abs(y-value)>1e-8)return false;y=value;found=true;
        }
        return found;
    }
    public bool ContainsSegment(double fromX,double fromZ,double toX,double toZ,double agentRadius=0,bool requireHeightClearance=false)
    {
        PointPolicy(agentRadius,requireHeightClearance);if(!Valid(fromX,fromZ)||!Valid(toX,toZ))return false;
        var a=new RoadPoint(fromX,0,fromZ);var b=new RoadPoint(toX,0,toZ);var starts=Containing(a);var ends=Containing(b);if(starts.Length==0||ends.Length==0)return false;
        if(Distance(a,b)<=Epsilon)return true;
        var common=starts.Select(i=>_components[i]).Intersect(ends.Select(i=>_components[i]));
        foreach(int component in common){
            var intervals=new List<(double Lo,double Hi)>();
            for(int i=0;i<TriangleCount;i++){
                if(_components[i]!=component||Math.Max(fromX,toX)<_minX[i]-Epsilon||Math.Min(fromX,toX)>_maxX[i]+Epsilon||Math.Max(fromZ,toZ)<_minZ[i]-Epsilon||Math.Min(fromZ,toZ)>_maxZ[i]+Epsilon)continue;
                double lo=0,hi=1;var ids=_triangles[i];
                for(int j=0;j<3&&lo<=hi;j++){
                    var u=_vertices[ids[j]];var v=_vertices[ids[(j+1)%3]];double start=-Cross(u,v,a),end=-Cross(u,v,b),slope=end-start,epsilon=Epsilon*Distance(u,v);
                    if(Math.Abs(slope)<1e-18){if(start< -epsilon)lo=2;continue;}double hit=(-epsilon-start)/slope;if(slope>0)lo=Math.Max(lo,hit);else hi=Math.Min(hi,hit);
                }
                if(lo<=hi&&hi>=0&&lo<=1)intervals.Add((Math.Max(0,lo),Math.Min(1,hi)));
            }
            double covered=0;foreach(var interval in intervals.OrderBy(x=>x.Lo)){if(interval.Lo>covered+1e-12)break;covered=Math.Max(covered,interval.Hi);if(covered>=1)return true;}
        }
        return false;
    }
    /// <summary>Returns from/to plus safe shared-edge detour waypoints, or null. No snapping/clamping, no invented links.</summary>
    public RoadPoint[]? FindPath(double fromX,double fromZ,double toX,double toZ,double agentRadius=0,bool requireHeightClearance=false)
    {
        PointPolicy(agentRadius,requireHeightClearance);
        if(!TryGetHeight(fromX,fromZ,out double fromY)||!TryGetHeight(toX,toZ,out double toY))return null;
        var from=new RoadPoint(fromX,fromY,fromZ);var to=new RoadPoint(toX,toY,toZ);
        if(ContainsSegment(fromX,fromZ,toX,toZ))return [from,to];
        var starts=Containing(from);var ends=Containing(to).ToHashSet();if(!starts.Any(s=>ends.Any(t=>_components[s]==_components[t])))return null;
        var queue=new PriorityQueue<int,double>();var cost=new Dictionary<int,double>();var previous=new Dictionary<int,(int From,RoadPoint Portal)>();var closed=new HashSet<int>();
        foreach(int i in starts){cost[i]=0;queue.Enqueue(i,Distance(_centers[i],to));}
        int found=-1;while(queue.TryDequeue(out int at,out _)){
            if(!closed.Add(at))continue;if(ends.Contains(at)){found=at;break;}if(closed.Count>TriangleCount)return null;
            foreach(var link in _links[at]){double next=cost[at]+Distance(_centers[at],_centers[link.To]);if(cost.TryGetValue(link.To,out double old)&&old<=next)continue;cost[link.To]=next;previous[link.To]=(at,link.Portal);queue.Enqueue(link.To,next+Distance(_centers[link.To],to));}
        }
        if(found<0)return null;var portals=new List<RoadPoint>();int current=found;
        while(previous.TryGetValue(current,out var parent)){portals.Add(parent.Portal);current=parent.From;if(portals.Count>TriangleCount)return null;}
        portals.Reverse();var raw=new List<RoadPoint>{from};raw.AddRange(portals);raw.Add(to);
        // Visibility simplification only accepts an already covered same-component source segment.
        var result=new List<RoadPoint>{from};int anchor=0;
        while(anchor<raw.Count-1){int next=raw.Count-1;while(next>anchor+1&&!ContainsSegment(raw[anchor].X,raw[anchor].Z,raw[next].X,raw[next].Z))next--;if(!ContainsSegment(raw[anchor].X,raw[anchor].Z,raw[next].X,raw[next].Z))return null;result.Add(raw[next]);anchor=next;}
        return result.ToArray();
    }
    /// <summary>Validate a point-agent step and sample source Y at its endpoint; never clamp outside targets.
    /// Consumers must use this (or TryGetHeight) per movement step rather than flattening/interpolating waypoint Y.</summary>
    public bool TryResolvePointStep(double fromX,double fromZ,double toX,double toZ,out RoadPoint resolved,double agentRadius=0,bool requireHeightClearance=false)
    {
        resolved=default;PointPolicy(agentRadius,requireHeightClearance);
        if(!ContainsSegment(fromX,fromZ,toX,toZ)||!TryGetHeight(toX,toZ,out double y))return false;
        resolved=new(toX,y,toZ);return true;
    }
    /// <summary>XZ distance to original boundary only. Diagnostic, not support for finite-radius/height agents.</summary>
    public double? BoundaryDistanceDiagnostic(double x,double z)
    {
        if(!Contains(x,z))return null;var p=new RoadPoint(x,0,z);double result=double.PositiveInfinity;
        foreach(var (a,b) in _boundary){double dx=b.X-a.X,dz=b.Z-a.Z,den=dx*dx+dz*dz,t=Math.Clamp(((x-a.X)*dx+(z-a.Z)*dz)/den,0,1);result=Math.Min(result,Distance(p,Mix(a,b,t)));}return result;
    }
}
