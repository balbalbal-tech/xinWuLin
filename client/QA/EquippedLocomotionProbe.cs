using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
using System.Text.Json;

namespace Jianxia2.Client.QA;

// Narrow state/curve/lease smoke, not a claim of visual or full-game acceptance.
public partial class EquippedLocomotionProbe : Node3D
{
    private readonly List<string> _checks = [];
    private void Check(bool ok, string label) { if (!ok) throw new InvalidDataException(label); _checks.Add(label); }
    private static IEnumerable<Node> Nodes(Node n) { yield return n; foreach (var c in n.GetChildren()) foreach (var d in Nodes(c)) yield return d; }
    public override void _Ready()
    {
        try
        {
            Check(SourceEquippedLocomotion.ThirdClass(1001) == 4 && SourceEquippedLocomotion.ThirdClass(2249) == 3 && SourceEquippedLocomotion.ThirdClass(1010) == 9, "unity_third_class_not_gs_detail");
            foreach (var model in new[] { "player_unity_1011", "player_unity_10212" })
            {
                var actor = new ActorView(); AddChild(actor);
                actor.Initialize(1, "", "res://assets/characters/" + model + ".gltf", Colors.White, true);
                actor.SetProcess(false); actor.ConfigureSnapshotMotion(4);
                var anim = Nodes(actor).OfType<AnimationPlayer>().First();
                var skeleton = Nodes(actor).OfType<Skeleton3D>().First();
                int foot = skeleton.FindBone("Bip001 L Foot"); Check(foot >= 0, model + "_source_foot");
                int body = SourceEquippedLocomotion.Body(actor.ModelPath);
                foreach (var weapon in new CombatTestWeaponAppearance?[] { null, CombatTestEquipmentAppearance.Blade, CombatTestEquipmentAppearance.OriginalSword, CombatTestEquipmentAppearance.Staff, null })
                {
                    actor.UpdateState(Vector3.Zero, false, false, true); actor._Process(.02);
                    var position = actor.Position; var destination = actor.DesiredPosition;
                    actor.SetCombatTestEquipmentAppearance(weapon);
                    Check(actor.Position == position && actor.DesiredPosition == destination, model + "_equip_does_not_mutate_position");
                    actor._Process(.02);
                    string Expected(bool running)
                    {
                        int third = SourceEquippedLocomotion.ThirdClass(weapon?.UnityItem ?? 0);
                        var s = SourceEquippedLocomotion.Select(body, third, running);
                        return third == 0 || s.SourceClip.Length == 0 ? s.FallbackAlias : "source_equipped/" + s.SourceClip;
                    }
                    string label = model + "_" + (weapon?.Resource ?? "unarmed");
                    Check(anim.CurrentAnimation == Expected(false), label + "_normal_stand_not_battle_stand");
                    actor.UpdateState(new Vector3(.8f, 0, 0), true, false);
                    for (int i = 0; i < 10; i++) actor._Process(.02);
                    Check(actor.CurrentClip == "run" && anim.CurrentAnimation == Expected(true), label + "_run_table_row");
                    var clip = anim.GetAnimation(anim.CurrentAnimation);
                    Check(clip.LoopMode == Animation.LoopModeEnum.Linear && clip.Length < .7, label + "_original_cycle_no_one_second_tail");
                    if (anim.CurrentAnimation.ToString().StartsWith("source_equipped/", StringComparison.Ordinal))
                    {
                        int expectedTracks = body == 1 ? 126 : 123;
                        Check(clip.GetTrackCount() == expectedTracks, label + "_all_original_tracks_bound");
                    }
                    // Eliminate the intentionally preserved 0.12s transition blend before
                    // comparing pure clip poses, as AvatarLocomotionProbe already does.
                    anim.Play(anim.CurrentAnimation, 0); anim.Advance(0); anim.Pause();
                    anim.Seek(.08, true); var first = skeleton.GetBonePose(foot);
                    anim.Seek(.3, true); var second = skeleton.GetBonePose(foot);
                    Check(!first.IsEqualApprox(second), label + "_source_foot_pose_changes");
                    anim.Play(anim.CurrentAnimation, 0); anim.Advance(0);
                    anim.Advance(clip.Length * 3 + .2);
                    Check(anim.IsPlaying() && anim.CurrentAnimationPosition < clip.Length, label + "_multiple_cycles_keep_playing");
                    double phase = anim.CurrentAnimationPosition;
                    actor.SetCombatTestEquipmentAppearance(weapon); actor._Process(.01);
                    Check(Math.Abs(anim.CurrentAnimationPosition - phase) < 1e-7, label + "_duplicate_equipment_does_not_restart");
                    if (body == 2 && weapon == CombatTestEquipmentAppearance.Staff)
                        Check(actor.SourceLocomotionDiagnostic.Contains("source_basic_action_empty:20903", StringComparison.Ordinal), label + "_female_staff_explicit_original_empty_row");
                    actor.UpdateState(new Vector3(.8f, 0, 0), false, false);
                    for (int i = 0; i < 35; i++) actor._Process(.02);
                    Check(actor.Position.DistanceTo(new Vector3(.8f, 0, 0)) < 1e-5 && anim.CurrentAnimation == Expected(false), label + "_stopped_at_server_endpoint_and_idle");
                }

                // Same snapshot stream with equipment changes must advance at the
                // same server-defined speed as the control, including a mid-run swap.
                var control = new ActorView(); AddChild(control);
                control.Initialize(2, "", actor.ModelPath, Colors.White, true); control.SetProcess(false); control.ConfigureSnapshotMotion(4);
                foreach (var a in new[] { actor, control }) { a.UpdateState(Vector3.Zero, false, false, true); a._Process(.02); a.UpdateState(new Vector3(1.6f, 0, 0), true, false); }
                for (int i = 0; i < 24; i++)
                {
                    if (i == 6) actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Blade);
                    if (i == 10) actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.OriginalSword);
                    if (i == 14) actor.SetCombatTestEquipmentAppearance(null);
                    actor._Process(.02); control._Process(.02);
                    Check(actor.Position.IsEqualApprox(control.Position), model + "_equipment_independent_motion_" + i);
                }
                control.Free();
                if (body == 1)
                {
                    actor.Action("hurt", .1); actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Staff);
                    Check(actor.CurrentClip == "hurt", "equip_during_hurt_keeps_action");
                    for (int i = 0; i < 10; i++) actor._Process(.02);
                    Check(anim.CurrentAnimation == "source_equipped/c_stand2_m1", "hurt_releases_to_current_equipment_idle");
                    actor.PlayTrainingClip("attack", "equipment_probe"); actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Blade); actor._Process(.02);
                    Check(actor.CurrentClip == "attack" && actor.TrainingPlaybackOwner == "equipment_probe", "equip_during_training_keeps_owner");
                    actor.EndTrainingPlayback("equipment_probe");
                    Check(anim.CurrentAnimation == "source_equipped/d_stand2_m1", "training_releases_to_current_equipment_idle");
                    var owner = new LuohanSourceAnimation { AutomaticAdvance = false }; actor.AddChild(owner);
                    Check(owner.Initialize(actor, LuohanSourceData.Load()), "original_skill_owner_acquired");
                    actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Staff); actor._Process(.02); owner.Advance(.02);
                    Check(!owner.Finished && actor.CurrentClip == LuohanSourceData.ClipName, "equip_during_original_skill_keeps_lease");
                    owner.Stop();
                    Check(anim.CurrentAnimation == "source_equipped/c_stand2_m1", "original_skill_releases_to_current_equipment_idle");
                }
                actor.Free();
            }
            GD.Print("EQUIPPED_LOCOMOTION_PASS " + JsonSerializer.Serialize(new { checks = _checks.Count, names = _checks, visualAcceptance = "pending_user_local" }));
            GetTree().Quit(0);
        }
        catch (Exception error) { GD.PushError("EQUIPPED_LOCOMOTION_FAIL " + error); GetTree().Quit(1); }
    }
}
