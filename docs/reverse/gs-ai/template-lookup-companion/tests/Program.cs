using GsAiStaticRecovery.Template;
using System.Text.Json;
int checks=0,scenarios=0,ops=0;
void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
void Test(string name,Action<Memory,TemplateLookup> run){var m=new Memory();try{run(m,new(m));}catch(Exception e){throw new Exception(name,e);}scenarios++;ops+=m.Trace.Count;}
void Tree(Memory m){m.U(0x1010,0x2000);m.Node(0x2000,int.MinValue,0x3000,0x4000);m.Node(0x3000,0,0,0x5000);m.Node(0x5000,int.MaxValue,0,0);m.Node(0x4000,-1,0,0);}
foreach(int id in new[]{0,1,int.MaxValue,int.MinValue,-2,-1})
 Test("unsigned-template-tree",(m,c)=>{Tree(m);ulong expected=id switch{0=>0x3024,int.MaxValue=>0x5024,int.MinValue=>0x2024,-1=>0x4024,_=>0x1060};Eq(c.Lookup5F816A(0x1000,id),expected);});
Test("empty-fallback-not-null",(m,c)=>{m.U(0x1010,0);Eq(c.Lookup5F816A(0x1000,0),0x1060UL);Eq(m.Trace.Count,1);});
Test("inline-template-not-pointer-load",(m,c)=>{m.U(0x1010,0x2000);m.Node(0x2000,7,0,0);Eq(c.Lookup5F816A(0x1000,7),0x2024UL);Eq(m.Trace.Any(x=>x.Contains("2024")),false);});
Test("fresh-final-unsigned-compare",(m,c)=>{m.U(0x1010,0x2000);m.Node(0x2000,7,0,0);int n=0;m.After=e=>{if(e=="I@2020=7"&&++n==1)m.I(0x2020,-1);};Eq(c.Lookup5F816A(0x1000,7),0x1060UL);});
Test("fresh-left-pointer-after-key",(m,c)=>{m.U(0x1010,0x2000);m.Node(0x2000,-1,0,0);m.Node(0x3000,7,0,0);m.After=e=>{if(e=="I@2020=-1")m.U(0x2010,0x3000);};Eq(c.Lookup5F816A(0x1000,7),0x3024UL);});
Test("compare-first-node-then-ref-key",(m,c)=>{int key=0;m.I(0x2000,int.MaxValue);m.After=e=>key=-1;Eq(c.NodeLess45D3A8(0,0x2000,ref key),true);});
Test("compare-first-ref-key-then-node",(m,c)=>{int key=0;m.I(0x2000,int.MinValue);m.After=e=>key=-1;Eq(c.KeyLess45D3A8(0,ref key,0x2000),true);});
Test("zero-and-iterator-locals",(m,c)=>{ulong a=9,b=1;TemplateLookup.Zero5FE536(ref a);Eq(a,0UL);Eq(TemplateLookup.Different5D7E7C(ref a,ref b),true);TemplateLookup.Construct5D9474(ref a,b);Eq(TemplateLookup.Equal5D9452(ref a,ref b),true);Eq(TemplateLookup.Pair5FE54C(ref a),33UL);});
Test("wrap-manager-fallback",(m,c)=>{ulong manager=ulong.MaxValue-0xf;m.U(0,0);Eq(c.Lookup5F816A(manager,7),0x50UL);});
Test("wrap-node-inline-address",(m,c)=>{ulong node=ulong.MaxValue-0x10;m.U(0x1010,node);m.U(ulong.MaxValue,0);m.I(0xf,7);Eq(c.Lookup5F816A(0x1000,7),0x13UL);});
Test("no-template-storage-default",(m,c)=>{bool t=false;try{c.Lookup5F816A(0x1000,7);}catch(KeyNotFoundException){t=true;}Eq(t,true);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios,checks,storageOperations=ops,unknownNativeCallees=0,requiredStorageMethods=2,unsignedTemplateKeys=true,originalExecuted=false,productionAdapterProvided=false},new JsonSerializerOptions{WriteIndented=true}));
sealed class Memory:ITemplateMemory {
 readonly Dictionary<ulong,byte> bytes=new();public List<string> Trace=new();public Action<string>? After;
 void Put(ulong a,ulong v,int n){for(int i=0;i<n;i++)bytes[unchecked(a+(ulong)i)]=(byte)((v>>(8*i))&255);}
 public void U(ulong a,ulong v)=>Put(a,v,8);public void I(ulong a,int v)=>Put(a,unchecked((uint)v),4);
 ulong Get(ulong a,int n){ulong v=0;for(int i=0;i<n;i++)v|=(ulong)bytes[unchecked(a+(ulong)i)]<<(8*i);return v;}
 public int ReadI32(ulong a){int v=unchecked((int)Get(a,4));string e=$"I@{a:x}={v}";Trace.Add(e);After?.Invoke(e);return v;}
 public ulong ReadU64(ulong a){ulong v=Get(a,8);string e=$"U@{a:x}={v:x}";Trace.Add(e);After?.Invoke(e);return v;}
 public void Node(ulong a,int key,ulong left,ulong right){U(a+0x10,left);U(a+0x18,right);I(a+0x20,key);}
}
