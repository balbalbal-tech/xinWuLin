namespace Jianxia2.SourceComponents;
public interface IDamageRawSource
{
    int ReadAttribute(int id);
    void Write60abe0(int id,int value,int mode);
    bool Contains4f3858(int containerOffset,int key);
    int Read4f3770(int containerOffset,int key);
}
public sealed class DamageRawNormalization
{
    public int Raw308 {get;private set;}
    public int? Basis274 {get;private set;}
    public bool Started {get;private set;}
    public bool SplitStarted {get;private set;}
    public bool Complete {get;private set;}
    public bool Faulted {get;private set;}
    public DamageRawNormalization(int reachedRaw308){Raw308=reachedRaw308;}
    public void RunReached5c89f0(IDamageRawSource source,Func<int> targetKind15c,
        Func<int,int> family5d739c,int reachedSkillId334,int reachedEffectId30c,
        int reachedBonus324,int stack18,int stack30)
    {
        if(Started)throw new InvalidOperationException("Raw normalization cannot be replayed.");
        Started=true;
        void Modify(int offset,int key)
        {
            if(source.Contains4f3858(offset,key))
            {
                int value=source.Read4f3770(offset,key);
                Raw308=unchecked(Raw308+unchecked(value*Raw308)/100);
            }
        }
        try
        {
            if((source.ReadAttribute(0xc1)&2)!=0&&source.ReadAttribute(0x169)!=0)
            {
                Raw308=unchecked(Raw308*unchecked(100+source.ReadAttribute(0x169)))/100;
                source.Write60abe0(0x169,0,0);
            }
            int family=family5d739c(reachedSkillId334);
            // A zero family intentionally visits key0 twice, without deduplication.
            foreach(int key in new[]{0,family})
            {
                Modify(0x9c0,key);
                if(targetKind15c()>=0&&targetKind15c()<=4)Modify(0x9f0,key);
                if(targetKind15c()==5)Modify(0xa20,key);
            }
            if(reachedEffectId30c==11)reachedBonus324=0;
            int factor=unchecked(100+reachedBonus324-stack18);
            int basis=unchecked(unchecked(Raw308*factor)/100-stack30);
            Basis274=basis>0?basis:1;
            Complete=true;
        }
        catch{Faulted=true;throw;}
    }
    public DamageSplitResult? ContinueSplitAt5c8e24(int selector314,IDamageSplitActor source,IDamageSplitActor target)
    {
        if(!Complete||Faulted||SplitStarted)throw new InvalidOperationException("Completed normalization required.");
        SplitStarted=true;
        try{return DamageSplitDefense.RunReached5c8e24(Basis274!.Value,selector314,source,target);}
        catch{Faulted=true;throw;}
    }
}
