using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
public interface IDamageNpcPosition
{
    bool IsNpcVirtual10();
    int ReadField(int offset);
}
public interface IDamagePositionWorld
{
    int ReadRegionCount28();
    int ReadRegionOrigin(int region,int offset);
}
public static class DamageNpcPositionPacket
{
    // Original pointer outputs: non-NPC leaves BOTH previous values untouched.
    public static void Read640600(IDamageNpcPosition npc,Func<int,IDamagePositionWorld> world,
        ref int x,ref int y)
    {
        if(!npc.IsNpcVirtual10())return;
        if(npc.ReadField(0x74)<0){x=-1;y=-1;return;}
        int offsetY=npc.ReadField(0x90),offsetX=npc.ReadField(0x8c);
        int cellY=npc.ReadField(0x84),cellX=npc.ReadField(0x80),region=npc.ReadField(0x7c);
        var selected=world(npc.ReadField(0x74)); // second live read, not the admission value
        if(region<0||region>=selected.ReadRegionCount28()){x=0;y=0;return;}
        int originX=selected.ReadRegionOrigin(region,0x168);
        int originY=selected.ReadRegionOrigin(region,0x16c);
        x=unchecked(originX+(cellX<<5)+(offsetX>>10));
        y=unchecked(originY+(cellY<<5)+(offsetY>>10));
    }
    // Reached NPC branch at64a280, stops before attribute1 and packet flag production.
    public static byte[] BuildReached64a280(IAssociationNpcIdentity resolvedNpc,
        IDamageNpcPosition originalArgument,Func<int,IDamagePositionWorld> world,
        int observedInitialX,int observedInitialY)
    {
        byte[] prefix=new byte[13];prefix[0]=0x25;
        BinaryPrimitives.WriteInt32LittleEndian(prefix.AsSpan(1),resolvedNpc.ReadIdentity4b9eca());
        int x=observedInitialX,y=observedInitialY;
        Read640600(originalArgument,world,ref x,ref y);
        BinaryPrimitives.WriteInt32LittleEndian(prefix.AsSpan(5),unchecked(x+(y<<24)));
        BinaryPrimitives.WriteInt32LittleEndian(prefix.AsSpan(9),(y&0xffff00)>>8);
        return prefix; // NOT a complete17-byte packet and must not be sent
    }
}
