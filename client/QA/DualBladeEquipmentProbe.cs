using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using System.Text.Json;

namespace Jianxia2.Client.QA;

// Explicit scene only. Real source nodes/curves, without inventory grants,
// gameplay changes or a claim of rendered visual acceptance.
public partial class DualBladeEquipmentProbe : Node3D
{
    private readonly List<string> _checks = [];
    private void Check(bool ok, string name)
    {
        if (!ok) throw new InvalidDataException(name);
        _checks.Add(name);
    }
    private static IEnumerable<Node> Nodes(Node root)
    {
        yield return root;
        foreach (Node child in root.GetChildren())
            foreach (Node nested in Nodes(child)) yield return nested;
    }
    private static Node3D[] Attachments(ActorView actor) => Nodes(actor).OfType<Node3D>()
        .Where(n => n.Name.ToString() == "ServerEquippedWeapon").ToArray();
    private static Node3D Model(Node3D attachment) => attachment.GetChildren().OfType<Node3D>().Single();

    public override async void _Ready()
    {
        try
        {
            var dual = CombatTestEquipmentAppearance.WillowDualBlade;
            Check(dual.HandType == 3 && dual.UnityItem == 1002 && dual.Model == 3011 &&
                dual.SourceSockets.SequenceEqual(new[] { "$youshou", "$zuoshou" }), "original_hand3_two_exact_sockets");
            var actor = new ActorView(); AddChild(actor);
            actor.Initialize(1011, "", "res://assets/characters/player_unity_1011.gltf", Colors.White, true);
            actor.SetProcess(false); actor.ConfigureDirectSourceLocomotion();
            int baseMeshes = actor.SourceMeshCount;
            Check(baseMeshes > 0, "male1011_original_body_loaded");
            actor.UpdateState(Vector3.Zero, false, false, true);
            var position = actor.Position; var destination = actor.DesiredPosition;
            actor.SetCombatTestEquipmentAppearance(dual);
            var both = Attachments(actor);
            Check(both.Length == 2 && actor.EquippedAppearanceAttachmentCount == 2 &&
                actor.SourceMeshCount == baseMeshes + 2, "hand3_two_registered_weapon_meshes");
            var right = both.Single(a => a.GetParent() == actor.ResolveSourceSocket("$youshou"));
            var left = both.Single(a => a.GetParent() == actor.ResolveSourceSocket("$zuoshou"));
            Check(right.Transform == Transform3D.Identity && left.Transform == Transform3D.Identity,
                "two_identity_attachment_roots_on_original_sockets");
            Check(Model(right).GetInstanceId() != Model(left).GetInstanceId() &&
                Nodes(right).OfType<MeshInstance3D>().Single().GetInstanceId() !=
                Nodes(left).OfType<MeshInstance3D>().Single().GetInstanceId(), "same_model_independent_mutable_instances");
            var rightTransform = Model(right).Transform; var leftTransform = Model(left).Transform;
            Model(right).Position += new Vector3(.1f, 0, 0);
            Check(Model(left).Transform == leftTransform, "right_model_transform_does_not_mutate_left");
            Model(right).Transform = rightTransform;
            var ids = both.Select(a => a.GetInstanceId()).Order().ToArray();
            actor.SetCombatTestEquipmentAppearance(dual);
            Check(Attachments(actor).Select(a => a.GetInstanceId()).Order().SequenceEqual(ids),
                "duplicate_snapshot_does_not_reload_either_hand");
            Check(actor.Position == position && actor.DesiredPosition == destination,
                "equipping_does_not_change_authoritative_position_or_destination");

            var player = Nodes(actor).OfType<AnimationPlayer>().Single();
            void Clip(string expected, double duration, string label)
            {
                actor._Process(.02);
                Check(player.CurrentAnimation == "source_equipped/" + expected &&
                    !actor.SourceLocomotionDiagnostic.Contains("new_fallback:", StringComparison.Ordinal), label + "_exact_source_row");
                var clip = player.GetAnimation(player.CurrentAnimation);
                Check(clip.GetTrackCount() == 123 && Math.Abs(clip.Length - duration) < .00001 &&
                    clip.LoopMode == Animation.LoopModeEnum.Linear, label + "_all_tracks_original_duration_loop");
            }
            Clip("s_stand2_m1", 2.6666667, "stand10800");
            actor.SetSourcePlayerWalkMode(true);
            actor.UpdateState(new Vector3(.8f, 0, 0), true, false);
            Clip("s_move_m1", .9333334, "walk10802");
            actor.SetSourcePlayerWalkMode(false);
            Clip("s_walk_m1", .6333334, "run10803");
            player.Play(player.CurrentAnimation, 0); player.Advance(0);
            player.Advance(player.CurrentAnimationLength * 3 + .1);
            Check(player.IsPlaying() && player.CurrentAnimationPosition < player.CurrentAnimationLength,
                "run_repeats_without_one_second_tail");
            double phase = player.CurrentAnimationPosition;
            actor.SetCombatTestEquipmentAppearance(dual); actor._Process(.01);
            Check(Math.Abs(player.CurrentAnimationPosition - phase) < 1e-7,
                "duplicate_equipment_preserves_animation_phase");

            // Compatibility is restricted to the four already-supported source
            // models requested for this batch, not the whole equipment catalogue.
            foreach (var single in new[] { CombatTestEquipmentAppearance.BambooBow,
                CombatTestEquipmentAppearance.IronSpear, CombatTestEquipmentAppearance.WaterFireStick,
                CombatTestEquipmentAppearance.JudgePen })
            {
                actor.SetCombatTestEquipmentAppearance(dual);
                var old = Attachments(actor);
                actor.SetCombatTestEquipmentAppearance(single);
                var current = Attachments(actor);
                Check(old.All(a => a.GetParent() is null && a.IsQueuedForDeletion()),
                    single.Resource + "_retires_both_old_hands_immediately");
                Check(current.Length == 1 && current[0].GetParent() == actor.ResolveSourceSocket(single.SourceSocket) &&
                    actor.EquippedAppearanceAttachmentCount == 1 && actor.SourceMeshCount == baseMeshes + 1 &&
                    actor.EquippedAppearanceIdentity == single.Identity, single.Resource + "_one_exact_original_hand");
            }
            actor.SetCombatTestEquipmentAppearance(dual);
            actor.SetCombatTestEquipmentAppearance(null);
            Check(Attachments(actor).Length == 0 && actor.SourceMeshCount == baseMeshes &&
                actor.EquippedAppearanceIdentity == "unarmed", "unequip_clears_both_and_retains_original_body");
            actor.SetCombatTestEquipmentAppearance(dual);
            actor.SetWeapon("");
            Check(Attachments(actor).Length == 0 && actor.SourceMeshCount == baseMeshes,
                "legacy_weapon_clear_also_retires_both_hands");
            actor.SetCombatTestEquipmentAppearance(dual);
            var retiring = Attachments(actor).Select(Model).ToArray();
            actor.QueueFree(); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            Check(!GodotObject.IsInstanceValid(actor) && retiring.All(n => !GodotObject.IsInstanceValid(n)),
                "actor_retirement_frees_both_model_instances");
            SourceModelLoader.Clear();
            Check(SourceModelLoader.CachedModelCount == 0, "probe_model_cache_released");
            GD.Print("DUAL_BLADE_EQUIPMENT_PASS " + JsonSerializer.Serialize(new
                { checks = _checks.Count, names = _checks, scope = "male1011_source_nodes_and_curves", visualAcceptance = "not_run" }));
            GetTree().Quit(0);
        }
        catch (Exception error) { GD.PushError("DUAL_BLADE_EQUIPMENT_FAIL " + error); GetTree().Quit(1); }
    }
}
