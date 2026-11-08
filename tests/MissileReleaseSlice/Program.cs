using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;
void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
void Write(byte[] b,int at,int n)=>BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(at,4),n);
int Read(byte[] b,int at)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(at,4));
byte[][] Bodies(int n){var a=Enumerable.Range(0,n).Select(_=>new byte[0x120]).ToArray();foreach(var b in a){Write(b,0x2c,-1);b[0]=77;b[0x118]=99;}return a;}
for(int n=2;n<=32;n++)
{
 var p=new MissileCreationSlice(4,Enumerable.Range(0,n).ToArray(),Bodies(n));p.BindRegionObservation(0,true);
 for(int i=1;i<n;i++)Check(p.CreateFromCoordinateObservation(new(0,2,3,4,5)).CandidateIndex==i);
 for(int cycle=0;cycle<20;cycle++)
 {
  int id=1+cycle%(n-1);var before=p.CopyBody(id);int count=p.ActiveCount;
  Check(p.ReleaseOwned(id,null)==ReleaseBoundary.TemplateObservationMissing);
  Check(p.ReleaseOwned(id,new(999,0))==ReleaseBoundary.TemplateObservationMissing);
  Check(p.ReleaseOwned(id,new(0,1))==ReleaseBoundary.AssociationCleanupUnsupported);
  Check(p.CopyBody(id).SequenceEqual(before)&&p.ActiveCount==count);
  Check(p.ReleaseOwned(id,new(0,0))==ReleaseBoundary.ReleasedFiniteObject);
  Check(!p.Members(0).Contains(id)&&p.ActiveCount==count-1&&p.PeekFree()==id);
  var image=p.CopyBody(id);Check(Read(image,0x2c)==-1&&Read(image,0x90)==-1&&Read(image,0x5c)==-1&&Read(image,0x114)==0);
  Check(image[0]==77&&image[0x118]==99);
  var stages=p.CopyReleaseCheckpoints();Check(stages.Length==3&&stages[0].BodyIdentity==id&&stages[1].BodyIdentity==-1);
  Check(stages[0].ActiveCount==count&&stages[1].ActiveCount==count&&stages[2].ActiveCount==count-1);
  Check(p.ReleaseOwned(id,new(0,0))==ReleaseBoundary.IdentityMismatch);
  Check(p.CreateFromCoordinateObservation(new(0,4,5,6,7)).CandidateIndex==id&&p.ActiveCount==count);
  Check(p.Members(0).Last()==id);
 }
 Check(p.ReleaseOwned(0,null)==ReleaseBoundary.InvalidIndex&&p.ReleaseOwned(n,null)==ReleaseBoundary.InvalidIndex);
}
var snapshots=Bodies(2);snapshots[1][0x30]=1;
var blocked=new MissileCreationSlice(0,new[]{0,1},snapshots);blocked.BindRegionObservation(0,true);blocked.CreateFromCoordinateObservation(new(0,0,0,0,0));
Check(blocked.ReleaseOwned(1,new(0,0))==ReleaseBoundary.AssociationCleanupUnsupported&&blocked.ActiveCount==1&&blocked.Members(0).Length==1);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,gameRuntimeHook=false}));
