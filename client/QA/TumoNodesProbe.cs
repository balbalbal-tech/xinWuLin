using Godot;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Tumo;
namespace Jianxia2.Client.QA;

// Component acceptance is explicitly synthetic and does not stand in for real UI/TCP.
public partial class TumoNodesProbe : Node3D
{
    private readonly List<string> _checks=[];
    private void Check(bool value,string label)
    {if(!value)throw new InvalidDataException("tumo_probe:"+label);_checks.Add(label);GD.Print("PASS TUMO "+label);}
    private void Rejects(Action action,string label)
    {bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or JsonException or ArgumentException){rejected=true;}Check(rejected,label);}
    private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(Node d in Nodes(c))yield return d;}
    private ActorView Actor(Node3D root,uint id,string model)
    {var a=new ActorView();root.AddChild(a);a.Initialize(id,"",model,Colors.White,true);a.UpdateState(Vector3.Zero,false,false,true);return a;}
    private void Profiles()
    {
        byte[] bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),TumoPresentationProfile.ProfilePath,CancellationToken.None,1_500_000);
        var data=TumoPresentationProfile.Parse(bytes);
        Check(data.IsTumo&&!data.IsRanmu&&data.ClipName=="skill_sl_1005_m1"&&data.AppearanceId==1011&&data.Tracks.Count==123,"exact_male_123_original_tracks");
        Check(data.SourceKeyExtent==.9333334&&data.PlaybackDurationSeconds==1&&data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1,"key_extent_and_serialized_stop_separate_conservative_playback");
        Check(data.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==976,"all_976_original_keys");
        foreach(var track in data.Tracks)
        {
            var last=track.Original.GetProperty("Keys").EnumerateArray().Last();
            for(int i=0;i<track.Components.Length;i++)Check(Math.Abs(track.Components[i].Sample(data.SourceKeyExtent)-last[1][i].GetDouble())<1e-9,"end_scalar_"+track.BoneName+"_"+track.Kind+"_"+i);
        }
        void Mutate(Action<JsonNode> change,string label)
        {var root=JsonNode.Parse(bytes)!;change(root);Rejects(()=>TumoPresentationProfile.Parse(JsonSerializer.SerializeToUtf8Bytes(root)),label);}
        Mutate(r=>r["GsRootId"]=27,"reject_wrong_gs_root");Mutate(r=>r["UnitySpellId"]=11037,"reject_wrong_client_root");
        Mutate(r=>r["Clip"]="skill_sl_1009_m1","reject_substitute_clip");
        Mutate(r=>{r["AppearanceId"]=10212;r["Gender"]="female";r["ModelPath"]=ZhanmoSourceData.FemaleModelPath;},"reject_female_relabel");
        Mutate(r=>r["ClipKeyExtent"]=1,"reject_rewritten_key_extent");Mutate(r=>r["PlaybackDurationSeconds"]=.9333334,"reject_playback_before_serialized_stop");
        Mutate(r=>r["SerializedClipStopTime"]=.9333334,"reject_rewritten_serialized_stop");
        Mutate(r=>r["DefaultStageDurationsMs"]![2]=333,"reject_ranmu_stage_cast_duration");
        Mutate(r=>r["DefaultNominalCastOffsetMs"]=933,"reject_gotime_used_as_cast_offset");
        Mutate(r=>r["RuntimeStageOverrideVerified"]=true,"reject_unproved_stage_claim");
        Mutate(r=>r["Tracks"]!.AsArray().RemoveAt(0),"reject_missing_source_track");
        Rejects(()=>ZhanmoSourceData.Parse(bytes),"legacy_parser_rejects_tumo");
        Rejects(()=>Jianxia2.Client.SkillVisual.Ranmu.RanmuPresentationProfile.Parse(bytes),"ranmu_parser_rejects_tumo");
        foreach(int body in new[]{1011,10212})
        {var old=ZhanmoSourceData.Load(body);Check(!old.IsTumo&&!old.IsRanmu&&old.SourceKeyExtent==1&&old.PlaybackDurationSeconds==1,"gs24_profile_unchanged_"+body);}
        var ranmu=Jianxia2.Client.SkillVisual.Ranmu.RanmuPresentationProfile.Load();
        Check(ranmu.IsRanmu&&!ranmu.IsTumo&&ranmu.SourceKeyExtent==1.0333334&&ranmu.PlaybackDurationSeconds==1.0333334,"gs27_profile_and_full_tail_unchanged");
    }
    private void NativeLayers()
    {
        var root=new Node3D();AddChild(root);var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath);
        var target=Actor(root,105004,"res://assets/characters/monster_10019.gltf");var female=Actor(root,11,ZhanmoSourceData.FemaleModelPath);
        var wrapper=new ZhanmoUnityVisuals();root.AddChild(wrapper);int casts=0,retired=0;
        try
        {
            Check(!wrapper.Begin(1,female,target,_=>casts++,_=>retired++,2359),"female_tumo_unbound");
            Check(wrapper.Begin(1,caster,target,_=>casts++,_=>retired++,2359),"native_tumo_begin");
            var sampler=Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(x=>!x.Finished);var data=sampler.Data!;
            Check(sampler.BoundTrackCount==123&&caster.CurrentClip==data.ClipName,"same_actor_lease_original_123_tracks");
            Check(!Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Any(),"empty_original_ready_never_creates_trail");
            Check(wrapper.SoundCount==1&&wrapper.SoundPlaying&&Nodes(wrapper).OfType<AudioStreamPlayer>().Count()==1,"one_original_channel_zmdf");
            void To(double t)=>wrapper.Advance(1,t-wrapper.Age);
            To(.665);Check(casts==0,"no_early_default_cast");To(.666);Check(casts==1&&wrapper.CastDue,"default_cast_666ms_once");
            To(.966);Check(!sampler.Finished&&caster.CurrentClip==data.ClipName,"hold_final_pose_after_key_extent_before_serialized_stop");
            foreach(var track in data.Tracks)
            {
                var pose=sampler.ReadBoundPose(track.Path)??throw new InvalidDataException("pose_unavailable");
                bool same=track.Kind switch{
                    "Position"=>pose.Position.DistanceTo(ZhanmoSourceData.Reflect(track.Vector(.9333334)))<1e-5f,
                    "Scale"=>pose.Scale.DistanceTo(track.Vector(.9333334))<1e-5f,
                    "Rotation"=>Math.Abs(pose.Rotation.Dot(track.Rotation(.9333334)))>.99999f,_=>false};
                Check(same,"held_original_last_pose_"+track.BoneName+"_"+track.Kind);
            }
            To(1);Check(sampler.Completed&&sampler.Finished&&caster.CurrentClip=="idle"&&wrapper.ActiveNodeCount==0,"stop_at_one_second_and_restore_idle");
            To(1.2);Check(casts==1&&retired==0&&wrapper.SoundCount==1,"no_repeat_after_completion");
            Check(!wrapper.Begin(1,caster,target,_=>casts++,_=>retired++,2359),"old_owner_cannot_replay");
            Check(wrapper.Begin(2,caster,target,_=>casts++,_=>retired++),"gs24_still_begins");
            Check(wrapper.SoundCount==2&&Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Single(x=>!x.Finished).DurationMilliseconds==1000,"gs24_sound_and_ready1000_preserved");
            Check(wrapper.Begin(3,caster,target,_=>casts++,_=>retired++,27),"gs27_still_begins");
            Check(wrapper.SoundCount==2&&!wrapper.SoundPlaying&&Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Single(x=>!x.Finished).DurationMilliseconds==1033,"gs27_no_sound_and_ready1033_preserved");
            Check(wrapper.Begin(4,caster,target,_=>casts++,_=>retired++,2359),"tumo_supersedes27_and_retires_trail");
            Check(wrapper.SoundCount==3&&wrapper.SoundPlaying&&!Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Any(x=>!x.Finished),"tumo_only_new_sound_no_old_trail");
            wrapper.Retire(3);Check(wrapper.Active&&wrapper.CastOwner==4,"stale_retire_cannot_cancel_new_owner");
            root.RemoveChild(target);root.AddChild(target);Check(!wrapper.Active&&wrapper.ActiveNodeCount==0&&!wrapper.SoundPlaying&&retired==1,"target_detach_cleans_sampler_sound_and_clock");
            wrapper.Advance(4,2);Check(casts==1,"detached_owner_no_delayed_cast");
        }
        finally{wrapper.Retire(wrapper.CastOwner);root.QueueFree();}
    }
    public override async void _Ready()
    {
        bool passed=false,ownsOutput=false;string? error=null;string output=OS.GetEnvironment("JIANXIA_TUMO_NODES_OUTPUT");
        try
        {
            if(!Path.IsPathFullyQualified(output)||Directory.Exists(output)||File.Exists(output))throw new InvalidDataException("fresh_absolute_output_required");
            Directory.CreateDirectory(output);ownsOutput=true;Profiles();NativeLayers();
            foreach(var check in TumoReceiptChecks.Run(this))Check(true,check);
            foreach(var check in TumoCrossSkillChecks.Run(this))Check(true,check);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);passed=true;
        }
        catch(Exception e){error=e.GetType().Name+":"+e.Message;GD.PushError("TUMO "+error);}
        finally
        {
            if(ownsOutput)File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{schema="tumo-source-candidate-v1",passed,error,checks=_checks.Count,assertions=_checks,
                actualNativeActors=true,actualWire=false,syntheticSavedReplies=true,actualWildMap=false,actualPixels=false,actualAudibility=false,
                defaultTableTiming=true,luaOverrideVerified=false,readyGoHitMissileFieldsEmpty=true,channelSound="zmdf",sourceKeyExtent=.9333334,serializedStopTime=1,playbackDurationSeconds=1},new JsonSerializerOptions{WriteIndented=true}));
            GD.Print("TUMO "+(passed?"PASS":"FAIL")+" checks="+_checks.Count);GetTree().Quit(passed?0:1);
        }
    }
}
