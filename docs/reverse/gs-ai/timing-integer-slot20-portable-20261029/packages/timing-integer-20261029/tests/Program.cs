using GsRecovery.TimingInteger20261029;
using GsAiStaticRecovery.SkillMap;
using GsAiStaticRecovery.SkillType;
using System.Text.Json;
static class Program {
 static int checks; static List<string> cases=new();
 static void Eq<T>(T actual,T expected) {checks++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{actual} != {expected}");}
 static void Case(string name,Action a){a();cases.Add(name);}
 static void Missing(Action a){try{a();}catch(KeyNotFoundException){checks++;return;}throw new Exception("missing backing silently accepted");}
 static (Backing, IntegerLeaves) Fresh(){var m=new Backing();return(m,new(m));}
 static void Node(Backing m,ulong manager,int key,int value=-1) {m.Put(unchecked(manager+0x118),0x8000,8);m.Put(0x8010,0,8);m.Put(0x8018,0,8);m.I32(0x8020,key);m.I32(0x8024,value);}
 static void Main(){
 Case("unsigned byte all256 and separate signed AL context",()=>{var(m,f)=Fresh();for(int i=0;i<=255;i++){m.Put(0x23a0,(ulong)i,1);Eq(f.Byte6B158C(0x1000),i);Eq(CallerFragment.PositiveSignedAl(i),i>=1&&i<=127);}});
 Case("signed WORD full65536 domain",()=>{var(m,f)=Fresh();for(int i=0;i<=65535;i++){m.Put(0x2394,(ulong)i,2);Eq(f.Word6B15C8(0x1000),i<32768?i:i-65536);}});
 Case("getter fresh reads no snapshot",()=>{var(m,f)=Fresh();m.Put(0x23a0,1,1);Eq(f.Byte6B158C(0x1000),1);m.Put(0x23a0,255,1);Eq(f.Byte6B158C(0x1000),255);m.Put(0x2394,65535,2);Eq(f.Word6B15C8(0x1000),-1);m.Put(0x2394,1,2);Eq(f.Word6B15C8(0x1000),1);});
 Case("getter wrap64 addresses",()=>{var(m,f)=Fresh();m.Put(0,255,1);Eq(f.Byte6B158C(unchecked(0UL-0x13a0UL)),255);m.Put(0,32768,2);Eq(f.Word6B15C8(unchecked(0UL-0x1394UL)),-32768);});
 Case("getter missing storage required including null",()=>{var(m,f)=Fresh();Missing(()=>f.Byte6B158C(0));m.Put(0x1394,1,1);Missing(()=>f.Word6B15C8(0));});
 Case("empty tree rejects before array reads",()=>{var(m,f)=Fresh();m.Put(0x1118,0,8);Eq(f.Listed5D72AE(0x1000,7),0);Eq(string.Join(',',m.Reads),"8:1118");});
 Case("missing tree not equivalent empty",()=>{var(_,f)=Fresh();Missing(()=>f.Exists5D740E(0x1000,7));});
 Case("present negative slot still exists",()=>{var(m,f)=Fresh();Node(m,0x1000,7,-99);Eq(f.Exists5D740E(0x1000,7),1);Eq(m.Reads.Contains("4:8024"),false);Eq(new SkillTypeQuery(m,new SkillMapFind(m)).Slot5D7476(0x1000,7),-99);});
 Case("existence does not require slot bytes",()=>{var(m,f)=Fresh();Node(m,0x1000,7);for(ulong a=0x8024;a<0x8028;a++)m.Data.Remove(a);Eq(f.Exists5D740E(0x1000,7),1);});
 Case("signed extreme keys hit and miss",()=>{foreach(int key in new[]{int.MinValue,-1,0,int.MaxValue}){var(m,f)=Fresh();Node(m,0x1000,key);Eq(f.Exists5D740E(0x1000,key),1);if(key!=int.MinValue)Eq(f.Exists5D740E(0x1000,int.MinValue),0);if(key!=int.MaxValue)Eq(f.Exists5D740E(0x1000,int.MaxValue),0);}});
 Case("all32 match positions exact row major early return",()=>{for(int at=0;at<32;at++){var(m,f)=Fresh();Node(m,0x1000,-7);for(int i=0;i<=at;i++)m.I32(0x1338UL+(ulong)i*4,i==at?-7:0);Eq(f.Listed5D72AE(0x1000,-7),1);Eq(string.Join(',',m.Reads.Where(x=>x.StartsWith("4:13"))),string.Join(',',Enumerable.Range(0,at+1).Select(i=>$"4:{0x1338+i*4:x}")));}});
 Case("all32 nonmatching returns zero",()=>{var(m,f)=Fresh();Node(m,0x1000,7);for(int i=0;i<32;i++)m.I32(0x1338UL+(ulong)i*4,0);Eq(f.Listed5D72AE(0x1000,7),0);Eq(m.Reads.Count(x=>x.StartsWith("4:13")),32);});
 Case("missing second array cell required",()=>{var(m,f)=Fresh();Node(m,0x1000,7);m.I32(0x1338,0);Missing(()=>f.Listed5D72AE(0x1000,7));});
 Case("fresh next cell mutation after first read",()=>{var(m,f)=Fresh();Node(m,0x1000,7);m.I32(0x1338,0);m.I32(0x133c,0);m.After=(a,n)=>{if(a==0x1338&&n==4)m.I32(0x133c,7);};Eq(f.Listed5D72AE(0x1000,7),1);Eq(m.Reads.Last(),"4:133c");});
 Case("same key reread by original Find sees mutation",()=>{var(m,f)=Fresh();Node(m,0x1000,7);int reads=0;m.After=(a,n)=>{if(a==0x8020&&n==4&&++reads==1)m.I32(0x8020,8);};Eq(f.Exists5D740E(0x1000,7),0);Eq(reads,2);});
 Case("wrapped manager header and array",()=>{var(m,f)=Fresh();ulong manager=unchecked(0UL-0x338UL);Node(m,manager,7);m.I32(0,7);Eq(f.Listed5D72AE(manager,7),1);Eq(m.Reads.Last(),"4:0");});
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_FOUR_INTEGER_LEAVES_NOT_FULL_TIMING",scenarios=cases.Count,checks,cases}));
 }
}
sealed class Backing:IMemory {
 public readonly Dictionary<ulong,byte> Data=new();public readonly List<string> Reads=new();public Action<ulong,int>? After;
 public void Put(ulong a,ulong v,int n){for(int i=0;i<n;i++)Data[unchecked(a+(ulong)i)]=unchecked((byte)(v>>(8*i)));}
 public void I32(ulong a,int v)=>Put(a,unchecked((uint)v),4);
 ulong Read(ulong a,int n){Reads.Add($"{n}:{a:x}");ulong value=0;for(int i=0;i<n;i++)value|=(ulong)Data[unchecked(a+(ulong)i)]<<(8*i);After?.Invoke(a,n);return value;}
 public byte ReadU8(ulong a)=>(byte)Read(a,1);public ushort ReadU16(ulong a)=>(ushort)Read(a,2);public int ReadI32(ulong a)=>unchecked((int)Read(a,4));public ulong ReadU64(ulong a)=>Read(a,8);
}
