using System.Text;
using System.Security.Cryptography;
using Recovered.GS.Configuration;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerTaskSetter;
using Jianxia2.Server.GS.PlayerTaskStateBinding;

static class Program
{
    static int passed,failed;
    static void Test(string name,Action body){try{body();passed++;Console.WriteLine("PASS "+name);}catch(Exception e){failed++;Console.WriteLine("FAIL "+name+": "+e);}}
    static void Eq<T>(T actual,T expected){if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"expected {expected}, got {actual}");}
    static void True(bool value){if(!value)throw new Exception("assertion false");}
    static T Throws<T>(Action action) where T:Exception{try{action();}catch(T e){return e;}throw new Exception("expected "+typeof(T).Name);}
    static void Trace(List<string> actual,params string[] expected){if(!actual.SequenceEqual(expected))throw new Exception("trace: "+string.Join(" | ",actual));}
    const ulong P=0x100000,M=P+0x68f8,C=Recovered_PlayerTaskConfiguration.NativeSingletonAddress;
    static int Main()
    {
        Test("mandatory factory and composition providers reject null",()=>{
            Throws<ArgumentNullException>(()=>Recovered_PlayerTaskConfiguration.Recovered_ConstructAt7e6d76(C,null!));
            using var f=new Fixture();
            Throws<ArgumentNullException>(()=>new New_PlayerTaskSharedMemory(null!,f.Config,f.External));
            Throws<ArgumentNullException>(()=>new New_PlayerTaskSharedMemory(f.Task,null!,f.External));
            Throws<ArgumentNullException>(()=>new New_PlayerTaskSharedMemory(f.Task,f.Config,null!));
        });
        Test("task constructor initializes exact data auxiliary flags and owner",()=>{
            using var f=new Fixture();
            for(int i=0;i<0x40800;i++)Eq(f.Task.ObserveRelativeByte(i),(byte?)0);
            Eq(f.Task.ObserveRelativeByte(0x40800),(byte?)0);Eq(f.Task.ObserveRelativeByte(0x40801),(byte?)1);
            Eq(f.Memory.Read32(M+0x40804),0u);Eq(f.Memory.Read64(M+0x40808),0UL);
            Eq(f.Task.New_Flag40800WriteCount,2);
        });
        Test("padding remains unknown and never falls through to external zero",()=>{
            using var f=new Fixture();Eq(f.Task.ObserveRelativeByte(0x40802),null);Eq(f.Task.ObserveRelativeByte(0x40803),null);
            Throws<InvalidOperationException>(()=>f.Memory.Read32(M+0x40800));Eq(f.External.Calls.Count,0);
        });
        Test("constructor does not eagerly bind enclosing Player",()=>{
            using var f=new Fixture();Eq(f.Memory.Read64(P+0x47100),0UL);
            f.Task.Recovered_BindOwnerAt4d9512(P);Eq(f.Memory.Read64(P+0x47100),P);
        });
        Test("owner bind requires exact nonzero Player identity",()=>{
            using var f=new Fixture();Throws<ArgumentException>(()=>f.Task.Recovered_BindOwnerAt4d9512(P+1));
            Throws<ArgumentException>(()=>f.Task.Recovered_BindOwnerAt4d9512(0));Eq(f.Memory.Read64(M+0x40808),0UL);
        });
        Test("reset clears poisoned payload but preserves bound owner and padding",()=>{
            using var f=new Fixture();f.Task.Recovered_BindOwnerAt4d9512(P);
            for(int i=0;i<0x40800;i+=4)f.Memory.Write32(M+(ulong)i,0x91919191);
            f.Memory.Write32(M+0x40800,0x77665544);f.Memory.Write32(M+0x40804,uint.MaxValue);
            f.Task.Recovered_ResetAt7e6154();
            for(int i=0;i<0x40800;i+=4)Eq(f.Memory.Read32(M+(ulong)i),0u);
            Eq(f.Memory.Read32(M+0x40800),0x77660100u);Eq(f.Memory.Read32(M+0x40804),0u);
            Eq(f.Memory.Read64(M+0x40808),P);Eq(f.Task.New_Flag40800WriteCount,3);
        });
        Test("initialize helper clears owner after reset without extra flag write",()=>{
            using var f=new Fixture();f.Task.Recovered_BindOwnerAt4d9512(P);f.Memory.Write32(M,9);
            f.Task.Recovered_InitializeAt7e612a();Eq(f.Memory.Read64(M+0x40808),0UL);Eq(f.Memory.Read32(M),0u);Eq(f.Task.New_Flag40800WriteCount,3);
        });
        Test("auxiliary-only clear preserves task data flags and owner",()=>{
            using var f=new Fixture();f.Task.Recovered_BindOwnerAt4d9512(P);f.Memory.Write32(M,17);f.Memory.Write32(M+0x40000,19);f.Memory.Write32(M+0x40804,21);
            f.Task.Recovered_ClearAuxiliaryAt7e61b8();Eq(f.Memory.Read32(M),17u);Eq(f.Memory.Read32(M+0x40000),0u);Eq(f.Memory.Read32(M+0x40804),21u);Eq(f.Memory.Read64(M+0x40808),P);
        });
        Test("task owner does not alias save-queue timer owner",()=>{
            using var f=new Fixture();f.External.Qwords[P+0x87130]=0xabcdef;f.Task.Recovered_BindOwnerAt4d9512(P);
            Eq(f.Memory.Read64(P+0x87130),0xabcdefUL);Eq(f.Memory.Read64(P+0x47100),P);
        });
        Test("two adapters share exact writable task and configuration objects",()=>{
            using var f=new Fixture();var second=new New_PlayerTaskSharedMemory(f.Task,f.Config,f.External);
            f.Memory.Write32(M+4,0x81);Eq(second.Read32(M+4),0x81u);second.Write32(C+8,0x91);Eq(f.Memory.Read32(C+8),0x91u);
        });
        Test("separate players can explicitly share one configuration object",()=>{
            using var f=new Fixture();using var secondTask=Recovered_PlayerTaskStorage.Recovered_ConstructAt7e6104(M+0x100000);
            var second=new New_PlayerTaskSharedMemory(secondTask,f.Config,f.External);f.Memory.Write32(C+8,77);Eq(second.Read32(C+8),77u);
            second.Write32(secondTask.Address,33);Eq(f.Memory.Read32(M),0u);
        });
        Test("overlapping owned regions are rejected",()=>{
            using var f=new Fixture();using var bad=Recovered_PlayerTaskStorage.Recovered_ConstructAt7e6104(C+1);
            Throws<ArgumentException>(()=>new New_PlayerTaskSharedMemory(bad,f.Config,f.External));
        });
        Test("cross-region accesses fail rather than reaching external provider",()=>{
            using var f=new Fixture();Throws<InvalidOperationException>(()=>f.Memory.Read32(M-1));
            Throws<InvalidOperationException>(()=>f.Memory.Read64(M+0x4080c));Throws<InvalidOperationException>(()=>f.Memory.Write32(C+0x7ffff,5));Eq(f.External.Calls.Count,0);
        });
        Test("unknown external memory never synthesizes zero",()=>{
            using var f=new Fixture();Throws<InvalidOperationException>(()=>f.Memory.Read64(0x123));Throws<InvalidOperationException>(()=>f.Memory.Read32(0x456));
            Throws<InvalidOperationException>(()=>f.Memory.Write32(0x789,1));Eq(f.External.Calls.Count,3);
        });
        Test("address overflow and zero source identities fail",()=>{
            Throws<ArgumentOutOfRangeException>(()=>Recovered_PlayerTaskStorage.Recovered_ConstructAt7e6104(0));
            Throws<OverflowException>(()=>Recovered_PlayerTaskStorage.Recovered_ConstructAt7e6104(ulong.MaxValue-4));
            using var f=new Fixture();Throws<OverflowException>(()=>f.Memory.Read64(ulong.MaxValue-3));Eq(f.External.Calls.Count,0);
        });
        Test("disposed owned task cannot fall back or be reused",()=>{
            using var f=new Fixture();f.Task.Dispose();Throws<ObjectDisposedException>(()=>f.Memory.Read32(M));Throws<ObjectDisposedException>(()=>f.Task.Recovered_ResetAt7e6154());
            Throws<ObjectDisposedException>(()=>f.Task.Recovered_BindOwnerAt4d9512(P));Eq(f.External.Calls.Count,0);
        });
        Test("configuration constructor zero is observable but NEW provider gate rejects it",()=>{
            using var f=new Fixture();for(int key=0;key<=65535;key++)Eq(f.Memory.Read64(C+(ulong)key*8),0UL);
            Eq(f.Config.Recovered_GetAccessAt7ed03c(7),0);Eq(f.Config.New_LoadPhase,New_TaskConfigurationLoadPhase.ConstructedOnly);
            Throws<InvalidOperationException>(()=>f.Config.GetConfiguration7e6cd4());
        });
        Test("config resetFF covers both DWORDs and does not fabricate load completion",()=>{
            using var f=new Fixture();f.Config.Recovered_ResetAt7e70b4();for(int key=0;key<=65535;key++)Eq(f.Memory.Read64(C+(ulong)key*8),ulong.MaxValue);
            Throws<InvalidOperationException>(()=>f.Config.GetConfiguration7e6cd4());
        });
        Test("observed null open leavesFF and returns0 without release",()=>{
            using var f=new Fixture();f.Factory.Open=()=>null;Eq(f.Config.Recovered_LoadAt7e6da4(),0);
            Eq(f.Memory.Read64(C),ulong.MaxValue);Eq(f.Memory.Read64(C+0x7fff8),ulong.MaxValue);Eq(f.Config.GetConfiguration7e6cd4(),C);
            Eq(f.Config.New_LoadPhase,New_TaskConfigurationLoadPhase.CompletedWithoutTable);Trace(f.Factory.Trace,"open:\\settings\\player\\taskid_status.txt:0:0");
        });
        Test("factory observesFF before open and unavailable acquisition remains a failure",()=>{
            using var f=new Fixture();f.Factory.Open=()=>{Eq(f.Memory.Read64(C),ulong.MaxValue);throw new Marker("open");};
            Eq(Throws<Marker>(()=>f.Config.Recovered_LoadAt7e6da4()).Message,"open");Eq(f.Config.New_LoadPhase,New_TaskConfigurationLoadPhase.Faulted);
            Eq(f.Memory.Read64(C),ulong.MaxValue);Throws<InvalidOperationException>(()=>f.Config.GetConfiguration7e6cd4());
        });
        Test("NEW provider gate rejects reentry while raw prefix remains observable",()=>{
            using var f=new Fixture();f.Factory.Open=()=>{Eq(f.Config.New_LoadPhase,New_TaskConfigurationLoadPhase.Entered);Eq(f.Memory.Read32(C),uint.MaxValue);Throws<InvalidOperationException>(()=>f.Config.GetConfiguration7e6cd4());return null;};
            f.Config.Recovered_LoadAt7e6da4();Eq(f.Config.GetConfiguration7e6cd4(),C);
        });
        Test("rows begin at3 include height and height is captured once",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(10,1,2,3,4),new Row(11,5,6,7,8));
            t.Before=call=>{if(call=="read:3:TaskId:0:1")t.Height=3;};Eq(f.Config.Recovered_LoadAt7e6da4(),0);
            Eq(f.Config.Recovered_GetAccessAt7ed03c(10),2);Eq(f.Config.Recovered_GetAccessAt7ed03c(11),6);Eq(t.Trace.Count(x=>x=="height"),1);Eq(t.ReleaseCalls,1);
        });
        Test("height below3 performs no row reads and still releases",()=>{
            foreach(int height in new[]{-1,0,1,2}){using var f=new Fixture();var t=f.Rows();t.Height=height;Eq(f.Config.Recovered_LoadAt7e6da4(),0);Trace(t.Trace,"height","release");Eq(f.Memory.Read32(C),uint.MaxValue);}
        });
        Test("all five named reads retain exact order defaults and flag",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(3,4,5,6,7));f.Config.Recovered_LoadAt7e6da4();
            Trace(t.Trace,"height","read:3:TaskId:0:1","read:3:RecycleVersion:0:1","read:3:AccessCode:0:1","read:3:ClientModify:0:1","read:3:ClearFlag:0:1","release");
        });
        Test("invalid TaskId skips all four subsequent reads",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(-1,1,2,3,4),new Row(65536,5,6,7,8));f.Config.Recovered_LoadAt7e6da4();
            Trace(t.Trace,"height","read:3:TaskId:0:1","read:4:TaskId:0:1","release");Eq(f.Memory.Read64(C),ulong.MaxValue);
        });
        Test("inclusive valid TaskId bounds and signed access DWORDs",()=>{
            using var f=new Fixture();f.Rows(new Row(0,1,int.MinValue,0,0),new Row(65535,1,int.MaxValue,0,0));f.Config.Recovered_LoadAt7e6da4();
            Eq(f.Config.Recovered_GetAccessAt7ed03c(0),int.MinValue);Eq(f.Config.Recovered_GetAccessAt7ed03c(65535),int.MaxValue);Eq(f.Config.Recovered_GetAccessAt7ed03c(65534),-1);
        });
        Test("missing TaskId writes default0 and accepted missing AccessCode writes0",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(9,3,99,5,7));t.Cells[(3,"TaskId")]=(0,0);t.Cells[(3,"AccessCode")]=(-1,0);
            f.Config.Recovered_LoadAt7e6da4();Eq(f.Config.Recovered_GetAccessAt7ed03c(0),0);Eq(f.Config.Recovered_GetAccessAt7ed03c(9),-1);
        });
        Test("reader return statuses are ignored while supplied outputs are retained",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(12,13,-19,1,2));t.Cells[(3,"TaskId")]=(-9,12);t.Cells[(3,"AccessCode")]=(42,-19);
            f.Config.Recovered_LoadAt7e6da4();Eq(f.Config.Recovered_GetAccessAt7ed03c(12),-19);
        });
        Test("duplicate accepted TaskId later row overwrites both fields",()=>{
            using var f=new Fixture();f.Rows(new Row(17,9,10,11,1),new Row(17,-2,-3,66,0));f.Config.Recovered_LoadAt7e6da4();
            Eq(f.Config.Recovered_GetAccessAt7ed03c(17),-3);Eq(f.Memory.Read32(C+17*8+4),0x07fffffeu);
        });
        Test("RecycleVersion occupies low27 bits and ClearFlag controls remaining bits",()=>{
            foreach(int flag in new[]{0,1,15,16,-1,int.MinValue}){using var f=new Fixture();f.Rows(new Row(2,unchecked((int)0xf1234567u),9,13,flag));f.Config.Recovered_LoadAt7e6da4();
                uint expected=0x01234567u|((unchecked((uint)flag)&15u)<<27)|(flag!=0?0x80000000u:0);Eq(f.Memory.Read32(C+2*8+4),expected);}
        });
        Test("ClientModify call result is overwritten and does not set bits",()=>{
            using var f=new Fixture();f.Rows(new Row(1,0,9,int.MaxValue,0));f.Config.Recovered_LoadAt7e6da4();Eq(f.Memory.Read32(C+8+4),0u);
        });
        Test("repeat load resets prior rows before reading replacement table",()=>{
            using var f=new Fixture();f.Rows(new Row(1,0,7,0,0));f.Config.Recovered_LoadAt7e6da4();f.Rows(new Row(2,0,8,0,0));f.Config.Recovered_LoadAt7e6da4();
            Eq(f.Config.Recovered_GetAccessAt7ed03c(1),-1);Eq(f.Config.Recovered_GetAccessAt7ed03c(2),8);
        });
        Test("normal loader return remains0 with populated table",()=>{
            using var f=new Fixture();f.Rows(new Row(3,0,88,0,0));Eq(f.Config.Recovered_LoadAt7e6da4(),0);Eq(f.Config.New_LoadPhase,New_TaskConfigurationLoadPhase.CompletedWithTable);Eq(f.Config.GetConfiguration7e6cd4(),C);
        });
        Test("height failure releases table and preservesFF",()=>{
            using var f=new Fixture();var t=f.Rows();t.Before=call=>{if(call=="height")throw new Marker("height");};
            Eq(Throws<Marker>(()=>f.Config.Recovered_LoadAt7e6da4()).Message,"height");Trace(t.Trace,"height","release");Eq(f.Memory.Read64(C),ulong.MaxValue);
        });
        Test("TaskId failure releases and writes no row",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(1,2,3,4,5));t.ThrowAt("read:3:TaskId:0:1");Throws<Marker>(()=>f.Config.Recovered_LoadAt7e6da4());Eq(t.ReleaseCalls,1);Eq(f.Memory.Read64(C+8),ulong.MaxValue);
        });
        Test("RecycleVersion failure releases before any entry store",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(1,2,3,4,5));t.ThrowAt("read:3:RecycleVersion:0:1");Throws<Marker>(()=>f.Config.Recovered_LoadAt7e6da4());Eq(t.ReleaseCalls,1);Eq(f.Memory.Read64(C+8),ulong.MaxValue);
        });
        Test("AccessCode failure retains RecycleVersion prefix only",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(1,2,3,4,5));t.ThrowAt("read:3:AccessCode:0:1");Throws<Marker>(()=>f.Config.Recovered_LoadAt7e6da4());Eq(f.Memory.Read32(C+8),uint.MaxValue);Eq(f.Memory.Read32(C+12),0xf8000002u);Eq(t.ReleaseCalls,1);
        });
        Test("ClientModify failure retains access store and version prefix",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(1,2,3,4,5));t.ThrowAt("read:3:ClientModify:0:1");Throws<Marker>(()=>f.Config.Recovered_LoadAt7e6da4());Eq(f.Memory.Read32(C+8),3u);Eq(f.Memory.Read32(C+12),0xf8000002u);Eq(t.ReleaseCalls,1);
        });
        Test("ClearFlag failure preserves prior prefix and does not use ClientModify",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(1,2,3,0,5));t.ThrowAt("read:3:ClearFlag:0:1");Throws<Marker>(()=>f.Config.Recovered_LoadAt7e6da4());Eq(f.Memory.Read32(C+8),3u);Eq(f.Memory.Read32(C+12),0xf8000002u);Eq(t.ReleaseCalls,1);
        });
        Test("later row failure retains completed earlier row",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(1,2,3,4,5),new Row(2,8,9,10,11));t.ThrowAt("read:4:TaskId:0:1");Throws<Marker>(()=>f.Config.Recovered_LoadAt7e6da4());Eq(f.Memory.Read32(C+8),3u);Eq(f.Memory.Read32(C+16),uint.MaxValue);Eq(t.ReleaseCalls,1);
        });
        Test("normal-path release failure propagates and does not report completion",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(1,0,5,0,0));t.ThrowAt("release");Throws<Marker>(()=>f.Config.Recovered_LoadAt7e6da4());Eq(t.ReleaseCalls,1);Eq(f.Memory.Read32(C+8),5u);Eq(f.Config.New_LoadPhase,New_TaskConfigurationLoadPhase.Faulted);Throws<InvalidOperationException>(()=>f.Config.GetConfiguration7e6cd4());
        });
        Test("exception-path release runs once and failure is not swallowed",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(1,0,5,0,0));t.Before=call=>{if(call=="read:3:AccessCode:0:1")throw new Marker("read-failure");if(call=="release")throw new Marker("release-failure");};
            var both=Throws<AggregateException>(()=>f.Config.Recovered_LoadAt7e6da4());Eq(both.InnerExceptions.Count,2);Eq(both.InnerExceptions[0].Message,"read-failure");Eq(both.InnerExceptions[1].Message,"release-failure");Eq(t.ReleaseCalls,1);Eq(f.Memory.Read32(C+8),uint.MaxValue);
        });
        Test("loader releases same captured table after callback mutates factory",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(1,0,5,0,0));var other=new Table();t.Before=call=>{if(call=="read:3:TaskId:0:1")f.Factory.Open=()=>other;};f.Config.Recovered_LoadAt7e6da4();Eq(t.ReleaseCalls,1);Eq(other.ReleaseCalls,0);
        });
        Test("source checked access getter returns -1 outside key domain",()=>{
            using var f=new Fixture();Eq(f.Config.Recovered_GetAccessAt7ed03c(-1),-1);Eq(f.Config.Recovered_GetAccessAt7ed03c(65536),-1);Eq(f.Config.Recovered_GetAccessAt7ed03c(int.MinValue),-1);
        });
        Test("destroyed configuration invalidates provider and borrowed memory",()=>{
            using var f=new Fixture();f.Factory.Open=()=>null;f.Config.Recovered_LoadAt7e6da4();f.Config.Dispose();Throws<ObjectDisposedException>(()=>f.Config.GetConfiguration7e6cd4());Throws<ObjectDisposedException>(()=>f.Memory.Read32(C));Throws<ObjectDisposedException>(()=>f.Config.Recovered_LoadAt7e6da4());
        });
        Test("setter sees actual configured access and the same writable task bytes",()=>{
            using var f=new Fixture();f.Rows(new Row(0x339,0,27,0,0));f.Config.Recovered_LoadAt7e6da4();var s=f.Setter();
            Eq(s.SetSaveVal7e6212(M,0x339,41,0,27),1);Eq(f.Memory.Read32(M+0x339*4),41u);Eq(s.GetSaveVal7e61e2(M,0x339),41);Eq(f.Boundaries.Calls.Count,0);
            f.Task.Recovered_ResetAt7e6154();Eq(s.GetSaveVal7e61e2(M,0x339),0);
        });
        Test("setter access mismatch uses real loaded code and leaves task unchanged",()=>{
            using var f=new Fixture();f.Rows(new Row(5,0,-8,0,0));f.Config.Recovered_LoadAt7e6da4();var s=f.Setter();Eq(s.SetSaveVal7e6212(M,5,22,0,0),0);Eq(s.GetSaveVal7e61e2(M,5),0);
            Eq(f.Boundaries.Calls.Count,2);True(f.Boundaries.Calls[0].Contains("config access code=-8, mismatch"));
        });
        Test("setter cannot use constructed-only config as configured zero",()=>{
            using var f=new Fixture();Throws<InvalidOperationException>(()=>f.Setter().SetSaveVal7e6212(M,1,4,0,0));Eq(f.Memory.Read32(M+4),0u);
        });
        Test("bound owner still requires mission mapper after committed task store",()=>{
            using var f=new Fixture();f.Rows(new Row(1,0,0,0,0));f.Config.Recovered_LoadAt7e6da4();f.Task.Recovered_BindOwnerAt4d9512(P);
            Throws<InvalidOperationException>(()=>f.Setter().SetSaveVal7e6212(M,1,43,0,0));Eq(f.Memory.Read32(M+4),43u);Trace(f.Boundaries.Calls,"map");
        });
        Test("failed reload revokes prior NEW provider readiness without rolling back prefix",()=>{
            using var f=new Fixture();f.Rows(new Row(1,2,3,4,5));f.Config.Recovered_LoadAt7e6da4();Eq(f.Config.GetConfiguration7e6cd4(),C);
            var t=f.Rows(new Row(2,6,7,8,9));t.ThrowAt("read:3:ClearFlag:0:1");Throws<Marker>(()=>f.Config.Recovered_LoadAt7e6da4());
            Throws<InvalidOperationException>(()=>f.Config.GetConfiguration7e6cd4());Eq(f.Memory.Read32(C+8),uint.MaxValue);Eq(f.Memory.Read32(C+16),7u);Eq(f.Memory.Read32(C+20),0xf8000006u);Eq(t.ReleaseCalls,1);
        });
        Test("release sees committed prefix before NEW completion is recorded",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(1,2,3,4,0));t.Before=call=>{if(call=="release"){Eq(f.Memory.Read32(C+8),3u);Eq(f.Config.New_LoadPhase,New_TaskConfigurationLoadPhase.Entered);Throws<InvalidOperationException>(()=>f.Config.GetConfiguration7e6cd4());}};
            f.Config.Recovered_LoadAt7e6da4();Eq(f.Config.New_LoadPhase,New_TaskConfigurationLoadPhase.CompletedWithTable);
        });
        Test("metadata stores preserve fresh unaffected bits after table callback mutation",()=>{
            using var f=new Fixture();var t=f.Rows(new Row(1,2,3,4,0));t.Before=call=>{if(call=="read:3:RecycleVersion:0:1")f.Memory.Write32(C+12,0x80000000);if(call=="read:3:ClearFlag:0:1")f.Memory.Write32(C+12,0xffffffff);};
            f.Config.Recovered_LoadAt7e6da4();Eq(f.Memory.Read32(C+12),0x07ffffffu);
        });
        Test("configuration loading never resets or fills Player task values",()=>{
            using var f=new Fixture();f.Memory.Write32(M+8,0x12345678);f.Rows(new Row(2,0,7,0,0));f.Config.Recovered_LoadAt7e6da4();Eq(f.Memory.Read32(M+8),0x12345678u);Eq(f.Memory.Read64(M+0x40808),0UL);
        });
        Test("unknown task padding becomes known only after an actual shared write",()=>{
            using var f=new Fixture();Eq(f.Task.ObserveRelativeByte(0x40802),null);f.Memory.Write32(M+0x40800,0x81726354);Eq(f.Task.ObserveRelativeByte(0x40802),(byte?)0x72);Eq(f.Task.ObserveRelativeByte(0x40803),(byte?)0x81);Eq(f.Memory.Read32(M+0x40800),0x81726354u);
        });
        RunPlaintextTests();
        Console.WriteLine($"RESULT {passed} passed, {failed} failed");return failed==0?0:1;
    }
    static void RunPlaintextTests()
    {
        Test("real source fixture preserves original bytes and official Git blob",()=>{
            byte[] raw=RealFixture();Eq(raw.Length,139423);Eq(Hash(raw),"703bb89236cf50c6eca0d72a5ed34180d9c9630925aed6c1c1244820ea66cbcd");
            byte[] header=Encoding.ASCII.GetBytes("blob "+raw.Length+"\0");Eq(Convert.ToHexString(SHA1.HashData(header.Concat(raw).ToArray())).ToLowerInvariant(),"c9d93bd498498e5870c5fec3647bc56a99939987");
            var table=new KTabFile(raw,Recovered_TableInputForm.ConfirmedPlainBytes);Eq(table.Recovered_RowCount,5902);
        });
        Test("real source configuration all65536 records match independent expected bytes",()=>{
            using var f=new Fixture();var t=new PlainTable(RealFixture());f.Factory.Open=()=>t;Eq(f.Config.Recovered_LoadAt7e6da4(),0);
            byte[] actual=new byte[0x80000];for(int i=0;i<actual.Length;i++)actual[i]=f.Config.ObserveRelativeByte(i)!.Value;
            Eq(Hash(actual),"19fc447799cbffa749d8541642e0567619af36e4473a857cfd9aabce524f55ec");Eq(t.ReadCalls,5900*5);Eq(t.ReleaseCalls,1);
            int zeros=0,nonzero=0;for(int key=0;key<5900;key++){if(f.Config.Recovered_GetAccessAt7ed03c(key)==0)zeros++;else nonzero++;}
            Eq(zeros,5652);Eq(nonzero,248);Eq(f.Config.Recovered_GetAccessAt7ed03c(5900),-1);Eq(f.Config.Recovered_GetAccessAt7ed03c(65535),-1);
            Eq(f.Config.Recovered_GetAccessAt7ed03c(3097),7);Eq(f.Memory.Read32(C+3097*8+4),0u);
        });
        Test("real source prefix access0 values feed setter without inventing task state",()=>{
            using var f=new Fixture();f.Factory.Open=()=>new PlainTable(RealFixture());f.Config.Recovered_LoadAt7e6da4();
            foreach(int key in new[]{0x339,0x33a,0xa25,0xa26}){Eq(f.Config.Recovered_GetAccessAt7ed03c(key),0);Eq(f.Setter().SetSaveVal7e6212(M,key,123,0,0),1);Eq(f.Memory.Read32(M+(ulong)key*4),123u);}
            Eq(f.Memory.Read64(M+0x40808),0UL);Eq(f.Boundaries.Calls.Count,0);
        });
        Test("real source nonzero access row rejects fabricated access0",()=>{
            using var f=new Fixture();f.Factory.Open=()=>new PlainTable(RealFixture());f.Config.Recovered_LoadAt7e6da4();
            Eq(f.Config.Recovered_GetAccessAt7ed03c(640),21);Eq(f.Setter().SetSaveVal7e6212(M,640,77,0,0),0);Eq(f.Memory.Read32(M+640*4),0u);
        });
        Test("real KTabFile by-name adapter chooses first duplicate header",()=>{
            using var f=new Fixture();var t=new PlainTable(Encoding.ASCII.GetBytes("TaskId\tAccessCode\tAccessCode\r\n\t\t\r\n7\t23\t99\r\n"));f.Factory.Open=()=>t;f.Config.Recovered_LoadAt7e6da4();Eq(f.Config.Recovered_GetAccessAt7ed03c(7),23);Eq(f.Memory.Read32(C+7*8+4),0u);
        });
        Test("real KTabFile missing and empty named fields use source defaults",()=>{
            using var f=new Fixture();var t=new PlainTable(Encoding.ASCII.GetBytes("Other\tAccessCode\n\t\n44\t\n"));f.Factory.Open=()=>t;f.Config.Recovered_LoadAt7e6da4();Eq(f.Config.Recovered_GetAccessAt7ed03c(0),0);Eq(f.Config.Recovered_GetAccessAt7ed03c(44),-1);
        });
        Test("real KTabFile duplicate data rows overwrite in source order",()=>{
            using var f=new Fixture();var t=new PlainTable(Encoding.ASCII.GetBytes("TaskId\tAccessCode\n\t\n5\t7\n5\t-9\n"));f.Factory.Open=()=>t;f.Config.Recovered_LoadAt7e6da4();Eq(f.Config.Recovered_GetAccessAt7ed03c(5),-9);
        });
        Test("strict KTabFile nonASCII numeric refusal preserves prefix and releases",()=>{
            using var f=new Fixture();byte[] raw=Encoding.ASCII.GetBytes("TaskId\tRecycleVersion\tAccessCode\n\t\t\n7\t2\t").Concat(new byte[]{0x81,0x82,10}).ToArray();
            var t=new PlainTable(raw);f.Factory.Open=()=>t;var error=Throws<Recovered_TabIntegerDomainException>(()=>f.Config.Recovered_LoadAt7e6da4());Eq(error.NewReason,"NonAsciiBuffer");Eq(error.SourceCellStatus,1);Eq(t.ReleaseCalls,1);Eq(f.Memory.Read32(C+7*8),uint.MaxValue);Eq(f.Memory.Read32(C+7*8+4),0xf8000002u);Throws<InvalidOperationException>(()=>f.Config.GetConfiguration7e6cd4());
        });
    }
    static byte[] RealFixture()=>Convert.FromBase64String(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures","taskid_status.original-base64.txt")));
    static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    // TEST-ONLY explicit fixed-plaintext adapter. No VFS/open/liveness claim, no
    // NEW ASCII-equals-tail compatibility route, and no parser reimplementation.
    sealed class PlainTable:IExternal_PlayerTaskTable
    {
        readonly KTabFile table;bool released;public int ReadCalls,ReleaseCalls;
        public PlainTable(byte[] raw)=>table=new(raw,Recovered_TableInputForm.ConfirmedPlainBytes);
        void Live(){if(released)throw new ObjectDisposedException(nameof(PlainTable));}
        public int GetHeight(){Live();return table.Recovered_RowCount;}
        public int GetNamedInteger(int row,string column,int fallback,ref int value,int flag)
        {Live();Eq(flag,1);ReadCalls++;int found=table.Recovered_FindColumn(Encoding.ASCII.GetBytes(column));var result=table.Recovered_GetInteger(row,found,fallback);value=result.Value;return result.Status;}
        public void Release(){Live();ReleaseCalls++;released=true;}
    }
    sealed class Marker(string text):Exception(text);
    readonly record struct Row(int Key,int Version,int Access,int Client,int Clear);
    sealed class Factory:IExternal_PlayerTaskTableFactory
    {
        public Func<IExternal_PlayerTaskTable?> Open=()=>throw new InvalidOperationException("Actual table acquisition unavailable.");
        public List<string> Trace=[];
        public IExternal_PlayerTaskTable? OpenF5a0d4(string path,int a,int b){Trace.Add($"open:{path}:{a}:{b}");return Open();}
    }
    sealed class Table:IExternal_PlayerTaskTable
    {
        public int Height=2,ReleaseCalls;public List<string> Trace=[];public Dictionary<(int,string),(int Status,int Value)> Cells=[];public Action<string>? Before;
        void Call(string call){Trace.Add(call);Before?.Invoke(call);}
        public int GetHeight(){Call("height");return Height;}
        public int GetNamedInteger(int row,string name,int fallback,ref int value,int flag)
        {Call($"read:{row}:{name}:{fallback}:{flag}");if(!Cells.TryGetValue((row,name),out var x))throw new InvalidOperationException("Unknown synthetic table observation.");value=x.Value;return x.Status;}
        public void Release(){ReleaseCalls++;Call("release");}
        public void ThrowAt(string call)=>Before=x=>{if(x==call)throw new Marker(call);};
    }
    sealed class External:IExternal_PlayerCallbackMemory
    {
        public Dictionary<ulong,uint> Dwords=[];public Dictionary<ulong,ulong> Qwords=[];public List<string> Calls=[];
        public uint Read32(ulong a){Calls.Add("r32");return Dwords.TryGetValue(a,out var v)?v:throw new InvalidOperationException("Missing external DWORD.");}
        public ulong Read64(ulong a){Calls.Add("r64");return Qwords.TryGetValue(a,out var v)?v:throw new InvalidOperationException("Missing external QWORD.");}
        public void Write32(ulong a,uint v){Calls.Add("w32");if(!Dwords.ContainsKey(a))throw new InvalidOperationException("Missing external writable DWORD.");Dwords[a]=v;}
    }
    sealed class Boundaries:IExternal_PlayerTaskMissions,IExternal_PlayerTaskEvents,IExternal_PlayerTaskDiagnostics,IExternal_PlayerTaskNativeSender
    {
        public List<string> Calls=[];
        public int Map74401a(ulong a,int kind,int slot){Calls.Add("map");throw new InvalidOperationException("Live mission mapping unavailable.");}
        public ulong Resolve4f3e80(ulong p,int i)=>throw new InvalidOperationException("Actual pool unavailable.");
        public void DispatchD85c6a(ulong c,int code,int key,int current,int old)=>throw new InvalidOperationException("Mission callback unavailable.");
        public ulong GetCenterD6d65a()=>throw new InvalidOperationException("Event center unavailable.");
        public void DispatchD6d774(ulong c,ulong o,string f,string n,int k,int old,int v)=>throw new InvalidOperationException("Event callback unavailable.");
        public void LogF6029c(int level,string text){Eq(level,3);Calls.Add("log:"+text);}
        public void Diagnostic8d5b38(int kind,string text){Eq(kind,1);Calls.Add("diagnostic:"+text);}
        public void Invoke(ulong sender,int recipient,ReadOnlySpan<byte> packet)=>throw new InvalidOperationException("Native sender unavailable.");
    }
    sealed class Fixture:IDisposable
    {
        public Factory Factory=new();public External External=new();public Boundaries Boundaries=new();
        public Recovered_PlayerTaskStorage Task;public Recovered_PlayerTaskConfiguration Config;public New_PlayerTaskSharedMemory Memory;
        public Fixture(){Task=Recovered_PlayerTaskStorage.Recovered_ConstructAt7e6104(M);Config=Recovered_PlayerTaskConfiguration.Recovered_ConstructAt7e6d76(C,Factory);Memory=new(Task,Config,External);}
        public Table Rows(params Row[] rows){var t=new Table{Height=rows.Length+2};for(int i=0;i<rows.Length;i++){var x=rows[i];int row=i+3;t.Cells[(row,"TaskId")]=(1,x.Key);t.Cells[(row,"RecycleVersion")]=(1,x.Version);t.Cells[(row,"AccessCode")]=(1,x.Access);t.Cells[(row,"ClientModify")]=(1,x.Client);t.Cells[(row,"ClearFlag")]=(1,x.Clear);}Factory.Open=()=>t;return t;}
        public Recovered_PlayerTaskSetter Setter()=>new(Memory,Config,Boundaries,Boundaries,Boundaries,Boundaries);
        public void Dispose(){Task.Dispose();Config.Dispose();}
    }
}
