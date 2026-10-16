using Jianxia2.BusinessScripts;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.Actors;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private New_FiniteNpcMissionOwner? _mobileNpcMission;
    internal void BindMobileNpcTalkMissionOwner(IsolatePreExportScope scope,string directory)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            var initialized=scope.InspectOriginalInitialization();
            string[] paths=[VerifiedExportGDebugEntry.ModulePath,VerifiedBaseHandlerRegistrationEntry.ModulePath,
                VerifiedArmoryWatcherEntry.ModulePath,VerifiedOldSysRegistrationEntry.ModulePath];
            if(!initialized.Finished||initialized.Modules.Count!=4||
                initialized.Modules.Where((m,i)=>m.Id!=i+1||m.Path!=paths[i]).Any())
                throw new InvalidOperationException("kmis_actual_loaded_module_domain");
            if(_mobileNpcMission is{} existing)
            {
                if(!ReferenceEquals(existing.Scope,scope)||existing.ScopeIdentity!=initialized.Owner)
                    throw new InvalidOperationException("kmis_scope_owner_replacement");
                return;
            }
            _mobileNpcMission=new(scope,initialized.Owner,directory);
        }
    }
    internal void RetireMobileNpcTalkMissionOwner(IsolatePreExportScope scope)
    {
        lock(_gate)
        {
            if(_mobileNpcMission is not{} owner)return;
            if(!ReferenceEquals(owner.Scope,scope))throw new InvalidOperationException("kmis_foreign_scope_retirement");
            _mobileNpcMission=null;owner.Dispose();
        }
    }
    internal int TriggerMobileNpcTalkMission(IsolatePreExportScope scope,MobilePlayerSenderLease lease,
        NpcTalkTargetLease target,ReadOnlyMemory<byte> eventName,ReadOnlyMemory<byte> npcName,int npcIndex,ReadOnlyMemory<byte> text)
    {
        lock(_gate)
        {
            // Require the actual same-scope synchronous Mission borrow. This
            // checks private phase/remaining budget, never generic active Inspect.
            var owner=_mobileNpcMission??throw new InvalidOperationException("kmis_owner_not_bound");
            if(!ReferenceEquals(owner.Scope,scope))throw new InvalidOperationException("kmis_foreign_scope");
            _=ValidateMobilePlayerSender(lease);target.ValidateLive();
            int playerIndex=lease.Registry.InspectPlayerBacking(lease.Runtime).PlayerPoolIndex;
            _=scope.RequireNpcTalkPlayer(playerIndex,NpcTalkPhase.Mission,0);
            if(npcIndex<=0||target.ReadNpcIndex()!=npcIndex||!npcName.Span.SequenceEqual(target.ReadNameBytes().Span)||
                !npcName.Span.SequenceEqual(Convert.FromHexString("C0EEB7E1CAD5"))||
                !text.Span.SequenceEqual(Convert.FromHexString("D3D0CAB2C3B4CAC2C2F03F")))
                throw new NotSupportedException("kmis_exact_source_talk_target_required");
            // Name bytes: autoexec blob26e3f989 line423. Prompt: original
            // event_impl line858. No Unicode round-trip or runtime rename guess.
            int result=owner.TriggerNamed(eventName.Span,npcName.Span,()=>ReadMobileNpcMissionAvatarPrefix(lease));
            target.ValidateLive();_=ValidateMobilePlayerSender(lease);
            _=scope.RequireNpcTalkPlayer(playerIndex,NpcTalkPhase.Mission,0);
            return result;
        }
    }
    private int ReadMobileNpcMissionAvatarPrefix(MobilePlayerSenderLease lease)
    {
        var peer=ValidateMobilePlayerSender(lease);var selection=peer.MobileWorld!;
        var backing=lease.Registry.InspectPlayerBacking(lease.Runtime);
        // 640600 virtual+10: the actual constructor-installed KNpc vtable
        // resolves to5D74E8, which returns1. Read actual known vptr identity.
        if(backing.NpcLifetime is not Recovered_NpcFreshConstruction avatar||avatar.CurrentVirtualType!="KNpc")
            throw new NotSupportedException("kmis_avatar_virtual_type_unsupported");
        var world=_mobileTypedMembers[selection.Instance.MapId].World;
        if(_mobileTypedWorlds is null||world.WorldIndex<0||world.WorldIndex>=_mobileTypedWorlds.Count||
            lease.Registry.ReadPlayerSubWorldIndex(lease.Runtime)!=world.WorldIndex)
            throw new InvalidOperationException("kmis_avatar_coordinate_world_identity");
        if(world.IsRetired||world.Descriptor.MapId!=world.Map.SourceGsMapId)
            throw new InvalidOperationException("kmis_actual_world_descriptor_required");
        // Explicit NEW read-only projection of this actual canonical metric.
        // It does not initialize NPC+7C/+80/+84/+8C/+90 or claim native motion.
        var reader=lease.Registry.CreateSourcePointReader(lease.Runtime,world);
        var point=reader.Capture();var location=point.ComputedPoint.Location;
        if(!ReferenceEquals(point.RootLifetime,backing.NpcLifetime)||!ReferenceEquals(location.World,world)||
            !ReferenceEquals(location.RegionArray,world.ReadRegionArray(world))||
            location.Region is not New_MobileRegionOwner region||!ReferenceEquals(region.World,world)||
            location.RegionArrayIndex!=region.RegionArrayIndex||location.RegionArrayIndex<0||location.RegionArrayIndex>=world.Regions.Count||
            !ReferenceEquals(world.Regions[location.RegionArrayIndex],region))
            throw new InvalidOperationException("kmis_source_point_avatar_region_identity");
        // Original 6D99D0 arithmetic, restricted to checked nonwrapping input.
        int x=checked((int)(region.OriginX+(long)location.CellX*32+(location.OffsetXQ10>>10)));
        int y=checked((int)(region.OriginY+(long)location.CellY*32+(location.OffsetYQ10>>10)));
        if(x!=point.ComputedPoint.ClassifiedNativeX||y!=point.ComputedPoint.ClassifiedNativeY)
            throw new InvalidOperationException("kmis_source_point_roundtrip");
        // D7925E validates world slot and reads World+C only after640600.
        if(lease.Registry.ReadPlayerSubWorldIndex(lease.Runtime)!=world.WorldIndex||
            !ReferenceEquals(_mobileTypedWorlds!.FindBySourceMapId(world.Descriptor.MapId),world))
            throw new InvalidOperationException("kmis_avatar_subworld_identity");
        var after=reader.Capture();
        if(!ReferenceEquals(after.RootLifetime,point.RootLifetime)||after.Metric!=point.Metric||
            !ReferenceEquals(after.SpatialBindingLifetime,point.SpatialBindingLifetime))
            throw new InvalidOperationException("kmis_source_point_changed_during_prefix");
        _=ValidateMobilePlayerSender(lease);return world.Descriptor.MapId;
    }
}
