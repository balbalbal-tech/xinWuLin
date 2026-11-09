using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
public enum DamageAdmissionResult { GlobalGatePassedSkip, GlobalGateFailedExit, RecordRejectedSkip, RecordAcceptedAt5c6311, Finished }
public readonly record struct DamageAdmissionStep(DamageAdmissionResult Result,int RecordIndex);
// Reached5c60cb after5b5670. Holds real mutable record table, not copied probability/factor values.
public sealed class DamageRecordAdmission
{
    private readonly SkillEffectRecords records;private readonly int level;private readonly int[] order;
    private int position;private bool awaitingExecution,ended,busy;
    public int Remaining {get;private set;}
    public bool GlobalGatePassed {get;private set;}
    public bool Faulted {get;private set;}
    public IReadOnlyList<int> Order=>Array.AsReadOnly(order);
    public DamageRecordAdmission(SkillEffectRecords records,int level)
    {
        this.records=records;this.level=level;int count=records.Count(0,level);
        if(count<0||count>20)throw new ArgumentException("NEW complete count0..20 domain required.");
        Remaining=count;order=Enumerable.Range(0,count).ToArray();
        for(int pass=1;pass<=count-1;pass++)for(int i=0;i<=count-1-pass;i++)
            if(Read(order[i],0x3c)>Read(order[i+1],0x3c))(order[i],order[i+1])=(order[i+1],order[i]);
    }
    private int Read(int item,int offset)=>BinaryPrimitives.ReadInt32LittleEndian(records.CopyRecord(0,level,item).AsSpan(offset,4));
    public DamageAdmissionStep Next(Func<uint,uint> randF628c6)
    {
        if(busy||Faulted||awaitingExecution)throw new InvalidOperationException("NEW prior accepted record must reach continuation; no reentry/replay.");
        ArgumentNullException.ThrowIfNull(randF628c6);
        if(ended||position==order.Length)return new(DamageAdmissionResult.Finished,-1);
        busy=true;
        try
        {
            int index=order[position];int effect=Read(index,0x3c);
            if(effect==0)
            {
                int probability=Read(index,0x40);bool pass=unchecked((int)randF628c6(100))<probability;
                if(!pass){Remaining=0;ended=true;return new(DamageAdmissionResult.GlobalGateFailedExit,index);}
                GlobalGatePassed=true;Remaining=unchecked(Remaining-1);position++;
                return new(DamageAdmissionResult.GlobalGatePassedSkip,index);
            }
            if(!GlobalGatePassed)
            {
                int probability=Read(index,0x40);bool pass=unchecked((int)randF628c6(100))<probability;
                if(!pass){Remaining=unchecked(Remaining-1);position++;return new(DamageAdmissionResult.RecordRejectedSkip,index);}
            }
            awaitingExecution=true;
            return new(DamageAdmissionResult.RecordAcceptedAt5c6311,index);
        }
        catch{Faulted=true;throw;}
        finally{busy=false;}
    }
    // Caller must actually reach5cc925 after the unimplemented effect body; not a success assertion.
    public void ContinueReached5cc925(int observedRemaining)
    {
        if(!awaitingExecution||busy||Faulted)throw new InvalidOperationException("NEW accepted record continuation required.");
        Remaining=observedRemaining;awaitingExecution=false;position++;
    }
}
