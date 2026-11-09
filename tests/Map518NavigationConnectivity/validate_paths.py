"""Check engine paths against the union of original convex polygons, not samples."""
import argparse,collections,json,math,pathlib
ROOT=pathlib.Path(__file__).resolve().parents[2]
def interval(a,b,poly):
 # Clip segment to a convex polygon with winding-independent half planes.
 area=sum(p[0]*q[1]-q[0]*p[1] for p,q in zip(poly,poly[1:]+poly[:1]));sign=1 if area>0 else -1
 low,high=0.,1.
 for p,q in zip(poly,poly[1:]+poly[:1]):
  ex,ey=q[0]-p[0],q[1]-p[1]
  start=sign*(ex*(a[1]-p[1])-ey*(a[0]-p[0]));delta=sign*(ex*(b[1]-a[1])-ey*(b[0]-a[0]))
  epsilon=1e-5*math.hypot(ex,ey)
  if abs(delta)<1e-15:
   if start < -epsilon:return None
  elif delta>0:low=max(low,(-epsilon-start)/delta)
  else:high=min(high,(-epsilon-start)/delta)
  if low>high:return None
 return (max(0.,low),min(1.,high))
def covered(a,b,polys):
 ranges=sorted(x for p in polys if (x:=interval(a,b,p)) is not None)
 end=0.
 for lo,hi in ranges:
  if lo>end+1e-8:return False
  end=max(end,hi)
  if end>=1-1e-8:return True
 return False

def validate(path, regions_only=False):
 r=json.loads(path.read_text());m=json.loads((ROOT/'tests/Map518NavigationResource/resources/navigation.manifest.json').read_text())
 polys=[[[m['vertices'][i][0],m['vertices'][i][2]] for i in p] for p in m['polygons']]
 adjacency=collections.defaultdict(set)
 for u,v,*_ in m['sourcePortals']:adjacency[u].add(v);adjacency[v].add(u)
 visited={0};queue=[0]
 while queue:
  for v in adjacency[queue.pop()]-visited:visited.add(v);queue.append(v)
 assert len(visited)==301
 assert len(r['paths'])==300
 if not regions_only:assert r['status']=='PASS_ENGINE_REACHABILITY_NOT_OPEN' and all(p['reaches'] for p in r['paths'])
 assert {p['to_polygon'] for p in r['paths']}==set(range(1,301))
 segments=0
 for p in r['paths']:
  assert p['from_polygon']==0 and len(p['points'])>=2
  endpoint=p['points'][-1]
  assert interval([endpoint[0],endpoint[2]],[endpoint[0],endpoint[2]],polys[p['to_polygon']]) is not None, ('wrong target polygon',p['to_polygon'])
  for a,b in zip(p['points'],p['points'][1:]):
   assert all(math.isfinite(x) for x in a+b)
   assert abs(a[1]-m['vertices'][0][1])<1e-5 and abs(b[1]-m['vertices'][0][1])<1e-5
   assert covered([a[0],a[2]],[b[0],b[2]],polys), ('path outside source union',p['to_polygon'],a,b)
   segments+=1
 # Negative control: an outside segment must not pass merely through overlap.
 assert not covered([0.,0.],[1.,1.],polys)
 assert not covered([-1,0],[2,0],[[[0,-1],[1,-1],[1,1],[0,1]]])
 return dict(status=('PASS_SOURCE_REGION_CONNECTIVITY_NOT_EXACT_ENDPOINT_NOT_OPEN' if regions_only else 'PASS_EXACT_ENDPOINTS_AND_SOURCE_UNION_NOT_OPEN'),exactEndpointChecksPassed=sum(p['reaches'] for p in r['paths']),exactEndpointChecksFailed=sum(not p['reaches'] for p in r['paths']),sourceConnectedPolygons=len(visited),paths=300,segments=segments,spatialTolerance=1e-5,mapOpened=False,entryPoint=None)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('paths',type=pathlib.Path);p.add_argument('--regions-only',action='store_true',help='separate region connectivity metric; does not pass exact endpoint assertions');a=p.parse_args();print(json.dumps(validate(a.paths,a.regions_only),indent=2))
