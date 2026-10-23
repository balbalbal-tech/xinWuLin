"""Static explicit NEW affine experiment. Does not activate maps or run native code."""
import json,gzip,hashlib,struct,math
from pathlib import Path
ROOT=Path(__file__).resolve().parent.parent
base=ROOT/'endurance-camp-host/checkout/client/assets/maps/10025_quanzhou'
nav=json.loads(gzip.decompress((base/'navigation.json.gz').read_bytes()))['navigation']
ground=json.loads(gzip.decompress((base/'ground.json.gz').read_bytes()))
regions=json.loads((ROOT/'map-population-config-20261023/inputs/priority-fixed-npcs.json').read_bytes())['100']
def f32(x):return struct.unpack('<f',struct.pack('<f',x))[0]
def bary(x,z,a,b,c):
 d=(b[1]-c[1])*(a[0]-c[0])+(c[0]-b[0])*(a[1]-c[1])
 if abs(d)<1e-12:return None
 u=((b[1]-c[1])*(x-c[0])+(c[0]-b[0])*(z-c[1]))/d
 v=((c[1]-a[1])*(x-c[0])+(a[0]-c[0])*(z-c[1]))/d
 return (u,v) if u>=-1e-7 and v>=-1e-7 and u+v<=1+1e-7 else None
verts=list(zip(map(f32,nav['vertices'][::2]),map(f32,nav['vertices'][1::2])))
def polygons(x,z):
 out=[]
 qx=(math.floor(f32(x-f32(.0001))/8),math.floor(f32(x+f32(.0001))/8))
 qz=(math.floor(f32(z-f32(.0001))/8),math.floor(f32(z+f32(.0001))/8))
 for i,p in enumerate(nav['polygons']):
  ids=p['vertices'];xs=[verts[j][0] for j in ids];zs=[verts[j][1] for j in ids]
  if math.floor(min(xs)/8)>qx[1] or math.floor(max(xs)/8)<qx[0] or math.floor(min(zs)/8)>qz[1] or math.floor(max(zs)/8)<qz[0]:continue
  pos=neg=False
  for j,k in enumerate(ids):
   a,b=verts[k],verts[ids[(j+1)%len(ids)]]
   cross=(b[0]-a[0])*(z-a[1])-(b[1]-a[1])*(x-a[0]);eps=.0001*math.hypot(a[0]-b[0],a[1]-b[1])
   pos|=cross>eps;neg|=cross< -eps
   if pos and neg:break
  if not(pos and neg):out.append(i)
 return out
def ray(x,z,origin=1,length=10):
 hits=[]
 for s in ground['shapes']:
  if s['kind']=='mesh':
   vs=list(zip(s['vertices'][::3],s['vertices'][1::3],s['vertices'][2::3]));idx=s['indices']
   for i in range(0,len(idx),3):
    a,b,c=(vs[k] for k in idx[i:i+3])
    if x<min(a[0],b[0],c[0])-1e-7 or x>max(a[0],b[0],c[0])+1e-7 or z<min(a[2],b[2],c[2])-1e-7 or z>max(a[2],b[2],c[2])+1e-7 or min(a[1],b[1],c[1])>origin+1e-7 or max(a[1],b[1],c[1])<origin-length-1e-7:continue
    if (b[2]-a[2])*(c[0]-a[0])-(b[0]-a[0])*(c[2]-a[2])<=1e-12:continue
    uv=bary(x,z,(a[0],a[2]),(b[0],b[2]),(c[0],c[2]))
    if uv is None:continue
    u,v=uv;t=origin-(u*a[1]+v*b[1]+(1-u-v)*c[1])
    if -1e-7<=t<=length+1e-7:hits.append((max(0,t),s['id']))
  else:
   bounds=s['bounds']
   if x<bounds[0]-1e-7 or x>bounds[3]+1e-7 or z<bounds[2]-1e-7 or z>bounds[5]+1e-7 or bounds[1]>origin+1e-7 or bounds[4]<origin-length-1e-7:continue
   enter=float('-inf');leave=float('inf');maximum=float('-inf');reject=False
   for p in s['planes']:
    distance=p[0]*x+p[1]*origin+p[2]*z+p[3];den=-p[1];maximum=max(maximum,distance)
    if abs(den)<1e-12:
     if distance>1e-7:reject=True;break
     continue
    t=-distance/den
    if den<0:enter=max(enter,t)
    else:leave=min(leave,t)
   if not reject and maximum>=-1e-7 and enter<=leave+1e-7 and -1e-7<=enter<=length+1e-7:hits.append((max(0,enter),s['id']))
 if not hits:return None
 t,i=min(hits);return dict(sourceY=f32(origin-t),shapeId=i)
rows=[]
for region in regions:
 for r in region['records']:
  # Native coordinate to script units exactly once; mirrors SourceFixedAdmission float cast.
  x=f32(125.55599975585938+(r['x']-51424)*.32/32)
  z=f32(52.40060043334961+(r['y']-95040)*-.16/32)
  ps=polygons(x,z);hit=ray(x,z);b=nav['bounds'];inside=b[0]<=x<=b[2] and b[1]<=z<=b[3]
  rows.append(dict(recordSha256=r['recordSha256'],name=r['name'],template=r['templateKey'],nativeXY=[r['x'],r['y']],metricXZ=[x,z],withinNavBounds=inside,navPolygons=ps,groundRay=hit,geometryPass=inside and bool(ps) and hit is not None))
out=dict(authority='NEW affine design, not recovered historical transform',nativeAnchor=[51424,95040],scriptAnchor=[1607,2970],nativeUnitsPerScript=32,metricAnchor=[125.55599975585938,52.40060043334961],metricPerScript=[.32,-.16],runtimeNetworkYAssumption=0,groundQuery='origin Y=networkY+1, downward10, upward mesh winding, original triggers/backfaces policy',navigationSha256=hashlib.sha256((base/'navigation.json.gz').read_bytes()).hexdigest(),groundSha256=hashlib.sha256((base/'ground.json.gz').read_bytes()).hexdigest(),records=rows,total=len(rows),geometryPassed=sum(r['geometryPass'] for r in rows),productionReadyNotComputed=True,validationScope="Only these38 points: no full production loader/schema/shape/layer/spatial-budget validation or Csharp execution",correctedNavRules="GetSingle vertices; convex halfplanes; physical epsilon0.0001; query grid",correctedGroundRules="production AABB screening plus original ray rules")
(Path(__file__).resolve().parent/'geometry-report.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n')
print('total',len(rows),'geometryPassed',out['geometryPassed']);print([r for r in rows if r['name']=='药店老板'])
