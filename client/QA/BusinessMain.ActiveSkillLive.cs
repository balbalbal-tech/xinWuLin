using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.SkillVisual;
using System.Text.Json;
using System.Security.Cryptography;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private string _activeLiveOutput="";
    private readonly List<object> _activeLiveStates=[];
    private readonly List<ActiveSkillEvent> _activeLiveEvents=[];
    private readonly List<object> _activeLiveFrames=[];
    private bool _activeLiveCapture,_activeLiveTimingOnly;
    internal async Task RunActiveSkillLiveAcceptance()
    {
        string pointer=OS.GetEnvironment("ACTIVE_SKILL_PROFILE");_activeLiveOutput=OS.GetEnvironment("ACTIVE_SKILL_OUTPUT");
        if(pointer.Length==0||_activeLiveOutput.Length==0)throw new InvalidOperationException("active_skill_profile_and_output_required");
        Directory.CreateDirectory(_activeLiveOutput);
        Jianxia2.Client.QA.ActiveSkillEnvelopeChecks.Run(_activeLiveOutput);
        using var profile=JsonDocument.Parse(File.ReadAllText(pointer));
        string credentials=profile.RootElement.GetProperty("credentialsFile").GetString()!;
        using var auth=JsonDocument.Parse(File.ReadAllText(credentials));
        string Read(string name)=>auth.RootElement.EnumerateObject().Single(p=>p.Name.Equals(name,StringComparison.OrdinalIgnoreCase)).Value.GetString()!;
        string username=Read("username"),password=Read("password");
        uint character=auth.RootElement.EnumerateObject().Single(p=>p.Name.Equals("characterId",StringComparison.OrdinalIgnoreCase)).Value.GetUInt32();
        bool render=OS.GetEnvironment("ACTIVE_SKILL_RENDER")=="1";
        bool faults=OS.GetEnvironment("ACTIVE_SKILL_FAULT_MODE")=="1";
        bool demoOnly=OS.GetEnvironment("ACTIVE_SKILL_DEMO_ONLY")=="1";
        if(demoOnly&&faults)throw new InvalidOperationException("clean_demo_cannot_enable_fault_mode");
        _activeLiveTimingOnly=OS.GetEnvironment("ACTIVE_SKILL_PERF_ONLY")=="1";
        if(_activeLiveTimingOnly&&(!render||!demoOnly||faults))throw new InvalidOperationException("performance_timing_requires_rendered_clean_demo");
        int unsavedStates=0,visibleUnsavedWarnings=0,recoveredSameEvent=0;ActiveSkillState? priorObserved=null;
        if(render&&DisplayServer.GetName()=="headless")throw new InvalidOperationException("actual_render_display_required");
        var checks=new List<string>();
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks.Add(name);GD.Print("PASS ACTIVE_SKILL_LIVE "+name);}
        async Task Until(Func<bool> ready,string label,double seconds=45)
        {var deadline=DateTime.UtcNow.AddSeconds(seconds);while(!ready()){if(DateTime.UtcNow>deadline)throw new TimeoutException(label);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}}
        async Task Pause(double seconds)=>await ToSignal(GetTree().CreateTimer(seconds),SceneTreeTimer.SignalName.Timeout);
        void Save(string name,object value)=>File.WriteAllText(Path.Combine(_activeLiveOutput,name),JsonSerializer.Serialize(value,new JsonSerializerOptions{WriteIndented=true}));
        ActiveSkillObservedForQa=s=>{if(!s.Saved){unsavedStates++;if(_ui.ActiveSkillUnsavedWarningVisible)visibleUnsavedWarnings++;} if(priorObserved is{Saved:false}&&s.Saved&&s.LastEventId==priorObserved.LastEventId)recoveredSameEvent++;priorObserved=s;_activeLiveStates.Add(new{utc=DateTimeOffset.UtcNow,s.CharacterId,s.Generation,s.Revision,s.PlayerRevision,s.Hp,s.MaxHp,s.Gas,s.MaxGas,s.Saved,s.PendingCastId,s.NextCastSequence,s.LastEventId,s.Target,clip=_adventure.Player?.CurrentClip,targetClip=_adventure.ActiveSkillMonster?.CurrentClip});Save("server-observations.json",_activeLiveStates);};
        ActiveSkillEventObservedForQa=e=>{_activeLiveEvents.Add(e);Save("validated-live-events.json",_activeLiveEvents);};
        async Task Login()
        {
            Authenticate(username,password,false);await Until(()=>_authenticated&&_ui.Page=="characters","real_authentication");
            Send(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});
            await Until(()=>_inAdventure&&_adventure.IsReady&&_adventureMovement is{Moving:false,Saved:true}&&_pendingAdventureMovement is null,"original_scene_ready");
            OpenActiveSkills();await Until(()=>_activeSkillState is not null&&_pendingActiveSkill is null,"real_active_state");
        }
        await Login();
        Check(_activeSkillState is{Enabled:true,IsolatedQaProfile:true,Saved:true,Target.Lifecycle:"alive"},"explicit_mature_isolated_live_profile");
        bool whole=ActiveSkillEnvelope.Whole(_activeSkillState!.CompatibilityPolicy);
        Check(_adventure.ActiveSkillReady&&_adventure.Player?.ModelPath==TrainingAssets.Model,"original_male1_and_monster_in_original_world");
        ActiveSkillMonsterAssets.VerifyLoaded(_adventure.ActiveSkillMonster!);
        Check(_adventure.ActiveSkillMonster!.ResolveSourceSocket("$hit/0") is not null,"real_monster_target_hit_anchor");
        Check(_adventure.ActiveSkillVisual!.ChantCount==0&&_adventure.ActiveSkillVisual.ImpactCount==0,"initial_snapshot_has_no_invented_action");
        if(!faults&&!demoOnly)
        {
        // Close during a real accepted, still-pending cast. Late server damage must
        // reconcile only when reopened, without reviving the retired visual context.
        CastActiveSkill();await Until(()=>_pendingActiveSkill is null&&_activeSkillState!.PendingCastId.Length>0,"close_pending_cast_accepted");
        string closedCast=_activeSkillState!.PendingCastId;
        CloseActiveSkills();
        Check(!_activeSkillOpen&&_activeSkillState is null&&!_adventure.ActiveSkillReady&&!_activeSkillCooldown.Ready,"close_pending_retires_request_and_visual_owner");
        await Pause(.025);
        Check(_activeSkillState is null&&!_adventure.ActiveSkillReady,"closed_page_does_not_reacquire_owner");
        OpenActiveSkills();await Until(()=>_activeSkillState is not null&&_pendingActiveSkill is null,"reopen_real_pending_cast");
        Check(_activeSkillState!.PendingCastId==closedCast&&_adventure.ActiveSkillVisual!.ChantCount==0&&_adventure.ActiveSkillVisual.ImpactCount==0,"pending_reopen_seeds_context_without_historical_chant");
        long resumeCursor=_activeSkillState!.LastEventId;
        await Until(()=>_activeSkillState!.PendingCastId.Length==0,"reopened_cast_real_server_impact");
        var future=_activeLiveEvents.Where(e=>e.EventId>resumeCursor&&e.CastId==closedCast).ToArray();
        Check(_adventure.ActiveSkillVisual!.ImpactCount==future.Count(e=>e.Kind=="Hurt"&&e.StageSkillId==35)&&_adventure.ActiveSkillVisual.HurtCount==future.Count(e=>e.Kind=="Hurt")&&_adventure.ActiveSkillVisual.ChantCount==0,"pending_reopen_new_real_hurt_once_without_chant_replay");
        if(whole)Check(future.Count(e=>e.Kind=="Completed")==1,"whole_reopened_cast_single_live_completion");
        if(!whole)
        {
            Check(_activeSkillCooldown.RemainingMs>0&&!CanSendActiveSkill(ActiveSkillOp.Cast),"resolved_cast_still_cooldown_gated");
            Check(_ui.FindChild("ActiveSkillCast",true,false) is Button{Disabled:true} button&&button.Text.Contains("冷却"),"existing_skill_control_displays_cooldown_and_blocks_click");
            long sequence=_activeSkillState!.NextCastSequence;int eventCount=_activeLiveEvents.Count;
            for(int click=0;click<8;click++)CastActiveSkill();
            Check(_pendingActiveSkill is null&&_activeSkillState.NextCastSequence==sequence&&_activeLiveEvents.Count==eventCount,"cooldown_repeated_clicks_send_no_request_and_no_effect");
        }
        CloseActiveSkills();OpenActiveSkills();await Until(()=>_activeSkillState is not null&&_pendingActiveSkill is null,"reopen_resolved_pending_cast");
        Check(_adventure.ActiveSkillVisual!.AcceptedEventCount==0&&_adventure.ActiveSkillVisual.ImpactCount==0,"resolved_reopen_does_not_replay_cast_or_hurt");
        if(!whole)Check(_activeSkillCooldown.HasSnapshot&&!_activeSkillCooldown.Ready,"reopen_does_not_clear_authoritative_cooldown");
        await Pause(.85);
        }
        Task? captureTask=null;
        if(render){_activeLiveCapture=true;captureTask=CaptureActiveSkillFrames();}
        await Pause(.8);
        int count=0;
        while(_activeSkillState!.Target!.Hp>0&&count++<32)
        {
            long before=_activeSkillState.LastEventId;int hpBefore=_activeSkillState.Target.Hp;
            CastActiveSkill();
            await Until(()=>_pendingActiveSkill is null&&_activeSkillState!.LastEventId>before,"real_server_cast_acceptance");
            await Until(()=>_activeSkillState!.PendingCastId.Length==0,"real_server_resolved_damage");
            Check(_activeLiveEvents.Any(e=>e.Kind=="Cast"&&e.EventId>before),"live_cast_"+count);
            Check(_activeSkillState.Target.Hp<=hpBefore,"authority_hp_nonincreasing_"+count);
            await Pause(1.15); // Capture only pacing; this never changes server timing or HP.
        }
        Check(_activeSkillState!.Target!.Hp==0&&_activeSkillState.Target.Lifecycle=="dead","terminal_server_monster_death");
        Check(_activeLiveEvents.Any(e=>e.Kind=="Hurt")&&_activeLiveEvents.Any(e=>e.Kind=="Death"),"separate_real_damage_hurt_death_events");
        Check(_adventure.ActiveSkillVisual!.ChantCount>0&&_adventure.ActiveSkillVisual.ImpactCount>0&&_adventure.ActiveSkillVisual.DeathCount==1,"original_clips_and_dedicated_vfx_invoked_from_live_events");
        Check(_adventure.ActiveSkillMonster!.CurrentClip=="death","original_monster_death_clip");
        if(faults)
        {
            Check(unsavedStates>=2&&visibleUnsavedWarnings>=2,"real_cast_and_impact_save_failure_visible_warning");
            Check(recoveredSameEvent>=2,"real_save_recovery_preserves_event_cursor");
            if(!whole)Check(_adventure.ActiveSkillVisual!.ChantCount==3&&_adventure.ActiveSkillVisual.ImpactCount==3,"unsaved_live_prefix_plays_once_recovery_never_replays");
        }
        if(demoOnly&&!whole)
        {
            Check(_activeLiveEvents.Count(e=>e.Kind=="Cast")==3&&_activeLiveEvents.Count(e=>e.Kind=="Damage")==3&&_activeLiveEvents.Count(e=>e.Kind=="Hurt")==3&&_activeLiveEvents.Count(e=>e.Kind=="Death")==1,"clean_three_distinct_authoritative_casts_and_hits");
            Check(_adventure.ActiveSkillVisual!.ChantCount==3&&_adventure.ActiveSkillVisual.ImpactCount==3&&_adventure.ActiveSkillVisual.HurtCount==3&&_adventure.ActiveSkillVisual.DeathCount==1,"clean_three_complete_visual_contexts_without_close");
            Check(unsavedStates==0&&_activeSkillState.Saved,"clean_demo_has_no_save_fault_prefix");
        }
        if(whole)
        {
            var wholeEvents=_activeLiveEvents.Where(e=>e.CompatibilityPolicy==ActiveSkillVisualAdapter.WholeContract).ToArray();
            var liveCasts=wholeEvents.Where(e=>e.Kind=="Cast").ToArray();
            Check(liveCasts.All(c=>wholeEvents.Count(e=>e.CastId==c.CastId&&e.Kind=="Completed")==1),"whole_each_observed_cast_completes_once");
            Check(wholeEvents.Where(e=>e.StageSkillId is 177 or 178).All(e=>e.SourcePresentationId==0),"whole_children_never_claim_original_main_presentation");
            Check(wholeEvents.Any(e=>e.Kind=="StageDispatched"&&e.StageSkillId is 177 or 178),"whole_real_child_logical_dispatch_observed");
            Check(wholeEvents.Where(e=>e.Kind=="Damage").All(d=>wholeEvents.Count(e=>e.Kind=="Hurt"&&e.ImpactId==d.ImpactId)==1),"whole_each_real_impact_has_one_matching_hurt");
            if(demoOnly)
                Check(_adventure.ActiveSkillVisual!.ChantCount==liveCasts.Length&&_adventure.ActiveSkillVisual.ImpactCount==wholeEvents.Count(e=>e.Kind=="Hurt"&&e.StageSkillId==35)&&
                    _adventure.ActiveSkillVisual.HurtCount==wholeEvents.Count(e=>e.Kind=="Hurt")&&_adventure.ActiveSkillVisual.DeathCount==1,"whole_live_chants_main_effects_and_shared_child_reactions_match_authority");
        }
        await Pause(.8);
        if(!demoOnly)
        {
        int observations=_activeLiveEvents.Count;
        CloseActiveSkills();OpenActiveSkills();await Until(()=>_activeSkillState is not null&&_pendingActiveSkill is null,"reopen_dead_snapshot");
        Check(_activeSkillState!.Target?.Hp==0&&_adventure.ActiveSkillVisual!.AcceptedEventCount==0&&_activeLiveEvents.Count==observations,"reopen_snapshot_no_historical_replay");
        Check(_adventure.ActiveSkillMonster!.CurrentClip=="death","dead_snapshot_terminal_original_pose");
        await Pause(.4);
        Logout();await Until(()=>!_authenticated&&!_logoutPending,"real_logout");await Login();
        Check(_activeSkillState!.Target?.Hp==0&&_adventure.ActiveSkillVisual!.AcceptedEventCount==0&&_activeLiveEvents.Count==observations,"real_relogin_no_historical_action");
        }
        await Pause(.8);_activeLiveCapture=false;
        if(captureTask is not null)await captureTask;
        Check(!render||_activeLiveFrames.Count>=20,!render?"headless_mode_no_render_assertion":_activeLiveTimingOnly?"actual_rendered_frame_timing_recorded_without_image_readback":"actual_rendered_sequence_recorded");
        Save("live-report.json",new{success=true,checks,renderingTested=render,frameCount=_activeLiveFrames.Count,timingOnly=_activeLiveTimingOnly,imagesCaptured=render&&!_activeLiveTimingOnly,imageCount=_activeLiveTimingOnly?0:_activeLiveFrames.Count,captureTimingMode="wall-clock",demoOnly,faults,unsavedStates,visibleUnsavedWarnings,recoveredSameEvent,casts=_activeLiveEvents.Count(e=>e.Kind=="Cast"),damage=_activeLiveEvents.Count(e=>e.Kind=="Damage"),hurt=_activeLiveEvents.Count(e=>e.Kind=="Hurt"),death=_activeLiveEvents.Count(e=>e.Kind=="Death"),scope=whole?"Real authenticated BusinessMain/GameConnection214x; NEW GS35 seven-level whole cast with logical177/178 stages; child original visuals and ordinary acquisition unbound":"Real authenticated BusinessMain/GameConnection214x in original adventure scene; NEW mature isolated GS35 L1 primary-only compatibility path, ordinary acquisition and GS177/178 incomplete",whole,impactPlacement=_adventure.ActiveSkillVisual?.ImpactPlacement.Id,logicalStages=_activeLiveEvents.Count(e=>e.Kind=="StageDispatched"),completed=_activeLiveEvents.Count(e=>e.Kind=="Completed"),completeOriginalActiveSkills=0,sourceProfile=LuohanSourceHashes.Profile});
        GD.Print("ACTIVE_SKILL_LIVE_COMPLETE "+checks.Count);
    }
    private async Task CaptureActiveSkillFrames()
    {
        string directory=Path.Combine(_activeLiveOutput,"frames");Directory.CreateDirectory(directory);
        var started=DateTime.UtcNow;int index=0;
        while(_activeLiveCapture&&IsInsideTree())
        {
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            DateTimeOffset wallUtc=DateTimeOffset.UtcNow;
            double seconds=(wallUtc.UtcDateTime-started).TotalSeconds;
            string? name=null,pixelSha256=null;
            if(!_activeLiveTimingOnly)
            {
                using var image=GetViewport().GetTexture().GetImage();name=$"{index:D6}.png";
                if(image.SavePng(Path.Combine(directory,name))!=Error.Ok)throw new IOException("active_frame_save_failed");
                pixelSha256=Convert.ToHexString(SHA256.HashData(image.GetData())).ToLowerInvariant();
            }
            // Timing-only mode observes real rendered frames without image readback,
            // PNG writes or pixel hashes. Server authority and wall-clock timing are unchanged.
            _activeLiveFrames.Add(new{file=name,frameIndex=index++,seconds,wallSeconds=seconds,wallUtc,timingOnly=_activeLiveTimingOnly,imagesCaptured=!_activeLiveTimingOnly,playerClip=_adventure.Player?.CurrentClip,targetClip=_adventure.ActiveSkillMonster?.CurrentClip,impacts=_adventure.ActiveSkillVisual?.ImpactCount,eventId=_activeSkillState?.LastEventId,pixelSha256});
            File.WriteAllText(Path.Combine(_activeLiveOutput,"frame-times.json"),JsonSerializer.Serialize(_activeLiveFrames));
        }
    }
    internal void WriteActiveSkillLiveFailure(Exception error)
    {
        _activeLiveCapture=false;if(_activeLiveOutput.Length==0)return;
        File.WriteAllText(Path.Combine(_activeLiveOutput,"live-report.json"),JsonSerializer.Serialize(new{success=false,error=error.ToString(),frames=_activeLiveFrames.Count,events=_activeLiveEvents.Count,timingOnly=_activeLiveTimingOnly,imagesCaptured=!_activeLiveTimingOnly&&_activeLiveFrames.Count>0,captureTimingMode="wall-clock",completeOriginalActiveSkills=0},new JsonSerializerOptions{WriteIndented=true}));
    }
}
