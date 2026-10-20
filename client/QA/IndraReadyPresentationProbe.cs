using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Indra;
using Jianxia2.Client.SkillVisual.Tumo;

namespace Jianxia2.Client.QA;

public partial class IndraReadyPresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool ok, string name)
    { if (!ok) throw new InvalidDataException(name); _checks++; GD.Print("PASS INDRA_READY_NATIVE " + name); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node child in n.GetChildren()) foreach (var item in Nodes(child)) yield return item; }
    public override async void _Ready()
    {
        try
        {
            var actor = new ActorView(); AddChild(actor);
            actor.Initialize(42, "", TrainingAssets.Model, Colors.White, true);
            actor.SetProcess(false); actor.ConfigureDirectSourceLocomotion();
            actor.UpdateState(Vector3.Zero, false, false, true); actor._Process(.01);
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Staff); actor._Process(.01);
            Check(actor.SourceMeshCount == 5 && actor.EquippedAppearanceResource == "wea_spear_10", "same_original_staff_actor_no_proxy");
            var visual = new TumoDemoReceiptPresentation { AutomaticAdvance = false }; AddChild(visual);
            var definition = MobilePlayerRootExtensionContract.Definition(MobilePlayerRootExtensionContract.FindClient(11058)!);
            TumoDemoVisualIdentity Begin(long owner)
            {
                visual.Retire();
                var identity = new TumoDemoVisualIdentity(new object(), new object(), new object(),
                    checked((uint)owner), checked((ulong)(1000 + owner)), definition, true);
                if (!visual.BindAccepted188(owner, identity, actor)) throw new InvalidDataException("bind188");
                return identity;
            }
            var first = Begin(1);
            Check(visual.IndraReadyStartCount == 0 && visual.IndraReadyActiveCount == 0, "188_never_predicts_ready");
            Check(!visual.Observe(1, first, 1, 193, 633) && visual.IndraReadyStartCount == 0, "wrong_stage_cannot_start_ready");
            Check(visual.Observe(1, first, 1, 193, 0) && visual.IndraReadyStartCount == 1 &&
                visual.IndraReadyVisibleParticleCount == 8 && visual.ActionCount == 1, "actual193_original_four_systems_eight_particles_once");
            Check(!visual.Observe(1, first, 1, 193, 0) && visual.IndraReadyStartCount == 1, "duplicate193_never_duplicates_meshes");
            var effect = Nodes(visual).OfType<IndraReadyEffect>().Single(e => !e.Finished);
            var particles = effect.ParticlesForInspection.ToArray();
            Check(particles.Length == 8 && particles.All(p => p.Mesh is ArrayMesh m &&
                m.GetSurfaceCount() == 1 && m.SurfaceGetArrayLen(0) == 15 && m.SurfaceGetArrayIndexLen(0) == 24),
                "eight_instances_exact15v24i_mesh_no_builtin_or_substitute_geometry");
            Check(particles.Select(p => p.Mesh).Distinct().Count() == 1 &&
                particles.Select(p => p.MaterialOverride).Distinct().Count() == 1,
                "one_owned_source_mesh_and_material_shared_without_resource_duplication");
            Check(effect.MaterialForInspection is { } material &&
                material.Shader.Code.Contains("blend_mix") && material.Shader.Code.Contains("depth_draw_never") &&
                !material.Shader.Code.Contains("COLOR"), "original_shader_no_particle_color_or_invented_fade");
            var before = particles.Select(p => p.GlobalTransform).ToArray();
            Vector3 translation = new(2, 0, -3);
            actor.GlobalPosition += translation; actor.Rotation = new(0, 1.2f, 0);
            visual.Advance(0);
            Check(particles.Select((p, i) => p.GlobalPosition.DistanceTo(before[i].Origin + translation) < 1e-5f).All(x => x),
                "source_local_simulation_follows_model_origin_translation");
            Check(particles.Select((p, i) => Math.Abs(p.GlobalBasis.GetRotationQuaternion().Dot(before[i].Basis.GetRotationQuaternion())) > .99999f).All(x => x),
                "source_default_NoRotation_ignores_caster_facing");
            Check(!effect.Advance(99, .5) && effect.Age == 0, "wrong_owner_cannot_advance_ready");
            visual.Advance(.5);
            Check(effect.Age == .5 && effect.VisibleParticleCount == 8 &&
                particles.Select((p, i) => p.GlobalPosition.DistanceTo(before[i].Origin + translation) > .001f).All(x => x),
                "source_negative_speed_world_force_and_spin_are_live_not_static_ring");
            Check(!visual.Observe(99, first, 2, 197, isCanceled: true) && !effect.Finished,
                "unrelated_cancel_cannot_remove_current_ready");
            visual.Advance(.5);
            Check(effect.Age == 1 && effect.VisibleParticleCount == 0 && !effect.Finished && visual.Active,
                "original1s_particle_death_does_not_fabricate197");
            visual.Advance(.5);
            Check(effect.Finished && visual.IndraReadyActiveCount == 0 && visual.Active &&
                particles.All(p => p.Mesh is null && p.MaterialOverride is null), "original1_5s_root_releases_resources_without_retiring_cast");
            Check(visual.Observe(1, first, 3, 194, 1166) && visual.Observe(1, first, 4, 195, 433) &&
                visual.Observe(1, first, 5, 197), "actual194_195_197_still_own_cast_progress_and_terminal");
            var canceled = Begin(2); visual.Observe(2, canceled, 1, 193, 0);
            var second = Nodes(visual).OfType<IndraReadyEffect>().Single(e => !e.Finished);
            Check(visual.Observe(2, canceled, 2, 197, isCanceled: true) && second.Finished &&
                visual.IndraReadyVisibleParticleCount == 0, "matching_cancel197_revokes_all_eight_immediately");
            Check(!visual.Observe(2, canceled, 3, 193, 0) && second.Finished, "post_cancel_receipt_never_revives_ready");
            var third = Begin(3); visual.Observe(3, third, 1, 193, 0);
            var thirdEffect = Nodes(visual).OfType<IndraReadyEffect>().Single(e => !e.Finished);
            visual.Retire();
            Check(thirdEffect.Finished && visual.IndraReadyActiveCount == 0, "scope_retirement_revokes_every_owned_ready");
            var fourth = Begin(4); visual.Observe(4, fourth, 1, 193, 0);
            var fourthEffect = Nodes(visual).OfType<IndraReadyEffect>().Single(e => !e.Finished);
            RemoveChild(actor);
            Check(fourthEffect.Finished && !visual.Active && visual.IndraReadyActiveCount == 0, "real_caster_tree_exit_immediate_cleanup");
            actor.QueueFree(); visual.QueueFree();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            SourceModelLoader.Clear();
            GD.Print("FINALPASS INDRA_READY_NATIVE " + _checks); GetTree().Quit(0);
        }
        catch (Exception e) { GD.PushError("FAIL INDRA_READY_NATIVE " + e); GetTree().Quit(1); }
    }
}
