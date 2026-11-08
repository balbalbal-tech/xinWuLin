namespace Jianxia2.SourceComponents;
public static class BlueCastType27Gate
{
    // Reached6a1402; reader belongs to the association ALREADY captured at6a0ae5.
    // These ref bytes represent caller locals, NOT persistent actor/player fields.
    // true means continue6a143c only; no other caller gates are implied.
    public static bool ContinuesReached6a1402(Func<byte>? capturedRelatedByte144,ref byte local1a2,ref byte local1a1)
    {
        if(capturedRelatedByte144 is null||capturedRelatedByte144()==0)return false;
        local1a2=0;
        local1a1=0;
        return true;
    }
}
