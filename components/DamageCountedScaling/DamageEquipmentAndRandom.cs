namespace Jianxia2.SourceComponents;
public interface IDamageEquipmentOwner { int Query76997c(int selector); }
public interface IDamageEquipmentItem { byte ReadType74cf86(); }
public enum DamageAfterRandom { BeforePositiveEffectAt5ca8d1, BypassTo5cb2f0 }
public sealed partial class DamageCountedScaling
{
    public bool EquipmentStarted { get; private set; }
    public bool EquipmentCompleted { get; private set; }
    public DamageAfterRandom? NextBoundary { get; private set; }
    public void ContinueAt5ca5fe(Func<int,int> sourceAttribute, Func<int,int> targetAttribute,
        Func<IDamageEquipmentOwner?> resolve5ffb94, Func<int,IDamageEquipmentItem?> lookup4f3e80,
        Func<uint,uint> randF628c6)
    {
        if (!DifferenceCompleted || Faulted || EquipmentStarted)
            throw new InvalidOperationException("Equipment stage requires the previous phase once.");
        EquipmentStarted=true;
        try
        {
            int flat=0, baseBonus=0;
            if(EffectId!=11) { flat=sourceAttribute(0xe2);baseBonus=sourceAttribute(0x90); }
            if(flat!=0 || baseBonus!=0)
            {
                var owner=resolve5ffb94();
                if(owner is not null)
                {
                    int index=owner.Query76997c(2); // actual dependency, NOT a direct slot->item cast
                    if(index>0)
                    {
                        var item=lookup4f3e80(index);
                        if(item is not null)
                        {
                            if(item.ReadType74cf86()==1)
                            {
                                Amount=unchecked(Amount+(long)flat);
                                Amount=unchecked(Amount-(long)targetAttribute(0xe1));
                            }
                            int mask=sourceAttribute(0x33);
                            byte type=item.ReadType74cf86(); // deliberately not cached
                            if(((mask>>(type&31))&1)!=0)
                            {
                                int factor=sourceAttribute(0x91);if(factor==0)factor=100;
                                int bonus=unchecked(baseBonus*factor)/100;
                                Amount=unchecked(Amount+(long)bonus);
                            }
                        }
                    }
                }
            }
            int chance=Math.Max(0,unchecked(targetAttribute(0xdf)-sourceAttribute(0xe0)));
            if(unchecked((int)randF628c6(100))<chance) Amount/=2;
            int doubleChance=targetAttribute(0x18b);
            if(unchecked((int)randF628c6(100))<doubleChance) Amount=unchecked(Amount<<1);
            NextBoundary=Amount>0 && EffectId is 10 or 11 or 9
                ? DamageAfterRandom.BeforePositiveEffectAt5ca8d1 : DamageAfterRandom.BypassTo5cb2f0;
            EquipmentCompleted=true;
        }
        catch { Faulted=true;throw; }
    }
}
