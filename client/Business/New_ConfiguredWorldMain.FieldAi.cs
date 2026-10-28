using Godot;
using Jianxia2.Client.Business.FieldAi;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

public partial class NewConfiguredWorldMain
{
    private readonly NewFieldAiPresentationState fieldAi=new();
    private NewFieldAiClientScope? fieldAiScope;
    private readonly Dictionary<uint,ActorView> fieldAiActors=new();
    private long fieldAiServerGeneration;
    private double fieldAiPollAt=-1;
    private Label? fieldAiNotice;
    private const string FieldAiNotice="NEW map3实验 · 当前测试未启用受伤\n怪物不扣玩家HP；玩家可反打移动怪；跨图禁用";
    private void CreateFieldAiNotice(CanvasLayer canvas,Theme? theme)
    {
        fieldAiNotice=new Label{Name="NewFieldAiExperimentNotice",Text=FieldAiNotice,Position=new Vector2(12,52),Theme=theme,Visible=false,MouseFilter=Control.MouseFilterEnum.Ignore};canvas.AddChild(fieldAiNotice);
    }
    private void UpdateFieldAiNotice()
    {
        bool enabled=options?.FieldAiEnabled==true;if(fieldAiNotice is not null)fieldAiNotice.Visible=enabled;
        if(fieldAiNotice is not null)fieldAiNotice.Text=PlayerHealthEnabled?"NEW map3实验 · 会话生命100 / 接触伤害10（非原版）\n死亡须显式复活；重连满血/不扣经验物品是NEW规则":FieldAiNotice;
        if(options?.FieldAiV4Enabled==true)worldMap?.SetExperimentalMapScope(AllowedFieldMapIds,FieldPortalTravelAllowed,ActiveFieldMapRestrictionNotice);else worldMap?.SetExperimentalMapLock(enabled?ActiveFieldMapId:null,enabled?ActiveFieldMapRestrictionNotice:"");
        if(options?.FieldAiV2Enabled==true&&fieldAiNotice is not null)fieldAiNotice.Text=$"NEW map3多原型实验 · 配置{fieldAiV2Policy?.Actors.Count??0}个原身份\n1184使用无赖占位动作，非原版模型/技能；完整分页后才显示\n"+(PlayerHealthEnabled?"会话生命100 / 接触伤害10（非原版）；死亡须显式复活":"当前测试未启用受伤；怪物不扣玩家HP");
        if(options?.FieldAiV3Enabled==true&&fieldAiNotice is not null)fieldAiNotice.Text="NEW map3全身份实验 · 164来源 / 156可追击 / 8静态木桩\n除已验证无赖外使用明确占位模型；木桩无攻击，腐尸源配置不重生\n"+(PlayerHealthEnabled?"会话生命100 / 接触伤害10（非原版）；死亡须显式复活":"当前测试未启用受伤；怪物不扣玩家HP");
        if(options?.FieldAiV4Enabled==true&&fieldAiNotice is not null){var member=fieldAiV4Policy;fieldAiNotice.Text=(member is null?"NEW 配置野外实验 · 等待当前地图准入":$"NEW map{member.MapId} · {member.Actors.Count}来源 / {member.DynamicActors}可追击 / {member.StaticActors}静态 / {NewConfiguredMapScopedFieldPresentation.PartsFor(member.Actors.Count)}片完整发布")+"\n按已验证资源或明确占位展示；非原GS AI/技能\n"+ActiveFieldMapRestrictionNotice;}

    }
    private double FieldAiNow=>combatClock.GetTimestamp()*1000d/combatClock.TimestampFrequency;
    private NewFieldAiClientScope? CurrentFieldAiScope=>options?.FieldAiEnabled==true&&fieldAiServerGeneration>0&&ready&&combatJoined&&!travelSent&&position?.ClientMapId==3&&all31Client.HasPublished&&all31Client.InstanceId.Length==32
        ?new(generation,fieldAiServerGeneration,3,1_000_003,position.MapEpoch,all31Client.InstanceId):null;
    private void AdmitFieldAiJoin(NewConfiguredWorldJoinResult value)
    {
        if(options?.FieldAiV4Enabled==true){AdmitFieldAiV4Join(value);return;}
        if(options?.FieldAiV3Enabled==true){AdmitFieldAiV3Join(value);return;}
        if(options?.FieldAiV2Enabled==true){AdmitFieldAiV2Join(value);return;}
        if(value.FieldAiPolicyIdentity is not null)throw new InvalidDataException("field_v1_unexpected_policy_identity");
        bool wanted=options?.FieldAiEnabled==true;
        if((value.FieldAiMode??"")!=(wanted?NewConfiguredFieldAiProtocol.Mode:"")||(wanted?value.FieldAiConnectionGeneration is null or <=0:value.FieldAiConnectionGeneration is not null))
            throw new InvalidDataException("field_ai_join_not_mutually_negotiated");
        fieldAiServerGeneration=value.FieldAiConnectionGeneration??0;
    }
    private void ObserveFieldAiHealth()
    {
        if(options?.FieldAiV4Enabled==true){ObserveFieldAiV4Health();return;}
        if(options?.FieldAiV3Enabled==true){ObserveFieldAiV3Health();return;}
        if(options?.FieldAiV2Enabled==true){ObserveFieldAiV2Health();return;}
        if(CurrentFieldAiScope is not{} scope||all31MapRegistry is null){ClearFieldAiMap();return;}
        if(fieldAiScope!=scope)
        {
            ClearFieldAiMap();
            var ids=all31MapRegistry.Candidates.Values.Where(r=>r.MapId==3&&r.PrototypeId==1183&&r.ModelId==4058&&r.SourceJoinCombat&&!r.SourceUndead).Select(r=>r.EntityId).ToArray();
            if(ids.Length!=40)throw new InvalidDataException("field_ai_pilot_source_closure");
            fieldAi.Bind(scope,ids);fieldAiScope=scope;
        }
        // Cancel an active old-life/old-revision attack before replacing the accepted health model.
        foreach(var pair in fieldAiActors.ToArray())
        {
            if(!all31Client.Published.TryGetValue(pair.Key,out var life)||!GodotObject.IsInstanceValid(pair.Value)||pair.Value.IsQueuedForDeletion()){fieldAiActors.Remove(pair.Key);continue;}
            pair.Value.ReconcileNewFieldAiHealth(scope,life.Generation,life.TargetRevision,life.Hp>0);
        }
        fieldAi.ObserveHealth(scope,all31Client.Published.Values.Select(r=>new NewFieldAiKnownLife(r.EntityId,r.Generation,r.TargetRevision,r.Hp>0)).ToArray());
    }
    private void TickFieldAi()
    {
        if(options?.FieldAiV4Enabled==true){TickFieldAiV4();return;}
        if(options?.FieldAiV3Enabled==true){TickFieldAiV3();return;}
        if(options?.FieldAiV2Enabled==true){TickFieldAiV2();return;}
        if(!PlayerHealthAllowsAction){if(fieldAiScope is not null)ClearFieldAiMap();return;}
        if(CurrentFieldAiScope is not{} scope||position is null){if(fieldAiScope is not null)ClearFieldAiMap();return;}
        if(fieldAiScope!=scope)ObserveFieldAiHealth();
        if(fieldAiScope!=scope)return;
        double now=FieldAiNow;
        // Per-entity lease: a fresh frame for OTHER actors must not keep a skipped old-life pose alive.
        foreach(var pair in fieldAiActors.ToArray())
        {
            if(!GodotObject.IsInstanceValid(pair.Value)||pair.Value.IsQueuedForDeletion()){fieldAiActors.Remove(pair.Key);continue;}
            if(!all31Client.Published.TryGetValue(pair.Key,out var life)||!fieldAi.TryCurrentPoseRevision(scope,pair.Key,life.Generation,life.TargetRevision,now,out _))pair.Value.CancelNewFieldAiPresentation();
        }
        if(fieldAiPollAt>=0&&now-fieldAiPollAt<100)return; // NEW bounded 10Hz poll; no autonomous attack command.
        var poll=fieldAi.BeginPoll(scope,position.Revision,now);
        if(poll is not null){fieldAiPollAt=now;_=connection.SendAsync(NewConfiguredFieldAiProtocol.Poll,poll);}
    }
    private void AcceptFieldAiFrame(NewFieldAiFrame frame)
    {
        if(options?.FieldAiEnabled!=true||fieldAiServerGeneration<1)throw new InvalidDataException("field_ai_frame_without_negotiation");
        if(!PlayerHealthAllowsAction||CurrentFieldAiScope is not{} scope||fieldAiScope!=scope||position is null||presentation is null||map is null)return;
        var batch=fieldAi.Accept(scope,position.Revision,frame,FieldAiNow);if(batch is null)return;
        foreach(var pose in batch.Poses)
        {
            var actor=presentation.ResolveAll31MotionTarget(scope.MapEpoch,pose.EntityId);
            if(actor is null||!GodotObject.IsInstanceValid(actor)||actor.IsQueuedForDeletion())continue;
            if(fieldAiActors.TryGetValue(pose.EntityId,out var old)&&old!=actor&&GodotObject.IsInstanceValid(old))old.CancelNewFieldAiPresentation();
            // Native map renderer owns source-to-Godot Z reflection and terrain height; no raw-coordinate shortcut.
            if(actor.ApplyNewFieldAiPose(scope,pose,map.RenderConfiguredActorPosition(pose.X,pose.Z)))fieldAiActors[pose.EntityId]=actor;
        }
        foreach(var cue in batch.Cues)
            if(fieldAiActors.TryGetValue(cue.EntityId,out var actor)&&GodotObject.IsInstanceValid(actor)&&!actor.IsQueuedForDeletion())
                try{actor.PlayNewFieldAiAttack(scope,cue,map.RenderConfiguredActorPosition(position.X,position.Z));}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){actor.CancelNewFieldAiPresentation();SetMeta("field_ai_visual_fallback",e.GetType().Name);}
    }
    private bool FieldAiAttackPose(uint entity,out long? poseRevision)
    {
        poseRevision=null;
        if(options?.FieldAiV4Enabled==true)return FieldAiV4AttackPose(entity,out poseRevision);
        if(options?.FieldAiV3Enabled==true)return FieldAiV3AttackPose(entity,out poseRevision);
        if(options?.FieldAiV2Enabled==true)return FieldAiV2AttackPose(entity,out poseRevision);
        if(options?.FieldAiEnabled!=true||position?.ClientMapId!=3||all31MapRegistry is null||!all31MapRegistry.Candidates.TryGetValue(entity,out var source)||source.PrototypeId!=1183)return true;
        if(CurrentFieldAiScope is not{} scope||fieldAiScope!=scope||!all31Client.Published.TryGetValue(entity,out var life)||!fieldAi.TryCurrentPoseRevision(scope,entity,life.Generation,life.TargetRevision,FieldAiNow,out long revision))return false;
        poseRevision=revision;return true;
    }
    private void ClearFieldAiMap()
    {
        ClearFieldAiV2Map();ClearFieldAiV3Map();ClearFieldAiV4Map();
        foreach(var actor in fieldAiActors.Values)if(GodotObject.IsInstanceValid(actor)&&!actor.IsQueuedForDeletion())actor.CancelNewFieldAiPresentation();
        fieldAiActors.Clear();fieldAi.Clear();fieldAiScope=null;fieldAiPollAt=-1;
    }
}
