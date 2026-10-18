using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
using System.Text.Json;

namespace Jianxia2.Client.QA;

// Explicit bounded source-node check. Does not issue equipment or authorize attacks.
public partial class NoHandModelEquipmentProbe : Node3D
{
    private readonly List<string> _checks = [];
    private void Check(bool value, string name)
    { if (!value) throw new InvalidDataException(name); _checks.Add(name); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node c in n.GetChildren()) foreach (Node x in Nodes(c)) yield return x; }
    public override async void _Ready()
    {
        try
        {
            var actor = new ActorView(); AddChild(actor);
            actor.Initialize(1011, "", "res://assets/characters/player_unity_1011.gltf", Colors.White, true);
            actor.SetProcess(false); actor.ConfigureDirectSourceLocomotion();
            int bodyMeshes = actor.SourceMeshCount;
            actor.UpdateState(Vector3.Zero, false, false, true);
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.WillowDualBlade);
            var oldHands = Nodes(actor).Where(n => n.Name.ToString() == "ServerEquippedWeapon").ToArray();
            Check(oldHands.Length == 2 && actor.SourceMeshCount == bodyMeshes + 2, "dual_hand_precondition");
            var animation = Nodes(actor).OfType<AnimationPlayer>().Single();
            foreach (var weapon in new[] { CombatTestEquipmentAppearance.FlyingFishHand, CombatTestEquipmentAppearance.WillowDart })
            {
                string label = weapon.UnityItem.ToString();
                var projection = OrdinaryPlayerEquipmentAppearance.Select(new ItemInSlot[]
                    { new() { Slot = 10, Item = new() { TypeId = weapon.UnityItem, Count = 1 } } });
                Check(projection.Weapon == weapon && projection.UnmappedItems == 0 &&
                    projection.Diagnostic.Contains("exact_weapon_without_hand_model:" + label, StringComparison.Ordinal), label + "_nonnull_known_weapon_projection");
                Check(weapon.HasNoHandheldModel && weapon.SourceSockets.Count == 0 &&
                    SourceEquippedLocomotion.ThirdClass(weapon.UnityItem) == (weapon.UnityItem == 1005 ? 1 : 2), label + "_original_zero_model_real_weapon_class");
                var position = actor.Position; var destination = actor.DesiredPosition;
                actor.SetCombatTestEquipmentAppearance(projection.Weapon);
                Check(actor.EquippedAppearanceIdentity == weapon.Identity && actor.EquippedAppearanceIdentity != "unarmed" &&
                    actor.EquippedAppearanceAttachmentCount == 0 && actor.SourceMeshCount == bodyMeshes,
                    label + "_equipped_identity_with_no_hand_mesh");
                Check(actor.Position == position && actor.DesiredPosition == destination, label + "_equipment_keeps_movement_state");
                Check(oldHands.All(n => n.GetParent() is null && n.IsQueuedForDeletion()), label + "_both_previous_hands_retired");
                void CheckClip(string alias, int state)
                {
                    actor._Process(.02);
                    int expected = 10000 + SourceEquippedLocomotion.ThirdClass(weapon.UnityItem) * 100 + state;
                    Check(animation.CurrentAnimation == alias &&
                        actor.SourceLocomotionDiagnostic.StartsWith("source_basic_action:" + expected + ":", StringComparison.Ordinal) &&
                        !actor.SourceLocomotionDiagnostic.Contains("new_fallback:", StringComparison.Ordinal), label + "_source_row_" + expected);
                }
                actor.UpdateState(actor.Position, false, false, true);
                CheckClip("locomotion_idle", 0);
                actor.SetSourcePlayerWalkMode(true);
                actor.UpdateState(actor.Position + new Vector3(.8f, 0, 0), true, false);
                CheckClip("source_equipped/z_move_m1", 2);
                actor.SetSourcePlayerWalkMode(false);
                CheckClip("locomotion_run", 3);
                Check(animation.GetAnimation(animation.CurrentAnimation).LoopMode == Animation.LoopModeEnum.Linear,
                    label + "_existing_source_run_loops");
                animation.Play(animation.CurrentAnimation, 0); animation.Advance(.1);
                double phase = animation.CurrentAnimationPosition;
                actor.SetCombatTestEquipmentAppearance(weapon); actor._Process(.01);
                Check(Math.Abs(animation.CurrentAnimationPosition - phase) < 1e-7,
                    label + "_duplicate_equipment_keeps_animation_phase");
            }
            actor.PlayTrainingClip("attack", "no_hand_model_probe");
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);
            actor._Process(.01);
            Check(actor.CurrentClip == "attack" && actor.TrainingPlaybackOwner == "no_hand_model_probe", "equip_does_not_take_current_animation_lease");
            actor.EndTrainingPlayback("no_hand_model_probe");
            actor.SetCombatTestEquipmentAppearance(null);
            Check(actor.EquippedAppearanceIdentity == "unarmed" && actor.SourceMeshCount == bodyMeshes,
                "only_actual_unequip_selects_unarmed_appearance");
            actor.QueueFree(); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            Check(!GodotObject.IsInstanceValid(actor), "actor_retired");
            SourceModelLoader.Clear();
            GD.Print("NO_HAND_MODEL_EQUIPMENT_PASS " + JsonSerializer.Serialize(new
                { checks = _checks.Count, names = _checks, visualAcceptance = "not_run", inventoryAndAttackAuthorization = "not_changed_by_probe" }));
            GetTree().Quit(0);
        }
        catch (Exception error) { GD.PushError("NO_HAND_MODEL_EQUIPMENT_FAIL " + error); GetTree().Quit(1); }
    }
}
