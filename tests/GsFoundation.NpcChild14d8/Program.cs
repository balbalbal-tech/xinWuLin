using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
static class Program
{
    static int cases;static long checks;
    static void Check(bool x,string why="assertion"){checks++;if(!x)throw new Exception(why);}
    static void Run(string n,Action a){a();cases++;Console.WriteLine("PASS "+n);}
    static void Throws<T>(Action a) where T:Exception {try{a();}catch(T){checks++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static Recovered_NpcChild14d8 Fresh()=>Recovered_NpcChild14d8.Recovered_ConstructAt6b2a58().State??throw new Exception("Construction failed");
    static Recovered_FreshTreeHeader[] Headers(Recovered_NpcChild14d8 x)=>[x.HeaderAt248,x.HeaderAt278,x.HeaderAt2a8,x.HeaderAt2e0];
    static void Header(Recovered_FreshTreeHeader h){Check(h.DwordAt08==0&&h.RootAt10 is null&&h.CountAt28==0);Check(ReferenceEquals(h.LeftAt18,h.HeaderAt08)&&ReferenceEquals(h.RightAt20,h.HeaderAt08));}
    static Recovered_Npc14d8Byte[] Oracle(JsonElement writes)
    {
        var a=Enumerable.Range(0,0x328).Select(i=>new Recovered_Npc14d8Byte(i,Recovered_Npc14d8Knowledge.Unknown,null,null)).ToArray();
        foreach(var w in writes.EnumerateArray())
        {
            if(w.GetProperty("region").GetString()!="child")continue;
            int o=w.GetProperty("offset").GetInt32(),n=w.GetProperty("width").GetInt32();var v=w.GetProperty("value");
            for(int i=0;i<n;i++)a[o+i]=v.ValueKind==JsonValueKind.Array
                ?new(o+i,v[0].GetString()=="child"?Recovered_Npc14d8Knowledge.ThisRelativeReference:Recovered_Npc14d8Knowledge.OwnedBackingReference,null,v[1].GetInt32())
                :new(o+i,Recovered_Npc14d8Knowledge.ScalarByte,v.GetInt32()==0?(byte)0:unchecked((byte)((uint)v.GetInt32()>>(8*i))),null);
        }
        return a;
    }
    static int Main()
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"construction-contract.json")));
        var proof=doc.RootElement.GetProperty("success");var sourceWrites=proof.GetProperty("writes");var oracle=Oracle(sourceWrites);
        Run("188 source-ordered writes match independently decoded contract",()=>{
            using var x=Fresh();var a=x.Recovered_CopyConstructorWrites();Check(a.Length==188&&sourceWrites.GetArrayLength()==188);
            for(int i=0;i<a.Length;i++){
                var w=sourceWrites[i];var v=w.GetProperty("value");var k=v.ValueKind!=JsonValueKind.Array?Recovered_Npc14d8Knowledge.ScalarByte:v[0].GetString()=="child"?Recovered_Npc14d8Knowledge.ThisRelativeReference:Recovered_Npc14d8Knowledge.OwnedBackingReference;
                Check(a[i].SourceSite==w.GetProperty("site").GetInt32());Check(a[i].Region==w.GetProperty("region").GetString());Check(a[i].Offset==w.GetProperty("offset").GetInt32());Check(a[i].Width==w.GetProperty("width").GetInt32());Check(a[i].Knowledge==k&&a[i].Value==(v.ValueKind==JsonValueKind.Array?v[1].GetInt32():v.GetInt32()));
            }
        });
        Run("six actual children then three fills then index then three fresh clears",()=>{
            using var x=Fresh();var a=x.Recovered_CopyConstructorCalls();var e=proof.GetProperty("calls").EnumerateArray().Where(w=>w.GetProperty("entry").GetInt32()==0x6b2a58).ToArray();Check(a.Length==13&&e.Length==13);
            for(int i=0;i<a.Length;i++){Check(a[i].SourceSite==e[i].GetProperty("site").GetInt32());Check(a[i].TargetEntry==e[i].GetProperty("target").GetInt32());Check(a[i].ThisOffset==e[i].GetProperty("thisValue")[1].GetInt32());}
            Check(a[2].TargetEntry==0x69ba7c&&a[3].TargetEntry==0x6bb7b2&&a[4].TargetEntry==0x4f5000&&a[5].TargetEntry==0x6bb84a);
        });
        Run("exact bounded knownness preserves 60 unwritten bytes",()=>{
            using var x=Fresh();var actual=x.Recovered_CopyConstructorByteObservations();Check(actual.Length==0x328);
            for(int i=0;i<actual.Length;i++)Check(actual[i]==oracle[i],"byte "+i);
            Check(actual.Count(x=>x.Knowledge==Recovered_Npc14d8Knowledge.Unknown)==60);
            Check(actual.Where(x=>x.Knowledge!=Recovered_Npc14d8Knowledge.ScalarByte).All(x=>x.Scalar is null));
            foreach(int i in new[]{0,1,2,3,0x234,0x235,0x236,0x237,0x2dc,0x2dd,0x2de,0x2df})Check(actual[i].Knowledge==Recovered_Npc14d8Knowledge.Unknown);
            Check(actual.Count(x=>x.Knowledge==Recovered_Npc14d8Knowledge.OwnedBackingReference)==8);
            Check(actual.Count(x=>x.Knowledge==Recovered_Npc14d8Knowledge.ThisRelativeReference)==64);
        });
        Run("four distinct trees and exact three-null-word vector remain held",()=>{
            using var x=Fresh();var hs=Headers(x);foreach(var h in hs)Header(h);
            Check(hs.Distinct().Count()==4&&hs.Select(h=>h.HeaderAt08).Distinct().Count()==4);
            Check(x.VectorAt310.PointerAt00 is null&&x.VectorAt310.PointerAt08 is null&&x.VectorAt310.PointerAt10 is null);
            Check(Headers(x).Zip(hs).All(p=>ReferenceEquals(p.First,p.Second)));
            var tail=x.Recovered_CopyConstructorWrites().TakeLast(13).ToArray();Check(tail.All(w=>w.Offset<0x2e0));
            foreach(var h in hs){Check(h.Recovered_CopyUnwrittenPrefix00To07().All(b=>b is null));Check(h.Recovered_CopyUnwrittenPadding0cTo0f().All(b=>b is null));}
        });
        Run("actual owned 512-byte pair array uses all 64 identity entries including zero",()=>{
            using var x=Fresh();var b=x.Recovered_CopyBackingBytes();Check(b.Length==512&&x.SourceCapacityAt240==64&&x.SourceCountAt244==0);
            for(int i=0;i<64;i++){Check(BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(i*8,4))==i);Check(BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(i*8+4,4))==i);var r=x.Recovered_GetIndexReference(i);Check(r.LogicalByteOffset==i*8);Check(x.Recovered_ReadIndexEntry(r)==new Recovered_Npc14d8IndexPair(i,i));}
            Check(x.Accounting==new Recovered_Npc14d8Accounting(1,1,512,512,512));
        });
        Run("every logical-byte budget boundary is fail-before-publication",()=>{
            for(int limit=0;limit<=513;limit++){
                var r=Recovered_NpcChild14d8.Recovered_ConstructAt6b2a58(new(limit));
                if(limit<512){Check(r.State is null&&r.Failure==Recovered_Npc14d8AllocationFailure.LogicalByteBudget);Check(r.Accounting==new Recovered_Npc14d8Accounting(1,0,0,0,0));}
                else{Check(r.State is not null&&r.Failure==Recovered_Npc14d8AllocationFailure.None);r.State!.Dispose();}
            }
        });
        Run("single allocation ordinal and request budgets reject without usable partial state",()=>{
            foreach(var p in new[]{new Recovered_Npc14d8AllocationPolicy(512,0),new(512,1,true),new(long.MaxValue,int.MaxValue,true)}){
                var r=Recovered_NpcChild14d8.Recovered_ConstructAt6b2a58(p);Check(r.State is null);Check(r.Failure==(p.MaximumLogicalRequests==0?Recovered_Npc14d8AllocationFailure.RequestBudget:Recovered_Npc14d8AllocationFailure.InjectedFailure));Check(r.Accounting==new Recovered_Npc14d8Accounting(1,0,0,0,0));
            }
            using var large=Recovered_NpcChild14d8.Recovered_ConstructAt6b2a58(new(long.MaxValue,int.MaxValue)).State!;Check(large.Accounting.CumulativeLogicalBytes==512);
        });
        Run("invalid policy and signed reference bounds have explicit NEW guards",()=>{
            Throws<ArgumentOutOfRangeException>(()=>Recovered_NpcChild14d8.Recovered_ConstructAt6b2a58(new(-1)));
            Throws<ArgumentOutOfRangeException>(()=>Recovered_NpcChild14d8.Recovered_ConstructAt6b2a58(new(512,-1)));
            using var x=Fresh();foreach(int i in new[]{int.MinValue,-1,64,int.MaxValue})Throws<ArgumentOutOfRangeException>(()=>x.Recovered_GetIndexReference(i));
            Throws<ArgumentNullException>(()=>x.Recovered_ReadIndexEntry(null!));
        });
        Run("copy ownership cannot mutate byte backing or historical source facts",()=>{
            using var x=Fresh();var bytes=x.Recovered_CopyBackingBytes();Array.Fill(bytes,(byte)255);Check(x.Recovered_ReadIndexEntry(x.Recovered_GetIndexReference(31))==new Recovered_Npc14d8IndexPair(31,31));
            var obs=x.Recovered_CopyConstructorByteObservations();Array.Fill(obs,default);Check(x.Recovered_CopyConstructorByteObservations().SequenceEqual(oracle));
            var w=x.Recovered_CopyConstructorWrites();Array.Fill(w,default);Check(x.Recovered_CopyConstructorWrites().Length==188&&x.Recovered_CopyConstructorWrites()[0].SourceSite==0x4a27b8);
            var c=x.Recovered_CopyConstructorCalls();Array.Fill(c,default);Check(x.Recovered_CopyConstructorCalls()[0].TargetEntry==0x4a27ac);
        });
        Run("wrong-owner, double-release and use-after-release are rejected",()=>{
            var a=Fresh();using var b=Fresh();var ra=a.Recovered_GetIndexReference(0);var rb=b.Recovered_GetIndexReference(0);
            Throws<ArgumentException>(()=>a.Recovered_ReadIndexEntry(rb));Throws<ArgumentException>(()=>b.Recovered_ReadIndexEntry(ra));
            a.Dispose();Throws<ObjectDisposedException>(()=>a.Dispose());Throws<ObjectDisposedException>(()=>a.Recovered_ReadIndexEntry(ra));Throws<ObjectDisposedException>(()=>a.Recovered_GetIndexReference(0));Throws<ObjectDisposedException>(()=>a.Recovered_CopyBackingBytes());Throws<ObjectDisposedException>(()=>_ =a.HeaderAt248);
            Check(b.Recovered_ReadIndexEntry(rb)==new Recovered_Npc14d8IndexPair(0,0));
        });
        Run("NEW release accounting and trace are separate from constructor history",()=>{
            var x=Fresh();var w=x.Recovered_CopyConstructorWrites();var c=x.Recovered_CopyConstructorCalls();var bytes=x.Recovered_CopyBackingBytes();Check(x.Recovered_CopyNewDisposalEvents().Length==0);x.Dispose();
            Check(x.Accounting==new Recovered_Npc14d8Accounting(1,1,512,512,0));Check(x.Recovered_CopyConstructorWrites().SequenceEqual(w));Check(x.Recovered_CopyConstructorCalls().SequenceEqual(c));Check(x.Recovered_CopyConstructorByteObservations().SequenceEqual(oracle));
            Check(x.Recovered_CopyNewDisposalEvents().Length==1);var e=x.Recovered_CopyNewDisposalEvents();e[0]="changed";Check(x.Recovered_CopyNewDisposalEvents()[0].StartsWith("NEW"));Check(BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(504,4))==63);
        });
        Run("native null bool is ignored in source and is not managed failure success",()=>{
            var nativeNull=doc.RootElement.GetProperty("nativeNullReturn");Check(nativeNull.GetProperty("writes").GetArrayLength()==59);
            Check(doc.RootElement.GetProperty("conclusions").GetProperty("nullReturnIgnoredAtRoot").GetBoolean());
            Check(nativeNull.GetProperty("writes")[58].GetProperty("site").GetInt32()==0x6b2b72);
            var r=Recovered_NpcChild14d8.Recovered_ConstructAt6b2a58(new(FailFirstRequest:true));Check(r.State is null&&r.Failure!=Recovered_Npc14d8AllocationFailure.None);
        });
        Run("construction is not arbitrary pool/reset/native-hook readiness",()=>{
            using var x=Fresh();Check(!x.NativeAllocatorOrHooksExecuted&&!x.WholeNpcReady);Check(typeof(Recovered_NpcChild14d8).GetConstructors().Length==0);
            Check(!typeof(Recovered_NpcChild14d8).GetProperties().Any(p=>p.SetMethod?.IsPublic==true));
            foreach(var m in typeof(Recovered_NpcChild14d8).GetMethods())Check(!m.Name.Contains("AllocateIndex")&&!m.Name.Contains("Reset")&&!m.Name.Contains("Clear")&&!m.Name.Contains("1a28"));
        });
        Run("repeated construction preserves all byte facts and independent storage",()=>{
            object? previous=null;for(int n=0;n<1000;n++){using var x=Fresh();var bytes=x.Recovered_CopyConstructorByteObservations();for(int i=0;i<bytes.Length;i++)Check(bytes[i]==oracle[i]);foreach(var h in Headers(x))Header(h);Check(!ReferenceEquals(previous,x.HeaderAt248.HeaderAt08));previous=x.HeaderAt248.HeaderAt08;Check(x.Recovered_ReadIndexEntry(x.Recovered_GetIndexReference(n%64))==new Recovered_Npc14d8IndexPair(n%64,n%64));}
        });
        Run("previous Character state is neither borrowed nor modified",()=>{
            var prior=Recovered_CoreCharacterConstruction.Recovered_ConstructCharacterAt5ff9f8(0x12345678,765);
            var scalars=prior.ScalarFields;var unknown=prior.UnwrittenActorFields;var bytes=prior.Recovered_CopyLocationBlock70ToAb()!;var core=prior.CoreChildAt10;var index=prior.IndexNodeAtF0;
            using var x=Fresh();Check(prior.ScalarFields==scalars&&prior.UnwrittenActorFields==unknown);Check(prior.Recovered_CopyLocationBlock70ToAb()!.SequenceEqual(bytes));Check(ReferenceEquals(core,prior.CoreChildAt10)&&ReferenceEquals(index,prior.IndexNodeAtF0));
            foreach(var h in Headers(x))Check(!ReferenceEquals(h,core.TreeAt00)&&!ReferenceEquals(h,core.TreeAt30));
        });
        Run("parallel independent factories share no backing or sentinel",()=>{
            var values=new Recovered_NpcChild14d8[24];Parallel.For(0,values.Length,i=>values[i]=Fresh());Check(values.Select(x=>x.HeaderAt248.HeaderAt08).Distinct().Count()==24);
            for(int i=0;i<values.Length;i++){Check(values[i].Recovered_ReadIndexEntry(values[i].Recovered_GetIndexReference(i))==new Recovered_Npc14d8IndexPair(i,i));values[i].Dispose();}
        });
        Console.WriteLine($"PASS {cases} scenarios / {checks} assertions");return 0;
    }
}
