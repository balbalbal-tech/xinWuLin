using Godot;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Wenshu;
using Jianxia2.Client.World;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Complete synthetic Saved records through the real AdventureView and production
// adapter. Real original actors/assets; no Host, damage formula, or real map load.
public partial class WenshuSavedAdapterProbe : Node3D
{
    private readonly List<string> _checks=[];
    private readonly List<Node> _owned=[];
    private int _nonce;
    private string _output="";
    private void Check(bool value,string label)
    { if(!value)throw new InvalidOperationException(label);_checks.Add(label);GD.Print("PASS WENSHU_SAVED_ADAPTER "+label); }
    private async Task Frames(int count=3)
    {for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private static IEnumerable<Node> Descendants(Node n)
    {yield return n;foreach(Node child in n.GetChildren())foreach(var nested in Descendants(child))yield return nested;}
    private static CombatTestState Baseline()=>WenshuReceiptFixture.baseline with{MaxMana=100,Stamina=100,MaxStamina=100};
    private static CombatTestReply Read(CombatTestState state)=>new()
    {RequestId=new string('a',32),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=state};
    private (CombatTestActionRequest Request,CombatTestReply Reply) Cast(CombatTestState before,AdventureMovementState movement,
        long targetId=105001,bool miss=false,bool lethal=false,bool playerDeath=false,int skillId=39)
    {
        var old=before.Combat!;var target=old.Monsters.Single(x=>x.EntityId==targetId);string nonce=(++_nonce).ToString("x32");
        var command=new CombatTestActionRequest{RequestId=nonce,OperationId=nonce,Action="cast-skill",Generation=before.Generation,
            ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision,ExpectedTestRevision=before.Revision,
            MovementSession=movement.Session,CombatEpoch=old.Epoch,SkillId=skillId,SkillLevel=1,TargetId=targetId,TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision};
        int hp=lethal?0:miss?target.Hp:target.Hp-25,player=playerDeath?0:before.Hp,mana=before.Mana-1;
        var events=new List<CombatTestCombatEvent>();
        void Event(string kind,int damage,int hpBefore,int hpAfter,int playerBefore,int playerAfter)=>events.Add(new(old.LastEventId+events.Count+1,nonce,kind,skillId,1,targetId,target.Generation,damage,hpBefore,hpAfter,playerBefore,playerAfter,before.Mana,mana,old.ServerTimeMs+1000));
        Event("Cast",0,target.Hp,target.Hp,before.Hp,before.Hp);Event(miss?"Miss":"Damage",miss?0:target.Hp-hp,target.Hp,hp,before.Hp,before.Hp);
        if(!miss)Event("Hurt",0,hp,hp,before.Hp,before.Hp);if(lethal)Event("Death",0,0,0,before.Hp,before.Hp);
        else if(playerDeath)Event("PlayerDeath",before.Hp,hp,hp,before.Hp,0);
        Event("Completed",0,hp,hp,player,player);
        var state=before with{ActorRevision=before.ActorRevision+1,PlayerRevision=before.PlayerRevision+1,Revision=before.Revision+1,Hp=player,Mana=mana,
            Combat=old with{ServerTimeMs=old.ServerTimeMs+1000,Events=events,LastEventId=events[^1].EventId,
                Monsters=old.Monsters.Select(x=>x.EntityId==targetId?x with{Revision=x.Revision+1,Hp=hp,Lifecycle=hp==0?"dead":"alive"}:x).ToArray()}};
        return(command,new(){RequestId=nonce,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=state});
    }
    private AdventureView View(AdventureMovementState movement,string map)
    {var v=new AdventureView();AddChild(v);_owned.Add(v);v.QaBeginCombatVisual(movement,1,map);return v;}
    public override async void _Ready()
    {
        CombatTestRuntimeProducer.Evidence? producer=null;bool passed=false;string? error=null;var cleanupErrors=new List<string>();
        try
        {
            producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);
            _output=OS.GetEnvironment("JIANXIA_WENSHU_SAVED_ADAPTER_OUTPUT");
            if(string.IsNullOrWhiteSpace(_output))throw new InvalidDataException("explicit_output_required");Directory.CreateDirectory(_output);
            var order=new SourceRenderOrder();AddChild(order);_owned.Add(order);
            var profile=AdventureMapProfiles.CombatTest;
            var movement=new AdventureMovementState{CharacterId=10,CharacterGeneration=1,Session="movement",GsMap=105,ClientMap=10008,
                PolicyId=profile.Policy,PolicyVersion=profile.Version,NavigationSha256=profile.NavigationHash,Position=new(-.6f,0,0),Speed=4,Saved=true};
            const string map="wenshu-adapter-map";var view=View(movement,map);long epoch=view.LoadEpoch;
            var history=Cast(Baseline(),movement);var state=history.Reply.State!;
            Check(view.QaCombatVisualReply(Read(state),null,movement,1,map,epoch),"historical39_snapshot_applies_canonical_state");
            Check(view.QaVisualAdapter is null&&view.QaVisualWatermark==state.Combat!.LastEventId,"historical39_cannot_create_adapter_or_replay");
            Check(view.Player is{NativePresentation:true,SourceMeshCount:4}&&view.QaVisualTarget(105001).ModelPath==NoviceHuntingAssets.Model,"actual_original_male1011_and_white_rabbit");
            var hit=Cast(state,movement);
            Check(!view.QaCombatVisualReply(hit.Reply,hit.Request,movement,1,map,epoch+1),"wrong_view39_rejected_before_adapter");
            Check(view.QaCombatVisualReply(hit.Reply,hit.Request,movement,1,map,epoch),"current_saved39_applies_through_production_view");
            var adapter=view.QaVisualAdapter??throw new InvalidOperationException(view.CombatTestVisualDiagnostic);var caster=view.Player!;var target=view.QaVisualTarget(105001);
            Check(view.LastCombatTestVisualResult is{CastPlayed:true,ImpactPlayed:true,TargetReactionPlayed:true,TargetDeathPlayed:false},"production_adapter39_dispatches_chant_impact_and_hurt");
            Check(adapter.ChantCount==1&&adapter.ImpactCount==1&&adapter.HurtCount==1&&adapter.HitSoundCount==0&&adapter.ActiveVisualCount==2,"one39_chant_and_impact_without_borrowed_sound");
            var sampler=Descendants(caster).OfType<WenshuSourceAnimation>().Single(x=>!x.Finished);var effect=Descendants(target).OfType<WenshuMeshImpact>().Single(x=>!x.Finished);
            Check(sampler.BoundTrackCount==123&&caster.CurrentClip==WenshuSourceData.ClipName&&target.CurrentClip=="hurt","actual39_source_tracks_and_original_hurt_clip");
            adapter.Advance(.06);
            Check(effect.VisibleCount==4&&ReferenceEquals(effect.GetParent(),target.ResolveSourceSocket("$hit/1")),"actual39_four_layer_mesh_effect_at_raw_hit1");
            state=hit.Reply.State!;
            Check(view.QaVisualLabel(105001).Contains("50/100"),"canonical_hp_updates_without_waiting_for_animation");
            var result=view.LastCombatTestVisualResult!;
            var stale=adapter.Play(result.Receipt with{TargetGeneration=2},caster,1,target,1);
            Check(!stale.CastPlayed&&!stale.ImpactPlayed&&adapter.ChantCount==1,"production_adapter_rejects_stale_target_generation");
            view.QaCombatVisualReply(Read(state),null,movement,1,map,epoch);
            view.QaCombatVisualReply(hit.Reply with{WasReplay=true},hit.Request,movement,1,map,epoch);
            Check(adapter.ChantCount==1&&adapter.ImpactCount==1&&view.QaVisualWatermark==state.Combat!.LastEventId,"poll_and_replay_never_repeat39_presentation");
            adapter.Advance(.44);caster.UpdateState(caster.Position,false,false,true);
            Check(!sampler.Finished&&caster.CurrentClip==WenshuSourceData.ClipName,"39_hold_survives_locomotion_after_last_source_key");
            adapter.Advance(.5);await Frames();
            Check(sampler.Finished&&caster.CurrentClip=="idle"&&adapter.ActiveVisualCount==1,"39_chant_stops_at_conservative_source_stop_time");
            adapter.Advance(.5);await Frames();
            Check(effect.Finished&&adapter.ActiveVisualCount==0,"39_confirmed_impact_retires_at_one_point5");
            var missed=Cast(state,movement,miss:true);view.QaCombatVisualReply(missed.Reply,missed.Request,movement,1,map,epoch);state=missed.Reply.State!;
            Check(view.LastCombatTestVisualResult is{CastPlayed:true,ImpactPlayed:false,TargetReactionPlayed:false}&&adapter.ChantCount==2&&adapter.ImpactCount==1,"saved39_miss_is_chant_only_once");
            adapter.Advance(2);await Frames();
            Check(adapter.ActiveVisualCount==0&&adapter.ImpactCount==1,"miss_has_no_deferred_impact");
            // The view retains its real actors and receipt watermark while an
            // adapter node retires. The next real adapter restarts local ordinal1.
            var oldAdapter=adapter;long oldLease=Descendants(adapter).OfType<WenshuUnityVisuals>().Single().AnimationLeaseForInspection;
            adapter.Invalidate();adapter.QueueFree();await Frames();
            Check(!GodotObject.IsInstanceValid(oldAdapter)&&GodotObject.IsInstanceValid(caster),"adapter_retirement_preserves_same_native_actor_instance");
            var lethal=Cast(state,movement,lethal:true);view.QaCombatVisualReply(lethal.Reply,lethal.Request,movement,1,map,epoch);state=lethal.Reply.State!;
            adapter=view.QaVisualAdapter??throw new InvalidOperationException(view.CombatTestVisualDiagnostic);
            var freshModule=Descendants(adapter).OfType<WenshuUnityVisuals>().Single();
            Check(!ReferenceEquals(adapter,oldAdapter)&&freshModule.LogicalOwner==1&&freshModule.AnimationLeaseForInspection>oldLease,"replacement_production_adapter_ordinal1_gets_new_actor_lease");
            sampler.Stop();sampler.Advance(.1);
            Check(caster.CurrentClip==WenshuSourceData.ClipName&&freshModule.AnimationForInspection is{Finished:false},"old_adapter_sampler_cannot_override_new_adapter39");
            Check(view.LastCombatTestVisualResult is{CastPlayed:true,ImpactPlayed:true,TargetReactionPlayed:false,TargetDeathPlayed:true}&&target.Dead&&target.CurrentClip=="death","same_saved39_original_death_without_overwritten_hurt");
            var anim=Descendants(target).OfType<AnimationPlayer>().Single();
            Check(anim.IsPlaying()&&anim.CurrentAnimationPosition<.01,"canonical_apply_does_not_seek_over_new_death_transition");
            var retired=adapter;view.QaClearCombatVisual();await Frames();
            Check(!GodotObject.IsInstanceValid(retired)&&!GodotObject.IsInstanceValid(caster),"view_retirement_frees39_adapter_and_caster");
            Check(!view.QaCombatVisualReply(lethal.Reply,lethal.Request,movement,1,map,epoch)&&view.QaVisualAdapter is null,"late_saved39_old_view_cannot_recreate_nodes");

            // Four current map targets have no admitted39 impact. Their canonical
            // HP still changes immediately; only the original caster clip plays.
            var other=View(movement,map);epoch=other.LoadEpoch;state=Baseline();other.QaCombatVisualReply(Read(state),null,movement,1,map,epoch);
            foreach(long id in new long[]{105002,105003,105004,105005})
            {
                var op=Cast(state,movement,id);other.QaCombatVisualReply(op.Reply,op.Request,movement,1,map,epoch);state=op.Reply.State!;
                Check(other.LastCombatTestVisualResult is{CastPlayed:true,ImpactPlayed:false,Coverage:"original_cast_only_target_impact_unbound"},"target"+id+"_39_cast_only_without_fake_impact");
                Check(other.QaVisualLabel(id).Contains("75/100")&&other.QaVisualAdapter!.ImpactCount==0,"target"+id+"_canonical_hp_without_unbound_effect");
                other.QaVisualAdapter!.Advance(2);await Frames();
            }
            Check(CombatTestVisualAdapter.Coverage(39,TrainingAssets.Model,"res://assets/characters/monster_10001.gltf")=="original_cast_only_target_impact_unbound","39_does_not_inherit35_36_target10001_allowlist");
            other.QaClearCombatVisual();await Frames();

            // A later 35 cast advances the adapter's global ordinal. Its earlier
            // 39 impact must still retire with the saved39 ordinal and exact target.
            var mixed=View(movement,map);epoch=mixed.LoadEpoch;state=Baseline();mixed.QaCombatVisualReply(Read(state),null,movement,1,map,epoch);
            var mixed39=Cast(state,movement);mixed.QaCombatVisualReply(mixed39.Reply,mixed39.Request,movement,1,map,epoch);state=mixed39.Reply.State!;
            var mixedAdapter=mixed.QaVisualAdapter!;var mixedModule=Descendants(mixedAdapter).OfType<WenshuUnityVisuals>().Single();
            var mixedEffect=Descendants(mixed.QaVisualTarget(105001)).OfType<WenshuMeshImpact>().Single(x=>!x.Finished);
            Check(mixed.LastCombatTestVisualResult is{CastPlayed:true,ImpactPlayed:true}&&mixedModule.LogicalOwner==1&&mixedModule.ActiveNodeCount==2,"mixed_path_starts_actual39_at_saved_ordinal1");
            mixedAdapter.RetireTarget(105001,2);
            Check(mixedModule.ActiveNodeCount==2&&!mixedEffect.Finished,"wrong_generation_retire_preserves_current39_chant_and_impact");
            var mixed35=Cast(state,movement,105002,miss:true,skillId:35);mixed.QaCombatVisualReply(mixed35.Reply,mixed35.Request,movement,1,map,epoch);
            Check(mixed.LastCombatTestVisualResult is{CastPlayed:true,ImpactPlayed:false}&&mixedAdapter.ChantCount==2&&mixedAdapter.ImpactCount==1&&mixedAdapter.HitSoundCount==0,"later35_miss_uses_real_adapter_without_borrowed_impact_or_sound");
            mixedAdapter.Advance(.01);
            Check(mixedModule.LogicalOwner==1&&mixedModule.ActiveNodeCount==1&&!mixedEffect.Finished,"later35_ordinal_does_not_replace_saved39_impact_owner");
            mixedAdapter.RetireTarget(105001,1);await Frames();
            Check(mixedModule.ActiveNodeCount==0&&mixedEffect.Finished&&Descendants(mixed.Player!).OfType<LuohanSourceAnimation>().Any(x=>!x.Finished),"exact_target_retire_clears_old39_and_preserves_later35_chant");
            mixed.QaClearCombatVisual();await Frames();

            var dying=View(movement,map);epoch=dying.LoadEpoch;state=Baseline();dying.QaCombatVisualReply(Read(state),null,movement,1,map,epoch);
            var death=Cast(state,movement,playerDeath:true);dying.QaCombatVisualReply(death.Reply,death.Request,movement,1,map,epoch);state=death.Reply.State!;
            var deathAdapter=dying.QaVisualAdapter!;var player=dying.Player!;
            Check(dying.LastCombatTestVisualResult is{CastPlayed:true,ImpactPlayed:true,CasterCastRetired:true}&&deathAdapter.CasterDeathRetireCount==1,"saved_playerdeath_retires_only_matching39_chant");
            Check(!player.Dead&&!Descendants(player).OfType<WenshuSourceAnimation>().Any(x=>!x.Finished)&&deathAdapter.ActiveVisualCount==1,"retired_chant_preserves_same_receipt_confirmed_impact");
            dying.ApplyWorld(new AdventureWorldState{CharacterId=10,CharacterGeneration=1,Sequence=1,Saved=true,GsMap=105,ClientMap=10008,
                PolicyId=movement.PolicyId,PolicyVersion=movement.PolicyVersion,NavigationSha256=movement.NavigationSha256,Movement=movement,
                CombatTestPolicy=CombatTestContract.Policy,Self=new(){CharacterId=10,CharacterGeneration=1,AppearanceId=1011,Gender="male",Revision=state.PlayerRevision,Hp=0,MaxHp=100}});
            deathAdapter.Advance(.06);
            Check(player.Dead&&player.CurrentClip=="death"&&deathAdapter.ActiveVisualCount==1,"real_world_snapshot_owns_death_and_keeps_target_impact");
            deathAdapter.RetireTarget(105001,1);await Frames();
            Check(deathAdapter.ActiveVisualCount==0,"target_retirement_clears_exact39_impact_owner");
            dying.QaClearCombatVisual();await Frames();
            Check(!GodotObject.IsInstanceValid(deathAdapter),"full_retirement_after_playerdeath_frees_adapter");
            var layer=new CanvasLayer();AddChild(layer);_owned.Add(layer);
            var ui=new SkillUiFixture();layer.AddChild(ui);await Frames();
            var skill39=new CombatTestSkillView(39,"文殊出云腿",1,4,1,9,true,"","拳套",MaximumExecutableLevel:1,WeaponRequirementMask:1);
            Check(ui.ObserveCombatTestSkills(new CombatTestSkillBookSnapshot(7,1,1,"wenshu-detail",true,0,[skill39])),"39_ui_accepts_exact_authoritative_skill_identity");
            ui.ShowCombatTestSkills();await Frames();
            var detail=ui.SkillUiProbePanel.At<Label>("SkillForm/$Center/$jiBenPage?/$Tips/$infoTable/$SpellDetail");
            Check(detail is not null&&detail.IsVisibleInTree()&&detail.GetParent().GetMeta("unity_file_id").AsString()=="1125240104111538"&&
                detail.Text.Contains("男1011原动作；白兔10025原四层受击")&&detail.Text.Contains("NEW粒子调度/随机/旋转/mip兼容")&&
                detail.Text.Contains("源StopTime1秒保留尾帧")&&detail.Text.Contains("未接原音效、连招与多击机制")&&
                !detail.Text.Contains("当前技能原动作/特效尚未绑定"),"39_real_retained_detail_states_exact_scope_and_compatibility_limits");
            passed=true;
        }
        catch(Exception e)
        {
            error=e.ToString();
            if(_output.Length>0)File.WriteAllText(Path.Combine(_output,"first-failure.json"),JsonSerializer.Serialize(new{error,checks=_checks.Count}));
        }
        finally
        {
            try
            {
                foreach(var v in _owned.OfType<AdventureView>())if(GodotObject.IsInstanceValid(v))v.QaClearCombatVisual();
                foreach(var n in _owned)if(GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion())n.QueueFree();
                await Frames();Check(_owned.All(n=>!GodotObject.IsInstanceValid(n)),"all_owned_native_roots_freed_before_result");
            }
            catch(Exception e){passed=false;cleanupErrors.Add(e.ToString());error??="cleanup:"+e;}
            var result=new{passed,error,cleanupErrors,checks=_checks.Count,assertions=_checks,producer,
                scope="synthetic-Saved-records-through-production-AdventureView-receipt-and-adapter39",productionAdapterExercised=true,
                realHost=false,realMapLoaded=false,screenRenderedPixels=false,naturalWallClockObserved=false,audibleSoundVerified=false};
            string json=JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true});
            if(_output.Length>0)File.WriteAllText(Path.Combine(_output,"result.json"),json);
            GD.Print(json);if(!passed)GD.Print("FAIL WENSHU_SAVED_ADAPTER "+error);GetTree().Quit(passed?0:1);
        }
    }
}
