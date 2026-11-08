namespace Jianxia2.SourceComponents;
public interface IMissileCreatedNpc
{
    void WriteDword(int offset,int value);
    void WriteByte(int offset,byte value);
}
public interface IMissileNpcLifetimeCalls
{
    int CasterGuid4b9eca();
    int CasterIndex4b9edc();
    int ReadGlobalFrame1c();
    // Uses the original skill and captured original caster, not the new NPC.
    int OriginalSkillVirtual20(int selector,int level);
}
public static class MissileNpcLifetimeBinding
{
    // Reached 6ab2f7 with non-null creation result. Does NOT perform or prove construction/registration.
    public static int BindReached6ab2f7(IMissileCreatedNpc created,ReadOnlySpan<byte> originalName32,
        int x,int y,int level,IMissileNpcLifetimeCalls calls)
    {
        // NEW input boundary: the original earlier table read guarantees a 32-byte NUL-ended buffer.
        if(originalName32.Length!=32||originalName32[31]!=0||originalName32[0]==0)
            throw new ArgumentException("Expected the nonempty original 32-byte terminated name buffer.",nameof(originalName32));
        created.WriteDword(0xec,calls.CasterGuid4b9eca());
        created.WriteDword(0xe8,calls.CasterIndex4b9edc());
        bool ended=false;
        for(int i=0;i<32;i++)
        {
            byte b=ended?(byte)0:originalName32[i];
            if(b==0)ended=true;
            created.WriteByte(0xac+i,b); // strncpy32 zero-pads following the first NUL.
        }
        created.WriteByte(0xcb,0);
        created.WriteDword(0x98,x);
        created.WriteDword(0x9c,y);
        int frame=calls.ReadGlobalFrame1c(); // Captured BEFORE the potentially stateful selector call.
        int duration=calls.OriginalSkillVirtual20(0x14,level);
        created.WriteDword(0x1840,unchecked(frame+duration*18));
        return 1;
    }
}
