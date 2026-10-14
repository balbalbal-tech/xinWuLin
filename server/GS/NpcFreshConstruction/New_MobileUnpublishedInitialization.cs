namespace Jianxia2.Server.GS.Actors;

/// <summary>NEW typed inputs for a fresh, never claimed simple player only. Coordinates
/// belong to the explicitly NEW single-region idle world, not original GS map data.</summary>
public sealed record NewMobileUnpublishedInitialization(int PlayerIndex,int Hp,int MaxHp,
    int CellX,int CellY,int OffsetX,int OffsetY,sbyte Direction,
    int Mp=100,int MaxMp=100,int Third=100,int MaxThird=100,int? Counter18D4=null,ushort Word18B4=0,int Idle18C4=0,int Counter18B0=0,int Counter18CC=0);

public sealed partial class Recovered_NpcFreshConstruction
{
    private bool mobileInitialized;
    /// <summary>One-shot NEW initialization, never a live reset or current-observation import.
    /// Keeps source constructors' actual children, FIFO, empty containers and zero attributes.
    /// Only the documented finite fields below are initialized; no arbitrary offset API.</summary>
    internal void NewInitializeUnpublishedMobile(NewMobileUnpublishedInitialization input)
    {
        lock(NewSerialGate)
        {
            NewAssertUnclaimed();
            if(mobileInitialized || CurrentIdentityAt08==0 || CurrentIndexAt0c<=0 ||
                !ReferenceEquals(CurrentOwnerAt118,this) || CurrentFrameStampAt18e8!=0 ||
                queue.OwnedRawQueue.Count!=0 || input.PlayerIndex<0 || input.Hp<1 || input.Hp>input.MaxHp ||
                input.MaxHp>1000000 || input.Mp<0 || input.Mp>input.MaxMp || input.MaxMp<1 || input.MaxMp>1000000 ||
                input.Third<0 || input.Third>input.MaxThird || input.MaxThird<1 || input.MaxThird>1000000 || input.Idle18C4<0 || input.Idle18C4>181 || input.CellX is <0 or >=16 || input.CellY is <0 or >=32 ||
                input.OffsetX is <0 or >=32768 || input.OffsetY is <0 or >=32768 || input.Direction is <0 or >=64)
                throw new InvalidOperationException("NEW mobile initialization requires an unused, bounded fresh root.");
            // A modified fresh profile is rejected, never normalized over existing combat state.
            foreach(var expected in attributeAfterReset.Recovered_CopyScalarObservations().Where(x=>x.Offset<0x7cc))
            {
                var actual=ReadCurrent(0x1c0+expected.Offset);
                if(!actual.IsKnown || actual.Value!=expected.Value || actual.ReferenceTag is not null)
                    throw new InvalidOperationException("Fresh attributes differ from the actual same-instance reset producer.");
            }
            if(!IsKnownNull(0xc50) || ReadKnownDword(0x17b0)!=0 || ReadKnownDword(0x1448)!=0 ||
                ReadKnownDword(0x138)!=0 || ReadKnownDword(0x140)!=0)
                throw new InvalidOperationException("Fresh simple profile was already modified.");
            currentReferences.EnsureCapacity(currentReferences.Count+1);
            void Scalar(int offset,int width,ulong value)
            { for(int i=0;i<width;i++)WriteCurrent(offset+i,new(offset+i,true,unchecked((byte)(value>>(8*i))),null,null)); }
            void D(int offset,int value)=>Scalar(offset,4,unchecked((uint)value));
            D(0x138,0x200);D(0x13c,input.PlayerIndex);D(0x15c,1);
            Scalar(0x148,8,0x5bc85e); // explicitly NEW installed idle callback
            Scalar(0x158,1,0);D(0x18c4,input.Idle18C4);D(0x18cc,input.Counter18CC);D(0x18b0,input.Counter18B0);
            // Omitted restore preserves the actual source constructor value (2), never CLR zero.
            if(input.Counter18D4 is { } restored18D4)D(0x18d4,restored18D4);
            Scalar(0x18b4,2,input.Word18B4);D(0x133c,0);
            D(0x74,100);D(0x7c,0);D(0x80,input.CellX);D(0x84,input.CellY);
            D(0x8c,input.OffsetX);D(0x90,input.OffsetY);Scalar(0x94,1,(byte)input.Direction);
            // Fresh command payloads were source-unknown: initialize typed inactive records.
            foreach(int start in new[]{0x12f0,0x1308,0x1320})for(int i=0;i<6;i++)D(start+4*i,0);
            D(0x1c0+4,input.MaxHp);D(0x1c0+8,input.Hp);
            D(0x1c0+4*0xe,input.MaxMp);D(0x1c0+4*0xf,input.Mp);D(0x1c0+4*0x10,input.MaxThird);D(0x1c0+4*0x11,input.Third);
            D(0x1c0+4*0x99,1);D(0x14d0,1);
            currentReferences[0xc50]=this;
            for(int i=0;i<8;i++)WriteCurrent(0xc50+i,new(0xc50+i,true,null,"npc",0));
            mobileInitialized=true;
        }
    }
    internal bool NewMobileAttributeOwnerIsSelf
    { get {lock(NewSerialGate){RequireLive();return mobileInitialized && currentReferences.TryGetValue(0xc50,out var value)&&ReferenceEquals(value,this);}} }
    internal object NewMobileQueueIdentity { get {lock(NewSerialGate){RequireLive();return queue.OwnedRawQueue;}} }
    internal bool NewMobileSameAttributeConstruction { get {lock(NewSerialGate){RequireLive();return attributeAfterReset.Recovered_HoldsSameConstruction(attribute);}} }
}
