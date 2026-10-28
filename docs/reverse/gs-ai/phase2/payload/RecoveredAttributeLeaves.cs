namespace GsAiStaticRecovery;

// Pure scalar excerpts, not the callbacks or final HP outcome.
public static class RecoveredAttributeLeaves
{
    // 60abe0..60acf7 only. Other fields and post-write effects excluded.
    public static int PrefixWrite(int oldValue,int value,bool add)
    {
        if(!add)return value;
        int sum=unchecked(oldValue+value);
        if(oldValue>0&&value>0)return sum>0?sum:int.MaxValue;
        if(oldValue<0&&value<0)return sum<0?sum:int.MinValue;
        return sum;
    }

    // 5c3062..5c3139: raw request, before positivity gates, storage and clamp.
    public static int WhenDoSkillRawRequest(int attr2,int attr7e,int attr15a)
    {
        int part=attr2>10000 ? unchecked((attr2/1000)*attr7e)
                            : unchecked(attr2*attr7e)/1000;
        return unchecked(part+attr15a);
    }
}
