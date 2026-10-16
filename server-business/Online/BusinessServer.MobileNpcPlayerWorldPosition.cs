using Jianxia2.BusinessScripts;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.Actors;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Explicit NEW readonly projection, consumed only by original target main's
    // current-Player GetWorldPos. Never substitutes the clicked NPC position.
    internal (int Map,int X,int Y) ReadMobileNpcTalkPlayerWorldPosition(
        IsolatePreExportScope scope,MobilePlayerSenderLease lease)
    {
        lock(_gate)
        {
            if(!ReferenceEquals(_mobileTaskEventScope,scope))
                throw new InvalidOperationException("npc_player_world_position_foreign_scope");
            _=ValidateMobilePlayerSender(lease);
            int playerIndex=lease.Registry.InspectPlayerBacking(lease.Runtime).PlayerPoolIndex;
            _=scope.RequireNpcTalkPlayer(playerIndex,NpcTalkPhase.TargetMain,0);
            var peer=ValidateMobilePlayerSender(lease);var selection=peer.MobileWorld!;
            var backing=lease.Registry.InspectPlayerBacking(lease.Runtime);
            // 640600 virtual+10: the actual constructor-installed KNpc vtable
            // resolves to5D74E8, which returns1. Read actual known vptr identity.
            if(backing.NpcLifetime is not Recovered_NpcFreshConstruction avatar||avatar.CurrentVirtualType!="KNpc")
                throw new NotSupportedException("npc_player_world_position_avatar_virtual_type_unsupported");
            var world=_mobileTypedMembers[selection.Instance.MapId].World;
            if(_mobileTypedWorlds is null||world.WorldIndex<0||world.WorldIndex>=_mobileTypedWorlds.Count||
                lease.Registry.ReadPlayerSubWorldIndex(lease.Runtime)!=world.WorldIndex)
                throw new InvalidOperationException("npc_player_world_position_avatar_coordinate_world_identity");
            if(world.IsRetired||world.Descriptor.MapId!=world.Map.SourceGsMapId)
                throw new InvalidOperationException("npc_player_world_position_actual_world_descriptor_required");
            // Explicit NEW read-only projection of this actual canonical metric.
            // It does not initialize NPC+7C/+80/+84/+8C/+90 or claim native motion.
            var reader=lease.Registry.CreateSourcePointReader(lease.Runtime,world);
            var point=reader.Capture();var location=point.ComputedPoint.Location;
            if(!ReferenceEquals(point.RootLifetime,backing.NpcLifetime)||!ReferenceEquals(location.World,world)||
                !ReferenceEquals(location.RegionArray,world.ReadRegionArray(world))||
                location.Region is not New_MobileRegionOwner region||!ReferenceEquals(region.World,world)||
                location.RegionArrayIndex!=region.RegionArrayIndex||location.RegionArrayIndex<0||location.RegionArrayIndex>=world.Regions.Count||
                !ReferenceEquals(world.Regions[location.RegionArrayIndex],region))
                throw new InvalidOperationException("npc_player_world_position_source_point_avatar_region_identity");
            // Original 6D99D0 arithmetic, restricted to checked nonwrapping input.
            int x=checked((int)(region.OriginX+(long)location.CellX*32+(location.OffsetXQ10>>10)));
            int y=checked((int)(region.OriginY+(long)location.CellY*32+(location.OffsetYQ10>>10)));
            if(x!=point.ComputedPoint.ClassifiedNativeX||y!=point.ComputedPoint.ClassifiedNativeY)
                throw new InvalidOperationException("npc_player_world_position_source_point_roundtrip");
            // E477C9 reads avatar+74 and World+C after640600.
            if(lease.Registry.ReadPlayerSubWorldIndex(lease.Runtime)!=world.WorldIndex||
                !ReferenceEquals(_mobileTypedWorlds!.FindBySourceMapId(world.Descriptor.MapId),world))
                throw new InvalidOperationException("npc_player_world_position_avatar_subworld_identity");
            var after=reader.Capture();
            if(!ReferenceEquals(after.RootLifetime,point.RootLifetime)||after.Metric!=point.Metric||
                !ReferenceEquals(after.SpatialBindingLifetime,point.SpatialBindingLifetime))
                throw new InvalidOperationException("npc_player_world_position_source_point_changed_during_prefix");
            _=ValidateMobilePlayerSender(lease);
            _=scope.RequireNpcTalkPlayer(playerIndex,NpcTalkPhase.TargetMain,0);
            // E477C9 adds31 for negative signed coordinates before sar5: C#
            // signed integer /32 has exactly this truncation-toward-zero result.
            return (world.Descriptor.MapId,x/32,y/32);
        }
    }
}
