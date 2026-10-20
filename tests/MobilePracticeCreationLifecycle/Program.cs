using System.Reflection;
using System.Runtime.CompilerServices;
using Jianxia2.BusinessHost;

int checks=0;
void Check(bool condition,string label){if(!condition)throw new Exception(label);checks++;}
var registry=new MobilePracticeCreationRegistry();
object original=new(),equalA=new EqualIdentity(),equalB=new EqualIdentity();
Check(registry.GetOrCreate(original)==1,"first generation remains one");
Check(registry.GetOrCreate(original)==1,"same live identity stable");
Check(registry.GetOrCreate(equalA)==2&&registry.GetOrCreate(equalB)==3,"equal values remain distinct identities");
Check(!registry.TryGetValue(new object(),out long absent)&&absent==0,"lookup does not allocate");
var retired=AllocateRetired(registry,29*100);
for(int pass=0;pass<3;pass++){GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();}
Check(retired.All(reference=>!reference.IsAlive),"retired target identities collectible across 100 camp rounds");
Check(registry.TryGetValue(original,out long retained)&&retained==1,"held old receipt identity survives collection");
Check(registry.GetOrCreate(new object())==2904,"generation never aliases after collection");
var concurrent=new object();var values=new long[64];
Parallel.For(0,values.Length,i=>values[i]=registry.GetOrCreate(concurrent));
Check(values.All(value=>value==2905),"one generation for concurrent identity lookup");
Check(registry.GetOrCreate(new object())==2906,"duplicate lookups consume no generations");
var exhausted=new MobilePracticeCreationRegistry();object held=new();exhausted.GetOrCreate(held);
typeof(MobilePracticeCreationRegistry).GetField("lastGeneration",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(exhausted,long.MaxValue);
object rejected=new();bool overflow=false;try{exhausted.GetOrCreate(rejected);}catch(OverflowException){overflow=true;}
Check(overflow&&!exhausted.TryGetValue(rejected,out _),"overflow rejects without publishing alias");
Check(exhausted.GetOrCreate(held)==1,"existing identity remains readable at exhaustion");
GC.KeepAlive(original);GC.KeepAlive(equalA);GC.KeepAlive(equalB);GC.KeepAlive(registry);
Console.WriteLine($"PASS {checks}: NEW host receipt generations; 29 targets x 100 retirement rounds; no GS binary or target rule changes.");

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference[] AllocateRetired(MobilePracticeCreationRegistry registry,int count)
{
    var references=new WeakReference[count];
    for(int i=0;i<count;i++){object identity=new();registry.GetOrCreate(identity);references[i]=new(identity);}
    return references;
}
sealed class EqualIdentity
{
    public override bool Equals(object? other)=>other is EqualIdentity;
    public override int GetHashCode()=>1;
}
