using Jianxia2.Server.GS.PlayerTaskSetter;
namespace Jianxia2.Server.GS.WalkStep;

public readonly record struct NewMobilePlayerMissionInspection(ulong PlayerAddress,ulong MappingAddress,ulong CellsAddress,int Columns,int Rows,bool FreshMappingOnly);

public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        private const int MissionMappingOffset=0x3a8+0x68;
        private int[]? missionCells { get=>data!.MissionCells; set=>data!.MissionCells=value; }
        // NEW per-wrapper heap mapping in this persistent owned-slot address reservation.
        // It is not native allocation, part of the Player extent or a saved pointer.
        private ulong MissionCellsAddress=>checked(Address+0xf0000);
        private ulong MissionMappingAddress=>checked(Address+MissionMappingOffset);
        private void ConstructMissionStorage()
        {
            // 761751 -> 743c20 for child+68: pointer, columns, rows, count, tail.
            Put64(MissionMappingOffset,0);Put32(MissionMappingOffset+12,0);
            Put32(MissionMappingOffset+16,0);Put32(MissionMappingOffset+8,0);Put32(MissionMappingOffset+20,0);
            // 7619da -> 743c7c(1,36), fresh null-pointer branch only.
            // All data become initialized by the actual source memset, not CLR zero.
            missionCells=GC.AllocateUninitializedArray<int>(36);
            Put64(MissionMappingOffset,MissionCellsAddress);
            Array.Clear(missionCells); // 743d65, 144 bytes
            Put32(MissionMappingOffset+12,1);Put32(MissionMappingOffset+16,36);
            // 761c38 -> 743df2: a distinct later clear, then count=0.
            Array.Clear(missionCells);Put32(MissionMappingOffset+8,0);
            // Only this independently initialized subobject is represented.
            // No full 76193c completion or loaded mission state is asserted.
        }
        private int ReadMission32(ulong address)
        {
            Live();var cells=missionCells??throw new InvalidOperationException("mission_mapping_unavailable");
            if(address>=MissionCellsAddress&&address<checked(MissionCellsAddress+144))
            {
                ulong offset=address-MissionCellsAddress;
                if((offset&3)!=0)throw new InvalidOperationException("mission_cell_alignment");
                return cells[checked((int)(offset/4))];
            }
            if(address>=MissionMappingAddress&&address<=checked(MissionMappingAddress+20)&&(address&3)==0)
                return unchecked((int)ReadAbsolute(address,4));
            throw new InvalidOperationException("mission_mapping_address_unknown");
        }
        private sealed class MissionMemory(Player player):IRecovered_PlayerMissionMapMemory
        {
            public int Read32(ulong address)=>player.ReadMission32(address);
            public ulong Read64(ulong address)
            {
                player.Live();if(address!=player.MissionMappingAddress)throw new InvalidOperationException("mission_pointer_address_unknown");
                return player.ReadAbsolute(address,8);
            }
        }
        internal int MapMission(ulong mapping,int kind,int slot)
        {
            Live();if(missionCells is null)throw new InvalidOperationException("mission_mapping_retired");
            if(mapping!=MissionMappingAddress)throw new InvalidOperationException("mission_owner_mapping_mismatch");
            return Recovered_PlayerMissionMap.Map74401a(new MissionMemory(this),mapping,kind,slot);
        }
        internal NewMobilePlayerMissionInspection InspectMission()
        {
            Live();if(missionCells is null)throw new InvalidOperationException("mission_mapping_retired");
            return new(Address,MissionMappingAddress,ReadAbsolute(MissionMappingAddress,8),
                ReadMission32(checked(MissionMappingAddress+12)),ReadMission32(checked(MissionMappingAddress+16)),true);
        }
        private void RetireMissionStorage()
        {
            if(missionCells is null)return;
            Array.Clear(missionCells);missionCells=null;
            // NEW cleanup after wrapper revocation. This private path cannot read or
            // revive a retired wrapper, and must still own the exact storage slot.
            if(!retired||!ReferenceEquals(ownedSlot?.Owner,this))
                throw new InvalidOperationException("mission_retirement_owner_mismatch");
            // Preserve 743d86 pointer/columns/rows/count/tail store order. The
            // enclosing retirement clears all known permissions and releases slot.
            System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(bytes!.AsSpan(MissionMappingOffset,8),0);
            foreach(int offset in new[]{12,16,8,20})
                System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(MissionMappingOffset+offset,4),0);
        }
    }
    private sealed class PlayerTaskMissions(NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle handle):IExternal_PlayerTaskMissions
    {
        public int Map74401a(ulong mapping,int kind,int slot)
        {lock(registry.gate)return registry.ResolvePlayerBacking(handle).Player.MapMission(mapping,kind,slot);}
        public ulong Resolve4f3e80(ulong pool,int index)
        {lock(registry.gate){_=registry.ResolvePlayerBacking(handle);throw new NotSupportedException("Actual mission pool binding is not available.");}}
        public void DispatchD85c6a(ulong collection,int code,int key,int current,int old)
        {lock(registry.gate){_=registry.ResolvePlayerBacking(handle);throw new NotSupportedException("Actual mission collection dispatch is not available.");}}
    }
    public IExternal_PlayerTaskMissions BindPlayerTaskMissionMapping(NewMobileRuntimeHandle handle)
    {lock(gate){_=ResolvePlayerBacking(handle).Player.InspectMission();return new PlayerTaskMissions(this,handle);}}
    public NewMobilePlayerMissionInspection InspectPlayerMissionMapping(NewMobileRuntimeHandle handle)
    {lock(gate)return ResolvePlayerBacking(handle).Player.InspectMission();}
}
