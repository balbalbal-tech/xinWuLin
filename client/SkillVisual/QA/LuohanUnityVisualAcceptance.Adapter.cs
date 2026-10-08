using Godot;
using Jianxia2.Client.World;
using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.QA;

public partial class LuohanUnityVisualAcceptance
{
    // Component-only synthetic ingress assertions. These are explicitly not a real server pass.
    private async Task VerifyActiveAdapter(Func<uint, Vector3, SourceModelLoader?, ActorView> create,
        Action<bool, string> check, Func<Task> frame)
    {
        var screenshots = new List<object>();
        async Task Capture(string name)
        {
            if (OS.GetEnvironment("LUOHAN_VISUAL_RENDER") != "1") return;
            await frame(); await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var pixels = GetViewport().GetTexture().GetImage();
            string path = Path.Combine(OS.GetEnvironment("LUOHAN_VISUAL_QA_OUTPUT"), name + ".png");
            check(pixels.SavePng(path) == Error.Ok, "adapter_render_" + name);
            screenshots.Add(new { name, width = pixels.GetWidth(), height = pixels.GetHeight(), pixelSha256 = Convert.ToHexString(SHA256.HashData(pixels.GetData())).ToLowerInvariant() });
        }
        var caster = create(400, new Vector3(-.7f, 0, 0), null);
        ActiveSkillMonsterAssets.Verify();
        var target = new ActorView(); AddChild(target);
        target.Initialize(401, "", ActiveSkillMonsterAssets.Model, Colors.White, true);
        target.UpdateState(new Vector3(.7f, 0, 0), false, false, true);
        ActiveSkillMonsterAssets.VerifyLoaded(target);
        check(target.SourceMeshCount == 3, "adapter_actual_original_monster_body_and_two_claws");
        var adapter = new ActiveSkillVisualAdapter { AutomaticAdvance = false }; AddChild(adapter);
        var fence = new SkillVisualFence(400, 1, 12);
        var casterKey = new SkillVisualActor(400, 3); var targetKey = new SkillVisualActor(401, 8);
        ActiveSkillVisualEvent Event(long id, ActiveSkillVisualPhase phase, string cast = "component-cast-one") =>
            new(fence, cast, id, 35, 35, 11069, ActiveSkillVisualAdapter.Contract, casterKey, targetKey, phase);
        check(adapter.Activate(fence), "adapter_context_activated");
        check(!adapter.Apply(Event(1, ActiveSkillVisualPhase.CastAccepted)), "adapter_rejects_missing_actor_binding");
        check(adapter.BindActor(casterKey, caster) && adapter.BindActor(targetKey, target), "adapter_binds_exact_generations");
        check(!adapter.Apply(Event(1, ActiveSkillVisualPhase.DamageApplied)), "adapter_damage_without_live_cast_rejected");
        check(!adapter.Apply(Event(1, ActiveSkillVisualPhase.TargetHurt)), "adapter_hurt_without_damage_rejected");
        check(!adapter.Apply(Event(1, ActiveSkillVisualPhase.TargetDied)), "adapter_death_without_damage_rejected");
        check(!adapter.Apply(Event(1, ActiveSkillVisualPhase.CastAccepted) with { StageSkillId = 177 }), "adapter_never_replays_source_chant_for_child177");
        check(!adapter.Apply(Event(1, ActiveSkillVisualPhase.CastAccepted) with { UnityPresentationId = 11046 }), "adapter_source_id_mismatch_rejected");
        check(!adapter.Apply(Event(1, ActiveSkillVisualPhase.CastAccepted) with { CompatibilityContract = "native-identical" }), "adapter_false_native_equivalence_rejected");
        check(adapter.Apply(Event(1, ActiveSkillVisualPhase.CastAccepted)), "adapter_live_cast_plays_original_chant");
        check(caster.CurrentClip == LuohanSourceData.ClipName && adapter.ChantCount == 1 && adapter.ImpactCount == 0,
            "adapter_cast_receipt_has_no_hit_effect");
        check(!adapter.Apply(Event(1, ActiveSkillVisualPhase.CastAccepted)), "adapter_duplicate_cast_event_no_restart");
        check(!adapter.Apply(Event(2, ActiveSkillVisualPhase.CastAccepted)), "adapter_same_cast_new_event_no_restart");
        check(!adapter.Apply(Event(2, ActiveSkillVisualPhase.TargetHurt)), "adapter_later_hurt_still_needs_damage");
        adapter.Advance(.2);
        check(adapter.ImpactCount == 0 && target.CurrentClip == "idle", "adapter_timer_never_invents_hit_or_hurt");
        await Capture("component-original-active-chant-monster");
        check(adapter.Apply(Event(2, ActiveSkillVisualPhase.DamageApplied)), "adapter_committed_damage_marker_accepted");
        check(adapter.ImpactCount == 0 && adapter.HurtCount == 0, "adapter_damage_is_not_second_hit_or_local_vfx");
        check(!adapter.Apply(Event(2, ActiveSkillVisualPhase.DamageApplied)), "adapter_duplicate_damage_rejected");
        check(!adapter.Apply(Event(3, ActiveSkillVisualPhase.TargetHurt) with { Target = new SkillVisualActor(401, 9) }),
            "adapter_stale_target_generation_hurt_rejected");
        check(adapter.Apply(Event(3, ActiveSkillVisualPhase.TargetHurt)), "adapter_distinct_hurt_plays_source_impact");
        check(adapter.ImpactCount == 1 && adapter.HurtCount == 1 && target.CurrentClip == "hurt",
            "adapter_actual_hurt_clip_and_mesh_effect");
        check(Descendants(target).OfType<LuohanMeshImpact>().Single().GetParent() == target.ResolveSourceSocket("$hit/0"),
            "adapter_effect_uses_real_target_source_anchor");
        adapter.Advance(.1);
        var observedEffect=Descendants(target).OfType<LuohanMeshImpact>().Single();
        var observedSocket=target.ResolveSourceSocket("$hit/0")!;
        var originalProfile=LuohanSourceData.Load();
        var points=originalProfile.Vertices;
        var meshCenter=new Vector3((points.Min(v=>v.X)+points.Max(v=>v.X))*.5f,(points.Min(v=>v.Y)+points.Max(v=>v.Y))*.5f,(points.Min(v=>v.Z)+points.Max(v=>v.Z))*.5f);
        float[] V(Vector3 value)=>new[]{value.X,value.Y,value.Z};
        var geometry=Descendants(observedEffect).OfType<MeshInstance3D>().Where(m=>m.Visible).Select(m=>new{
            emitter=m.GetParent().Name.ToString(),anchorWorld=V(observedSocket.GlobalPosition),effectOrigin=V(observedEffect.GlobalPosition),
            effectBasisX=V(observedEffect.GlobalBasis.X),effectBasisY=V(observedEffect.GlobalBasis.Y),effectBasisZ=V(observedEffect.GlobalBasis.Z),
            sourceMeshAabbCenterReflected=V(meshCenter),emitterLocal=V(((Node3D)m.GetParent()).Position),emitterWorld=V(((Node3D)m.GetParent()).GlobalPosition),
            actualMeshOrigin=V(m.GlobalPosition),actualMeshWorldAabbCenter=V(m.GlobalTransform*meshCenter),
            expectedEmitterFromIdentityRoot=V(observedSocket.GlobalPosition+observedEffect.GlobalBasis*((Node3D)m.GetParent()).Position),
            actualEmitterError=(((Node3D)m.GetParent()).GlobalPosition-(observedSocket.GlobalPosition+observedEffect.GlobalBasis*((Node3D)m.GetParent()).Position)).Length()
        }).ToArray();
        check(geometry.All(g=>g.actualEmitterError<1e-5),"source_offset_no_double_projection_transform");
        File.WriteAllText(Path.Combine(OS.GetEnvironment("LUOHAN_VISUAL_QA_OUTPUT"),"original-impact-anchor-geometry.json"),JsonSerializer.Serialize(new{sourcePrefab="sfx_sl_skr3003_hit",socket="$hit/0",sourceRule="HealthComponent resets exact socket and instantiated effect world rotation to identity; original child emitter positions retained",sourceFirstLayerPosition=new[]{.7100001,.37,.050000012},unityZReflection=true,geometry},new JsonSerializerOptions{WriteIndented=true}));
        await Capture("component-original-active-hurt-monster");
        check(!adapter.Apply(Event(3, ActiveSkillVisualPhase.TargetHurt)) && adapter.ImpactCount == 1,
            "adapter_duplicate_hurt_no_second_effect");
        check(!adapter.Apply(Event(4, ActiveSkillVisualPhase.TargetHurt)), "adapter_second_hurt_needs_new_damage");
        check(!adapter.Apply(Event(4, ActiveSkillVisualPhase.DamageApplied)), "adapter_primary_cast_never_gets_second_damage_pair");
        check(adapter.Apply(Event(4, ActiveSkillVisualPhase.TargetDied)), "adapter_distinct_confirmed_death");
        check(target.Dead && target.CurrentClip == "death" && adapter.DeathCount == 1,
            "adapter_original_death_not_rotated_proxy");
        Descendants(target).OfType<AnimationPlayer>().Single().Advance(.3);
        adapter.Advance(.3);
        await Capture("component-original-active-death-monster");
        check(!adapter.Apply(Event(5, ActiveSkillVisualPhase.DamageApplied)), "adapter_damage_after_death_rejected");
        target.UpdateState(target.Position, false, false);
        check(adapter.Apply(Event(6, ActiveSkillVisualPhase.CastAccepted, "component-cast-two")), "adapter_new_cast_accepted");
        adapter.CancelCast("component-cast-two");
        check(!adapter.Apply(Event(7, ActiveSkillVisualPhase.DamageApplied, "component-cast-two")), "adapter_cancel_blocks_late_damage");
        check(!adapter.BindActor(new SkillVisualActor(401, 9), target), "adapter_generation_replacement_needs_retirement");
        adapter.RetireActor(targetKey);
        check(adapter.BindActor(new SkillVisualActor(401, 9), target), "adapter_replacement_after_retirement");
        check(!adapter.Apply(Event(8, ActiveSkillVisualPhase.CastAccepted, "component-cast-three")), "adapter_old_generation_does_not_rebind");
        adapter.Invalidate();
        check(adapter.ActiveVisualCount == 0 && !adapter.Activate(fence), "adapter_invalidation_retires_old_selection_epoch");
        check(adapter.Activate(fence with { SelectionEpoch = 2 }), "adapter_new_epoch_can_activate");
        check(!adapter.Apply(Event(9, ActiveSkillVisualPhase.CastAccepted, "component-cast-four")), "adapter_prior_selection_receipt_rejected");
        File.WriteAllText(Path.Combine(OS.GetEnvironment("LUOHAN_VISUAL_QA_OUTPUT"), "active-adapter-render-captures.json"), JsonSerializer.Serialize(new { source = "original player1011 + original monster10001", scope = "component synthetic ingress only, not real-server acceptance or video", renderingTested = screenshots.Count > 0, screenshots }, new JsonSerializerOptions { WriteIndented = true }));
        var resumedFence=fence with { SelectionEpoch=2 };
        var resumedTarget=new SkillVisualActor(401,9);
        check(adapter.BindActor(casterKey,caster)&&adapter.BindActor(resumedTarget,target),"adapter_resume_actual_actor_bindings");
        var pending=Event(20,ActiveSkillVisualPhase.CastAccepted,"pending-from-server-snapshot") with { Fence=resumedFence,Target=resumedTarget };
        int chantsBefore=adapter.ChantCount;int impactsBefore=adapter.ImpactCount;
        check(adapter.SeedPendingCast(pending)&&adapter.ChantCount==chantsBefore,"adapter_pending_snapshot_context_no_chant_replay");
        check(adapter.Apply(pending with{EventId=21,Phase=ActiveSkillVisualPhase.DamageApplied})&&adapter.Apply(pending with{EventId=22,Phase=ActiveSkillVisualPhase.TargetHurt}),"adapter_future_real_pending_impact_is_not_swallowed");
        check(adapter.ImpactCount==impactsBefore+1&&!adapter.Apply(pending with{EventId=22,Phase=ActiveSkillVisualPhase.TargetHurt}),"adapter_resumed_hurt_exactly_once");
        VerifyWholeActiveAdapter(adapter,caster,target,check);
        VerifyFixedImpactPlacement(target,check);
        adapter.QueueFree(); caster.QueueFree(); target.QueueFree(); await frame();
    }
}
