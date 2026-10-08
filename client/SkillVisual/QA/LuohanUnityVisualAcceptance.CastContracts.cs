using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.SkillVisual.QA;

public partial class LuohanUnityVisualAcceptance
{
    private async Task VerifyCastContracts(Action<bool, string> check, Func<Task> frame, ActorView target, LuohanSourceData data, Func<string, Task> capture)
    {
        VerifyAuthoredTransformContracts(check);
        var defaults = SourceCastEffectBinding.Parse("asset")[0];
        check(!defaults.Follow && defaults.NoRotation && defaults.Target is null && defaults.Socket is null && defaults.DurationMs == 0 && defaults.Scale == 0 && defaults.DelayMs == 0 && !defaults.DelayTimeGetPos, "original_parser_defaults");
        var full = SourceCastEffectBinding.Parse("a&b|true|target|$hit/0|1500|2|Rotate|200|1,2,3|4,5,6|7|true")[0];
        check(full.Names.Length == 2 && full.Follow && !full.NoRotation && full.DurationMs == 1500 && full.Scale == 2 && full.DelayMs == 200 && full.Offset == new Vector3(1,2,3) && full.Rotation == new Vector3(4,5,6) && full.DirectionalOffset == 7 && full.DelayTimeGetPos, "original_parser_all_twelve_fields");
        var skill34 = SourceCastEffectBinding.Parse(SourceCastEffectBinding.Skill34);
        check(skill34.Length == 2 && skill34.All(b => !b.Follow && b.NoRotation && b.Target == "self") && skill34.Select(b => b.Socket).SequenceEqual(new[] { "$zuoshou", "$youshou" }) && SourceCastEffectBinding.SortingLayer == "modle" && SourceCastEffectBinding.SortingOrder == 0, "skill34_readonly_dual_hand_descriptor");
        var owner = new Node3D { Position = new Vector3(-1,0,0) }; AddChild(owner);
        var left = new Node3D { Position = new Vector3(-.3f,.3f,0) }; owner.AddChild(left);
        var right = new Node3D { Position = new Vector3(.3f,.3f,0) }; owner.AddChild(right);
        var actor = new SourceCastEffectPlayer.Actor(owner, s => s == "$zuoshou" ? left : s == "$youshou" ? right : s is null ? owner : null);
        var player = new SourceCastEffectPlayer { AutomaticAdvance = false }; AddChild(player);
        int created = 0, animations = 0;
        // Diagnostic instances intentionally have no generated geometry. Transform contracts are not skill34 rendering.
        player.Register("contract_fixture", new(() => { created++; return new Node3D(); }, 1.5));
        check(player.Activate(1), "cast_context_activate");
        check(!player.PlayBeforeAnimation(1, 1, skill34, actor, null, () => animations++) && player.Diagnostic.Contains(SourceCastEffectBinding.MissingSkill34Mesh) && created == 0 && animations == 0, "skill34_missing_live_mesh_fails_closed_before_animation");
        var probe = skill34.Select(b => b with { Names = new[] { "contract_fixture" } }).ToArray();
        Vector3 l = left.GlobalPosition, r = right.GlobalPosition;
        check(player.PlayBeforeAnimation(1, 2, probe, actor, null, () => { check(created == 2 && player.Visuals[0].GlobalPosition.IsEqualApprox(l) && player.Visuals[1].GlobalPosition.IsEqualApprox(r), "effects_capture_both_hands_before_animation"); animations++; owner.Position += Vector3.Right; owner.RotateY(1); }), "dual_world_binding_plays");
        player.Advance(0);
        check(player.Visuals[0].GlobalPosition.IsEqualApprox(l) && player.Visuals[1].GlobalPosition.IsEqualApprox(r) && player.Visuals.All(v => v.GlobalBasis.IsEqualApprox(Basis.Identity)), "detached_hand_snapshots_stay_world_identity_after_move_turn");
        check(!player.PlayBeforeAnimation(1, 2, probe, actor, null, () => animations++), "same_cast_receipt_rejected");
        player.Advance(1.499); check(player.ActiveCount == 2, "independent_roots_before_expiry"); player.Advance(.0011); check(player.ActiveCount == 0, "root_lifetime_retires_once");
        check(player.PlayBeforeAnimation(1, 3, probe, actor, null, () => {}), "repeat_cast_fresh_instances"); player.Cancel(3); player.Advance(2); check(player.ActiveCount == 0, "cancel_has_no_delayed_resurrection");
        var delayed = new[] { probe[0] with { DelayMs = 500 } }; l = left.GlobalPosition;
        check(player.PlayBeforeAnimation(1, 4, delayed, actor, null, () => owner.Position += Vector3.Right), "delayed_launch_admitted");
        player.Advance(.5); check(player.Visuals.Single().GlobalPosition.IsEqualApprox(l), "default_delay_captures_before_animation"); player.Cancel(4);
        delayed[0] = delayed[0] with { DelayTimeGetPos = true };
        check(player.PlayBeforeAnimation(1, 5, delayed, actor, null, () => owner.Position += Vector3.Right), "delayed_resample_admitted"); player.Advance(.5);
        check(player.Visuals.Single().GlobalPosition.IsEqualApprox(left.GlobalPosition), "delay_field11_resamples_current_socket"); player.Cancel(5);
        var follow = new[] { probe[0] with { Follow = true, Target = "target" } };
        var receiver = new Node3D(); AddChild(receiver); var socket = new Node3D { Position = Vector3.Up }; receiver.AddChild(socket);
        var targetActor = new SourceCastEffectPlayer.Actor(receiver, _ => socket);
        check(player.PlayBeforeAnimation(1, 6, follow, actor, targetActor, () => {}), "target_socket_follow_admitted"); receiver.Position += Vector3.Right; receiver.RotateY(1); player.Advance(0);
        check(player.Visuals.Single().GlobalPosition.IsEqualApprox(socket.GlobalPosition) && player.Visuals.Single().GlobalBasis.IsEqualApprox(Basis.Identity), "generic_follow_forces_no_rotation_each_update"); player.Cancel(6);
        int count = created; check(player.PlayBeforeAnimation(1, 7, delayed, actor, null, () => {}), "delayed_before_logout"); player.Invalidate(); player.Advance(2);
        check(created == count && player.ActiveCount == 0 && !player.Activate(1) && !player.PlayBeforeAnimation(1, 8, probe, actor, null, () => {}), "logout_cancels_pending_and_fences_old_epoch");
        check(player.Activate(2), "new_epoch_can_resume");
        check(player.PlayBeforeAnimation(2, 9, delayed, actor, null, () => {}), "pending_before_despawn"); RemoveChild(owner); AddChild(owner); player.Advance(1);
        check(created == count && player.ActiveCount == 0 && !player.PlayBeforeAnimation(2, 9, probe, actor, null, () => {}), "despawn_readd_cannot_resurrect_pending_cast");
        for (int i = 0; i < 20; i++) { check(player.PlayBeforeAnimation(2, 100+i, probe, actor, null, () => {}), "repeated_cast_"+i); player.Advance(1.5); await frame(); }
        check(player.ActiveCount == 0, "repeated_cast_cleanup_returns_to_baseline");
        var realActor = new SourceCastEffectPlayer.Actor(target, s => s is null ? target : target.ResolveSourceSocket(s));
        var realLeft = target.ResolveSourceSocket("$zuoshou"); var realRight = target.ResolveSourceSocket("$youshou");
        check(realLeft is not null && realRight is not null, "real_imported_avatar_has_both_source_hand_sockets");
        var realL = realLeft!.GlobalPosition; var realR = realRight!.GlobalPosition;
        check(player.PlayBeforeAnimation(2, 200, probe, realActor, null, () => { target.SetSourceHeading(180); target.GlobalPosition += Vector3.Right; }), "real_avatar_dual_hand_descriptor_probe");
        player.Advance(0);
        check(player.Visuals[0].GlobalPosition.IsEqualApprox(realL) && player.Visuals[1].GlobalPosition.IsEqualApprox(realR), "real_avatar_hands_capture_before_move_and_animation_callback");
        player.Cancel(200);
        player.Register("stale_factory_fixture", new(() => { player.Invalidate(); return new Node3D(); }, 1.5));
        check(!player.PlayBeforeAnimation(2, 201, new[] { probe[0] with { Names = new[] { "stale_factory_fixture" } } }, actor, null, () => {} ) || player.ActiveCount == 0, "factory_completion_after_retirement_does_not_attach");
        check(player.ActiveCount == 0, "stale_factory_has_no_owned_visual");
        check(player.Activate(3), "context_before_reentrant_epoch_replacement");
        player.Register("new_epoch_fixture", new(() => { player.Activate(4); return new Node3D(); }, 1.5));
        int staleAnimation = 0;
        check(!player.PlayBeforeAnimation(3, 202, new[] { probe[0] with { Names = new[] { "new_epoch_fixture" } } }, actor, null, () => staleAnimation++ ) && staleAnimation == 0 && player.ActiveCount == 0, "reentrant_new_epoch_rejects_old_animation_callback");
        check(player.PlayBeforeAnimation(4, 203, delayed, actor, null, () => {}), "pending_before_socket_replacement");
        owner.RemoveChild(left); owner.AddChild(left); player.Advance(1);
        check(player.ActiveCount == 0 && !player.PlayBeforeAnimation(4, 203, probe, actor, null, () => {}), "socket_remove_readd_cancels_pending_cast_permanently");
        check(player.PlayBeforeAnimation(4, 204, follow, actor, targetActor, () => {}), "following_before_socket_replacement");
        receiver.RemoveChild(socket); receiver.AddChild(socket); player.Advance(0);
        check(player.ActiveCount == 0, "socket_remove_readd_cleans_follow_visual");
        // Actual existing 11069 Hurt component: follows target $hit/0 and inherits turning after initial reset.
        target.SetSourceScale(1); var hurt = new LuohanMeshImpact { AutomaticAdvance = false }; AddChild(hurt); hurt.Initialize(data, target, true); hurt.Advance(.1);
        var before = hurt.Samples().First(s => s.Visible).Position;
        var delta = new Vector3(.4f,0,.2f); target.GlobalPosition += delta; hurt.Advance(0);
        check(hurt.Samples().First(s => s.Visible).Position.IsEqualApprox(before + delta), "11069_hurt_follows_moving_target");
        var basis = hurt.GlobalBasis; target.SetSourceHeading(90); hurt.Advance(0);
        check(!hurt.GlobalBasis.IsEqualApprox(basis) && hurt.GetParent() == target.ResolveSourceSocket("$hit/0"), "11069_hurt_inherits_heading_after_initial_world_reset");
        await frame(); await capture("original-luohan-moving-rotating-target"); hurt.Advance(1.4);
        check(hurt.Finished, "11069_original_root_expiry_one_point_five");
        player.QueueFree(); owner.QueueFree(); receiver.QueueFree(); await frame();
    }
}
