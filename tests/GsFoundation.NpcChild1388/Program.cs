using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
static class Program
{
    static int cases;static long checks;
    static void Check(bool v,string message="assertion"){checks++;if(!v)throw new Exception(message);}
    static void Throws<T>(Action f)where T:Exception{try{f();}catch(T){Check(true);return;}throw new Exception("Expected "+typeof(T).Name);}
    static void Run(string name,Action f){f();cases++;Console.WriteLine("PASS "+name);}
    static Recovered_RawNpcCommand Command(int n)=>new(n,~n,int.MinValue,int.MaxValue,n*17,-n);
    static void ConstructorSnapshot(Recovered_NpcQueue144cConstruction s)
    {
        var a=s.Recovered_CopyConstructorByteObservations();Check(a.Length==0x7a);
        for(int i=0;i<a.Length;i++)Check(i<120?a[i] is null:a[i]==0,"historical constructor observation");
    }
    static int Main()
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"constructor-contract.json")));
        Run("1388 constructor writes exactly two BYTEs",()=>{
            var s=Recovered_NpcChild1388.Recovered_ConstructAt5d7bbe();var a=s.Recovered_CopyByteObservations();Check(a.Length==0xbd);
            for(int i=0;i<a.Length;i++)Check(i==0xb9||i==0xbc?a[i]==0:a[i]is null);Check(a.Count(x=>x is null)==187);
            var w=s.Recovered_CopySourceWrites();var expected=doc.RootElement.GetProperty("constructors")[0].GetProperty("writes");Check(w.Length==2);
            for(int i=0;i<2;i++){Check(w[i].SourceSite==expected[i].GetProperty("site").GetInt32());Check(w[i].Offset==expected[i].GetProperty("offset").GetInt32());Check(w[i].Width==1&&w[i].Value==0);}
        });
        Run("complete local helper call and owned observations",()=>{
            var s=Recovered_NpcChild1388.Recovered_ConstructAt5d7bbe();Check(s.Recovered_CopySourceCalls().Single()==new Recovered_Child1388Call(0x5d7bd7,0x5d758e,0xb8));
            var a=s.Recovered_CopyByteObservations();Array.Fill<byte?>(a,42);Check(s.Recovered_ReadByteObservation(0)is null&&s.Recovered_ReadByteObservation(0xb9)==0);
            var w=s.Recovered_CopySourceWrites();w[0]=default;Check(s.Recovered_CopySourceWrites()[0].Width==1);var c=s.Recovered_CopySourceCalls();c[0]=default;Check(s.Recovered_CopySourceCalls()[0].ThisOffset==0xb8);
            foreach(int i in new[]{-1,int.MinValue,0xbd,int.MaxValue})Throws<ArgumentOutOfRangeException>(()=>s.Recovered_ReadByteObservation(i));
        });
        Run("queue constructor distinguishes source unknowns from NEW CLR backing",()=>{
            var s=Recovered_NpcQueue144cConstruction.Recovered_ConstructAt5da9e8();ConstructorSnapshot(s);Check(s.OwnedRawQueue.Count==0&&s.OwnedRawQueue.RawHeadIndex==0);
            Check(s.OwnedRawQueue.Recovered_CopyPhysicalSlotsForInspection().All(x=>x==default));Check(!s.OwnedRawQueue.Recovered_TryPeekRaw(out _));
            Check(s.Recovered_CopySourceConstructorCalls().Single()==new Recovered_Child1388Call(0x5da9fb,0x5dab2a,0));
            var w=s.Recovered_CopySourceConstructorWrites();Check(w.SequenceEqual(new[]{new Recovered_Child1388Write(0x5dab36,0x78,1,0),new Recovered_Child1388Write(0x5dab3e,0x79,1,0)}));
        });
        Run("append/pop/reset preserve historical knownness while real storage changes",()=>{
            var s=Recovered_NpcQueue144cConstruction.Recovered_ConstructAt5da9e8();var q=s.OwnedRawQueue;var x=Command(7);Check(q.Recovered_StoreRaw(x)==Recovered_RawCommandStoreResult.StoredLocally);
            Check(q.Count==1&&q.Recovered_CopyPhysicalSlotsForInspection()[0]==x);ConstructorSnapshot(s);
            Check(q.Recovered_TryPopRaw(out var p)&&p==x);Check(q.Count==0&&q.RawHeadIndex==1);Check(q.Recovered_CopyPhysicalSlotsForInspection()[0]==x with{KindAt0x00=0});ConstructorSnapshot(s);
            q.Recovered_ClearCursors();Check(q.Count==0&&q.RawHeadIndex==0);Check(q.Recovered_CopyPhysicalSlotsForInspection()[0]==x with{KindAt0x00=0});ConstructorSnapshot(s);
            var a=s.Recovered_CopyConstructorByteObservations();Array.Fill<byte?>(a,12);ConstructorSnapshot(s);
        });
        Run("held queue performs full/wrap/order operations without changing sibling",()=>{
            var s=Recovered_NpcChildren1388And144c.Recovered_ConstructSourceOrder();var before=s.ChildAt1388.Recovered_CopyByteObservations();var q=s.QueueAt144c.OwnedRawQueue;
            for(int i=0;i<5;i++)Check(q.Recovered_StoreRaw(Command(i))==Recovered_RawCommandStoreResult.StoredLocally);Check(q.Recovered_StoreRaw(Command(9))==Recovered_RawCommandStoreResult.Full);
            for(int i=0;i<3;i++)Check(q.Recovered_TryPopRaw(out var x)&&x==Command(i));
            for(int i=5;i<8;i++)Check(q.Recovered_StoreRaw(Command(i))==Recovered_RawCommandStoreResult.StoredLocally);
            for(int i=3;i<8;i++)Check(q.Recovered_TryPopRaw(out var x)&&x==Command(i));
            Check(!q.Recovered_TryPopRaw(out _));Check(before.SequenceEqual(s.ChildAt1388.Recovered_CopyByteObservations()));ConstructorSnapshot(s.QueueAt144c);
        });
        Run("source-order group and independent owned instances",()=>{
            var a=Recovered_NpcChildren1388And144c.Recovered_ConstructSourceOrder();var b=Recovered_NpcChildren1388And144c.Recovered_ConstructSourceOrder();
            Check(!ReferenceEquals(a.ChildAt1388,b.ChildAt1388)&&!ReferenceEquals(a.QueueAt144c,b.QueueAt144c)&&!ReferenceEquals(a.QueueAt144c.OwnedRawQueue,b.QueueAt144c.OwnedRawQueue));
            Check(a.Recovered_CopySourceOrder().SequenceEqual(new[]{new Recovered_Child1388Call(0x5a9030,0x5d7bbe,0x1388),new Recovered_Child1388Call(0x5a9042,0x5da9e8,0x144c)}));
            a.QueueAt144c.OwnedRawQueue.Recovered_StoreRaw(Command(1));Check(b.QueueAt144c.OwnedRawQueue.Count==0);
        });
        Run("existing signed cursor/count safety restrictions retained",()=>{
            foreach(var (name,values) in new[]{("_count",new[]{-128,-1,6,127,int.MinValue,int.MaxValue}),("_head",new[]{-128,-1,5,127,int.MinValue,int.MaxValue})})
            foreach(int bad in values)
            {
                var s=Recovered_NpcQueue144cConstruction.Recovered_ConstructAt5da9e8();var q=s.OwnedRawQueue;
                typeof(Recovered_RawNpcCommandQueue).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(q,bad);
                Throws<InvalidOperationException>(()=>q.Recovered_StoreRaw(Command(0)));Throws<InvalidOperationException>(()=>q.Recovered_TryPeekRaw(out _));Throws<InvalidOperationException>(()=>q.Recovered_TryPopRaw(out _));Throws<InvalidOperationException>(()=>q.Recovered_ClearCursors());ConstructorSnapshot(s);
            }
        });
        Run("constructor trace outputs are independently owned",()=>{
            var s=Recovered_NpcQueue144cConstruction.Recovered_ConstructAt5da9e8();var w=s.Recovered_CopySourceConstructorWrites();w[0]=default;Check(s.Recovered_CopySourceConstructorWrites()[0].Offset==0x78);
            var c=s.Recovered_CopySourceConstructorCalls();c[0]=default;Check(s.Recovered_CopySourceConstructorCalls()[0].TargetEntry==0x5dab2a);
            var g=Recovered_NpcChildren1388And144c.Recovered_ConstructSourceOrder();var o=g.Recovered_CopySourceOrder();o[0]=default;Check(g.Recovered_CopySourceOrder()[0].ThisOffset==0x1388);
        });
        Run("no imported state, broader initialization or execution API",()=>{
            foreach(var t in new[]{typeof(Recovered_NpcChild1388),typeof(Recovered_NpcQueue144cConstruction),typeof(Recovered_NpcChildren1388And144c)})
            {Check(t.GetConstructors().Length==0);Check(!t.GetProperties().Any(p=>p.SetMethod?.IsPublic==true));Check(!t.GetMethods().Any(m=>m.Name.Contains("Ready")||m.Name.Contains("Execute")||m.Name.Contains("Authenticate")));}
        });
        Run("seeded live queue mutations never reclassify source constructor slots",()=>{
            var s=Recovered_NpcQueue144cConstruction.Recovered_ConstructAt5da9e8();var q=s.OwnedRawQueue;var oracle=new Queue<Recovered_RawNpcCommand>();var rng=new Random(0x5d7bbe);
            for(int n=0;n<3000;n++)
            {
                switch(rng.Next(3))
                {
                    case 0:var x=Command(n);var result=q.Recovered_StoreRaw(x);if(oracle.Count<5){Check(result==Recovered_RawCommandStoreResult.StoredLocally);oracle.Enqueue(x);}else Check(result==Recovered_RawCommandStoreResult.Full);break;
                    case 1:bool popped=q.Recovered_TryPopRaw(out var y);Check(popped==(oracle.Count>0));if(popped)Check(y==oracle.Dequeue());break;
                    default:q.Recovered_ClearCursors();oracle.Clear();break;
                }
                Check(q.Count==oracle.Count&&q.Recovered_CopyPendingRaw().SequenceEqual(oracle));ConstructorSnapshot(s);
            }
        });
        Run("repeated child instances retain all 187 unwritten bytes",()=>{
            for(int n=0;n<1000;n++){var s=Recovered_NpcChild1388.Recovered_ConstructAt5d7bbe();for(int i=0;i<0xbd;i++)Check(i==0xb9||i==0xbc?s.Recovered_ReadByteObservation(i)==0:s.Recovered_ReadByteObservation(i)is null);}
        });
        Console.WriteLine($"PASS {cases} scenarios / {checks} assertions");return 0;
    }
}
