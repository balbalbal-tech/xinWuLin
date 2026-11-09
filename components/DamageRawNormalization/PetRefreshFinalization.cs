namespace Jianxia2.SourceComponents;
public interface IPetRefreshOutputOwner { void WriteDword(int offset,int value); }
public interface IPetRefreshCapturedPlayer { int Index4b9edc(); }
public static class PetRefreshFinalization
{
    // Reached6094ef: upstream arithmetic/optional pet modifiers already produced these exact locals.
    // This owner is the original60877c this, NOT this+A90's NPC or a newly looked-up pet.
    public static void WriteReached6094ef(IPetRefreshOutputOwner owner,
        int local90,int local94,int local98,int local9c,IPetRefreshCapturedPlayer? capturedPlayer,IRefreshEventVector eventOwner)
    {
        if(local94>local90)local94=local90;
        if(local9c>local98)local9c=local98;
        owner.WriteDword(0x7c,local90);
        owner.WriteDword(0x78,local94);
        owner.WriteDword(0x84,local98);
        owner.WriteDword(0x80,local9c);
        if(capturedPlayer is not null)
            DamageRefreshPetObserver.DispatchB101da(eventOwner,0,capturedPlayer.Index4b9edc(),0);
    }
}
