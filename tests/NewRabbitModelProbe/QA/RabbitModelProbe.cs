using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.World;
namespace Jianxia2.Client.QA;
// Private-stage QA only; no original executable, network, authoritative state or production entry change.
public partial class RabbitModelProbe : Node
{
    private int checks;
    private void Check(bool ok,string label) { if(!ok) throw new InvalidDataException(label); checks++; }
    private static IEnumerable<Node> Walk(Node n)=>new[]{n}.Concat(n.GetChildren().SelectMany(Walk));
    public override void _Ready()
    {
        try
        {
            string root=ProjectSettings.GlobalizePath("res://");
            var flags=BindingFlags.Static|BindingFlags.NonPublic;
            var assets=typeof(ActorView).Assembly.GetType("Jianxia2.Client.Business.MobileBootstrapAssets")!;
            var verify=assets.GetMethod("VerifyConfiguredRabbit",flags)!;
            var bind=typeof(ActorView).GetMethod("BindConfiguredRabbitBody",BindingFlags.Instance|BindingFlags.NonPublic)!;
            var has=typeof(ActorView).GetMethod("HasConfiguredRetainedBody",BindingFlags.Instance|BindingFlags.NonPublic)!;
            using var source=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Business/Data/RabbitPresentationSources.v1.json")));
            foreach(uint prototype in new uint[]{1180,1181})
            {
                var row=source.RootElement.GetProperty("sources").EnumerateArray().First(x=>x[1].GetUInt32()==prototype);
                uint sourceId=row[2].GetUInt32(),model=prototype==1180?4099u:4100u;
                string resource=NewConfiguredPresentationPolicy.KnownResource(prototype,model)!;
                var entity=new NewConfiguredEntityPresentation(100000000u+sourceId,row[0].GetUInt32(),prototype,model,"rabbit","Monster",0,0,0,0,resource,true,SourceId:sourceId);
                var closure=verify.Invoke(null,new object[]{root,prototype,CancellationToken.None})!;
                var actor=new ActorView();AddChild(actor);
                actor.Initialize(entity.EntityId,entity.Name,"res://assets/characters/"+resource+".gltf",Colors.White,true);
                bind.Invoke(actor,new object[]{entity,closure});
                Check((bool)has.Invoke(actor,null)!,"real_retained_owner");
                var players=Walk(actor).OfType<AnimationPlayer>().ToArray();Check(players.Length==1,"one_actual_player");var player=players.Single();
                Check(Walk(actor).OfType<MeshInstance3D>().Any(x=>x.Mesh!=null&&x.Skin!=null),"real_skinned_mesh");
                var skeletons=Walk(actor).OfType<Skeleton3D>().Where(x=>x.GetBoneCount()>0).ToArray();
                Check(skeletons.Length>0,"actual_skeleton");
                Transform3D[] Poses()=>skeletons.SelectMany(sk=>Enumerable.Range(0,sk.GetBoneCount()).Select(sk.GetBonePose)).ToArray();
                var materials=Walk(actor).OfType<MeshInstance3D>().Where(m=>m.Mesh!=null).SelectMany(m=>Enumerable.Range(0,m.Mesh.GetSurfaceCount()).Select(i=>m.Mesh.SurfaceGetMaterial(i))).OfType<BaseMaterial3D>().ToArray();
                Check(materials.Any(m=>m.AlbedoTexture is Texture2D t && t.GetWidth()>0 && t.GetHeight()>0),"actual_loaded_texture");
                Check(Walk(actor).OfType<MeshInstance3D>().Where(m=>m.Mesh!=null).Any(m=>Enumerable.Range(0,m.Mesh.GetSurfaceCount()).Any(i=>m.GetActiveMaterial(i) is ShaderMaterial sm && sm.GetShaderParameter("source_texture").AsGodotObject() is Texture2D tex && tex.GetWidth()>0)),"actual_active_shader_texture");
                foreach(string role in new[]{"idle","run","attack","hurt","death"})
                {
                    var names=player.GetAnimationList().Where(x=>x==role||x.EndsWith("/"+role,StringComparison.Ordinal)).ToArray();Check(names.Length==1,"role_unique_"+role);
                    var anim=player.GetAnimation(names[0]);Check(anim.GetTrackCount()>0,"actual_tracks_"+role);
                    player.Play(names[0]);player.Seek(0,true);player.Advance(0);var before=Poses();
                    player.Advance(.5);var after=Poses();
                    Check(player.CurrentAnimation==names[0],"actual_player_"+role);
                    Check(before.Length==after.Length && before.Where((pose,i)=>!pose.IsEqualApprox(after[i])).Any(),"actual_changed_bone_pose_"+role);
                    Check((bool)has.Invoke(actor,null)!,"owner_after_"+role);
                }
                var parent=player.GetParent();parent.RemoveChild(player);
                Check(!(bool)has.Invoke(actor,null)!,"detached_player_rejected");parent.AddChild(player);
                actor.QueueFree();
            }
            GD.Print(JsonSerializer.Serialize(new{status="PASS",probe="rabbit_owned_models",models=2,checks}));GetTree().Quit(0);
        }
        catch(Exception ex){GD.PrintErr("RABBIT_PROBE_FAIL "+ex);GetTree().Quit(1);}
    }
}
