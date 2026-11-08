using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool x){checks++;if(!x)throw new Exception($"check{checks}");}
for(int mask=0;mask<1024;mask++){
 var values=Enumerable.Range(0,10).Select(i=>(mask&(1<<i))!=0?370:999).ToArray();var owner=new MutexViewClear(values);int reads=0,recipients=0,sends=0;
 var boundary=owner.ClearReplacementPrefixReached60bec3(()=>{reads++;return 370;},()=>{recipients++;return 41;},(recipient,packet)=>{
  Check(recipient==41&&packet.Length==7&&packet[0]==0x4d&&BinaryPrimitives.ReadInt32LittleEndian(packet.AsSpan(3))==0);
  int i=BinaryPrimitives.ReadUInt16LittleEndian(packet.AsSpan(1))-154;Check((mask&(1<<i))!=0&&owner[i]==370);sends++;
 });
 Check(reads==10&&recipients==sends);Check(boundary.NextIndex==10&&boundary.NextOwnerOffset==0xb50&&!boundary.CompleteNativeScan);
 for(int i=0;i<10;i++)Check(owner[i]==((mask&(1<<i))!=0?0:999));
}
// Old ID is re-read, original compared slot value is captured before that getter.
var changing=new MutexViewClear(new[]{370,371,999,0,0,0,0,0,0,0});int at=0,count=0,id=370;
changing.ClearReplacementPrefixReached60bec3(()=>{int index=at++;if(index==0)changing[0]=999;return id;},()=>5,(_,p)=>{count++;int i=BinaryPrimitives.ReadUInt16LittleEndian(p.AsSpan(1))-154;changing[i]=888;id=371;});
Check(count==2&&changing[0]==0&&changing[1]==0);bool replay=false;try{changing.ClearReplacementPrefixReached60bec3(()=>370,()=>0,(_,_)=>{});}catch(InvalidOperationException){replay=true;}Check(replay);
// A send exception does not clear the current slot, earlier ones remain cleared.
var partial=new MutexViewClear(Enumerable.Repeat(370,10).ToArray());int n=0;
try{partial.ClearReplacementPrefixReached60bec3(()=>370,()=>0,(_,_)=>{if(++n==2)throw new ApplicationException();});}catch(ApplicationException){}
Check(partial.Faulted&&partial[0]==0&&partial[1]==370&&partial[9]==370);
Console.WriteLine($"PASS {checks} checks; stops explicitly before overlapping B50; native40 scan not completed");
