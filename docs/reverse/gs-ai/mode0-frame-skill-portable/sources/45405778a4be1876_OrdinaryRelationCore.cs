namespace GsAiStaticRecovery.Relations;

// Instruction-backed ordinary pointer relation + context cache control flow.
// No original table contents, tree implementation, enum guesses or Unity mapping.
public sealed class OrdinaryRelationCore
{
    private readonly IOrdinaryRelationNative n;
    public OrdinaryRelationCore(IOrdinaryRelationNative native)
        =>n=native??throw new ArgumentNullException(nameof(native));

    // 4c8dc8..4c8f09. Inputs must be valid nonnull actors: original dereferences
    // both before its later redundant null guards. Do not turn this into null-safe API.
    public int Relation4C8DC8(IRelationActorImage first,IRelationActorImage second)
    {
        if(first.ReadI32(0x15c)==7)
        {
            IRelationActorImage? replacement=n.PoolLookup4BB42E(first.ReadI32(0xe8));
            if(replacement!=null)first=replacement;
        }
        if(second.ReadI32(0x15c)==7)
        {
            IRelationActorImage? replacement=n.PoolLookup4BB42E(second.ReadI32(0xe8));
            if(replacement!=null)second=replacement;
        }
        if(first==null || second==null)return 1; // original late guards, not entry validation
        if(first.ReadContextD8()!=null && second.ReadContextD8()!=null)
        {
            // Checks and actual values are separate reads. Reload SECOND then FIRST.
            IRelationContextImage? secondContext=second.ReadContextD8();
            IRelationContextImage? firstContext=first.ReadContextD8();
            IRelationManagerImage manager=n.ReadManager4C8EB3();
            int relation=ContextRelation96A358(manager,firstContext,secondContext);
            if(relation!=1)return relation;
        }
        int row=first.ReadI32(0x15c),column=second.ReadI32(0x15c);
        IRelationTableImage table=n.ReadDefaultTable4C8EE8();
        long index=(((long)row)<<4)+(long)column; // signed extension, stride16; no clamp
        return table.ReadI32(index);
    }

    // 96a358..96a490. Signed64 threshold; only the FIRST threshold read zero short-circuits expiry.
    public int ContextRelation96A358(IRelationManagerImage manager,
        IRelationContextImage? first,IRelationContextImage? second)
    {
        if(first==null || second==null)return 0;
        if(ReferenceEquals(first,second))return 4;
        int key=PairKey96A6E6(first,second);
        object? found=n.Find9704E8(manager,ref key);
        object? end=n.End97050E(manager);
        if(n.IteratorEquals970528(ref found,ref end)!=0)return n.Fallback95D242(first);

        IRelationEntryImage firstEntry=n.Dereference97054A(ref found);
        bool usable=firstEntry.ReadI64(0x10)==0;
        if(!usable)
        {
            IRelationEntryImage secondEntry=n.Dereference97054A(ref found);
            long threshold=secondEntry.ReadI64(0x10); // second fresh read captured before manager load
            long current=manager.ReadI64(0);
            usable=threshold>current; // equality expires; signed compare, not unsigned or wall time
        }
        if(usable)
        {
            IRelationEntryImage valueEntry=n.Dereference97054A(ref found);
            return valueEntry.ReadI32(8);
        }
        n.Erase970560(manager,found);
        return n.Fallback95D242(first);
    }

    // 96a6e6..96a73f. Both getter calls retained; signed order, wrap32 shift+ADD.
    public int PairKey96A6E6(IRelationContextImage first,IRelationContextImage second)
    {
        int a=n.ContextIndex4B9EDC(first),b=n.ContextIndex4B9EDC(second);
        return a<b?unchecked((b<<16)+a):unchecked((a<<16)+b);
    }
}
