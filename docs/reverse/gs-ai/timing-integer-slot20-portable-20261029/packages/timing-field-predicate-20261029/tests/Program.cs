using GsRecovery.TimingFieldPredicate20261029;
using System.Text.Json;
static class Program {
 static int checks;static List<string> cases=new();
 static void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a} != {b}");}
 static void Case(string n,Action a){a();cases.Add(n);}
 static void Missing(Action a){try{a();}catch(KeyNotFoundException){checks++;return;}throw new Exception("missing storage accepted");}
 static (Memory,FieldPredicate) New(){var m=new Memory();return(m,new(m));}
 static void Fields(Memory m,ulong r,byte a=2,byte b=20,ushort c=0){m.Byte(unchecked(r+0x62cUL),a);m.Byte(unchecked(r+0x62dUL),b);m.Word(unchecked(r+0x62eUL),c);}
 static void Main(){
 Case("three getters full byte and word unsigned domains",()=>{var(m,f)=New();for(int i=0;i<256;i++){m.Byte(0x162c,(byte)i);m.Byte(0x162d,(byte)i);Eq(f.Read74CF50(0x1000),i);Eq(f.Read74CF86(0x1000),i);}for(int i=0;i<65536;i++){m.Word(0x162e,(ushort)i);Eq(f.Read74CFBE(0x1000),i);}});
 Case("first discriminator all byte values",()=>{for(int i=0;i<256;i++){var(m,f)=New();Fields(m,0x1000,(byte)i);Eq(f.Match74D2F2(0x1000),i==2?1:0);Eq(m.Reads.Count,i==2?3:1);}});
 Case("second discriminator all byte values",()=>{for(int i=0;i<256;i++){var(m,f)=New();Fields(m,0x1000,2,(byte)i);Eq(f.Match74D2F2(0x1000),i==20?1:0);Eq(m.Reads.Count,i==20?3:2);}});
 Case("word all65536 values range0to99",()=>{var(m,f)=New();Fields(m,0x1000);for(int i=0;i<65536;i++){m.Word(0x162e,(ushort)i);Eq(f.Match74D2F2(0x1000),i<=99?1:0);}});
 Case("successful exact reads byte byte word",()=>{var(m,f)=New();Fields(m,0x1000,2,20,99);Eq(f.Match74D2F2(0x1000),1);Eq(string.Join(',',m.Reads),"1:162c,1:162d,2:162e");});
 Case("first failure needs no remaining bytes",()=>{var(m,f)=New();m.Byte(0x162c,0);Eq(f.Match74D2F2(0x1000),0);Eq(m.Reads.Count,1);});
 Case("second failure needs no word",()=>{var(m,f)=New();m.Byte(0x162c,2);m.Byte(0x162d,19);Eq(f.Match74D2F2(0x1000),0);Eq(m.Reads.Count,2);});
 Case("first missing including zero receiver required",()=>{var(_,f)=New();Missing(()=>f.Match74D2F2(0));});
 Case("second missing required after first match",()=>{var(m,f)=New();m.Byte(0x162c,2);Missing(()=>f.Match74D2F2(0x1000));});
 Case("word missing required after both match",()=>{var(m,f)=New();m.Byte(0x162c,2);m.Byte(0x162d,20);m.Byte(0x162e,0);Missing(()=>f.Match74D2F2(0x1000));});
 Case("second read observes mutation",()=>{var(m,f)=New();Fields(m,0x1000,2,0);m.After=(a,n)=>{if(a==0x162c)m.Byte(0x162d,20);};Eq(f.Match74D2F2(0x1000),1);});
 Case("word read observes mutation",()=>{var(m,f)=New();Fields(m,0x1000,2,20,99);m.After=(a,n)=>{if(a==0x162d)m.Word(0x162e,100);};Eq(f.Match74D2F2(0x1000),0);});
 Case("no revalidation of captured first discriminator",()=>{var(m,f)=New();Fields(m,0x1000);m.After=(a,n)=>{if(a==0x162c)m.Byte(0x162c,0);};Eq(f.Match74D2F2(0x1000),1);Eq(f.Match74D2F2(0x1000),0);});
 Case("wrap64 field address",()=>{var(m,f)=New();ulong r=unchecked(0UL-0x62cUL);Fields(m,r,2,20,1);Eq(f.Match74D2F2(r),1);Eq(string.Join(',',m.Reads),"1:0,1:1,2:2");});
 Case("receiver isolation on same backing",()=>{var(m,f)=New();Fields(m,0x1000,2,20,0);Fields(m,0x2000,2,20,65535);Eq(f.Match74D2F2(0x1000),1);Eq(f.Match74D2F2(0x2000),0);});
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_FIVE_FIELD_FUNCTIONS_NOT_FULL_TIMING",scenarios=cases.Count,checks,cases}));
 }
}
sealed class Memory:IFieldMemory {
 readonly Dictionary<ulong,byte> data=new();public readonly List<string> Reads=new();public Action<ulong,int>? After;
 public void Byte(ulong a,byte b)=>data[a]=b;
 public void Word(ulong a,ushort w){data[a]=unchecked((byte)w);data[unchecked(a+1)]=unchecked((byte)(w>>8));}
 public byte ReadU8(ulong a){Reads.Add($"1:{a:x}");byte v=data[a];After?.Invoke(a,1);return v;}
 public ushort ReadU16(ulong a){Reads.Add($"2:{a:x}");ushort v=(ushort)(data[a]|data[unchecked(a+1)]<<8);After?.Invoke(a,2);return v;}
}
