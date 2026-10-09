using Godot;
using Jianxia2.Client.World;
using System.Text.Json;
using System.Runtime.CompilerServices;
namespace Jianxia2.Client.QA;

public partial class NpcInteractionAudioComponentProbe : Node
{
    // This controlled collection is a QA observation boundary, never a proposed
    // gameplay cleanup strategy or an assertion of natural instant collection.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void CollectQaFinalizersOnce()
    {
        GC.Collect(GC.MaxGeneration,GCCollectionMode.Forced,blocking:true,compacting:true);
        GC.WaitForPendingFinalizers();
    }
    public override async void _Ready()
    {
        var witnesses=new List<AudioObjectWitness>();var ownership=new List<object>();
        var checks=new List<string>(); string output=OS.GetEnvironment("NPC_AUDIO_OUTPUT"); Directory.CreateDirectory(output);
        void Check(bool yes,string label) { if(!yes)throw new InvalidOperationException(label);checks.Add(label);GD.Print("PASS NPC_AUDIO_COMPONENT "+label); }
        void Cleared(GameAudio owner,string label,bool cacheEmpty=false)
        {
            var state=owner.ObserveAudioOwnershipForQa();ownership.Add(new{stage=label,state});
            Check(!state.Playing&&state.PlayerStreamEmpty&&state.CallbackEmpty&&state.PlayerOwnerEmpty&&state.TargetOwnerEmpty&&(!cacheEmpty||state.CacheEmpty),label);
        }
        void ReleasedWrappers(string role)
        {
            var states=GameAudio.ObserveWitnessesForQa(witnesses.Where(x=>x.IsSource&&x.Role.StartsWith(role+"/")));
            ownership.Add(new{stage=role+"_disposed_wrappers",states});
            Check(states.Length>0&&states.All(x=>!x.ManagedAlive||x.ManagedNativePointer==0),role+"_held_source_wrappers_are_disposed_or_collected");
        }
        try
        {
            string unavailable=OS.GetEnvironment("NPC_AUDIO_UNAVAILABLE");
            if(unavailable.Length==0)CheckLegacyDefault(Check,witnesses,ownership);
            var audio=new GameAudio { EffectsOnly=true }; AddChild(audio);
            var player=new Node(); var target=new Node(); AddChild(player);AddChild(target);
            witnesses.AddRange(audio.ObserveAudioObjectsForQa("initial"));
            witnesses.Add(new("actor",player.GetInstanceId(),new WeakReference<GodotObject>(player)));
            witnesses.Add(new("target",target.GetInstanceId(),new WeakReference<GodotObject>(target)));
            bool current=true;
            Check(audio.GetChildCount()==0,"effects_only_ready_does_not_start_music_ambient_or_combat");
            Check(!audio.PlayNpcInteraction(()=>false,player,target)&&audio.NpcInteractionPlayCount==0,"stale_context_does_not_load_or_play");
            audio.ToggleMute();Check(!audio.PlayNpcInteraction(()=>true,player,target)&&audio.GetChildCount()==0,"muted_dispatch_has_no_player");audio.ToggleMute();
            if(unavailable.Length>0)
            {
                Check(!audio.PlayNpcInteraction(()=>true,player,target),"unavailable_source_rejects_audio_only");
                Check(audio.NpcInteractionPlayCount==0&&audio.GetChildCount()==0,"unavailable_source_no_fallback_or_phantom_play");
                Check(audio.NpcInteractionDiagnostic==unavailable,"unavailable_source_exact_diagnostic");
                var state=audio.ObserveAudioOwnershipForQa();
                Check(state.CacheEmpty&&!state.PlayerPresent,"fault_mode_allocated_zero_npc_sources_and_players");
                witnesses.AddRange(audio.ObserveAudioObjectsForQa("fault"));
                audio.StopAudio();audio.StopAudio();Cleared(audio,"fault_stop_audio_clears_ownership",true);
                RemoveChild(audio);Cleared(audio,"fault_exit_clears_ownership",true);AddChild(audio);
            }
            else
            {
                Check(audio.PlayNpcInteraction(()=>current,player,target),"exact_original_ogg_decodes_and_plays");
                var sound=audio.GetChildren().OfType<AudioStreamPlayer>().Single();
                witnesses.AddRange(audio.ObserveAudioObjectsForQa("first"));var voice=audio.ObserveNpcVoiceForQa();
                Check(voice.Playing&&audio.NpcInteractionPlayCount==1,"one_real_player_and_one_play");
                Check(voice.OriginalFormat&&Math.Abs(voice.Length-768d/22050)<.000001,"original_mono22050hz_768_granule_duration");
                Check(voice.Bus=="Master"&&voice.Gain==-13&&voice.Pitch==1,"existing_effect_gain_and_master_settings");
                Check(audio.PlayNpcInteraction(()=>current,player,target)&&audio.NpcInteractionPlayCount==2,"next_distinct_dispatch_plays_without_name_throttle");
                Check(audio.GetChildCount()==1&&ReferenceEquals(sound,audio.GetChildren()[0]),"rapid_events_do_not_accumulate_players");
                current=false;audio._Process(0);Cleared(audio,"retired_context_stops_voice_and_releases_callback_owners");
                audio._Process(0);audio.StopNpcInteraction();Cleared(audio,"explicit_stop_clears_stream_and_owners");Check(audio.NpcInteractionPlayCount==2,"cleanup_does_not_replay");
                current=true;Check(audio.PlayNpcInteraction(()=>current,player,target),"new_valid_click_after_retirement");
                RemoveChild(target);AddChild(target);Cleared(audio,"same_frame_target_exit_reentry_stops_immediately");
                audio._Process(0);Check(audio.NpcInteractionPlayCount==3,"target_reentry_does_not_replay_old_click");
                Check(audio.PlayNpcInteraction(()=>current,player,target),"new_click_after_target_reentry");
                RemoveChild(player);AddChild(player);Cleared(audio,"same_frame_player_exit_reentry_stops_immediately");
                Check(audio.PlayNpcInteraction(()=>current,player,target),"mute_cleanup_fixture");audio.ToggleMute();
                Cleared(audio,"mute_clears_stream_and_owners");Check(audio.Muted&&!audio.PlayNpcInteraction(()=>current,player,target),"mute_stops_and_blocks_future_clicks");audio.ToggleMute();
                Check(audio.PlayNpcInteraction(()=>current,player,target),"natural_completion_fixture");
                await ToSignal(GetTree().CreateTimer(.3),SceneTreeTimer.SignalName.Timeout);
                Cleared(audio,"finished_clears_stream_and_owners");Check(audio.GetChildCount()==1,"natural_completion_keeps_one_reusable_player");
                Check(audio.PlayNpcInteraction(()=>current,player,target),"stop_audio_fixture");audio.StopAudio();audio.StopAudio();
                Cleared(audio,"stop_audio_clears_cached_source_idempotently",true);ReleasedWrappers("first");
                Check(audio.PlayNpcInteraction(()=>current,player,target),"source_can_reload_after_stop");
                witnesses.AddRange(audio.ObserveAudioObjectsForQa("reloaded"));
                RemoveChild(audio);Cleared(audio,"audio_tree_exit_clears_source_and_owners_synchronously",true);ReleasedWrappers("reloaded");
                Check(GodotObject.IsInstanceValid(audio)&&!audio.IsInsideTree(),"tree_exit_preserves_live_owner_for_reentry");AddChild(audio);
                Check(audio.GetChildCount()==1,"audio_reentry_does_not_duplicate_player");
                var detached=new Node();
                try { Check(!audio.PlayNpcInteraction(()=>true,detached,target),"owner_outside_tree_is_silent"); }
                finally { detached.Free(); }
            }
            audio.QueueFree();player.QueueFree();target.QueueFree();
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            var nodeStates=GameAudio.ObserveWitnessesForQa(witnesses.Where(x=>!x.IsSource));
            Check(nodeStates.Length>0&&nodeStates.All(x=>!x.NativeAlive),"all_observed_owned_native_nodes_freed_after_queue_free");
            var sourceWitnesses=witnesses.Where(x=>x.IsSource).ToArray();var sourceIds=sourceWitnesses.Select(x=>x.Id).Distinct().ToArray();
            var natural=new List<object>();var deadline=DateTime.UtcNow.AddSeconds(unavailable.Length==0?2:0);
            do
            {
                natural.Add(new{time=DateTime.UtcNow,objects=GameAudio.ObserveWitnessesForQa(witnesses)});
                if(DateTime.UtcNow>=deadline)break;
                await ToSignal(GetTree().CreateTimer(.1),SceneTreeTimer.SignalName.Timeout);
            }while(true);
            // Natural retention is recorded, never treated as an immediate API guarantee.
            var beforeCollection=GameAudio.ObserveWitnessesForQa(witnesses);int controlledQaGcCalls=0;
            if(unavailable.Length==0)
            {
                Check(sourceIds.Length==3,"normal_mode_observed_three_unique_decoded_sources");
                CollectQaFinalizersOnce();controlledQaGcCalls++;
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(GetTree().CreateTimer(.2),SceneTreeTimer.SignalName.Timeout);
                var collectedDeadline=DateTime.UtcNow.AddSeconds(2);
                while(sourceIds.Any(GodotObject.IsInstanceIdValid)&&DateTime.UtcNow<collectedDeadline)
                    await ToSignal(GetTree().CreateTimer(.05),SceneTreeTimer.SignalName.Timeout);
                Check(controlledQaGcCalls==1&&sourceIds.All(id=>!GodotObject.IsInstanceIdValid(id)),"controlled_qa_finalizer_phase_has_no_observed_source_residue");
            }
            else Check(sourceIds.Length==0&&controlledQaGcCalls==0,"fault_mode_decoded_zero_sources_not_a_release_test");
            var afterCollection=GameAudio.ObserveWitnessesForQa(witnesses);
            File.WriteAllText(Path.Combine(output,"component-report.json"),JsonSerializer.Serialize(new {passed=true,mode=unavailable.Length==0?"normal_with_legacy":"npc_fault_only_"+unavailable,count=checks.Count,checks,decodedSources=sourceIds.Length,releasedSources=sourceIds.Count(id=>!GodotObject.IsInstanceIdValid(id)),controlledQaGcCalls,ownership,nodeStates,beforeCollection,afterCollection,natural,
                scope="Application ownership release plus one explicitly controlled QA finalizer phase for this observed source batch; not natural immediate destruction or a global leak proof. Dummy output does not establish audible quality."},new JsonSerializerOptions{WriteIndented=true}));
            GetTree().Quit(0);
        }
        catch(Exception error) { GD.PrintErr("NPC_AUDIO_COMPONENT_FAILED "+error);GetTree().Quit(1); }
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private void CheckLegacyDefault(Action<bool,string> Check,List<AudioObjectWitness> witnesses,List<object> ownership)
    {
        var legacy=new GameAudio();AddChild(legacy);
        Check(!legacy.EffectsOnly&&legacy.GetChildren().Any(n=>n.Name=="SourceEnvironment")&&
            legacy.GetChildren().Any(n=>n.Name=="SourceMusic")&&legacy.GetChildren().Any(n=>n.Name=="SourceCombatSound"),"legacy_default_creates_unchanged_music_ambient_combat_channels");
        var legacyEffect=legacy.GetChildren().OfType<AudioStreamPlayer>().Single(n=>n.Name=="SourceCombatSound");
        Check(legacyEffect.VolumeDb==-13&&legacy.GetChildren().OfType<AudioStreamPlayer>().Single(n=>n.Name=="SourceMusic").VolumeDb==-23,"legacy_channel_gains_unchanged");
        legacy.Combat();Check(legacyEffect.Playing,"legacy_original_combat_audio_still_plays");
        var observed=legacy.ObserveAudioObjectsForQa("legacy",legacy:true);witnesses.AddRange(observed);
        legacy.ToggleMute();Check(legacy.Muted&&!legacyEffect.Playing,"legacy_toggle_mute_still_stops_effect");
        legacy.ToggleMute();legacy.StopAudio();legacy.StopAudio();
        var state=legacy.ObserveAudioOwnershipForQa(legacy:true);var disposed=GameAudio.ObserveWitnessesForQa(observed.Where(x=>x.IsSource));
        ownership.Add(new{stage="legacy_stop_audio",state,disposed});
        Check(state.CacheEmpty&&!state.Playing&&state.PlayerStreamEmpty&&disposed.Length>0&&disposed.All(x=>!x.ManagedAlive||x.ManagedNativePointer==0),"legacy_stop_audio_releases_own_source_wrapper_and_stream");
        legacy.QueueFree();
    }
}
