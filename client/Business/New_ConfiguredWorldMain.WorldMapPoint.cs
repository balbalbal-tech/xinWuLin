using Jianxia2.Client.UI;

namespace Jianxia2.Client.Business;

public partial class NewConfiguredWorldMain
{
    private void ConfigureWorldMapPointEntry()=>worldMap.PointWalkRequested+=SelectWorldMapPoint;
    private void SelectWorldMapPoint(WorldMapPointWalkSelection point)
    {
        if(!worldMap.CurrentPointRequest(point)||gracefulExitStarted||exiting||!connection.Connected||
            !ready||position is null||map is null||camera is null||presentation is null||!PlayerHealthAllowsAction||!TalkFamilyWorldAdmitted||
            point.MapId!=position.ClientMapId||point.OwnerEpoch!=mountedEpoch||
            point.OwnerEpoch!=position.MapEpoch||!double.IsFinite(point.X)||!double.IsFinite(point.Z)||
            Math.Abs(point.X)>100000||Math.Abs(point.Z)>100000)return;
        if(RecordedQuestJournalOpen||TrainingEquipmentOpen||CharacterOpen||InventoryOpen||
            npcView.IsOpen||questClient.IsOpen||quest1202.IsOpen||guide1203.IsOpen||manualLevel.IsOpen||GenericTalkOpen||
            npcClient.Pending is not null||DefaultGenericMutationUnknown||commandRevision is not null||queuedMove is not null||travelSent)
        {status.Text="等待当前操作确认后，再在地图上选择步行目的地。";return;}
        // Keep the map open to follow the live marker and prevent a second
        // click in a double-click from falling through into the ground scene.
        // Ordinary authoritative Move, deliberately not SelectPortal: clears any
        // unsent portal intent and never triggers destination travel by proximity.
        var originalPosition=position;var originalMap=map;var transport=connection;
        int owner=generation,receive=transport.CaptureReceiveLease().Generation;
        bool Identity()=>worldMap.CurrentPointRequest(point)&&ReferenceEquals(position,originalPosition)&&
            ReferenceEquals(map,originalMap)&&ReferenceEquals(connection,transport)&&generation==owner&&
            transport.CaptureReceiveLease().Generation==receive&&connection.Connected&&!gracefulExitStarted&&!exiting&&
            ready&&mountedEpoch==point.OwnerEpoch&&PlayerHealthAllowsAction&&TalkFamilyWorldAdmitted;
        bool Admission()=>Identity()&&!RecordedQuestJournalOpen&&!TrainingEquipmentOpen&&!CharacterOpen&&!InventoryOpen&&
            !npcView.IsOpen&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!manualLevel.IsOpen&&!GenericTalkOpen&&
            npcClient.Pending is null&&!DefaultGenericMutationUnknown&&commandRevision is null&&queuedMove is null&&!travelSent;
        long dispatch=moveDispatchGeneration+1,revision=position.Revision;
        // Only this original synchronous map click may survive signal-emitting cleanup.
        // A successor Move retires it even when owner, coordinates and revision match.
        Move(point.X,point.Z,admission:Admission);
        if(dispatch==moveDispatchGeneration&&Identity()&&commandRevision==revision&&commandEpoch==point.OwnerEpoch)
            worldMap.ShowSubmittedPoint(point);
    }
}
