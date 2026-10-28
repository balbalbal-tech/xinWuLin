using GsAiStaticRecovery.SkillType;
using GsAiStaticRecovery.SkillMap;
using System.Text.Json;
int checks=0,scenarios=0,ops=0;
void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
void Test(string name,Action<Memory,SkillMapFind,SkillTypeQuery> run){var m=new Memory();var find=new SkillMapFind(m);run(m,find,new SkillTypeQuery(m,find));scenarios++;ops+=m.Trace.Count;}
void Tree(Memory m){m.U(0x1118,0x2000);m.Node(0x2000,0,0x3000,0x4000,1);m.Node(0x3000,int.MinValue,0,0x5000,0);m.Node(0x5000,-1,0,0,2);m.Node(0x4000,int.MaxValue,0x6000,0,3);m.Node(0x6000,50,0,0,4);m.U(0x10c8,0x7000);for(int s=0;s<5;s++)m.I(0x7024+(ulong)s*76,100+s);}
foreach(int key0 in new[]{int.MinValue,-2,-1,0,1,49,50,51,int.MaxValue})
 Test("finite signed-tree",(m,f,q)=>{Tree(m);int key=key0;ulong expected=key switch{int.MinValue=>0x3000,-1=>0x5000,0=>0x2000,50=>0x6000,int.MaxValue=>0x4000,_=>0x1110};Eq(f.Find4F596A(0x1108,ref key),expected);Eq(key,key0);int t=key switch{int.MinValue=>100,-1=>102,0=>101,50=>104,int.MaxValue=>103,_=>-1};Eq(q.Query5D7250(0x1000,key),t);});
Test("empty no key read",(m,f,q)=>{m.U(0x1118,0);int key=4;Eq(f.Find4F596A(0x1108,ref key),0x1110UL);Eq(m.Trace.Count,1);Eq(q.Query5D7250(0x1000,4),-1);});
Test("fresh-final-key-read-not-cached",(m,f,q)=>{m.U(0x1118,0x2000);m.Node(0x2000,7,0,0,0);int key=7;int reads=0;m.After=e=>{if(e=="I@2020=7"&&++reads==1)m.I(0x2020,8);};Eq(f.Find4F596A(0x1108,ref key),0x1110UL);Eq(reads,1);Eq(m.Trace.Contains("I@2020=8"),true);});
Test("fresh-left-after-key-read",(m,f,q)=>{m.U(0x1118,0x2000);m.Node(0x2000,9,0,0,0);m.Node(0x3000,7,0,0,1);int key=7;m.After=e=>{if(e=="I@2020=9")m.U(0x2010,0x3000);};Eq(f.Find4F596A(0x1108,ref key),0x3000UL);});
Test("comparator-node-first-key-second",(m,f,q)=>{int key=1;m.I(0x2000,2);m.After=e=>key=3;Eq(f.NodeLess464AA0(0,0x2000,ref key),true);Eq(key,3);});
Test("comparator-key-first-node-second",(m,f,q)=>{int key=1;m.I(0x2000,2);m.After=e=>key=3;Eq(f.KeyLess464AA0(0,ref key,0x2000),true);Eq(key,3);});
Test("manager-base-read-after-original-find",(m,f,q)=>{Tree(m);m.After=e=>{if(e=="I@2020=0"){m.U(0x10c8,0x9000);m.I(0x9070,50);}};Eq(q.Query5D7250(0x1000,0),50);});
Test("negative-slot-still-not-a-type",(m,f,q)=>{Tree(m);m.I(0x2024,-1);Eq(q.Query5D7250(0x1000,0),-1);Eq(m.Trace.Any(x=>x.StartsWith("U@10c8")),false);});
Test("lookup-has-no-insert",(m,f,q)=>{Tree(m);int count=m.Bytes.Count;int key=17;Eq(f.Find4F596A(0x1108,ref key),0x1110UL);Eq(m.Bytes.Count,count);});
Test("wrap-header-empty",(m,f,q)=>{ulong map=ulong.MaxValue-7;m.U(8,0);int key=0;Eq(f.Find4F596A(map,ref key),0UL);});
Test("wrap-key-node",(m,f,q)=>{ulong node=ulong.MaxValue-0x10;m.U(0x1118,node);m.U(unchecked(node+0x10),0);m.I(0xf,7);int key=7;Eq(f.Find4F596A(0x1108,ref key),node);});
Test("missing-root-throws",(m,f,q)=>{int key=0;bool t=false;try{f.Find4F596A(0x1108,ref key);}catch(KeyNotFoundException){t=true;}Eq(t,true);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios,checks,storageOperations=ops,unknownNativeCallees=0,requiredStorageMethods=2,originalExecuted=false,productionAdapterProvided=false},new JsonSerializerOptions{WriteIndented=true}));
sealed class Memory:ISkillTypeMemory {
 public readonly Dictionary<ulong,byte> Bytes=new();public readonly List<string> Trace=new();public Action<string>? After;
 void Put(ulong a,ulong v,int n){for(int i=0;i<n;i++)Bytes[unchecked(a+(ulong)i)]=(byte)((v>>(8*i))&255);}
 public void U(ulong a,ulong v)=>Put(a,v,8);public void I(ulong a,int v)=>Put(a,unchecked((uint)v),4);
 ulong Get(ulong a,int n){ulong v=0;for(int i=0;i<n;i++)v|=(ulong)Bytes[unchecked(a+(ulong)i)]<<(8*i);return v;}
 public int ReadI32(ulong a){int v=unchecked((int)Get(a,4));string e=$"I@{a:x}={v}";Trace.Add(e);After?.Invoke(e);return v;}
 public ulong ReadU64(ulong a){ulong v=Get(a,8);string e=$"U@{a:x}={v:x}";Trace.Add(e);After?.Invoke(e);return v;}
 public void Node(ulong a,int key,ulong left,ulong right,int slot){U(a+0x10,left);U(a+0x18,right);I(a+0x20,key);I(a+0x24,slot);}
}
