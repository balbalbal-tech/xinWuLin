using Godot;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Wubu;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;
using Jianxia2.Shared;

namespace Jianxia2.Client.QA;

// Focused actual Godot nodes plus strict immutable Saved receipt fixtures.
// This does not claim TCP/UI coverage, pixel parity, original sector/GS subchain or Lua combat numbers.
public partial class WubuNodesProbe : Node3D
{
    private readonly List<string> _checks = [];
    private void Check([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)] bool yes,string label)
    { if(!yes)throw new InvalidDataException("wubu_probe:"+label);_checks.Add(label);GD.Print("PASS WUBU "+label); }
    private static IEnumerable<Node> Nodes(Node root)
    {yield return root;foreach(Node child in root.GetChildren())foreach(var node in Nodes(child))yield return node;}
    private ActorView Actor(Node3D root,uint id,string model)
    {var actor=new ActorView();root.AddChild(actor);actor.Initialize(id,"",model,Colors.White,true);actor.UpdateState(Vector3.Zero,false,false,true);return actor;}
    private static byte[] Read(string path,int cap=2_000_000)=>AssetFile.Read(ProjectSettings.GlobalizePath("res://"),path,default,cap);
    private void Hash(byte[] bytes,int length,string sha,string label)
    {Check(bytes.Length==length&&Convert.ToHexString(SHA256.HashData(bytes)).Equals(sha,StringComparison.OrdinalIgnoreCase),"qa_original_"+label+"_sha256_and_length");}
    private void Rejects(Action action,string label)
    {bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or JsonException or ArgumentException or KeyNotFoundException){rejected=true;}Check(rejected,label);}
    private void Profiles()
    {
        byte[] bytes=Read(WubuPresentationProfile.ProfilePath);var data=WubuPresentationProfile.Parse(bytes);
        Hash(bytes,219280,"879c9804f9c862f8b413ff90438ba86e7c51b91ffa0cd65efaca40ef8d9d4b8e","wubu_m1_profile");
        Check(data.IsWubu&&data.Tracks.Count==123&&data.Tracks.Select(t=>t.Path).Distinct().Count()==41&&data.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==922,"123_original_tracks_41paths_922keys");
        Check(data.CastOffsetMilliseconds==500&&data.SourceKeyExtent==1&&data.PlaybackDurationSeconds==1&&data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1,"cast500_original_full1s_key_extent_stop_playback");
        Check(WubuPresentationProfile.GsRootId==2360&&WubuPresentationProfile.SourceClientSkillId==11027&&WubuPresentationProfile.WeaponMask==8&&WubuPresentationProfile.WeaponType==3,"gs2360_source11027_original_weaponmask8_type3");
        Check(WubuPresentationProfile.ChannelOffsetMilliseconds==0&&WubuPresentationProfile.OriginalCastOffsetMilliseconds==500&&WubuPresentationProfile.FeedbackOffsetMilliseconds==500&&WubuPresentationProfile.NominalEndMilliseconds==1000&&WubuPresentationProfile.AutoCastGoTimeMilliseconds==100,"channel0_cast_feedback500_nominal1000_original_go100_independent");
        var padded=Encoding.UTF8.GetBytes(" \n"+Encoding.UTF8.GetString(bytes)+"\n ");var reformatted=JsonSerializer.SerializeToUtf8Bytes(JsonNode.Parse(bytes),new JsonSerializerOptions{WriteIndented=true});
        Check(WubuPresentationProfile.Parse(padded).IsWubu&&WubuPresentationProfile.Parse(reformatted).Tracks.Count==123,"semantic_whitespace_reserialized_profile_accepted_no_runtime_hash_length_lock");
        foreach(string key in new[]{"GsRootId","SourceClientSkillId","AppearanceId","ClipKeyExtent","OriginalCastOffsetMilliseconds","FeedbackOffsetMilliseconds","CastOffsetMs","ChannelOffsetMs","NominalEndMs","AutoCastGoTimeMsSeparate"})
        {var bad=JsonNode.Parse(bytes)!;bad[key]=-1;Rejects(()=>WubuPresentationProfile.Parse(JsonSerializer.SerializeToUtf8Bytes(bad)),"profile_reject_mutated_"+key);}
        Rejects(()=>WubuPresentationProfile.Parse(Encoding.UTF8.GetBytes("{ invalid json")),"malformed_profile_rejected");
        Rejects(()=>ZhanmoSourceData.Parse(bytes),"legacy_parser_rejects_wubu_profile");
        Check(!ZhanmoUnityVisuals.Supports(ZhanmoSourceData.FemaleModelPath,2360),"female_source_not_enabled");
        byte[] audio=WubuPresentationProfile.LoadChannelSound();Hash(audio,11681,"513f15b272be90b79e459858cd8db7f948ae6a5b4c0f39801fc270db2faceb00","zmdf_channel");
        var stream=AudioStreamOggVorbis.LoadFromBuffer(audio);Check(stream is not null&&Math.Abs(stream.GetLength()-11200d/22050)<=1d/22050,"native_zmdf507936microseconds_not_hit_audio");
        SourceAssets();
    }
    private async Task ActionOwner()
    {
        var root=new Node3D();AddChild(root);var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath);var target=Actor(root,105004,"res://assets/characters/monster_10019.gltf");
        var wrapper=new ZhanmoUnityVisuals();root.AddChild(wrapper);int pulses=0;
        bool Begin(long owner)=>wrapper.Begin(owner,caster,target,_=>pulses++,_=>{},2360);
        try
        {
            Check(Begin(1)&&wrapper.WubuChannelAttempted&&wrapper.SoundCount==1&&wrapper.SoundPlaying,"native_begin_original_channel0_immediate");
            var sampler=Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(x=>!x.Finished);
            Check(sampler.BoundTrackCount==123&&caster.CurrentClip==WubuPresentationProfile.ClipName,"123_exact_native_action_bindings");
            wrapper.Advance(1,.1);Check(pulses==0&&!wrapper.CastDue,"original_go100_not_feedback_or_action_end");
            wrapper.Advance(1,.399);Check(pulses==0&&!wrapper.CastDue&&!sampler.Completed,"no_feedback_before500");
            var data=WubuPresentationProfile.Load();bool exact=data.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path)!;return t.Kind switch{"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(sampler.Age)))<1e-5f,"Scale"=>p.Scale.DistanceTo(t.Vector(sampler.Age))<1e-5f,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(sampler.Age)))>.99999f,_=>false};});
            Check(exact,"all123_poses_original_Hermite499ms");
            wrapper.Advance(1,.001);Check(pulses==1&&wrapper.CastDue&&wrapper.SoundCount==1,"one_feedback500_channel_not_repeated");
            wrapper.Advance(1,.499);Check(!sampler.Completed&&caster.CurrentClip==WubuPresentationProfile.ClipName,"action_still_original_at999");
            wrapper.Advance(1,.001);Check(sampler.Completed&&caster.CurrentClip=="idle"&&pulses==1,"original_action_completes1000");
            await AwaitNaturalFinish(wrapper,1);Check(wrapper.WubuNaturalFinishCount==1&&wrapper.WubuTailTimeoutCount==0,"channel_natural_finished_no_timeout");
            Check(!Begin(1),"replayed_owner_denied");
            Check(Begin(2),"cancel_before500_setup");wrapper.Advance(2,.499);int sounds=wrapper.SoundCount;wrapper.Retire(2);wrapper.Advance(2,3);
            Check(!wrapper.Active&&!wrapper.SoundPlaying&&pulses==1&&wrapper.SoundCount==sounds,"cancel_before500_suppresses_feedback_stops_channel");
            Check(Begin(3),"replacement_old_setup");var oldSound=Nodes(wrapper).OfType<AudioStreamPlayer>().Single(s=>s.Playing);Check(Begin(4),"replacement_new_setup");
            sounds=wrapper.SoundCount;int natural=wrapper.WubuNaturalFinishCount;wrapper.Advance(3,2);wrapper.Retire(3);oldSound.EmitSignal(AudioStreamPlayer.SignalName.Finished);
            Check(wrapper.Active&&wrapper.CastOwner==4&&wrapper.SoundPlaying&&wrapper.SoundCount==sounds&&wrapper.WubuNaturalFinishCount==natural&&pulses==1,"stale_owner_and_audio_finished_cannot_affect_replacement");wrapper.Retire(4);
            Check(Begin(5),"detach_pending_setup");root.RemoveChild(target);root.AddChild(target);wrapper.Advance(5,1);
            Check(!wrapper.Active&&!wrapper.SoundPlaying&&pulses==1,"detach_reattach_does_not_resurrect_pending_owner");
            Check(Begin(6),"target_death_pending_setup");target.UpdateState(Vector3.Zero,false,true,true);wrapper.Advance(6,.5);
            Check(!wrapper.Active&&pulses==1,"target_death_before_feedback_cancels_owner");target.UpdateState(Vector3.Zero,false,false,true);
            Check(Begin(7),"caster_death_pending_setup");caster.UpdateState(Vector3.Zero,false,true,true);wrapper.Advance(7,.5);
            Check(!wrapper.Active&&!wrapper.SoundPlaying&&pulses==1,"caster_death_cancels_pending_and_channel");caster.UpdateState(Vector3.Zero,false,false,true);
            Check(Begin(8),"coarse_owner_setup");wrapper.Advance(8,2);wrapper.Advance(8,2);
            Check(pulses==2&&caster.CurrentClip=="idle","coarse_step_crosses500_1000_once");wrapper.Retire(8);
            Check(!Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Any()&&!Nodes(wrapper).OfType<MeshInstance3D>().Any(),"no_invented_ready_go_caster_FX");
        }
        finally{wrapper.Retire(wrapper.CastOwner);root.QueueFree();}
    }
    private async Task AwaitNaturalFinish(ZhanmoUnityVisuals wrapper,long owner)
    {
        ulong until=Time.GetTicksMsec()+3000;
        while(wrapper.Active&&Time.GetTicksMsec()<until){await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);wrapper.Advance(owner,0);}
        Check(!wrapper.Active,"bounded_natural_channel_finish_"+owner);
    }
    private CombatTestVisualBatch SavedBatch(string outcome,int targetIndex=3,long eventBase=0,int generation=1)
    {
        var binding=WenshuReceiptFixture.binding;bool miss=outcome=="miss",lethal=outcome=="lethal";
        var before=WenshuReceiptFixture.baseline with{EquippedWeaponType=3,LearnedSkillCount=1,SkillCatalogSha256=new string('d',64),LearnedSkillsSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("2360:1"))).ToLowerInvariant()};
        // This legacy five-row fixture uses a whole-map reset generation; mixed lives are only valid in field deployments.
        before=before with{Combat=before.Combat! with{LastEventId=eventBase,Monsters=before.Combat!.Monsters.Select(m=>m with{Generation=generation}).ToArray()}};
        CombatTestLearnedExecutionSkill[] skills=[new(2360,1,1,true,false,"test-proxy-single-impact",8,11027)];
        var context=CombatTestLearnedExecutionContext.Capture(before,binding.MovementSession,skills,2360);
        Check(context is not null&&CombatTestLearnedExecutionContext.Capture(before with{EquippedWeaponType=-1},binding.MovementSession,skills,2360)is null,"weapon3_required_"+outcome+"_"+targetIndex+"_"+eventBase);
        var m=before.Combat!.Monsters[targetIndex];int after=lethal?0:miss?m.Hp:m.Hp-25;
        var q=WenshuReceiptFixture.Command(2360) with{TargetId=m.EntityId,TargetGeneration=generation,ExpectedTargetRevision=m.Revision,ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision,ExpectedTestRevision=before.Revision};
        var events=new List<CombatTestCombatEvent>();
        void Add(string kind,int damage,int hb,int ha)=>events.Add(new(eventBase+events.Count+1,q.OperationId,kind,2360,1,m.EntityId,generation,damage,hb,ha,before.Hp,before.Hp,before.Mana,before.Mana-1,1000));
        Add("Cast",0,m.Hp,m.Hp);Add(miss?"Miss":"Damage",m.Hp-after,m.Hp,after);if(!miss)Add("Hurt",0,after,after);if(lethal)Add("Death",0,0,0);Add("Completed",0,after,after);
        var state=before with{Revision=before.Revision+1,ActorRevision=before.ActorRevision+1,PlayerRevision=before.PlayerRevision+1,Mana=before.Mana-1,Combat=before.Combat with{Monsters=before.Combat.Monsters.Select(n=>n.EntityId==m.EntityId?n with{Revision=n.Revision+1,Hp=after,Lifecycle=lethal?"dead":"alive"}:n).ToArray(),Events=events,LastEventId=events[^1].EventId}};
        var reply=new CombatTestReply{RequestId=q.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=state};
        CombatTestVisualReceipts Fresh(){var r=new CombatTestVisualReceipts();if(!r.Bind(binding)||!r.ObserveSnapshot(binding,before))throw new InvalidDataException("receipt_baseline:"+r.Diagnostic);return r;}
        Check(!Fresh().TryConsume(binding,reply with{Saved=false},q,context,out _)&&!Fresh().TryConsume(binding,reply with{WasReplay=true},q,context,out _),"unsaved_replay_rejected_"+outcome+"_"+targetIndex+"_"+eventBase);
        Check(!Fresh().TryConsume(binding,reply,q with{ExpectedTargetRevision=m.Revision+1},context,out _)&&!Fresh().TryConsume(binding,reply,q with{TargetGeneration=generation+1},context,out _),"stale_revision_generation_rejected_"+outcome+"_"+targetIndex+"_"+eventBase);
        if(!miss){var malformed=events.Select(e=>e.Kind=="Damage"?e with{Damage=0}:e).ToArray();Check(!Fresh().TryConsume(binding,reply with{State=state with{Combat=state.Combat! with{Events=malformed}}},q,context,out _),"zero_damage_cannot_forge_hit_receipt_"+outcome+"_"+targetIndex+"_"+eventBase);}
        Check(Fresh().TryConsume(binding,reply,q,context,out var batch)&&batch.SourceClientSkillId==11027,"strict_saved_source11027_"+outcome+"_"+targetIndex+"_"+eventBase);
        return batch!;
    }
    private void Receipts()
    {
        foreach(int index in new[]{3,0})foreach(string outcome in new[]{"hit","miss","lethal"})
        {
            var batch=SavedBatch(outcome,index);bool miss=outcome=="miss",lethal=outcome=="lethal";string suffix=outcome+"_"+index;
            var root=new Node3D();AddChild(root);var caster=Actor(root,batch.Binding.CharacterId,ZhanmoSourceData.MaleModelPath);var target=Actor(root,(uint)batch.TargetId,batch.TargetModelPath);
            var adapter=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(adapter);var results=new List<CombatTestVisualResult>();adapter.DeferredPresentationCompleted+=results.Add;
            try
            {
                // Deliberately separate target: wrong-source feedback can itself be lethal.
                var wrong=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(wrong);var negativeTarget=Actor(root,(uint)batch.TargetId,batch.TargetModelPath);
                Check(wrong.Activate(batch.Binding,batch.CombatEpoch)&&!wrong.Play(batch with{SourceClientSkillId=11072},caster,1,negativeTarget,1).CastPlayed&&wrong.SourceChannelSoundCount==0&&wrong.WubuHitForInspection is null,"wrong_source_no_action_channel_hit_"+suffix);wrong.Invalidate();wrong.QueueFree();negativeTarget.QueueFree();
                Check(adapter.Activate(batch.Binding,batch.CombatEpoch),"adapter_activate_"+suffix);
                var initial=adapter.Play(batch,caster,1,target,1);
                Check(initial is{CastPlayed:true,FeedbackDeferred:true,ImpactPlayed:false}&&adapter.SourceChannelSoundCount==1&&adapter.WubuHitForInspection is null&&!target.Dead,"Saved_channel0_no_early_Hit_or_death_"+suffix);
                Check(!adapter.Play(batch,caster,1,target,1).CastPlayed&&adapter.SourceChannelSoundCount==1,"duplicate_receipt_no_second_action_audio_"+suffix);
                adapter.Advance(.1);Check(results.Count==0&&adapter.WubuHitForInspection is null,"go100_does_not_create_Hit_"+suffix);
                adapter.Advance(.399);Check(results.Count==0&&adapter.WubuHitForInspection is null&&!target.Dead,"no_feedback_Hit_or_death_at499_"+suffix);adapter.Advance(.001);
                Check(results.Count==1&&results[0].ImpactPlayed==!miss&&results[0].TargetDeathPlayed==lethal&&results[0].TargetReactionPlayed==(!miss&&!lethal)&&results[0].DamageTextShown==!miss&&results[0].MissTextShown==miss,"one_exact_feedback_and_Hit500_"+suffix);
                Check(target.Dead==lethal&&adapter.ImpactCount==(miss?0:1)&&adapter.DaxumiHitSoundCount==0&&adapter.SourceChannelSoundCount==1,"separate_channel_and_no_catalog_Hit_sound_"+suffix);
                var effect=adapter.WubuHitForInspection;
                Check(miss?effect is null:effect is not null&&!effect.Finished&&effect.Age==0&&effect.VisibleCount==10,"only_positive_Damage_constructs_burst10_at500_"+suffix);
                adapter.Advance(.1);Check(results.Count==1&&(miss?adapter.WubuHitVisibleCount==0:adapter.WubuHitVisibleCount==14),"four_layers_first_rate_boundary_at600_"+suffix);
                var wrapper=Nodes(adapter).OfType<ZhanmoUnityVisuals>().Single();adapter.Advance(.4);
                Check(caster.CurrentClip=="idle"&&results.Count==1&&(miss||effect is not null&&!effect.Finished),"caster1s_independent_from_Hit1point5s_"+suffix);
                adapter.RetireTarget(batch.TargetId,2);Check(miss||effect is not null&&!effect.Finished,"wrong_target_generation_does_not_retire_current_Hit_"+suffix);
                if(!miss){adapter.Advance(.999);Check(effect is not null&&!effect.Finished&&Math.Abs(effect.Age-1.499)<1e-8,"Hit_root_lifetime_survives_own_lethal_to1999_"+suffix);adapter.Advance(.001);Check(effect!.Finished&&effect.VisibleCount==0,"Hit_retires_exactly2000_"+suffix);}
                adapter.RetireTarget(batch.TargetId,1);adapter.Advance(3);
                Check(results.Count==1&&adapter.WubuHitVisibleCount==0&&adapter.ActiveVisualCount==0,"target_retire_cleanup_no_replay_"+suffix);
            }
            finally{adapter.Invalidate();root.QueueFree();}
        }
    }
    // Detailed renderer/source assertions and interrupted receipt ownership follow below.
    private void SourceAssets()
    {
        byte[] bytes=Read(WubuHitSourceData.Root+WubuHitSourceData.ProfileName);var data=WubuHitSourceData.Parse(bytes);using var doc=JsonDocument.Parse(bytes);
        Check(data.Layers.Count==4&&data.Mesh.Vertices.Length==170&&data.Mesh.Indices.Length==864&&data.Mesh.Indices.Max()==169,"real_GeoSphere170vertices_864indices_four_enabled_layers");
        Check(data.Layers.Select(l=>l.RenderMode).SequenceEqual(new[]{4,0,0,1})&&data.Layers.Select(l=>l.Clock.Capacity).SequenceEqual(new[]{10,1,1,20}),"original_mesh_billboard_billboard_stretched_modes_and_caps");
        var raw=doc.RootElement.GetProperty("Mesh");var vertices=raw.GetProperty("Vertices");var indices=raw.GetProperty("Indices");
        Check(data.Mesh.Vertices.Select((v,i)=>v==new System.Numerics.Vector3(vertices[i][0].GetSingle(),vertices[i][1].GetSingle(),-vertices[i][2].GetSingle())).All(x=>x)&&data.Mesh.Normals.Select((v,i)=>v==new System.Numerics.Vector3(vertices[i][3].GetSingle(),vertices[i][4].GetSingle(),-vertices[i][5].GetSingle())).All(x=>x),"all170_source_vertices_normals_Z_reflected_not_generated_sphere");
        Check(data.Mesh.Indices.Select((v,i)=>v==indices[i%3==1?i+1:i%3==2?i-1:i].GetInt32()).All(x=>x)&&data.Mesh.Uvs.Select((v,i)=>v==new System.Numerics.Vector2(vertices[i][10].GetSingle(),vertices[i][11].GetSingle())).All(x=>x),"all_original_indices_winding_and_UVs_preserved");
        Check(data.Layers.Take(3).All(l=>l.Clock.ShapeType==19&&l.Clock.Radius==0&&l.Clock.Speed==0&&l.Original.GetProperty("ParticleSystem").GetProperty("ShapeModule").GetProperty("m_Sprite").GetProperty("fileID").GetInt32()==0),"NEW_first_three_null_Sprite_origin_not_radius1_spheres");
        Check(data.Layers[3].Clock is{ShapeType:0,Radius:.22,Speed:2,BurstCount:10}&&data.Layers[3].LengthScale==-14,"original_sparks_Sphere_radius022_speed2_signed_stretch14");
        Check(data.Layers.Select(l=>l.Clock.Lifetime).SequenceEqual(new[]{.4,.2,.5,.2})&&data.Layers.All(l=>l.Clock.Duration==.2&&l.Clock.Rate==10),"original_particle_lifetimes_rates_nonloop_duration02");
        Check(data.Layers[0].StartSize==new System.Numerics.Vector3(.0045f,.0045f,.004f)&&data.Layers[1].StartSize==new System.Numerics.Vector3(65.8f,46.6f,1)&&data.Layers[2].StartSize==new System.Numerics.Vector3(71.4f,38.84f,1),"original_anisotropic_start_sizes_not_generic_flash");
        Check(Math.Abs(data.Layers[0].Size!.Sample(0)-.39426523)<1e-10&&Math.Abs(data.Layers[1].Size!.Sample(0)-.006*.5676358)<1e-10&&Math.Abs(data.Layers[2].Size!.Sample(0)-.009*.43476868)<1e-10,"original_size_curve_values_and_multipliers");
        Check(data.Layers[0].TilesX==4&&data.Layers[0].TilesY==3&&data.Layers[0].Row==0&&data.Layers[0].Frame is not null,"original_mesh_sheet4x3_fixedrow0");
        Check(data.Materials.All(m=>m.Tint==System.Numerics.Vector4.One&&m.UvOffset==System.Numerics.Vector2.Zero)&&data.Materials.Take(3).All(m=>m.UvScale==System.Numerics.Vector2.One)&&data.Materials[3].UvScale==new System.Numerics.Vector2(-1,-1),"shader_material_tints_white_and_spark_negative_uv_scale");
        var padded=Encoding.UTF8.GetBytes(" \n"+Encoding.UTF8.GetString(bytes)+"\n ");var serialized=JsonSerializer.SerializeToUtf8Bytes(JsonNode.Parse(bytes),new JsonSerializerOptions{WriteIndented=true});
        Check(WubuHitSourceData.Parse(padded).Mesh.Vertices.Length==170&&WubuHitSourceData.Parse(serialized).Layers.Count==4,"semantic_Hit_profile_whitespace_reserialization_accepted");
        var bad=JsonNode.Parse(bytes)!;bad["HitSocket"]="$hit/0";Rejects(()=>WubuHitSourceData.Parse(JsonSerializer.SerializeToUtf8Bytes(bad)),"wrong_hit0_socket_rejected");
        bad=JsonNode.Parse(bytes)!;bad["Mesh"]!["Indices"]![0]=170;Rejects(()=>WubuHitSourceData.Parse(JsonSerializer.SerializeToUtf8Bytes(bad)),"out_of_bounds_original_mesh_index_rejected");
        bad=JsonNode.Parse(bytes)!;bad["Materials"]![0]!["TextureName"]="../untrusted.png";Rejects(()=>WubuHitSourceData.Parse(JsonSerializer.SerializeToUtf8Bytes(bad)),"texture_path_traversal_rejected");
        bad=JsonNode.Parse(bytes)!;bad["Layers"]![0]!["ParticleSystem"]!["VelocityModule"]!["enabled"]=1;Rejects(()=>WubuHitSourceData.Parse(JsonSerializer.SerializeToUtf8Bytes(bad)),"unsupported_enabled_particle_module_rejected");
        var textures=new[]{("yan_01_14.png",376027,512,512,"1e007527279f8f57460713e7c31b14d9b7fdd07806a52a8be45399535e1999c3"),("flashd_01_3.png",6134,64,64,"37368376619497c45ef4f319267ed516a3511c5a04f94e32b3cff746a76b8fe4"),("flashd_02_3.png",11737,128,128,"c081d75fe7b875c43c63c85de43c5484593cca9fcc72d4c512daa995bafc6849"),("light_190_1.png",7545,256,64,"200bd80113ea3ea4cc5ed9c2ee7cdc72a7a9d375e39e9ef41b53ea3dbcea7daf")};
        foreach(var (name,length,width,height,sha) in textures){var png=Read(WubuHitSourceData.Root+name);Hash(png,length,sha,name);using var image=new Image();Check(image.LoadPngFromBuffer(png)==Error.Ok&&image.GetWidth()==width&&image.GetHeight()==height,"actual_original_PNG_decode_"+name);}
        var definitions=data.Layers.Select(l=>l.Clock).ToArray();var timeline=new WubuHitTimeline();
        Check(timeline.Begin(1,definitions,123)&&timeline.AllocatedParticleCount==14&&timeline.Samples.Count(s=>s.Visible)==10,"NEW_boundary_burst10at0_bounded14_slots_no_disabled_root_emission");
        Check(timeline.Samples.Where(s=>s.Layer<3).All(s=>s.ShapePosition==System.Numerics.Vector3.Zero&&s.Velocity==System.Numerics.Vector3.Zero)&&timeline.Samples.Where(s=>s.Layer==3).All(s=>s.ShapePosition.Length()>0&&s.ShapePosition.Length()<=.22f+1e-6&&Math.Abs(s.Velocity.Length()-2)<1e-5&&s.SizeMultiplier>=.012f&&s.SizeMultiplier<=.03156f),"NEW_origin_fallback_separate_from_original_bounded_Sphere_sparks");
        timeline.Advance(1,.099);Check(timeline.Samples.Count(s=>s.Visible)==10,"strict_rate_no_birth_before100");timeline.Advance(1,.001);Check(timeline.Samples.Count(s=>s.Visible)==14&&timeline.Samples.Where(s=>s.Layer<3).All(s=>s.BirthTime==.1),"rate_birth100_all_four_layers");
        timeline.Advance(1,.1);Check(timeline.Samples.Count(s=>s.Visible)==4,"strict_end200_no_extra_rate_birth_and_burst_expiry");timeline.Advance(1,.1);Check(timeline.Samples.Count(s=>s.Visible)==2,"flash01_and_last_spark_expire300");timeline.Advance(1,.2);Check(timeline.Samples.Count(s=>s.Visible)==1,"mesh_expires500");timeline.Advance(1,.1);Check(timeline.Active&&!timeline.Samples.Any(s=>s.Visible),"flash02_expires600_root_still1point5");
        timeline.Advance(1,.899);Check(timeline.Active&&Math.Abs(timeline.Age-1.499)<1e-10,"root_active1499");timeline.Advance(1,.001);Check(!timeline.Active&&!timeline.Samples.Any(s=>s.Visible)&&timeline.Age==1.5,"root_retires1500");
        Check(!timeline.Begin(1,definitions,123)&&timeline.Begin(2,definitions,123),"timeline_highwater_replay_denied_new_owner_allowed");
        Check(!timeline.Advance(1,1)&&!timeline.Retire(1)&&!timeline.Advance(2,double.NaN)&&!timeline.Advance(2,-1)&&!timeline.Advance(2,61)&&timeline.Age==0&&timeline.Active,"stale_owner_invalid_delta_do_not_mutate_current_timeline");
        var split=new WubuHitTimeline();var whole=new WubuHitTimeline();Check(split.Begin(1,definitions,456)&&whole.Begin(1,definitions,456),"determinism_setup");for(int i=0;i<15;i++)split.Advance(1,.01);whole.Advance(1,.15);
        Check(split.Samples.Zip(whole.Samples).All(pair=>pair.First.Visible==pair.Second.Visible&&pair.First.ShapePosition==pair.Second.ShapePosition&&pair.First.Velocity==pair.Second.Velocity&&pair.First.SizeMultiplier==pair.Second.SizeMultiplier&&Math.Abs(pair.First.ParticleAge-pair.Second.ParticleAge)<1e-10),"NEW_PRNG_schedule_frame_partition_independent");
        Check(timeline.Samples.Where(s=>s.Layer==3).Select(s=>s.ShapePosition).Zip(whole.Samples.Where(s=>s.Layer==3).Select(s=>s.ShapePosition)).Any(pair=>pair.First!=pair.Second),"different_seed_changes_sparks_only_not_forged_Unity_PRNG");
        timeline.Exit();Check(!timeline.Begin(3,definitions,123)&&!timeline.Active,"exited_timeline_cannot_resurrect");
    }
    private static Vector3 V(System.Numerics.Vector3 v)=>new(v.X,v.Y,v.Z);
    private void Renderer()
    {
        var data=WubuHitSourceData.Load();
        foreach(var model in new[]{("res://assets/characters/monster_10019.gltf",.642f),("res://assets/characters/monster_10025.gltf",.0394f)})
        {
            string suffix=model.Item1.EndsWith("10019.gltf",StringComparison.Ordinal)?"10019":"10025";
            var root=new Node3D();AddChild(root);var target=Actor(root,105004,model.Item1);var effect=new WubuHitEffect();root.AddChild(effect);
            try
            {
                effect.Initialize(data,target,101,20261013);var socket=effect.SocketForInspection!;
                GD.Print($"WUBU native_hit1_{suffix} position=({socket.Position.X:R},{socket.Position.Y:R},{socket.Position.Z:R}) source_delta={socket.Position.DistanceTo(new Vector3(0,model.Item2,0)):R}");
                Check(socket==target.ResolveSourceSocket("$hit/1")&&socket!=target.ResolveSourceSocket("$hit/0")&&socket.Name=="1"&&socket.GetParent()?.Name=="$hit"&&socket.Position.DistanceTo(new Vector3(0,model.Item2,0))<1e-5f,"native_exact_source_target_hit1_geometry_"+suffix);
                Check(effect.GetParent()==socket&&effect.Position==Vector3.Zero&&effect.GlobalPosition.DistanceTo(socket.GlobalPosition)<1e-6&&effect.GlobalBasis.IsEqualApprox(Basis.Identity)&&socket.GlobalBasis.IsEqualApprox(Basis.Identity),"native_target_hit1_origin_and_world_rotation_identity_"+suffix);
                var displays=effect.DisplaysForInspection.ToArray();
                Check(effect.AllocatedParticleCount==14&&effect.VisibleCount==10&&effect.GetChildren().OfType<Node3D>().Count()==4&&displays.Select(d=>d.Layer).Distinct().Count()==4,"native_four_emitters_14_slots_burst10_no_disabled_root_renderer_"+suffix);
                Check(effect.MaterialsForInspection.Count==4&&displays.Select(d=>d.Material.GetInstanceId()).Distinct().Count()==4,"four_actual_materials_shared_by_particles_"+suffix);
                var sphere=displays.Single(d=>d.Layer==0);Check(sphere.Node.Mesh is ArrayMesh,"native_original_GeoSphere_ArrayMesh_"+suffix);
                var mesh=(ArrayMesh)sphere.Node.Mesh!;using(var arrays=mesh.SurfaceGetArrays(0))
                {
                    Check(mesh.GetSurfaceCount()==1&&mesh.SurfaceGetArrayLen(0)==170&&mesh.SurfaceGetArrayIndexLen(0)==864&&arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array().SequenceEqual(data.Mesh.Vertices.Select(V))&&arrays[(int)Mesh.ArrayType.Index].AsInt32Array().SequenceEqual(data.Mesh.Indices),"native_all170_original_vertices_all864_indices_exact_"+suffix);
                    Check(arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array().SequenceEqual(data.Mesh.Uvs.Select(v=>new Vector2(v.X,v.Y)))&&arrays[(int)Mesh.ArrayType.Normal].AsVector3Array().Zip(data.Mesh.Normals).All(pair=>pair.First.DistanceTo(V(pair.Second))<.0002f),"native_original_UVs_exact_normals_within_octahedral_storage_precision_"+suffix);
                }
                Check(displays.Where(d=>d.Layer!=0).All(d=>d.Node.Mesh is ArrayMesh quad&&quad.SurfaceGetArrayLen(0)==4&&quad.SurfaceGetArrayIndexLen(0)==6),"NEW_billboard_quads_explicit_no_fake_Sprite_geometry_"+suffix);
                int[] widths=[512,64,128,256],heights=[512,64,128,64];
                for(int i=0;i<4;i++)
                {
                    var material=effect.MaterialsForInspection[i];var source=data.Materials[i];var texture=(Texture2D)material.GetShaderParameter("original_texture").AsGodotObject();
                    Check(texture.GetWidth()==widths[i]&&texture.GetHeight()==heights[i]&&material.GetShaderParameter("original_texture_st").AsVector4()==new Vector4(source.UvScale.X,source.UvScale.Y,0,0)&&material.GetShaderParameter("original_tint").AsColor()==Colors.White,"native_layer_"+i+"_PNG_dimensions_material_UV_white_tint_"+suffix);
                    using(var image=texture.GetImage())Check(image.HasMipmaps(),"NEW_explicit_mipmap_layer_"+i+"_"+suffix);
                    string code=string.Join("\n",material.Shader.Code.Split('\n').Where(line=>!line.TrimStart().StartsWith("//",StringComparison.Ordinal)));
                    Check(code.Contains("blend_mix")&&code.Contains("cull_disabled")&&code.Contains("depth_draw_never")&&code.Contains("ALBEDO=c.rgb;ALPHA=c.a;")&&!code.Contains("blend_add")&&!code.Contains("COLOR.")&&!code.Contains("PARTICLE")&&code.Contains("texture(original_texture,vec2(uv.x,1.0-uv.y))*original_tint"),"native_shader_straight_alpha_no_particle_color_fade_or_additive_"+i+"_"+suffix);
                }
                Check(!effect.Advance(100,1)&&!effect.Retire(100)&&!effect.Advance(101,double.NaN)&&!effect.Advance(101,-1)&&!effect.Advance(101,61)&&effect.Age==0&&!effect.Finished,"native_stale_owner_bad_deltas_preserve_current_Hit_"+suffix);
                Check(effect.Advance(101,.1)&&effect.VisibleCount==14&&displays.All(d=>d.Node.Visible),"native_all_four_layers_visible_at100_"+suffix);
                var sphereScale=sphere.Node.GlobalBasis.Scale;var expectedSphere=data.Layers[0].StartSize*(float)data.Layers[0].Size!.Sample(0);
                Check(sphereScale.DistanceTo(V(expectedSphere))<1e-6f,"native_original_mesh_start_size_curve_scale_"+suffix);
                foreach(int layer in new[]{1,2})
                {
                    var display=displays.Single(d=>d.Layer==layer);var l=data.Layers[layer];var expected=l.StartSize*l.Scale*(float)l.Size!.Sample(0);var scale=display.Node.GlobalBasis.Scale;
                    Check(Math.Abs(scale.X-expected.X)<1e-4f&&Math.Abs(scale.Y-expected.Y)<1e-4f,"native_original_anisotropic_flash_size_curve_"+layer+"_"+suffix);
                }
                Check(sphere.Material.GetShaderParameter("original_sheet_st").AsVector4().IsEqualApprox(new Vector4(.25f,1f/3,0,2f/3))&&effect.MaterialsForInspection[3].GetShaderParameter("original_flip_long_axis").AsBool(),"NEW_sheet_top_row0_and_signed_spark_Vflip_"+suffix);
                var spark=displays.First(d=>d.Layer==3);var sparkSample=effect.Samples[spark.Slot];var sparkScale=spark.Node.GlobalBasis.Scale;
                Check(Math.Abs(sparkScale.X-sparkSample.SizeMultiplier)<1e-5f&&Math.Abs(sparkScale.Y/sparkScale.X-14)<1e-4f,"native_spark_random_size_and_original_signed_length_magnitude_"+suffix);
                Check(displays.All(d=>{var sample=effect.Samples[d.Slot];var emitter=(Node3D)d.Node.GetParent();var p=sample.ShapePosition+sample.Velocity*(float)sample.ParticleAge;return d.Node.GlobalPosition.DistanceTo(emitter.ToGlobal(new Vector3(p.X,p.Y,-p.Z)))<1e-5f;}),"native_source_local_birth_and_speed_positions_"+suffix);
                var prior=displays.ToDictionary(d=>d.Slot,d=>d.Node.GlobalPosition);var movement=new Vector3(.2f,0,-.15f);target.UpdateState(movement,false,false,true);effect.Advance(101,0);
                Check(displays.All(d=>d.Node.GlobalPosition.DistanceTo(prior[d.Slot]+movement)<1e-5f)&&effect.GlobalPosition.DistanceTo(socket.GlobalPosition)<1e-6,"Local_simulation_all_particles_follow_target_translation_"+suffix);
                target.UpdateState(movement,false,true,true);Check(effect.Advance(101,0)&&!effect.Finished&&effect.VisibleCount==14,"same_actor_lethal_does_not_retire_Hit_"+suffix);
                effect.Advance(101,.399);Check(sphere.Node.Visible&&sphere.Material.GetShaderParameter("original_sheet_st").AsVector4().IsEqualApprox(new Vector4(.25f,1f/3,.75f,2f/3)),"native_source_framecurve_reaches_column3_before_mesh_expiry_"+suffix);
                effect.Advance(101,.101);Check(!effect.Finished&&effect.VisibleCount==0,"native_all_particles_expire600_root_remains_"+suffix);
                effect.Advance(101,.9);Check(effect.Finished&&effect.VisibleCount==0&&effect.AllocatedParticleCount==0&&displays.All(d=>!d.Node.Visible&&d.Node.Mesh is null&&d.Node.MaterialOverride is null),"native_root1500_releases_geometry_material_references_"+suffix);
            }
            finally{effect.Retire(101);root.QueueFree();}
        }
        // Unsupported target is an independent negative control and cannot poison valid actor tests.
        var badRoot=new Node3D();AddChild(badRoot);var unsupported=Actor(badRoot,10,ZhanmoSourceData.MaleModelPath);var badEffect=new WubuHitEffect();badRoot.AddChild(badEffect);
        try{Rejects(()=>badEffect.Initialize(data,unsupported,1,1),"unverified_player_target_not_substituted_for_exact_hit1_scope");Check(badEffect.Finished&&badEffect.VisibleCount==0,"failed_native_binding_no_partial_geometry_leak");}finally{badRoot.QueueFree();}
    }
    private void Cancellation()
    {
        foreach(string mode in new[]{"retire_before_feedback","retire_after_Hit","detach_after_Hit","invalidate_after_Hit","caster_death_after_Hit","replace_after_Hit","new_target_generation","coarse_step"})
        {
            var batch=SavedBatch("hit");var root=new Node3D();AddChild(root);var caster=Actor(root,batch.Binding.CharacterId,ZhanmoSourceData.MaleModelPath);var target=Actor(root,(uint)batch.TargetId,batch.TargetModelPath);
            var adapter=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(adapter);var results=new List<CombatTestVisualResult>();adapter.DeferredPresentationCompleted+=results.Add;
            try
            {
                Check(adapter.Activate(batch.Binding,batch.CombatEpoch)&&adapter.Play(batch,caster,1,target,1).FeedbackDeferred,"cancellation_setup_"+mode);
                if(mode=="retire_before_feedback")
                {
                    adapter.Advance(.499);adapter.RetireTarget(batch.TargetId,1);adapter.Advance(3);
                    Check(results.Count==1&&!results[0].ImpactPlayed&&!results[0].DamageTextShown&&adapter.WubuHitForInspection is null,"retired_pending_never_fabricates_feedback_or_Hit");continue;
                }
                adapter.Advance(mode=="coarse_step"?.65:.6);var old=adapter.WubuHitForInspection!;
                Check(old is not null&&!old.Finished&&old.VisibleCount==14,"live_Hit_setup_"+mode);
                if(mode=="coarse_step")
                {
                    Check(Math.Abs(old.Age-.15)<1e-10&&results.Count==1,"coarse650_uses_only150ms_Hit_remainder");
                    adapter.Advance(1.35);Check(old.Finished&&old.VisibleCount==0&&results.Count==1,"coarse_Hit_root_end_exact_no_second_feedback");continue;
                }
                if(mode=="retire_after_Hit")adapter.RetireTarget(batch.TargetId,1);
                if(mode=="detach_after_Hit"){root.RemoveChild(target);root.AddChild(target);adapter.Advance(0);}
                if(mode=="invalidate_after_Hit")adapter.Invalidate();
                if(mode=="caster_death_after_Hit"){caster.UpdateState(Vector3.Zero,false,true,true);adapter.Advance(0);}
                if(mode=="replace_after_Hit")
                {
                    var replacement=SavedBatch("miss",eventBase:100);Check(adapter.Play(replacement,caster,1,target,1).FeedbackDeferred,"new_cast_admitted_replaces_old_Hit");
                    Check(old.Finished&&old.VisibleCount==0&&adapter.WubuHitForInspection is null,"replacement_clears_old_Hit_immediately");
                    old.Advance(1,1);old.Retire(1);adapter.Advance(.5);
                    Check(results.Count==2&&results[^1].MissTextShown&&!results[^1].ImpactPlayed&&adapter.WubuHitForInspection is null,"replacement_Miss_no_reused_Hit");continue;
                }
                if(mode=="new_target_generation")
                {
                    adapter.RetireTarget(batch.TargetId,1);Check(old.Finished,"old_generation_Hit_retired");
                    var next=SavedBatch("hit",eventBase:100,generation:2);var nextTarget=Actor(root,(uint)next.TargetId,next.TargetModelPath);
                    Check(adapter.Play(next,caster,1,nextTarget,2).FeedbackDeferred,"new_generation_cast_admitted");adapter.Advance(.6);var current=adapter.WubuHitForInspection!;
                    adapter.RetireTarget(batch.TargetId,1);old.Advance(1,1);old.Retire(1);
                    Check(current is not null&&!current.Finished&&current.VisibleCount==14&&current.SocketForInspection==nextTarget.ResolveSourceSocket("$hit/1")&&old.Finished,"old_generation_cannot_touch_replacement_Hit");
                    adapter.RetireTarget(next.TargetId,2);Check(current!.Finished,"current_generation_retires_replacement_Hit");continue;
                }
                Check(old.Finished&&old.VisibleCount==0,"interruption_clears_Hit_"+mode);adapter.Advance(3);
                Check(adapter.WubuHitVisibleCount==0&&results.Count==1,"interruption_no_Hit_or_feedback_replay_"+mode);
            }
            finally{adapter.Invalidate();root.QueueFree();}
        }
    }
    public override async void _Ready()
    {
        bool passed=false,owns=false;string? error=null;string output=OS.GetEnvironment("JIANXIA_WUBU_NODES_OUTPUT");
        try
        {
            if(!Path.IsPathFullyQualified(output)||Directory.Exists(output)||File.Exists(output))throw new InvalidDataException("fresh_absolute_output_required");Directory.CreateDirectory(output);owns=true;
            var camera=new Camera3D{Position=new Vector3(0,3,7),Current=true};AddChild(camera);camera.LookAt(new Vector3(0,0,-.5f));
            Profiles();await ActionOwner();Renderer();Receipts();Cancellation();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);passed=true;
        }
        catch(Exception e){error=e.ToString();GD.PushError(error);}
        finally
        {
            if(owns)File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{passed,error,checks=_checks.Count,assertions=_checks,nativeActors=true,nativeRenderer=true,strictSavedReceiptFixtures=true,actualUi=false,actualWire=false,actualPixels=false,actualAudibility=false,originalGameplay=false,originalSector=false,originalGsSubchain=false,UnityParticleParity=false},new JsonSerializerOptions{WriteIndented=true}));
            GetTree().Quit(passed?0:1);
        }
    }
}
