namespace Jianxia2.SourceComponents;

public static class DamageModifierStateValue
{
    // Reached value-selection branch of 5c4904. Output is BEFORE mutable710f22.
    // In particular this method does not activate a modifier map entry.
    public static int Prepare(int effectId,int processedRecord44,int stack18,
        Func<int> selector6,Func<int,int> receiverAttribute)
    {
        if(effectId==368||effectId==369)return processedRecord44;
        if(effectId!=445&&effectId!=446)
            throw new NotSupportedException("Only the four proven modifier effect IDs.");
        int attribute=selector6() switch
        {8 or 9=>0x4e,10 or 11=>0x4f,12 or 13=>0x4b,_=>-1};
        if(attribute>=0)
        {
            int scale=unchecked(100+receiverAttribute(attribute)-stack18);
            return unchecked(processedRecord44*scale)/100;
        }
        return unchecked((int)(((long)processedRecord44*unchecked(100-stack18))/100));
    }
}
