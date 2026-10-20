using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Wuying;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.QA;

// Synthetic already-admitted receipts exercise the ordinary presentation path.
// This is not a TCP test and does not claim restoration of the source three hits.
public partial class BladeWuyingPresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool value, string name)
    { if (!value) throw new InvalidDataException(name); _checks++; GD.Print("PASS BLADE_WUYING " + name); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node c in n.GetChildren()) foreach (var x in Nodes(c)) yield return x; }
    private static bool Live(Node n) => GodotObject.IsInstanceValid(n) && !n.IsQueuedForDeletion() && n.IsInsideTree();
    private static bool HasAudio(Node root, string path)
    {
        using var expected = AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), path, default, 32_768));
        return expected is not null && Nodes(root).OfType<AudioStreamPlayer>().Any(p => Live(p) && p.Stream is not null && Math.Abs(p.Stream.GetLength() - expected.GetLength()) < 1e-8);
    }
    public override async void _Ready()
    {
        try
        {
            var actor = new ActorView(); AddChild(actor);
            actor.Initialize(42, "", TrainingAssets.Model, Colors.White, true); actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion(); actor.UpdateState(Vector3.Zero, false, false, true); actor._Process(.01);
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand); actor._Process(.01);
            Check(actor.SourceMeshCount == 4 && actor.EquippedAppearanceAttachmentCount == 0, "real1005_hand0_has_no_fake_weapon_geometry");
            var target = new ActorView(); AddChild(target);
            target.Initialize(28732, "", HumanoidImpactTargets.Model, Colors.White, true); target.SetProcess(false);
            target.UpdateState(Vector3.Zero, false, false, true);
            Check(target.SourceMeshCount > 0, "actual1183_target_not_placeholder");
            var spec = MobilePlayerRootExtensionContract.FindClient(11076) ?? throw new InvalidDataException("missing42_extension");
            var definition = MobilePlayerRootExtensionContract.Definition(spec);
            Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(definition) && definition.SourceSkillId == 42 &&
                definition.Requirement is { WeaponType: 1005, CostKind: "gas", Amount: 3 } && definition.ManaCost == 0 &&
                definition.ChantMilliseconds == 0 && definition.ChannelMilliseconds == 0 && definition.CastMilliseconds == 566 &&
                definition.NormalStopMilliseconds == 1000 && MobileBladeRootCombatContract.ExpectedImpactCount(definition) == 1,
                "exact42_realglove_Gas3_zerozero566_NEW_single_primary");
            var visual = new TumoDemoReceiptPresentation { AutomaticAdvance = false }; AddChild(visual);
            TumoDemoVisualIdentity Root(long owner, bool stages = true)
            {
                visual.Retire();
                var id = new TumoDemoVisualIdentity(new object(), new object(), new object(), checked((uint)owner), checked((ulong)(1000 + owner)), definition, true);
                if (!visual.BindAccepted188(owner, id, actor)) throw new InvalidDataException("root_fixture");
                if (stages && (!visual.Observe(owner, id, 1, 193) || !visual.Observe(owner, id, 2, 194) || !visual.Observe(owner, id, 3, 195, 566)))
                    throw new InvalidDataException("stage_fixture");
                return id;
            }
            var first = Root(1, false);
            Check(visual.ActionCount == 0 && visual.ChannelSoundCount == 0 && visual.DamageSoundCount == 0, "188_never_predicts_action_or_audio");
            Check(visual.Observe(1, first, 1, 193) && visual.ActionCount == 1 && actor.CurrentClip == "skill_sl_3013_m1", "actual193_exact_original3013_once");
            var sampler = Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(n => !n.Finished);
            Check(sampler.BoundTrackCount == 123 && !visual.Observe(1, first, 1, 193), "123_tracks_bound_duplicate193_suppressed");
            Check(visual.ReadyStartCount == 0 && !Nodes(visual).OfType<MeshInstance3D>().Any(), "source_emptyReady_is_empty_not_a_fake_trail");
            Check(visual.Observe(1, first, 2, 194) && visual.ChannelSoundCount == 1 && HasAudio(visual, WuyingPresentationProfile.ChannelSoundPath), "actual194_exact_original_wyjA_not_zmdf");
            Check(!visual.Observe(1, first, 2, 194) && visual.ChannelSoundCount == 1, "duplicate194_no_second_channel_audio");
            Check(!visual.ObserveConfirmedDamage(1, first, 3, 2, 23, target, () => true), "176_before195_cannot_authorize_hit_audio");
            Check(visual.Observe(1, first, 3, 195, 566) && visual.ActionCount == 1 && visual.DamageSoundCount == 0 &&
                WuyingPresentationProfile.GoStatus == "unresolved_shape19_null_sprite_and_missing_mesh_no_substitute" && !Nodes(visual).OfType<MeshInstance3D>().Any(),
                "actual195_no_replay_no_fakeGo_no_predicted_hit");
            Check(!visual.ObserveConfirmedDamage(1, first with { TargetCreation = new object() }, 4, 2, 23, target, () => true), "wrong_target_creation_rejected");
            Check(!visual.ObserveConfirmedDamage(1, first, 4, 2, 23, target, () => false), "stale_target_closure_rejected");
            Check(visual.ObserveConfirmedDamage(1, first, 4, 2, 23, target, () => true) && visual.DamageSoundCount == 1 &&
                HasAudio(visual, WuyingPresentationProfile.DamageSoundPath), "positive176_exact_original_wyjB_once");
            Check(!visual.ObserveConfirmedDamage(1, first, 5, 2, 23, target, () => true) &&
                !visual.ObserveConfirmedDamage(1, first, 5, 2, 23, target, () => true, 2) && visual.DamageSoundCount == 1,
                "duplicate_and_original_second_hit_not_faked_in_NEW_single_contract");
            visual.Advance(.70000005);
            Check(!sampler.Finished && actor.CurrentClip == "skill_sl_3013_m1", "source_key_tail_does_not_emit_local197");
            visual.Advance(.29999995);
            Check(sampler.Finished && sampler.Completed && actor.CurrentClip == "idle" && visual.Active, "serialized1s_action_end_not_synthetic_root_completion");
            Check(visual.Observe(1, first, 6, 197) && !visual.Active && HasAudio(visual, WuyingPresentationProfile.DamageSoundPath), "normal197_preserves_confirmed_damage_audio_tail");
            Check(!visual.ObserveConfirmedDamage(1, first, 7, 2, 23, target, () => true), "ended_root_cannot_add_feedback");
            int count = visual.DamageSoundCount;
            var zero = Root(2);
            Check(!visual.ObserveConfirmedDamage(2, zero, 4, 2, 0, target, () => true) &&
                !visual.ObserveConfirmedDamage(2, zero, 5, 2, 23, target, () => true) && visual.DamageSoundCount == count,
                "zero_consumes_ordinal_without_audio_or_replay");
            var miss = Root(3);
            Check(!visual.ObserveConfirmedDamage(3, miss, 4, 1, 0, target, () => true) && visual.DamageSoundCount == count, "real_miss_has_no_hit_audio");
            var cancel = Root(4);
            Check(visual.ObserveConfirmedDamage(4, cancel, 4, 2, 23, target, () => true) && HasAudio(visual, WuyingPresentationProfile.DamageSoundPath), "cancel_fixture_has_owned_confirmed_audio");
            Check(visual.Observe(4, cancel, 5, 197, isCanceled: true) && !HasAudio(visual, WuyingPresentationProfile.DamageSoundPath) && actor.CurrentClip == "idle", "matching_cancel_revokes_action_and_owned_hit_audio");
            Check(!visual.ObserveConfirmedDamage(4, cancel, 6, 2, 23, target, () => true), "late176_after_cancel_cannot_revive_feedback");
            var replaced = Root(5); bool current = true;
            visual.ObserveConfirmedDamage(5, replaced, 4, 2, 23, target, () => current);
            current = false; visual.Advance(0);
            Check(!HasAudio(visual, WuyingPresentationProfile.DamageSoundPath), "creation_closure_loss_clears_confirmed_hit_audio");
            var exit = Root(6);
            visual.ObserveConfirmedDamage(6, exit, 4, 2, 23, target, () => true);
            RemoveChild(target);
            Check(!HasAudio(visual, WuyingPresentationProfile.DamageSoundPath), "target_tree_exit_clears_owned_audio_immediately"); target.QueueFree();
            visual.Retire();
            Check(!visual.Active && visual.PlayingSoundCount == 0 && actor.CurrentClip == "idle", "scope_retirement_clears_all_action_and_audio");
            visual.QueueFree(); actor.QueueFree();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            SourceModelLoader.Clear();
            GD.Print("FINALPASS BLADE_WUYING " + _checks); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PushError("FAIL BLADE_WUYING " + error); GetTree().Quit(1); }
    }
}
