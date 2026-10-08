using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.QA;

/// <summary>Actual imported actor/renderer transform and raster tests. This is a
/// synthetic presentation component fixture, never evidence of server damage.</summary>
public partial class RabbitImpactPlacementAcceptance : Node3D
{
    public override async void _Ready()
    {
        string output = OS.GetEnvironment("RABBIT_PLACEMENT_OUTPUT");
        bool render = OS.GetEnvironment("RABBIT_PLACEMENT_RENDER") == "1";
        var checks = new List<string>(); var cases = new List<object>();
        void Check(bool pass, string name) { if (!pass) throw new InvalidOperationException(name); checks.Add(name); GD.Print("PASS RABBIT_PLACEMENT " + name); }
        bool Rejects(Action action) { try { action(); return false; } catch (InvalidDataException) { return true; } }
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
            NoviceHuntingAssets.Verify(ProjectSettings.GlobalizePath("res://"), default);
            var rabbit = new ActorView(); AddChild(rabbit); rabbit.Initialize(910001, "", NoviceHuntingAssets.Model, Colors.White, true);
            rabbit.UpdateState(Vector3.Zero, false, false, true); NoviceHuntingAssets.VerifyLoaded(rabbit, false);
            rabbit.ProcessMode = ProcessModeEnum.Disabled; // Freeze the explicit component sample, never server state.
            Check(true, "exact_loaded_rabbit_resource_closure");
            var socket = rabbit.ResolveSourceSocket(LuohanSourceData.HitSocket)!;
            var parent = (Node3D)socket.GetParent();
            var data = LuohanSourceData.Load(); var placement = LuohanImpactPlacement.ForRabbit();
            Check(socket.Position.DistanceTo(new(0, .0076f, -.0255f)) < .000001f && socket.Basis.IsEqualApprox(Basis.Identity), "original_loaded_socket_before_rotation_reset");
            Check(placement.Offset.DistanceTo(-data.Layers[1].Position) < .0000001f && data.Layers[1].Position == data.Layers[2].Position, "new_offset_cancels_only_first_source_pair");
            Check(Rejects(() => new LuohanImpactPlacement(LuohanImpactPlacement.RabbitId, Vector3.Zero).ValidateTarget(rabbit, socket)), "wrong_rabbit_offset_rejected");
            Check(Rejects(() => new LuohanImpactPlacement(LuohanImpactPlacement.RabbitId, new(float.NaN, 0, 0)).ValidateTarget(rabbit, socket)), "nonfinite_rabbit_offset_rejected");
            var practicePlacement = LuohanImpactPlacement.ParseConfiguration(File.ReadAllText(ProjectSettings.GlobalizePath("res://SkillVisual/Presentation/luohan-impact-placement-v1.json")));
            Check(Rejects(() => practicePlacement.ValidateTarget(rabbit, socket)), "monster10001_correction_still_rejects_rabbit");
            var caster = new ActorView(); AddChild(caster); caster.Initialize(1, "", TrainingAssets.Model, Colors.White, true);
            caster.UpdateState(new(.65f, 0, 0), false, false, true); caster.SetSourceHeading(270);
            Check(Rejects(() => placement.ValidateTarget(caster, caster.ResolveSourceSocket(LuohanSourceData.HitSocket)!)), "rabbit_mode_rejects_other_model");
            var ui = new CanvasLayer(); AddChild(ui); var caption = new Label { Position = new(18, 14) }; ui.AddChild(caption);
            foreach (string view in new[] { "top", "oblique" })
            foreach (int heading in new[] { 0, 90, 180, 270 })
            foreach (bool dead in new[] { false, true })
            {
                rabbit.SetSourceHeading(heading); rabbit.ReconcileActiveSkillLife(dead);
                if (!dead) rabbit.PlayActiveSkillReaction("hurt");
                if (view == "top") { camera.Position = new(0, 12, -.1f); camera.RotationDegrees = new(-90, 0, 0); }
                else { camera.Position = new(5, 12, 4); camera.LookAt(new(0, 0, -.1f)); }
                placement.ValidateTarget(rabbit, socket);
                string name = $"{view}-yaw{heading}-{(dead ? "dead" : "hurt")}";
                var impact = new LuohanMeshImpact { AutomaticAdvance = false, Placement = placement }; AddChild(impact); impact.Initialize(data, rabbit, true);
                Check(impact.GetParent() == socket && impact.Position == placement.Offset && impact.GlobalBasis.IsEqualApprox(Basis.Identity), name + "_exact_socket_unit_world_root");
                foreach (double age in new[] { .10, .30, .50 })
                {
                    impact.Advance(age - impact.Age);
                    var visible = impact.Samples().Where(s => s.Visible).ToArray();
                    Check(visible.Length == (age < .2 ? 4 : 2), name + "_source_burst_count_" + age);
                    foreach (var sample in visible)
                    {
                        var layer = data.Layers.Single(l => l.Id == sample.Layer);
                        var expected = socket.GlobalTransform * (placement.Offset + layer.Position);
                        Check(sample.Position.DistanceTo(expected) < .00001f, name + "_preserved_emitter_" + sample.Layer + "_" + sample.Particle);
                        if (age < .2) Check(sample.Position.DistanceTo(socket.GlobalPosition) < .00001f, name + "_first_pair_exact_target_anchor_" + sample.Particle);
                    }
                    caption.Text = $"NEW rabbit placement | {view} | yaw {heading} | {(dead ? "original death pose" : "original hurt")} | age {age:F2}s\nOriginal mesh and relative burst offsets; synthetic renderer test";
                    await Frame();
                    string filename = name + "-" + age.ToString("F2", System.Globalization.CultureInfo.InvariantCulture) + ".png";
                    if (render)
                    {
                        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                        using var pixels = GetViewport().GetTexture().GetImage();
                        Check(pixels.SavePng(Path.Combine(output, filename)) == Error.Ok, name + "_actual_viewport_saved_" + age);
                    }
                    cases.Add(new { name, age, render, file = render ? filename : null, actor = rabbit.GlobalPosition.ToString(), socket = socket.GlobalPosition.ToString(),
                        socketScale = socket.GlobalBasis.Scale.ToString(), parentUp = parent.GlobalBasis.Y.ToString(), parentScale = parent.GlobalBasis.Scale.ToString(),
                        screenSocket = camera.UnprojectPosition(socket.GlobalPosition).ToString(), screenCaster = camera.UnprojectPosition(caster.GlobalPosition).ToString(),
                        samples = visible.Select(s => new { s.Layer, s.Particle, world = s.Position.ToString(), screen = camera.UnprojectPosition(s.Position).ToString(), distance = s.Position.DistanceTo(socket.GlobalPosition) }).ToArray() });
                }
                impact.Advance(1); Check(impact.Finished, name + "_original_one_point_five_expiry"); await Frame();
            }
            rabbit.SetSourceHeading(0); rabbit.ReconcileActiveSkillLife(false);
            LuohanMeshImpact NewImpact() { var value = new LuohanMeshImpact { AutomaticAdvance = false, Placement = placement }; AddChild(value); value.Initialize(data, rabbit, true); return value; }
            var following = NewImpact(); following.Advance(.05); rabbit.SetSourceHeading(127); rabbit.UpdateState(new(.2f, .1f, -.3f), false, false, true); following.Advance(0);
            Check(!following.Finished && following.Samples().Where(s => s.Visible).All(s => s.Position.DistanceTo(socket.GlobalPosition) < .00001f), "existing_first_burst_follows_translation_and_heading_without_recentering");
            rabbit.PlayActiveSkillReaction("death"); following.Advance(.05);
            Check(!following.Finished && following.Samples().Where(s => s.Visible).All(s => s.Position.DistanceTo(socket.GlobalPosition) < .00001f), "existing_first_burst_survives_death_at_actual_socket"); following.Stop(); await Frame();
            async Task Mutation(string name, Action mutate, Action restore)
            {
                var effect = NewImpact(); mutate();
                Check(Rejects(() => placement.ValidateTarget(rabbit, socket)), name + "_new_admission_rejected"); effect.Advance(.01);
                Check(effect.Finished && effect.PlacementDiagnostic.StartsWith("retired:"), name + "_existing_effect_retired_with_reason"); restore(); await Frame();
            }
            await Mutation("actor_scale", () => rabbit.Scale = Vector3.One * 2, () => rabbit.Scale = Vector3.One);
            await Mutation("rig_scale", () => rabbit.SetSourceScale(2), () => rabbit.SetSourceScale(1));
            Vector3 originalSocket = socket.Position;
            await Mutation("edited_socket", () => socket.Position += new Vector3(.1f, 0, 0), () => socket.Position = originalSocket);
            var projection = rabbit.GetNode<Node3D>("SourceProjectionPose"); Vector3 originalProjection = projection.Rotation;
            await Mutation("edited_projection", () => projection.RotationDegrees = new(-45, 0, 0), () => projection.Rotation = originalProjection);
            Vector3 originalParent = parent.Position;
            await Mutation("edited_hit_parent", () => parent.Position += Vector3.Up * .1f, () => parent.Position = originalParent);
            Basis originalSocketBasis = socket.GlobalBasis;
            await Mutation("unit_column_socket_shear", () => socket.GlobalBasis = new Basis(Vector3.Right, new(.5f, Mathf.Sqrt(.75f), 0), Vector3.Back), () => socket.GlobalBasis = originalSocketBasis);
            var relocated = NewImpact(); Transform3D originalSocketTransform = socket.Transform;
            var outside = new Node3D { Name = "$hit", Transform = parent.GlobalTransform }; AddChild(outside); socket.Reparent(outside, true);
            Check(Rejects(() => placement.ValidateTarget(rabbit, socket)), "cached_socket_reparented_outside_actor_rejected"); relocated.Advance(.01);
            Check(relocated.Finished, "socket_reparent_retires_existing_impact"); socket.Reparent(parent, false); socket.Transform = originalSocketTransform; outside.QueueFree(); await Frame();
            var detached = NewImpact(); RemoveChild(rabbit); detached.Advance(.01); Check(detached.Finished, "borrowed_actor_detach_retires_impact");
            Check(GodotObject.IsInstanceValid(rabbit) && !rabbit.IsQueuedForDeletion(), "impact_never_frees_borrowed_actor"); AddChild(rabbit); await Frame();
            File.WriteAllText(Path.Combine(output, "report.json"), JsonSerializer.Serialize(new { success = true, count = checks.Count, checks, cases, placement = placement.Id,
                scope = "Synthetic actual original actor/renderer component tests and optional viewport pixels. No live-server or native Unity parity claim." }, new JsonSerializerOptions { WriteIndented = true }));
            GD.Print("RABBIT_PLACEMENT_PASS " + checks.Count); GetTree().Quit();
        }
        catch (Exception error)
        {
            if (output.Length > 0) File.WriteAllText(Path.Combine(output, "report.json"), JsonSerializer.Serialize(new { success = false, checks, cases, error = error.ToString() }, new JsonSerializerOptions { WriteIndented = true }));
            GD.PrintErr("RABBIT_PLACEMENT_FAIL " + error); GetTree().Quit(1);
        }
    }
}
