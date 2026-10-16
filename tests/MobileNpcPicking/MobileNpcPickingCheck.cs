using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using System.Reflection;

// Copy with its tscn under client/ for a focused existing-project Godot build/run.
// No map, original asset import, socket or Lua execution is needed.
public partial class MobileNpcPickingCheck : Node3D
{
    private int checks, physicsFrames;
    private bool done, initialized;
    private void Check(bool ok, string name)
    { if (!ok) throw new InvalidOperationException(name); checks++; }
    public override async void _Ready()
    {
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        try
        {
            var box = new Aabb(new(-1,-1,-1), new(2,2,2));
            Check(ActorView.TryMeshBoxHit(box,new(0,0,5),Vector3.Forward,10,out var hit)&&hit==4,"front ray");
            Check(!ActorView.TryMeshBoxHit(box,new(2,0,5),Vector3.Forward,10,out _),"no screen padding");
            Check(!ActorView.TryMeshBoxHit(box,new(0,0,5),Vector3.Back,10,out _),"behind ray");
            Check(!ActorView.TryMeshBoxHit(box,new(0,0,5),Vector3.Forward,3,out _),"far cap");
            Check(!ActorView.TryMeshBoxHit(box,new(float.NaN,0,0),Vector3.Forward,10,out _),"NaN guard");
            Check(ActorView.TryMeshBoxHit(new(new(-1,0,-1),new(2,0,2)),new(0,2,0),Vector3.Down,4,out hit)&&hit==2,"planar source mesh");
            var actor = new ActorView { ProcessMode = ProcessModeEnum.Disabled, Position = new(3,0,0), Scale = new(2,1,1) };
            AddChild(actor);
            var mesh = new MeshInstance3D { Mesh = new BoxMesh { Size = new(2,2,2) } }; actor.AddChild(mesh);
            var meshes=(Dictionary<ulong,MeshInstance3D>)typeof(ActorView).GetField("_sourceMeshes",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(actor)!;
            meshes.Add(mesh.GetInstanceId(),mesh);
            Check(actor.TrySourceMeshHit(new(3,0,5),Vector3.Forward,10,out hit)&&Mathf.IsEqualApprox(hit,4),"actual transformed source mesh");
            Check(actor.TrySourceMeshHit(new(0,0,0),Vector3.Right,10,out hit)&&Mathf.IsEqualApprox(hit,1),"scale retains world ray distance");
            mesh.Visible=false;Check(!actor.TrySourceMeshHit(new(3,0,5),Vector3.Forward,10,out _),"hidden mesh excluded");mesh.Visible=true;
            meshes.Clear();Check(!actor.TrySourceMeshHit(new(3,0,5),Vector3.Forward,10,out _),"unregistered decoration excluded");
            var gesture = new SourceClickGesture();
            InputEventMouseButton Button(bool pressed)=>new(){ButtonIndex=MouseButton.Left,Pressed=pressed,Position=new(20,20)};
            using var press=Button(true);using var release=Button(false);
            gesture.Observe(press);gesture.Begin(press);gesture.Observe(release);Check(gesture.TryRelease(release),"explicit release click");
            gesture.Observe(press);gesture.Begin(press);
            using var motion=new InputEventMouseMotion{Position=new(37,20)};gesture.Observe(motion);gesture.Observe(release);
            Check(!gesture.TryRelease(release),"drag never click");
            gesture.Observe(release);Check(!gesture.TryRelease(release),"no press no click");
            gesture.Observe(press);gesture.Begin(press);gesture.Cancel();gesture.Observe(release);Check(!gesture.TryRelease(release),"retirement cancellation");
            var gui=new Control{Position=new(10,10),Size=new(40,40),MouseFilter=Control.MouseFilterEnum.Stop};GetViewport().AddChild(gui);
            Check(SourceClickGesture.IsPointerOverGui(GetViewport(),new(20,20)),"UI blocks hit");
            gui.Visible=false;Check(!SourceClickGesture.IsPointerOverGui(GetViewport(),new(20,20)),"hidden UI no hit");
            // Existing scope guard used by both press/release and physics dispatch.
            // Synthetic registry entries exercise identity only, not protocol decoding.
            var hero=ObjGuid.Create(1,11);var guid=ObjGuid.Create(24860,10);
            var scope=new New_OrdinaryRenderScope(hero,InstGuid.Create(1,25,1),1);
            var entries=(Dictionary<ObjGuid,New_OrdinaryObject>)typeof(New_DecodedOrdinaryRegistry).GetField("entries",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(scope.Registry)!;
            var first=new New_OrdinaryObject(guid,OrdinaryObjectKind.Creature,scope.Registry.ScopeIdentity,hero,[]);
            entries.Add(guid,first);Check(scope.Current(first),"current scope controller");
            var next=new New_OrdinaryObject(guid,OrdinaryObjectKind.Creature,scope.Registry.ScopeIdentity,hero,[]);
            entries[guid]=next;Check(!scope.Current(first)&&scope.Current(next)&&!ReferenceEquals(first.CreationIdentity,next.CreationIdentity),"same GUID rebuild invalidates pressed instance");
            var other=new New_OrdinaryRenderScope(hero,InstGuid.Create(2,25,1),1);
            Check(!other.Current(next),"different map scope invalidates instance");
            scope.Retire();Check(!scope.Current(next),"retired scope invalidates instance");
            var main=new BusinessMain();
            try
            {
                var input=typeof(BusinessMain).GetMethod("MobileNpcInput",BindingFlags.Instance|BindingFlags.NonPublic)!;
                Check(!(bool)input.Invoke(main,new object[]{press})!,"default flag leaves ground press unconsumed");
            }
            finally { main.Free(); } // Unparented Godot Nodes need Free, not just managed Dispose.
            var body=new StaticBody3D{Position=new(0,0,2)};
            body.AddChild(new CollisionShape3D{Shape=new BoxShape3D{Size=Vector3.One}});AddChild(body); initialized=true;
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);done=true;}
    }
    public override void _PhysicsProcess(double delta)
    {
        if(done || !initialized || ++physicsFrames < 2)return;done=true;
        try
        {
            using var ray=PhysicsRayQueryParameters3D.Create(new(0,0,5),Vector3.Zero);
            ray.CollideWithAreas=false;ray.CollideWithBodies=true;ray.HitFromInside=true;
            Check(GetWorld3D().DirectSpaceState.IntersectRay(ray).Count>0,"real solid body ahead blocks selection");
            ray.From=new(5,0,5);ray.To=new(5,0,0);
            Check(GetWorld3D().DirectSpaceState.IntersectRay(ray).Count==0,"empty ray unblocked");
            GD.Print($"MOBILE_NPC_PICKING_PASS checks={checks}");GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
