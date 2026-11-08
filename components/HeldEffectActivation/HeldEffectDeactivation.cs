namespace Jianxia2.SourceComponents;
public readonly record struct DeactivationCall(ActivationRecord Record,int SignedCount,int Stack10,object? Stack18,int Stack20);
public sealed partial class HeldEffectActivation
{
    // Reached60d976. Does not unlink, destroy or resolve source NPCs.
    public void DisableReached60d976(Action<DeactivationCall> revoke710bfe)
    {
        if(busy||Faulted)throw new InvalidOperationException("NEW no reentry/replay after partial failure.");
        ArgumentNullException.ThrowIfNull(revoke710bfe);
        busy=true;CD4=0;
        try
        {
            for(int list=0;list<3;list++)
            {
                var current=lists[list].First;
                while(current is not null)
                {
                    var record=current.Value;
                    if(record.Active36!=0)
                    {
                        record.Active36=0;
                        revoke710bfe(new(record,unchecked((sbyte)record.Count34),1,null,0));
                    }
                    current=current.Next;
                }
            }
        }
        catch{Faulted=true;throw;}
        finally{busy=false;}
    }
}
