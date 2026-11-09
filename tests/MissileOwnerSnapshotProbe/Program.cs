using Jianxia2.SourceComponents;
using Jianxia2.Server.GS.WalkStep;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
WalkWorldSnapshot Snapshot(string identity,long revision,byte? overlay,int world=3,int region=0)
{
 var raw=new uint?[512];Array.Fill(raw,0u);raw[2*32+3]=0x21;var first=new byte?[512];var second=new byte?[512];first[3*16+2]=overlay;second[3*16+2]=0;
 return new(identity,revision,world,region,1,0,0,raw,new int?[512],second,new byte?[512],first,"explicit immutable fixture, not registered NPC");
}
int reads=0;var current=Snapshot("owner-A",0,0);var probe=MissileOwnerSnapshotProbe.FromObservedReader(()=>{reads++;return current;},3,0);
for(int i=0;i<100;i++)
{
 current=Snapshot("owner-A",i*2,0);var a=probe.Inspect(2,3,20,20);Check(a.Terrain==0&&a.Revision==i*2);
 current=Snapshot("owner-A",i*2+1,1);var b=probe.Inspect(2,3,20,20);Check(b.Terrain==5&&b.Revision==i*2+1);
}
Check(reads==200);current=Snapshot("owner-A",200,null);Check(probe.Inspect(2,3,20,20).Terrain==null);
foreach(var s in new[]{Snapshot("other",201,0),Snapshot("owner-A",199,0),Snapshot("owner-A",201,0,4),Snapshot("owner-A",201,0,3,1)})
{current=s;bool rejected=false;try{probe.Inspect(2,3,20,20);}catch(InvalidOperationException){rejected=true;}Check(rejected);}
current=Snapshot("owner-A",202,0);Check(probe.Inspect(2,3,20,20).Revision==202);
var unavailable=MissileOwnerSnapshotProbe.FromObservedReader(()=>throw new ObjectDisposedException("fixture-owner"),3,0);bool stopped=false;try{unavailable.Inspect(0,0,0,0);}catch(ObjectDisposedException){stopped=true;}Check(stopped);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,realOwnerConstructorExecuted=false,npcRegistrationAttempted=false,readOnly=true}));
