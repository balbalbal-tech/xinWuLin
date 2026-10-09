using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.QA;

/// <summary>Engine acceptance of exact original Unity modules, not a GS skill or live server test.</summary>
public partial class LuohanUnityVisualAcceptance : Node3D
{
    public override async void _Ready()
    {
        int assertions = 0; string output = OS.GetEnvironment("LUOHAN_VISUAL_QA_OUTPUT");
        bool render = OS.GetEnvironment("LUOHAN_VISUAL_RENDER") == "1";
        var captures = new List<object>();
        void Check(bool value, string name) { assertions++; if (!value) throw new InvalidOperationException(name); GD.Print("PASS LUOHAN_UNITY_VISUAL " + name); }
        void Near(double actual, double expected, double tolerance, string name) => Check(Math.Abs(actual - expected) <= tolerance, name);
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        try
        {
            Check(output.Length > 0, "explicit_output_directory"); output = Path.GetFullPath(output); Directory.CreateDirectory(output);
            Jianxia2.Client.QA.ActiveSkillEnvelopeChecks.Run(output);
            var linear = new UnitySourceCurve(new[] { new UnitySourceCurve.Key(0, 0, 0, 1), new UnitySourceCurve.Key(1, 1, 1, 0) });
            Near(linear.Sample(.25), .25, 1e-10, "hermite_linear_value"); Near(linear.Integral(.5), .125, 1e-10, "velocity_integral_is_angle");
            var weighted = new UnitySourceCurve(new[] { new UnitySourceCurve.Key(0, .4, 0, 2, 2, .333, .15), new UnitySourceCurve.Key(1, -.2, -1, 0, 1, .45, .333) }, 3);
            double quadrature = 0; const int n = 10000;
            for (int i = 0; i < n; i++) quadrature += weighted.Sample((i + .5) / n) / n;
            Near(weighted.Integral(1), quadrature, 1e-7, "weighted_curve_integral_matches_independent_quadrature");
            var data = LuohanSourceData.Load();
            TrainingAssets.Verify(ProjectSettings.GlobalizePath("res://"), CancellationToken.None);
            Check(true, "avatar_safe_path_and_structural_closure");
            Check(data.Tracks.Count == 123 && data.Tracks.Select(t => t.Path).Distinct().Count() == 41, "exact_original_clip_123_tracks_41_paths");
            Check(data.Vertices.Length == 24 && data.Indices.Length == 36, "original_mesh_24_vertices_12_triangles");
            Check(data.Vertices.Select(v => v.Z).Distinct().Count() > 2 && data.Vertices.Max(v => v.Z) - data.Vertices.Min(v => v.Z) > 3, "source_mesh_preserves_three_dimensional_geometry");
            Check(data.Uvs.Any(uv => uv.Y < 0), "original_negative_uvs_preserved");
            Check(data.Layers.Count(l => l.Capacity == 0 && l.Rate == 10 && l.Loop) == 1, "continuous_source_emitter_capacity_zero_preserved");
            Check(data.Layers.Where(l => l.Capacity > 0).Select(l => l.Delay).SequenceEqual(new[] { 0d, 0d, .2, .4 }), "original_burst_schedule");
            var rotation = data.Layers[1].AngularVelocity!;
            double numerical = 0; for (int i = 0; i < n; i++) numerical += rotation.Sample((i + .5) / n) / n;
            Near(rotation.Integral(1), numerical, 1e-6, "actual_weighted_rotation_curve_integrated");
            AddChild(new SourceRenderOrder());
            if (render)
            {
                Check(DisplayServer.GetName() != "headless", "real_rendering_requested");
                AddChild(new WorldEnvironment { Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color("15252b"), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 1 } });
                AddChild(new Camera3D { Projection = Camera3D.ProjectionType.Orthogonal, Size = 5.5f, Near = .001f, Far = 30, RotationDegrees = new Vector3(-90, 0, 0), Position = new Vector3(0, 14, -.5f), Current = true });
            }
            ActorView Actor(uint id, Vector3 position, SourceModelLoader? loader = null)
            {
                var actor = new ActorView(); AddChild(actor); actor.Initialize(id, "", "res://assets/characters/player_unity_1011.gltf", Colors.White, true, loader);
                actor.UpdateState(position, false, false, true); actor.SetSourceHeading(270); return actor;
            }
            var caster = Actor(100, new Vector3(-.6f, 0, 0)); var target = Actor(200, new Vector3(.6f, 0, 0));
            Check(caster.SourceMeshCount == 4 && target.SourceMeshCount == 4, "real_original_avatar_meshes_loaded");
            var animation = new LuohanSourceAnimation { AutomaticAdvance = false }; caster.AddChild(animation);
            Check(animation.Initialize(caster, data), "original_clip_binds_real_imported_skeleton");
            Check(animation.BoundTrackCount == 123 && caster.CurrentClip == LuohanSourceData.ClipName, "no_missing_tracks_or_attack_alias");
            Near(animation.Age, 0, 0, "chant_starts_at_source_zero");
            var initialPose = animation.ReadBoundPose("Bip001")!;
            Near(initialPose.Position.Y, .52261716, 1e-6, "real_bone_receives_original_first_position");
            var expectedRotation = new Quaternion(.1533012f, -.6891693f, .6893952f, .16210724f).Normalized();
            Near(Math.Abs(initialPose.Rotation.Dot(expectedRotation)), 1, 1e-6, "real_bone_receives_original_reflected_quaternion");
            await Frame();
            async Task Capture(string name)
            {
                if (!render) return;
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var pixels = GetViewport().GetTexture().GetImage();
                var colors = new HashSet<uint>(); for (int y = 0; y < pixels.GetHeight(); y += 5) for (int x = 0; x < pixels.GetWidth(); x += 5) colors.Add(pixels.GetPixel(x, y).ToRgba32());
                Check(colors.Count > 32, name + "_source_pixels_rendered");
                Check(pixels.SavePng(Path.Combine(output, name + ".png")) == Error.Ok, name + "_capture_saved");
                captures.Add(new { name, colors = colors.Count, pixelSha256 = Convert.ToHexString(SHA256.HashData(pixels.GetData())).ToLowerInvariant() });
            }
            await Capture("original-luohan-clip-zero"); animation.Advance(.33); await Frame(); await Capture("original-luohan-clip-033");
            Near(animation.Age, .33, 1e-9, "raw_source_clip_advances");
            Check(Math.Abs(animation.ReadBoundPose("Bip001")!.Rotation.Dot(initialPose.Rotation)) < .99, "real_bone_pose_changes_from_original_curves");
            animation.Advance(LuohanSourceData.ClipDuration - .33);
            Check(animation.Finished && caster.CurrentClip == "idle", "new_bounded_playback_endpoint_at_curve_extent");
            var repeated = new LuohanSourceAnimation { AutomaticAdvance = false }; caster.AddChild(repeated);
            Check(repeated.Initialize(caster, data) && repeated.Age == 0, "repeated_source_clip_restarts"); repeated.Stop(); await Frame();
            var effect = new LuohanMeshImpact { AutomaticAdvance = false }; AddChild(effect); effect.Initialize(data, target);
            Check(effect.AllocatedParticleCount == 8 && effect.ZeroCapacityEmitterCount == 1, "zero_capacity_allocates_no_fake_particle");
            Check(effect.GetParent() == target.ResolveSourceSocket("$hit/0"), "exact_original_hit_zero_socket");
            Check(effect.VisibleCount == 4, "first_two_bursts_four_particles");
            Near(effect.Samples()[0].Size, .93 * .3488372, 1e-8, "source_start_size_times_original_curve");
            effect.Advance(.1); Near(effect.Age, .1, 1e-10, "original_socket_reparent_keeps_effect_alive");
            Check(effect.Samples().Where(s => s.Visible).All(s => s.SheetFrame == 5), "source_4_by_3_sheet_mid_life");
            await Frame(); await Capture("original-luohan-mesh-hit-010");
            var before = effect.Samples().Where(s => s.Visible).First(); target.SetSourceScale(2); effect.Advance(0);
            var after = effect.Samples().Where(s => s.Visible).First();
            Near(before.Scale.X, after.Scale.X, .0001, "local_particle_size_ignores_ancestor_scale");
            Check(before.Position.DistanceTo(after.Position) > .01, "local_particle_position_follows_source_hierarchy_scale");
            effect.Advance(.1); Check(effect.VisibleCount == 2, "third_burst_at_point_two_retires_first_two");
            effect.Advance(.2); Check(effect.VisibleCount == 2, "fourth_burst_at_point_four");
            effect.Advance(.2); Check(effect.VisibleCount == 0 && !effect.Finished, "source_particles_end_before_root_lifetime");
            effect.Advance(.9); Check(effect.Finished, "new_bounded_cleanup_at_source_timer_one_point_five"); await Frame();
            if (render) await VerifyIsolatedBilinearFilter(data, caster, target, output, Check, Frame);
            var module = new LuohanUnityVisuals { AutomaticAdvance = false }; AddChild(module);
            var fence = new SkillVisualFence(100, 1, 10);
            Check(module.Activate(fence), "new_context_activates");
            Check(module.PlayChant(fence, 1, 1, caster), "validated_chant_hook");
            Check(!module.PlayChant(fence, 1, 1, caster) && module.Diagnostic == "duplicate_event", "duplicate_chant_rejected_without_restart");
            Check(module.PlayImpact(fence, 1, 2, caster, target), "separate_real_hit_hook");
            Check(!module.PlayImpact(fence, 1, 2, caster, target) && module.Diagnostic == "duplicate_event", "duplicate_hit_allocates_once");
            Check(module.ActiveCount == 3 && module.AcceptedEventCount == 2 && module.HitSoundCount == 1, "one_chant_one_original_effect_one_original_sound");
            module.CancelCast(1); Check(module.ActiveCount == 0, "cancel_retires_animation_and_meshes");
            Check(!module.PlayImpact(fence, 1, 3, caster, target) && module.Diagnostic == "cancelled_cast", "late_cancelled_hit_rejected");
            Check(module.PlayImpact(fence, 2, 4, caster, target), "next_cast_not_cancelled"); module.Invalidate();
            Check(module.ActiveCount == 0 && !module.PlayImpact(fence, 2, 5, caster, target), "logout_or_disconnect_retires_and_fences");
            Check(!module.Activate(fence), "old_changed_cannot_reactivate_context");
            var newer = new SkillVisualFence(100, 2, 11); Check(module.Activate(newer), "new_selection_epoch_allowed");
            Check(!module.PlayChant(fence, 3, 6, caster), "prior_selection_reply_rejected");
            Check(module.PlayChant(newer, 3, 7, caster), "new_selection_chant"); module.Advance(.3);
            caster.UpdateState(caster.Position, false, true); module.Advance(0);
            Check(module.ActiveCount == 0 && caster.CurrentClip == "death", "death_preempts_raw_clip_without_idle_overwrite");
            caster.UpdateState(caster.Position, false, false); Check(module.PlayImpact(newer, 4, 8, caster, target), "hit_before_target_despawn");
            module.Despawn(target); Check(module.ActiveCount == 0, "despawn_cancels_all_actor_visuals");
            Check(!module.PlayImpact(newer, 4, 9, caster, target), "late_despawn_cast_hit_rejected");
            Check(module.PlayChant(newer, 5, 10, caster), "chant_before_new_cosmetic_owner");
            caster.PlayTrainingClip("attack"); module.Advance(.1); caster._Process(.1);
            Check(module.ActiveCount == 0 && caster.CurrentClip == "attack", "old_chant_cannot_clear_new_training_attack_ownership");
            await Frame(); Check(caster.CurrentClip == "attack", "new_training_attack_survives_actual_actor_frame");
            caster.PlayTrainingClip("idle");
            Check(module.PlayChant(newer, 6, 11, caster), "chant_before_invalidation_with_new_owner");
            caster.PlayTrainingClip("attack"); module.Invalidate(); caster._Process(.1);
            Check(caster.CurrentClip == "attack", "context_invalidation_cannot_clear_new_training_owner");
            var capacityFence = new SkillVisualFence(100, 3, 11); Check(module.Activate(capacityFence), "capacity_context_activates");
            Check(module.PlayChant(capacityFence, 20, 20, caster), "chant_before_ordinary_hurt");
            caster.Action("hurt", .2); module.Advance(.01);
            Check(caster.CurrentClip == "hurt" && module.ActiveCount == 0, "ordinary_hurt_takes_over_skill_hold");
            caster._Process(.25); caster._Process(.01);
            Check(caster.CurrentClip == "idle", "ordinary_hurt_timer_returns_to_idle_without_training_hold");
            Check(module.PlayChant(capacityFence, 21, 21, caster), "chant_before_death_recovery");
            caster.UpdateState(caster.Position, false, true); module.Advance(0);
            Check(caster.CurrentClip == "death", "death_releases_skill_hold");
            caster.UpdateState(caster.Position + new Vector3(.1f, 0, 0), true, false); caster._Process(.01);
            Check(caster.CurrentClip == "run", "recovered_actor_runs_without_stale_skill_or_training_hold");
            caster.UpdateState(caster.Position, false, false); caster._Process(.01);
            for (int i = 0; i < LuohanUnityVisuals.MaximumActiveVisuals / 2; i++)
                Check(module.PlayImpact(capacityFence, 100 + i, 100 + i, caster, target), "capacity_accept_" + i);
            int acceptedAtCapacity = module.AcceptedEventCount;
            Check(!module.PlayImpact(capacityFence, 999, 999, caster, target) && module.Diagnostic == "visual_capacity"
                && module.ActiveCount == LuohanUnityVisuals.MaximumActiveVisuals && module.AcceptedEventCount == acceptedAtCapacity,
                "capacity_rejection_allocates_no_effect_or_receipt");
            module.Invalidate(); Check(module.ActiveCount == 0, "capacity_batch_cleanup"); await Frame();
            var removalFence = new SkillVisualFence(100, 4, 11); Check(module.Activate(removalFence), "removal_context_activates");
            Check(module.PlayImpact(removalFence, 1000, 1000, caster, target), "impact_before_unannounced_target_detach");
            RemoveChild(target); module.Advance(0);
            Check(module.ActiveCount == 0, "unannounced_target_removal_retires_effect");
            AddChild(target); await Frame();
            Check(!Descendants(target).OfType<LuohanMeshImpact>().Any(), "target_reentry_does_not_resurrect_old_effect");
            Check(!module.PlayImpact(removalFence, 1000, 1002, caster, target) && module.Diagnostic == "cancelled_cast", "late_detached_target_event_cannot_restart_old_cast");
            Check(module.PlayChant(removalFence, 1001, 1001, caster), "chant_before_unannounced_caster_detach");
            RemoveChild(caster); module.Advance(0); Check(module.ActiveCount == 0, "unannounced_caster_removal_retires_chant");
            AddChild(caster); await Frame(); Check(caster.CurrentClip != LuohanSourceData.ClipName, "caster_reentry_has_no_stale_chant_owner");
            Check(!Descendants(caster).OfType<LuohanSourceAnimation>().Any(), "caster_reentry_has_no_finished_animation_nodes");
            int baselineNodes = Descendants(caster).Count();
            for (int i = 0; i < 3; i++)
            {
                Check(module.PlayChant(removalFence, 1100 + i, 1100 + i, caster), "repeat_detach_chant_" + i);
                RemoveChild(caster); module.Advance(0); AddChild(caster); await Frame();
                Check(module.ActiveCount == 0 && !Descendants(caster).OfType<LuohanSourceAnimation>().Any()
                    && Descendants(caster).Count() == baselineNodes, "repeat_detach_resources_return_to_baseline_" + i);
            }
            caster.Visible = false; target.Visible = false;
            await VerifyActiveAdapter(Actor, Check, Frame);
            caster.Visible = true; target.Visible = true;
            await VerifyLoadedAvatarPathSafety(Actor, Check, Frame, data, output);
            await VerifyCastContracts(Check, Frame, target, data, Capture);
            module.QueueFree(); caster.QueueFree(); target.QueueFree(); await Frame(); SourceModelLoader.Clear();
            File.WriteAllText(Path.Combine(output, "luohan-unity-visual-report.json"), JsonSerializer.Serialize(new
            {
                success = true, assertions, engine = Engine.GetVersionInfo()["string"].AsString(), display = DisplayServer.GetName(), renderingTested = render, captures,
                profileSha256 = LuohanSourceHashes.Profile, textureSha256 = LuohanSourceHashes.Texture,
                scope = "Original Unity11069 animation/mesh-particle reproduction plus synthetic primary and whole-policy ingress/adapter checks. No real-server, native whole-skill or complete-original-skill claim."
            }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            GetTree().Quit(0);
        }
        catch (Exception error)
        {
            GD.PrintErr("LUOHAN_UNITY_VISUAL_FAILED " + error);
            if (output.Length > 0) { Directory.CreateDirectory(output); File.WriteAllText(Path.Combine(output, "luohan-unity-visual-report.json"), JsonSerializer.Serialize(new { success = false, assertions, error = error.ToString(), renderingTested = render })); }
            GetTree().Quit(1);
        }
    }
    private static IEnumerable<Node> Descendants(Node node)
    { yield return node; foreach (Node child in node.GetChildren()) foreach (var descendant in Descendants(child)) yield return descendant; }

    private async Task VerifyLoadedAvatarPathSafety(Func<uint, Vector3, SourceModelLoader?, ActorView> create,
        Action<bool, string> check, Func<Task> frame, LuohanSourceData data, string output)
    {
        string source = ProjectSettings.GlobalizePath(SourceModelLoader.AssetRoot);
        string sandbox = Path.Combine(output, "isolated-avatar-assets"); Directory.CreateDirectory(sandbox);
        string modelName = "player_unity_1011.gltf";
        byte[] originalGltf = File.ReadAllBytes(Path.Combine(source, modelName));
        using var model = JsonDocument.Parse(originalGltf);
        var names = new[] { modelName, "player_unity_1011.bin" }.Concat(model.RootElement.GetProperty("images").EnumerateArray().Select(i => i.GetProperty("uri").GetString()!)).Distinct().ToArray();
        var original = names.ToDictionary(n => n, n => File.ReadAllBytes(Path.Combine(source, n)));
        foreach (string name in names.Append("manifest.json"))
        {
            string destination = Path.Combine(sandbox, name); Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(Path.Combine(source, name), destination, true);
        }
        check(names.Length == 6, "isolated_avatar_test_copies_exact_six_inputs");
        uint nextActor = 2000;
        async Task<bool> Admitted(SourceModelLoader loader)
        {
            var actor = create(nextActor++, Vector3.Zero, loader); actor.Visible = false;
            var animation = new LuohanSourceAnimation { AutomaticAdvance = false }; actor.AddChild(animation);
            bool accepted = animation.Initialize(actor, data); animation.Stop(); actor.QueueFree(); await frame(); return accepted;
        }
        using var verifiedCache = new SourceModelLoader(2, SourceModelLoader.MaximumCachedPayloadBytes, sandbox);
        check(await Admitted(verifiedCache), "actual_original_import_receives_loaded_path_closure");
        byte[] alteredGltf = originalGltf.ToArray();
        int generator = alteredGltf.AsSpan().IndexOf(System.Text.Encoding.UTF8.GetBytes("jianxia2 Unity YAML converter"));
        check(generator >= 0, "gltf_metadata_fixture_available"); alteredGltf[generator] = (byte)'J';
        File.WriteAllBytes(Path.Combine(sandbox, modelName), alteredGltf);
        check(await Admitted(verifiedCache) && verifiedCache.CacheHits > 0, "cached_import_remains_usable_after_disk_change");
        using var editedCache = new SourceModelLoader(2, SourceModelLoader.MaximumCachedPayloadBytes, sandbox);
        check(await Admitted(editedCache), "valid_metadata_edit_is_accepted_by_published_path_policy");
        File.WriteAllBytes(Path.Combine(sandbox, modelName), originalGltf);
        check(await Admitted(editedCache) && editedCache.CacheHits > 0, "edited_import_cache_remains_valid_after_original_disk_restore");
        editedCache.ClearCache(); check(await Admitted(editedCache), "cache_clear_reloads_current_safe_path_bytes");
        // Exercise every remaining input read by GltfDocument, not just the path/JSON filename.
        foreach (string name in names.Where(n => n != modelName))
        {
            byte[] altered = original[name].ToArray();
            if (name.EndsWith(".bin", StringComparison.Ordinal)) altered[0] ^= 1;
            else altered = altered.Append((byte)0).ToArray(); // Valid PNG pixels with changed original bytes.
            File.WriteAllBytes(Path.Combine(sandbox, name), altered);
            using var changedInput = new SourceModelLoader(1, SourceModelLoader.MaximumCachedPayloadBytes, sandbox);
            try { check(await Admitted(changedInput), "valid_dependency_edit_is_accepted_" + name.Replace('/', '_')); }
            finally { File.WriteAllBytes(Path.Combine(sandbox, name), original[name]); }
        }
        // Current path-based policy accepts valid content edits; unsafe references
        // and structurally invalid dependencies must still fail before creating art.
        var unsafeModel = System.Text.Json.Nodes.JsonNode.Parse(originalGltf)!;
        unsafeModel["buffers"]![0]!["uri"] = "../outside.bin";
        File.WriteAllText(Path.Combine(sandbox, modelName), unsafeModel.ToJsonString());
        using (var unsafeInput = new SourceModelLoader(1, SourceModelLoader.MaximumCachedPayloadBytes, sandbox))
            check(unsafeInput.Create(TrainingAssets.Model) is null && unsafeInput.Error.Contains("unsafe-buffer-uri"), "actual_import_rejects_parent_buffer_reference");
        unsafeModel["buffers"]![0]!["uri"] = "https://example.invalid/asset.bin";
        File.WriteAllText(Path.Combine(sandbox, modelName), unsafeModel.ToJsonString());
        using (var remoteInput = new SourceModelLoader(1, SourceModelLoader.MaximumCachedPayloadBytes, sandbox))
            check(remoteInput.Create(TrainingAssets.Model) is null && remoteInput.Error.Contains("unsafe-buffer-uri"), "actual_import_rejects_external_buffer_uri_without_fetch");
        File.WriteAllBytes(Path.Combine(sandbox, modelName), originalGltf);
        string binName = "player_unity_1011.bin";
        File.WriteAllBytes(Path.Combine(sandbox, binName), original[binName][..^1]);
        using (var shortInput = new SourceModelLoader(1, SourceModelLoader.MaximumCachedPayloadBytes, sandbox))
            check(shortInput.Create(TrainingAssets.Model) is null && shortInput.Error.Contains("buffer-length-mismatch"), "actual_import_rejects_truncated_buffer");
        File.WriteAllBytes(Path.Combine(sandbox, binName), original[binName]);
        string imageName = names.First(n => n.EndsWith(".png", StringComparison.Ordinal));
        byte[] badImage = original[imageName].ToArray(); badImage[0] = 0;
        File.WriteAllBytes(Path.Combine(sandbox, imageName), badImage);
        using (var badInput = new SourceModelLoader(1, SourceModelLoader.MaximumCachedPayloadBytes, sandbox))
            check(badInput.Create(TrainingAssets.Model) is null, "actual_import_rejects_malformed_png");
        File.WriteAllBytes(Path.Combine(sandbox, imageName), original[imageName]);
        foreach (var entry in original) check(File.ReadAllBytes(Path.Combine(source, entry.Key)).SequenceEqual(entry.Value), "shipped_original_unchanged_" + entry.Key.Replace('/', '_'));
    }
}
