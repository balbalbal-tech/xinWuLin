using Godot;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;

namespace Jianxia2.Client.QA;

// Real original target/model/texture and production impact nodes. This is a
// headless transform/lifetime check, not rendered-pixel or live-TCP acceptance.
public partial class LuohanImpactTurnProbe : Node3D
{
    private int _checks;
    private uint _actorId = 19000;
    private LuohanSourceData _data = null!;

    private void Check(bool ok, string name)
    {
        if (!ok) throw new InvalidOperationException(name);
        _checks++; GD.Print("PASS LUOHAN_IMPACT_TURN " + name);
    }

    private ActorView Target()
    {
        var target = new ActorView(); AddChild(target);
        target.Initialize(++_actorId, "", HumanoidImpactTargets.Model, Colors.White, true);
        target.UpdateState(Vector3.Zero, false, false, true);
        target.SetSourceHeading(0); target.SetProcess(false);
        if (target.SourceMeshCount <= 0) throw new InvalidDataException("original_target_not_loaded");
        return target;
    }

    private LuohanMeshImpact Impact(ActorView target)
    {
        var impact = new LuohanMeshImpact { AutomaticAdvance = false, Placement = LuohanImpactPlacement.Humanoid };
        AddChild(impact); impact.Initialize(_data, target, true); return impact;
    }

    private void RejectMutation(string name, Action<ActorView, LuohanMeshImpact> mutate)
    {
        var target = Target(); var impact = Impact(target);
        mutate(target, impact); impact.Advance(.01);
        Check(impact.Finished && impact.PlacementDiagnostic.StartsWith("retired:"), name);
        target.QueueFree();
    }

    public override void _Ready()
    {
        int exit = 1;
        try
        {
            _data = LuohanSourceData.Load();
            var target = Target(); var impact = Impact(target);
            var socket = target.ResolveSourceSocket(LuohanSourceData.HitSocket)!;
            Check(impact.GetParent() == socket && impact.Position == Vector3.Zero, "original_hit0_parent_and_local_origin");
            Check(impact.GlobalBasis.IsEqualApprox(Basis.Identity) && impact.Basis.IsEqualApprox(Basis.Identity), "source_initial_world_and_local_identity");
            Check(impact.AllocatedParticleCount == 8 && impact.VisibleCount == 4, "original_mesh_texture_and_first_bursts_initialized");
            var initial = impact.Samples().First(s => s.Visible).Position;
            target.SetSourceHeading(90);
            // This is the exact old guard evaluated on the actual changed node,
            // not a claim that an old compiled renderer was executed here.
            Check(!impact.GlobalBasis.IsEqualApprox(Basis.Identity), "old_world_identity_guard_would_reject_legal_turn");
            impact.Advance(.05);
            Check(!impact.Finished && impact.VisibleCount > 0 && Math.Abs(impact.Age - .05) < 1e-8, "actual_production_effect_survives_90_degree_turn");
            Check(impact.Basis.IsEqualApprox(Basis.Identity) && impact.GlobalBasis.IsEqualApprox(socket.GlobalBasis), "effect_keeps_local_identity_and_inherits_socket_rotation");
            Check(impact.Samples().First(s => s.Visible).Position.DistanceTo(initial) > .01f, "authored_local_emitter_follows_target_turn");
            target.Position = new Vector3(.25f, 0, .1f); target.SetSourceHeading(180); impact.Advance(.05);
            Check(!impact.Finished && impact.VisibleCount > 0 && impact.GlobalPosition.IsEqualApprox(socket.GlobalPosition), "same_socket_translation_and_second_turn_remain_live");
            impact.Advance(.5);
            Check(!impact.Finished && impact.VisibleCount == 0, "source_particles_end_without_early_root_retirement");
            impact.Advance(.9);
            Check(impact.Finished, "source_one_point_five_second_root_lifetime_unchanged");
            target.QueueFree();

            RejectMutation("uniform_scale_still_retires", (a, _) => a.SetSourceScale(2));
            RejectMutation("mirrored_world_basis_still_retires", (a, _) => a.GetNode<Node3D>("SourceProjectionPose/Facing").Scale = new(-1, 1, 1));
            RejectMutation("nonuniform_scale_still_retires", (a, _) => a.GetNode<Node3D>("SourceProjectionPose/Facing").Scale = new(1, 2, 1));
            RejectMutation("sheared_world_basis_still_retires", (a, _) => a.GetNode<Node3D>("SourceProjectionPose/Facing").Basis = new(Vector3.Right, new Vector3(.2f, 1, 0), Vector3.Back));
            RejectMutation("mutated_effect_local_rotation_still_retires", (_, e) => e.RotateY(.2f));
            RejectMutation("mutated_effect_local_translation_still_retires", (_, e) => e.Position = Vector3.Right);
            var replacedTarget = Target(); var replacedImpact = Impact(replacedTarget);
            var replacement = Target();
            replacedImpact.Reparent(replacement.ResolveSourceSocket(LuohanSourceData.HitSocket)!, true);
            replacedImpact.Advance(.01);
            // Godot Reparent first exits the tree: the existing _ExitTree path
            // retires/disposes immediately, before Advance's diagnostic guard.
            Check(replacedImpact.Finished && replacedImpact.IsQueuedForDeletion() && replacedImpact.AllocatedParticleCount == 0,
                "replacement_target_socket_does_not_rebind_existing_effect");
            replacedTarget.QueueFree(); replacement.QueueFree();
            var departing = Target(); var retired = Impact(departing);
            RemoveChild(departing); retired.Advance(0);
            Check(retired.Finished, "target_detach_retires_confirmed_effect"); departing.QueueFree();
            GD.Print($"FINALPASS LUOHAN_IMPACT_TURN {_checks}"); exit = 0;
        }
        catch (Exception error) { GD.PushError("FAIL LUOHAN_IMPACT_TURN " + error); }
        GetTree().Quit(exit);
    }
}
