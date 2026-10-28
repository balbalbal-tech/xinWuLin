// Pure instruction-backed projections. No Lua, native execution, scheduler or production binding.
namespace GsAiStaticRecovery;
public static class RecoveredScriptAiLeaves
{
    // f5680b: caller must supply the original encoded bytes. End-of-span is a safe
    // analysis boundary; native code reads until NUL. No Unicode/culture folding.
    public static uint ScriptPathHash(ReadOnlySpan<byte> bytes)
    {
        uint h=0;
        for(int i=0;i<bytes.Length && bytes[i]!=0;i++)
        {
            int c=unchecked((sbyte)bytes[i]);
            if(c>64 && c<=90)c+=32;
            else if(c==47)c=92;
            uint sum=unchecked(h+(uint)(c*unchecked(i+1)));
            if(sum>=0x8000000bU)sum=unchecked(sum-0x8000000bU);
            h=unchecked(0U-17U*sum);
        }
        return h^0x12345678U;
    }
    // e3889b: inputs are AFTER original CVTTSD2SI conversions. null = argc reject.
    // The actual wrapper also validates index/pool/kind and sends a notification.
    public static (int Index,int Registry,int Kind)? ChangeNpcArguments(int argc,int a1,int a2,int a3)
    {
        if(argc<1 || argc>3)return null;
        return (a1,argc>=2 && a2>=0 && a2<=23?a2:1,argc==3 && a3>=0 && a3<=15?a3:1);
    }
    // 9ddf69..9ddf84 and 9de0be..9de0d9: preserve the surprising AND rejection.
    // This is NOT recommended validation, nor proof pool lookup succeeds.
    public static bool PushWrapperReachesLookup(int index,int globalLimit)
        => index>0 || globalLimit>index;
    // 58bda5: native deque length is unsigned; ten entries is already full.
    public static bool QueueCanPush(ulong count)=>count<=9;
    // 566cb0..566cdc: signed compare after wrapping two absolute differences/sum.
    public static bool SmaiNearPoint(int selfX,int selfY,int pointX,int pointY)
    {
        int x=unchecked(selfX-pointX),y=unchecked(selfY-pointY);
        x=unchecked((x^(x>>31))-(x>>31)); y=unchecked((y^(y>>31))-(y>>31));
        return unchecked(x+y)<=96;
    }
}
