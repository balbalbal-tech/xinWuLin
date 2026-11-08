using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
byte[] rows=new byte[88];"wolf"u8.CopyTo(rows);"bee"u8.CopyTo(rows.AsSpan(44));BinaryPrimitives.WriteInt32LittleEndian(rows.AsSpan(40),10);BinaryPrimitives.WriteInt32LittleEndian(rows.AsSpan(84),20);
C(NpcBlueAdmission.Name90c752(rows,()=>2,"bee\0"u8)==20);C(NpcBlueAdmission.Name90c752(rows,()=>2,"none\0"u8)==0);
C(NpcBlueAdmission.Name90c752(rows,()=>3,"wolf\0"u8)==10);bool blocked=false;try{NpcBlueAdmission.Name90c752(rows,()=>3,"none\0"u8);}catch(NotSupportedException){blocked=true;}C(blocked);
foreach(int gate in Enumerable.Range(0,7))
{
 var c=new Calls{Gate=gate,Rows=rows};bool accepted=NpcBlueAdmission.Run905e4a(7,c);
 C(accepted==(gate==6));C(c.Rng==(gate>=5?1:0));
 if(gate==6)C(c.Log.SequenceEqual(new[]{"lookup","kind","flags","level","select","world","frame","key","history","word22","key","count","word1e","name","word20","word20","word1c","rng"}));
}
foreach(int probability in new[]{0,100,65535})
{
 var c=new Calls{Rows=rows,Probability=(ushort)probability};C(NpcBlueAdmission.Run905e4a(7,c)==(probability>50));C(c.Rng==1);
}
var capped=new Calls{Rows=rows,Count=5};C(!NpcBlueAdmission.Run905e4a(7,capped)&&capped.Rng==0);
var wrap=new Calls{Rows=rows,Percentage=65535,NameValue=int.MinValue};C(!NpcBlueAdmission.Run905e4a(7,wrap)&&wrap.Rng==0);
Console.WriteLine($"PASS {n}; original admission order/RNG with bounded44byte converted-name lookup; live world loader/9061b6 execution not claimed");
sealed class Calls:IBlueAdmissionCalls,IBlueAdmissionNpc
{
 public int Gate=6,Rng,Count;public byte[]Rows=[];public ushort Probability=100,Percentage=100;public int?NameValue;public List<string>Log=new();
 public IBlueAdmissionNpc?Lookup4bb42e(int i){Log.Add("lookup");return Gate==0?null:this;}
 public int ReadField(int o){Log.Add(o==0x15c?"kind":o==0xd6?"level":"world");return o==0x15c?(Gate==1?1:0):o==0xd6?20:2;}
 public int Flags4d48e2(int mask){Log.Add("flags");return Gate==2?1:0;}
 public int Select9060e8(int l){Log.Add("select");return Gate==3?-1:0;}
 public int Template4d48ce(){Log.Add("key");return 42;}
 public ReadOnlyMemory<byte>NameAc()=>new byte[]{119,111,108,102,0};
 public int ReadFrame1c(){Log.Add("frame");return 2000;}
 public int History90c6d4(int w,int t){Log.Add("history");return Gate==4?1999:0;}
 public int Count5d78e4(int w,int t){Log.Add("count");return Count;}
 public int Name90c752(int w,ReadOnlyMemory<byte> name){Log.Add("name");return NameValue??NpcBlueAdmission.Name90c752(Rows,()=>2,name.Span);}
 public ushort ReadSelectedWord(int s,int o){Log.Add($"word{o:x}");return o switch{0x22=>1,0x1e=>Percentage,0x20=>5,0x1c=>Gate==5?(ushort)0:Probability,_=>throw new Exception()};}
 public int Rand100(){Log.Add("rng");Rng++;return 50;}
}
