using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
using System.Text.Json;

namespace Jianxia2.Client.QA;

// Finite actual source-node and curve check; no inventory grants or attack authorization.
public partial class ClawDaggerEquipmentProbe : Node3D
{
    private readonly List<string> _checks = [];
    private void Check(bool value, string name)
    { if (!value) throw new InvalidDataException(name); _checks.Add(name); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node c in n.GetChildren()) foreach (Node x in Nodes(c)) yield return x; }
    private static Node3D[] Hands(ActorView actor) => Nodes(actor).OfType<Node3D>()
        .Where(n => n.Name.ToString() == "ServerEquippedWeapon").ToArray();
    public override async void _Ready()
    {
        try
        {
            var actor = new ActorView(); AddChild(actor);
            actor.Initialize(1011, "", "res://assets/characters/player_unity_1011.gltf", Colors.White, true);
            actor.SetProcess(false); actor.ConfigureDirectSourceLocomotion();
            int bodyMeshes = actor.SourceMeshCount;
            Check(bodyMeshes > 0, "original_male1011_loaded");
            var player = Nodes(actor).OfType<AnimationPlayer>().Single();
            Node3D[] previous = [];
            foreach (var weapon in new[] { CombatTestEquipmentAppearance.BlackIronClaw, CombatTestEquipmentAppearance.NoviceDagger })
            {
                string label = weapon.UnityItem.ToString();
                bool claw = weapon.UnityItem == 1013;
                var projection = OrdinaryPlayerEquipmentAppearance.Select(new ItemInSlot[]
                    { new() { Slot = 10, Item = new() { TypeId = weapon.UnityItem, Count = 1 } } });
                Check(projection.Weapon == weapon && projection.UnmappedItems == 0 && weapon.HandType == 3 &&
                    weapon.Model == (claw ? 4218u : 4542u) && !weapon.HasNoHandheldModel &&
                    weapon.SourceSockets.SequenceEqual(new[] { "$youshou", "$zuoshou" }), label + "_exact_mobile_binding");
                actor.UpdateState(actor.Position, false, false, true);
                var position = actor.Position; var destination = actor.DesiredPosition;
                actor.SetCombatTestEquipmentAppearance(projection.Weapon);
                var hands = Hands(actor);
                Check(hands.Length == 2 && actor.SourceMeshCount == bodyMeshes + 2 &&
                    actor.EquippedAppearanceIdentity == weapon.Identity, label + "_two_hand_instances");
                Check(previous.All(n => n.GetParent() is null && n.IsQueuedForDeletion()), label + "_previous_both_hands_retired");
                var originalSockets = weapon.SourceSockets.Select(actor.ResolveSourceSocket).ToArray();
                Check(originalSockets.All(socket => socket is not null) && hands.All(n => n.Transform == Transform3D.Identity) &&
                    hands.Select(n => n.GetParent()).ToHashSet().SetEquals(originalSockets.OfType<Node>()),
                    label + "_original_sockets_and_identity_roots");
                var models = hands.Select(n => n.GetChildren().OfType<Node3D>().Single()).ToArray();
                Check(models[0].GetInstanceId() != models[1].GetInstanceId() &&
                    Nodes(models[0]).OfType<MeshInstance3D>().Single().GetInstanceId() !=
                    Nodes(models[1]).OfType<MeshInstance3D>().Single().GetInstanceId(), label + "_independent_mutable_models");
                var otherTransform = models[1].Transform; var firstTransform = models[0].Transform;
                models[0].Position += new Vector3(.1f, 0, 0);
                Check(models[1].Transform == otherTransform, label + "_model_transform_not_shared");
                models[0].Transform = firstTransform;
                Check(actor.Position == position && actor.DesiredPosition == destination, label + "_movement_state_unchanged");
                void Clip(string name, int state, int tracks, double duration)
                {
                    actor._Process(.02);
                    int index = 10000 + (claw ? 12 : 15) * 100 + state;
                    Check(player.CurrentAnimation == "source_equipped/" + name &&
                        actor.SourceLocomotionDiagnostic.StartsWith("source_basic_action:" + index + ":", StringComparison.Ordinal), label + "_source_row_" + index);
                    var clip = player.GetAnimation(player.CurrentAnimation);
                    Check(clip.GetTrackCount() == tracks && Math.Abs(clip.Length - duration) < .00001 &&
                        clip.LoopMode == Animation.LoopModeEnum.Linear, label + "_curve_extent_and_loop_" + state);
                }
                Clip(claw ? "z_stand2_m1" : "renxia_stand2_m1", 0, claw ? 123 : 129, claw ? 2.6666667 : 1.8666668);
                actor.SetSourcePlayerWalkMode(true);
                actor.UpdateState(actor.Position + new Vector3(.8f, 0, 0), true, false);
                Clip("z_move_m1", 2, 123, .9333334);
                actor.SetSourcePlayerWalkMode(false);
                Clip(claw ? "z_walk_m1" : "renxia_walk_m1", 3, claw ? 126 : 123, claw ? .6333334 : .7666667);
                player.Play(player.CurrentAnimation, 0); player.Advance(player.CurrentAnimationLength * 3 + .1);
                Check(player.IsPlaying() && player.CurrentAnimationPosition < player.CurrentAnimationLength, label + "_run_wraps_original_extent");
                var ids = hands.Select(n => n.GetInstanceId()).ToArray(); double phase = player.CurrentAnimationPosition;
                actor.SetCombatTestEquipmentAppearance(weapon); actor._Process(.01);
                Check(Hands(actor).Select(n => n.GetInstanceId()).SequenceEqual(ids) &&
                    Math.Abs(player.CurrentAnimationPosition - phase) < 1e-7, label + "_duplicate_snapshot_keeps_instances_and_phase");
                previous = hands;
            }
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);
            Check(previous.All(n => n.GetParent() is null && n.IsQueuedForDeletion()) && Hands(actor).Length == 0 &&
                actor.EquippedAppearanceIdentity == CombatTestEquipmentAppearance.FlyingFishHand.Identity && actor.SourceMeshCount == bodyMeshes,
                "hand0_clears_both_without_becoming_unarmed");
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.BlackIronClaw);
            actor.PlayTrainingClip("attack", "claw_dagger_probe");
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.NoviceDagger); actor._Process(.01);
            Check(actor.CurrentClip == "attack" && actor.TrainingPlaybackOwner == "claw_dagger_probe", "equipping_keeps_current_animation_lease");
            actor.EndTrainingPlayback("claw_dagger_probe");
            actor.SetCombatTestEquipmentAppearance(null);
            Check(Hands(actor).Length == 0 && actor.SourceMeshCount == bodyMeshes && actor.EquippedAppearanceIdentity == "unarmed", "actual_unequip_clears_both");
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.NoviceDagger);
            var retiring = Hands(actor).Select(n => n.GetChildren().OfType<Node3D>().Single()).ToArray();
            actor.QueueFree(); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            Check(!GodotObject.IsInstanceValid(actor) && retiring.All(n => !GodotObject.IsInstanceValid(n)), "retirement_frees_both");
            SourceModelLoader.Clear();
            GD.Print("CLAW_DAGGER_EQUIPMENT_PASS " + JsonSerializer.Serialize(new
                { checks = _checks.Count, names = _checks, visualAcceptance = "not_run", inventoryAuthority = "unchanged_by_probe" }));
            GetTree().Quit(0);
        }
        catch (Exception error) { GD.PushError("CLAW_DAGGER_EQUIPMENT_FAIL " + error); GetTree().Quit(1); }
    }
}
