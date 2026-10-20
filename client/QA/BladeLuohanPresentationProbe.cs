using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.Weituo;
using Jianxia2.Client.SkillVisual.Wenshu;
using Jianxia2.Client.SkillVisual.Wuchang;
using Jianxia2.Client.SkillVisual.Damo;
using Jianxia2.Client.SkillVisual.Daxumi;
using Jianxia2.Client.SkillVisual.Fuhu;
using Jianxia2.Client.SkillVisual.Unarmed;
using Jianxia2.Client.SkillVisual.BladeBasic;
using Jianxia2.Client.SkillVisual.StaffBasic;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.QA;

// Original actor/glove-with-no-hand-model and mesh/texture/audio; synthetic
// already-admitted receipts. No damage formula, original server clock or pixels claim.
public partial class BladeLuohanPresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("PASS BLADE_LUOHAN "+label);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
    private static bool Live(Node n)=>GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion()&&n.IsInsideTree();
    private void GeometryDiagnosticProbe(bool mapSources = false)
    {
        string Diagnostic(AdventureView.MobileGeometryStage stage, Exception error) =>
            AdventureView.MobileGeometryDiagnostic(stage, error, 2, 10025, System.Environment.CurrentManagedThreadId);
        Check(Diagnostic(AdventureView.MobileGeometryStage.Verify, new InvalidDataException("mobile_map_identity")).Contains("stage=Verify kind=InvalidDataException reason=mobile_map_identity epoch=2 map=10025"), "geometry_verify_stage_keeps_safe_source_code");
        Check(Diagnostic(AdventureView.MobileGeometryStage.MapLoad, new InvalidOperationException("Unsupported converted-map schema")).Contains("reason=unsupported_converted_map_schema"), "geometry_map_schema_failure_is_distinct");
        Check(Diagnostic(AdventureView.MobileGeometryStage.MapLoad, new InvalidOperationException("PNG decode failed: C:/private/location.png")).Contains("reason=map_png_decode_failed"), "geometry_png_failure_has_fixed_reason");
        Check(Diagnostic(AdventureView.MobileGeometryStage.MapLoad, new InvalidOperationException("Map texture is missing from export: secret/path")).Contains("reason=map_export_texture_missing"), "geometry_export_texture_failure_has_fixed_reason");
        Check(Diagnostic(AdventureView.MobileGeometryStage.GeometryEvent, new InvalidOperationException("ordinary_scope_binding_invalid")).Contains("stage=GeometryEvent kind=InvalidOperationException reason=ordinary_scope_binding_invalid"), "geometry_callback_scope_failure_is_not_attributed_to_assets");
        Check(Diagnostic(AdventureView.MobileGeometryStage.ChangedEvent, new InvalidOperationException("ordinary_adapter_already_attached")).Contains("stage=ChangedEvent"), "geometry_changed_event_is_separate_stage");
        string withheld = Diagnostic(AdventureView.MobileGeometryStage.Reconcile, new InvalidOperationException("password=secret\r\nrequest={payload} C:/private/location.png"));
        Check(withheld.Contains("reason=unclassified_message_withheld") && !withheld.Contains("secret") && !withheld.Contains("payload") && !withheld.Contains("private") && !withheld.Contains('\r') && !withheld.Contains('\n'), "geometry_unknown_message_and_sensitive_payload_withheld");
        Exception thrown;
        try { throw new InvalidOperationException("ordinary_scope_binding_invalid"); } catch (Exception error) { thrown = error; }
        string located = Diagnostic(AdventureView.MobileGeometryStage.GeometryEvent, thrown);
        Check(located.Contains("GeometryDiagnosticProbe") && located.Contains("entry_thread=") && located.Contains("current_thread=") && !located.Contains("/workspace/") && !located.Contains("C:/"), "geometry_stack_has_method_without_full_filesystem_path_and_thread_context");
        Check(Diagnostic(AdventureView.MobileGeometryStage.MapLoad, new InvalidOperationException("The requested operation requires an element of type 'Number', but the target element has type 'String'.")).Contains("reason=json_element_kind_mismatch"), "geometry_json_kind_mismatch_has_bounded_reason");
        if (mapSources) GeometrySourcesContractChecks();
        GD.Print(located);
        GD.Print($"GEOMETRY_DIAGNOSTIC_PASS checks={_checks} scope={(mapSources ? "format_stage_and_real_map_sources_contract" : "format_and_stage_contract_only")} real_map_load=false");
        GetTree().Quit(0);
    }
    private void GeometrySourcesContractChecks()
    {
        string root = ProjectSettings.GlobalizePath("res://");
        var definition = MobileMapDefinition.Default;
        string relative = definition.ResourceDirectory[6..] + "/map.json";
        using var actual = System.Text.Json.JsonDocument.Parse(AssetFile.Read(root, relative, default));
        var map = actual.RootElement;
        var sources = map.GetProperty("sources");
        Check(sources.ValueKind == System.Text.Json.JsonValueKind.Object && sources.EnumerateObject().Count() == 2191 &&
            sources.TryGetProperty(definition.SceneIdentity, out var originalScene) && originalScene.ValueKind == System.Text.Json.JsonValueKind.String,
            "actual_official_map25_sources_object_has_2191_keys_and_exact_scene");
        bool oldThrows = false;
        try { _ = sources.EnumerateArray().Any(source => source.GetString() == definition.SceneIdentity); }
        catch (InvalidOperationException) { oldThrows = true; }
        Check(oldThrows, "actual_official_object_reproduces_original_array_api_failure");
        MobileBootstrapAssets.VerifyGeometryIdentity(map, definition);
        Check(true, "same_actual_map_passes_fixed_production_identity_contract");
        string SceneMap(string value) => "{\"" + definition.SceneIdentity + "\":" + value + "}";
        string Sample(string source, string schema = "1", string id = "10025") =>
            "{\"schemaVersion\":" + schema + ",\"id\":" + id + ",\"sources\":" + source + "}";
        bool Rejected(string json)
        {
            using var sample = System.Text.Json.JsonDocument.Parse(json);
            try { MobileBootstrapAssets.VerifyGeometryIdentity(sample.RootElement, definition); return false; }
            catch (InvalidDataException error) when (error.Message == "mobile_map_identity") { return true; }
        }
        string valid = SceneMap("\"" + new string('a', 64) + "\"");
        Check(Rejected(Sample("[\"" + definition.SceneIdentity + "\"]")), "legacy_array_sources_shape_is_rejected_without_json_kind_exception");
        Check(Rejected(Sample("null")), "unknown_null_sources_shape_is_rejected");
        Check(Rejected(Sample("{}")), "missing_exact_scene_key_is_rejected");
        Check(Rejected(Sample(SceneMap("123"))), "nonstring_scene_source_value_is_rejected");
        Check(Rejected(Sample(SceneMap("\"bad\""))) && Rejected(Sample(SceneMap("\"" + new string('z', 64) + "\""))), "malformed_scene_digest_shape_is_rejected");
        Check(Rejected(Sample(valid, id: "10008")) && Rejected(Sample(valid, id: "\"10025\"")), "wrong_or_wrong_typed_map_identity_is_rejected");
        Check(Rejected(Sample(valid, schema: "2")) && Rejected(Sample(valid, schema: "\"1\"")), "wrong_or_wrong_typed_schema_is_rejected");
        Check(Rejected(Sample(valid.Replace("Assets/", "assets/", StringComparison.Ordinal))), "scene_path_key_match_is_ordinal_exact");
        using (var edited = System.Text.Json.JsonDocument.Parse(Sample(valid)))
            MobileBootstrapAssets.VerifyGeometryIdentity(edited.RootElement, definition);
        Check(true, "valid_edited_source_digest_is_not_a_historical_hash_lock");
        string firstTexture = map.GetProperty("textures").EnumerateObject().First().Value.GetProperty("path").GetString()!;
        bool reachedMissingTexture = false;
        try { _ = MobileBootstrapAssets.VerifyGeometry(root, default, definition); }
        catch (InvalidDataException error) when (error.Message.StartsWith("asset_read_failed:" + firstTexture[6..] + ":", StringComparison.Ordinal))
        { reachedMissingTexture = !System.IO.File.Exists(System.IO.Path.Combine(root, firstTexture[6..])); }
        Check(reachedMissingTexture, "original_verify_crosses_real_four_files_and_fails_closed_at_first_missing_png");
        GD.Print($"MAP_SOURCES_CONTRACT_PASS actual_map=10025 sources=2191 textures=887 complete_map_load=false expected_missing_texture={firstTexture}");
    }
    private void NavigationIdentityProbe()
    {
        var east = MobileMapDefinition.Default;
        var west = MobileMapDefinition.Resolve(8, portalTravel:true);
        string PathFor(MobileMapDefinition definition) => ProjectSettings.GlobalizePath(definition.ResourceDirectory + "/navigation.json.gz");
        var oldDefault = Jianxia2.Client.Networking.MobileBootstrap.MobileOnePathState.LoadNavigation(PathFor(east));
        Check(oldDefault.IsNative && oldDefault.PolygonCount > 0, "original25_navigation_default_call_remains_valid");
        var currentEast = Jianxia2.Client.Networking.MobileBootstrap.MobileOnePathState.LoadNavigation(PathFor(east), east);
        var currentWest = Jianxia2.Client.Networking.MobileBootstrap.MobileOnePathState.LoadNavigation(PathFor(west), west);
        Check(currentEast.IsNative && currentEast.PolygonCount == oldDefault.PolygonCount, "explicit_confirmed25_definition_loads_original25_mesh");
        Check(currentWest.IsNative && currentWest.PolygonCount > 0, "explicit_confirmed8_definition_loads_original8_mesh");
        bool RejectedLoad(string path, MobileMapDefinition? definition = null)
        {
            try { _ = Jianxia2.Client.Networking.MobileBootstrap.MobileOnePathState.LoadNavigation(path, definition); return false; }
            catch (InvalidDataException error) when (error.Message == "mobile_navigation_identity") { return true; }
        }
        Check(RejectedLoad(PathFor(west)), "old_default25_call_still_rejects_actual8_navigation");
        Check(RejectedLoad(PathFor(west), east) && RejectedLoad(PathFor(east), west), "actual25_8_navigation_cross_identity_is_rejected_both_directions");
        using var actualWest = System.Text.Json.JsonDocument.Parse(Jianxia2.Shared.NavigationMesh.ReadPayload(PathFor(west)));
        Check(actualWest.RootElement.GetProperty("navigation").GetProperty("source").GetProperty("scene").GetString() == west.SceneIdentity,
            "actual8_original_scene_matches_confirmed_catalog_definition");
        bool RejectedShape(string scene, string kind = "\"unity-native-navmesh-v16\"", string schema = "1")
        {
            using var sample = System.Text.Json.JsonDocument.Parse("{\"schemaVersion\":" + schema + ",\"navigation\":{\"kind\":" + kind + ",\"source\":{\"scene\":" + scene + "}}}");
            try { Jianxia2.Client.Networking.MobileBootstrap.MobileOnePathState.VerifyNavigationIdentity(sample.RootElement, west); return false; }
            catch (InvalidDataException error) when (error.Message == "mobile_navigation_identity") { return true; }
        }
        Check(RejectedShape("\"Assets/AssetUse/Scene/unknown.unity\"") && RejectedShape("null") && RejectedShape("8"), "unknown_or_nonstring_scene_is_rejected");
        string sourceScene = System.Text.Json.JsonSerializer.Serialize(west.SceneIdentity);
        Check(RejectedShape(sourceScene, kind:"\"unknown\"") && RejectedShape(sourceScene, kind:"null") && RejectedShape(sourceScene, schema:"2"), "unknown_navigation_kind_or_schema_remains_rejected");
        bool unsupported = false;
        try { _ = MobileMapDefinition.Resolve(999); } catch (ArgumentOutOfRangeException) { unsupported = true; }
        Check(unsupported, "definition_catalog_does_not_admit_arbitrary_map_ids");
        GD.Print($"NAVIGATION_IDENTITY_PASS checks={_checks} original25_polygons={currentEast.PolygonCount} original8_polygons={currentWest.PolygonCount} full_scene=false");
        GetTree().Quit(0);
    }
    public override async void _Ready()
    {
        try
        {
            if(System.Environment.GetEnvironmentVariable("JIANXIA_NAVIGATION_IDENTITY_PROBE")=="1"){NavigationIdentityProbe();return;}
            if(System.Environment.GetEnvironmentVariable("JIANXIA_MAP_SOURCES_PROBE")=="1"){GeometryDiagnosticProbe(mapSources:true);return;}
            if(System.Environment.GetEnvironmentVariable("JIANXIA_GEOMETRY_DIAGNOSTIC_PROBE")=="1"){GeometryDiagnosticProbe();return;}
            if(System.Environment.GetEnvironmentVariable("JIANXIA_STAFF_BASIC_ATTACK_PROBE")=="1"){await BasicAttackProbe(staff:true);return;}
            if(System.Environment.GetEnvironmentVariable("JIANXIA_GLOVE_BASIC_ATTACK_PROBE")=="1"){await BasicAttackProbe(glove:true);return;}
            if(System.Environment.GetEnvironmentVariable("JIANXIA_BLADE_BASIC_ATTACK_PROBE")=="1"){await BasicAttackProbe(true);return;}
            if(System.Environment.GetEnvironmentVariable("JIANXIA_BASIC_ATTACK_PROBE")=="1"){await BasicAttackProbe();return;}
            if(System.Environment.GetEnvironmentVariable("JIANXIA_ENEMY_FACING_PROBE")=="1"){await EnemyChaseProbe(facing:true);return;}
            if(System.Environment.GetEnvironmentVariable("JIANXIA_ENEMY_CHASE_PROBE")=="1"){await EnemyChaseProbe();return;}
            if(System.Environment.GetEnvironmentVariable("JIANXIA_ENEMY_LIFE_PROBE")=="1"){await EnemyLifeProbe();return;}
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            int bodyCount=actor.SourceMeshCount;actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);actor._Process(.01);
            Check(bodyCount==4&&actor.SourceMeshCount==4&&actor.EquippedAppearanceAttachmentCount==0,"real1005_hand0_keeps_body_without_fake_weapon_geometry");
            var target=new ActorView();AddChild(target);target.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);target.SetSourceHeading(0);
            Check(target.SourceMeshCount>0&&target.ResolveSourceSocket(LuohanSourceData.HitSocket) is not null,"original_source1183_model_and_exact_hit0_socket");
            var source=LuohanSourceData.Load();
            Check(source.Tracks.Count==123&&source.Layers.Count==5&&source.Vertices.Length==24&&source.Indices.Length==36&&LuohanSourceData.ClipDuration==.4666667&&LuohanSourceData.SerializedClipStopTime==1,"original123_tracks_mesh_and_distinct_keytail_serialized_envelope");
            var definition=new MobileBladeActionDefinition{DefinitionId=MobileBladeRootCombatContract.LuohanDefinitionId,ConfigurationDigest=new string('c',64),SourceSkillId=35,DisplaySkillId=11069,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000};
            definition=definition with{Cooldown=MobileBladeCooldownContract.ForDefinitionId(definition.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(definition.DefinitionId)};
            Check(MobileBladeRootCombatContract.IsDefinitionShapeValid(definition)&&MobileBladeRootCombatContract.ExpectedImpactCount(definition)==1,"exact35_Gas1_definition_without177178");
            var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            TumoDemoVisualIdentity Root(long owner,bool stages=true)
            {
                visual.Retire();var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),checked((uint)owner),checked((ulong)(1000+owner)),definition,true);
                if(!visual.BindAccepted188(owner,id,actor))throw new InvalidDataException("root_fixture");
                if(stages&&(!visual.Observe(owner,id,1,193)||!visual.Observe(owner,id,2,194,166)||!visual.Observe(owner,id,3,195,300)))throw new InvalidDataException("stage_fixture");
                return id;
            }
            var first=Root(1,false);bool current=true;
            Check(visual.ActionCount==0&&visual.LuohanActiveCount==0,"accepted188_alone_does_not_animate_or_hit");
            Check(visual.Observe(1,first,1,193)&&visual.ActionCount==1&&actor.CurrentClip==LuohanSourceData.ClipName,"actual193_starts_original3011_once");
            var sampler=Nodes(actor).OfType<LuohanSourceAnimation>().Single(n=>!n.Finished);
            Check(sampler.BoundTrackCount==123&&!visual.Observe(1,first,1,193),"full_original_binding_and_duplicate193_suppression");
            visual.Advance(.166);
            Check(visual.Observe(1,first,2,194,166)&&visual.ChannelSoundCount==0&&visual.PlayingSoundCount==0&&visual.LuohanHitSoundCount==0,"actual194_empty_original_channel_is_silent");
            Check(!visual.ObserveConfirmedDamage(1,first,3,2,23,target,()=>current),"176_cannot_precede195");
            Check(visual.Observe(1,first,3,195,300)&&visual.LuohanImpactCount==0&&visual.LuohanHitSoundCount==0,"actual195_does_not_infer_hit_or_sound");
            Check(!visual.ObserveConfirmedDamage(1,first with{TargetCreation=new object()},4,2,23,target,()=>current),"wrong_target_creation_does_not_arm_effect");
            Check(visual.ObserveConfirmedDamage(1,first,4,2,23,target,()=>current)&&visual.LuohanImpactCount==1&&visual.LuohanHitSoundCount==1,"matching_positive176_starts_original_mesh_and_lhq_once");
            var impact=Nodes(target).OfType<LuohanMeshImpact>().Single(n=>!n.Finished);
            Check(impact.AllocatedParticleCount==8&&impact.ZeroCapacityEmitterCount==1&&impact.VisibleCount==4&&impact.GetParent()==target.ResolveSourceSocket("$hit/0"),"five_original_layers_eight_mesh_particles_at_exact_socket");
            using(var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),"SkillVisual/Source/lhq.ogg",default,20000)))
                Check(expected is not null&&Nodes(visual).OfType<AudioStreamPlayer>().Any(p=>Live(p)&&Math.Abs(p.Stream.GetLength()-expected.GetLength())<1e-8),"actual_audio_stream_uses_original_lhq");
            Check(!visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>current)&&!visual.ObserveConfirmedDamage(1,first,5,2,23,target,()=>current,2),"duplicate_main_and_unknown_ordinal2_do_not_replay");
            target.SetSourceHeading(90);visual.Advance(.05);
            Check(!impact.Finished&&impact.VisibleCount>0&&impact.Position==Vector3.Zero,"same_creation_turn_keeps_original_local_hit_geometry");
            visual.Advance(LuohanSourceData.ClipDuration-.216);
            var track=source.Tracks.First(t=>t.Kind=="Rotation"&&t.BoneName=="Bip001 L UpperArm");
            var pose=sampler.ReadBoundPose(track.Path);
            Check(sampler.Finished&&Math.Abs(sampler.Age-LuohanSourceData.ClipDuration)<1e-8&&pose is not null&&Math.Abs(pose.Rotation.Dot(track.Rotation(LuohanSourceData.ClipDuration)))>.99999f,"natural_original_last_key_sampled_before_idle");
            Check(visual.Active&&actor.CurrentClip=="idle"&&visual.ChannelSoundCount==0,"key_tail_does_not_synthesize197_or_channel_audio");
            visual.Advance(.5333333);
            Check(visual.Observe(1,first,6,197)&&!visual.Active&&!impact.Finished,"matching1000ms197_keeps_confirmed1_5s_hit_tail");
            Check(!visual.ObserveConfirmedDamage(1,first,7,2,23,target,()=>current),"ended_root_cannot_add_new_effect");
            visual.Advance(.6660001);Check(impact.Finished,"source_hit_duration_finishes_from_actual176_age");
            var zero=Root(2);int count=visual.LuohanImpactCount;
            Check(!visual.ObserveConfirmedDamage(2,zero,4,2,0,target,()=>true)&&!visual.ObserveConfirmedDamage(2,zero,5,2,23,target,()=>true)&&visual.LuohanImpactCount==count,"zero_consumes_main_without_effect_or_replay");
            var miss=Root(3);Check(!visual.ObserveConfirmedDamage(3,miss,4,1,0,target,()=>true)&&visual.LuohanImpactCount==count,"real_dodge_does_not_play_hit");
            var canceled=Root(4);Check(visual.Observe(4,canceled,4,197,isCanceled:true)&&!visual.ObserveConfirmedDamage(4,canceled,5,2,23,target,()=>true)&&visual.LuohanImpactCount==count,"cancel_before_impact_stops_sampler_without_fake_hit");
            var replaced=Root(5);current=true;visual.ObserveConfirmedDamage(5,replaced,4,2,23,target,()=>current);
            var old=Nodes(target).OfType<LuohanMeshImpact>().Single(n=>!n.Finished);
            current=false;visual.Advance(0);Check(old.Finished&&visual.LuohanActiveCount<=1,"83_newcreation_closure_clears_confirmed_mesh_audio");
            var fatal=Root(6);target.UpdateState(Vector3.Zero,false,true,true);string death=target.CurrentClip;
            Check(visual.ObserveConfirmedDamage(6,fatal,4,2,23,target,()=>true)&&target.Dead&&target.CurrentClip==death,"same_creation_fatal_feedback_never_overwrites_Death");
            var fatalImpact=Nodes(target).OfType<LuohanMeshImpact>().Single(n=>!n.Finished);
            RemoveChild(target);Check(fatalImpact.Finished,"actual_actor_tree_exit_immediately_retires_hit");target.QueueFree();
            visual.Retire();Check(!visual.Active&&visual.LuohanActiveCount==0,"scope_retirement_clears_all_source_visuals");
            // A second actual actor uses public authorization, without owner188 or the local Hero.
            var remote=new ActorView();AddChild(remote);remote.Initialize(43,"",TrainingAssets.Model,Colors.White,true);remote.SetProcess(false);
            remote.ConfigureDirectSourceLocomotion();remote.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);remote.UpdateState(Vector3.Zero,false,false,true);remote._Process(.01);
            var remoteTarget=new ActorView();AddChild(remoteTarget);remoteTarget.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);remoteTarget.SetProcess(false);remoteTarget.UpdateState(Vector3.Zero,false,false,true);
            var observed=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(observed);
            var remoteScope=new object();var remoteCreation=new object();var remoteTargetCreation=new object();
            var publicRoot=new TumoDemoVisualIdentity(remoteScope,remoteCreation,remoteTargetCreation,41,(43UL<<32)|1,definition,true);
            string heroClip=actor.CurrentClip;bool remoteCurrent=true;
            Check(remote.SourceMeshCount==4&&remote.EquippedAppearanceAttachmentCount==0&&observed.BindObservedRoot(100,publicRoot,remote)&&observed.Diagnostic=="admitted_public_root_waiting_for_actual193","public_authorization_binds_true_second_glove_actor_without188");
            Check(observed.ActionCount==0&&observed.Observe(100,publicRoot,101,193)&&remote.CurrentClip==LuohanSourceData.ClipName&&actor.CurrentClip==heroClip,"remote193_animates_only_remote_actor");
            Check(!observed.Observe(100,publicRoot with{CasterCreation=new object()},102,194,166),"remote_stage_wrong_caster_creation_cannot_advance");
            Check(observed.Observe(100,publicRoot,102,194,166)&&observed.Observe(100,publicRoot,103,195,300)&&observed.LuohanImpactCount==0&&observed.PlayingSoundCount==0,"remote194_195_do_not_guess_damage_or_sound");
            Check(observed.ObserveConfirmedDamage(100,publicRoot,104,2,25,remoteTarget,()=>remoteCurrent)&&observed.LuohanImpactCount==1&&observed.LuohanHitSoundCount==1,"public_correlated_positive176_drives_exact_original_hit_and_lhq");
            var remoteImpact=Nodes(remoteTarget).OfType<LuohanMeshImpact>().Single(n=>!n.Finished);
            Check(remoteImpact.GetParent()==remoteTarget.ResolveSourceSocket("$hit/0")&&remoteImpact.AllocatedParticleCount==8,"remote_hit_uses_current_target_original_socket_mesh");
            Check(!observed.ObserveConfirmedDamage(100,publicRoot,105,2,25,remoteTarget,()=>remoteCurrent),"public_duplicate_ordinal1_cannot_repeat_effect");
            observed.Advance(1);
            Check(observed.Observe(100,publicRoot,106,197)&&!observed.Active&&!remoteImpact.Finished&&actor.CurrentClip==heroClip,"public197_preserves_confirmed_hit_tail_and_local_actor");
            remoteCurrent=false;observed.Advance(0);
            Check(remoteImpact.Finished&&observed.LuohanActiveCount==0,"observer83_creation_closure_clears_old_hit_tail");
            var newPublicRoot=publicRoot with{TargetCreation=new object(),Serial=42,Instance=(43UL<<32)|2};
            Check(observed.BindObservedRoot(110,newPublicRoot,remote)&&observed.Observe(110,newPublicRoot,111,193)&&observed.Observe(110,newPublicRoot,112,194,166)&&observed.Observe(110,newPublicRoot,113,195,300),"fresh_public_root_uses_new_target_creation");
            Check(!observed.ObserveConfirmedDamage(110,newPublicRoot,114,1,0,remoteTarget,()=>true)&&observed.LuohanImpactCount==1,"public_real_miss_has_no_hit_or_audio");
            Check(observed.Observe(110,newPublicRoot,115,197,isCanceled:true)&&!observed.Active,"public_cancel_retires_remote_action");
            var fatalPublicRoot=newPublicRoot with{Serial=43,Instance=(43UL<<32)|3};observed.BindObservedRoot(120,fatalPublicRoot,remote);observed.Observe(120,fatalPublicRoot,121,193);observed.Observe(120,fatalPublicRoot,122,194,166);observed.Observe(120,fatalPublicRoot,123,195,300);
            remoteTarget.UpdateState(Vector3.Zero,false,true,true);string remoteDeath=remoteTarget.CurrentClip;
            Check(observed.ObserveConfirmedDamage(120,fatalPublicRoot,124,2,25,remoteTarget,()=>true)&&remoteTarget.Dead&&remoteTarget.CurrentClip==remoteDeath,"public_fatal_same_creation_feedback_does_not_cover_Death");
            RemoveChild(remote);Check(!observed.Active&&observed.LuohanActiveCount==0,"remote_caster_tree_exit_retires_action_and_confirmed_tail");
            remote.QueueFree();remoteTarget.QueueFree();observed.QueueFree();
            // The same public binding drives three already-existing source presenters.
            foreach(int groupDisplay in new[]{11070,11072,11073})
            {
                int groupSource=groupDisplay switch{11070=>36,11072=>38,_=>39};
                string groupDefinitionId=groupDisplay switch{11070=>MobileBladeRootCombatContract.JiayeDefinitionId,11072=>MobileBladeRootCombatContract.WeituoDefinitionId,_=>MobileBladeRootCombatContract.WenshuDefinitionId};
                string groupClip=groupDisplay switch{11070=>JiayeSourceData.ClipName,11072=>WeituoSourceData.ClipName,_=>WenshuSourceData.ClipName};
                var groupDefinition=definition with{DefinitionId=groupDefinitionId,SourceSkillId=groupSource,DisplaySkillId=groupDisplay,Cooldown=MobileBladeCooldownContract.ForDefinitionId(groupDefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(groupDefinitionId)};
                Check(MobileBladeObserverContract.IsDefinitionValid(groupDefinition)&&MobileBladeObserverContract.RequiresGloveGroupCapability(groupDefinition),$"public_{groupSource}_exact_v2_original_definition");
                var groupActor=new ActorView();AddChild(groupActor);groupActor.Initialize(43,"",TrainingAssets.Model,Colors.White,true);groupActor.SetProcess(false);
                groupActor.ConfigureDirectSourceLocomotion();groupActor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);groupActor.UpdateState(Vector3.Zero,false,false,true);groupActor._Process(.01);
                var groupTarget=new ActorView();AddChild(groupTarget);groupTarget.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);groupTarget.SetProcess(false);groupTarget.UpdateState(Vector3.Zero,false,false,true);
                var groupVisual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(groupVisual);
                var groupRoot=new TumoDemoVisualIdentity(new object(),new object(),new object(),1,(43UL<<32)|1,groupDefinition,true);bool groupCurrent=true;
                int GroupImpacts()=>groupDisplay switch{11070=>groupVisual.JiayeImpactCount,11072=>groupVisual.WeituoImpactCount,_=>groupVisual.WenshuImpactCount};
                int GroupSounds()=>groupDisplay switch{11070=>groupVisual.JiayeHitSoundCount,11072=>groupVisual.WeituoHitSoundCount,_=>groupVisual.WenshuHitSoundCount};
                Func<bool> GroupTailFinished()=>groupDisplay switch
                {
                    11070=>CaptureJiaye(),11072=>CaptureWeituo(),_=>CaptureWenshu()
                };
                Func<bool> CaptureJiaye(){var item=Nodes(groupTarget).OfType<JiayeMeshImpact>().Single(n=>!n.Finished);return ()=>item.Finished;}
                Func<bool> CaptureWeituo(){var item=Nodes(groupTarget).OfType<WeituoMeshImpact>().Single(n=>!n.Finished);return ()=>item.Finished;}
                Func<bool> CaptureWenshu(){var item=Nodes(groupTarget).OfType<WenshuMeshImpact>().Single(n=>!n.Finished);return ()=>item.Finished;}
                Check(groupVisual.BindObservedRoot(200,groupRoot,groupActor)&&groupVisual.Observe(200,groupRoot,201,193)&&groupActor.CurrentClip==groupClip&&actor.CurrentClip==heroClip,$"public_{groupSource}_193_exact_remote_action_only");
                WeituoReadyEffect? groupReady=groupDisplay==11072?Nodes(groupVisual).OfType<WeituoReadyEffect>().Single(n=>!n.Finished):null;
                Check(groupVisual.WeituoReadyCount==(groupDisplay==11072?1:0)&&GroupImpacts()==0&&GroupSounds()==0,$"public_{groupSource}_only_source38_has_ready_no_inferred_hit");
                groupVisual.Advance(.166);
                Check(groupVisual.Observe(200,groupRoot,202,194,166)&&groupVisual.Observe(200,groupRoot,203,195,300)&&groupVisual.ChannelSoundCount==0&&GroupImpacts()==0&&GroupSounds()==0,$"public_{groupSource}_194_silent_195_no_inferred_feedback");
                Check(!groupVisual.ObserveConfirmedDamage(200,groupRoot with{TargetCreation=new object()},204,2,25,groupTarget,()=>true),$"public_{groupSource}_wrong_creation_cannot_play_hit");
                Check(groupVisual.ObserveConfirmedDamage(200,groupRoot,204,2,25,groupTarget,()=>groupCurrent)&&GroupImpacts()==1&&GroupSounds()==1,$"public_{groupSource}_confirmed176_original_hit_sound_once");
                Func<bool> groupFinished=GroupTailFinished();
                Check(!groupVisual.ObserveConfirmedDamage(200,groupRoot,205,2,25,groupTarget,()=>true)&&GroupImpacts()==1,$"public_{groupSource}_duplicate176_suppressed");
                groupVisual.Advance(.834);
                Check(groupVisual.Observe(200,groupRoot,206,197)&&!groupVisual.Active&&!groupFinished()&&(groupReady is null||!groupReady.Finished),$"public_{groupSource}_normal197_preserves_original_independent_tails");
                groupVisual.Advance(.500001);
                Check(!groupFinished()&&(groupReady is null||groupReady.Finished),$"public_{groupSource}_ready_root_expiry_does_not_shorten_later_hit");
                groupVisual.Advance(.1660001);Check(groupFinished(),$"public_{groupSource}_hit_finishes_1_5s_after_real176");
                var groupMiss=groupRoot with{Serial=2,Instance=(43UL<<32)|2};
                groupVisual.BindObservedRoot(210,groupMiss,groupActor);groupVisual.Observe(210,groupMiss,211,193);groupVisual.Observe(210,groupMiss,212,194,166);groupVisual.Observe(210,groupMiss,213,195,300);
                int groupBeforeMiss=GroupImpacts();int groupSoundBeforeMiss=GroupSounds();
                Check(!groupVisual.ObserveConfirmedDamage(210,groupMiss,214,1,0,groupTarget,()=>true)&&GroupImpacts()==groupBeforeMiss&&GroupSounds()==groupSoundBeforeMiss,$"public_{groupSource}_zero_miss_has_no_hit_sound");
                Check(groupVisual.Observe(210,groupMiss,215,197,isCanceled:true)&&!groupVisual.Active&&!Nodes(groupVisual).OfType<WeituoReadyEffect>().Any(n=>!n.Finished),$"public_{groupSource}_cancel_clears_owned_ready_and_action");
                var groupFatal=groupRoot with{Serial=3,Instance=(43UL<<32)|3};groupVisual.BindObservedRoot(220,groupFatal,groupActor);groupVisual.Observe(220,groupFatal,221,193);groupVisual.Observe(220,groupFatal,222,194,166);groupVisual.Observe(220,groupFatal,223,195,300);
                groupTarget.UpdateState(Vector3.Zero,false,true,true);string groupDeath=groupTarget.CurrentClip;
                Check(groupVisual.ObserveConfirmedDamage(220,groupFatal,224,2,25,groupTarget,()=>groupCurrent)&&groupTarget.Dead&&groupTarget.CurrentClip==groupDeath,$"public_{groupSource}_fatal_same_creation_keeps_death");
                Func<bool> groupFatalFinished=GroupTailFinished();groupCurrent=false;groupVisual.Advance(0);
                Check(groupFatalFinished()&&!Nodes(groupVisual).OfType<WeituoReadyEffect>().Any(n=>!n.Finished),$"public_{groupSource}_83_newcreation_closure_clears_effects");
                RemoveChild(groupActor);Check(!groupVisual.Active,$"public_{groupSource}_remote_actor_exit_retires_root");
                groupActor.QueueFree();groupTarget.QueueFree();groupVisual.QueueFree();
            }
            // V3 representatives: two independent confirmed impacts, empty41 effects,
            // and Fuhu's nonzero chant. The other sealed source renderers are unchanged.
            foreach(int fullDisplay in new[]{11041,11038,11075,11046})
            {
                int fullSource=fullDisplay switch{11041=>28,11038=>31,11075=>41,_=>46};
                string fullId=fullDisplay switch{11041=>MobileBladeRootCombatContract.WuchangDefinitionId,11038=>MobileBladeRootCombatContract.DamoDefinitionId,11075=>MobileBladeRootCombatContract.DaxumiDefinitionId,_=>MobileBladeRootCombatContract.FuhuDefinitionId};
                string fullClip=fullDisplay switch{11041=>WuchangPresentationProfile.ClipName,11038=>DamoPresentationProfile.ClipName,11075=>DaxumiPresentationProfile.ClipName,_=>FuhuSourceData.ClipName};
                uint fullChant=fullDisplay==11046?633u:0u,fullChannel=fullDisplay switch{11041=>600u,11038=>466u,11075=>433u,_=>0u},fullCast=fullDisplay switch{11041=>266u,11038=>400u,11075=>266u,_=>433u};
                int fullStop=fullDisplay switch{11038=>1301,11046=>1067,_=>1000};
                var fullDefinition=definition with{DefinitionId=fullId,SourceSkillId=fullSource,DisplaySkillId=fullDisplay,ManaCost=fullDisplay switch{11041=>6,11038=>14,11046=>8,_=>0},ChantMilliseconds=fullChant,ChannelMilliseconds=fullChannel,CastMilliseconds=fullCast,NormalStopMilliseconds=fullStop,Followup=fullDisplay switch{11041=>MobileBladeRootCombatContract.WuchangFollowup,11038=>MobileBladeRootCombatContract.DamoFollowup,_=>null},Cooldown=MobileBladeCooldownContract.ForDefinitionId(fullId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(fullId)};
                Check(MobileBladeObserverContract.RequiresCompleteCapability(fullDefinition),$"complete_{fullSource}_exact_v3_definition");
                var fullActor=new ActorView();AddChild(fullActor);fullActor.Initialize(43,"",TrainingAssets.Model,Colors.White,true);fullActor.SetProcess(false);fullActor.ConfigureDirectSourceLocomotion();fullActor.UpdateState(Vector3.Zero,false,false,true);fullActor._Process(.01);
                fullActor.SetCombatTestEquipmentAppearance(fullDisplay==11046?CombatTestEquipmentAppearance.Staff:fullDisplay==11075?CombatTestEquipmentAppearance.FlyingFishHand:CombatTestEquipmentAppearance.Blade);fullActor._Process(.01);
                var fullTarget=new ActorView();AddChild(fullTarget);fullTarget.Initialize(28732,"",HumanoidImpactTargets.Model,Colors.White,true);fullTarget.SetProcess(false);fullTarget.UpdateState(Vector3.Zero,false,false,true);
                var fullVisual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(fullVisual);bool fullCurrent=true;
                var fullRoot=new TumoDemoVisualIdentity(new object(),new object(),new object(),1,(43UL<<32)|1,fullDefinition,true);
                Check(fullVisual.BindObservedRoot(300,fullRoot,fullActor)&&fullVisual.Observe(300,fullRoot,301,193,checked((int)fullChant))&&fullActor.CurrentClip==fullClip&&actor.CurrentClip==heroClip,$"complete_{fullSource}_193_remote_original_action_and_duration");
                Check(fullActor.EquippedAppearanceAttachmentCount==(fullDisplay==11075?0:1),$"complete_{fullSource}_actual_source_weapon_model_or_true_hand0");
                fullVisual.Advance(fullChant/1000.0);
                Check(fullVisual.Observe(300,fullRoot,302,194,checked((int)fullChannel))&&fullVisual.ChannelSoundCount==(fullDisplay==11046?0:1),$"complete_{fullSource}_194_exact_channel_or_original_empty");
                fullVisual.Advance(fullChannel/1000.0);
                Check(fullVisual.Observe(300,fullRoot,303,195,checked((int)fullCast))&&fullVisual.DamageSoundCount==0,$"complete_{fullSource}_195_never_infers_damage_sound");
                Check(fullVisual.ReadyStartCount==(fullDisplay is 11041 or 11038?1:0),$"complete_{fullSource}_original_ready_presence_only");
                Check(fullVisual.ObserveConfirmedDamage(300,fullRoot,304,2,15,fullTarget,()=>fullCurrent,1)&&fullVisual.DamageSoundCount==1,$"complete_{fullSource}_first_true_positive176_damage_sound_once");
                Check(!fullVisual.ObserveConfirmedDamage(300,fullRoot,305,2,15,fullTarget,()=>fullCurrent,1)&&fullVisual.DamageSoundCount==1,$"complete_{fullSource}_duplicate_ordinal1_silent");
                if(fullDisplay is 11041 or 11038)
                {
                    fullVisual.Advance(1);
                    Check(fullVisual.Active&&fullActor.CurrentClip=="idle",$"complete_{fullSource}_natural_animation_end_keeps_pending_second_impact");
                    Check(!fullVisual.ObserveConfirmedDamage(300,fullRoot with{TargetCreation=new object()},305,2,15,fullTarget,()=>true,2),$"complete_{fullSource}_second_impact_cannot_change_target_creation");
                    Check(fullVisual.ObserveConfirmedDamage(300,fullRoot,305,2,15,fullTarget,()=>fullCurrent,2)&&fullVisual.DamageSoundCount==2,$"complete_{fullSource}_second_confirmed_ordinal_plays_own_sound_after_action_tail");
                    Check(!fullVisual.ObserveConfirmedDamage(300,fullRoot,306,2,15,fullTarget,()=>true,2)&&!fullVisual.ObserveConfirmedDamage(300,fullRoot,306,2,15,fullTarget,()=>true,3),$"complete_{fullSource}_duplicate_second_and_third_ordinal_silent");
                }
                else fullVisual.Advance(fullStop/1000.0-(fullChant+fullChannel)/1000.0);
                Check(fullVisual.Observe(300,fullRoot,307,197)&&!fullVisual.Active&&fullVisual.PlayingSoundCount>0,$"complete_{fullSource}_197_does_not_cut_confirmed_audio");
                fullCurrent=false;fullVisual.Advance(0);
                Check(fullVisual.PlayingSoundCount==(fullDisplay==11046?0:1),$"complete_{fullSource}_target_retirement_clears_all_damage_audio_only");
                fullVisual.Retire();Check(fullVisual.PlayingSoundCount==0,$"complete_{fullSource}_scope_retirement_clears_channel_and_damage");
                if(fullDisplay==11046)
                {
                    var fullEarly=fullRoot with{Serial=2,Instance=(43UL<<32)|2};fullVisual.BindObservedRoot(310,fullEarly,fullActor);fullVisual.Observe(310,fullEarly,311,193,633);fullVisual.Advance(.2);
                    Check(fullVisual.Observe(310,fullEarly,312,197,isCanceled:true)&&!fullVisual.Active&&fullVisual.ChannelSoundCount==0,$"complete_{fullSource}_cancel_during633_chant_does_not_invent194_or_damage");
                }
                fullActor.QueueFree();fullTarget.QueueFree();fullVisual.QueueFree();
            }
            visual.QueueFree();actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            GD.Print($"FINALPASS BLADE_LUOHAN {_checks}");GetTree().Quit(0);
        }
        catch(Exception error){GD.PushError("FAIL BLADE_LUOHAN "+error);GetTree().Quit(1);}
    }
    private async Task BasicAttackProbe(bool blade=false,bool glove=false,bool staff=false)
    {
        ActorView Make(uint uid,string model){var a=new ActorView();AddChild(a);a.Initialize(uid,"",model,Colors.White,true);a.SetProcess(false);a.ConfigureDirectSourceLocomotion();a.UpdateState(Vector3.Zero,false,false,true);a._Process(.01);return a;}
        var caster=Make(42,TrainingAssets.Model);var target=Make(28732,HumanoidImpactTargets.Model);
        Check(caster.SourceMeshCount==4&&caster.EquippedAppearanceAttachmentCount==0&&target.SourceMeshCount>0,"basic_true_unarmed1011_and_original1183_body_models");
        if(glove){caster.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);caster._Process(.01);Check(caster.EquippedAppearanceIdentity==CombatTestEquipmentAppearance.FlyingFishHand.Identity&&caster.SourceMeshCount==4&&caster.EquippedAppearanceAttachmentCount==0,"GS2_real1005_hand0_identity_is_not_unarmed_or_fake_mesh");}
        if(staff){caster.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Staff);caster._Process(.01);Check(caster.EquippedAppearanceIdentity==CombatTestEquipmentAppearance.Staff.Identity&&caster.EquippedAppearanceAttachmentCount==1&&caster.SourceMeshCount>4,"staff_basic_real1010_original_weapon_mesh_attached");}
        if(blade){caster.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.Blade);caster._Process(.01);Check(caster.EquippedAppearanceAttachmentCount==1&&caster.SourceMeshCount>4,"blade_basic_real1001_original_weapon_mesh_attached");}
        var adapted=staff?StaffBasicPresentationProfile.Load():blade?BladeBasicPresentationProfile.Load():ZhanmoSourceData.FromUnarmed(UnarmedSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),UnarmedSourceData.Root+"unarmed-m1.json",default,1500000)));
        double extent=staff?StaffBasicPresentationProfile.KeyExtent:blade?BladeBasicPresentationProfile.KeyExtent:UnarmedSourceData.KeyExtent;
        string clip=staff?StaffBasicPresentationProfile.ClipName:blade?BladeBasicPresentationProfile.ClipName:UnarmedSourceData.ClipName;
        string channelSound=blade?BladeBasicPresentationProfile.ChannelSoundPath:UnarmedSourceData.ChannelSoundPath;
        int channel=(staff||blade)?500:667,cast=staff?433:blade?500:400;
        Check(adapted.Tracks.Count==123&&adapted.Tracks.Select(t=>t.Path).Distinct().Count()==41&&adapted.PlaybackDurationSeconds==(staff?1:extent)&&adapted.SourceKeyExtent==extent,"basic_full123_curves_preserve_exact_source_key_extent");
        var definition=blade?
            new MobileBladeActionDefinition{DefinitionId=MobileBladeBladeBasicAttackContract.DefinitionId,ConfigurationDigest=new string('b',64),SourceSkillId=3,DisplaySkillId=11017,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=500,CastMilliseconds=500,NormalStopMilliseconds=1000,Requirement=MobileBladeBladeBasicAttackContract.Requirement,Cooldown=MobileBladeBladeBasicAttackContract.Cooldown}:
            new MobileBladeActionDefinition{DefinitionId=MobileBladeBasicAttackContract.DefinitionId,ConfigurationDigest=new string('d',64),SourceSkillId=1,DisplaySkillId=11001,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=667,CastMilliseconds=400,NormalStopMilliseconds=1067,Requirement=MobileBladeBasicAttackContract.Requirement,Cooldown=MobileBladeBasicAttackContract.Cooldown};
        if(staff) definition=definition with{DefinitionId=MobileBladeStaffBasicAttackContract.DefinitionId,SourceSkillId=6,DisplaySkillId=11277,ChannelMilliseconds=500,CastMilliseconds=433,NormalStopMilliseconds=1000,Requirement=MobileBladeStaffBasicAttackContract.Requirement,Cooldown=MobileBladeStaffBasicAttackContract.Cooldown};
        if(glove) definition=definition with{DefinitionId=MobileBladeGloveBasicAttackContract.DefinitionId,SourceSkillId=2,Requirement=MobileBladeGloveBasicAttackContract.Requirement,Cooldown=MobileBladeGloveBasicAttackContract.Cooldown};
        var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
        TumoDemoVisualIdentity Root(long owner,bool observer=false)
        {
            visual.Retire();var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),checked((uint)owner),checked((ulong)(1000+owner)),definition,true);
            if(!(observer?visual.BindObservedRoot(owner,id,caster):visual.BindAccepted188(owner,id,caster)))throw new InvalidDataException("basic_actor_binding");return id;
        }
        var first=Root(1);
        if(glove){var wrong=first with{Definition=definition with{DefinitionId=MobileBladeBasicAttackContract.DefinitionId,SourceSkillId=1,Requirement=MobileBladeBasicAttackContract.Requirement,Cooldown=MobileBladeBasicAttackContract.Cooldown}};Check(!visual.Observe(1,wrong,1,193)&&visual.ActionCount==0,"same11001_GS1_identity_cannot_animate_held_GS2");}
        Check(visual.ActionCount==0&&visual.ChannelSoundCount==0,"basic_188_alone_never_predicts_source_action_or_sound");
        Check(!visual.ObserveConfirmedDamage(1,first,1,2,5,target,()=>true),"basic_visual_hurt_before193_is_rejected");
        Check(visual.Observe(1,first,1,193)&&caster.CurrentClip==clip&&visual.ActionCount==1,"basic_actual193_starts_exact_original_clip");
        var sampler=Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(n=>!n.Finished);
        Check(sampler.BoundTrackCount==123&&visual.ReadyStartCount==0&&visual.ReadyDiagnostic=="no_ready_for_this_definition","basic_all_source_tracks_bind_without_invented_Ready");
        Check(!visual.ObserveConfirmedDamage(1,first with{TargetCreation=new object()},2,2,5,target,()=>true),"basic_early_damage_wrong_creation_has_no_audio");
        Check(visual.ObserveConfirmedDamage(1,first,2,2,5,target,()=>true)&&visual.DamageSoundCount==1&&visual.ChannelSoundCount==0,"basic_confirmed176_before194_195_plays_yjpfqB_once");
        using(var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),UnarmedSourceData.HurtSoundPath,default,20000)))
            Check(expected is not null&&Nodes(visual).OfType<AudioStreamPlayer>().Any(p=>Live(p)&&Math.Abs(p.Stream.GetLength()-expected.GetLength())<1e-8),"basic_actual_positive_sound_uses_exact_original_yjpfqB_bytes");
        Check(!visual.ObserveConfirmedDamage(1,first,3,2,5,target,()=>true)&&!visual.ObserveConfirmedDamage(1,first,3,2,5,target,()=>true,2),"basic_duplicate_or_ordinal2_never_replays_audio");
        if(staff) Check(visual.Observe(1,first,3,194,channel)&&visual.ChannelSoundCount==0,"staff_original_empty194_stays_silent");
        else
        {
        Check(visual.Observe(1,first,3,194,channel)&&visual.ChannelSoundCount==1,"basic_actual194_plays_original_channel");
        using(var expected=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),channelSound,default,20000)))
            Check(expected is not null&&Nodes(visual).OfType<AudioStreamPlayer>().Any(p=>Live(p)&&Math.Abs(p.Stream.GetLength()-expected.GetLength())<1e-8),"basic_actual_channel_sound_uses_exact_original_channel_bytes");
        }
        visual.Advance(channel/1000d);Check(visual.Observe(1,first,4,195,cast)&&visual.ActionCount==1&&visual.DamageSoundCount==1,"basic195_does_not_replay_action_or_infer_collision");
        double beforeTail=(staff||blade)?.9:1;visual.Advance(beforeTail-channel/1000d);Check(!sampler.Finished&&Math.Abs(sampler.Age-beforeTail)<1e-9,"basic_sampler_lease_is_current_before_exact_endpoint");
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        // Read the exact endpoint while the original lease still owns these bones.
        // ReadBoundPose intentionally rejects a completed/released sampler.
        sampler.Sample(extent);
        bool finalPose=adapted.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path);return p is not null&&(t.Kind switch{
            "Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(extent)))<1e-5f,
            "Scale"=>p.Scale.DistanceTo(t.Vector(extent))<1e-5f,
            "Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(extent)))>.99999f,_=>false});});
        Check(finalPose,"basic_exact_all123_last_key_poses_reach_actual_bones");
        visual.Advance(extent-beforeTail);
        if(staff)
        {
            visual.Advance(.98-extent);
            Check(!sampler.Finished&&Math.Abs(sampler.Age-.98)<1e-8&&adapted.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path);return p is not null&&(t.Kind switch{
                "Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(extent)))<1e-5f,
                "Scale"=>p.Scale.DistanceTo(t.Vector(extent))<1e-5f,
                "Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(extent)))>.99999f,_=>false});}),"staff_original_postInfinity2_keeps_last_pose_after_key_extent_until_serialized1s");
            visual.Advance(.02);
        }
        Check(sampler.Completed&&sampler.Finished&&Math.Abs(sampler.Age-(staff?1:extent))<1e-8,"basic_full_playback_envelope_naturally_releases_sampler");
        Check(visual.Active&&visual.DamageSoundCount==1,"basic_source_completion_never_synthesizes197_or176");
        Check(visual.Observe(1,first,5,197)&&!visual.Active,"basic_matching_normal197_retires_only_held_source_root");
        var none=Root(2);visual.Observe(2,none,1,193);visual.Observe(2,none,2,194,channel);visual.Observe(2,none,3,195,cast);int before=visual.DamageSoundCount;
        Check(visual.Observe(2,none,4,197)&&visual.DamageSoundCount==before,"basic_no_collision_normal197_has_no_damage_sound");
        var zero=Root(3);visual.Observe(3,zero,1,193);Check(!visual.ObserveConfirmedDamage(3,zero,2,2,0,target,()=>true)&&!visual.ObserveConfirmedDamage(3,zero,3,2,5,target,()=>true)&&visual.DamageSoundCount==before,"basic_zero_consumes_once_without_sound");
        Check(visual.Observe(3,zero,4,197,isCanceled:true)&&!visual.Active,"basic_cancel_after193_without195_retires_sampler");
        var fatal=Root(4,true);visual.Observe(4,fatal,1,193);target.UpdateState(Vector3.Zero,false,true,true);var death=target.CurrentClip;
        Check(visual.ObserveConfirmedDamage(4,fatal,2,2,5,target,()=>true)&&target.Dead&&target.CurrentClip==death,"public_basic_fatal_same_creation_sound_preserves_Death");
        bool current=false;visual.Retire();var retired=Root(5,true);visual.Observe(5,retired,1,193);
        Check(!visual.ObserveConfirmedDamage(5,retired,2,2,5,target,()=>current),"basic_retired83_newcreation_closure_has_no_feedback");
        visual.Retire();Check(!visual.Active&&visual.PlayingSoundCount==0,"basic_scope_retirement_clears_action_channel_and_damage_tails");
        visual.QueueFree();caster.QueueFree();target.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
        GD.Print($"FINALPASS BLADE_LUOHAN {_checks} {(staff?"staff-basic-only":glove?"glove-basic-only":blade?"blade-basic-only":"basic-only")}");GetTree().Quit(0);
    }
    private async Task EnemyLifeProbe()
    {
        ActorView Make(uint id,string model){var a=new ActorView();AddChild(a);a.Initialize(id,"",model,Colors.White,true);a.SetProcess(false);a.ConfigureDirectSourceLocomotion();a.UpdateState(Vector3.Zero,false,false,true);a._Process(.01);return a;}
        void Finish(ActorView a,string clip){a._Process(a.TrainingClipLength(clip)+.01);a._Process(0);}
        var npc=Make(28732,HumanoidImpactTargets.Model);var hero=Make(42,TrainingAssets.Model);var remote=Make(43,TrainingAssets.Model);
        Check(npc.SourceMeshCount>0&&hero.SourceMeshCount==4&&remote.SourceMeshCount==4,"enemy_life_uses_original1183_and_two_current1011_actors");
        Check(npc.TrainingClipLength("attack")>0&&hero.TrainingClipLength("hurt")>0&&hero.TrainingClipLength("death")>0,"enemy_life_attack_hurt_death_tracks_have_real_imported_lengths");
        Check(AdventureView.PresentBladeEnemyReceipt(npc,hero,8,92,()=>true)&&npc.CurrentClip=="attack"&&hero.CurrentClip=="hurt"&&remote.CurrentClip=="idle","confirmed_owner176_plays_only_npc_attack_and_living_owner_hurt");
        Finish(npc,"attack");Finish(hero,"hurt");
        Check(npc.CurrentClip=="idle"&&hero.CurrentClip=="idle","source_completion_tracks_return_to_actual_idle");
        Check(AdventureView.PresentBladeEnemyReceipt(npc,remote,8,92,()=>true)&&remote.CurrentClip=="hurt"&&hero.CurrentClip=="idle","public176_targets_other_player_without_hurting_local_actor");
        Finish(remote,"hurt");Finish(npc,"attack");
        Check(AdventureView.PresentBladeEnemyReceipt(npc,hero,0,92,()=>true)&&hero.CurrentClip=="idle","zero_or_dodge_has_no_player_hurt");
        Finish(npc,"attack");
        Check(!AdventureView.PresentBladeEnemyReceipt(npc,hero,8,92,()=>false)&&npc.CurrentClip=="idle"&&hero.CurrentClip=="idle","retired_creation_closure_does_not_replay_attack_or_hurt");
        var def=new MobileBladeActionDefinition{DefinitionId=MobileBladeRootCombatContract.LuohanDefinitionId,ConfigurationDigest=new string('c',64),SourceSkillId=35,DisplaySkillId=11069,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000};
        def=def with{Cooldown=MobileBladeCooldownContract.ForDefinitionId(def.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(def.DefinitionId)};
        var source=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(source);var identity=new TumoDemoVisualIdentity(new object(),new object(),new object(),1,1001,def,true);
        Check(source.BindObservedRoot(1,identity,hero)&&source.Observe(1,identity,1,193)&&hero.CurrentClip==LuohanSourceData.ClipName,"current_skill193_still_owns_original_action");
        AdventureView.PresentBladeEnemyReceipt(npc,hero,8,84,()=>true);
        Check(hero.CurrentClip==LuohanSourceData.ClipName&&source.Active,"nonlethal_enemy_feedback_preserves_inflight_source_skill_pose");
        Check(source.Observe(1,identity,2,197,isCanceled:true)&&!source.Active,"matching_death_cancel197_retires_owner_source_action");
        hero.ApplyMobileHeroLifePose(true);var death=hero.CurrentClip;
        Check(hero.Dead&&death=="death","actual171_life_facade_uses_original_death_track");
        Check(AdventureView.PresentBladeEnemyReceipt(npc,hero,84,0,()=>true)&&hero.Dead&&hero.CurrentClip==death,"confirmed_fatal_same_creation_does_not_cover_death");
        hero.ApplyMobileHeroLifePose(false);
        Check(!hero.Dead&&hero.CurrentClip=="idle","completed159_85_172_facade_returns_original_idle");
        remote.UpdateState(Vector3.Zero,false,true,true);string remoteDeath=remote.CurrentClip;
        Check(AdventureView.PresentBladeEnemyReceipt(npc,remote,84,0,()=>true)&&remote.Dead&&remote.CurrentClip==remoteDeath,"remote171_fatal_feedback_preserves_original_death");
        RemoveChild(remote);Check(!AdventureView.PresentBladeEnemyReceipt(npc,remote,8,92,()=>true),"removed_old_remote_actor_cannot_receive_tail");remote.QueueFree();
        var replacement=Make(43,TrainingAssets.Model);
        Check(replacement.CurrentClip=="idle"&&!AdventureView.PresentBladeEnemyReceipt(npc,replacement,8,92,()=>false),"same_uid_new_actor_never_inherits_old_receipt");
        source.Retire();source.QueueFree();npc.QueueFree();hero.QueueFree();replacement.QueueFree();
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
        GD.Print($"FINALPASS BLADE_LUOHAN {_checks} enemy-life-only");GetTree().Quit(0);
    }

    private async Task EnemyChaseProbe(bool facing=false)
    {
        var hero=ObjGuid.Create(42,11);var guid=ObjGuid.Create(28732,10);var map=InstGuid.Create(1,8,1);
        var definition=MobileOrdinaryDefinitions.ForMap(8,true,true,true).Single(d=>d.SpawnId==28732);
        var start=new Vector3f(definition.X,0,definition.Z);var end=new Vector3f(start.X-8,0,start.Z);
        var scope=new New_OrdinaryRenderScope(hero,map,2,OrdinaryAdmissionPolicy.CanonicalCreatureV1,crossMapEntries:true,allowCombatNpc:true,allowBladeEnemyChase:true);
        bool current=true;var adapter=new OrdinaryObjectActorAdapter();AddChild(adapter);adapter.SetProcess(false);
        adapter.Initialize(scope,()=>current,p=>new Vector3(p.X,p.Y,p.Z),ProjectSettings.GlobalizePath("res://"));
        Jianxia2.MobileWorldProtocol.Packet Create()
        {
            var body=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=start,Direction=new(-1,0,0),ModelId=4058,LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=1183},Creature=new(){SpawnId=28732,NameOverride=definition.Name}};
            body.Values32[4]=1;body.Values32[9]=BitConverter.SingleToInt32Bits(4);body.Values32[10]=BitConverter.SingleToInt32Bits(360);body.Values64[3]=body.Values64[4]=1440;
            return MobileWorldCodec.EncodeCreateObject(new(guid,body),hero);
        }
        OrdinaryPathPacket Path(Vector3f from,Vector3f to)
        {
            var w=new PacketWriter();w.Guid(guid);w.Vec3(from);w.Vec3(new(-1,0,0));w.Vec3(new(0,float.MaxValue,0));w.Vec3(to);w.F32(0);w.U32(0);w.U32(1);w.Vec3(to);
            return OrdinaryPathPacket.Decode(new(215,w.ToArray()));
        }
        async Task Loaded()
        {
            long until=System.Environment.TickCount64+120000;
            while(adapter.Actor(guid) is null&&adapter.Failure is null)
            {if(System.Environment.TickCount64>until)throw new TimeoutException("chase_actor_load");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
            if(adapter.Failure is not null)throw new InvalidDataException("chase_actor_"+adapter.Failure);
            adapter.Actor(guid)!.SetProcess(false);
        }
        adapter.Receive(Create());await Loaded();var actor=adapter.Actor(guid)!;actor._Process(0);var entry=scope.Registry.FindController(guid)!;var creation=entry.CreationIdentity;
        Check(actor.SourceMeshCount>0&&actor.CurrentClip=="idle"&&actor.DesiredPosition==new Vector3(start.X,0,start.Z),"chase_adapter_loads_original1183_at_received_idle_position");
        Check(actor.OverheadHealth?.State is{Hp:1440,MaxHp:1440},"chase_actor_preserves_actual_current_hp_bar");
        if(facing)
        {
            ActorView Victim(uint id){var v=new ActorView();AddChild(v);v.Initialize(id,"",TrainingAssets.Model,Colors.White,true);v.SetProcess(false);v.UpdateState(Vector3.Zero,false,false,true);v._Process(.01);return v;}
            var victim=Victim(42);var observerVictim=Victim(43);
            scope.Registry.ReceiveObjectFace(MobileWorldCodec.EncodeObjectFace(new(guid,new(1,0,0))));adapter.Reconcile();
            Check(actor.SourceHeadingDegrees==90&&actor.CurrentClip=="idle"&&victim.CurrentClip=="idle","counter63_projects_original_actor_heading_without_attack_or_hurt");
            adapter._Process(.1);actor._Process(0);
            Check(actor.SourceHeadingDegrees==90&&actor.Position==new Vector3(start.X,0,start.Z),"counter_heading_survives_next_adapter_frame_without_movement");
            Check(AdventureView.PresentBladeEnemyReceipt(actor,victim,8,92,()=>true)&&actor.CurrentClip=="attack"&&victim.CurrentClip=="hurt"&&observerVictim.CurrentClip=="idle"&&actor.SourceHeadingDegrees==90,"actual176_uses_faced_original_attack_and_only_current_owner_hurt");
            adapter.Reconcile();Check(actor.SourceHeadingDegrees==90&&actor.CurrentClip=="attack","adapter_does_not_undo_counter_heading_during_original_attack");
            actor._Process(actor.TrainingClipLength("attack")+.01);actor._Process(0);victim._Process(victim.TrainingClipLength("hurt")+.01);victim._Process(0);
            scope.Registry.ReceiveObjectFace(MobileWorldCodec.EncodeObjectFace(new(guid,new(0,0,-1))));adapter.Reconcile();
            Check(AdventureView.PresentBladeEnemyReceipt(actor,observerVictim,8,92,()=>true)&&actor.SourceHeadingDegrees==180&&observerVictim.CurrentClip=="hurt"&&victim.CurrentClip=="idle","public176_faces_same_npc_and_hurts_remote_without_local_feedback");
            actor._Process(actor.TrainingClipLength("attack")+.01);actor._Process(0);observerVictim._Process(observerVictim.TrainingClipLength("hurt")+.01);observerVictim._Process(0);
            Check(AdventureView.PresentBladeEnemyReceipt(actor,victim,0,92,()=>true)&&victim.CurrentClip=="idle","faced_miss_or_zero_still_has_no_player_hurt");
            actor._Process(actor.TrainingClipLength("attack")+.01);actor._Process(0);
            victim.ApplyMobileHeroLifePose(true);var death=victim.CurrentClip;
            Check(AdventureView.PresentBladeEnemyReceipt(actor,victim,92,0,()=>true)&&victim.Dead&&victim.CurrentClip==death,"faced_fatal_feedback_does_not_replace_same_creation_Death");
            actor._Process(actor.TrainingClipLength("attack")+.01);actor._Process(0);
            victim.QueueFree();observerVictim.QueueFree();
        }
        scope.ApplyPath(Path(start,end),true);adapter._Process(.5);actor._Process(0);
        Check(adapter.Failure is null&&scope.Project(entry).Moving&&Math.Abs(actor.Position.X-(start.X-2))<.0001f&&actor.Position==actor.DesiredPosition&&actor.CurrentClip=="run","received215_advances_real_actor_transform_and_original_run");
        Check(ReferenceEquals(creation,entry.CreationIdentity)&&ReferenceEquals(actor,adapter.Actor(guid))&&actor.OverheadHealth?.State is{Hp:1440,MaxHp:1440},"path_keeps_actor_creation_and_health_without_damage");
        var moved=scope.Project(entry).Position;var replanned=new Vector3f(start.X-10,0,start.Z);scope.ApplyPath(Path(moved,replanned),true);adapter._Process(.25);actor._Process(0);
        Check(Math.Abs(actor.Position.X-(start.X-3))<.0001f&&actor.CurrentClip=="run","new_received215_replans_same_actor_without_spawn_or_teleport");
        var stop=new Vector3f(start.X-3.5f,0,start.Z);scope.ApplyStopCorrection(guid,stop,new(-1,0,0));adapter._Process(.31);actor._Process(0);
        Check(!scope.Project(entry).Moving&&actor.Position==new Vector3(stop.X,0,stop.Z)&&actor.CurrentClip=="idle","actual217_finishes_original_stop_correction_then_idle");
        scope.ApplyPath(Path(stop,replanned),true);scope.ApplyDead(guid,true);adapter._Process(.5);actor._Process(0);
        Check(actor.Dead&&actor.CurrentClip=="death"&&actor.Position==new Vector3(stop.X,0,stop.Z),"same_creation171_stops_movement_and_uses_source_death");
        adapter.Receive(MobileWorldCodec.EncodeRemoveObject(guid));
        Check(!scope.Current(entry)&&adapter.Actor(guid) is null&&!actor.IsInsideTree(),"83_removes_old_moving_actor_and_creation");
        adapter.Receive(Create());await Loaded();var replacement=adapter.Actor(guid)!;replacement._Process(0);var next=scope.Registry.FindController(guid)!;
        Check(!ReferenceEquals(creation,next.CreationIdentity)&&!ReferenceEquals(actor,replacement)&&!replacement.Dead&&replacement.CurrentClip=="idle"&&replacement.Position==new Vector3(start.X,0,start.Z),"fresh82_same_uid_never_inherits_old_route_or_death");
        scope.ApplyPath(Path(start,end),true);adapter._Process(.1);replacement._Process(0);current=false;adapter.Reconcile();
        Check(!scope.Registry.Active&&adapter.ActorCount==0&&!replacement.IsInsideTree(),"scope_exit_retires_active_route_and_actual_actor");
        adapter.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
        GD.Print($"FINALPASS BLADE_LUOHAN {_checks} {(facing?"enemy-facing-only":"enemy-chase-only")}");GetTree().Quit(0);
    }

}
