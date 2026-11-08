namespace Jianxia2.SourceComponents;
public sealed partial class NonPlayerDefenseRefresh
{
    // Reached5c52d6 after prior gates and record44 mutation. Returns stack item+4;
    // does not register/activate it or treat raw Lua Z as the processed record44.
    public int PrepareReachedAbsorbStateValue(int effectId,int processedRecord44,int skillSelector6,int stack18)
    {
        if(effectId!=0x172&&effectId!=0x173)throw new NotSupportedException("Only the two verified absorption effect IDs.");
        int attribute=skillSelector6 switch {8 or 9=>0x4e,10 or 11=>0x4f,12 or 13=>0x4b,_=>-1};
        if(attribute>=0){int percent=unchecked(100+words[attribute]-stack18);return unchecked(processedRecord44*percent)/100;}
        int scale=unchecked(100-stack18);
        // Native default path differs: signed64 multiply/divide then truncate32.
        return unchecked((int)(((long)processedRecord44*scale)/100));
    }
}
