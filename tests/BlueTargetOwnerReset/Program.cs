using System.Buffers.Binary;
using Jianxia2.SourceComponents;
int checks=0;void C(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
foreach(int length in new[]{0xa2,0xa3,0xc0})foreach(byte fill in new byte[]{0,1,127,128,255}){
 var bytes=Enumerable.Repeat(fill,length).ToArray();BlueTargetOwnerReset.Run5e2022(bytes);
 for(int i=0;i<length;i++)C(bytes[i]==(i<=0x10||i>=0x78&&i<0xa2?0:fill));
 var first=bytes.ToArray();BlueTargetOwnerReset.Run5e2022(bytes);C(bytes.SequenceEqual(first));
 // NEW adapter reconstructs observed slots, not a native owner allocation.
 var p=new BlueTargetPriority(Enumerable.Range(0,3).Select(i=>new BlueTargetSlot(
 BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(0x78+i*4)),
 BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(0x84+i*4)),
 BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(0x90+i*4)),
 BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(0x9c+i*2)))));
 C(p.Select5e1f5c()==0);
 p.ApplyDamageTail5e15ca(7,100,0,()=>180);
 C(p.Inspect(2)==new BlueTargetSlot(7,100,180,0));C(p.Select5e1f5c()==7);
}
for(int length=0;length<0xa2;length++){
 var bytes=Enumerable.Repeat((byte)0xa5,length).ToArray();bool rejected=false;
 try{BlueTargetOwnerReset.Run5e2022(bytes);}catch(ArgumentException){rejected=true;}
 C(rejected);C(bytes.All(b=>b==0xa5));
}
// Sliced actual memory: no writes outside the supplied observed owner span.
var backing=Enumerable.Repeat((byte)0x5a,0xc2).ToArray();BlueTargetOwnerReset.Run5e2022(backing.AsSpan(16,0xa2));
C(backing.Take(16).All(b=>b==0x5a)&&backing.Skip(16+0xa2).All(b=>b==0x5a));
Console.WriteLine($"PASS {checks} checks; full observed owner reset, preserved unrelated bytes and neutral target reuse; no Host/constructor claim");
