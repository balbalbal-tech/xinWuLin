using Godot;
namespace Jianxia2.Client.SkillVisual.QA;

public partial class LuohanUnityVisualAcceptance
{
    // Independent Unity vector oracle: rotate Z, then X, then Y; reflect the final vector.
    private static Vector3 UnityEulerVector(Vector3 v, Vector3 d)
    {
        float x = Mathf.DegToRad(d.X), y = Mathf.DegToRad(d.Y), z = Mathf.DegToRad(d.Z);
        var a = new Vector3(Mathf.Cos(z)*v.X-Mathf.Sin(z)*v.Y, Mathf.Sin(z)*v.X+Mathf.Cos(z)*v.Y, v.Z);
        var b = new Vector3(a.X, Mathf.Cos(x)*a.Y-Mathf.Sin(x)*a.Z, Mathf.Sin(x)*a.Y+Mathf.Cos(x)*a.Z);
        return new Vector3(Mathf.Cos(y)*b.X+Mathf.Sin(y)*b.Z, b.Y, -Mathf.Sin(y)*b.X+Mathf.Cos(y)*b.Z);
    }
    private static Vector3 Reflect(Vector3 v) => new(v.X,v.Y,-v.Z);
    private void VerifyAuthoredTransformContracts(Action<bool,string> check)
    {
        var rng = new Random(11069);
        for (int i = 0; i < 128; i++)
        {
            var d = new Vector3(rng.Next(-180,181),rng.Next(-180,181),rng.Next(-180,181));
            var v = new Vector3((float)rng.NextDouble(),(float)rng.NextDouble(),(float)rng.NextDouble());
            check((SourceCastEffectTransform.Euler(d)*Reflect(v)).IsEqualApprox(Reflect(UnityEulerVector(v,d))), "authored_euler_reflection_oracle_"+i);
        }
        var owner = new Node3D(); AddChild(owner);
        var socket = new Node3D { Position = new Vector3(1,2,3), RotationDegrees = new Vector3(60,20,0) }; owner.AddChild(socket);
        var pose = new SourceCastEffectPlayer.Pose(new Quaternion(Vector3.Up, .7f), new Vector3(-3,0,4));
        var actor = new SourceCastEffectPlayer.Actor(owner, _ => socket, () => pose);
        var player = new SourceCastEffectPlayer { AutomaticAdvance = false }; AddChild(player); player.Activate(1);
        player.Register("transform_fixture", new(() => new Node3D { Scale = new Vector3(2,3,4) }, 1.5, RootOnlyScaleVerified: true));
        player.Register("unknown_scale_fixture", new(() => new Node3D(), 1.5));
        player.Register("top_level_fixture", new(() => new Node3D { TopLevel=true }, 1.5));
        player.Register("ambiguous_scale_fixture", new(() => new Node3D { Basis=Basis.Identity.Scaled(new Vector3(-1,2,3)) }, 1.5));
        player.Register("mixed_scale_fixture", new(() => new Node3D { Basis=Basis.Identity.Scaled(new Vector3(-1,2,3)) }, 1.5,
            SourceRootScale:new Vector3(-1,2,3)));
        player.Register("zero_scale_fixture", new(() => new Node3D { Basis=Basis.Identity.Scaled(new Vector3(0,2,3)) }, 1.5));
        var b = SourceCastEffectBinding.Parse("transform_fixture|false|self|null|0|0|Rotate|0|1,2,3|15,25,35|2|false")[0];
        long cast = 1;
        Vector3 Expected(Vector3 v)
        {
            // Quaternion action oracle from cross products, independent of Basis conversion.
            var q = pose.UnityRotationReal; var u = new Vector3(q.X,q.Y,q.Z);
            var a = v + 2*q.W*u.Cross(v) + 2*u.Cross(u.Cross(v));
            var e = b.Rotation; if (pose.UnityDirectionReal.X < 0) e.X = -e.X;
            return Reflect(UnityEulerVector(a,e));
        }
        check(player.PlayBeforeAnimation(1,cast,new[]{b},actor,null,()=>{}), "authored_world_transform_admitted");
        var visual = player.Visuals.Single(); var p = socket.GlobalPosition + Reflect(new Vector3(-.2f,2,4.6f));
        check(visual.GlobalPosition.IsEqualApprox(p), "world_offset_normalized_direction_not_socket_local");
        check((visual.GlobalBasis*Vector3.Right).IsEqualApprox(Expected(Vector3.Right)*2)
            && (visual.GlobalBasis*Vector3.Up).IsEqualApprox(Expected(Vector3.Up)*3)
            && (visual.GlobalBasis*Vector3.Back).IsEqualApprox(Expected(new Vector3(0,0,-1))*4), "authored_euler_left_x_flip_times_unamended_real_rotation_preserves_nonuniform_default");
        var original = visual.GlobalTransform; socket.RotateY(.3f); owner.Position += Vector3.Right; player.Advance(0);
        check(visual.GlobalTransform.IsEqualApprox(original), "world_transform_does_not_follow_or_double_amend"); player.Cancel(cast++);
        foreach (var entry in new[]{("mixed_scale_fixture",new Vector3(-1,2,3)),("zero_scale_fixture",new Vector3(0,2,3))})
        {
            check(player.PlayBeforeAnimation(1,cast,new[]{b with { Names=new[]{entry.Item1}, NoRotation=true, DirectionalOffset=0 }},actor,null,()=>{}), "default_scale_metadata_admitted_"+entry.Item1);
            check(player.Visuals.Single().GlobalBasis.IsEqualApprox(Basis.Identity.Scaled(entry.Item2)), "default_scale_preserved_"+entry.Item1);
            player.Cancel(cast++);
        }
        foreach (float scale in new[]{0f,1f,2f,-2f})
        {
            var no = b with { Scale=scale, NoRotation=true, Follow=true };
            check(player.PlayBeforeAnimation(1,cast,new[]{no},actor,null,()=>{}), "authored_follow_scale_admitted_"+scale);
            visual=player.Visuals.Single(); socket.RotateZ(.2f); player.Advance(0);
            var expected = scale==0 ? new Vector3(2,3,4) : Vector3.One*scale;
            check(visual.Position.IsZeroApprox() && visual.GlobalBasis.IsEqualApprox(Basis.Identity.Scaled(expected)), "follow_discards_both_offsets_no_rotation_overrides_euler_signed_scale_"+scale);
            player.Cancel(cast++);
        }
        foreach (bool follows in new[]{false,true})
        {
            var zeroEuler = b with { Follow=follows, Scale=1, Rotation=Vector3.Zero, DirectionalOffset=0 };
            check(player.PlayBeforeAnimation(1,cast,new[]{zeroEuler},actor,null,()=>{}), "zero_euler_admitted_"+follows);
            check(player.Visuals.Single().Basis.IsEqualApprox(Basis.Identity)
                && player.Visuals.Single().GlobalBasis.IsEqualApprox(follows ? socket.GlobalBasis : Basis.Identity), "zero_euler_resets_local_rotation_"+follows);
            player.Cancel(cast++);
        }
        var followed = b with { Follow=true, Scale=1 };
        check(player.PlayBeforeAnimation(1,cast,new[]{followed},actor,null,()=>{}), "following_authored_rotation_admitted");
        visual=player.Visuals.Single(); var localBasis=visual.Basis; socket.RotateY(.2f); player.Advance(0);
        check(visual.Position.IsZeroApprox() && visual.Basis.IsEqualApprox(localBasis) && visual.GlobalBasis.IsEqualApprox(socket.GlobalBasis*localBasis), "following_authored_world_rotation_becomes_socket_relative_after_load"); player.Cancel(cast++);
        var delayed = b with { DelayMs=100, DelayTimeGetPos=false, Scale=1 };
        var captured=socket.GlobalPosition;
        check(player.PlayBeforeAnimation(1,cast,new[]{delayed},actor,null,()=>{}), "delayed_pose_admitted");
        pose=pose with { UnityDirectionReal=new Vector3(0,0,10), UnityRotationReal=Quaternion.Identity }; owner.Position+=Vector3.Right; player.Advance(.1);
        check(player.Visuals.Single().GlobalPosition.IsEqualApprox(captured+Reflect(b.Offset+new Vector3(0,0,2))), "position_capture_but_pose_sampled_at_load_finish"); player.Cancel(cast++);
        check(player.PlayBeforeAnimation(1,cast,new[]{delayed with { DurationMs=250 }},actor,null,()=>{}), "overshot_delay_admitted");
        player.Advance(.8); check(player.ActiveCount==1, "overshot_delay_starts_fresh_lifetime_at_load");
        player.Advance(.249); check(player.ActiveCount==1, "delayed_duration_not_backdated");
        player.Advance(.0011); check(player.ActiveCount==0, "delayed_duration_expires_from_load_finish"); cast++;
        delayed=delayed with { DelayTimeGetPos=true };
        check(player.PlayBeforeAnimation(1,cast,new[]{delayed},actor,null,()=>{}), "delayed_recapture_transform_admitted"); owner.Position+=Vector3.Right; player.Advance(.1);
        check(player.Visuals.Single().GlobalPosition.IsEqualApprox(socket.GlobalPosition+Reflect(b.Offset+new Vector3(0,0,2))), "position_and_direction_delayed_recapture"); player.Cancel(cast++);
        check(!player.PlayBeforeAnimation(1,cast,new[]{b with { Names=new[]{"unknown_scale_fixture"}, Scale=2 }},actor,null,()=>{}), "component_scale_unknown_fails_closed"); cast++;
        var missingPose = new SourceCastEffectPlayer.Actor(owner,_=>socket);
        check(!player.PlayBeforeAnimation(1,cast,new[]{b},missingPose,null,()=>{}), "unamended_actor_pose_required_not_inferred_from_socket"); cast++;
        check(player.PlayBeforeAnimation(1,cast,new[]{b with { Rotation=new Vector3(.000001f,0,0), DirectionalOffset=0 }},missingPose,null,()=>{}), "unity_tiny_euler_uses_zero_branch_without_pose");
        check(player.Visuals.Single().Basis.IsEqualApprox(Basis.Identity.Scaled(new Vector3(2,3,4))), "unity_tiny_euler_resets_local_identity"); player.Cancel(cast++);
        foreach (string invalid in new[]{"top_level_fixture","ambiguous_scale_fixture"})
        {
            bool failed=false;
            try { player.PlayBeforeAnimation(1,cast,new[]{b with { Names=new[]{invalid} }},actor,null,()=>{}); }
            catch(InvalidOperationException) { failed=true; }
            check(failed && player.ActiveCount==0,"unsupported_factory_cleanup_"+invalid); cast++;
        }
        check(!player.PlayBeforeAnimation(1,cast,new[]{b with { Scale=float.NaN }},actor,null,()=>{}), "direct_record_nonfinite_scale_rejected"); cast++;
        socket.Scale=new Vector3(1,2,1); bool rejected=false;
        try { player.PlayBeforeAnimation(1,cast,new[]{b with { Follow=true }},actor,null,()=>{}); }
        catch (InvalidOperationException) { rejected=true; }
        check(rejected && player.ActiveCount==0, "nonuniform_parent_world_rotation_fails_closed_and_cleans"); cast++; socket.Scale=Vector3.One;
        socket.Scale = new Vector3(-1,1,1); rejected=false;
        try { player.PlayBeforeAnimation(1,cast,new[]{b with { Follow=true }},actor,null,()=>{}); }
        catch (InvalidOperationException) { rejected=true; }
        check(rejected && player.ActiveCount==0, "mirrored_parent_rejected"); cast++; socket.Scale=Vector3.One;
        socket.Scale=Vector3.One*2;
        check(player.PlayBeforeAnimation(1,cast,new[]{b with { Follow=true, NoRotation=true, Scale=-2 }},actor,null,()=>{}), "uniform_parent_signed_child_admitted");
        check(player.Visuals.Single().GlobalBasis.IsEqualApprox(Basis.Identity.Scaled(Vector3.One*-4)), "uniform_parent_scale_preserved_under_no_rotation"); player.Cancel(cast++); socket.Scale=Vector3.One;
        pose=pose with { UnityDirectionReal=Vector3.Zero };
        check(player.PlayBeforeAnimation(1,cast,new[]{b},actor,null,()=>{}), "zero_direction_admitted");
        check(player.Visuals.Single().GlobalPosition.IsEqualApprox(socket.GlobalPosition+Reflect(b.Offset)), "zero_direction_has_zero_normalized_offset"); player.Cancel(cast++);
        for(int i=0;i<20;i++)
        {
            check(player.PlayBeforeAnimation(1,cast,new[]{b with { Scale=-2, NoRotation=true }},actor,null,()=>{}), "signed_scale_repeat_"+i);
            player.Advance(1.5); check(player.ActiveCount==0,"signed_scale_expiry_"+i); cast++;
        }
        player.QueueFree(); owner.QueueFree();
    }
}
