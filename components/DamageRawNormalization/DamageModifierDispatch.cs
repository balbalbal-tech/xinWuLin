using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
public enum ModifierDispatchStop { Ready, PostHandler, UnknownBinding, PostLoop, Faulted }
// Reached ordinary item loop, AFTER the original effect-wide entry gates/context.
// Finite immutable copied items; no claim about concurrent native pointer mutation.
public sealed class DamageModifierDispatch
{
    private readonly byte[] items;private readonly int count;private readonly bool removal;
    private readonly DamageModifierMaps target;private readonly DamageModifierAdmission fixedRules;
    public int Index{get;private set;}
    public ModifierDispatchStop Stop{get;private set;}
    private int currentId; private readonly int removalArgument6;
    public DamageModifierDispatch(ReadOnlySpan<byte> source,int signedCount,bool removal,
        DamageModifierMaps target,DamageModifierAdmission fixedRules,int removalArgument6)
    {
        if(signedCount<0||signedCount>20||source.Length<signedCount*8)
            throw new ArgumentException("NEW finite complete item domain.");
        items=source[..(signedCount*8)].ToArray();count=signedCount;this.removal=removal;
        this.target=target;this.fixedRules=fixedRules;this.removalArgument6=removalArgument6;
        Stop=count==0?ModifierDispatchStop.PostLoop:ModifierDispatchStop.Ready;
    }
    private void Advance(){Index++;Stop=Index==count?ModifierDispatchStop.PostLoop:ModifierDispatchStop.Ready;}
    public void DispatchCurrent(Func<int,int> exists5d740e,Func<int,int> type5d7250)
    {
        if(Stop!=ModifierDispatchStop.Ready)throw new InvalidOperationException("NEW no replay across handler boundary.");
        currentId=BinaryPrimitives.ReadInt16LittleEndian(items.AsSpan(Index*8));
        if(currentId<=0||currentId>0x281){Advance();return;}
        if(currentId is not (368 or 369 or 445 or 446)){Stop=ModifierDispatchStop.UnknownBinding;return;}
        int mode=removal?1:0;
        try
        {
            if(removal)target.Write60abe0(0x12b,removalArgument6,0);
            int value=BinaryPrimitives.ReadInt32LittleEndian(items.AsSpan(Index*8+4));
            switch(currentId)
            {
                case 368:target.Apply7292ce(value,mode,exists5d740e);break;
                case 369:target.Apply729364(value,mode,type5d7250);break;
                case 445:target.Apply729448(value,mode,type5d7250);break;
                case 446:target.Apply729546(value,mode,type5d7250);break;
                default:Stop=ModifierDispatchStop.UnknownBinding;return;
            }
            if(removal)Advance();else Stop=ModifierDispatchStop.PostHandler;
        }
        catch{Stop=ModifierDispatchStop.Faulted;throw;}
    }
    public void ContinueFixedSourceTail()
    {
        if(Stop!=ModifierDispatchStop.PostHandler)throw new InvalidOperationException("Expected post-handler boundary.");
        // Fixed source has no history rule for these four IDs. No AC0 creation,
        // whether the original stack28 history flag is zero or nonzero.
        if(!fixedRules.IsMissingModifierRule(currentId))throw new InvalidOperationException();
        Advance(); // effect-wide post-loop refresh/notifications remain separate
    }
}
