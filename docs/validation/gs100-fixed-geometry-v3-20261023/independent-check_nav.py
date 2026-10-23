"""Static translation of current NavigationMesh point rules, not C# execution."""
import json, gzip, hashlib, struct, math
from pathlib import Path
ROOT=Path(__file__).resolve().parent.parent
p=ROOT/'endurance-camp-host/checkout/client/assets/maps/10025_quanzhou'
r=json.loads((ROOT/'gs100-fixed-evidence-20261023/geometry-report.json').read_text())
f=lambda x:struct.unpack('<f',struct.pack('<f',x))[0]
for n in ['navigation','ground']:
    assert hashlib.sha256((p/(n+'.json.gz')).read_bytes()).hexdigest()==r[n+'Sha256']
n=json.loads(gzip.decompress((p/'navigation.json.gz').read_bytes()))['navigation']
v=list(zip(map(f,n['vertices'][::2]),map(f,n['vertices'][1::2])))
def cross(a,b,c):return (b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0])
def inside(pt,ids):
    pos=neg=False
    for j,i in enumerate(ids):
        a,b=v[i],v[ids[(j+1)%len(ids)]]
        c=cross(a,b,pt);eps=.0001*math.sqrt((a[0]-b[0])**2+(a[1]-b[1])**2)
        pos|=c>eps;neg|=c< -eps
        if pos and neg:return False
    return True
out=[]
for row in r['records']:
    pt=tuple(row['metricXZ']);actual=[]
    for i,poly in enumerate(n['polygons']):
        ids=poly['vertices'];xs=[v[j][0] for j in ids];zs=[v[j][1] for j in ids]
        qx=(math.floor(f(pt[0]-f(.0001))/8),math.floor(f(pt[0]+f(.0001))/8))
        qz=(math.floor(f(pt[1]-f(.0001))/8),math.floor(f(pt[1]+f(.0001))/8))
        if math.floor(min(xs)/8)>qx[1] or math.floor(max(xs)/8)<qx[0] or math.floor(min(zs)/8)>qz[1] or math.floor(max(zs)/8)<qz[0]:continue
        if inside(pt,ids):actual.append(i)
    out.append({'name':row['name'],'productionRulePolygons':actual,'originalPythonPolygons':row['navPolygons']})
print(json.dumps({'hashesMatch':True,'total':len(out),'productionNavRulePass':sum(bool(x['productionRulePolygons']) for x in out),'polygonListDifferences':[x for x in out if x['productionRulePolygons']!=x['originalPythonPolygons']]},ensure_ascii=False))
