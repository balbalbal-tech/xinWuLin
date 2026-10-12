using Godot;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
using V3 = System.Numerics.Vector3;

namespace Jianxia2.Client.QA;

/// <summary>Prepared QA. Kernel checks use controlled trajectories; VerifyFrames
/// consumes endpoints captured from the caller's real animated Actor. Neither creates a cast.</summary>
internal static class ZhanmoTrailChecks
{
    internal sealed record Frame(float Delta, V3 Start, V3 End, ZhanmoTrailGeometry.State State);
    internal static IReadOnlyList<string> RunGeometry()
    {
        var passed = new List<string>();
        void Check(string label, bool value) { if (!value) throw new InvalidDataException("zhanmo_geometry:" + label); passed.Add(label); }
        var a = new V3(1, 2, 3); var b = new V3(1, 4, 3); var g = new ZhanmoTrailGeometry(); g.Activate(a, b);
        var frames = new List<Frame> { new(0, a, b, g.Snapshot()) }; var s = g.Snapshot();
        Check("initial_two_snapshots_fifteen_controls", s.SnapshotCount == 2 && s.ControlPositions.Length == 15 && s.SegmentDistances.Length == 14);
        Check("exact_ninety_vertices", s.Vertices.Length == 90);
        Check("exact_348_indices", s.Indices.Length == 348);
        Check("initial_fixed_width", s.TrailWidth == 2f);
        Check("initial_untouched_control_normal", s.ControlNormals[0] == b - a && s.ControlNormals[1] == b - a && s.ControlNormals[2] == a - b);
        Check("uv_original_end_29_over_30", s.Uvs[87].X == 0 && s.Uvs[88].X == .5f && s.Uvs[89].X == 1 && s.Uvs[89].Y == 29f / 30f);
        Check("white_vertex_colors", s.Colors.All(c => c == System.Numerics.Vector4.One));
        Check("original_first_indices", s.Indices.Take(12).SequenceEqual(new[] {3,4,0,4,1,0,4,5,1,5,2,1}));
        Check("original_last_indices", s.Indices.TakeLast(12).SequenceEqual(new[] {87,88,84,88,85,84,88,89,85,89,86,85}));
        g.Advance(1f / 60f, a, b); frames.Add(new(1f/60f, a, b, g.Snapshot()));
        Check("equal_interval_does_not_record", g.RecordedSamples == 0);
        g.Advance(.0001f, a + V3.UnitX, b + V3.UnitX); frames.Add(new(.0001f, a + V3.UnitX, b + V3.UnitX, g.Snapshot()));
        Check("strict_above_interval_records_once", g.RecordedSamples == 1 && g.Snapshot().SnapshotCount == 3);
        Check("record_discards_elapsed_remainder", g.Snapshot().ElapsedSinceSample == 0f);
        g.Advance(.5f, a + V3.UnitZ, b + V3.UnitZ); frames.Add(new(.5f, a + V3.UnitZ, b + V3.UnitZ, g.Snapshot()));
        Check("large_delta_no_catchup", g.RecordedSamples == 2 && g.Snapshot().SnapshotCount == 4);
        for (var i = 0; i < 32; i++)
        {
            var start = a + new V3(i * .07f, MathF.Sin(i * .1f), i * -.04f);
            var end = start + new V3(MathF.Sin(i * .2f) * 3f, MathF.Cos(i * .2f) * 3f, .1f);
            g.Advance(.02f, start, end); frames.Add(new(.02f, start, end, g.Snapshot()));
        }
        s = g.Snapshot(); Check("snapshot_bound_fifteen", s.SnapshotCount == 15);
        Check("width_stays_at_initial_value", s.TrailWidth == 2f);
        VerifyFrames(frames); Check("every_trajectory_vertex_matches_reference", true);
        Check("curved_trajectory_not_static", s.Vertices.Where((v,i) => v != frames[0].State.Vertices[i]).Count() > 60);
        Check("catmul_explicit_endpoints", ZhanmoTrailGeometry.CatmulRom(V3.Zero, a, b, V3.One, 0) == a && ZhanmoTrailGeometry.CatmulRom(V3.Zero, a, b, V3.One, 1) == b);
        var copy = g.Snapshot(); copy.Vertices[0] = new(900, 900, 900); Check("snapshot_mutation_cannot_change_kernel", g.Snapshot().Vertices[0] != copy.Vertices[0]);
        g.StopSmoothly(.25f); g.Advance(.125f, a, b); Check("fade_reduces_length_parameter", g.Snapshot().FadeT == .5f && g.Active);
        Check("fade_does_not_invent_alpha", g.Snapshot().Colors.All(c => c.W == 1));
        g.Advance(.125f, a, b); Check("fade_zero_still_active", g.Active && g.Snapshot().FadeT == 0f);
        g.Advance(.001f, a, b); Check("fade_negative_deactivates", !g.Active);
        var count = g.RecordedSamples; g.Advance(.5f, a, b); Check("inactive_does_not_append", g.RecordedSamples == count);
        g.Activate(a + V3.One, b + V3.One); Check("reactivation_rebases_retained_history", g.Active && g.Snapshot().SnapshotCount == 15 && g.Snapshot().ControlPositions.All(p => p == (a + b) / 2 + V3.One));
        Check("negative_delta_rejected", Reject(() => g.Advance(-1, a, b)));
        Check("nan_endpoint_rejected", Reject(() => g.Advance(0, new(float.NaN,0,0), b)));
        Check("zero_initial_width_rejected", Reject(() => new ZhanmoTrailGeometry().Activate(a,a)));
        Check("nonpositive_fade_rejected", Reject(() => g.StopSmoothly(0)));
        return passed;
    }
    /// <summary>Call only with a fresh actual native Actor and a callback that advances
    /// its original act_j2 sampler. Uses real process frames so bone attachments settle.</summary>
    internal static async Task<IReadOnlyList<string>> RunNodeLifecycle(Node root, ActorView caster, Action<float> advanceOriginalPose)
    {
        var passed = new List<string>();
        void Check(string name,bool value) { if (!value) throw new InvalidDataException("zhanmo_native_trail:"+name); passed.Add(name); }
        ZhanmoWeaponTrail? trail = null; var parent = caster.GetParent(); var original = caster.Transform;
        try
        {
            advanceOriginalPose(0); await root.ToSignal(root.GetTree(), SceneTree.SignalName.ProcessFrame);
            trail = new(); root.AddChild(trail); trail.Initialize(caster);
            Check("actual_socket_prefab_endpoints", ExactSocketEndpoints(trail,caster));
            Check("actual_mesh_90_348", trail.VertexCount==90 && trail.IndexCount==348 && !trail.Finished);
            var frames = new List<Frame>{Capture(trail,0)};
            for(var i=0;i<20;i++)
            {
                advanceOriginalPose(.02f); await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
                trail.Advance(.02f); frames.Add(Capture(trail,.02f));
                if(!ExactSocketEndpoints(trail,caster)) throw new InvalidDataException("zhanmo_native_live_endpoint");
            }
            VerifyFrames(frames); Check("actual_animated_vertices_match_xft_reference",true);
            Check("actual_animated_trajectory_moves",frames.Skip(1).Any(f=>V3.Distance(f.Start,frames[0].Start)>.00001f||V3.Distance(f.End,frames[0].End)>.00001f));
            Check("world_mesh_identity", trail.TopLevel && trail.GlobalTransform.IsEqualApprox(Transform3D.Identity));
            trail.Advance(.6f); Check("configured_one_second_retires",trail.Finished && !trail.Snapshot().Active);
            trail.Retire(); Check("retire_is_idempotent",trail.Finished);
            trail.QueueFree(); await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
            trail = new();root.AddChild(trail);trail.Initialize(caster);
            // Socket-only exit first: Actor._ExitTree later releases its real model.
            // Never reuse that exited actor to initialize another trail.
            var socket=caster.ResolveZhanmoReadySocket()!;var socketParent=socket.GetParent();var socketTransform=socket.Transform;
            socketParent.RemoveChild(socket);socketParent.AddChild(socket);socket.Transform=socketTransform;
            Check("same_frame_socket_exit_retires",trail.Finished);
            trail.QueueFree(); await root.ToSignal(root.GetTree(),SceneTree.SignalName.ProcessFrame);
            trail = new();root.AddChild(trail);trail.Initialize(caster);
            parent.RemoveChild(caster);parent.AddChild(caster);caster.Transform=original;
            Check("same_frame_caster_exit_retires",trail.Finished);
            return passed;
        }
        finally
        {
            if(trail is not null&&GodotObject.IsInstanceValid(trail)){trail.Retire();if(!trail.IsQueuedForDeletion())trail.QueueFree();}
            if(GodotObject.IsInstanceValid(caster)) { if(caster.GetParent() is null&&GodotObject.IsInstanceValid(parent))parent.AddChild(caster);caster.Transform=original; }
        }
    }
    internal static Frame Capture(ZhanmoWeaponTrail trail, float delta) => new(delta,
        new(trail.StartWorld.X, trail.StartWorld.Y, trail.StartWorld.Z), new(trail.EndWorld.X, trail.EndWorld.Y, trail.EndWorld.Z), trail.Snapshot());
    internal static bool ExactSocketEndpoints(ZhanmoWeaponTrail trail, ActorView caster)
    {
        var socket = caster.ResolveZhanmoReadySocket(); if (socket is null) return false;
        // Independent precomposed endpoints after original SpellEffect clears child translation.
        var start = socket.GlobalTransform * new Vector3(.0016f, 0f, .04f);
        var end = socket.GlobalTransform * new Vector3(-.9248f, -.0192f, .0352f);
        return trail.StartWorld.DistanceTo(start) < .00001f && trail.EndWorld.DistanceTo(end) < .00001f;
    }
    internal static void VerifyFrames(IReadOnlyList<Frame> frames)
    {
        if (frames.Count < 2 || frames[0].Delta != 0) throw new InvalidDataException("zhanmo_reference_frames");
        var r = new OriginalReference(frames[0].Start, frames[0].End); Compare(r, frames[0].State);
        for (var i = 1; i < frames.Count; i++) { var f = frames[i]; r.Advance(f.Delta, f.Start, f.End); Compare(r, f.State); }
    }
    private static void Compare(OriginalReference r, ZhanmoTrailGeometry.State got)
    {
        var v = r.Vertices();
        if (r.Snapshots.Count != got.SnapshotCount || r.Samples != got.RecordedSamples || MathF.Abs(r.Elapsed - got.ElapsedSinceSample) > .000001f || v.Length != got.Vertices.Length)
            throw new InvalidDataException("zhanmo_reference_state");
        for (var i=0;i<v.Length;i++) if (V3.Distance(v[i],got.Vertices[i])>.00002f) throw new InvalidDataException("zhanmo_reference_vertex:"+i);
    }
    private static bool Reject(Action a) { try { a(); return false; } catch (ArgumentException) { return true; } catch (InvalidDataException) { return true; } }
    // Independent direct transcription of original snapshot + Spline/SplineControlPoint
    // operations. It does not call the production CatmulRom/Segment/Interpolate helpers.
    private sealed class OriginalReference
    {
        internal readonly List<(V3 Start,V3 End)> Snapshots = new();
        private readonly V3[] _p = new V3[15], _n = new V3[15]; private readonly float[] _d = new float[14];
        private readonly float _width; internal float Elapsed; internal int Samples;
        internal OriginalReference(V3 a,V3 b) { _width=V3.Distance(a,b);Snapshots.Add((a,b));Snapshots.Add((a,b));Array.Fill(_p,(a+b)/2f);Array.Fill(_n,a-b);Refresh(); }
        internal void Advance(float delta,V3 a,V3 b)
        { Snapshots[0]=(a,b);Elapsed+=delta;if(Elapsed>1f/60f){Elapsed=0;if(Snapshots.Count==15)Snapshots.RemoveAt(14);Snapshots.Insert(1,(a,b));Samples++;}Refresh(); }
        private void Refresh() { for(var i=0;i<Snapshots.Count;i++){var e=Snapshots[i];_p[i]=(e.Start+e.End)/2;_n[i]=e.End-e.Start;}_d[0]=0;for(var i=1;i<14;i++)_d[i]=_d[i-1]+V3.Distance(_p[i],_p[i-1]); }
        internal V3[] Vertices()
        {
            var output=new V3[90];for(var i=0;i<30;i++)
            {
                float target=(float)i/30*_d[13];int selected=0;while(selected<14&&_d[selected]<target)selected++;
                int p=selected==0?0:selected-1;float f=selected==0?0:(target-_d[p])/(_d[selected]-_d[p]);
                var center=Point(_p,p,f);var n=Point(_n,p,f);float length=n.Length();var half=length>.00001f?n/length*_width*.5f:V3.Zero;
                output[i*3]=center+half;output[i*3+1]=center;output[i*3+2]=center-half;
            }return output;
        }
        private static V3 Point(V3[] a,int p,float f)
        {
            V3 x=a[Math.Max(p-1,0)],y=a[p],z=a[Math.Min(p+1,14)],w=a[Math.Min(p+2,14)];
            static float C(float a,float b,float c,float d,float t)
            {double A=-.5*a+1.5*b-1.5*c+.5*d,B=(double)a-2.5*b+2.0*c-.5*d,C=-.5*a+.5*c;return(float)(((A*t+B)*t+C)*t+b);}
            return new(C(x.X,y.X,z.X,w.X,f),C(x.Y,y.Y,z.Y,w.Y,f),C(x.Z,y.Z,z.Z,w.Z,f));
        }
    }
}
