using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;
void Check(bool x){checks++;if(!x)throw new Exception("check "+checks);}
IEnumerable<int[]> Permute(int[] a,int start=0)
{
 if(start==a.Length){yield return (int[])a.Clone();yield break;}
 for(int i=start;i<a.Length;i++)
 {
  (a[start],a[i])=(a[i],a[start]);foreach(var p in Permute(a,start+1))yield return p;
  (a[start],a[i])=(a[i],a[start]);
 }
}
foreach(var tail in Permute(new[]{1,2,3,4,5}))for(int count=0;count<=5;count++)for(int id=-1;id<=6;id++)foreach(bool release in new[]{false,true})
{
 int[] initial=new[]{0}.Concat(tail).ToArray();var p=new MissileIndexOrder(initial,count);
 int[] expected=(int[])initial.Clone();int nextCount=count;int at=Array.IndexOf(initial,id);
 bool valid=id>0&&id<6;bool change=valid&&(release?at<=count:at>count);
 if(change)
 {
  int target=release?count:count+1;
  (expected[at],expected[target])=(expected[target],expected[at]);nextCount+=release?-1:1;
 }
 var outcome=release?p.Release(id):p.Commit(id);
 Check(outcome==(!valid?IndexMutation.InvalidIndexDiagnosticBoundary:change?IndexMutation.Changed:IndexMutation.NoChange));
 Check(p.ActiveCount==nextCount&&p.CopyOrder().SequenceEqual(expected));
 int[] inverse=p.CopyInverse();for(int i=0;i<6;i++)Check(inverse[expected[i]]==i);
 int next=nextCount==5?0:expected[nextCount+1];Check(p.ReadNext()==next&&p.ActiveCount==nextCount);
 Check(p.ReadNext(-1)==next&&p.ActiveCount==(next==0?nextCount:nextCount+1));
 Check(initial.SequenceEqual(new[]{0}.Concat(tail))); // constructor never aliases caller storage
}
foreach(var bad in new[]{new[]{0,1,1},new[]{1,0},new[]{0,-1},new[]{0,3}})
{try{new MissileIndexOrder(bad,0);throw new Exception("bad permutation accepted");}catch(ArgumentException){checks++;}}
var one=new MissileIndexOrder(new[]{0},0);Check(one.ReadNext(1)==0&&one.ActiveCount==0);
// Failed creation after peek does not need release: no reservation was made.
var sample=new MissileIndexOrder(new[]{0,1,2,3},0);Check(sample.ReadNext()==1&&sample.ReadNext()==1);
sample.Commit(3);sample.Commit(2);sample.Release(3);Check(sample.ReadNext()==3);Check(sample.CopyOrder().SequenceEqual(new[]{0,2,3,1}));
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,scope="owned index permutation transitions only, no object allocation"}));
