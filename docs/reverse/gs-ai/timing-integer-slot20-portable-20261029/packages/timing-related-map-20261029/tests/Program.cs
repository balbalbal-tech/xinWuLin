using GsRecovery.TimingRelatedMap20261029;
using System.Text.Json;
static class Program {
 const ulong Receiver=0x1000,Map=Receiver+0x87260,Local=0x90000,Node=0x80000;
 static int checks;static List<string> cases=new();
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a} != {b}");}
 static void Case(string n,Action a){a();cases.Add(n);}
 static void Missing(Action a){try{a();}catch(KeyNotFoundException){checks++;return;}throw new Exception("missing storage accepted");}
 static (Memory,RelatedMap) New(bool scratch=true){var m=new Memory();if(scratch)m.Seed(Local,16,0xaa);return(m,new(m));}
 static void Tree(Memory m,int key,ulong related=Receiver){m.Put(unchecked(related+0x87270),Node,8);m.Put(Node+16,0,8);m.Put(Node+24,0,8);m.Put(Node+32,unchecked((uint)key),4);m.Put(Node+36,0x1122334455667788,8);m.Put(Node+44,0x99aabbccddeeff00,8);}
 static void Main(){
 Case("constructor eight writes leaves padding9",()=>{var(m,f)=New();f.Construct4F2D44(Local);for(int i=0;i<16;i++)Eq(m.Data[Local+(ulong)i],(byte)(i==9?0xaa:0));Eq(string.Join(',',m.Events),"W2:90000,W2:90002,W2:90004,W2:90006,W1:90008,W2:9000a,W2:9000c,W2:9000e");});
 Case("constructor missing backing required",()=>{var(_,f)=New(false);Missing(()=>f.Construct4F2D44(Local));});
 Case("empty real tree zeroes all16 after Find",()=>{var(m,f)=New();m.Put(Map+16,0,8);Eq(f.Read4E6812(Receiver,7,Local),new Return16(0,0));Eq(m.Data[Local+9],(byte)0);Eq(string.Join(',',m.Events.Skip(8)),"R8:88270,C16:90000,R8:90000,R8:90008");});
 Case("present actual payload and signed keys",()=>{foreach(int key in new[]{int.MinValue,-7,0,int.MaxValue}){var(m,f)=New();Tree(m,key);Eq(f.Read4E6812(Receiver,key,Local),new Return16(0x1122334455667788,0x99aabbccddeeff00));Eq(string.Join(',',m.Events.TakeLast(3)),"C16:90000,R8:80024,R8:8002c");}});
 Case("actual missing key uses zero not payload",()=>{var(m,f)=New();Tree(m,7);Eq(f.Read4E6812(Receiver,-7,Local),new Return16(0,0));Eq(m.Events.Contains("R8:80024"),false);});
 Case("missing map fails before clear",()=>{var(m,f)=New();Missing(()=>f.Read4E6812(Receiver,7,Local));Eq(m.Events.Any(x=>x.StartsWith("C16")),false);Eq(m.Data[Local+9],(byte)0xaa);});
 Case("found requires first payload",()=>{var(m,f)=New();Tree(m,7);m.Data.Remove(Node+36);Missing(()=>f.Read4E6812(Receiver,7,Local));Eq(m.Events.Last(),"R8:80024");});
 Case("found requires second payload",()=>{var(m,f)=New();Tree(m,7);m.Data.Remove(Node+44);Missing(()=>f.Read4E6812(Receiver,7,Local));Eq(string.Join(',',m.Events.TakeLast(2)),"R8:80024,R8:8002c");});
 Case("second QWORD fresh after first callback",()=>{var(m,f)=New();Tree(m,7);m.After=(kind,a)=>{if(kind=="R8"&&a==Node+36)m.Put(Node+44,42,8);};Eq(f.Read4E6812(Receiver,7,Local),new Return16(0x1122334455667788,42));});
 Case("find mutation to local cleared after actual lookup",()=>{var(m,f)=New();Tree(m,7);m.After=(kind,a)=>{if(kind=="R8"&&a==Map+16)m.Seed(Local,16,0xbb);};f.Read4E6812(Receiver,7,Local);for(int i=0;i<16;i++)Eq(m.Data[Local+(ulong)i],(byte)0);});
 Case("captured found iterator remains after clear mutates tree",()=>{var(m,f)=New();Tree(m,7);m.After=(kind,a)=>{if(kind=="C16")m.Put(Map+16,0,8);};Eq(f.Read4E6812(Receiver,7,Local).Rax,0x1122334455667788UL);});
 Case("miss rereads local after clear boundary",()=>{var(m,f)=New();m.Put(Map+16,0,8);m.After=(kind,a)=>{if(kind=="C16")m.Put(Local+8,123,8);};Eq(f.Read4E6812(Receiver,7,Local),new Return16(0,123));});
 Case("constructor wrap64",()=>{var(m,f)=New(false);ulong a=unchecked(0UL-8UL);m.Seed(a,16,0xaa);f.Construct4F2D44(a);Eq(m.Data[1],(byte)0xaa);Eq(m.Data[0],(byte)0);Eq(m.Data[7],(byte)0);});
 Case("map address wrap64",()=>{var(m,f)=New();ulong a=unchecked(0UL-0x87260UL);Tree(m,7,a);Eq(f.Read4E6812(a,7,Local).Rdx,0x99aabbccddeeff00UL);Eq(m.Events.Contains("R8:10"),true);});
 Case("two related maps one backing no alias",()=>{var(m,f)=New();Tree(m,7);m.Put(Map+0x1000+16,0,8);Eq(f.Read4E6812(Receiver,7,Local).Rax,0x1122334455667788UL);Eq(f.Read4E6812(Receiver+0x1000,7,Local),new Return16(0,0));});
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_RELATED16_MAP_PARTIAL_LIFECYCLE_REQUIRED",scenarios=cases.Count,checks,cases}));
 }
}
sealed class Memory:IRelatedMemory {
 public Dictionary<ulong,byte> Data=new();public List<string> Events=new();public Action<string,ulong>? After;
 public void Seed(ulong a,int n,byte v){for(int i=0;i<n;i++)Data[unchecked(a+(ulong)i)]=v;}
 public void Put(ulong a,ulong v,int n){for(int i=0;i<n;i++)Data[unchecked(a+(ulong)i)]=unchecked((byte)(v>>(8*i)));}
 void Require(ulong a,int n){for(int i=0;i<n;i++)if(!Data.ContainsKey(unchecked(a+(ulong)i)))throw new KeyNotFoundException();}
 void Write(ulong a,ulong v,int n){Events.Add($"W{n}:{a:x}");Require(a,n);Put(a,v,n);After?.Invoke("W"+n,a);}
 public void WriteU8(ulong a,byte v)=>Write(a,v,1);public void WriteU16(ulong a,ushort v)=>Write(a,v,2);
 public void Clear16(ulong a){Events.Add($"C16:{a:x}");Require(a,16);Seed(a,16,0);After?.Invoke("C16",a);}
 ulong Read(ulong a,int n){Events.Add($"R{n}:{a:x}");ulong v=0;for(int i=0;i<n;i++)v|=(ulong)Data[unchecked(a+(ulong)i)]<<(8*i);After?.Invoke("R"+n,a);return v;}
 public ulong ReadU64(ulong a)=>Read(a,8);public int ReadI32(ulong a)=>unchecked((int)Read(a,4));
}
