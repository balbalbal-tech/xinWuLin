using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
for(int count=0;count<12;count++)for(int self=-1;self<count;self++)
{
 var owner=new HeldAssociations();var expected=new List<int>();for(int i=0;i<count;i++){int id=i==self?80:81+i%3;owner.AppendReached60eaf8(80,id);if(id!=80)expected.Add(id);}
 var calls=new List<int>();owner.RemoveReached60eb36(80,id=>{Check(owner.Contains(80));calls.Add(id);});Check(calls.SequenceEqual(expected));Check(!owner.Contains(80));
}
// Callback append is visible to the same traversal; duplicates are not coalesced.
var live=new HeldAssociations();live.AppendReached60eaf8(80,81);var liveCalls=new List<int>();live.RemoveReached60eb36(80,id=>{liveCalls.Add(id);if(liveCalls.Count==1){live.AppendReached60eaf8(80,81);live.AppendReached60eaf8(80,80);}});Check(liveCalls.SequenceEqual(new[]{81,81})&&!live.Contains(80));
// Finite recursive chain: child clears first, outer key remains during callback.
var chain=new HeldAssociations();chain.AppendReached60eaf8(1,2);chain.AppendReached60eaf8(2,3);var trace=new List<int>();
void Descend(int id){trace.Add(id);Check(chain.Contains(1));chain.RemoveReached60eb36(id,Descend);}chain.RemoveReached60eb36(1,Descend);Check(trace.SequenceEqual(new[]{2,3})&&!chain.Contains(1)&&!chain.Contains(2));
// Cycle is unsupported, not treated as success by early erase or a visited skip.
var cycle=new HeldAssociations();cycle.AppendReached60eaf8(1,2);cycle.AppendReached60eaf8(2,1);
void Cycle(int id)=>cycle.RemoveReached60eb36(id,Cycle);
try{cycle.RemoveReached60eb36(1,Cycle);throw new Exception();}catch(NotSupportedException){checks++;}Check(cycle.Faulted&&cycle.Contains(1)&&cycle.Contains(2));
// Partial deletion is retained if a later dependency fails.
var fail=new HeldAssociations();fail.AppendReached60eaf8(1,2);fail.AppendReached60eaf8(1,3);fail.AppendReached60eaf8(2,2);
try{fail.RemoveReached60eb36(1,id=>{if(id==3)throw new ApplicationException();fail.RemoveReached60eb36(id,_=>{});});throw new Exception();}catch(ApplicationException){}
Check(fail.Faulted&&fail.Contains(1)&&!fail.Contains(2));
// Actual finite held-node removal is reached through the association callback.
var associations=new HeldAssociations();associations.AppendReached60eaf8(80,81);associations.AppendReached60eaf8(80,81);var held=new HeldEffectActivation();var record=new ActivationRecord(new byte[160],1){Skill18=81,Count34=1};held.AppendObserved(HeldEffectList.A98,record);
int revokes=0,releases=0,lookups=0;
void Remove(int id){lookups++;held.RemoveNullTargetReached60c60c(HeldEffectList.A98,id,()=>null,_=>0,_=>0,_=>1,_=>0,key=>associations.RemoveReached60eb36(key,Remove),_=>revokes++,_=>releases++);}
var views=new MutexViewAndAf8(new[]{80,0,0,0,0,0,0,0,0,0},new uint[]{80,80});views.ClearReached60c823To60c8ea(80,()=>1,(_,_)=>Check(associations.Contains(80)));
associations.RemoveReached60eb36(80,Remove);Check(lookups==2&&revokes==1&&releases==1&&record.RetiredByMutexRemoval&&!associations.Contains(80)&&views.Af8.Count==0);
held.EnableReached60dbae(_=>null,_=>0,_=>throw new Exception());
Console.WriteLine($"PASS {checks} checks; dynamic BE8 traversal and finite held removal; cycles/real NPC not claimed.");
