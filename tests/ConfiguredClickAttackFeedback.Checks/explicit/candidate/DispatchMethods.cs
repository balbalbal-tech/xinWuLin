using Godot;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
    // _Input precedes GUI dispatch and _UnhandledInput: click/key interruption retires the previous
    // receipt owner BEFORE replacement intents, except Escape consumed by the visible HUD menu.
    public override void _Input(InputEvent input)
    {
        if(sourceHud?.TryDismissMenu(input)==true){GetViewport().SetInputAsHandled();return;}
        ObserveClickAttackInput(input);ObserveNpcApproachInput(input);
        if(options?.SourceMotionEnabled!=true&&options?.All31MotionEnabled!=true)return;
        if(input is InputEventMouseButton{Pressed:true}||input is InputEventKey{Pressed:true,Echo:false}||
            input is InputEventScreenTouch{Pressed:true})CancelSourceMotion();
    }
    private void Move(double x,double z,bool preservePortal=false)
    {
        worldMap?.ClearPointWalkFeedback();
        if(taskNavigationOwnCall==0)CancelRecordedTaskNavigation();
        CancelClickAttackForUserAction();
        if(!PlayerHealthAllowsAction)return;
        CloseNpc();
        if(!PlayerHealthAllowsAction||!ready||travelSent||position is null)return;
        if(!preservePortal)pendingPortal=null;
        queuedMove=(x,z);FlushMove();
    }
    private void FlushMove()
    {
        if(!PlayerHealthAllowsAction||!ready||travelSent||position is null||commandRevision is not null||queuedMove is not{ } target)return;
        queuedMove=null;commandRevision=position.Revision;commandEpoch=position.MapEpoch;
        _=connection.SendAsync(NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(position.MapEpoch,position.Revision,target.X,target.Z));
    }
    public override void _UnhandledInput(InputEvent input)
    {
        if(gracefulExitStarted){GetViewport().SetInputAsHandled();return;}
        if(default1267State.IsOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})CloseDefault1267();GetViewport().SetInputAsHandled();return;}
        if(RecordedQuestJournalOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})CloseRecordedQuestJournal();GetViewport().SetInputAsHandled();return;}
        if(TrainingEquipmentOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})CloseTrainingEquipment();GetViewport().SetInputAsHandled();return;}
        if(CharacterOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})CloseCharacter();GetViewport().SetInputAsHandled();return;}
        if(InventoryOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})inventoryView!.CloseTop();GetViewport().SetInputAsHandled();return;}
        if(HandleInventoryShortcut(input))return;
        if(!PlayerHealthAllowsAction||!TalkFamilyWorldAdmitted||!ready||position is null||camera is null||presentation is null)return;
        if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}&&npcClient.Pending is not null){CloseNpc();GetViewport().SetInputAsHandled();return;}
        if(questClient.IsOpen||quest1202.IsOpen||guide1203.IsOpen||manualLevel.IsOpen||GenericTalkOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.M}){CloseNpc();worldMap.Toggle();GetViewport().SetInputAsHandled();}else if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){CloseNpc();GetViewport().SetInputAsHandled();}return;}
        if(npcView.IsOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){CloseNpc();GetViewport().SetInputAsHandled();}return;}
        if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.M}){CloseNpc();worldMap.Toggle();GetViewport().SetInputAsHandled();return;}
        if(worldMap.IsOpen){if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){worldMap.Close();GetViewport().SetInputAsHandled();}return;}
        if(input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}&&NewConfiguredPortalFeedback.CanCancelIntent(pendingPortal is not null,travelSent))
        {pendingPortal=null;queuedMove=null;presentation.RefreshPortalFeedback(null,false);status.Text="已取消传送意图；已发送的步行仍由服务器处理，不会自动传送";GetViewport().SetInputAsHandled();return;}
        if(HandleCancelBasicAttackShortcut(input))return;
        if(HandleTargetCycleShortcut(input))return;
        if(HandleNearestBasicAttackShortcut(input))return;
        if(HandleObservedPreparedStrikeShortcut(input))return;
        if(HandlePreparedStrikeShortcut(input))return;
        if(HandleBasicAttackShortcut(input))return;
        if(input is not InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left} click)return;
        if(presentation.TryPickPortal(camera,click.Position,out var key))
        {
            var p=portals.Single(s=>s.Portal.Key==key).Portal;
            if(portals.Count(s=>s.Portal.SpawnId==p.SpawnId)>1){CloseNpc();worldMap.Open();status.Text="四海传送使：在世界地图当前地图详情中选择目的地（NEW 临时路线）";}
            else SelectPortal(new(key,p.SourceClientMapId,p.SpawnId,position.MapEpoch));
        }
        else if(npcSource is not null&&presentation.TryPickNpc(camera,click.Position,out uint npcId))RequestNpcInteraction(npcId);
        else if(options?.All31CombatEnabled==true&&presentation.TryPickAll31Monster(camera,click.Position,out uint all31Monster))RequestClickAttack(all31Monster);
        else if(options?.CombatEnabled==true&&presentation.TryPickCombatMonster(camera,click.Position,out uint monsterId))AttackMonster(monsterId);
        else
        {
            var origin=camera.ProjectRayOrigin(click.Position);var direction=camera.ProjectRayNormal(click.Position);
            if(Math.Abs(direction.Y)>.000001){float t=-origin.Y/direction.Y;if(t>=0){var p=origin+direction*t;Move(p.X,-p.Z);}}
        }
        GetViewport().SetInputAsHandled();
    }
}
