using Godot;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.SkillVisual.Qilin;

// Native source-owner test only. Area receipt/transaction tests are separate.
public partial class QilinNodesProbe : Node3D
{
    private readonly List<string> _checks = [];
    private void Check(bool yes, string label) { if (!yes) throw new InvalidDataException("qilin_probe:" + label); _checks.Add(label); GD.Print("PASS QILIN " + label); }
    private static IEnumerable<Node> Nodes(Node n) { yield return n; foreach(Node c in n.GetChildren()) foreach(Node d in Nodes(c)) yield return d; }
    private ActorView Actor(Node3D root, uint id, string model) { var a=new ActorView(); root.AddChild(a); a.Initialize(id,"",model,Colors.White,true); a.UpdateState(Vector3.Zero,false,false,true); return a; }
    private void Rejects(Action action,string label)
    { bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or JsonException or ArgumentException or KeyNotFoundException){rejected=true;}Check(rejected,label); }
    private void Profiles()
    {
        var bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),QilinPresentationProfile.ProfilePath,default,1_500_000);
        var data=QilinPresentationProfile.Parse(bytes);
        // Original delivery identity is audited here, not enforced by runtime loading.
        Check(bytes.Length==244371 && Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()=="4980c6a8d2b417f2f50b37244f9c67cdd251d6f8beb918ce8b5b77af2f84f932","qa_original_profile_sha256_and_length");
        var padded=Encoding.UTF8.GetBytes(" \n"+Encoding.UTF8.GetString(bytes)+"\n ");
        var paddedData=QilinPresentationProfile.Parse(padded);
        Check(padded.Length!=bytes.Length && paddedData.IsQilin && paddedData.Tracks.Count==data.Tracks.Count && paddedData.CastOffsetMilliseconds==data.CastOffsetMilliseconds,"semantic_whitespace_profile_accepted_no_runtime_hash_length_lock");
        var reserialized=JsonSerializer.SerializeToUtf8Bytes(JsonNode.Parse(bytes),new JsonSerializerOptions{WriteIndented=true});
        var reserializedData=QilinPresentationProfile.Parse(reserialized);
        Check(reserialized.Length!=bytes.Length && reserializedData.IsQilin && reserializedData.Tracks.Count==data.Tracks.Count && reserializedData.SourceKeyExtent==data.SourceKeyExtent,"semantic_reserialized_profile_accepted_no_runtime_hash_length_lock");
        foreach(string key in new[]{"GsRootId","SourceClientSkillId","AppearanceId","ClipKeyExtent","DefaultNominalCastOffsetMs","DefaultNominalEndMs","ChannelOffsetMs","AutoCastGoTimeMsSeparate"})
        { var node=JsonNode.Parse(bytes)!;node[key]=-1;Rejects(()=>QilinPresentationProfile.Parse(JsonSerializer.SerializeToUtf8Bytes(node)),"identity_reject_mutated_"+key); }
        Rejects(()=>QilinPresentationProfile.Parse(Encoding.UTF8.GetBytes("{ invalid json")),"malformed_json_rejected");
        Rejects(()=>ZhanmoSourceData.Parse(bytes),"legacy_parser_rejects_new_profile");
    }
    private async Task Run()
    {
        var data=QilinPresentationProfile.Load();
        Check(data.IsQilin && data.Tracks.Count==123 && data.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==1040,"123_original_tracks_1040keys");
        Check(data.CastOffsetMilliseconds==1000 && data.SourceKeyExtent==1.0666667 && data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1,"distinct_cast_key_extent_stop");
        Check(!ZhanmoUnityVisuals.Supports(ZhanmoSourceData.FemaleModelPath,2439),"unverified_female_denied");
        var audio=QilinPresentationProfile.LoadChannelSound();
        Check(audio.Length==11386 && Convert.ToHexString(SHA256.HashData(audio)).ToLowerInvariant()=="27f36e4947a3366fe99102a73167871b5532e9f9272772a378cb247ff4f9815f","qa_original_channel_audio_sha256_and_length");
        var root=new Node3D(); AddChild(root); var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath); var target=Actor(root,105004,"res://assets/characters/monster_10019.gltf");
        var wrapper=new ZhanmoUnityVisuals(); root.AddChild(wrapper); int pulses=0,retired=0; bool soundBeforePulse=true;
        bool Begin(long owner) => wrapper.Begin(owner,caster,target,_=>{pulses++;soundBeforePulse &= wrapper.QilinChannelAttempted && wrapper.SoundCount>0;},_=>retired++,2439);
        try
        {
            Check(Begin(1),"native_begin");
            var sampler=Nodes(caster).OfType<ZhanmoSourceAnimation>().Single(x=>!x.Finished);
            Check(sampler.BoundTrackCount==123 && caster.CurrentClip==QilinPresentationProfile.ClipName,"123_exact_native_bindings");
            wrapper.Advance(1,.799); Check(wrapper.SoundCount==0 && pulses==0 && !wrapper.QilinChannelAttempted,"silent_before800");
            wrapper.Advance(1,.001); Check(wrapper.SoundCount==1 && pulses==0 && wrapper.QilinChannelAttempted,"channel800_before_cast");
            wrapper.Advance(1,.199); Check(pulses==0,"no_pulse999");
            wrapper.Advance(1,.001); Check(pulses==1 && soundBeforePulse,"cast1000_once");
            wrapper.Advance(1,.03);
            Check(!sampler.Finished && caster.CurrentClip==QilinPresentationProfile.ClipName,"tail_after_serialized_stop");
            bool exact=data.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path)!; return t.Kind switch {"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(sampler.Age)))<1e-5f,"Scale"=>p.Scale.DistanceTo(t.Vector(sampler.Age))<1e-5f,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(sampler.Age)))>.99999f,_=>false};});
            Check(exact,"all123_poses_original_Hermite1030ms");
            wrapper.Advance(1,.04); Check(wrapper.Active && sampler.Completed && pulses==1 && wrapper.SoundPlaying && caster.CurrentClip=="idle", "action_completed1067_audio_tail_still_playing");
            int natural=wrapper.QilinNaturalFinishCount;
            await AwaitNaturalFinish(wrapper,1);
            Check(!wrapper.Active && pulses==1 && !wrapper.SoundPlaying && wrapper.QilinNaturalFinishCount==natural+1 && wrapper.QilinTailTimeoutCount==0,"natural_finished_retires_owner_without_repeated_cast");
            Check(!Begin(1),"replay_denied");
            Check(Begin(2),"cancel_setup"); wrapper.Advance(2,.799); int sounds=wrapper.SoundCount; wrapper.Retire(2); wrapper.Advance(2,2);
            Check(pulses==1 && wrapper.SoundCount==sounds && !wrapper.Active,"cancel_before800_suppresses_sound_and_pulse");
            Check(Begin(3),"coarse_setup"); wrapper.Advance(3,2); wrapper.Advance(3,2);
            Check(pulses==2 && wrapper.SoundCount==sounds+1 && soundBeforePulse && wrapper.Active && wrapper.SoundPlaying,"coarse_cross800_1000_preserves_new_audio_tail");
            await AwaitNaturalFinish(wrapper,3);
            Check(!wrapper.Active && wrapper.QilinTailTimeoutCount==0,"coarse_audio_natural_finish_no_timeout");
            Check(Begin(4),"replacement_old"); wrapper.Advance(4,.799); Check(Begin(5),"replacement_new"); wrapper.Advance(4,2);
            Check(pulses==2 && wrapper.SoundCount==sounds+1,"stale_advance_silent"); wrapper.Advance(5,.8); wrapper.Retire(5); wrapper.Advance(5,2);
            Check(pulses==2 && wrapper.SoundCount==sounds+2 && !wrapper.SoundPlaying,"cancel_after_channel_before_cast");
            Check(Begin(6),"detach_setup"); root.RemoveChild(target); root.AddChild(target); wrapper.Advance(6,2);
            Check(pulses==2 && wrapper.SoundCount==sounds+2 && !wrapper.Active,"detach_cancels_pending");
            Check(Begin(7),"tail_cancel_setup"); wrapper.Advance(7,1.067); int tailPulses=pulses;
            Check(wrapper.Active && wrapper.SoundPlaying,"tail_cancel_has_live_sound"); wrapper.Retire(7); wrapper.Advance(7,2);
            Check(!wrapper.Active && !wrapper.SoundPlaying && pulses==tailPulses,"tail_explicit_cancel_stops_immediately");
            Check(Begin(8),"tail_death_setup"); wrapper.Advance(8,1.067); tailPulses=pulses;
            caster.UpdateState(Vector3.Zero,false,true,true); wrapper.Advance(8,0);
            Check(!wrapper.Active && !wrapper.SoundPlaying && pulses==tailPulses,"tail_caster_death_stops_immediately");
            caster.UpdateState(Vector3.Zero,false,false,true);
            Check(Begin(9),"tail_detach_setup"); wrapper.Advance(9,1.067); tailPulses=pulses; root.RemoveChild(target); root.AddChild(target);
            Check(!wrapper.Active && !wrapper.SoundPlaying && pulses==tailPulses,"tail_detach_stops_immediately");
            Check(!Nodes(wrapper).OfType<ZhanmoWeaponTrail>().Any() && !Nodes(wrapper).OfType<MeshInstance3D>().Any(),"no_fabricated_area_FX");
        }
        finally { wrapper.Retire(wrapper.CastOwner); root.QueueFree(); }
    }
    private async Task AwaitNaturalFinish(ZhanmoUnityVisuals wrapper,long owner)
    {
        ulong until=Time.GetTicksMsec()+4000;
        while(wrapper.Active && Time.GetTicksMsec()<until)
        {
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            wrapper.Advance(owner,0);
        }
        Check(!wrapper.Active,"bounded_natural_tail_finished_"+owner);
    }
    public override async void _Ready()
    {
        bool passed=false,owns=false;string? error=null;string output=OS.GetEnvironment("JIANXIA_QILIN_NODES_OUTPUT");
        try { if(!Path.IsPathFullyQualified(output)||Directory.Exists(output)||File.Exists(output))throw new InvalidDataException("fresh_absolute_output_required");Directory.CreateDirectory(output);owns=true;Profiles();await Run();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);passed=true; }
        catch(Exception e){error=e.ToString();GD.PushError(error);}
        finally { if(owns)File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{passed,error,checks=_checks.Count,assertions=_checks,nativeActors=true,actualUi=false,actualWire=false,actualPixels=false,actualAudibility=false,originalGameplay=false},new JsonSerializerOptions{WriteIndented=true}));GetTree().Quit(passed?0:1); }
    }
}
