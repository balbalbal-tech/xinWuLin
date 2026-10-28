using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using GsAiStaticRecovery.HolderC0;

interface IName { string Name { get; } }
sealed class InjectedStop : Exception { }
sealed class Script
{
    readonly Queue<(string Name,object? Value,Action? Effect)> q = new();
    public readonly List<string> Trace = new(); public int Remaining => q.Count;
    public static string Name(object? x) => x is null ? "null" : x is IName n ? n.Name : x.ToString()!;
    public void E(string name,object? value=null,Action? effect=null) => q.Enqueue((name,value,effect));
    public T Call<T>(string name)
    {
        if(q.Count==0)throw new Exception("Unexpected "+name);
        var x=q.Dequeue();if(x.Name!=name)throw new Exception($"Expected {x.Name}, got {name}");
        Trace.Add(name+" => "+Name(x.Value));x.Effect?.Invoke();return(T)x.Value!;
    }
    public void Call(string name)=>Call<object?>(name);
    public T Observe<T>(string name,T actual)
    {
        T expected=Call<T>(name);
        if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception(name+" observed backing differs");
        return actual;
    }
}
sealed class Suite
{
    public int Checks,Operations;public readonly List<object> Rows=new();
    public void Eq<T>(T a,T e,string why){Checks++;if(!EqualityComparer<T>.Default.Equals(a,e))throw new Exception($"{why}: {a}!={e}");}
    public void Same(object? a,object? e,string why){Checks++;if(!ReferenceEquals(a,e))throw new Exception(why+": identity");}
    public void Done(string name,string group,Script s,object? result=null,string domain="ordinary-valid-access-projection",string? exception=null)
    {
        Eq(s.Remaining,0,name+" exact script completion");Operations+=s.Trace.Count;
        Rows.Add(new{name,group,result,operations=s.Trace.Count,traceSha256=Hash(Encoding.UTF8.GetBytes(string.Join('\n',s.Trace))),trace=s.Trace,domain,managedException=exception});
    }
    public static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    public void Print()=>Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",source="self-written-injected-tests-not-original-execution",scenarios=Rows.Count,checks=Checks,strictBoundaryOperations=Operations,newLocalRequiredSignatures=4,newUnknownNativeCallees=1,originalExecuted=false,originalEmulated=false,schedulerReimplemented=false,productionAdapterProvided=false,cases=Rows},new JsonSerializerOptions{WriteIndented=true}));
}
sealed class Image(Script s,string name):IC0Image,IName
{
    public string Name=>name;
    public IC0Image AddressAt(long o)=>s.Call<IC0Image>($"{name}.LEA({o:x})");
    public ulong ReadU64(int o)=>s.Call<ulong>($"{name}.R64({o:x})");
    public void WriteU64(int o,ulong v)=>s.Call($"{name}.W64({o:x},{v})");
}
sealed class C0Native(Script s):IC0Native
{public void Unknown59278C(IC0Image c)=>s.Call("Unknown59278C("+Script.Name(c)+")");}
