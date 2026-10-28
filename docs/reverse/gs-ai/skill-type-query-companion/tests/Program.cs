using GsAiStaticRecovery.SkillType;
using System.Text.Json;
int checks=0,scenarios=0,ops=0;
void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
void Test(string name,Action<Fixture,SkillTypeQuery> action){var f=new Fixture();try{action(f,new(f,f));if(f.Q.Count!=0)throw new Exception("unconsumed reads");}catch(Exception e){throw new Exception(name,e);}scenarios++;ops+=f.Count;}
foreach(int id in new[]{0,1,-1,int.MinValue,int.MaxValue})
 Test("end no memory",(f,c)=>{f.Find=(map,key)=>{Eq(map,0x1108UL);Eq(key,id);return 0x1110;};Eq(c.Query5D7250(0x1000,id),-1);});
foreach(int slot in new[]{-1,-2,int.MinValue})
 Test("negative mapped slot",(f,c)=>{f.Find=(map,key)=>0x2000;f.I(0x2024,slot);Eq(c.Query5D7250(0x1000,17),-1);});
foreach(int slot in new[]{0,1,32768,int.MaxValue})
 foreach(int value in new[]{-1,0,14,20,50,int.MinValue})
 Test("positive slot no invented upper bound",(f,c)=>{f.Find=(map,key)=>0x2000;f.I(0x2024,slot);f.U(0x10c8,0x3000);f.I(0x3024+(ulong)slot*76,value);Eq(c.Query5D7250(0x1000,99),value);});
Test("null iterator not invented missing",(f,c)=>{f.Find=(map,key)=>0;f.I(0x24,0);f.U(0x10c8,0);f.I(0x24,50);Eq(c.Query5D7250(0x1000,1),50);});
Test("fresh calls same id changed type",(f,c)=>{f.Find=(map,key)=>0x2000;foreach(int t in new[]{14,20,50}){f.I(0x2024,0);f.U(0x10c8,0x3000);f.I(0x3024,t);Eq(c.Query5D7250(0x1000,7),t);}Eq(f.Finds,3);});
Test("find ref mutation remains local",(f,c)=>{f.Find=(map,key)=>{Eq(key,7);return 0x1110;};f.MutateKey=-123;Eq(c.Query5D7250(0x1000,7),-1);});
Test("wrapper ref mutation preserved",(f,c)=>{f.Find=(map,key)=>{Eq(map,0x1108UL);Eq(key,7);return 0x1110;};f.MutateKey=-123;int key=7;Eq(c.FindWrapper4F3858(0x1108,ref key),0x1110UL);Eq(key,-123);});
Test("wrap manager sentinel",(f,c)=>{ulong manager=ulong.MaxValue-0x100;f.Find=(map,key)=>{Eq(map,7UL);return 15;};Eq(c.Query5D7250(manager,2),-1);});
Test("wrap node and array",(f,c)=>{f.Find=(map,key)=>ulong.MaxValue-0x10;f.I(0x13,1);f.U(0x10c8,ulong.MaxValue-0x10);f.I(0x5f,20);Eq(c.Query5D7250(0x1000,2),20);});
Test("required native failure not default",(f,c)=>{bool thrown=false;try{c.Query5D7250(0x1000,1);}catch(InvalidOperationException){thrown=true;}Eq(thrown,true);});
Test("missing memory not default",(f,c)=>{f.Find=(map,key)=>0x2000;bool thrown=false;try{c.Query5D7250(0x1000,1);}catch(InvalidOperationException){thrown=true;}Eq(thrown,true);});
Test("local iterator helpers",(f,c)=>{ulong a=1,b=2;Eq(SkillTypeQuery.Different54AFBE(ref a,ref b),true);SkillTypeQuery.Construct4F94C8(ref a,b);Eq(SkillTypeQuery.Different54AFBE(ref a,ref b),false);Eq(SkillTypeQuery.Pair54AFE0(ref a),34UL);Eq(SkillTypeQuery.EndWrapper4F387E(ulong.MaxValue),7UL);});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios,checks,strictOperations=ops,requiredUnknownNativeFunctions=1,originalExecuted=false,productionAdapterProvided=false},new JsonSerializerOptions{WriteIndented=true}));
sealed class Fixture:ISkillTypeMemory,ISkillTypeNative {
 public Queue<(bool wide,ulong address,ulong value)> Q=new();public int Count,Finds;public Func<ulong,int,ulong>? Find;public int? MutateKey;
 public void I(ulong a,int v)=>Q.Enqueue((false,a,unchecked((uint)v)));public void U(ulong a,ulong v)=>Q.Enqueue((true,a,v));
 ulong Read(bool wide,ulong a){if(Q.Count==0)throw new InvalidOperationException("missing memory");var e=Q.Dequeue();if(e.wide!=wide||e.address!=a)throw new Exception($"read order/address {a:x} !={e.address:x}");Count++;return e.value;}
 public int ReadI32(ulong a)=>unchecked((int)Read(false,a));public ulong ReadU64(ulong a)=>Read(true,a);
 public ulong Find4F596A(ulong map,ref int key){Finds++;Count++;if(Find is null)throw new InvalidOperationException("unknown required native");ulong r=Find(map,key);if(MutateKey.HasValue)key=MutateKey.Value;return r;}
}
