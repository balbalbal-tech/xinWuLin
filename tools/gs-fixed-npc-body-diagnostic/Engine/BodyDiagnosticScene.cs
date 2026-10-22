using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Diagnostics.FixedNpcBody;

// Isolated SceneTree only. No networking, ordinary registry, ActorView, runtime UID,
// server, scripts, source-world admission, or replacement gameplay behavior.
public partial class BodyDiagnosticScene : Node3D
{
    private SourceModelLoader? loader;
    private Node3D? body;
    private int checks;
    public override async void _Ready()
    {
        string? output = null;
        try
        {
            string[] args = OS.GetCmdlineUserArgs();
            if (args.Length != 4 || args[0] != "--diagnostic-input") throw new InvalidDataException("probe_arguments");
            string projectRoot = DiagnosticPaths.NoLinks(ProjectSettings.GlobalizePath("res://")).TrimEnd(Path.DirectorySeparatorChar);
            if (Path.GetDirectoryName(DiagnosticPaths.NoLinks(args[1])) != projectRoot) throw new InvalidDataException("probe_launcher_outside_project");
            output = DiagnosticPaths.RequireAttempt(projectRoot, args[3], "engine");
            var fixture = DiagnosticInputs.Load(args[1], args[2]); var request = fixture.Request;
            Check(fixture.Plan.RealSelectedBodyValidatedCount == 1 && fixture.Plan.RealDisplayReadyCount == 0, "selected body is not runtime readiness");
            DiagnosticPaths.RejectOptionalLoaderManifest(fixture.AssetDirectory);
            loader = new SourceModelLoader(2, 4 * 1024 * 1024, fixture.AssetDirectory);
            body = loader.Create(request.Visual.Scene) ?? throw new InvalidDataException(loader.Error);
            DiagnosticPaths.RejectOptionalLoaderManifest(fixture.AssetDirectory);
            body.Name = "DiagnosticBody_NoRuntimeIdentity"; body.Visible = false; AddChild(body);
            const string prefix = SourceModelLoader.AssetRoot;
            var pins = request.Visual.BodyFiles.Select(p => (Name: p.Path[prefix.Length..], Bytes: p.ByteCount!.Value, Hash: p.GitBlob)).ToArray();
            Check(SourceModelLoader.HasVerifiedLoadedSource(body, request.Visual.Scene, pins), "actual imported bytes match selected closure");
            var cacheHit = loader.Create(request.Visual.Scene) ?? throw new InvalidDataException(loader.Error);
            try
            {
                Check(loader.CacheHits == 1 && SourceModelLoader.HasVerifiedLoadedSource(cacheHit, request.Visual.Scene, pins), "cache hit retains exact consumed-byte proof");
                var badPins = pins.ToArray(); badPins[0] = (badPins[0].Name, badPins[0].Bytes, new string('0', 40));
                Check(!SourceModelLoader.HasVerifiedLoadedSource(cacheHit, request.Visual.Scene, badPins), "cache proof rejects substituted identity");
            }
            finally { cacheHit.Free(); }
            var meshes = Descendants(body).OfType<MeshInstance3D>().ToArray();
            var skeletons = Descendants(body).OfType<Skeleton3D>().ToArray();
            Check(skeletons.Sum(x => x.GetBoneCount()) is > 0 and <= 256, "bounded diagnostic bone sampling");
            Check(meshes.Length == request.Visual.MeshCount && meshes.All(m => m.Mesh is not null && m.Mesh.GetSurfaceCount() > 0), "imported body meshes exist");
            Check(skeletons.Length == request.Visual.SkinCount && skeletons.All(s => s.GetBoneCount() > 0) &&
                meshes.All(m => m.Skin is not null && m.GetNodeOrNull<Skeleton3D>(m.Skeleton) is not null), "skin has a live skeleton binding");
            var materials = meshes.SelectMany(m => Enumerable.Range(0, m.Mesh!.GetSurfaceCount()).Select(i => m.GetActiveMaterial(i))).ToArray();
            Check(materials.All(m => m is StandardMaterial3D { AlbedoTexture: not null }), "imported materials retain original texture");
            Check(materials.Select(m => m.GetInstanceId()).Distinct().Count() == request.Visual.MaterialCount, "material count matches body descriptor");
            var players = Descendants(body).OfType<AnimationPlayer>().Where(p => p.HasAnimation("idle")).ToArray();
            Check(players.Length == 1, "one selected idle animation player");
            var player = players.Single(); var clip = player.GetAnimation("idle");
            Check(clip.Length is > 0 and <= 10 && clip.GetTrackCount() > 0, "loaded idle has bounded positive duration and tracks");
            // Explicit NEW selected-idle loop, not a claim that all original prefab clips were recovered.
            clip.LoopMode = Animation.LoopModeEnum.Linear;
            body.Position = new((float)request.Placement.X, (float)request.Placement.Y, (float)request.Placement.Z);
            body.Rotation = new(0, -Mathf.DegToRad((float)request.Placement.HeadingDegrees), 0);
            body.Scale = Vector3.One * (float)request.Placement.ModelScale;
            ConfigureScene(fixture.Camera);
            player.Play("idle"); body.Visible = true;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            player.Seek(0, true); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            float[] firstPose = Pose(skeletons);
            player.Seek(clip.Length * .37, true); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            float[] otherPose = Pose(skeletons);
            Check(firstPose.Length == otherPose.Length && firstPose.Zip(otherPose).Any(p => Math.Abs(p.First - p.Second) > 0.000001f), "idle changes a skeleton pose, not just a clip label");
            Check(firstPose.All(float.IsFinite) && otherPose.All(float.IsFinite), "bone pose samples are finite");
            // Calibration seeks above demonstrate distinct sampled poses only. From this reset
            // through the observation window below there is NO seek, Advance, speed change, or manual pose write.
            player.Seek(0, true);
            const float poseThreshold = 0.000001f;
            var playback = new List<PlaybackSample>(); var captures = new List<CaptureSample>();
            int wraps = 0; double began = Time.GetTicksMsec() / 1000.0, nextSample = 0;
            double interval = Math.Max(.04, clip.Length / 60.0);
            while (Time.GetTicksMsec() / 1000.0 - began < clip.Length * 2.2)
            {
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                double elapsed = Time.GetTicksMsec() / 1000.0 - began;
                if (elapsed < nextSample) continue;
                nextSample = elapsed + interval;
                if (playback.Count >= 512) throw new InvalidDataException("probe_observation_budget");
                double position = player.CurrentAnimationPosition; float[] pose = Pose(skeletons);
                if (!double.IsFinite(position) || position < 0 || position > clip.Length + .0001 || !pose.All(float.IsFinite) ||
                    player.CurrentAnimation != "idle" || !player.IsPlaying()) throw new InvalidDataException("probe_natural_sample");
                float delta = 0;
                if (playback.LastOrDefault() is { } previous)
                {
                    if (elapsed <= previous.ElapsedSeconds) throw new InvalidDataException("probe_nonmonotonic_clock");
                    if (position + .0001 < previous.AnimationPositionSeconds) wraps++;
                    delta = MaximumDifference(previous.LocalBoneTransforms, pose);
                }
                playback.Add(new(Engine.GetProcessFrames(), elapsed, position, wraps, delta, pose));
                if (wraps == 0 && captures.Count == 0 && position >= clip.Length * .15)
                    captures.Add(await Capture(output, "body-natural-a.png", player, began));
                else if (wraps == 0 && captures.Count == 1 && position >= clip.Length * .70)
                    captures.Add(await Capture(output, "body-natural-b.png", player, began));
            }
            Check(playback.Count >= 8 && wraps >= 2, "natural animation time advances across two observed loop boundaries");
            bool ChangedWithinCycle(int cycle) => playback.Zip(playback.Skip(1)).Any(pair =>
                pair.First.CompletedWraps == cycle && pair.Second.CompletedWraps == cycle &&
                pair.Second.AnimationPositionSeconds > pair.First.AnimationPositionSeconds + .0001 && pair.Second.MaximumPoseDelta > poseThreshold);
            Check(ChangedWithinCycle(0) && ChangedWithinCycle(1),
                "finite local bone transforms change above threshold in both naturally played cycles");
            Check(captures.Count == 2, "two naturally played body phases captured for visual review");
            Check(body.Scale == Vector3.One * (float)request.Placement.ModelScale && request.SourceRecord.NativeDirection is null,
                "NEW placement/heading/scale do not rewrite source direction");
            captures.Add(await Capture(output, "body-diagnostic.png", player, began));
            Check(captures.Count == 3, "final viewport and natural observation evidence captured");
            WriteResult(output, new {
                status = "PASS_ENGINE_BODY_DIAGNOSTIC_NOT_WORLD_NPC", checks, request.Scope, request.SourcePlanIdentity, request.DisplayPlanIdentity,
                originIdentity = request.SourceRecord.Source.OriginIdentitySha256, request.SourceRecord.SourceTemplateKey, request.SourceRecord.InstanceDisplayName,
                request.SourceRecord.SourceKind, request.SourceRecord.InitialLevelWordAssignment, request.SourceRecord.InitialBaseHpAssignment,
                request.SourceRecord.InitialMaxHpSetterInput, request.SourceRecord.InitialCurrentHpSetterInput, request.SourceRecord.FutureVitalsKnowledge,
                request.SourceRecord.NativeX, request.SourceRecord.NativeY, request.SourceRecord.NativeDirection, request.SourceRecord.NativeDirectionKnowledge,
                request.SourceRecord.RequestedScript, scriptExecuted = false, originalWorldDbReverified = false, fullPrefabAnimationCollectionComplete = false,
                historicalAttachmentCompletenessKnown = false, runtimeReady = 0, runtimeUid = (uint?)null, selectedClientEntry = (string?)null,
                fixture.LauncherSha256, fixture.WitnessCount, fixture.Camera, request.Placement, request.Visual.DescriptorId, request.Visual.Scene,
                observationPolicy = "Natural playback; no seek/advance/manual pose changes inside observation window",
                poseComponentConvention = "12 local affine-transform components per bone (basis columns then origin), quaternion-sign invariant",
                poseThreshold, observedLoopWraps = wraps, naturalPlayback = playback, captures, sourceCapabilities = request.SourceRecord.Capabilities,
                files = pins.Select(p => new { path = p.Name, bytes = p.Bytes, gitBlob = p.Hash }), meshes = meshes.Length, skeletons = skeletons.Length, bones = skeletons.Sum(s => s.GetBoneCount()),
                importedIdleDurationSeconds = clip.Length, importedIdleTracks = clip.GetTrackCount(), sourceProjectionApplied = false,
                presentationPolicy = "NEW neutral 3D body inspection. No ActorView -60-degree projection, no world grounding, no NPC interaction.",
                fullSourceHistoricalRestored = false, worldRosterAllocated = false, originalModelsCopied = false,
                screenshot = "body-diagnostic.png", screenshotRequiresVisualReview = true
            });
            GD.Print("FIXED_NPC_BODY_PROBE_PASS checks=" + checks + " runtime-ready=0"); GetTree().Quit(0);
        }
        catch (Exception e)
        {
            GD.PrintErr("FIXED_NPC_BODY_PROBE_FAIL " + e);
            try { if (output is not null && Directory.Exists(output)) WriteResult(output, new { status = "FAIL", checks, error = e.ToString(), runtimeReady = 0 }); }
            catch (Exception writeError) { GD.PrintErr("FIXED_NPC_BODY_EVIDENCE_WRITE_REFUSED " + writeError.Message); }
            GetTree().Quit(1);
        }
    }
    private void ConfigureScene(DiagnosticCamera spec)
    {
        var environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color(.065f,.08f,.11f),
            AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 1 };
        AddChild(new WorldEnvironment { Environment = environment });
        var camera = new Camera3D { Position = new((float)spec.X,(float)spec.Y,(float)spec.Z), Projection = Camera3D.ProjectionType.Orthogonal,
            Size = (float)spec.OrthographicSize, Near = .01f, Far = 100, Current = true };
        AddChild(camera); camera.LookAt(new((float)spec.TargetX,(float)spec.TargetY,(float)spec.TargetZ));
        var hud = new CanvasLayer(); AddChild(hud);
        hud.AddChild(new Label { Position = new(18,14), Text = "NEW isolated body diagnostic | not a world NPC\nKind6 / level0 / initial HP1 / native facing Unknown\nOriginal body + idle only | no UID / roster / gameplay", Modulate = Colors.White });
        // No generated body proxy, gameplay health bar, source-font dependency or inferred floor placement.
    }
    private sealed record PlaybackSample(ulong EngineFrame, double ElapsedSeconds, double AnimationPositionSeconds,
        int CompletedWraps, float MaximumPoseDelta, float[] LocalBoneTransforms);
    private sealed record CaptureSample(string FileName, double ElapsedSeconds, double AnimationPositionSeconds, int Bytes, string Sha256);
    private async Task<CaptureSample> Capture(string output, string name, AnimationPlayer player, double began)
    {
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        using var image = GetViewport().GetTexture().GetImage();
        if (image.GetWidth() != 960 || image.GetHeight() != 720) throw new InvalidDataException("probe_viewport_size");
        byte[] png = image.SavePngToBuffer(); DiagnosticPaths.WriteNew(output, name, png);
        string hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(png)).ToLowerInvariant();
        return new(name, Time.GetTicksMsec() / 1000.0 - began, player.CurrentAnimationPosition, png.Length, hash);
    }
    private static float MaximumDifference(float[] a, float[] b)
    { if (a.Length != b.Length) throw new InvalidDataException("probe_pose_shape"); return a.Zip(b).Max(p => Math.Abs(p.First - p.Second)); }
    private static float[] Pose(IEnumerable<Skeleton3D> skeletons) => skeletons.SelectMany(s => Enumerable.Range(0,s.GetBoneCount()).SelectMany(i => {
        var t = s.GetBonePose(i); var x = t.Basis.X; var y = t.Basis.Y; var z = t.Basis.Z; var p = t.Origin;
        return new[] { x.X,x.Y,x.Z,y.X,y.Y,y.Z,z.X,z.Y,z.Z,p.X,p.Y,p.Z }; })).ToArray();
    private static IEnumerable<Node> Descendants(Node node)
    { yield return node; foreach (var child in node.GetChildren()) foreach (var n in Descendants(child)) yield return n; }
    private void Check(bool value, string message)
    { if (!value) throw new InvalidDataException("probe_check:" + message); checks++; GD.Print("PASS " + message); }
    private static void WriteResult(string output, object result) => DiagnosticPaths.WriteNew(output,"result.json",
        JsonSerializer.SerializeToUtf8Bytes(result,new JsonSerializerOptions { WriteIndented=true, IncludeFields=true }));
    public override void _ExitTree() { loader?.Dispose(); loader = null; }
}
