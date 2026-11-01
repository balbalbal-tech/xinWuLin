using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
static class Program
{
    static int checks;static int[] initial=[];static JsonDocument tables=null!,escape=null!;
    static readonly List<object> results=[];
    static void Eq<T>(T actual,T expected){checks++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{actual} != {expected}");}
    static void Reject<T>(Action action)where T:Exception{try{action();}catch(T){checks++;return;}throw new Exception("required failure");}
    static Escape9BackingAdapter New(bool switched=true)
    {
        var t=new Escape9BackingAdapter(initial,tables.RootElement.GetProperty("tables"),escape.RootElement.GetProperty("KEscapeAI"));
        if(switched){Reject<ConsumerRequired>(t.Run);Eq(t.Raw(0x1fa0,8),Escape9BackingAdapter.EscapeAddress);Eq(t.Raw32(0x1f64),100);Eq(t.Raw32(0x1ef8),100);Eq(t.Prior.Dispatches,1);Eq(t.EscapeDispatches,0);t.M.I(0x301c,111);t.Events.Clear();}
        return t;
    }
    static void Case(string name,Action<Escape9BackingAdapter> action)
    {
        var t=New();action(t);results.Add(new{name,operations=t.Events.Count,
            traceSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",t.Events)))).ToLowerInvariant(),trace=t.Events});
    }
    static void Queue(Escape9BackingAdapter t)
    {Eq(t.Count,1);int[] expected=[2,-210,-200,37,0,0];for(int i=0;i<6;i++)Eq(t.Raw32(0x244c+(ulong)i*4),expected[i]);}
    static void Clear(Escape9BackingAdapter t)
    {Reject<ConsumerRequired>(t.Run);Eq(t.Count,0);Eq(t.Raw32(0x1efc),0);Eq(t.Raw32(0x1f00),0);Eq(t.Raw32(0x1f24),1);Eq(t.Raw32(0x1f5c),0);Eq(t.Raw32(0x1ef8),111);}
    static void Main()
    {
        initial=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"initial-table.json"))).RootElement.GetProperty("values").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
        tables=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"native-tables.json")));
        escape=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"escape-vtables.json")));
        Case("previous actual switch then next Escape9 scheduler requests original queue",t=>{Reject<ConsumerRequired>(t.Run);Queue(t);Eq(t.EscapeDispatches,1);Eq(t.Raw32(0x1f68),0);Eq(t.Raw32(0x1f20),111);Eq(t.Raw32(0x1f1c),111);Eq(t.Raw32(0x1f60),111);Eq(t.Raw32(0x1ef8),111);Eq(t.Raw(0x1fa8,8),RetentionBridge.S);Eq(t.Prior.Native.Rands,0);Eq(t.Prior.Native.Distances,0);});
        Case("schedule equality does not call Escape or alter stamp",t=>{t.M.I(0x301c,110);Eq(t.Schedule58B392(0x1ef8),0);Eq(t.EscapeDispatches,0);Eq(t.Count,0);Eq(t.Raw32(0x1ef8),100);});
        Case("attack interval equality returns via null C0 without approach",t=>{t.M.I(0x1f1c,101);Reject<ConsumerRequired>(t.Run);Eq(t.Count,0);Eq(t.Raw32(0x1f1c),101);Eq(t.Raw32(0x1ef8),111);});
        Case("two F18 reads are distinct original observations",t=>{int reads=0;t.AfterRead=s=>{if(s.StartsWith("R4@1f18=")&&++reads==1)t.M.I(0x1f18,20);};t.M.I(0x127c,100);Reject<ConsumerRequired>(t.Run);Eq(reads,2);Eq(t.Count,0);Eq(t.Raw32(0x1f1c),90);});
        Case("negative interval modifier uses signed quotient",t=>{t.M.I(0x127c,-200);t.M.I(0x1f1c,111);Reject<ConsumerRequired>(t.Run);Queue(t);Eq(t.Raw32(0x1f1c),111);});
        Case("second interval product wraps signed32 before division",t=>{int reads=0;t.AfterRead=s=>{if(s.StartsWith("R4@1f18=")&&++reads==1)t.M.I(0x1f18,int.MaxValue);};t.M.I(0x127c,2);Reject<ConsumerRequired>(t.Run);Eq(reads,2);Queue(t);});
        Case("F64 timeout restores baseline before clear and stamps",t=>{t.M.I(0x301c,119);Reject<ConsumerRequired>(t.Run);Eq(t.Raw(0x1fa0,8),RetentionBridge.S);Eq(t.Raw32(0x1f64),0);Eq(t.Raw32(0x1efc),0);Eq(t.Count,0);Eq(t.Raw32(0x1ef8),119);});
        Case("F64 timeout equality retains Escape and allows request",t=>{t.M.I(0x301c,118);Reject<ConsumerRequired>(t.Run);Queue(t);Eq(t.Raw(0x1fa0,8),Escape9BackingAdapter.EscapeAddress);Eq(t.Raw32(0x1f64),100);});
        Case("retained UID missing clears original target fields",t=>{t.M.I(0x1efc,999);Clear(t);});
        foreach(int action in new[]{5,6})Case($"retained target action{action} rejects before request",t=>{t.M.I(0x8140,action);Clear(t);});
        Case("retained target flag80000 clears",t=>{t.M.I(0x9448,0x80000);Clear(t);});
        Case("later target flag8 common branch clears",t=>{t.M.I(0x9448,8);Clear(t);});
        Case("target lifetime missing is required not invented absent",t=>{t.F.B.Live=false;Reject<InvalidOperationException>(t.Run);Eq(t.Raw32(0x1efc),11);Eq(t.Raw32(0x1ef8),100);Eq(t.Count,0);});
        Case("wrong initialized index fails admission",t=>{t.M.I(Escape9BackingAdapter.EscapeAddress+8,3);Reject<InvalidOperationException>(t.Run);Eq(t.EscapeDispatches,0);Eq(t.Raw32(0x1ef8),100);});
        Case("wrong member30 or adjustor cannot borrow Escape result",t=>{t.M.U(Escape9BackingAdapter.EscapeAddress+0x38,8);Reject<InvalidOperationException>(t.Run);Eq(t.EscapeDispatches,0);Eq(t.Count,0);});
        Case("nonzero follow member cannot be silently ignored",t=>{t.M.U(Escape9BackingAdapter.EscapeAddress+0xc0,0xe1);Reject<InvalidOperationException>(t.Run);Eq(t.EscapeDispatches,0);});
        Case("wrong virtual target fails before dispatch",t=>{t.M.U(Escape9BackingAdapter.EscapeTable+0x10,0xdead);Reject<InvalidOperationException>(t.Run);Eq(t.EscapeDispatches,0);Eq(t.Raw32(0x1ef8),100);});
        Case("foreign actor or captured receiver cannot dispatch",t=>{Reject<InvalidOperationException>(()=>t.InvokeCaptured(Escape9BackingAdapter.EscapeAddress,Escape9BackingAdapter.EscapeTable,0xe09052,Escape9BackingAdapter.EscapeAddress,t.F.B.Address));Eq(t.EscapeDispatches,0);});
        Case("full queue still returns request and common tick stamps",t=>{t.M.Put(0x24c4,5,1);Reject<ConsumerRequired>(t.Run);Eq(t.Count,5);Eq(t.Raw32(0x244c),-111);Eq(t.Raw32(0x28d8),-1);Eq(t.Raw32(0x1f1c),111);Eq(t.Raw32(0x1ef8),111);});
        Case("producer flags reject queue but not original Escape return1",t=>{t.M.I(0x2448,0x100000);Reject<ConsumerRequired>(t.Run);Eq(t.Count,0);Eq(t.Raw32(0x28d8),-1);Eq(t.Raw32(0x1f20),111);Eq(t.Raw32(0x1ef8),111);});
        Case("world mismatch rejects command2 with unchanged queue",t=>{t.M.I(0x81010,38);Reject<ConsumerRequired>(t.Run);Eq(t.Count,0);Eq(t.Raw32(0x1f60),111);});
        Case("fresh target action5 reread invokes original virtual68 wrapper",t=>{int reads=0;t.AfterRead=s=>{if(s=="R4@8140=0"&&++reads==3)t.M.I(0x8140,5);};Reject<ConsumerRequired>(t.Run);Queue(t);Eq(t.Raw32(0x1f20),0);Eq(t.Raw32(0x1f1c),90);Eq(t.Raw32(0x1ef8),111);});
        Case("repeated command and common clocks remain fresh",t=>{t.AfterWrite=s=>{if(s.StartsWith("W4@28d8="))t.M.I(0x301c,112);else if(s.StartsWith("W4@28e4="))t.M.I(0x301c,113);else if(s.StartsWith("W4@1f20="))t.M.I(0x301c,114);else if(s.StartsWith("W4@1f1c="))t.M.I(0x301c,115);else if(s.StartsWith("W4@1f60="))t.M.I(0x301c,116);};Reject<ConsumerRequired>(t.Run);Queue(t);Eq(t.Raw32(0x28d8),111);Eq(t.Raw32(0x28e4),112);Eq(t.Raw32(0x1f20),113);Eq(t.Raw32(0x1f1c),114);Eq(t.Raw32(0x1f60),115);Eq(t.Raw32(0x1ef8),116);});
        Case("missing final scheduler clock preserves queue and earlier writes",t=>{t.AfterWrite=s=>{if(s.StartsWith("W4@1f60="))t.M.Bytes.Remove(0x301c);};Reject<KeyNotFoundException>(t.Run);Queue(t);Eq(t.Raw32(0x1f60),111);Eq(t.Raw32(0x1ef8),100);});
        Case("no target acquisition remains explicit Required",t=>{t.M.I(0x1efc,0);Reject<InvalidOperationException>(t.Run);Eq(t.Count,0);Eq(t.Raw32(0x1ef8),100);});
        Case("null object-action member clears only existing object pair",t=>{t.M.I(0x1efc,0);t.M.I(0x1f08,1);t.M.I(0x1f04,77);Reject<ConsumerRequired>(t.Run);Eq(t.Raw32(0x1f08),0);Eq(t.Raw32(0x1f04),0);Eq(t.Count,0);});
        Console.WriteLine(JsonSerializer.Serialize(new{passed=true,scenarios=results.Count,checks,scope="synthetic same-backing recovered Escape9 retained scheduler to request/queue; no original GS, live AI, command consumption, movement or skills executed",results},new JsonSerializerOptions{WriteIndented=true}));
    }
}
