using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
for(int mask=0;mask<1024;mask++)
{
 var input=Enumerable.Range(0,10).Select(i=>(mask&(1<<i))!=0?695:81).ToArray();var owner=new MutexViewClear(input);var sent=new List<int>();int recipient=0;
 owner.ClearReached60c823(695,()=>++recipient,(id,p)=>{int slot=BinaryPrimitives.ReadUInt16LittleEndian(p.AsSpan(1))-154;Check(id==sent.Count+1&&p.Length==7&&p[0]==0x4d&&BinaryPrimitives.ReadInt32LittleEndian(p.AsSpan(3))==0);Check(owner[slot]==695);sent.Add(slot);});
 Check(sent.SequenceEqual(Enumerable.Range(0,10).Where(i=>(mask&(1<<i))!=0)));
 for(int i=0;i<10;i++)Check(owner[i]==((mask&(1<<i))!=0?0:81));Check(input.SequenceEqual(Enumerable.Range(0,10).Select(i=>(mask&(1<<i))!=0?695:81)));
}
// Live future-slot changes participate; current-slot changes are cleared AFTER callback.
var live=new MutexViewClear(new[]{695,0,0,0,0,0,0,0,0,0});var calls=new List<int>();
live.ClearReached60c823(695,()=>-1,(id,p)=>{int i=BinaryPrimitives.ReadUInt16LittleEndian(p.AsSpan(1))-154;calls.Add(i);live[i]=999;if(i==0)live[9]=695;});Check(calls.SequenceEqual(new[]{0,9})&&live[0]==0&&live[9]==0);
// A throw on second packet leaves that slot intact; first clear is not rolled back or resent.
var failed=new MutexViewClear(Enumerable.Repeat(695,10).ToArray());int attempts=0;
try{failed.ClearReached60c823(695,()=>0,(_,_)=>{if(++attempts==2)throw new ApplicationException();});throw new Exception();}catch(ApplicationException){}
Check(failed.Faulted&&failed[0]==0&&failed[1]==695&&attempts==2);
try{failed.ClearReached60c823(695,()=>0,(_,_)=>{});throw new Exception();}catch(InvalidOperationException){checks++;}
// Source table is independently byte pinned, not inferred from sequential packet IDs.
byte[] raw=File.ReadAllBytes(args[0]);Check(raw.Length==40);for(int i=0;i<10;i++)Check(BinaryPrimitives.ReadInt32LittleEndian(raw.AsSpan(i*4))==154+i);
Console.WriteLine($"PASS {checks} checks; ten observed slots and original4D clear bytes; no network delivery claim.");
