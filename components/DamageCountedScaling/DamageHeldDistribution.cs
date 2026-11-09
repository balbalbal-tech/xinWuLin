using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
public readonly record struct HeldDamageEntry(int NpcIndex, int ClassificationKey);
public interface IHeldDamageEntries
{
    int ReadCount52cf82();
    HeldDamageEntry ReadEntry52cfbc(int index);
}
public interface IHeldDamageNpc
{
    void Write60abe0(int attribute,int value,int mode);
    int ReadIdentity4b9eca();
}
public sealed partial class DamageCountedScaling
{
    public bool HeldStarted {get;private set;}
    public bool ReachedTeamDistribution {get;private set;}
    public int? HeldRemainingBudget {get;private set;}
    public int? HeldRemainingCount {get;private set;}
    public void ContinueNonNullHeldAt5caa7b(IHeldDamageEntries owner,Func<int,int> targetAttribute,
        Func<int,sbyte> classification5d716e,Func<int,IHeldDamageNpc?> lookup4bb42e,
        Action<IHeldDamageNpc,byte[],int> notify64844a)
    {
        if(!ManaCompleted||Faulted||PostManaStarted||HeldStarted)
            throw new InvalidOperationException("Non-null held branch not reached or replayed.");
        ArgumentNullException.ThrowIfNull(owner);HeldStarted=true;
        int Group(sbyte type)=>type==0?0:type==1?1:2;
        try
        {
            if(Amount>0&&owner.ReadCount52cf82()!=0)
            {
                int percent=targetAttribute(0x16c);
                if(percent!=0)
                {
                    int[] counts=new int[3];
                    for(int i=0;i<owner.ReadCount52cf82();i++)
                    {
                        int group=Group(classification5d716e(owner.ReadEntry52cfbc(i).ClassificationKey));
                        counts[group]=unchecked(counts[group]+1);
                    }
                    int selected=counts[0]>0?0:counts[1]>0?1:2;
                    int budget=unchecked((int)(unchecked(Amount*(long)percent)/100));
                    HeldRemainingBudget=budget;HeldRemainingCount=counts[selected];
                    for(int i=0;i<owner.ReadCount52cf82();i++)
                    {
                        int group=Group(classification5d716e(owner.ReadEntry52cfbc(i).ClassificationKey));
                        if(group!=selected)continue;
                        var npc=lookup4bb42e(owner.ReadEntry52cfbc(i).NpcIndex);
                        if(npc is null)continue; // no rebalancing/count decrement for missing NPC
                        int divisor=counts[selected];
                        if(divisor==0||(budget==int.MinValue&&divisor==-1))
                            throw new NotSupportedException("Original idiv fault domain after mutable enumeration.");
                        int share=budget/divisor;
                        npc.Write60abe0(2,unchecked(-share),1);
                        budget=unchecked(budget-share);counts[selected]=unchecked(divisor-1);
                        HeldRemainingBudget=budget;HeldRemainingCount=counts[selected];
                        Amount=unchecked(Amount-(long)share);
                        byte[] message=new byte[10];message[0]=0x35;
                        BinaryPrimitives.WriteInt32LittleEndian(message.AsSpan(1),npc.ReadIdentity4b9eca());
                        BinaryPrimitives.WriteInt32LittleEndian(message.AsSpan(5),share);message[9]=2;
                        notify64844a(npc,message,100);
                    }
                }
            }
            ReachedTeamDistribution=true; // exact5cae3c; do NOT skip team branch to B5
        }
        catch{Faulted=true;throw;}
    }
}
