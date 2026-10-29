using System.Text.Json;
using GsRecovery.TimingInteger20261029;
using GsRecovery.TimingNegativeRow20261029;
static class Program {
 const ulong A=0x1000,S=0x40000,M=0x10000,N=0x20000,R=0x30000;
 static int checks;static List<string> cases=new();
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a}!={b}");}
 static void Case(string n,Action a){a();cases.Add(n);}
 static void Missing(Action a){try{a();}catch(KeyNotFoundException){checks++;return;}throw new Exception("missing storage accepted");}
 static (Mem,NegativeRow) New(int kind=8,int mode=0,int level=3){var m=new Mem();m.Put(A+0x1394,0,2);m.I(S+0x18,kind);m.I(A+0x1c0+0x98*4,-10);m.I(A+0x1c0+0x93*4,20);m.I(unchecked(S+(ulong)(long)level*352UL+0xd0),-100);return(m,new(m));}
 static void Map(Mem m,int slot=1){m.Put(A+0x1394,7,2);m.U(0x1e8d920,M);m.U(M+0x118,N);m.U(N+0x10,0);m.U(N+0x18,0);m.I(N+0x20,7);m.I(N+0x24,slot);m.U(M+0xc8,R);m.I(R+76+0x24,8);}
 static void Main(){
 Case("fallback type8 mode0 attr98 then93",()=>{var(m,f)=New();Eq(f.IntegerBeforeFpAfterRequiredEntry(A,S,3,0),130);Eq(string.Join(',',m.Events),"2:2394,4:40018,4:1420,4:140c,4:404f0");});
 Case("nonzero modes omit93",()=>{foreach(int mode in new[]{1,-1,2,int.MinValue}){var(m,f)=New();Eq(f.IntegerBeforeFpAfterRequiredEntry(A,S,3,mode),110);Eq(m.Events.Count,4);}});
 Case("otherkind still reads98 butnot93",()=>{var(m,f)=New(7);Eq(f.IntegerBeforeFpAfterRequiredEntry(A,S,3,0),100);Eq(m.Events.Contains("4:1420"),true);Eq(m.Events.Contains("4:140c"),false);});
 Case("nonnegative98 becomeszero",()=>{foreach(int x in new[]{0,1,int.MaxValue}){var(m,f)=New();m.I(A+0x1c0+0x98*4,x);Eq(f.IntegerBeforeFpAfterRequiredEntry(A,S,3,1),100);}});
 Case("INTMIN negation wraps",()=>{var(m,f)=New();m.I(A+0x1c0+0x98*4,int.MinValue);Eq(f.IntegerBeforeFpAfterRequiredEntry(A,S,3,1),unchecked(int.MinValue+100));});
 Case("positive signedword actualmap type",()=>{var(m,f)=New(0);Map(m);Eq(f.IntegerBeforeFpAfterRequiredEntry(A,S,3,0),130);Eq(m.Events.Contains("4:40018"),false);Eq(m.Events.Contains("4:30070"),true);});
 Case("negative signedword bypassmanager",()=>{foreach(ushort x in new ushort[]{0x8000,0xffff}){var(m,f)=New();m.Put(A+0x1394,x,2);Eq(f.IntegerBeforeFpAfterRequiredEntry(A,S,3,0),130);Eq(m.Events.Contains("8:1e8d920"),false);}});
 Case("actualempty map type minusone",()=>{var(m,f)=New();m.Put(A+0x1394,7,2);m.U(0x1e8d920,M);m.U(M+0x118,0);Eq(f.IntegerBeforeFpAfterRequiredEntry(A,S,3,0),100);});
 Case("negative map slot noarray read",()=>{var(m,f)=New();Map(m,-1);Eq(f.IntegerBeforeFpAfterRequiredEntry(A,S,3,0),100);Eq(m.Events.Contains("8:100c8"),false);});
 Case("freshroot after getter",()=>{var(m,f)=New();Map(m);m.U(0x1e8d920,0);m.After=(a,n)=>{if(a==A+0x1394)m.U(0x1e8d920,M);};Eq(f.IntegerBeforeFpAfterRequiredEntry(A,S,3,0),130);});
 Case("freshrow after attributes",()=>{var(m,f)=New();m.After=(a,n)=>{if(a==A+0x1c0+0x93*4)m.I(S+3*352+0xd0,-200);};Eq(f.IntegerBeforeFpAfterRequiredEntry(A,S,3,0),230);});
 Case("negativelevel address signextends",()=>{var(m,f)=New(level:-1);Eq(f.IntegerBeforeFpAfterRequiredEntry(A,S,-1,0),130);Eq(m.Events.Last(),$"4:{S-352+0xd0:x}");});
 Case("signed arithmetic independent wraporacle",()=>{foreach(int x in new[]{int.MinValue,-1,0,1,int.MaxValue})foreach(int y in new[]{int.MinValue,-1,0,1,int.MaxValue}){var(m,f)=New();m.I(A+0x1c0+0x93*4,x);m.I(S+3*352+0xd0,y);long v=(10L+x-y)&0xffffffffL;Eq(f.IntegerBeforeFpAfterRequiredEntry(A,S,3,0),unchecked((int)(uint)v));}});
 Case("missingrealroot required",()=>{var(m,f)=New();m.Put(A+0x1394,7,2);Missing(()=>f.IntegerBeforeFpAfterRequiredEntry(A,S,3,0));});
 Case("missingrow required afterattributes",()=>{var(m,f)=New();m.Data.Remove(S+3*352+0xd0);Missing(()=>f.IntegerBeforeFpAfterRequiredEntry(A,S,3,0));Eq(m.Events.Contains("4:140c"),true);});
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_PARTIAL_NEGATIVE_ROW_INTEGER_ONLY_NOT_TIMING",scenarios=cases.Count,checks,cases}));
 }
}
sealed class Mem:IMemory {
 public Dictionary<ulong,byte> Data=new();public List<string> Events=new();public Action<ulong,int>? After;
 public void Put(ulong a,ulong v,int n){for(int i=0;i<n;i++)Data[unchecked(a+(ulong)i)]=unchecked((byte)(v>>(8*i)));}
 public void I(ulong a,int v)=>Put(a,unchecked((uint)v),4);public void U(ulong a,ulong v)=>Put(a,v,8);
 ulong Read(ulong a,int n){Events.Add($"{n}:{a:x}");ulong v=0;for(int i=0;i<n;i++)v|=(ulong)Data[unchecked(a+(ulong)i)]<<(8*i);After?.Invoke(a,n);return v;}
 public int ReadI32(ulong a)=>unchecked((int)Read(a,4));public ulong ReadU64(ulong a)=>Read(a,8);public byte ReadU8(ulong a)=>(byte)Read(a,1);public ushort ReadU16(ulong a)=>(ushort)Read(a,2);
}
