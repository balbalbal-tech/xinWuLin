using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Jianxia2.Client.World;

/// <summary>
/// Exact11017 source impact only. Explicit successful-hit events and the original
/// $hit/1 socket are required; no HP-delta inference or fallback visual/gameplay.
/// Original prefab transforms, bursts, speed, Hermite size, UV, material and lifetime.
/// </summary>
public partial class SourceSpellEffects : Node3D
{
    public const string AssetRoot="res://assets/source-spell-effects/";
    public const int MaximumEffects=48;
    private readonly Dictionary<uint,JsonElement> _bindings=new();
    private JsonElement _impact;
    private bool _loaded;
    private readonly Dictionary<string,Texture2D> _textures=new();
    private readonly List<Burst> _active=new();
    private readonly HashSet<(long,uint,uint,uint,uint)> _seen=new();
    private readonly Queue<(long,uint,uint,uint,uint)> _history=new();
    private Shader? _shader;
    private ArrayMesh? _quad;
    private long _nextHandle;
    public bool AutomaticAdvance {get;set;}=true;
    public int ActiveEffectCount=>_active.Count;
    public int VisibleParticleCount=>_active.Sum(x=>x.Particles.Count(p=>p.Mesh.Visible));
    public int ActiveParticleCount=>_active.Sum(x=>x.Particles.Count);
    public long SpawnedCount {get;private set;}
    public long ReleasedCount {get;private set;}
    public string LastDiagnostic {get;private set;}="";
    public event Action<long,string>? Released;
    private sealed class Burst
    {
        public long Handle,Cast;
        public uint Caster,Target,CasterGeneration,TargetGeneration;
        public required Node3D Root;
        public required Node3D Socket;
        public readonly List<Particle> Particles=new();
        public double Age;
    }
    private sealed class Particle
    {
        public required MeshInstance3D Mesh;
        public required Node3D Emitter;
        public required ShaderMaterial Material;
        public required JsonElement Definition;
        public int SheetFrame=-1;
    }
    public sealed record ParticleSample(long Handle,string SourceFileId,bool Visible,Vector3 Position,Vector3 Size,int SheetFrame);
    public override void _Ready(){Load();SetProcess(true);}
    private long Reject(string reason){LastDiagnostic=reason;return 0;}
    private bool Load()
    {
        if(_loaded)return true;
        try
        {
            if(!Godot.FileAccess.FileExists(AssetRoot+"manifest.json"))throw new InvalidDataException("manifest-missing");
            using var doc=JsonDocument.Parse(Godot.FileAccess.GetFileAsString(AssetRoot+"manifest.json"));
            if(doc.RootElement.GetProperty("schemaVersion").GetInt32()!=1)throw new InvalidDataException("manifest-schema");
            foreach(var binding in doc.RootElement.GetProperty("bindingMatrix").EnumerateArray())_bindings[binding.GetProperty("skillId").GetUInt32()]=binding.Clone();
            _impact=doc.RootElement.GetProperty("impact").Clone();
            if(_impact.GetProperty("name").GetString()!="sfx_d_hit"||_impact.GetProperty("emitters").GetArrayLength()!=5)throw new InvalidDataException("manifest-profile");
            _loaded=true;return true;
        }
        catch(Exception e){_bindings.Clear();Reject("source-manifest-invalid:"+e.GetType().Name);return false;}
    }
    private static bool Valid(Node3D? node)=>node is not null&&GodotObject.IsInstanceValid(node)&&node.IsInsideTree()&&!node.IsQueuedForDeletion();
    /// <summary>Caller must resolve ActorView.ResolveSourceSocket("$hit/1"). Root offset is never guessed.</summary>
    public long PlayImpact(uint sourceSkillId,long castId,uint casterId,uint targetId,Node3D? exactHitSocket,
        uint casterGeneration=0,uint targetGeneration=0,bool hit=true)
    {
        LastDiagnostic="";
        if(!hit)return 0;
        if(!Load())return 0;
        if(!_bindings.TryGetValue(sourceSkillId,out var binding))return Reject("unknown-source-skill");
        string hurt=Text(binding.GetProperty("cast"),"spellHurtSfx");
        if(hurt.Length==0)return 0;
        if(sourceSkillId!=11017||hurt!="sfx_d_hit|1")return Reject("unsupported-source-effect:"+hurt);
        if(!IsInsideTree()||castId<=0||casterId==0||targetId==0)return Reject("invalid-impact-identity");
        if(!Valid(exactHitSocket)||exactHitSocket!.Name.ToString()!="1"||exactHitSocket.GetParent()?.Name.ToString()!="$hit")
            return Reject("missing-exact-source-socket:$hit/1");
        var key=(castId,casterId,targetId,casterGeneration,targetGeneration);
        if(_seen.Contains(key))return Reject("duplicate-impact");
        if(_active.Count>=MaximumEffects)return Reject("source-effect-capacity");
        Node3D? root=null;
        try
        {
            // HealthComponent's real source operation: set the hit anchor world
            // rotation to identity ON SPAWN, not continuously, and keep its scale.
            exactHitSocket.GlobalBasis=Basis.Identity.Scaled(exactHitSocket.GlobalBasis.Scale);
            string rootId=Text(_impact,"rootTransformId");var nodes=new Dictionary<string,Node3D>();
            foreach(var tr in _impact.GetProperty("transforms").EnumerateArray())
            {
                string id=Text(tr,"id"),parent=Text(tr,"parent");
                var node=new Node3D{Name=Text(tr,"name")};nodes[id]=node;
                if(parent=="0"){root=node;exactHitSocket.AddChild(node);}else nodes[parent].AddChild(node);
                var q=tr.GetProperty("rotation");
                node.Transform=new Transform3D(new Basis(new Quaternion(q[0].GetSingle(),q[1].GetSingle(),q[2].GetSingle(),q[3].GetSingle()))*Basis.Identity.Scaled(Vector(tr.GetProperty("scale"))),Vector(tr.GetProperty("position")));
            }
            if(root is null||nodes[rootId]!=root)throw new InvalidDataException("effect-root");
            root.GlobalBasis=Basis.Identity.Scaled(root.GlobalBasis.Scale);
            var burst=new Burst{Handle=++_nextHandle,Cast=castId,Caster=casterId,Target=targetId,CasterGeneration=casterGeneration,TargetGeneration=targetGeneration,Root=root,Socket=exactHitSocket};
            foreach(var layer in _impact.GetProperty("emitters").EnumerateArray())
            {
                var material=Material(layer.GetProperty("material"));
                var mesh=new MeshInstance3D{Name="OriginalParticle_"+Text(layer,"sourceFileId"),Mesh=Quad(),MaterialOverride=material,TopLevel=true,
                    CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};root.AddChild(mesh);
                mesh.SetMeta("source_prefab","sfx_d_hit");mesh.SetMeta("source_particle_file_id",Text(layer,"sourceFileId"));
                burst.Particles.Add(new Particle{Mesh=mesh,Emitter=nodes[Text(layer,"transformId")],Material=material,Definition=layer});
                SourceRenderOrder.Track(mesh,layer.GetProperty("sortingLayer").GetInt32(),layer.GetProperty("sortingOrder").GetInt32(),
                    layer.GetProperty("material").GetProperty("sourceQueue").GetInt32(),-mesh.GlobalPosition.Z,null,true);
            }
            _active.Add(burst);_seen.Add(key);_history.Enqueue(key);while(_history.Count>256)_seen.Remove(_history.Dequeue());
            SpawnedCount++;Update(burst);return burst.Handle;
        }
        catch(Exception e){root?.QueueFree();return Reject("source-effect-load-failed:"+e.GetType().Name);}
    }
    /// <summary>Empty source stage emits zero. Missing11036 bindings explicitly fail closed.</summary>
    public long PlayCastStage(uint sourceSkillId,string stage)
    {
        LastDiagnostic="";if(!Load())return 0;
        if(!_bindings.TryGetValue(sourceSkillId,out var binding))return Reject("unknown-source-skill");
        if(stage is not ("Chant" or "Cast"))return Reject("unknown-source-stage");
        string value=Text(binding.GetProperty("cast"),stage=="Chant"?"sfxReady":"sfxGo");
        return value.Length==0?0:Reject("unsupported-source-stage-effect:"+value);
    }
    public long PlayTargetEffect(uint sourceSkillId,uint sourceEffectId)=>Reject("source-host-effect-not-enabled:"+sourceSkillId+":"+sourceEffectId);
    public long PlayMissile(uint sourceSkillId)=>Reject("source-missile-not-enabled:"+sourceSkillId);
    public override void _Process(double delta){if(AutomaticAdvance)Advance(delta);}
    public void Advance(double delta)
    {
        if(!double.IsFinite(delta)||delta<0)return;
        for(int i=_active.Count-1;i>=0;i--)
        {
            var b=_active[i];
            if(!Valid(b.Socket)||!Valid(b.Root)){RemoveAt(i,"socket-despawned");continue;}
            b.Age+=delta;if(b.Age>=Number(_impact,"duration")){RemoveAt(i,"source-lifetime");continue;}
            Update(b);
        }
    }
    private void Update(Burst b)
    {
        foreach(var p in b.Particles)
        {
            var d=p.Definition;float age=(float)b.Age*Number(d,"simulationSpeed")-Number(d,"birth");
            p.Mesh.Visible=age>=0&&age<Number(d,"lifetime");if(!p.Mesh.Visible)continue;
            float t=age/Number(d,"lifetime"),size=Number(d,"size");var c=d.GetProperty("sizeCurve");
            if(c.ValueKind!=JsonValueKind.Null)size*=EvaluateCurve(c,t);
            Vector3 rotation=Vector(d.GetProperty("rotation"));
            var camera=(GetViewport().GetCamera3D()?.GlobalBasis??Basis.Identity).Orthonormalized();
            var local=new Basis(Vector3.Up,-rotation.Y)*new Basis(Vector3.Right,-rotation.X)*new Basis(Vector3.Back,rotation.Z);
            // scalingMode=Local: source emitter scale, not the whole actor hierarchy.
            p.Mesh.GlobalTransform=new Transform3D(camera*local*Basis.Identity.Scaled(p.Emitter.Scale*size),p.Emitter.GlobalPosition);
            var uv=d.GetProperty("uv");if(uv.ValueKind==JsonValueKind.Null)continue;
            int columns=uv.GetProperty("columns").GetInt32(),rows=uv.GetProperty("rows").GetInt32();
            int frame=Math.Clamp((int)MathF.Floor(EvaluateCurve(uv.GetProperty("frameCurve"),t)*columns*rows),0,columns*rows-1);
            if(frame!=p.SheetFrame){p.Material.SetShaderParameter("sheet_grid",new Vector2(columns,rows));p.Material.SetShaderParameter("sheet_cell",new Vector2(frame%columns,rows-1-frame/columns));p.SheetFrame=frame;}
        }
    }
    public void StopCast(long castId,uint casterId=0)
    {for(int i=_active.Count-1;i>=0;i--)if(_active[i].Cast==castId&&(casterId==0||_active[i].Caster==casterId))RemoveAt(i,"cast-stopped");}
    public void Despawn(uint entityId,uint generation=0)
    {for(int i=_active.Count-1;i>=0;i--){var b=_active[i];if(b.Caster==entityId&&(generation==0||generation==b.CasterGeneration)||b.Target==entityId&&(generation==0||generation==b.TargetGeneration))RemoveAt(i,"entity-despawned");}}
    public void Stop(long handle)
    {int i=_active.FindIndex(x=>x.Handle==handle);if(i>=0)RemoveAt(i,"explicit-stop");}
    public void Clear()
    {for(int i=_active.Count-1;i>=0;i--)RemoveAt(i,"clear");_seen.Clear();_history.Clear();}
    private void RemoveAt(int index,string reason)
    {
        var b=_active[index];_active.RemoveAt(index);
        foreach(var p in b.Particles)if(GodotObject.IsInstanceValid(p.Mesh))SourceRenderOrder.Forget(p.Mesh);
        if(GodotObject.IsInstanceValid(b.Root))b.Root.QueueFree();ReleasedCount++;Released?.Invoke(b.Handle,reason);
    }
    public override void _ExitTree(){Clear();_textures.Clear();_shader=null;_quad=null;}
    public ParticleSample[] Samples()=>_active.SelectMany(b=>b.Particles.Select(p=>new ParticleSample(b.Handle,Text(p.Definition,"sourceFileId"),p.Mesh.Visible,p.Mesh.GlobalPosition,p.Mesh.GlobalBasis.Scale,p.SheetFrame))).ToArray();
    public Vector3? RootLocalPosition(long handle)=>_active.Find(x=>x.Handle==handle)?.Root.Position;
    private ArrayMesh Quad()
    {
        if(_quad is not null)return _quad;
        var arrays=new Godot.Collections.Array();arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex]=new[]{new Vector3(-.5f,-.5f,0),new Vector3(.5f,-.5f,0),new Vector3(.5f,.5f,0),new Vector3(-.5f,.5f,0)};
        arrays[(int)Mesh.ArrayType.TexUV]=new[]{new Vector2(0,0),new Vector2(1,0),new Vector2(1,1),new Vector2(0,1)};
        arrays[(int)Mesh.ArrayType.Index]=new[]{0,2,1,0,3,2};_quad=new ArrayMesh();_quad.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);return _quad;
    }
    private ShaderMaterial Material(JsonElement d)
    {
        string path=Text(d,"texture");if(!Regex.IsMatch(path,"^textures/[a-f0-9]{64}\\.png$"))throw new InvalidDataException("unsafe-source-texture");
        if(!_textures.TryGetValue(path,out var texture))
        {
            using var image=Image.LoadFromFile(ProjectSettings.GlobalizePath(AssetRoot+path));if(image is null||image.IsEmpty())throw new InvalidDataException("source-texture-missing");
            image.GenerateMipmaps();texture=ImageTexture.CreateFromImage(image);_textures[path]=texture;
        }
        _shader??=new Shader{Code="shader_type spatial;\nrender_mode unshaded,cull_disabled,fog_disabled,blend_mix,depth_draw_never;\n"+
            "uniform sampler2D original_texture : source_color,filter_linear_mipmap,repeat_enable;\nuniform vec4 original_tint : source_color=vec4(1.0);\n"+
            "uniform vec2 original_scale=vec2(1.0);\nuniform vec2 original_offset=vec2(0.0);\nuniform vec2 sheet_grid=vec2(1.0);\nuniform vec2 sheet_cell=vec2(0.0);\n"+
            "void fragment(){vec2 uv=((UV+sheet_cell)/sheet_grid)*original_scale+original_offset;vec4 c=texture(original_texture,vec2(uv.x,1.0-uv.y))*original_tint;ALBEDO=c.rgb;ALPHA=c.a;}"};
        var m=new ShaderMaterial{Shader=_shader};var tint=d.GetProperty("tint");var scale=d.GetProperty("uvScale");var offset=d.GetProperty("uvOffset");
        m.SetShaderParameter("original_texture",texture);m.SetShaderParameter("original_tint",new Color(tint[0].GetSingle(),tint[1].GetSingle(),tint[2].GetSingle(),tint[3].GetSingle()));
        m.SetShaderParameter("original_scale",new Vector2(scale[0].GetSingle(),scale[1].GetSingle()));m.SetShaderParameter("original_offset",new Vector2(offset[0].GetSingle(),offset[1].GetSingle()));return m;
    }
    private static float Number(JsonElement e,string name)=>e.GetProperty(name).GetSingle();
    private static string Text(JsonElement e,string name)=>e.TryGetProperty(name,out var p)&&p.ValueKind==JsonValueKind.String?p.GetString()!:"";
    private static Vector3 Vector(JsonElement a)=>new(a[0].GetSingle(),a[1].GetSingle(),a[2].GetSingle());
    public static float EvaluateCurve(JsonElement c,float t)
    {
        float scalar=Number(c,"scalar");if(c.GetProperty("mode").GetInt32()==0)return scalar;var ks=c.GetProperty("keys");
        if(t<=Number(ks[0],"time"))return scalar*Number(ks[0],"value");
        for(int i=1;i<ks.GetArrayLength();i++)
        {
            var a=ks[i-1];var b=ks[i];if(t>Number(b,"time"))continue;float h=Number(b,"time")-Number(a,"time"),u=(t-Number(a,"time"))/h;
            return scalar*((2*u*u*u-3*u*u+1)*Number(a,"value")+(u*u*u-2*u*u+u)*h*Number(a,"outSlope")+(-2*u*u*u+3*u*u)*Number(b,"value")+(u*u*u-u*u)*h*Number(b,"inSlope"));
        }
        return scalar*Number(ks[ks.GetArrayLength()-1],"value");
    }
}
