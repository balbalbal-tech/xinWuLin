// Exact complete _Process plus the exact production clock property. Other Main collaborators are explicitly doubled.
using Godot;
using Jianxia2.Client.Networking;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
    public override void _Process(double delta)
    {
        if(gracefulExitStarted){worldMap?.RefreshPortalIntentNotice();TickGracefulExit();return;}
        RefreshHeaderTooltip();RefreshExplorerStop(delta);
        if(exiting||configuration is null){worldMap?.RefreshPortalIntentNotice();return;}
        if(connection.Notices.TryDequeue(out var notice)){while(connection.Notices.TryDequeue(out _)){}Fail("连接已断开："+notice);return;}
        if(connection.Connected)
        {
            int own=generation;var transport=connection;var captured=transport.CaptureReceiveLease();
            ConnectionReceiveDispatcher.Drain(transport,()=>!gracefulExitStarted&&!exiting&&own==generation&&ReferenceEquals(transport,connection),packet=>ReceiveDefault1267OrOther(new(transport,own,captured.Generation),packet),
                ()=>Fail("连接已断开"),maximumPackets:64,rejected:e=>Fail("数据被拒绝："+e.Message),
                rejectException:NewConfiguredWorldClientInputs.IsRecoverable);
        }
        RefreshDefault1267();TickPreparedStrike();TickObservedPreparedStrike();RefreshLobby();AdmitDefaultGuide1206Owner();RefreshTrainingEquipment();RefreshInventory();TickPlayerHealth();TickOrdinaryWarning();TickRecordedTaskNavigation();TickNpcApproach();TickFieldAi();TickOrdinaryPose();TickOrdinarySegmentReplay(delta);TickOrdinaryMotion();TickGuideDestination();TickClickAttack();RefreshBasicAttackBar();RefreshSourceHud();
        presentation?.RefreshPortalFeedback(pendingPortal,travelSent);RefreshMapFacing();RefreshExplorerMinimap();worldMap.RefreshPortalIntentNotice();
        if(!ready||position is null||hero is null||camera is null||map is null)return;
        if((PlayerHealthEnabled||OrdinaryPlayerLifeEnabled)&&!PlayerHealthAllowsAction){camera.Position=hero.Position+new Vector3(0,14.001f,0);return;}
        if(options?.All31CombatEnabled==true&&(all31Client.WaitingForHealth||all31Client.AttackPending)&&combatClock.GetElapsedTime(combatPendingAt,combatClock.GetTimestamp()).TotalSeconds>=30){Fail("NEW全图战斗响应超时；不自动重试，请显式重连");return;}
        if(options?.CombatEnabled==true&&(combatClient.WaitingForHealth||combatClient.AttackPending)&&combatClock.GetElapsedTime(combatPendingAt,combatClock.GetTimestamp()).TotalSeconds>=30){Fail("NEW战斗响应超时；不自动重试攻击，请显式重连核对状态");return;}
        if(NewConfiguredNpcReadExpiryNotice.TryExpire(npcClient,out string npcExpiryNotice)){CloseNpc();status.Text=npcExpiryNotice;}
        if(map.UsesExperimentalPointRoad)
        {
            var visual=map.AdvanceConfiguredRoadPresentation(delta);
            if(visual.Moving)hero.FacePoint(visual.Point);
            // Frame-by-frame source-validated doubles already interpolate; bypass ActorView's unverified chord lerp only for the explicitly selected NEW source-road maps.
            hero.UpdateState(visual.Point,visual.Moving,PlayerHealthHeroDead,true);
        }
        camera.Position=hero.Position+new Vector3(0,14.001f,0);
        noStateSeconds+=delta;
        if(noStateSeconds>.3&&!map.UsesExperimentalPointRoad)hero.UpdateState(map.RenderConfiguredActorPosition(position.X,position.Z),false,PlayerHealthHeroDead);
        TickPortalTravel();
    }
    private double FieldAiNow=>combatClock.GetTimestamp()*1000d/combatClock.TimestampFrequency;
}
