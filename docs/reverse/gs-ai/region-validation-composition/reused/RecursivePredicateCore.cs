namespace GsAiStaticRecovery.RecursivePredicate;

// Pure static recovery; no production storage, original execution or AI enum claims.
public sealed class RecursivePredicateCore
{
    private readonly IPredicateRoots roots;
    public RecursivePredicateCore(IPredicateRoots roots)
        =>this.roots=roots??throw new ArgumentNullException(nameof(roots));

    // 5D0C1A..5D0D24. No native cycle check, recursion budget or depth limit exists.
    // Supported domain: finite observed recursion chain, valid accessed storage,
    // and enough stack. No equivalence for native/managed resource exhaustion.
    public int Predicate5D0C1A(IPredicateActorImage actor)
    {
        int index=actor.ReadI32(0xe8);
        IPredicatePoolImage? pool=roots.ReadPool5D0C30();
        IPredicateActorImage? linked=PoolLookup4BB42E(pool,index);
        if(linked!=null)
        {
            int actual=Dword08_4B9ECA(linked); // before original actor+EC read
            int expected=actor.ReadI32(0xec);
            if(actual==expected)return Predicate5D0C1A(linked);
        }
        if(Action5Or6_4D492A(actor)!=0)return 0;
        int c1=Attribute4D483A(actor,0xc1);
        if((c1&2)!=0)return 1;
        if((c1&0xc000)==0x4000)return 1;
        return (Attribute4D483A(actor,0xc2)&1)!=0?1:0;
    }

    // 4BB42E..4BB46B. Negative index skips capacity/base reads even with null pool.
    // Root load already occurred in the predicate caller. No extra null guards.
    public static IPredicateActorImage? PoolLookup4BB42E(IPredicatePoolImage? pool,int index)
    {
        if(index<0)return null;
        if(pool!.ReadCapacity08()<=index)return null; // signed count, equality rejects
        IPredicatePointerArrayImage? array=pool.ReadArray00();
        return array!.ReadActorAtByteOffset(((long)index)<<3);
    }

    // 4B9ECA..4B9EDB. Uninterpreted signed DWORD; equality compares original bits.
    public static int Dword08_4B9ECA(IPredicateActorImage actor)=>actor.ReadI32(8);

    // 4D492A..4D4971. Preserve second fresh action read when first is not5.
    public static int Action5Or6_4D492A(IPredicateActorImage actor)
    {
        if(ActionEquals4D4906(actor,5)!=0)return 1;
        return ActionEquals4D4906(actor,6)!=0?1:0;
    }

    // 4D4906..4D492A. Complete DWORD+140 equality getter; no guessed state names.
    public static int ActionEquals4D4906(IPredicateActorImage actor,int value)
        =>actor.ReadI32(0x140)==value?1:0;

    // 4D483A..4D4854. Native receiver is actor+1C0 in this predicate; flatten that
    // address projection, sign-extend index BEFORE x4 (not unchecked32 index*4).
    public static int Attribute4D483A(IPredicateActorImage actor,int index)
        =>actor.ReadI32(0x1c0L+(((long)index)<<2));
}
