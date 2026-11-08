using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
uint[] domain={0,1,80,695,0x7fffffff,0x80000000,0xffffffff};
for(int mask=0;mask<128;mask++)foreach(uint query in domain)
{
 var input=domain.Where((k,i)=>(mask&(1<<i))!=0).SelectMany(k=>new[]{k,k,k}).ToArray();var owner=new ObservedAf8Keys(input);
 Check(owner.OrderedDistinctKeys.SequenceEqual(input.Distinct().OrderBy(x=>x)));
 ulong expected=(ulong)input.Count(x=>x==query);Check(owner.EraseEqualNormalCompletion(query)==expected);
 Check(owner.Count==(ulong)input.Length-expected&&owner.CountEqual(query)==0);
 foreach(uint key in domain)Check(owner.CountEqual(key)==(key==query?0UL:(ulong)input.Count(x=>x==key)));
 Check(owner.EraseEqualNormalCompletion(query)==0);
}
// Nonnull-target cleanup sends every duplicate view BEFORE erasing any AF8 key.
foreach(int skill in new[]{80,695,-1,int.MinValue})
{
 var owner=new MutexViewAndAf8(Enumerable.Repeat(skill,10).ToArray(),new[]{unchecked((uint)skill),81u,unchecked((uint)skill)});int sends=0;
 owner.ClearReached60c823To60c8ea(skill,()=>42,(recipient,packet)=>{Check(recipient==42&&packet[0]==0x4d&&BinaryPrimitives.ReadUInt16LittleEndian(packet.AsSpan(1))==154+sends);Check(owner.Af8.CountEqual(unchecked((uint)skill))==2);sends++;});
 Check(sends==10&&owner.Af8.Count==1&&owner.Af8.CountEqual(81)==1);Check(Enumerable.Range(0,10).All(i=>owner.Views[i]==0));
}
// Sending failure preserves AF8, while earlier view clear remains real and is not rolled back.
var failed=new MutexViewAndAf8(Enumerable.Repeat(695,10).ToArray(),new uint[]{695,695});int attempt=0;
try{failed.ClearReached60c823To60c8ea(695,()=>0,(_,_)=>{if(++attempt==2)throw new ApplicationException();});throw new Exception();}catch(ApplicationException){}
Check(failed.Faulted&&failed.Views[0]==0&&failed.Views[1]==695&&failed.Af8.Count==2);
try{failed.ClearReached60c823To60c8ea(695,()=>0,(_,_)=>{});throw new Exception();}catch(InvalidOperationException){checks++;}
// No view matches still performs AF8 erase; no packet or target-value getter needed.
var noView=new MutexViewAndAf8(new int[10],new uint[]{695});noView.ClearReached60c823To60c8ea(695,()=>throw new Exception(),(_,_)=>throw new Exception());Check(noView.Af8.Count==0);
Console.WriteLine($"PASS {checks} checks; unsigned duplicate-key AF8 success projection after actual view clears; not native tree/Host.");
