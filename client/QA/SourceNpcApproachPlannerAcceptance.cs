using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Text.Json;
using NavigationMesh=Jianxia2.Shared.NavigationMesh;
namespace Jianxia2.Client.QA;
internal static class SourceNpcApproachPlannerAcceptance
{
    internal static void Run(string nativeNavigationPath,Action<string> print)
    {
        int checks=0;void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);checks++;print("PASS NPC_RING "+label);}
        NavigationMesh Rect(float x0,float z0,float x1,float z1)
        {using var doc=JsonDocument.Parse(JsonSerializer.Serialize(new{kind="unity-native-navmesh-v16",vertices=new[]{x0,z0,x1,z0,x1,z1,x0,z1},polygons=new[]{new{vertices=new[]{0,1,2,3}}},portals=Array.Empty<int[]>()}));return NavigationMesh.FromJson(doc.RootElement);}
        void Valid(NavigationMesh nav,Vec3 from,Vec3 npc,Vec3 point,string label)
        {
            Check(point.IsFinite&&point.Y==0&&Vec3.Distance(point,npc)>.94f&&Vec3.Distance(point,npc)<.96f,label+"_keeps_contact_ring");
            Check(nav.ContainsSegment(point,npc),label+"_line_of_sight");
            var route=nav.FindPath(from,point);Check(route is{Count:>0}&&route[^1]==point,label+"_reachable_endpoint");
        }
        var open=Rect(-20,-20,20,20);var center=new Vec3();
        for(int i=0;i<16;i++)
        {
            float angle=i*MathF.PI/8;var from=new Vec3(4*MathF.Cos(angle),0,4*MathF.Sin(angle));
            Check(SourceNpcApproachPlanner.TryChoose(open,from,center,out var point),"open_direction_"+i);
            Valid(open,from,center,point,"open_direction_"+i);
            Check(Vec3.Distance(point,new(.95f*MathF.Cos(angle),0,.95f*MathF.Sin(angle)))<.0001f,"current_direction_preferred_"+i);
        }
        foreach(var invalid in new[]{new Vec3(float.NaN,0,1),new Vec3(1,0,float.PositiveInfinity),new Vec3(0,1,1),new Vec3(21,0,0),center})
            Check(!SourceNpcApproachPlanner.TryChoose(open,invalid,center,out _),"invalid_origin_or_zero_direction_rejected_"+invalid);
        Check(!SourceNpcApproachPlanner.TryChoose(open,new(4,0,0),new(float.NaN,0,0),out _),"nonfinite_npc_rejected");
        var narrow=Rect(-.2f,-2,.2f,2);var close=new Vec3(.15f,0,.05f);
        Check(SourceNpcApproachPlanner.TryChoose(narrow,close,center,out var alternate),"blocked_first_edge_uses_finite_alternative");
        Valid(narrow,close,center,alternate,"narrow_alternative");
        Check(Math.Abs(alternate.X)<.2f&&Math.Abs(alternate.Z)>.9f,"alternative_is_not_npc_center");
        Check(!SourceNpcApproachPlanner.TryChoose(Rect(-.2f,-.2f,.2f,.2f),close,center,out _),"all_edges_blocked_no_center_fallback");
        using var islands=JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[-5,-1,-3,-1,-3,1,-5,1,3,-1,5,-1,5,1,3,1],"polygons":[{"vertices":[0,1,2,3]},{"vertices":[4,5,6,7]}],"portals":[]} """);
        Check(!SourceNpcApproachPlanner.TryChoose(NavigationMesh.FromJson(islands.RootElement),new(-4,0,0),new(4,0,0),out _),"disconnected_route_rejected");
        var source=NavigationMesh.Load(nativeNavigationPath);
        Check(source.IsNative,"actual_source_native_navigation");var origin=new Vec3(125.55599975585938f,0,52.40060043334961f);
        foreach(var (key,npc) in new[]{("city-guard",new Vec3(101.875f,0,68.70130157470703f)),("weapons",new Vec3(54.6072998046875f,0,47.74769973754883f)),("yesou",new Vec3(74.41600036621094f,0,79.4822998046875f))})
        {
            Check(SourceNpcApproachPlanner.TryChoose(source,origin,npc,out var point),"source_route_"+key);
            Valid(source,origin,npc,point,"source_"+key);
            Check(SourceNpcApproachPlanner.TryChoose(source,origin,npc,out var repeat)&&repeat==point,"source_deterministic_"+key);
            print("NPC_RING_ENDPOINT "+JsonSerializer.Serialize(new{key,origin,npc,point,distance=Vec3.Distance(point,npc)}));
        }
        print("NPC_RING_PASS checks="+checks);
    }
}
