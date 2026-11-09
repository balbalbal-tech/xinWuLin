"""Read-only source integration audit. This is not execution coverage or a runtime test."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2]
rules={
 'server/GS/WalkStep/NewSourceStationaryRegionOwner.cs':[
 'public WalkWorldSnapshot InspectRegion(int region)',
 'regions[region].World.Capture()',
 'Recovered_MovementOccupancy.AddAt6cfab6(region.Occupancy,x,y,0,0)',
 'Recovered_MovementOccupancy.RemoveAt6d048c(region.Occupancy,x,y,0)',
 'root.ReadKnownDword(0x15c)!=0',
 'root.ReadKnownDword(0x140)!=0',
 'region.Chain.Recovered_AppendAt4d4810(node)',
 'private readonly object generation=new()',
 'public sealed class NewSourceStationaryRegionOwner : IDisposable'],
 'server/GS/WalkStep/OwnedWalkWorld.cs':[
 'sourceOccupancy.CopyPlane(0x1170)',
 'sourceOccupancy.CopyPlane(0x1370)',
 'sourceOccupancy.CopyPlane(0x1570)',
 'Source occupancy can only be mutated through the source leaf.'],
 'server/GS/WalkStep/WalkStepContracts.cs':[
 'public long Revision { get; }',
 'public string Identity { get; }',
 'public uint?[] CopyStaticCells()',
 'public byte?[] CopyOverlay(int plane)'],
 'server/GS/WalkStep/FiniteWalkStep.cs':[
 'occupancy=world.CreateShadow()',
 'Recovered_MovementOccupancy.RemoveAt6d048c(occupancy,old.CellX,old.CellY,0)',
 'Recovered_MovementOccupancy.AddAt6cfab6(occupancy,location.CellX,location.CellY,0,0)'],
 'components/MissileMutableRegionTerrain/MissileMutableRegionTerrain.cs':[
 'occupancy=new(observed1170,observed1370,observed1570,provenance)',
 'private readonly New_OwnedOccupancyState occupancy'],
}
files=[]
for name,terms in rules.items():
 b=(ROOT/name).read_bytes();lines=b.decode().splitlines();hits=[]
 for term in terms:
  numbers=[i+1 for i,line in enumerate(lines) if term in line]
  assert numbers,(name,term)
  hits.append({'exactText':term,'lines':numbers})
 files.append({'path':name,'sha256':hashlib.sha256(b).hexdigest(),'sourceLocations':hits})
s=(ROOT/'server/GS/WalkStep/NewSourceStationaryRegionOwner.cs').read_text()
register=s[s.index('internal FiniteWalkAuthority Register'):s.index('internal void RequireCommittedFacts')]
ordered=['Recovered_AppendAt4d4810','pending.ChangeCount(true)','AddAt6cfab6','pending.Commit()']
positions=[register.index(term) for term in ordered];assert positions==sorted(positions)
retire=s[s.index('internal void RetireOrAbort'):s.index('public sealed partial class NewMobileRuntimeRegistry')]
ordered_retire=['Recovered_UnlinkAt4f2344','pending!.ChangeCount(false)','RemoveAt6d048c','pending!.Retire()']
pos=[retire.index(term) for term in ordered_retire];assert pos==sorted(pos)
print(json.dumps({'scope':'source-only bounded integration audit; no original or Host execution',
 'files':files,'registrationTextOrder':ordered,'retirementTextOrder':ordered_retire,
 'runtimeVerified':False,'frozenRegistrationAttempted':False},indent=2))
