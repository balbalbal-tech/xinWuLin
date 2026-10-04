using Jianxia2.Server.GS;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Numerics;
using P = Jianxia2.Server.GS.Recovered_Mode0SetupProducer;
using F = Jianxia2.Server.GS.Recovered_Mode0SetupFields;

static class Program
{
    static int checks, scenarios, failures, concurrent;
    static readonly int[] Unread = Enumerable.Range(2,6).Concat(Enumerable.Range(12,5)).Concat(Enumerable.Range(21,21)).ToArray();
    static void Check(bool ok,string why) { Interlocked.Increment(ref checks); if(!ok)throw new Exception(why); }
    static void Reject<T>(Action action) where T:Exception { try{action();}catch(T){Check(true,typeof(T).Name);return;}throw new Exception("Expected "+typeof(T).Name); }
    static void Test(string name,Action action){action();scenarios++;Console.WriteLine("PASS "+name);}
    static uint Step(uint value)=>(uint)(((BigInteger)value*214013+2531011)&uint.MaxValue);
    static uint Encoding(uint value)
    {
        byte[] bytes=BitConverter.GetBytes(value); byte t=bytes[0];bytes[0]=bytes[3];bytes[3]=t;
        uint swapped=BinaryPrimitives.ReadUInt32LittleEndian(bytes);
        return (uint)(((BigInteger)(uint.MaxValue-swapped)+0x2e6d2399)&uint.MaxValue)^0x2e6d23cfU;
    }
    static Recovered_SetupStatePair PairAfter(uint before)=>new(Step(before),Step(Step(before)));
    static void Empty(P p)=>Check(p.NewBufferUsage==new Recovered_KgBufferUsage(0,0,0),"all actual KG_Buffer ownership released");
    static void CheckPayload(Recovered_Mode0SetupPayload output,Recovered_SetupStatePair expected)
    {
        Check(output.SourceStateOutputs==expected&&output.ReportedPayloadBytes==42,"actual source states and reported KG_Buffer size42");
        byte[] bytes=output.NewCopyPayload(); Check(bytes.Length==42&&bytes[0]==0x20&&bytes[1]==0,"exact source payload length and markers");
        Check(BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(17,4))==Encoding(expected.Outgoing)&&BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(8,4))==Encoding(expected.Incoming),"independent outer-byte/math encoding at exact offsets");
        Check(Unread.All(i=>bytes[i]==0),"only three source-unwritten regions receive NEW zero policy");
        Check(F.Recovered_TryProjectPeerFields(bytes,out var peer)&&peer==new Recovered_SetupStatePair(expected.Incoming,expected.Outgoing),"bounded receiver projects reverse peer directions, no auth claim");
    }
    static void Main()
    {
        Test("real buffer allocation before first explicit clock scalar and exact source write order",()=>
        {
            foreach(long clock in new[]{long.MinValue,-1L,0L,1L,int.MaxValue,1L<<31,(1L<<32)-1,1L<<32,(1L<<32)+1,long.MaxValue})
            {
                using var p=new P(clock);Check(p.NewGeneratorForTest==(false,null,0L),"construction samples no clock and consumes no scalar");Empty(p);
                var probe=new NewSetupTestProbe();using var output=p.NewProduceForTest(probe);var expected=PairAfter(unchecked((uint)clock));CheckPayload(output,expected);
                Check(p.NewBufferUsage==new Recovered_KgBufferUsage(1,1,50),"one real42-byte payload plus8-byte owned headroom");
                NewSetupStep[] order=[NewSetupStep.BufferAllocated,NewSetupStep.ExplicitClockScalarConsumed,NewSetupStep.FirstAdvanced,NewSetupStep.SecondAdvanced,NewSetupStep.Byte0Written,NewSetupStep.Byte1Written,NewSetupStep.FirstAt17Written,NewSetupStep.SecondAt8Written,NewSetupStep.NewRange2To8Filled,NewSetupStep.NewRange12To17Filled,NewSetupStep.NewRange21To42Filled,NewSetupStep.OwnershipTransferred];
                Check(!probe.Overflowed&&probe.Steps.AsSpan(0,probe.Count).SequenceEqual(order),"actual allocation/scalar/advance/write/NEW-fill/transfer order");
                var nextProbe=new NewSetupTestProbe();using var next=p.NewProduceForTest(nextProbe);CheckPayload(next,PairAfter(expected.Incoming));
                Check(Array.IndexOf(nextProbe.Steps,NewSetupStep.ExplicitClockScalarConsumed,0,nextProbe.Count)<0&&p.NewGeneratorForTest.Advances==4,"clock scalar consumed once; subsequent calls preserve sequence");
            }
        });
        Test("NEW poison fixture proves exact unread clearing without changing any source field",()=>
        {
            using var p=new P(0x01020304);var probe=new NewSetupTestProbe{SyntheticUnreadFill=0xa5};using var output=p.NewProduceForTest(probe);
            CheckPayload(output,PairAfter(0x01020304));var before=probe.BeforeZeroCopy!;var after=output.NewCopyPayload();
            for(int i=0;i<42;i++)Check(Unread.Contains(i)?before[i]==0xa5&&after[i]==0:before[i]==after[i],"each byte's source-written or NEW-cleared origin");
            byte[] copy=output.NewCopyPayload();Array.Fill(copy,(byte)0xff);CheckPayload(output,PairAfter(0x01020304));
            var detached=output.SourceStateOutputs with{Outgoing=0};Check(detached!=output.SourceStateOutputs,"caller can only change a detached scalar copy");
        });
        Test("same-ELF field consumer exact lengths markers inverses and unread-byte invariance",()=>
        {
            using var p=new P(0);using var output=p.Recovered_ProduceMode0();byte[] data=output.NewCopyPayload();var states=output.SourceStateOutputs;var expected=new Recovered_SetupStatePair(states.Incoming,states.Outgoing);
            for(int length=0;length<90;length++){byte[] bad=new byte[length];data.AsSpan(0,Math.Min(length,42)).CopyTo(bad);Check(F.Recovered_TryProjectPeerFields(bad,out _)==(length==42),"exact42-byte input domain");}
            foreach(int index in new[]{0,1})for(int value=0;value<256;value++){var changed=(byte[])data.Clone();changed[index]=(byte)value;Check(F.Recovered_TryProjectPeerFields(changed,out _)==(value==(index==0?32:0)),"all marker alternatives checked");}
            foreach(int index in Unread)for(int value=0;value<256;value++){var changed=(byte[])data.Clone();changed[index]=(byte)value;Check(F.Recovered_TryProjectPeerFields(changed,out var peer)&&peer==expected,"every unread byte value leaves source projection unchanged");}
            for(int bit=0;bit<32;bit++)foreach(int offset in new[]{8,17}){var changed=(byte[])data.Clone();changed[offset+bit/8]^=(byte)(1<<(bit%8));Check(F.Recovered_TryProjectPeerFields(changed,out var peer)&&peer!=expected,"encoded state changes are projected, not authenticated");}
            for(uint value=0;value<65536;value++)Check(F.Recovered_StateStep(value)==Step(value),"low16 input enumeration of full-width recurrence against BigInteger");
        });
        Test("NEW copied44-byte test projection adds header without mutating owned headroom",()=>
        {
            using var p=new P(0);using var output=p.Recovered_ProduceMode0();byte[] payload=output.NewCopyPayload();
            // TEST ONLY: detached projection; this test does not invoke the actual headroom writer.
            byte[] projection=new byte[44];BinaryPrimitives.WriteUInt16LittleEndian(projection,44);payload.CopyTo(projection,2);
            Check(projection[0]==44&&projection[1]==0&&projection.AsSpan(2).SequenceEqual(payload),"2LE total44 plus exact42-byte payload");
            Check(output.ReportedPayloadBytes==42&&p.NewBufferUsage.BackingBytes==50,"projection does not change actual KG_Buffer request or claim in-place headroom write");
        });
        Test("actual32-output budget rejects before consuming further RNG prefix",()=>
        {
            using var p=new P(7);var all=Enumerable.Range(0,32).Select(_=>p.Recovered_ProduceMode0()).ToArray();
            Check(p.NewBufferUsage==new Recovered_KgBufferUsage(32,32,1600),"32 actual KG_Buffer outputs, each with one private reference");
            var before=p.NewGeneratorForTest;Reject<InvalidOperationException>(()=>p.Recovered_ProduceMode0());Check(p.NewGeneratorForTest==before&&p.NewBufferUsage.Buffers==32,"budget refusal precedes allocation and RNG change");
            all[0].Dispose();using(var reused=p.Recovered_ProduceMode0())CheckPayload(reused,PairAfter(before.State!.Value));
            foreach(var o in all)o.Dispose();Empty(p);
            foreach(int n in new[]{int.MinValue,-1,0,33,int.MaxValue})Reject<ArgumentOutOfRangeException>(()=>new P(0,n));
        });
        Test("all NEW failure boundaries release buffers and retain exactly consumed clock/RNG prefix",()=>
        {
            foreach(var fault in Enum.GetValues<NewSetupFault>().Where(x=>x!=NewSetupFault.None))for(int repetition=0;repetition<4;repetition++)
            {
                const uint clock=0x01020304;using var p=new P(clock);var probe=new NewSetupTestProbe{Fault=fault};
                Reject<NewSetupInjectedException>(()=>p.NewProduceForTest(probe));failures++;Empty(p);
                bool clockConsumed=fault>=NewSetupFault.AfterClockScalar;
                int count=fault>=NewSetupFault.AfterSecondAdvance?2:fault>=NewSetupFault.AfterFirstAdvance?1:0;
                uint current=clock;for(int i=0;i<count;i++)current=Step(current);
                Check(p.NewGeneratorForTest==(clockConsumed,clockConsumed?current:null,(long)count),"exact irreversible consumed generator prefix retained");
                Check(fault==NewSetupFault.BeforeAllocation?probe.Count==0:probe.Steps[probe.Count-1]==NewSetupStep.TemporaryReleased,"real allocated temporary released on every later failure");
                using var recovery=p.Recovered_ProduceMode0();CheckPayload(recovery,PairAfter(current));
            }
            using var oneSlot=new P(123,liveOutputLimit:1);
            Reject<NewSetupInjectedException>(()=>oneSlot.NewProduceForTest(new(){Fault=NewSetupFault.AfterMapInsertion}));failures++;
            Empty(oneSlot);var consumed=oneSlot.NewGeneratorForTest;
            Check(consumed.Advances==2,"failed map publication keeps both actual RNG advances");
            using(var recovered=oneSlot.Recovered_ProduceMode0())CheckPayload(recovered,PairAfter(consumed.State!.Value));
            Empty(oneSlot); // With one slot, recovery proves the ghost active entry was removed too.
        });
        Test("opaque ownership refuses stale and foreign access and disposes actual buffers",()=>
        {
            using var a=new P(0);using var b=new P(0);var output=a.Recovered_ProduceMode0();
            Reject<ArgumentException>(()=>b.NewCopyPayload(output));Reject<ArgumentException>(()=>b.NewReadStateOutputs(output));Reject<ArgumentException>(()=>b.NewReadSize(output));Reject<ArgumentException>(()=>b.NewRelease(output));Empty(b);
            Check(a.NewRelease(output)&&!a.NewRelease(output),"one actual buffer release; duplicate no effect");output.Dispose();Empty(a);
            Reject<ObjectDisposedException>(()=>output.NewCopyPayload());Reject<ObjectDisposedException>(()=>_ = output.SourceStateOutputs);
            using var next=a.Recovered_ProduceMode0();Reject<ObjectDisposedException>(()=>output.NewCopyPayload());Check(next.ReportedPayloadBytes==42,"new output does not revive stale token");
            b.Dispose();Reject<ArgumentException>(()=>b.NewRelease(next));
            var owner=new P(0);var held=Enumerable.Range(0,32).Select(_=>owner.Recovered_ProduceMode0()).ToArray();owner.Dispose();owner.Dispose();Empty(owner);
            foreach(var o in held){Reject<ObjectDisposedException>(()=>o.NewCopyPayload());o.Dispose();}Reject<ObjectDisposedException>(()=>owner.Recovered_ProduceMode0());
        });
        Test("serialized concurrent producers keep pairs coherent and observer overflow cannot lose ownership",()=>
        {
            using var p=new P(0);var observed=new ConcurrentBag<Recovered_SetupStatePair>();
            Parallel.For(0,8,worker=>{for(int i=0;i<100;i++){using var output=p.Recovered_ProduceMode0();var pair=output.SourceStateOutputs;Check(Step(pair.Outgoing)==pair.Incoming,"adjacent actual recurrence values per output");CheckPayload(output,pair);observed.Add(pair);Interlocked.Increment(ref concurrent);}});
            Check(observed.Distinct().Count()==800&&p.NewGeneratorForTest.Advances==1600,"all800 actual pairs distinct, exact1600 advances");Empty(p);
            var full=new NewSetupTestProbe();full.Count=full.Steps.Length;using(var result=p.NewProduceForTest(full))Check(result.ReportedPayloadBytes==42&&full.Overflowed,"full NEW fixed recorder cannot interrupt successful production");Empty(p);
        });
        // BEGIN SETUP_HEADROOM_TESTS
        Test("actual producer headroom write preserves payload states sizes ownership and RNG",()=>
        {
            using var p=new P(0x01020304); var initial=p.NewGeneratorForTest;
            Reject<ArgumentNullException>(()=>p.Recovered_WriteMode0SetupHeader(null!)); Check(p.NewGeneratorForTest==initial,"invalid header input cannot consume first clock scalar");
            var output=p.Recovered_ProduceMode0(); byte[] payload=output.NewCopyPayload(); var states=output.SourceStateOutputs;
            var generator=p.NewGeneratorForTest; var usage=p.NewBufferUsage;
            Check(p.NewCopyHeadroomForTest(output).SequenceEqual(new byte[8]),"existing allocation's headroom is NEW initialized before explicit writer");
            p.Recovered_WriteMode0SetupHeader(output);
            Check(p.NewCopyHeadroomForTest(output).SequenceEqual(new byte[]{0,0,0,0,0,0,44,0}),"real private buffer's final two headroom bytes now contain44");
            Check(output.NewCopyPayload().SequenceEqual(payload)&&output.SourceStateOutputs==states&&output.ReportedPayloadBytes==42,"all producer fields and payload remain unchanged");
            Check(p.NewGeneratorForTest==generator&&p.NewBufferUsage==usage,"no clock/RNG advance or new reference/backing allocation");
            p.Recovered_WriteMode0SetupHeader(output); Check(p.NewGeneratorForTest==generator&&p.NewBufferUsage==usage,"repeat header write remains a memory-only operation");
            byte[] copiedHeadroom=p.NewCopyHeadroomForTest(output);Array.Fill(copiedHeadroom,(byte)0xff);
            Check(p.NewCopyHeadroomForTest(output)[6]==44&&p.NewCopyHeadroomForTest(output)[7]==0,"friend observation is a detached copy, not backing access");
            try { throw new InvalidOperationException("NEW test-only failure after actual headroom write"); }
            catch(InvalidOperationException){ Check(output.SourceStateOutputs==states,"a later NEW failure does not roll back published source outputs"); }
            finally { output.Dispose(); }
            Empty(p); Check(p.NewGeneratorForTest==generator,"actual temporary release retains consumed RNG prefix");
        });
        Test("producer header refuses foreign stale and disposed ownership",()=>
        {
            using var a=new P(3);using var b=new P(9);var output=a.Recovered_ProduceMode0();var generator=a.NewGeneratorForTest;var usage=a.NewBufferUsage;
            Reject<ArgumentException>(()=>b.Recovered_WriteMode0SetupHeader(output));
            Check(a.NewCopyHeadroomForTest(output).All(x=>x==0)&&a.NewGeneratorForTest==generator&&a.NewBufferUsage==usage,"foreign header refused without affecting owner");Empty(b);
            a.Recovered_WriteMode0SetupHeader(output);output.Dispose();Reject<ObjectDisposedException>(()=>a.Recovered_WriteMode0SetupHeader(output));Empty(a);
            using var replacement=a.Recovered_ProduceMode0();Reject<ObjectDisposedException>(()=>a.Recovered_WriteMode0SetupHeader(output));
            Check(a.NewCopyHeadroomForTest(replacement).All(x=>x==0),"stale header cannot target a replacement allocation");
            b.Dispose();Reject<ArgumentException>(()=>b.Recovered_WriteMode0SetupHeader(replacement));
            a.Recovered_WriteMode0SetupHeader(replacement);a.Dispose();Reject<ObjectDisposedException>(()=>a.Recovered_WriteMode0SetupHeader(replacement));Empty(a);
        });
        Test("all32 actual live outputs receive independent headers without new RNG work",()=>
        {
            using var p=new P(5);var outputs=Enumerable.Range(0,32).Select(_=>p.Recovered_ProduceMode0()).ToArray();
            var payloads=outputs.Select(x=>x.NewCopyPayload()).ToArray();var states=outputs.Select(x=>x.SourceStateOutputs).ToArray();var generator=p.NewGeneratorForTest;
            Parallel.For(0,32,i=>p.Recovered_WriteMode0SetupHeader(outputs[i]));
            for(int i=0;i<outputs.Length;i++)Check(p.NewCopyHeadroomForTest(outputs[i]).SequenceEqual(new byte[]{0,0,0,0,0,0,44,0})&&outputs[i].NewCopyPayload().SequenceEqual(payloads[i])&&outputs[i].SourceStateOutputs==states[i],"each real body keeps its exact payload and states");
            Check(p.NewGeneratorForTest==generator&&p.NewBufferUsage==new Recovered_KgBufferUsage(32,32,1600),"all32 header writes leave total budget and64 generator advances unchanged");
            foreach(var output in outputs)output.Dispose();Empty(p);
        });
        // END SETUP_HEADROOM_TESTS
        Console.WriteLine($"RESULT scenarios={scenarios} assertions={checks} injectedFailures={failures} concurrentOutputs={concurrent}; explicit clock scalars only; original GS/native/Lua never executed; actual in-place headroom write tested; no send/setup completion");
    }
}
