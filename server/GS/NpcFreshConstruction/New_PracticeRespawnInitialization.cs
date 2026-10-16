namespace Jianxia2.Server.GS.Actors;
public sealed partial class Recovered_NpcFreshConstruction
{
    // NEW cross-version pairing only: pinned GS无赖 column10/template+54
    // supplies540 to the real field read by source command9. No revive writer.
    internal void NewInitializeUnpublishedPracticeRespawn540()
    {
        lock(NewSerialGate)
        {
            NewAssertUnclaimed();
            if(!mobileInitialized||CurrentIdentityAt08 is not (28732 or 28733 or 28734)||ReadKnownDword(0x14d0)!=1183||
                CurrentFrameStampAt18e8!=0||ReadKnownDword(0x18c0)!=0||ReadKnownDword(0x138)!=0||
                ReadKnownDword(0x140)!=0||ReadKnownDword(0x1c4)!=144||ReadKnownDword(0x1c8)!=144)
                throw new InvalidOperationException("practice_respawn_requires_exact_unpublished_root");
            for(int i=0;i<4;i++)WriteCurrent(0x18c0+i,new(0x18c0+i,true,unchecked((byte)(540u>>(8*i))),null,null));
        }
    }
}
