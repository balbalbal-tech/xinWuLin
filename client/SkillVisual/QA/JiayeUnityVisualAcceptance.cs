using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.QA;

/// <summary>Synthetic presentation-component acceptance, never server authority.
/// Optional raster captures use the actual imported original target and source mesh.</summary>
public partial class JiayeUnityVisualAcceptance : Node3D
{
    public override async void _Ready()
    {
        string output = OS.GetEnvironment("JIAYE_VISUAL_QA_OUTPUT");
        bool render = OS.GetEnvironment("JIAYE_VISUAL_RENDER") == "1";
        var checks = new List<string>();
        var geometry = new List<object>();
        void Check(bool value, string name)
        {
            if (!value) throw new InvalidOperationException(name);
            checks.Add(name); GD.Print("PASS JIAYE_VISUAL " + name);
        }
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        try
        {
            if (output.Length == 0) throw new InvalidOperationException("explicit_output_required");
            Directory.CreateDirectory(output);
            AddChild(new SourceRenderOrder());
            var camera = new Camera3D { Projection = Camera3D.ProjectionType.Orthogonal, Size = 3.5f, Near = .001f, Far = 30, Current = true };
            AddChild(camera);
            AddChild(new WorldEnvironment { Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color,
                BackgroundColor = new Color("263e3b"), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 1 } });
            if (render) Check(DisplayServer.GetName() != "headless", "actual_rendering_enabled");
            TrainingAssets.Verify(ProjectSettings.GlobalizePath("res://"), default);
            ActiveSkillMonsterAssets.Verify();
            NoviceHuntingAssets.Verify(ProjectSettings.GlobalizePath("res://"), default);
            var data = JiayeSourceData.Load();
            Check(data.Tracks.Count == 123 && data.Tracks.Select(t => t.Path).Distinct().Count() == 41, "original_123_tracks_41_paths");
            Check(data.Layers.Where(l => l.Capacity > 0).Select(l => l.Delay).SequenceEqual(new[] { 0d, .1, .25 }), "original_three_burst_schedule");
            Check(data.Vertices.Length == 24 && data.Indices.Length == 36, "original_mesh_shape");
            Check(JiayeSourceHashes.Profile != LuohanSourceHashes.Profile && JiayeSourceData.ClipName != LuohanSourceData.ClipName, "gs36_profile_and_action_distinct_from35");
            ActorView Actor(uint id, string model, Vector3 position)
            {
                var actor = new ActorView(); AddChild(actor); actor.Initialize(id, "", model, Colors.White, true);
                actor.UpdateState(position, false, false, true); actor.ProcessMode = ProcessModeEnum.Disabled;
                return actor;
            }
            var caster = Actor(100, TrainingAssets.Model, new(-.6f, 0, 0));
            var animation = new JiayeSourceAnimation { AutomaticAdvance = false }; caster.AddChild(animation);
            Check(animation.Initialize(caster, data) && animation.BoundTrackCount == 123, "native_import_binds_all_original_tracks");
            Check(caster.CurrentClip == JiayeSourceData.ClipName, "distinct_source_action_owns_actor");
            var start = animation.ReadBoundPose("Bip001")!;
            animation.Advance(.3);
            var middle = animation.ReadBoundPose("Bip001")!;
            Check(Math.Abs(start.Rotation.Dot(middle.Rotation)) < .999, "original_curve_changes_real_bone");
            animation.Advance(.3);
            Check(animation.Finished && caster.CurrentClip == "idle", "new_point6_endpoint_returns_to_idle");
            await Frame();

            var targets = new[] { Actor(200, ActiveSkillMonsterAssets.Model, Vector3.Zero), Actor(910001, NoviceHuntingAssets.Model, Vector3.Zero) };
            foreach (var target in targets)
            {
                foreach (var other in targets) other.Visible = other == target;
                string model = target.ModelPath == NoviceHuntingAssets.Model ? "rabbit" : "practice";
                var socket = target.ResolveSourceSocket(JiayeSourceData.HitSocket) ?? throw new InvalidOperationException("source_hit1_missing");
                Check(socket != target.ResolveSourceSocket(LuohanSourceData.HitSocket), model + "_actual_distinct_hit1_socket");
                foreach (string view in new[] { "top", "oblique" })
                foreach (int heading in new[] { 0, 90, 180, 270 })
                {
                    target.SetSourceHeading(heading);
                    if (view == "top") { camera.Position = new(0, 12, -.1f); camera.RotationDegrees = new(-90, 0, 0); }
                    else { camera.Position = new(5, 12, 4); camera.LookAt(new(0, 0, -.1f)); }
                    var effect = new JiayeMeshImpact { AutomaticAdvance = false }; AddChild(effect); effect.Initialize(data, target, true);
                    string name = model + "-" + view + "-yaw" + heading;
                    Check(effect.GetParent() == socket && effect.Position == Vector3.Zero && effect.GlobalBasis.IsEqualApprox(Basis.Identity), name + "_independent_raw_world_reset_chain");
                    Check(effect.AllocatedParticleCount == 6 && effect.ZeroCapacityEmitterCount == 1, name + "_exact_six_particles_zero_fake_continuous");
                    foreach (var sample in new (double Age, int Count)[] { (0, 2), (.1, 4), (.2, 2), (.25, 4), (.3, 2), (.45, 0) })
                    {
                        effect.Advance(sample.Age - effect.Age);
                        Check(effect.VisibleCount == sample.Count, name + "_visible_at_" + sample.Age);
                        foreach (var shown in effect.Samples().Where(p => p.Visible))
                        {
                            var layer = data.Layers.Single(l => l.Id == shown.Layer);
                            Check(shown.Position.DistanceTo(socket.GlobalTransform * layer.Position) < .00001f, name + "_authored_child_" + shown.Layer + "_" + sample.Age);
                        }
                        if (sample.Age is .1 or .25)
                        {
                            await Frame();
                            string file = name + "-" + sample.Age.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) + ".png";
                            if (render)
                            {
                                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                                using var pixels = GetViewport().GetTexture().GetImage();
                                Check(pixels.SavePng(Path.Combine(output, file)) == Error.Ok, name + "_capture_" + sample.Age);
                            }
                            geometry.Add(new { model, view, heading, age = sample.Age, file = render ? file : null,
                                socket = socket.GlobalPosition.ToString(), screenSocket = camera.UnprojectPosition(socket.GlobalPosition).ToString(),
                                rootPolicy = effect.PlacementDiagnostic, samples = effect.Samples().Where(p => p.Visible).Select(p => new {
                                    p.Layer, p.Particle, world = p.Position.ToString(), screen = camera.UnprojectPosition(p.Position).ToString(), p.Size, p.SheetFrame }).ToArray() });
                        }
                    }
                    Check(!effect.Finished, name + "_root_outlives_particles");
                    effect.Advance(1.05); Check(effect.Finished, name + "_original_root_one_point5_cleanup"); await Frame();
                }
                var changed = new JiayeMeshImpact { AutomaticAdvance = false }; AddChild(changed); changed.Initialize(data, target);
                var original = socket.Position; socket.Position += Vector3.Right; changed.Advance(.01);
                Check(changed.Finished && changed.PlacementDiagnostic.StartsWith("retired:"), model + "_mutated_anchor_retires_effect");
                socket.Position = original; await Frame();
            }

            var rabbit = targets[1]; rabbit.Visible = true; targets[0].Visible = false;
            await VerifyCorrectedRabbit(data,rabbit,targets[0],camera,output,render,Check,Frame,geometry);
            var adapter = new ActiveSkillVisualAdapter { AutomaticAdvance = false }; AddChild(adapter);
            var fence = new SkillVisualFence(100, 1, 1);
            var casterKey = new SkillVisualActor(100, 1); var targetKey = new SkillVisualActor(910001, 1);
            Check(adapter.Activate(fence) && adapter.BindActor(casterKey, caster) && adapter.BindActor(targetKey, rabbit), "synthetic_current_owner_target_bound");
            ActiveSkillVisualEvent Event(long id, ActiveSkillVisualPhase phase, int stage = 36, int slot = 0) => new(fence, "synthetic36", id, 36, stage,
                stage == 36 ? 11070 : 0, ActiveSkillVisualAdapter.OrdinaryContract, casterKey, targetKey, phase, slot == 0 ? "" : "synthetic36:" + slot, slot);
            Check(adapter.Apply(Event(1, ActiveSkillVisualPhase.CastAccepted)), "accepted_root_chant");
            Check(adapter.JiayeHitSoundCount == 0 && !Descendants(rabbit).OfType<JiayeMeshImpact>().Any(), "chant_has_no_hit_effect_or_sound");
            Check(!adapter.Apply(Event(2, ActiveSkillVisualPhase.TargetHurt, slot: 1)), "unpaired_hurt_rejected");
            Check(adapter.Apply(Event(2, ActiveSkillVisualPhase.DamageApplied, slot: 1)), "committed_root_damage_receipt");
            Check(adapter.Apply(Event(3, ActiveSkillVisualPhase.TargetHurt, slot: 1)) && adapter.JiayeHitSoundCount == 1 && adapter.ImpactCount == 1, "paired_root_hurt_single_effect_and_sound");
            Check(!adapter.Apply(Event(3, ActiveSkillVisualPhase.TargetHurt, slot: 1)) && adapter.JiayeHitSoundCount == 1, "duplicate_hurt_does_not_replay_sound");
            Check(adapter.Apply(Event(4, ActiveSkillVisualPhase.LogicalStage, 179, 3)), "179_logical_dispatch");
            Check(adapter.Apply(Event(5, ActiveSkillVisualPhase.DamageApplied, 179, 3)) && adapter.Apply(Event(6, ActiveSkillVisualPhase.TargetHurt, 179, 3)), "179_logical_damage_reaction");
            Check(adapter.ImpactCount == 1 && adapter.JiayeHitSoundCount == 1, "child_never_clones_root_visual_or_sound");
            Check(adapter.Apply(Event(7, ActiveSkillVisualPhase.CastCompleted)), "synthetic_cast_completed");
            adapter.Invalidate(); await Frame();
            Check(adapter.ActiveVisualCount == 0 && GodotObject.IsInstanceValid(rabbit) && rabbit.IsInsideTree() && !rabbit.IsQueuedForDeletion(), "invalidating_presentation_preserves_borrowed_rabbit_lifetime");
            Check(!Descendants(rabbit).OfType<JiayeMeshImpact>().Any() && !Descendants(caster).OfType<JiayeSourceAnimation>().Any(), "retired_visual_nodes_removed");
            Check(!adapter.Apply(Event(8, ActiveSkillVisualPhase.CastAccepted)), "retired_fence_rejected");
            var module = new JiayeUnityVisuals { AutomaticAdvance = false }; AddChild(module);
            Check(module.Activate(fence), "capacity_context_activated");
            Check(module.PlayChant(fence, 1, 1, caster), "capacity_single_chant");
            for (int i = 0; i < 15; i++) Check(module.PlayImpact(fence, 2 + i, 2 + i, caster, rabbit), "capacity_pair_" + i);
            Check(module.ActiveCount == 31, "capacity_before_two_slot_request");
            int sounds = module.HitSoundCount;
            Check(!module.PlayImpact(fence, 99, 99, caster, rabbit) && module.Diagnostic == "visual_capacity" && module.ActiveCount == 31 && module.HitSoundCount == sounds, "two_node_admission_is_atomic_at31");
            module.Invalidate(); await Frame();
            Check(module.ActiveCount == 0 && rabbit.IsInsideTree() && !rabbit.IsQueuedForDeletion(), "capacity_cleanup_preserves_borrowed_target");
            File.WriteAllText(Path.Combine(output, "jiaye-unity-visual-report.json"), JsonSerializer.Serialize(new {
                success = true, checks, geometry, renderingTested = render, display = DisplayServer.GetName(),
                scope = "Synthetic original presentation acceptance only. No real server authority or native Unity parity claim. UI and GS35 rendered regressions are separate gates."
            }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            GetTree().Quit(0);
        }
        catch (Exception error)
        {
            GD.PrintErr("JIAYE_VISUAL_FAILED " + error);
            if (output.Length > 0) File.WriteAllText(Path.Combine(output, "jiaye-unity-visual-report.json"), JsonSerializer.Serialize(new { success = false, checks, error = error.Message, renderingTested = render }));
            GetTree().Quit(1);
        }
    }
    private static IEnumerable<Node> Descendants(Node node)
    { foreach (Node child in node.GetChildren()) { yield return child; foreach (var nested in Descendants(child)) yield return nested; } }
}
