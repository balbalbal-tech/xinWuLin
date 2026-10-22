namespace Jianxia2.Server.GS.Actors;
public sealed partial class Recovered_NpcFreshConstruction
{
    // NEW v2 construction-only bridge. The Host verifies the GS source/domain;
    // WalkStep validates its descriptor and passes its derived max. Never wire input.
    internal void NewInitializeUnpublishedGsHealthRespawn(int expectedMaxHp,int delayFrames,uint expectedSourceId=28732)
    {
        lock(NewSerialGate)
        {
            NewAssertUnclaimed();
            if(delayFrames is <1 or >108000||expectedMaxHp is <1 or >999999||!mobileInitialized||expectedSourceId==0||CurrentIdentityAt08!=expectedSourceId||ReadKnownDword(0x14d0)!=1183||
                CurrentFrameStampAt18e8!=0||ReadKnownDword(0x18c0)!=0||ReadKnownDword(0x138)!=0||ReadKnownDword(0x140)!=0||
                ReadKnownDword(0x1c4)!=(uint)expectedMaxHp||ReadKnownDword(0x1c8)!=(uint)expectedMaxHp)
                throw new InvalidOperationException("gs_health_v2_requires_exact_unpublished_root");
            for(int i=0;i<4;i++)WriteCurrent(0x18c0+i,new(0x18c0+i,true,unchecked((byte)((uint)delayFrames>>(8*i))),null,null));
        }
    }
}
