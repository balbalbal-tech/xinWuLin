namespace Jianxia2.Server.GS.Actors;
public sealed partial class Recovered_NpcFreshConstruction
{
    internal void NewApplyOriginal701HandlerRandomAndClear(object owner,int sample,Action<NewNpc701AdmissionStep> mark)
    {
        NewAssertAuthority(owner);
        if(sample<0||!NewHasInstalledOriginal701(owner)||CurrentKindAt15c!=0)throw new InvalidOperationException("Actual installed701 NPC and nonnegative random sample required.");
        void Write(uint pc,int at,byte value)
        {
            NewFiniteScalar(owner,at,1,value);mark(new(pc,"HandlerWrite",at,1,value));
            if(!NewTryReadScalar(owner,at,1,out var current)||current!=value)throw new InvalidOperationException("Actual handler write lost held-root agreement.");
        }
        //5b8fd1 sign-extends AL;5d7612 truncates that argument back to byte.
        Write(0x5d7630,0x1440,unchecked((byte)sample));Write(0x5d75bd,0x1441,1);Write(0x5d75c7,0x1442,1);
        //Actual701 type0:5b8fea ->5b90ef, skipping attr97/98 modification.
        //5b90ff ->5d6f06(this=root+13C4): clear header and ten per-record flags.
        Write(0x5d6f12,0x13c4,0);
        for(int i=0;i<10;i++)Write(0x5d6f35,0x13c4+0xc+12*i,0);
        Write(0x5b910b,0x13a0,0);
    }
}
