using Godot;
using System.Reflection;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
public partial class MobileNpcSelectionCheck : Node3D
{
    public override async void _Ready()
    {
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        int checks=0;void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);checks++;}
        const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
        // Synthetic Actor mesh tests owner/lifecycle only. Marker geometry/materials
        // below load the three exact original runtime assets, not a replacement circle.
        ActorView Actor(uint id,Vector3 position)
        {
            var actor=new ActorView{Position=position,ProcessMode=ProcessModeEnum.Disabled};AddChild(actor);
            typeof(ActorView).GetProperty("EntityId")!.SetValue(actor,id);typeof(ActorView).GetProperty("NativePresentation")!.SetValue(actor,true);
            var mesh=new MeshInstance3D{Mesh=new BoxMesh()};actor.AddChild(mesh);
            ((Dictionary<ulong,MeshInstance3D>)typeof(ActorView).GetField("_sourceMeshes",F)!.GetValue(actor)!).Add(mesh.GetInstanceId(),mesh);return actor;
        }
        OriginalTargetSelection? marker=null;
        try
        {
            var entry=new New_OrdinaryObject(ObjGuid.Create(24860,10),OrdinaryObjectKind.Creature,new(),ObjGuid.Create(1,11),[]);
            object beforeDeath=entry.DeathIdentity;
            entry.ApplyHealth64(0,null);Check(ReferenceEquals(beforeDeath,entry.DeathIdentity),"85 zero HP is not a death event");
            entry.ApplyDead(true);object death=entry.DeathIdentity;entry.ApplyDead(false);
            Check(!ReferenceEquals(beforeDeath,death)&&ReferenceEquals(death,entry.DeathIdentity),"171 then172 retains death identity change");
            entry.ApplyDead(true);Check(!ReferenceEquals(death,entry.DeathIdentity),"each real death invalidates older selection");
            var a=Actor(24860,new(2,0,3));var b=Actor(24860,new(4,0,3));marker=new OriginalTargetSelection();AddChild(marker);
            var first=new object();var replacement=new object();
            Check(marker.BindLocal(first,a),"local owner bind");marker._Process(.15);
            Check(marker.MeshCount==2&&marker.VisibleMeshCount==2&&marker.Current is null,"original two layers without fabricated combat identity");
            Check(marker.GlobalTransform.IsEqualApprox(a.GlobalTransform),"target root anchor");
            var oldExit=(Action)typeof(OriginalTargetSelection).GetField("_exit",F)!.GetValue(marker)!;
            var markerId=marker.GetInstanceId();double age=marker.Age;
            Check(marker.BindLocal(replacement,b)&&marker.GetInstanceId()==markerId&&marker.MeshCount==2&&marker.Age==age,"replacement reuses one effect and pulse");
            oldExit();Check(marker.TargetInstanceId==b.GetInstanceId(),"old exit cannot clear replacement");
            b.Position+=new Vector3(3,0,1);marker._Process(.1);Check(marker.GlobalTransform.IsEqualApprox(b.GlobalTransform),"follows current actor");
            b.Visible=false;marker._Process(.1);Check(!marker.Visible,"hidden actor hides detached marker");b.Visible=true;marker._Process(.1);Check(marker.Visible,"same live actor visibility restores");
            typeof(ActorView).GetProperty("Dead")!.SetValue(b,true);marker._Process(.1);Check(marker.VisibleMeshCount==0&&marker.TargetInstanceId==0,"actual dead state clears target");
            Check(!marker.BindLocal(new object(),b),"dead actor cannot bind");typeof(ActorView).GetProperty("Dead")!.SetValue(b,false);
            marker._Process(.1);Check(marker.VisibleMeshCount==0,"revival does not automatically select");
            Check(marker.BindLocal(new object(),b),"explicit fresh selection after revival");
            RemoveChild(b);Check(marker.TargetInstanceId==0&&!marker.Visible,"actor retirement clears immediately");b.Free();
            var oldIdentity=new OriginalTargetSelection.Identity(1,1,1,1,"m","map","combat",24860,1);
            Check(marker.Bind(oldIdentity,a)&&marker.Current==oldIdentity,"existing combat bind remains compatible");marker._Process(.15);Check(marker.VisibleMeshCount==2,"combat layers still emit");
            marker.Clear();Check(marker.Current is null&&marker.VisibleMeshCount==0,"explicit clear retires either identity domain");
            marker.Free();marker=null;a.Free();
            GD.Print($"MOBILE_NPC_SELECTION_PASS checks={checks}");GetTree().Quit(0);
        }
        catch(Exception e){if(marker is not null&&GodotObject.IsInstanceValid(marker))marker.Free();GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
