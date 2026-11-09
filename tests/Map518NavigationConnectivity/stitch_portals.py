"""Split source polygon edges at explicit native portals; never widen navigation."""
import collections,hashlib,json,math,pathlib,struct
ROOT=pathlib.Path(__file__).resolve().parents[2]
EPS=1e-5

def export(out):
 source=json.loads((ROOT/'tests/Map518NavigationResource/resources/navigation.manifest.json').read_text())
 vertices=source['vertices'];targets=collections.defaultdict(list);canonical=[]
 def point(x,z):
  p=[x,vertices[0][1],-z]
  for i,q in enumerate(canonical):
   if math.dist(p,q)<=EPS:return i
  canonical.append(p);return len(canonical)-1
 links=set()
 for a,b,x,z,u,w in source['sourcePortals']:
  ids=[point(x,z),point(u,w)];targets[a]+=ids;targets[b]+=ids;links.add(tuple(sorted((a,b))))
 result_vertices=list(canonical);result_polys=[];changes=[];other_ids={}
 def intern(p):
  for i,q in enumerate(canonical):
   if math.dist(p,q)<=EPS:return i
  key=tuple(p)
  if key not in other_ids:other_ids[key]=len(result_vertices);result_vertices.append(p)
  return other_ids[key]
 for pi,ids in enumerate(source['polygons']):
  polygon=[]
  for ai,bi in zip(ids,ids[1:]+ids[:1]):
   a,b=vertices[ai],vertices[bi];dx,dz=b[0]-a[0],b[2]-a[2];length2=dx*dx+dz*dz
   points=[(0.,intern(a))]
   for index in sorted(set(targets[pi])):
    p=canonical[index];t=((p[0]-a[0])*dx+(p[2]-a[2])*dz)/length2
    projected=[a[0]+t*dx,a[1],a[2]+t*dz]
    if -EPS<=t<=1+EPS and math.dist(p,projected)<=EPS:
     if t<1-EPS:points.append((max(0.,t),index))
   for _,index in sorted(points):
    if not polygon or polygon[-1]!=index:polygon.append(index)
  if polygon[0]==polygon[-1]:polygon.pop()
  assert len(set(polygon))==len(polygon),('duplicate',pi)
  result_polys.append(polygon)
  for a in ids:
   p=vertices[a];new=result_vertices[intern(p)];delta=math.dist(p,new)
   if delta:changes.append(dict(polygon=pi,before=p,after=new,distance=delta))
 edges=collections.defaultdict(set)
 for pi,p in enumerate(result_polys):
  for a,b in zip(p,p[1:]+p[:1]):edges[tuple(sorted((a,b)))].add(pi)
 actual=set()
 for owners in edges.values():
  assert len(owners)<=2,('nonmanifold',owners)
  if len(owners)==2:actual.add(tuple(sorted(owners)))
 assert actual==links,('source graph mismatch',sorted(links-actual),sorted(actual-links))
 # Verify each source polygon's signed area is preserved within float seam error.
 def area(v,p):return .5*sum(v[a][0]*v[b][2]-v[b][0]*v[a][2] for a,b in zip(p,p[1:]+p[:1]))
 max_area=max(abs(area(vertices,p)-area(result_vertices,q)) for p,q in zip(source['polygons'],result_polys))
 assert max_area<0.0001,max_area
 # Godot fans polygons from vertex0 during closest-point selection. Split
 # boundary chains would yield degenerate Face3 triangles in that algorithm.
 # Use an interior-center fan so every engine polygon has nonzero area.
 engine_polys=[];owners=[]
 for pi,p in enumerate(result_polys):
  center=[struct.unpack('<f',struct.pack('<f',sum(result_vertices[i][axis] for i in p)/len(p)))[0] for axis in range(3)]
  ci=len(result_vertices);result_vertices.append(center)
  for a,b in zip(p,p[1:]+p[:1]):
   tri=[ci,a,b]
   assert area(result_vertices,tri)<-1e-10,('degenerate or flipped triangle',pi,tri)
   engine_polys.append(tri);owners.append(pi)
 tri_edges=collections.defaultdict(list)
 for ti,t in enumerate(engine_polys):
  for a,b in zip(t,t[1:]+t[:1]):tri_edges[tuple(sorted((a,b)))].append(ti)
 contracted=set()
 for ts in tri_edges.values():
  assert len(ts)<=2,('nonmanifold triangle edge',ts)
  if len(ts)==2 and owners[ts[0]]!=owners[ts[1]]:contracted.add(tuple(sorted((owners[ts[0]],owners[ts[1]]))))
 assert contracted==links,'triangular portal graph mismatch'
 for pi,p in enumerate(result_polys):
  assert abs(sum(area(result_vertices,t) for t,owner in zip(engine_polys,owners) if owner==pi)-area(result_vertices,p))<1e-9,'fan area mismatch'
 template=(ROOT/'tests/Map518NavigationResource/resources/tianlao518.navigation.tres').read_text()
 lines=template.splitlines();lines=[('vertices = PackedVector3Array('+', '.join(repr(x) for v in result_vertices for x in v)+')') if l.startswith('vertices =') else ('polygons = Array[PackedInt32Array](['+', '.join('PackedInt32Array('+', '.join(map(str,p))+')' for p in engine_polys)+'])') if l.startswith('polygons =') else l for l in lines]
 text='\n'.join(lines)+'\n';out.mkdir(parents=True,exist_ok=True);(out/'tianlao518.navigation.tres').write_text(text)
 report=dict(status='PORTAL_SPLIT_SOURCE_GRAPH_EQUAL_NOT_OPEN',source=source['source'],sourceResourceSha256=source['resourceSha256'],resourceSha256=hashlib.sha256(text.encode()).hexdigest(),polygonCount=len(result_polys),engineTriangles=len(engine_polys),triangleOwners=owners,pairedEdges=len(actual),vertices=len(result_vertices),maxPolygonAreaDelta=max_area,endpointTolerance=EPS,endpointChanges=changes,mapOpened=False,entryPoint=None)
 (out/'stitch-report.json').write_text(json.dumps(report,indent=2)+'\n');return report
if __name__=='__main__':
 import argparse
 p=argparse.ArgumentParser();p.add_argument('--out',type=pathlib.Path,required=True);a=p.parse_args();r=export(a.out);print(json.dumps({k:v for k,v in r.items() if k not in ['source','endpointChanges']}))
