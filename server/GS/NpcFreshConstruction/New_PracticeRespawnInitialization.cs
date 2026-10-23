namespace Jianxia2.Server.GS.Actors;
public sealed partial class Recovered_NpcFreshConstruction
{
    // NEW cross-version pairing only: pinned GS无赖 column10/template+54
    // supplies540 to the real field read by source command9. No revive writer.
    internal void NewInitializeUnpublishedPracticeRespawn540(int admittedHealth,bool enduranceTarget=false,bool enduranceCamp=false)
    {
        lock(NewSerialGate)
        {
            NewAssertUnclaimed();
            // The WalkStep owner has already checked the current pinned source-health policy.
            // Ordinary non-endurance fixtures retain their separate exact 144 contract.
            if(admittedHealth<=0||(!enduranceTarget&&admittedHealth!=144))throw new InvalidOperationException("practice_respawn_admitted_health");
            uint expectedHealth=checked((uint)admittedHealth);
            if(enduranceCamp&&(!enduranceTarget||CurrentIdentityAt08 is not (28733 or 28734 or 28735 or 28736 or 28742 or 28743 or 28744 or 28745 or 28746 or 28747 or 28748 or 28782 or 28783 or 28784 or 28785 or 28787 or 28788 or 28789 or 28790 or 28791 or 28817 or 28818 or 28819 or 28820 or 28821 or 28824 or 28825 or 28826)))throw new InvalidOperationException("practice_endurance_camp_identity");
            if(enduranceTarget&&!enduranceCamp&&CurrentIdentityAt08!=28732)throw new InvalidOperationException("practice_endurance_requires_exact28732");
            if(!mobileInitialized||CurrentIdentityAt08 is not (28732 or 28733 or 28734 or 28735 or 28736 or 28742 or 28743 or 28744 or 28745 or 28746 or 28747 or 28748 or 28782 or 28783 or 28784 or 28785 or 28787 or 28788 or 28789 or 28790 or 28791 or 28817 or 28818 or 28819 or 28820 or 28821 or 28824 or 28825 or 28826)||ReadKnownDword(0x14d0)!=1183||
                CurrentFrameStampAt18e8!=0||ReadKnownDword(0x18c0)!=0||ReadKnownDword(0x138)!=0||
                ReadKnownDword(0x140)!=0||ReadKnownDword(0x1c4)!=expectedHealth||ReadKnownDword(0x1c8)!=expectedHealth)
                throw new InvalidOperationException("practice_respawn_requires_exact_unpublished_root");
            for(int i=0;i<4;i++)WriteCurrent(0x18c0+i,new(0x18c0+i,true,unchecked((byte)(540u>>(8*i))),null,null));
        }
    }
}
