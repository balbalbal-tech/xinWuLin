using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;
void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
int Read(byte[] b,int o)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(o,4));
for(int n=2;n<=64;n++)
{
 var indices=MissileIndexOrder.CreateFresh(n);Check(indices.CopyOrder().SequenceEqual(Enumerable.Range(0,n)));Check(indices.CopyInverse().SequenceEqual(indices.CopyOrder()));
 indices.Commit(n-1);var prior=indices.CopyOrder();var inverse=indices.CopyInverse();indices.ResetCountOnly();
 Check(indices.ActiveCount==0&&indices.CopyOrder().SequenceEqual(prior)&&indices.CopyInverse().SequenceEqual(inverse));
 Check(indices.ReadNext()==n-1); // reset is not identity initialization
 var bodies=Enumerable.Range(0,n).Select(_=>new byte[0x120]).ToArray();
 foreach(var b in bodies){BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(0x2c,4),-1);b[0x110]=77;}
 var owner=MissileCreationSlice.FromFreshIndexInitialization(3,bodies);owner.BindRegionObservation(0,true);
 Check(Read(owner.CopyBody(0),0x110)==77); // reserved slot excluded from69540a loop
 for(int i=1;i<n;i++)Check(Read(owner.CopyBody(i),0x110)==i&&Read(owner.CopyBody(i),0x2c)==-1&&Read(bodies[i],0x110)==77);
 for(int i=1;i<n;i++)Check(owner.CreateFromCoordinateObservation(new(0,0,0,0,0)).CandidateIndex==i);
 bool stopped=false;try{owner.ResetQuiescentIndexCount();}catch(InvalidOperationException){stopped=true;}Check(stopped&&owner.ActiveCount==n-1);
 for(int i=1;i<n;i++)Check(owner.ReleaseOwned(i,new(0,0))==ReleaseBoundary.ReleasedFiniteObject);
 int next=owner.PeekFree();owner.ResetQuiescentIndexCount();Check(owner.PeekFree()==next&&owner.ActiveCount==0);
 Check(owner.CreateFromCoordinateObservation(new(0,0,0,0,0)).CandidateIndex==next&&Read(owner.CopyBody(next),0x110)==next);
}
Check(MissileIndexOrder.CreateFresh(1).ReadNext()==0);
foreach(int bad in new[]{0,-1,65537}){bool rejected=false;try{MissileIndexOrder.CreateFresh(bad);}catch(ArgumentOutOfRangeException){rejected=true;}Check(rejected);}
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,gameRuntimeHook=false}));
