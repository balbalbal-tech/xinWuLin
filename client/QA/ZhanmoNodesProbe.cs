using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.QA;

// Source-component acceptance only. Real TCP/normal HUD is a separate scene.
// The separate scheduling-negative helper uses explicitly synthetic Saved records;
// these never enter the independent real HUD/TCP fixture.
public partial class ZhanmoNodesProbe : Node3D
{
    private readonly List<string> _checks = [];
    private readonly List<object> _samples = [];
    private readonly List<ZhanmoUnityVisuals> _running = [];
    private string _phase = "starting", _output = "";
    private bool _ownsOutput;
    public override void _Process(double delta)
    {
        foreach (var m in _running.ToArray()) if (GodotObject.IsInstanceValid(m) && m.IsInsideTree() && !m.IsQueuedForDeletion()) m.Advance(m.CastOwner, delta);
    }
    private static IEnumerable<Node> Nodes(Node n) { yield return n; foreach (Node c in n.GetChildren()) foreach (var p in Nodes(c)) yield return p; }
    private static float[] Q(Quaternion q) => [q.X,q.Y,q.Z,q.W];
    private static float[] V(Vector3 v) => [v.X,v.Y,v.Z];
    private async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
    private async Task Until(Func<bool> done, string phase, double seconds = 5)
    {
        _phase = phase; ulong start = Time.GetTicksMsec();
        while (!done()) { if (Time.GetTicksMsec()-start > seconds*1000) throw new TimeoutException(phase); await Frame(); }
    }
    private void Check(bool value, string label)
    {
        _phase = label; Flush("before_assertion", new { label, value });
        if (!value) throw new InvalidDataException(label);
        _checks.Add(label); GD.Print("PASS ZHANMO_NODES " + label);
    }
    private void Flush(string phase, object? data = null)
    {
        if (!_ownsOutput) return;
        _samples.Add(new { phase, frame = Engine.GetProcessFrames(), data });
        if (_samples.Count > 256) throw new InvalidDataException("sample_bound");
        using var f = new FileStream(Path.Combine(_output,$"checkpoint-{_samples.Count:D3}.json"),FileMode.CreateNew,System.IO.FileAccess.Write,FileShare.Read);
        JsonSerializer.Serialize(f,new { assertions = _checks, observations = _samples }); f.Flush(true);
    }
    private ActorView Actor(Node3D root, uint id, string model, Vector3 position)
    {
        var actor = new ActorView(); root.AddChild(actor); actor.Initialize(id,"",model,Colors.White,true); actor.UpdateState(position,false,false,true); return actor;
    }
    private async Task Avatar(int body)
    {
        string prefix = body == 1011 ? "male" : "female";
        var root = new Node3D(); AddChild(root);
        var caster = Actor(root,1,ZhanmoSourceData.ModelPathFor(body),new(-.5f,0,0));
        var target = Actor(root,105004,"res://assets/characters/monster_10019.gltf",new(.5f,0,0));
        var wrapper = new ZhanmoUnityVisuals(); root.AddChild(wrapper); _running.Add(wrapper);
        int callbacks = 0, retirements = 0; double? castAge = null;
        try
        {
            Check(wrapper.Begin(1,caster,target,_=>{callbacks++;castAge=wrapper.Age;},_=>retirements++),prefix+"_actual_original_layers_begin");
            var animation = Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(n=>!n.Finished);
            var trail = Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Single();
            var sound = Nodes(wrapper).OfType<AudioStreamPlayer>().Single();
            var data = animation.Data!;
            Flush(prefix+"_started",new { body, model=caster.ModelPath, clip=data.ClipName, tracks=animation.BoundTrackCount,
                vertices=trail.VertexCount,indices=trail.IndexCount,soundCount=wrapper.SoundCount,soundPlaying=sound.Playing,
                streamType=sound.Stream?.GetType().Name,streamLength=sound.Stream?.GetLength(),diagnostic=wrapper.Diagnostic });
            Check(data.AppearanceId==body&&animation.BoundTrackCount==123&&data.Tracks.Select(t=>t.Path).Distinct().Count()==41,prefix+"_correct_body_123_tracks_41_bones");
            Check(caster.ResolveZhanmoReadySocket() is { } socket&&caster.IsAncestorOf(socket)&&socket.Name=="$youshou",prefix+"_own_right_hand_socket");
            Check(!trail.Finished&&trail.VertexCount==90&&trail.IndexCount==348,prefix+"_original_xft_mesh_90_348");
            Check(sound.Stream is AudioStreamOggVorbis&&sound.Stream.GetLength()>0&&sound.Playing&&wrapper.SoundCount==1,prefix+"_own_channel_zmdf_stream_once");
            string armPath=data.Tracks.First(t=>t.Kind=="Rotation"&&t.BoneName=="Bip001 R UpperArm").Path;
            var first=animation.ReadBoundPose(armPath)??throw new InvalidDataException("pose_unavailable");
            double? animationEnd=null,trailEnd=null; animation.TreeExiting+=()=>animationEnd=animation.Age; trail.TreeExiting+=()=>trailEnd=trail.Age;
            var firstVertices=trail.Snapshot().Vertices;
            await Until(()=>wrapper.Age>=.20,prefix+"_natural_early_frame");
            var middle=animation.ReadBoundPose(armPath)??throw new InvalidDataException("middle_pose_unavailable");
            Flush(prefix+"_early",new { age=wrapper.Age, first=Q(first.Rotation),middle=Q(middle.Rotation),callbacks,trailAge=trail.Age,startWorld=V(trail.StartWorld),endWorld=V(trail.EndWorld) });
            Check(first.Rotation!=middle.Rotation&&caster.CurrentClip==data.ClipName,prefix+"_natural_original_bone_pose_changes");
            Check(trail.Snapshot().Vertices.Where((v,i)=>v!=firstVertices[i]).Any(),prefix+"_natural_ready_geometry_changes");
            Check(callbacks==0&&wrapper.Age<ZhanmoPresentationClock.CastStartSeconds,prefix+"_no_early_cast_point");
            await Until(()=>callbacks==1,prefix+"_natural_default_cast_point");
            Flush(prefix+"_cast_point",new { castAge,age=wrapper.Age,callbacks,wrapper.CastDue });
            Check(castAge>=.666&&castAge<1.2&&wrapper.CastDue,prefix+"_default_cast_point_once_at_666ms");
            await Until(()=>wrapper.Age>=1.2,prefix+"_natural_source_tail");
            Flush(prefix+"_tail",new { animationEnd,animationFinished=animation.Finished,trailAge=trail.Age,trailFinished=trail.Finished,
                activeNodes=wrapper.ActiveNodeCount,callbacks,retirements,clip=caster.CurrentClip });
            Check(animation.Finished&&animationEnd>=1&&trail.Finished&&trail.Age>=1&&wrapper.ActiveNodeCount==0,prefix+"_original_one_second_animation_and_ready_end");
            Check(callbacks==1&&retirements==0&&caster.CurrentClip=="idle",prefix+"_no_repeat_and_original_idle_restored");
            Check(!wrapper.Begin(1,caster,target,_=>callbacks++,_=>retirements++),prefix+"_old_owner_cannot_replay");
            Check(wrapper.Begin(2,caster,target,_=>callbacks++,_=>retirements++),prefix+"_new_owner_may_start");
            var parent=target.GetParent();parent.RemoveChild(target);parent.AddChild(target);
            Flush(prefix+"_exit",new { wrapper.Active,wrapper.SoundPlaying,wrapper.ActiveNodeCount,callbacks,retirements });
            Check(!wrapper.Active&&!wrapper.SoundPlaying&&wrapper.ActiveNodeCount==0&&retirements==1,prefix+"_same_frame_target_exit_retires");
            await Frame(); await Frame();
            Check(callbacks==1,prefix+"_retired_owner_no_delayed_callback");
        }
        finally { _running.Remove(wrapper); if(GodotObject.IsInstanceValid(wrapper))wrapper.Retire(wrapper.CastOwner);root.QueueFree();await Frame();await Frame(); }
    }
    private async Task TrailLifecycle()
    {
        var root = new Node3D(); AddChild(root);
        var caster = Actor(root, 1, ZhanmoSourceData.ModelPathFor(1011), Vector3.Zero);
        ZhanmoSourceAnimation? animation = null;
        try
        {
            if (!caster.TryReserveZhanmoAnimationOwner(out long owner)) throw new InvalidDataException("trail_actor_owner");
            animation = new ZhanmoSourceAnimation { AutomaticAdvance = false }; caster.AddChild(animation);
            if (!animation.Initialize(caster, ZhanmoSourceData.Load(1011), owner)) throw new InvalidDataException("trail_actor_original_animation");
            var labels = await ZhanmoTrailChecks.RunNodeLifecycle(root, caster, delta => animation.Advance(delta));
            foreach (string label in labels) Check(true, "trail_native_" + label);
            Flush("trail_native_complete", new { checks = labels.Count, actualActor = true, controlledPoseDeltas = true });
        }
        finally
        {
            if (animation is not null && GodotObject.IsInstanceValid(animation)) animation.Stop();
            root.QueueFree(); await Frame(); await Frame();
        }
    }
    private void Clock()
    {
        var c=new ZhanmoPresentationClock();
        Check(!c.Advance(.665)&&!c.CastDue,"clock_before_default_cast");
        Check(c.Advance(.001)&&c.CastDue,"clock_exact_default_cast_once");
        Check(!c.Advance(1)&&c.Age>=1.666,"clock_never_repeats");
        c=new();Check(!c.Advance(double.NaN)&&!c.Advance(double.PositiveInfinity)&&!c.Advance(-1)&&c.Age==0,"clock_nonfinite_negative_rejected");
        c.Cancel();Check(!c.Advance(1)&&c.Age==0,"clock_cancelled_no_callback");
    }
    public override async void _Ready()
    {
        bool passed=false;string? error=null;
        try
        {
            _output=OS.GetEnvironment("JIANXIA_ZHANMO_NODES_OUTPUT");
            if(!Path.IsPathFullyQualified(_output)||Directory.Exists(_output)||File.Exists(_output))throw new InvalidDataException("fresh_absolute_output_required");
            Directory.CreateDirectory(_output);_ownsOutput=true;
            Clock();foreach(string label in ZhanmoTrailChecks.RunGeometry())Check(true,"geometry_"+label);
            await Avatar(1011);await Avatar(10212);await TrailLifecycle();
            var scheduleRoot=new Node3D();AddChild(scheduleRoot);
            foreach(string label in ZhanmoSchedulingChecks.Run(scheduleRoot))Check(true,"schedule_"+label);
            await Frame();await Frame();passed=true;
        }
        catch(Exception e){error=e.GetType().Name+":"+e.Message;GD.PushError("ZHANMO_NODES "+error);}
        finally
        {
            if(_ownsOutput)File.WriteAllText(Path.Combine(_output,"RESULT.json"),JsonSerializer.Serialize(new {
                schema="zhanmo-source-nodes-v1",passed,error,phase=_phase,checks=_checks.Count,assertions=_checks,
                observations=_samples,actualNativeActors=true,actualWire=false,syntheticSavedReplies=true,
                actualPixels=false,actualAudibility=false,defaultTableTiming=true,luaOverrideVerified=false,
                goHitAddressableBound=false },new JsonSerializerOptions{WriteIndented=true}));
            GD.Print("ZHANMO_NODES "+(passed?"PASS":"FAIL")+" checks="+_checks.Count);GetTree().Quit(passed?0:1);
        }
    }
}
