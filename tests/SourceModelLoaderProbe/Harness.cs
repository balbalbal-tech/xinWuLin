using Godot;
using Jianxia2.Client.World;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

public partial class Harness : Node3D
{
    private int _checks;
    private readonly List<object> _clips=new();
    private void Check(bool value,string label){if(!value)throw new Exception(label);_checks++;}
    private static IEnumerable<Node> Descendants(Node n){yield return n;foreach(var child in n.GetChildren())foreach(var v in Descendants(child))yield return v;}
    private async Task Frame(){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private Node3D Load(string name)
    {
        var scene=SourceModelLoader.Instantiate("res://assets/characters/"+name+".gltf");
        Check(scene!=null,"SourceModelLoader import "+name+": "+SourceModelLoader.LastError);AddChild(scene!);return scene!;
    }
    private void ProbeCacheAndPaths()
    {
        SourceModelLoader.Clear();
        foreach(string bad in new[]{"res://../outside.gltf","res://assets/characters/../x.gltf","res://assets/characters/%2e%2e/x.gltf","res://assets/characters/x.gltf?other=1","https://invalid.example/actor.gltf","/tmp/actor.gltf"})
            Check(SourceModelLoader.Instantiate(bad)==null&&SourceModelLoader.LastError=="unsafe-model-path","model path escape refused");
        Check(SourceModelLoader.Instantiate("res://assets/characters/not_in_manifest.gltf")==null&&SourceModelLoader.LastError=="model-not-in-source-manifest","unknown manifest entry refused: "+SourceModelLoader.LastError);
        foreach(string name in new[]{"bad_buffer_parent","bad_buffer_absolute","bad_buffer_network","bad_buffer_data","bad_buffer_percent","bad_buffer_backslash"})
            Check(SourceModelLoader.Instantiate("res://assets/characters/"+name+".gltf")==null&&SourceModelLoader.LastError=="unsafe-buffer-uri","external buffer URI refused "+name);
        foreach(string name in new[]{"bad_image_parent","bad_image_absolute","bad_image_network","bad_image_data","bad_image_percent","bad_image_backslash"})
            Check(SourceModelLoader.Instantiate("res://assets/characters/"+name+".gltf")==null&&SourceModelLoader.LastError=="unsafe-image-uri","external PNG URI refused "+name);
        Check(SourceModelLoader.Instantiate("res://assets/characters/bad_buffer_size.gltf")==null&&SourceModelLoader.LastError=="buffer-length-mismatch","declared buffer size checked");
        Check(SourceModelLoader.Instantiate("res://assets/characters/bad_png.gltf")==null&&SourceModelLoader.LastError=="invalid-source-png","PNG header validated");
        Check(SourceModelLoader.Instantiate("res://assets/characters/symlink_buffer.gltf")==null&&SourceModelLoader.LastError=="symlink-dependency-refused","symlink escape refused");
        Check(SourceModelLoader.CachedModelCount==0,"invalid input never enters cache");
        using(var tiny=new SourceModelLoader(1,100))
            Check(tiny.Create("res://assets/characters/player_unity_1011.gltf")==null&&tiny.Error=="model-payload-exceeds-budget","single-model byte budget enforced");
        using(var cache=new SourceModelLoader(2))
        {
            var a=cache.Create("res://assets/characters/wea_knife_5.gltf");var b=cache.Create("res://assets/characters/wea_npc_10164_box.gltf");
            Check(a!=null&&b!=null&&cache.Count==2,"bounded source cache filled");
            var aa=cache.Create("res://assets/characters/wea_knife_5.gltf");Check(aa!=null&&cache.CacheHits==1,"template reused without reimport");
            var c=cache.Create("res://assets/characters/wea_npc_10164_fish.gltf");Check(c!=null&&cache.Count==2&&cache.Evictions==1,"least-recently-used template evicted");
            Check(Descendants(b!).OfType<MeshInstance3D>().Any(x=>x.Mesh!=null),"live evicted instance keeps mesh");
            Check(cache.PayloadBytes>0&&cache.PayloadBytes<=SourceModelLoader.MaximumCachedPayloadBytes,"cache source-byte accounting");
            cache.ClearCache();Check(cache.Count==0&&cache.PayloadBytes==0,"cache clear releases every template");
            Check(Descendants(a!).OfType<MeshInstance3D>().Any(x=>x.Mesh!=null),"live cleared instance keeps mesh");
            a!.Free();aa!.Free();b!.Free();c!.Free();
        }
    }

    private Node3D Socket(Node3D model,string name)
    {
        var node=Descendants(model).OfType<Node3D>().FirstOrDefault(x=>x.Name.ToString()==name);
        if(node!=null)return node;
        foreach(var skeleton in Descendants(model).OfType<Skeleton3D>())
        {
            int index=skeleton.FindBone(name);if(index<0)continue;
            var attachment=new BoneAttachment3D{Name="ProbeSocket",BoneIdx=index,BoneName=name};skeleton.AddChild(attachment);return attachment;
        }
        throw new Exception("Missing exact source socket "+name);
    }
    private static Transform3D[] Poses(Skeleton3D skeleton)=>Enumerable.Range(0,skeleton.GetBoneCount()).Select(skeleton.GetBoneGlobalPose).ToArray();
    private static float PoseDifference(Transform3D[] a,Transform3D[] b)=>a.Zip(b).Max(v=>
        v.First.Origin.DistanceTo(v.Second.Origin)+(v.First.Basis.X-v.Second.Basis.X).Length()+(v.First.Basis.Y-v.Second.Basis.Y).Length()+(v.First.Basis.Z-v.Second.Basis.Z).Length());
    private Dictionary<string,Aabb> SkinBounds(Node3D model)
    {
        var result=new Dictionary<string,Aabb>();
        foreach(var instance in Descendants(model).OfType<MeshInstance3D>().Where(x=>x.Skin!=null&&x.Mesh!=null))
        {
            var skeleton=instance.GetNode<Skeleton3D>(instance.Skeleton);var skin=instance.Skin;
            var transforms=new Transform3D[skin.GetBindCount()];
            for(int i=0;i<transforms.Length;i++)
            {
                string name=skin.GetBindName(i);int bone=name.Length>0?skeleton.FindBone(name):skin.GetBindBone(i);
                if(bone<0||bone>=skeleton.GetBoneCount())throw new Exception("Unresolved skin bind "+name);
                transforms[i]=skeleton.GlobalTransform*skeleton.GetBoneGlobalPose(bone)*skin.GetBindPose(i);
            }
            var min=new Vector3(float.PositiveInfinity,float.PositiveInfinity,float.PositiveInfinity);var max=-min;int count=0;
            for(int surface=0;surface<instance.Mesh!.GetSurfaceCount();surface++)
            {
                var arrays=instance.Mesh.SurfaceGetArrays(surface);var points=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var bones=arrays[(int)Mesh.ArrayType.Bones].AsInt32Array();var weights=arrays[(int)Mesh.ArrayType.Weights].AsFloat32Array();
                int influences=weights.Length/points.Length;Check(influences is 4 or 8,"skin influence count");
                for(int v=0;v<points.Length;v++)
                {
                    Vector3 point=Vector3.Zero;float total=0;
                    for(int k=0;k<influences;k++){int n=v*influences+k;if(weights[n]==0)continue;point+=(transforms[bones[n]]*points[v])*weights[n];total+=weights[n];}
                    if(!point.IsFinite()||Math.Abs(total-1)>.001)throw new Exception("Invalid posed vertex or weight sum");
                    min=min.Min(point);max=max.Max(point);count++;
                }
            }
            Check(count>0&&(max-min).Length()<20,"finite native-scale skinned bounds");result[instance.GetPath().ToString()]=new Aabb(min,max-min);
        }
        return result;
    }
    private async Task Probe(string modelName,string[] clips,int expectedSkins,bool player=false)
    {
        var model=Load(modelName);await Frame();
        var skeletons=Descendants(model).OfType<Skeleton3D>().ToArray();Check(skeletons.Length==1,"one original skeleton "+modelName);
        var skeleton=skeletons[0];var anim=Descendants(model).OfType<AnimationPlayer>().Single();anim.CallbackModeProcess=AnimationMixer.AnimationCallbackModeProcess.Manual;
        Check(Descendants(model).OfType<MeshInstance3D>().Count(x=>x.Skin!=null)==expectedSkins,"source skin parts "+modelName);
        Node3D? hand=null,weapon=null;
        if(player)
        {
            hand=Socket(model,"$youshou");Socket(model,"$zuoshou");
            var hit=Socket(model,"$hit");Check(Descendants(hit).Any(x=>x.Name=="1"),"exact nested $hit/1 preserved");
            weapon=Load("wea_knife_5");RemoveChild(weapon);hand.AddChild(weapon);weapon.Transform=Transform3D.Identity;await Frame();
            Check(weapon.Transform==Transform3D.Identity,"actual item1001 source weapon attached with identity");
        }
        foreach(string clip in clips)
        {
            string? resolved=anim.GetAnimationList().FirstOrDefault(x=>x==clip||x.EndsWith("/"+clip,StringComparison.Ordinal));
            Check(resolved!=null,"exact clip imported "+modelName+":"+clip);
            var animation=anim.GetAnimation(resolved!);Check(animation.GetTrackCount()>0,"nonempty bone animation");
            animation.LoopMode=Animation.LoopModeEnum.None;anim.Play(resolved!);anim.Seek(0,true);anim.Advance(0);await Frame();
            var first=Poses(skeleton);var firstBounds=SkinBounds(model);var firstHand=hand?.GlobalTransform;
            float largest=0;int changedParts=0;float weaponDelta=0;
            foreach(float t in new[]{.2f,.5f,.8f})
            {
                anim.Seek(t,true);anim.Advance(0);await Frame();largest=Math.Max(largest,PoseDifference(first,Poses(skeleton)));
                var bounds=SkinBounds(model);
                changedParts=Math.Max(changedParts,firstBounds.Count(v=>v.Value.Position.DistanceTo(bounds[v.Key].Position)+v.Value.Size.DistanceTo(bounds[v.Key].Size)>0.000001f));
                if(weapon!=null&&hand!=null)
                {
                    Check(weapon.GlobalPosition.DistanceTo(hand.GlobalPosition)<.0001f,"weapon follows exact animated hand position");
                    Check((weapon.GlobalBasis.X-hand.GlobalBasis.X).Length()<.0001f,"weapon follows exact animated hand rotation");
                    weaponDelta=Math.Max(weaponDelta,PoseDifference(new[]{firstHand!.Value},new[]{hand.GlobalTransform}));
                }
            }
            Check(largest>.000001f,"source pose actually changes "+clip);
            Check(changedParts==expectedSkins,"all skinned parts animate "+clip);
            if(player)Check(weaponDelta>.000001f,"equipped weapon bone actually moves "+clip);
            _clips.Add(new{model=modelName,clip,tracks=animation.GetTrackCount(),largestPoseDelta=largest,animatedSkinParts=changedParts,weaponPoseDelta=weaponDelta});
        }
        model.QueueFree();await Frame();
    }
    public override async void _Ready()
    {
        try
        {
            ProbeCacheAndPaths();
            await Probe("player_unity_1011",new[]{"idle","run","attack","hurt","death","ride_idle","ride_run","act_d1_m1","act_j2_m1","skill_sl_1005_m1","skill_sl_01_m1","skill_sl_1004_m1"},4,true);
            await Probe("npc_10094",new[]{"idle"},1);
            await Probe("npc_10167",new[]{"idle"},1);
            await Probe("monster_10001",new[]{"idle","run","attack","hurt","death"},1);
            var fisher=Load("npc_10164");await Frame();
            foreach(var binding in new[]{("$zuoshou","wea_npc_10164_box"),("$youshou","wea_npc_10164_fish")})
            {
                var socket=Socket(fisher,binding.Item1);var prop=Load(binding.Item2);RemoveChild(prop);socket.AddChild(prop);prop.Transform=Transform3D.Identity;await Frame();
                Check(prop.GlobalPosition.DistanceTo(socket.GlobalPosition)<.0001f,"source fisher correct left/right prop position");
            }
            fisher.QueueFree();await Frame();
            SourceModelLoader.Clear();Check(SourceModelLoader.CachedModelCount==0&&SourceModelLoader.CachedPayloadBytes==0,"shared cache cleared");
            var result=new{passed=true,checks=_checks,clips=_clips,engine="Godot4.6.3 mono",renderer="headless",visualPixelsVerified=false,networkCombatVerified=false};
            using var file=Godot.FileAccess.Open("user://loader-result.json",Godot.FileAccess.ModeFlags.Write);file.StoreString(JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));
            GD.Print("SOURCE_MODEL_LOADER_PROBE_OK checks="+_checks+" clips="+_clips.Count+" player_skins=4 exact_weapon=wea_knife_5");GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr("SOURCE_MODEL_LOADER_PROBE_FAILED "+e);GetTree().Quit(1);}
    }
}
