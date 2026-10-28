namespace GsAiStaticRecovery.Direction;
// Actual table values/roots remain REQUIRED storage, no computed trigonometry.
public interface IDirectionMemory {ulong ReadU64(ulong address);int ReadI32(ulong address);}
public sealed class DirectionTable(IDirectionMemory memory) {
    public int Direction5D7854(int direction,int divisions) {
        ulong root=memory.ReadU64(0x1e8a8b0UL);
        ulong table=memory.ReadU64(root);
        return Table4C16D0(table,direction,divisions);
    }
    public int Direction5D787E(int direction,int divisions) {
        ulong root=memory.ReadU64(0x1e8c050UL);
        ulong table=memory.ReadU64(root);
        return Table4C16D0(table,direction,divisions);
    }
    public int Table4C16D0(ulong table,int direction,int divisions) {
        if(direction<0||direction>=divisions)return -1;
        // This is wrap32 shift BEFORE signed division, not mathematical dir*64.
        int index=unchecked(direction<<6)/divisions;
        return memory.ReadI32(unchecked(table+(ulong)((long)index*4L)));
    }
}
