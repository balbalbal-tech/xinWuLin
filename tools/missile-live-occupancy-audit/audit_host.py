"""Read-only current Host source boundary audit; no reflection or runtime setup."""
from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2]
terms={
 'server-business/Online/SourceWorldPopulation.cs':[
 'private SourceFixedSharedRegionSession? fixedSession;',
 'internal bool UsesSharedFixed=>Startup.FixedPopulation?.MembershipProfile is not null;'],
 'server-business/Online/SourceWorldPopulation.Fixed.cs':[
 'if(fixedPlan.MembershipProfile is not null)fixedSession=new(registry,world,WorldEpoch);',
 'MobileOrdinaryMapEntry.CreateFixed(admitted,uid,instance,time,registry,world,used,fixedSession)'],
 'server-business/Online/SourceFixedSharedRegionSession.cs':[
 'internal sealed class SourceFixedSharedRegionSession',
 'private readonly NewSourceStationaryRegionOwner owner;',
 'new uint?[512],new int?[512]',
 'internal WalkWorldSnapshot InspectRegion(int region)',
 'return owner.InspectRegion(region);'],
 'server-business/Online/SourceFixedRuntimeFactory.cs':[
 'if(shared is not null&&(t.SourceKind is null or 4||p.InternalKind!=0))',
 'NewSourceStationaryNpcRuntime.CreateShared('],
 'components/MissileOwnerSnapshotProbe/MissileOwnerSnapshotProbe.cs':[
 'public MissileOwnerSnapshotProbe(NewSourceStationaryRegionOwner owner',
 ':this(()=>owner.InspectRegion(region),expectedWorld,region)',
 'public static MissileOwnerSnapshotProbe FromObservedReader'],
}
result=[]
for name,needles in terms.items():
 b=(root/name).read_bytes();lines=b.decode().splitlines();locations=[]
 for needle in needles:
  hits=[i+1 for i,line in enumerate(lines) if needle in line];assert hits,(name,needle)
  locations.append({'text':needle,'lines':hits})
 result.append({'path':name,'sha256':hashlib.sha256(b).hexdigest(),'locations':locations})
print(json.dumps({'files':result,'runtimeExecuted':False,'privateReflectionUsed':False,'registrationAttempted':False},indent=2))
