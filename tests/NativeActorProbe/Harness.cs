using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

public partial class Harness : Node3D
{
    private int _checks;
    private void Check(bool value,string label){if(!value)throw new Exception(label);_checks++;}
    private static IEnumerable<Node> Walk(Node n){yield return n;foreach(Node child in n.GetChildren())foreach(var x in Walk(child))yield return x;}
    private async Task Frames(){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private void Throws(Action action,string label){bool threw=false;try{action();}catch(InvalidDataException){threw=true;}Check(threw,label);}
    private ActorView Spawn(uint id,string path)
    {var actor=new ActorView();AddChild(actor);actor.Initialize(id,"Original actor",path,Colors.White,true);actor.SetProcess(false);return actor;}
    private float Difference(Skeleton3D skeleton,Transform3D[] before)=>Enumerable.Range(0,skeleton.GetBoneCount()).Max(i=>
        skeleton.GetBoneGlobalPose(i).Origin.DistanceTo(before[i].Origin)+(skeleton.GetBoneGlobalPose(i).Basis.X-before[i].Basis.X).Length());
    public override async void _Ready()
    {
        try
        {
            var opts=new JsonSerializerOptions{PropertyNameCaseInsensitive=true};
            var fixtures=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://fixtures.json"));
            var player=JsonSerializer.Deserialize<PlayerState>(fixtures.RootElement.GetProperty("player"),opts)!;
            var fisher=JsonSerializer.Deserialize<NpcState>(fixtures.RootElement.GetProperty("fisher"),opts)!;
            var guide=JsonSerializer.Deserialize<NpcState>(fixtures.RootElement.GetProperty("guide"),opts)!;
            var snapshot=new WorldSnapshot{RuntimeMode="unity-source",Players=new(){player},Npcs=new(){fisher,guide}};
            SourceActorBindings.ValidateIds(snapshot);Check(SourceActorBindings.IsNative(snapshot),"native mode recognized");
            Throws(()=>SourceActorBindings.ValidateIds(snapshot with{Npcs=new(){fisher with{Id=player.Id}}}),"cross-kind repeated ID rejected before spawn");
            Throws(()=>SourceActorBindings.ValidateIds(snapshot with{Npcs=new(){fisher,fisher}}),"repeated NPC ID rejected");
            Throws(()=>SourceActorBindings.PlayerPath(player with{NativeRoleId=1012}),"unknown native role never selects demo actor");
            Throws(()=>SourceActorBindings.PlayerPath(player with{BodyModels=new()}),"body part provenance required");
            string rolePath=SourceActorBindings.PlayerPath(player);Check(rolePath.EndsWith("player_unity_1011.gltf"),"exact native role model mapping");
            Check(SourceActorBindings.NpcPath(guide).EndsWith("npc_10045.gltf"),"source guide uses exact model instead of Role mapping");
            var actor=Spawn(player.Id,rolePath);await Frames();
            Check(actor.NativePresentation&&actor.SourceMeshCount==4,"original four-part player registers all meshes");
            Check(!Walk(actor).Any(x=>x is Label3D||x is MeshInstance3D m&&m.Mesh is TorusMesh),"native no authored label or selection torus");
            actor.SetSelected(true);Check(!Walk(actor).Any(x=>x is Label3D||x is MeshInstance3D m&&m.Mesh is TorusMesh),"selection cannot create generic ring");
            Check(actor.ResolveSourceSocket("$hit/1")!=null,"exact source hit socket retained");
            var hand=actor.ResolveSourceSocket("$youshou");Check(hand!=null&&ReferenceEquals(hand,actor.ResolveSourceSocket("$youshou")),"source joint socket resolution cached");
            Check(actor.MatchesPresentation(player.Id,rolePath,true)&&!actor.MatchesPresentation(player.Id,SourceActorBindings.NpcPath(guide),true),"same entity with different model requires replacement");
            actor.SetNativeEquippedWeapon(null);Check(actor.SourceMeshCount==4,"initial inventory not silently equipped");
            var item=player.Inventory.Single(x=>x.NativeItemId==1001) with{Equipped=true};
            actor.SetNativeEquippedWeapon(item);await Frames();Check(actor.SourceMeshCount==5,"actual source item1001 adds exact knife mesh");
            for(int i=0;i<25;i++)actor.SetNativeEquippedWeapon(item);
            Check(actor.SourceMeshCount==5&&Walk(actor).Count(x=>x.Name=="ServerEquippedWeapon")==1,"repeated snapshots do not duplicate equipment");
            Throws(()=>actor.SetNativeEquippedWeapon(item with{ModelPath="res://assets/characters/wea_knife_1.gltf"}),"wrong same-named demo weapon rejected");
            actor.SetSourceHeading(270);actor.SetSourceScale(1.25f);
            var facing=actor.GetNode<Node3D>("SourceProjectionPose/Facing");
            Check(Math.Abs(Mathf.Wrap(facing.Rotation.Y+Mathf.DegToRad(270),-Mathf.Pi,Mathf.Pi))<.0001,"source heading reflected exactly");
            Check(facing.Scale.DistanceTo(Vector3.One*1.25f)<.0001,"source scale retained");
            Check(actor.GetNode<Node3D>("SourceProjectionPose").RotationDegrees.DistanceTo(new Vector3(-60,0,0))<.001,"source60degree projection preserved");
            Throws(()=>actor.SetSourceHeading(float.NaN),"nonfinite heading refused");Throws(()=>actor.SetSourceScale(0),"invalid source scale refused");
            var skeleton=Walk(actor).OfType<Skeleton3D>().Single();var animation=Walk(actor).OfType<AnimationPlayer>().Single();animation.CallbackModeProcess=AnimationMixer.AnimationCallbackModeProcess.Manual;
            foreach(string clip in new[]{"act_d1_m1","skill_sl_1005_m1","skill_sl_01_m1","skill_sl_1004_m1","hurt"})
            {
                actor.Action(clip,1);animation.Seek(0,true);animation.Advance(.15);await Frames(); // actual playback also advances the .12s blend
                var before=Enumerable.Range(0,skeleton.GetBoneCount()).Select(skeleton.GetBoneGlobalPose).ToArray();animation.Seek(.5,true);animation.Advance(0);await Frames();
                Check(actor.CurrentClip==clip&&Difference(skeleton,before)>.000001,"ActorView really plays original "+clip);
                var weapon=Walk(actor).OfType<Node3D>().Single(x=>x.Name=="ServerEquippedWeapon");Check(weapon.GlobalPosition.DistanceTo(hand!.GlobalPosition)<.0001,"weapon remains on actual animated hand");
            }
            actor.UpdateState(Vector3.Zero,false,true,true);Check(actor.Dead&&actor.CurrentClip=="death","authoritative dead state plays exact death alias");
            actor._Process(2);Check(actor.CurrentClip=="death","dead never reverts to idle");actor.UpdateState(Vector3.Zero,false,false,true);Check(actor.CurrentClip=="idle","revive restores idle");
            actor.SetNativeEquippedWeapon(null);await Frames();Check(actor.SourceMeshCount==4,"unequip unregisters retired mesh");
            var npc=Spawn(fisher.Id,SourceActorBindings.NpcPath(fisher));npc.UpdateState(new Vector3(0,0,-41),false,false,true);npc.SetSourceHeading(fisher.HeadingDegrees);npc.SetSourceScale(fisher.ModelScale);npc.SetSourceProps(fisher.LeftProp,fisher.RightProp);await Frames();
            Check(npc.SourceMeshCount==3,"fisher exact body plus both source props");
            for(int i=0;i<25;i++)npc.SetSourceProps(fisher.LeftProp,fisher.RightProp);
            Check(npc.SourceMeshCount==3,"repeated NPC snapshots do not duplicate props");
            npc.SetSourceProps(null,fisher.RightProp);await Frames();Check(npc.SourceMeshCount==2,"left-only prop removal does not remove right");npc.SetSourceProps(fisher.LeftProp,fisher.RightProp);await Frames();
            foreach(string socket in new[]{"$zuoshou","$youshou"})Check(npc.ResolveSourceSocket(socket)!=null,"exact NPC prop socket "+socket);
            var sorter=new SourceRenderOrder();AddChild(sorter);sorter.SetProcess(false);
            var scenery=new MeshInstance3D{Mesh=new BoxMesh()};AddChild(scenery);SourceRenderOrder.Track(scenery,8,-415,3000,41.5f);
            sorter._Process(0);var meshes=Walk(npc).OfType<MeshInstance3D>().Where(m=>m.Mesh!=null).ToArray();Check(meshes.All(x=>x.SortingOffset>scenery.SortingOffset),"body and both props in front by common feet root");
            var propMesh=meshes.Last();propMesh.Position+=new Vector3(0,0,100);sorter._Process(0);Check(meshes.All(x=>x.SortingOffset>scenery.SortingOffset),"prop geometry cannot override feet sort");
            npc.UpdateState(new Vector3(0,0,-42),false,false,true);sorter._Process(0);Check(meshes.All(x=>x.SortingOffset<scenery.SortingOffset),"body and both props move behind together");
            SourceModelLoader.Clear();Check(actor.SourceMeshCount==4&&npc.SourceMeshCount==3,"cache clear keeps live native actors");
            actor.QueueFree();npc.QueueFree();SourceRenderOrder.Forget(scenery);scenery.QueueFree();await Frames();sorter._Process(0);sorter.QueueFree();
            var result=new{passed=true,checks=_checks,actualActorView=true,sourceModelLoader=true,worldPixelsVerified=false,tcpVerified=false};
            using var output=Godot.FileAccess.Open("user://native-actor-result.json",Godot.FileAccess.ModeFlags.Write);output.StoreString(JsonSerializer.Serialize(result));
            GD.Print("NATIVE_ACTOR_PROBE_OK checks="+_checks+" production_actor=true native_roles=1011 props=exact source_sort=feet");GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr("NATIVE_ACTOR_PROBE_FAILED "+e);GetTree().Quit(1);}
    }
}
