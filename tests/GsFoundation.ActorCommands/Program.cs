using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using R = Jianxia2.Server.GS.Actors.Recovered_RawCommandStoreResult;

int assertions=0,scenarios=0;
void Check(bool value,string message){assertions++;if(!value)throw new Exception(message);}
void Run(string name,Action test){int n=assertions;test();scenarios++;Console.WriteLine($"PASS {name}: {assertions-n:N0} assertions");}
Recovered_RawNpcCommand Value(int n)=>new(n,n+1,n+2,n+3,n+4,n+5);
void Store(Recovered_RawNpcCommandQueue q,Recovered_RawNpcCommand c)=>Check(q.Recovered_StoreRaw(c)==R.StoredLocally,"local storage only");
void Pop(Recovered_RawNpcCommandQueue q,Recovered_RawNpcCommand c)=>Check(q.Recovered_TryPopRaw(out var actual)&&actual==c,"pop returns previous value; not execution");
void Throws(Action a){bool caught=false;try{a();}catch(InvalidOperationException){caught=true;}Check(caught,"NEW corrupt cursor rejection");}
int NativeTail(int head,int count)
{
    int sum=head+count;
    long product=(long)sum*0x66666667;
    int high=(int)(product>>32);
    int quotient=(high>>1)-(sum>>31);
    return sum-(quotient*4+quotient);
}
int NativeAdvance(int head)
{
    byte advanced=(byte)(head+1);
    short product=(short)((sbyte)advanced*(sbyte)0x67);
    byte high=(byte)((ushort)product>>8);
    int quotient=((sbyte)high>>1)-((sbyte)advanced>>7);
    return advanced-(quotient*4+quotient);
}
Run("ELF-backed layout and explicit unimplemented upper boundaries",()=>{
    using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"actor-command-contract.json")));
    var p=d.RootElement;var q=p.GetProperty("queue");
    Check(p.GetProperty("elfSha256").GetString()=="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf","pin");
    Check(q.GetProperty("capacity").GetInt32()==Recovered_RawNpcCommandQueue.Capacity,"capacity5");
    Check(q.GetProperty("slotStride").GetInt32()==Recovered_RawNpcCommandQueue.NativeSlotBytes,"slot24");
    Check(q.GetProperty("wordOffsets").EnumerateArray().Select(x=>x.GetInt32()).SequenceEqual(new[]{0,4,8,12,16,20}),"six word offsets");
    foreach(var f in p.GetProperty("functions").EnumerateArray()){
        int a=f.GetProperty("entry").GetInt32();
        Check(f.GetProperty("exactDynamicSymbols").GetArrayLength()==(a==0x663bd4||a==0x663d08?1:0),"no invented queue/admission function names");
    }
    Check(p.GetProperty("consumer").GetProperty("popBeforeSecondOpaquePredicate").GetBoolean(),"pop is before second gate");
    Check(p.GetProperty("consumer").GetProperty("popDoesNotProveExecution").GetBoolean(),"pop not execute");
    Check(!p.GetProperty("upperAdmission").GetProperty("implemented").GetBoolean(),"no upper admission stub");
    Check(typeof(Recovered_RawNpcCommandQueue).Assembly.GetReferencedAssemblies().All(x=>x.Name!.StartsWith("System.",StringComparison.Ordinal)),"BCL only");
});
Run("instruction-derived modulo for every valid cursor combination",()=>{
    for(int h=0;h<5;h++){
        Check(NativeAdvance(h)==(h+1)%5,"byte multiply-high head wrap");
        for(int c=0;c<5;c++)Check(NativeTail(h,c)==(h+c)%5,"int multiply-high allocation tail");
    }
});
Run("fresh empty queue and zero-kind is not an empty sentinel",()=>{
    var q=new Recovered_RawNpcCommandQueue();
    Check(q.Count==0&&q.RawHeadIndex==0,"reset constructor cursors");
    for(int i=0;i<10;i++){
        Check(!q.Recovered_TryPeekRaw(out var peek)&&peek==default,"empty peek");
        Check(!q.Recovered_TryPopRaw(out var pop)&&pop==default,"empty pop");
        Check(q.Count==0&&q.RawHeadIndex==0,"empty operations preserve cursors");
    }
    Check(q.Recovered_CopyPendingRaw().Length==0,"no inactive data in pending snapshot");
    Check(q.Recovered_CopyPhysicalSlotsForInspection().All(x=>x==default),"NEW CLR initial zero slots, not a native claim");
    Store(q,default);Check(q.Recovered_TryPeekRaw(out var zero)&&zero==default&&q.Count==1,"zero-kind stored value is present by count");Pop(q,default);
});
Run("fixed capacity, full rejection and no overwrite/expansion",()=>{
    var q=new Recovered_RawNpcCommandQueue();
    for(int i=0;i<5;i++)Store(q,Value(i*10));
    var before=q.Recovered_CopyPhysicalSlotsForInspection();var pending=q.Recovered_CopyPendingRaw();
    for(int repeat=0;repeat<20;repeat++)Check(q.Recovered_StoreRaw(Value(999))==R.Full,"full result");
    Check(q.Count==5&&q.RawHeadIndex==0&&before.SequenceEqual(q.Recovered_CopyPhysicalSlotsForInspection()),"full leaves all fields unchanged");
    Check(pending.SequenceEqual(q.Recovered_CopyPendingRaw()),"full preserves pending order");
    for(int i=0;i<5;i++)Pop(q,Value(i*10));
    Check(q.Count==0&&q.RawHeadIndex==0,"five removals wrap head");
});
Run("wraparound FIFO and pop clears only kind word",()=>{
    var q=new Recovered_RawNpcCommandQueue();
    for(int i=0;i<5;i++)Store(q,Value(10*(i+1)));
    Pop(q,Value(10));Pop(q,Value(20));
    var old=q.Recovered_CopyPhysicalSlotsForInspection();
    Check(old[0]==(Value(10)with{KindAt0x00=0})&&old[1]==(Value(20)with{KindAt0x00=0}),"pop retains five operands");
    Check(q.RawHeadIndex==2&&q.Count==3,"head progression");
    Store(q,Value(60));Store(q,Value(70));
    Check(q.Recovered_CopyPendingRaw().SequenceEqual(new[]{Value(30),Value(40),Value(50),Value(60),Value(70)}),"FIFO across physical wrap");
    var slots=q.Recovered_CopyPhysicalSlotsForInspection();Check(slots[0]==Value(60)&&slots[1]==Value(70),"reuse exact native tail slots");
    for(int i=0;i<5;i++){Check(q.Recovered_TryPeekRaw(out var c)&&c==Value(30+10*i),"peek stable head");Pop(q,c);}
    Check(q.RawHeadIndex==2&&q.Count==0,"empty retains advanced head; no automatic reset");
    var emptyBefore=q.Recovered_CopyPhysicalSlotsForInspection();
    for(int i=0;i<10;i++)Check(!q.Recovered_TryPopRaw(out _),"repeat pop empty");
    Check(q.RawHeadIndex==2&&emptyBefore.SequenceEqual(q.Recovered_CopyPhysicalSlotsForInspection()),"empty pop changes no slots");
    Store(q,Value(80));Check(q.Recovered_CopyPhysicalSlotsForInspection()[2]==Value(80),"empty enqueue starts at retained head");
});
Run("Clear resets cursors only; stale slots never become pending",()=>{
    var q=new Recovered_RawNpcCommandQueue();for(int i=0;i<5;i++)Store(q,Value(10*i));
    Pop(q,Value(0));Pop(q,Value(10));
    var slots=q.Recovered_CopyPhysicalSlotsForInspection();q.Recovered_ClearCursors();q.Recovered_ClearCursors();
    Check(q.Count==0&&q.RawHeadIndex==0,"clear both cursors");
    Check(slots.SequenceEqual(q.Recovered_CopyPhysicalSlotsForInspection()),"clear retains every physical word");
    Check(q.Recovered_CopyPendingRaw().Length==0&&!q.Recovered_TryPeekRaw(out _)&&!q.Recovered_TryPopRaw(out _),"no stale data leakage through pending/peek/pop");
    var fresh=new Recovered_RawNpcCommand(-8,int.MinValue,0,int.MaxValue,-1,987654321);Store(q,fresh);
    Check(q.Recovered_CopyPhysicalSlotsForInspection()[0]==fresh,"all six words overwrite old slot");
    Check(q.Recovered_CopyPendingRaw().SequenceEqual(new[]{fresh}),"only newly stored command pending");
    Pop(q,fresh);Check(!q.Recovered_TryPopRaw(out _),"old slots do not return after new head drained");
});
Run("owned snapshots and returned values never alias mutable queue storage",()=>{
    var q=new Recovered_RawNpcCommandQueue();Store(q,Value(12));Store(q,Value(34));
    var physical=q.Recovered_CopyPhysicalSlotsForInspection();var pending=q.Recovered_CopyPendingRaw();
    Check(q.Recovered_TryPeekRaw(out var original),"peek present");
    var changed=original with{KindAt0x00=999};physical[0]=changed;pending[0]=changed;
    Check(q.Recovered_TryPeekRaw(out var still)&&still==Value(12),"mutated snapshots do not mutate queue");
    Check(!ReferenceEquals(physical,q.Recovered_CopyPhysicalSlotsForInspection())&&!ReferenceEquals(pending,q.Recovered_CopyPendingRaw()),"new owned arrays");
    q.Recovered_ClearCursors();for(int i=0;i<5;i++)Store(q,Value(100+i));
    Check(original==Value(12)&&pending[1]==Value(34),"past copies survive clear/reuse");
});
Run("all six fields preserve cartesian int32 boundary values",()=>{
    var q=new Recovered_RawNpcCommandQueue();int[] edges=[int.MinValue,-1,0,1,int.MaxValue];
    foreach(int a in edges)foreach(int b in edges)foreach(int c in edges)foreach(int d in edges)foreach(int e in edges)foreach(int f in edges){
        var value=new Recovered_RawNpcCommand(a,b,c,d,e,f);Store(q,value);
        Check(q.Recovered_TryPeekRaw(out var peek)&&peek==value,"all raw bit patterns");Pop(q,value);
    }
    Check(q.Count==0,"all edge records drained");
});
Run("raw storage does not apply game-kind clear/reject/execute policies",()=>{
    var q=new Recovered_RawNpcCommandQueue();foreach(int kind in new[]{8,9,0x1a,-1,int.MaxValue})Store(q,new(kind,1,2,3,4,5));
    Check(q.Count==5&&q.Recovered_CopyPendingRaw().Select(x=>x.KindAt0x00).SequenceEqual(new[]{8,9,0x1a,-1,int.MaxValue}),"raw storage is not packet admission");
    // 8/9 clear in the original UPPER admission layer, not inside native queue storage.
});
Run("100,000 random operations versus independent native-arithmetic/list oracle",()=>{
    var random=new Random(0x5daa0c);var q=new Recovered_RawNpcCommandQueue();var list=new List<Recovered_RawNpcCommand>();
    var physical=new Recovered_RawNpcCommand[5];int head=0;
    int RandWord()=>unchecked((int)random.NextInt64(int.MinValue,(long)int.MaxValue+1));
    for(int n=0;n<100000;n++){
        int action=random.Next(12);
        if(action<6){
            var value=new Recovered_RawNpcCommand(RandWord(),RandWord(),RandWord(),RandWord(),RandWord(),RandWord());
            var result=q.Recovered_StoreRaw(value);
            if(list.Count==5)Check(result==R.Full,"model full");
            else{Check(result==R.StoredLocally,"model stores");physical[NativeTail(head,list.Count)]=value;list.Add(value);}
        }else if(action<9){
            bool got=q.Recovered_TryPopRaw(out var value);Check(got==(list.Count>0),"model pop presence");
            if(got){Check(value==list[0],"model pop value");physical[head]=physical[head]with{KindAt0x00=0};head=NativeAdvance(head);list.RemoveAt(0);}
            else Check(value==default,"empty output reset");
        }else if(action<11){
            bool got=q.Recovered_TryPeekRaw(out var value);Check(got==(list.Count>0)&&value==(list.Count>0?list[0]:default),"model peek");
        }else{q.Recovered_ClearCursors();head=0;list.Clear();}
        Check(q.Count==list.Count&&q.RawHeadIndex==head,"model cursors");
        Check(q.Recovered_CopyPendingRaw().SequenceEqual(list),"model pending list");
        Check(q.Recovered_CopyPhysicalSlotsForInspection().SequenceEqual(physical),"model physical residual words");
    }
});
Run("NEW corrupt cursors reject without importing/emulating unsafe native state",()=>{
    var flags=BindingFlags.Instance|BindingFlags.NonPublic;
    var count=typeof(Recovered_RawNpcCommandQueue).GetField("_count",flags)!;
    var head=typeof(Recovered_RawNpcCommandQueue).GetField("_head",flags)!;
    var slots=typeof(Recovered_RawNpcCommandQueue).GetField("_slots",flags)!;
    foreach(var corrupt in new[]{(-1,0),(6,0),(255,0),(int.MinValue,0),(1,-1),(1,5),(1,int.MaxValue)}){
        var q=new Recovered_RawNpcCommandQueue();Store(q,Value(55));var before=q.Recovered_CopyPhysicalSlotsForInspection();
        // Test-only fault injection, not a public raw-state/unsafe-memory API.
        count.SetValue(q,corrupt.Item1);head.SetValue(q,corrupt.Item2);
        Throws(()=>q.Recovered_StoreRaw(Value(88)));Throws(()=>q.Recovered_TryPeekRaw(out _));Throws(()=>q.Recovered_TryPopRaw(out _));
        Throws(()=>q.Recovered_ClearCursors());Throws(()=>q.Recovered_CopyPendingRaw());Throws(()=>q.Recovered_CopyPhysicalSlotsForInspection());
        Check((int)count.GetValue(q)! ==corrupt.Item1&&(int)head.GetValue(q)! ==corrupt.Item2,"guards preserve corrupt cursor values for diagnosis");
        Check(((Recovered_RawNpcCommand[])slots.GetValue(q)!).SequenceEqual(before),"guards preserve raw storage");
    }
});
Console.WriteLine($"PASS {scenarios}/{scenarios} scenarios; {assertions:N0} assertions. Pure raw local storage only; pop/store are not admission or execution. No GS/native/Lua/network/runtime integration.");
