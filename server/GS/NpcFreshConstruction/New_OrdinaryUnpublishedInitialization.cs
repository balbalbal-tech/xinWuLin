namespace Jianxia2.Server.GS.Actors;

public sealed partial class Recovered_NpcFreshConstruction
{
    // NEW stationary kind0 initialization. Constructor-established empty children,
    // flags, owner-index and real FIFO remain intact; this does not register a native map.
    internal void NewInitializeUnpublishedOrdinary(int template,int hp,int maxHp,int cellX,int cellY,int offsetX,int offsetY,sbyte direction, int worldSlot=100, int regionIndex=0)
    {
        lock(NewSerialGate)
        {
            NewAssertUnclaimed();
            if(mobileInitialized || CurrentIdentityAt08==0 || CurrentIndexAt0c<=0 ||
                !ReferenceEquals(CurrentOwnerAt118,this) || CurrentFrameStampAt18e8!=0 || queue.OwnedRawQueue.Count!=0 ||
                worldSlot<0 || regionIndex<0 || template<=0 || hp<1 || hp>maxHp || maxHp>1_000_000 || cellX is <0 or >=16 || cellY is <0 or >=32 ||
                offsetX is <0 or >=32768 || offsetY is <0 or >=32768 || direction is <0 or >=64)
                throw new InvalidOperationException("Ordinary initialization requires an unused bounded fresh root.");
            foreach(var expected in attributeAfterReset.Recovered_CopyScalarObservations().Where(x=>x.Offset<0x7cc))
            {
                var actual=ReadCurrent(0x1c0+expected.Offset);
                if(!actual.IsKnown || actual.Value!=expected.Value || actual.ReferenceTag is not null)
                    throw new InvalidOperationException("Ordinary attributes differ from their actual fresh reset.");
            }
            if(!IsKnownNull(0xc50) || ReadKnownDword(0x17b0)!=0 || ReadKnownDword(0x1448)!=0 ||
                ReadKnownDword(0x138)!=0 || ReadKnownDword(0x13c)!=0 || ReadKnownDword(0x140)!=0 || ReadKnownDword(0x15c)!=0)
                throw new InvalidOperationException("Fresh non-player kind0 root was already modified.");
            currentReferences.EnsureCapacity(currentReferences.Count+1);
            void Scalar(int offset,int width,ulong value)
            {for(int i=0;i<width;i++)WriteCurrent(offset+i,new(offset+i,true,unchecked((byte)(value>>(8*i))),null,null));}
            void D(int offset,int value)=>Scalar(offset,4,unchecked((uint)value));
            Scalar(0x148,8,0x5bc85e); // NEW selection of the recovered idle callback.
            Scalar(0x158,1,0);D(0x18c4,0);D(0x18cc,0);D(0x133c,0);
            D(0x74,worldSlot);D(0x7c,regionIndex);D(0x80,cellX);D(0x84,cellY);D(0x8c,offsetX);D(0x90,offsetY);Scalar(0x94,1,(byte)direction);
            // Explicit inactive command records; physical FIFO slots remain source-unknown.
            foreach(int start in new[]{0x12f0,0x1308,0x1320})for(int i=0;i<6;i++)D(start+4*i,0);
            D(0x1c4,maxHp);D(0x1c8,hp);D(0x14d0,template);
            // MP/third and every other scalar retain the actual reset values, including zero maxima.
            currentReferences[0xc50]=this;
            for(int i=0;i<8;i++)WriteCurrent(0xc50+i,new(0xc50+i,true,null,"npc",0));
            // NEW no-drop gameplay initialization. 5a9887 uses the value 2 before
            // template loading may replace it; this does not execute all 5a9844.
            // The actual fresh null1218/empty1228 and self attribute owner were
            // established above. 4cbe3a will read this field even with no drops.
            D(0x1220,2);
            mobileInitialized=true;
        }
    }
}
