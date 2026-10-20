using Godot;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Damo;
using Jianxia2.Client.SkillVisual.Tumo;

namespace Jianxia2.Client.QA;

// Real source mesh/texture and existing actor, synthetic already-admitted receipts.
// This is a four-of-six visual/lifecycle check, not Host, complete-effect or pixel parity proof.
public partial class DamoGoReceiptProbe : Node3D
{
    private int _checks;
    private void Check(bool ok, string label) { if (!ok) throw new InvalidDataException(label); _checks++; GD.Print("PASS DAMO_GO " + label); }
    private static IEnumerable<Node> Nodes(Node node) { yield return node; foreach (Node child in node.GetChildren()) foreach (var n in Nodes(child)) yield return n; }
    public override async void _Ready()
    {
        try
        {
            if (OS.GetCmdlineUserArgs().Contains("--damo-expect-source-failure"))
            {
                // Run only in a disposable QA checkout with one second-layer
                // profile/PNG deliberately absent or invalid. No runtime fallback.
                var source = DamoGoSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                    DamoGoSourceData.Root + DamoGoSourceData.Profile, default, 100_000));
                string faultFile = OS.GetCmdlineUserArgs().Single(a => a.StartsWith("--damo-fault-file=", StringComparison.Ordinal))[18..];
                if (!new[] { DamoGoTiaodai2SourceData.Profile, DamoGoTiaodai2SourceData.Texture,
                    DamoGoHexinSourceData.Profile, DamoGoHexinSourceData.Texture }.Contains(faultFile))
                    throw new InvalidDataException("unrecognized_damo_source_failure_fixture");
                var failed = new DamoGoEffect(); AddChild(failed); InvalidDataException? sourceError = null;
                try { failed.Initialize(source, 91, new System.Numerics.Vector3(3, 1, -4)); }
                catch (InvalidDataException error)
                { sourceError = error; GD.Print("EXPECTED DAMO_GO_SOURCE_FAILURE " + error.GetType().Name); }
                Check(sourceError is not null &&
                    sourceError.Message.StartsWith("asset_read_failed:" + DamoGoSourceData.Root + faultFile + ":", StringComparison.Ordinal) &&
                    (faultFile.EndsWith(".json", StringComparison.Ordinal) ? sourceError.InnerException is System.Text.Json.JsonException :
                        sourceError.InnerException is InvalidDataException inner && inner.Message.StartsWith("asset_png_format:", StringComparison.Ordinal)),
                    "failure_is_exact_injected_file_and_expected_JSON_or_PNG_validation_category");
                Check(sourceError is not null && failed.Finished, "invalid_added_source_rejects_entire_effect_without_fallback");
                Check(failed.ParticlesForInspection.Count == 0 && failed.HexinParticlesForInspection.Count == 0 &&
                    failed.MaterialForInspection is null && failed.Tiaodai2MaterialForInspection is null &&
                    failed.HexinMaterialForInspection is null, "source_failure_rolls_back_all_four_layer_resources");
                Check(!failed.Advance(91, .1) && !failed.Retire(91), "failed_initialization_cannot_resume");
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                GD.Print($"FINALPASS DAMO_GO_SOURCE_FAILURE {_checks}"); GetTree().Quit(0); return;
            }
            var actor = new ActorView(); AddChild(actor); actor.Initialize(42, "", TrainingAssets.Model, Colors.White, true);
            actor.SetProcess(false); actor.ConfigureDirectSourceLocomotion(); actor.UpdateState(new(11, 2, -7), false, false, true); actor._Process(.01);
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Blade); actor._Process(.01);
            var definition = new MobileBladeActionDefinition { DefinitionId = MobileBladeRootCombatContract.DamoDefinitionId,
                ConfigurationDigest = new string('c', 64), SourceSkillId = 31, DisplaySkillId = 11038, Level = 1, ManaCost = 14,
                ChantMilliseconds = 0, ChannelMilliseconds = 466, CastMilliseconds = 400, NormalStopMilliseconds = 1301,
                Followup = MobileBladeRootCombatContract.DamoFollowup,
                Cooldown = MobileBladeCooldownContract.ForDefinitionId(MobileBladeRootCombatContract.DamoDefinitionId),
                Requirement = MobileLuohanRootContract.RequirementForDefinitionId(MobileBladeRootCombatContract.DamoDefinitionId) };
            var visual = new TumoDemoReceiptPresentation { AutomaticAdvance = false }; AddChild(visual);
            TumoDemoVisualIdentity Start(long owner, bool observed = false)
            {
                var identity = new TumoDemoVisualIdentity(new object(), new object(), new object(), checked((uint)owner), checked((ulong)(1000 + owner)), definition, true);
                bool accepted = observed ? visual.BindObservedRoot(owner, identity, actor) : visual.BindAccepted188(owner, identity, actor);
                if (!accepted || !visual.Observe(owner, identity, 1, 193) || !visual.Observe(owner, identity, 2, 194, 466)) throw new InvalidDataException("damo_go_fixture");
                return identity;
            }
            var id = Start(1);
            Check(visual.DamoGoStartCount == 0 && visual.DamoGoActiveCount == 0, "188_193_194_do_not_create_Go");
            var position = new Vector3f(3.25f, .625f, -4.5f);
            Check(!visual.Observe(1, id with { TargetCreation = new object() }, 3, 195, 400, targetPosition: position) && visual.DamoGoStartCount == 0, "wrong_creation195_cannot_create_Go");
            Check(visual.Observe(1, id, 3, 195, 400, targetPosition: position) && visual.DamoGoStartCount == 1 && visual.DamoGoVisibleParticleCount == 3,
                "exact195_creates_three_immediate_particles_with_hexin_delays_preserved");
            var effect = Nodes(visual).OfType<DamoGoEffect>().Single(e => !e.Finished);
            var data = DamoGoSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"), DamoGoSourceData.Root + DamoGoSourceData.Profile, default, 100_000));
            var hexin = DamoGoHexinSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                DamoGoSourceData.Root + DamoGoHexinSourceData.Profile, default, 150_000));
            var captured = new System.Numerics.Vector3(position.X, position.Y, -position.Z);
            Check(effect.GlobalTransform == new Transform3D(Basis.Identity, new(position.X, position.Y, -position.Z)) && effect.GlobalPosition != actor.GlobalPosition,
                "195_target_world_identity_not_actor_socket_or_current_ground");
            Check(effect.ParticlesForInspection.Count == 3 && effect.ParticlesForInspection.All(p => p.Mesh is ArrayMesh mesh && mesh.GetSurfaceCount() == 1 &&
                mesh.SurfaceGetArrayLen(0) == 72 && mesh.SurfaceGetArrayIndexLen(0) == 180) &&
                effect.ParticlesForInspection.Take(2).All(p => ReferenceEquals(p.MaterialOverride, effect.MaterialForInspection)),
                "all_three_burst_particles_use_original_mesh_first_two_keep_original_material");
            var smoke = effect.ParticlesForInspection[2];
            var smokeTexture = (Texture2D)effect.Tiaodai2MaterialForInspection!.GetShaderParameter("original_texture").AsGodotObject();
            Check(ReferenceEquals(smoke.MaterialOverride, effect.Tiaodai2MaterialForInspection) &&
                !ReferenceEquals(smoke.MaterialOverride, effect.MaterialForInspection) &&
                ReferenceEquals(effect.Tiaodai2MaterialForInspection.Shader, effect.MaterialForInspection!.Shader) &&
                smokeTexture.GetWidth() == 256 && smokeTexture.GetHeight() == 256,
                "second_layer_distinct_original_smoke_texture_same_exact_shader_no_trail_draw");
            var firstParticle = effect.ParticlesForInspection[0]; var initial = firstParticle.GlobalTransform;
            Check(firstParticle.GlobalTransform == effect.ParticlesForInspection[1].GlobalTransform && effect.MaterialForInspection!.Shader.Code.Contains("texture(original_texture") &&
                !effect.MaterialForInspection.Shader.Code.Contains("COLOR"), "deterministic_identical_burst_shader_ignores_particle_color_as_source");
            Check(smoke.GlobalTransform == initial && !effect.Tiaodai2MaterialForInspection!.Shader.Code.Contains("COLOR"),
                "second_layer_same_source_transform_shader_ignores_dormant_or_color_fade");
            Check(effect.HexinParticlesForInspection.Count == 2 && effect.HexinParticlesForInspection.All(p => !p.Visible) &&
                ((ArrayMesh)effect.HexinParticlesForInspection[0].Mesh!).SurfaceGetArrayLen(0) == 114 &&
                ((ArrayMesh)effect.HexinParticlesForInspection[1].Mesh!).SurfaceGetArrayLen(0) == 231,
                "two_exact_hexin_meshes_remain_hidden_before_original_delays");
            var hexinTexture = (Texture2D)effect.HexinMaterialForInspection!.GetShaderParameter("original_texture").AsGodotObject();
            Check(hexinTexture.GetWidth() == 128 && hexinTexture.GetHeight() == 128 &&
                effect.HexinMaterialForInspection.GetShaderParameter("original_texture_st").AsVector4() == new Vector4(2,1,0,0) &&
                ReferenceEquals(effect.HexinMaterialForInspection.Shader, effect.MaterialForInspection!.Shader),
                "hexin_original_texture_and_double_U_scale_not_same_name_guess_or_new_fade");
            Check(!visual.Observe(1, id, 4, 195, 400, targetPosition: new(99, 99, 99)) && visual.DamoGoStartCount == 1 && effect.Age == 0, "duplicate195_cannot_restart_or_relocate");
            actor.UpdateState(new(21, 3, -17), false, false, true); actor.SetSourceHeading(90); actor._Process(.01); visual.Advance(0);
            Check(firstParticle.GlobalTransform == initial && effect.GlobalPosition == new Vector3(position.X, position.Y, -position.Z), "actor_move_and_turn_leave_world_burst_unchanged");
            visual.Advance(.1); var expected = data.ParticlePosition(captured, .1);
            Check(firstParticle.GlobalPosition.DistanceTo(new(expected.X, expected.Y, expected.Z)) < .000001f && effect.VisibleParticleCount == 3 &&
                smoke.GlobalTransform == firstParticle.GlobalTransform, "both_layers_share_proven_source_motion_without_size_or_shape_overlife");
            Check(visual.Observe(1, id, 5, 197) && visual.DamoGoActiveCount == 1 && effect.VisibleParticleCount == 3, "normal197_preserves_both_original_Go_layers");
            var next = Start(2, observed: true);
            Check(visual.Observe(2, next, 3, 195, 400, targetPosition: new(-6, .25f, 2)) && visual.DamoGoActiveCount == 2, "observed_root_uses_same_exact195_path_and_keeps_previous_tail");
            Check(!visual.Observe(1, id, 6, 197, isCanceled: true) && visual.DamoGoActiveCount == 2, "stale_cancel_cannot_revoke_new_observed_root");
            Check(visual.Observe(2, next, 4, 197, isCanceled: true) && visual.DamoGoActiveCount == 1 && !effect.Finished, "matching_cancel_revokes_only_its_owned_Go");
            visual.Advance((double)DamoGoSourceData.ParticleLifetime - effect.Age);
            Check(effect.VisibleParticleCount == 0 && visual.DamoGoActiveCount == 1, "exact_source_float_particle_lifetime_hides_mesh_but_keeps_root");
            visual.Advance((double)hexin.Layers[1].Delay - effect.Age);
            Check(effect.VisibleParticleCount == 1 && !effect.HexinParticlesForInspection[0].Visible && effect.HexinParticlesForInspection[1].Visible,
                "hexin2_starts_at_exact_original_delay_after_normal197");
            visual.Advance((double)hexin.Layers[0].Delay - effect.Age);
            Check(effect.VisibleParticleCount == 2 && effect.HexinParticlesForInspection.All(p => p.Visible),
                "hexin1_starts_at_exact_original_delay_without_restarting_hexin2");
            var layer = hexin.Layers[0]; var scale = layer.SizeAtAge(effect.Age);
            var expectedHexin = new Transform3D(new Basis(new Quaternion(layer.Rotation.X,layer.Rotation.Y,layer.Rotation.Z,layer.Rotation.W)) *
                Basis.Identity.Scaled(new(scale.X,scale.Y,scale.Z)), new(captured.X+layer.Position.X,captured.Y+layer.Position.Y,captured.Z+layer.Position.Z));
            Check(effect.HexinParticlesForInspection[0].GlobalTransform == expectedHexin, "hexin_exact_source_hermite_size_and_fixed_world_pose");
            visual.Advance(.5 - effect.Age);
            static float H(float a,float b,float slope,float t) => (2*t*t*t-3*t*t+1)*a +
                (t*t*t-2*t*t+t)*slope + (-2*t*t*t+3*t*t)*b + (t*t*t-t*t)*slope;
            float t1=(float)((.5-(double).4f)/.3f), t2=(float)((.5-(double).35f)/.65f);
            var independentScale1=new Vector3(H(.5452909f,.50558233f,-.039708555f,t1),
                H(.53731626f,.50558233f,-.03173393f,t1),3*H(.18023682f,1,.8197632f,t1));
            var independentScale2=new Vector3(.8f*H(.67961156f,1,.32038844f,t2),
                .8f*H(.67961156f,.7565893f,.07697773f,t2),1.5f*H(.2815506f,1,.7184494f,t2));
            Check(effect.HexinParticlesForInspection[0].GlobalBasis.Scale.DistanceTo(independentScale1)<.000002f &&
                effect.HexinParticlesForInspection[1].GlobalBasis.Scale.DistanceTo(independentScale2)<.000002f,
                "both_hexin_midlife_axes_match_independent_original_key_values");
            visual.Advance((double)layer.Delay + layer.Lifetime - effect.Age);
            Check(effect.VisibleParticleCount == 1 && !effect.HexinParticlesForInspection[0].Visible, "hexin1_ends_at_exact_source_lifetime");
            layer = hexin.Layers[1]; visual.Advance((double)layer.Delay + layer.Lifetime - effect.Age);
            Check(effect.VisibleParticleCount == 0 && !effect.HexinParticlesForInspection[1].Visible, "hexin2_ends_without_invented_alpha_tail");
            visual.Advance(1.5 - effect.Age); Check(effect.Finished && visual.DamoGoActiveCount == 0, "original_1point5_root_lifetime_releases_resources");
            Check(effect.MaterialForInspection is null && effect.Tiaodai2MaterialForInspection is null && effect.HexinMaterialForInspection is null &&
                effect.ParticlesForInspection.Count == 0 && effect.HexinParticlesForInspection.Count == 0,
                "all_layer_materials_and_particle_refs_released_together");
            long owner = 3;
            foreach (Vector3f? missing in new Vector3f?[] { null, default(Vector3f), new(2.1474836E+09f, 1, 1) })
            {
                int count = visual.DamoGoStartCount; var missingId = Start(owner);
                Check(visual.Observe(owner, missingId, 3, 195, 400, targetPosition: missing) && visual.DamoGoStartCount == count && visual.DamoGoActiveCount == 0,
                    "missing_zero_or_source_sentinel_never_falls_back_to_actor_" + owner);
                Check(!visual.Observe(owner, missingId, 4, 195, 400, targetPosition: position), "consumed_missing195_cannot_late_replay_" + owner);
                visual.Observe(owner, missingId, 5, 197); owner++;
            }
            var last = Start(owner); visual.Observe(owner, last, 3, 195, 400, targetPosition: position);
            Check(visual.DamoGoActiveCount == 1, "last_owned_Go_started");
            RemoveChild(actor); Check(visual.DamoGoActiveCount == 0 && !visual.Active, "caster_tree_exit_retires_world_Go_immediately");
            var integrity = new DamoGoEffect(); AddChild(integrity); integrity.Initialize(data, 91, new System.Numerics.Vector3(3, 1, -4));
            Check(!integrity.Advance(92, .1) && !integrity.Retire(92) && integrity.Age == 0 && integrity.VisibleParticleCount == 3,
                "wrong_owner_cannot_advance_or_retire_either_layer");
            var detached = integrity.ParticlesForInspection[2]; integrity.RemoveChild(detached);
            Check(!integrity.Advance(91, .1) && integrity.Finished && integrity.ParticlesForInspection.Count == 0 &&
                integrity.MaterialForInspection is null && integrity.Tiaodai2MaterialForInspection is null && integrity.HexinMaterialForInspection is null,
                "removed_second_particle_fails_closed_and_releases_all_layers");
            detached.QueueFree();
            var hexinIntegrity = new DamoGoEffect(); AddChild(hexinIntegrity); hexinIntegrity.Initialize(data,92,new System.Numerics.Vector3(3,1,-4));
            var detachedHexin = hexinIntegrity.HexinParticlesForInspection[1]; hexinIntegrity.RemoveChild(detachedHexin);
            Check(!hexinIntegrity.Advance(92,.1) && hexinIntegrity.Finished && hexinIntegrity.HexinParticlesForInspection.Count == 0 &&
                hexinIntegrity.HexinMaterialForInspection is null, "removed_delayed_hexin_particle_releases_all_resources_before_emission");
            detachedHexin.QueueFree();
            var cancelVisible = new DamoGoEffect(); AddChild(cancelVisible); cancelVisible.Initialize(data,93,new System.Numerics.Vector3(3,1,-4));
            Check(cancelVisible.Advance(93,.5) && cancelVisible.VisibleParticleCount == 2 && cancelVisible.Retire(93) &&
                cancelVisible.HexinParticlesForInspection.Count == 0 && cancelVisible.HexinMaterialForInspection is null,
                "matching_owner_cancel_releases_both_visible_hexin_layers");
            var skipped = new DamoGoEffect(); AddChild(skipped); skipped.Initialize(data,94,new System.Numerics.Vector3(3,1,-4));
            Check(skipped.Advance(94,1.1) && skipped.VisibleParticleCount == 0 && !skipped.Finished &&
                skipped.Advance(94,.4) && skipped.Finished, "large_delta_across_delayed_windows_does_not_replay_expired_particles");
            actor.QueueFree(); visual.QueueFree(); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); SourceModelLoader.Clear();
            GD.Print($"FINALPASS DAMO_GO {_checks}"); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PushError("FAIL DAMO_GO " + error); GetTree().Quit(1); }
    }
}
