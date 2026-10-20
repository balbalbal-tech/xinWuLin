using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.QA;

// Real original actor, socket, PNGs and effect nodes; synthetic admitted receipts.
// This is not a live-network or rendered-pixel acceptance.
public partial class BladeReceiptEffectsProbe : Node3D
{
    private int _checks;
    private void Check(bool value, string label)
    { if (!value) throw new InvalidDataException(label); _checks++; GD.Print("PASS BLADE_RECEIPT_EFFECTS " + label); }
    private static IEnumerable<Node> Nodes(Node n)
    { yield return n; foreach (Node c in n.GetChildren()) foreach (var v in Nodes(c)) yield return v; }
    private ActorView Actor(uint id, string model)
    {
        var actor = new ActorView(); AddChild(actor); actor.Initialize(id, "", model, Colors.White, true);
        actor.SetProcess(false); actor.ConfigureDirectSourceLocomotion();
        actor.UpdateState(Vector3.Zero, false, false, true); actor._Process(.01); return actor;
    }
    private static MobileBladeActionDefinition Basic() => new()
    {
        DefinitionId = MobileBladeBladeBasicAttackContract.DefinitionId, ConfigurationDigest = new string('c', 64),
        SourceSkillId = 3, DisplaySkillId = 11017, Level = 1, ManaCost = 0,
        ChantMilliseconds = 0, ChannelMilliseconds = 500, CastMilliseconds = 500, NormalStopMilliseconds = 1000,
        Cooldown = MobileBladeBladeBasicAttackContract.Cooldown, Requirement = MobileBladeBladeBasicAttackContract.Requirement
    };
    public override async void _Ready()
    {
        try
        {
            var camera = new Camera3D { Position = new(0, 5, 8), Current = true }; AddChild(camera); camera.LookAt(Vector3.Zero);
            var caster = Actor(42, TrainingAssets.Model);
            var target = Actor(28732, MobileBootstrapAssets.CombatHumanoidModel);
            Check(caster.SourceMeshCount == 4 && target.SourceMeshCount > 0, "original_caster_and_menu25_target_loaded");
            Check(target.ResolveSourceSocket("$hit/1") is not null, "original_target_hit1_socket_resolved");
            var visual = new TumoDemoReceiptPresentation { AutomaticAdvance = false }; AddChild(visual);
            var identity = new TumoDemoVisualIdentity(new object(), new object(), new object(), 1, 101, Basic(), true);
            Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(identity.Definition), "current_ordinary_definition_not_stale_fixture");
            Check(visual.BindAccepted188(1, identity, caster), "accepted188_bound");
            Check(visual.Observe(1, identity, 1, 193), "actual193_consumed");
            Check(caster.CurrentClip == "act_d1_m1" && visual.ActionCount == 1, "exact_original_blade_action_started");
            Check(visual.Observe(1, identity, 2, 194, 500) && visual.Observe(1, identity, 3, 195, 500), "actual194_195_consumed");
            Check(visual.BladeBasicImpactCount == 0, "188_193_194_195_never_infer_hit");
            bool current = true;
            Check(!visual.ObserveConfirmedDamage(1, identity with { TargetCreation = new object() }, 4, 2, 12, target, () => current),
                "wrong_target_creation_cannot_emit");
            Check(visual.ObserveConfirmedDamage(1, identity, 4, 2, 12, target, () => current), "actual176_positive_damage_admitted");
            var effects = Nodes(visual).OfType<SourceSpellEffects>().Single();
            Check(visual.BladeBasicImpactCount == 1 && effects.ActiveParticleCount == 5 && visual.BladeBasicVisibleParticleCount == 3,
                "exact_five_original_layers_three_initial_bursts");
            // The source world-rotation reset round-trips through the parent
            // inverse and can introduce one float ULP (observed 5.960464e-8).
            var authoredOffset = new Vector3(.945f, .298f, -.507f);
            var actualOffset = effects.RootLocalPosition(1);
            float offsetError = actualOffset?.DistanceTo(authoredOffset) ?? float.PositiveInfinity;
            GD.Print($"BLADE_ROOT_OFFSET actual={actualOffset} error={offsetError:R}");
            Check(offsetError <= 1.2e-7f, "authored_root_offset_preserved");
            Check(Nodes(target).OfType<MeshInstance3D>().Count(n => n.HasMeta("source_prefab") && n.GetMeta("source_prefab").AsString() == "sfx_d_hit") == 5,
                "five_real_original_texture_mesh_instances");
            Check(!visual.ObserveConfirmedDamage(1, identity, 4, 2, 12, target, () => current) &&
                !visual.ObserveConfirmedDamage(1, identity, 5, 2, 12, target, () => current), "duplicate_receipt_and_ordinal_cannot_replay");
            visual.Advance(.05);
            Check(visual.BladeBasicVisibleParticleCount == 5, "authored_delayed_bursts_appear_at_source_time");
            var before = effects.Samples().Select(s => s.Position).ToArray();
            target.Position = new Vector3(2, 0, 0); visual.Advance(0);
            Check(effects.Samples().Zip(before).All(p => p.First.Position.DistanceTo(p.Second + new Vector3(2, 0, 0)) < .0001f),
                "source_local_simulation_tracks_same_target_socket");
            target.UpdateState(target.Position, false, true, true);
            Check(visual.Observe(1, identity, 6, 197) && !visual.Active && visual.BladeBasicActiveImpactCount == 1,
                "normal197_preserves_confirmed_hit_on_same_lethal_creation");
            visual.Advance(.1);
            Check(target.Dead && target.CurrentClip == "death" && visual.BladeBasicActiveImpactCount == 1,
                "effect_never_revives_or_replaces_death");
            current = false; visual.Advance(0);
            Check(visual.BladeBasicActiveImpactCount == 0, "target_creation_scope_guard_retires_tail");

            long receipt = 10;
            for (int n = 2; n <= 5; n++)
            {
                var next = identity with { Serial = (uint)n, Instance = (ulong)(100 + n) };
                Check(visual.BindAccepted188(n, next, caster) && visual.Observe(n, next, receipt++, 193) &&
                    visual.Observe(n, next, receipt++, 194, 500) && visual.Observe(n, next, receipt++, 195, 500), "repeat_root_" + n);
                int prior = visual.BladeBasicImpactCount;
                int result = n == 2 ? 1 : 2; long damage = n <= 3 ? 0 : 12;
                visual.ObserveConfirmedDamage(n, next, receipt++, result, damage, target, () => true);
                Check(visual.BladeBasicImpactCount == prior + (damage > 0 ? 1 : 0), "miss_zero_or_positive_exact_" + n);
                if (n == 4)
                {
                    Check(!visual.Observe(n - 1, identity, receipt++, 197, isCanceled: true) && visual.BladeBasicActiveImpactCount == 1,
                        "old_root_stop_cannot_cancel_new_hit");
                    Check(visual.Observe(n, next, receipt++, 197, isCanceled: true) && visual.BladeBasicActiveImpactCount == 0,
                        "matching_cancel_retires_only_owned_hit");
                }
                else
                {
                    Check(visual.Observe(n, next, receipt++, 197), "normal_stop_" + n);
                    if (n == 5) { visual.Advance(1.5); Check(visual.BladeBasicActiveImpactCount == 0, "authored_lifetime_retires_tail"); }
                }
            }

            // Both named blade skills already have a real Ready. Verify their
            // production receipt path and source geometry separately from11017.
            foreach (int skill in new[] { 11036, 11037 })
            {
                string id = skill == 11036 ? MobileBladeRootCombatContract.ZhanmoDefinitionId : MobileBladeRootCombatContract.RanmuDefinitionId;
                var definition = new MobileBladeActionDefinition
                {
                    DefinitionId = id, ConfigurationDigest = new string('d', 64), SourceSkillId = skill == 11036 ? 24 : 27,
                    DisplaySkillId = skill, Level = 1, ManaCost = skill == 11036 ? 2 : 5, ChantMilliseconds = 0,
                    ChannelMilliseconds = 666, CastMilliseconds = 333, NormalStopMilliseconds = skill == 11036 ? 1000 : 1034,
                    Cooldown = MobileBladeCooldownContract.ForDefinitionId(id), Requirement = MobileLuohanRootContract.RequirementForDefinitionId(id)
                };
                long owner = skill;
                var readyIdentity = identity with { Serial = (uint)skill, Instance = (ulong)skill, Definition = definition };
                Check(visual.BindAccepted188(owner, readyIdentity, caster) && visual.Observe(owner, readyIdentity, receipt++, 193),
                    "named_skill_actual193_" + skill);
                var trail = Nodes(visual).OfType<ZhanmoWeaponTrail>().Single(n => !n.Finished);
                Check(trail.VertexCount == 90 && trail.IndexCount == 348 && trail.ReadyScale == .8f &&
                    trail.DurationMilliseconds == (skill == 11036 ? 1000 : 1033), "original_ready_resource_geometry_" + skill);
                var end = trail.EndWorld;
                for (int n = 0; n < 15; n++)
                {
                    visual.Advance(1.0 / 60); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    visual.Advance(0);
                }
                var mesh = Nodes(trail).OfType<MeshInstance3D>().Single();
                Check(end.DistanceTo(trail.EndWorld) > .0001f && mesh.Visible && mesh.Mesh.GetSurfaceCount() == 1 &&
                    trail.Snapshot().RecordedSamples > 0, "ready_mesh_samples_real_animated_hand_not_placeholder_" + skill);
                Check(visual.Observe(owner, readyIdentity, receipt++, 197, isCanceled: true) && trail.Finished,
                    "matching_ready_cancel_" + skill);
            }
            visual.Retire();
            Check(!visual.Active && visual.BladeBasicActiveImpactCount == 0, "scope_retirement_clears_all_effect_ownership");
            visual.QueueFree(); caster.QueueFree(); target.QueueFree();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); SourceModelLoader.Clear();
            GD.Print("FINALPASS BLADE_RECEIPT_EFFECTS " + _checks); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PushError("FAIL BLADE_RECEIPT_EFFECTS " + error); GetTree().Quit(1); }
    }
}
