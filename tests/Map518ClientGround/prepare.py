"""Export the pinned bundle's eligible source ground, never navigation geometry."""
import gzip,hashlib,json,pathlib,struct,sys,math
ROOT=pathlib.Path(__file__).resolve().parents[2];HERE=pathlib.Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT/'tools/map518-source-recovery'))
import recover,export_render as render,UnityPy
require=recover.require
source=json.loads((ROOT/'docs/map518-render-components-20261108/render.source.json').read_text())
settings=(HERE/'source/DynamicsManager.asset').read_bytes()
require(hashlib.sha256(settings).hexdigest()=='63d4baef3e25a3dc11bd1b5aac6278eaa714bcef13b1e73197c078f2c6acee73','settings_pin')
require(b'm_QueriesHitTriggers: 1\n' in settings and b'm_QueriesHitBackfaces: 0\n' in settings,'query_policy')
env=UnityPy.load(*(recover.verify(ROOT/'tools/map518-source-recovery/input'/n,*pin) for n,pin in recover.PINS.items()))
transforms=source['transforms'];go_tr={v['gameObject']:k for k,v in transforms.items()};gos={render.key(o):o.read_typetree() for o in env.objects if o.type.name=='GameObject'}
def active(k):
 t=transforms[k];return bool(gos[t['gameObject']]['m_IsActive']) and (active(t['parent']) if t['parent'] else True)
def world(k):
 t=transforms[k];return render.multiply(world(t['parent']),t['local']) if t['parent'] else t['local']
shapes=[];inventory=[]
for o in env.objects:
 if not o.type.name.endswith('Collider'):continue
 p=o.read();t=o.read_typetree();g=render.key(p.m_GameObject.deref());tr=go_tr[g];go=gos[g];layer=go['m_Layer']
 eligible=active(tr) and bool(t['m_Enabled']) and bool(((1<<0)|(1<<21)|(1<<28))&(1<<layer))
 inventory.append(dict(id=render.key(o),kind=o.type.name,name=go['m_Name'],layer=layer,activeInHierarchy=active(tr),enabled=bool(t['m_Enabled']),eligible=eligible,rawObjectSha256=hashlib.sha256(o.get_raw_data()).hexdigest()))
 if not eligible:continue
 require(o.type.name=='MeshCollider' and not t['m_Convex'] and t['m_CookingOptions']==30,'unsupported_eligible_collider')
 mesh=p.m_Mesh.deref();m=mesh.read_typetree();require(m['m_IndexFormat']==0,'index_format');v=render.channel(m['m_VertexData'],0);raw=bytes(m['m_IndexBuffer']);require(len(raw)%6==0,'triangles')
 ix=list(struct.unpack('<'+'H'*(len(raw)//2),raw));require(all(i<len(v) for i in ix),'index_bounds')
 require(len(m['m_SubMeshes'])==1 and m['m_SubMeshes'][0]['topology']==0 and m['m_SubMeshes'][0]['firstByte']==0 and m['m_SubMeshes'][0]['indexCount']==len(ix),'submeshes')
 wm=world(tr);vertices=[[sum(wm[i][j]*q[j] for j in range(3))+wm[i][3] for i in range(3)] for q in v]
 require(all(math.isfinite(x) for q in vertices for x in q),'finite')
 shapes.append(dict(id=o.path_id,name=go['m_Name'],kind='mesh',layer=layer,trigger=bool(t['m_IsTrigger']),matrix=sum(wm[:3],[]),sourceMesh=render.key(mesh),sourceMeshSha256=hashlib.sha256(mesh.get_raw_data()).hexdigest(),vertices=sum(vertices,[]),indices=ix,bounds=[min(q[i] for q in vertices) for i in range(3)]+[max(q[i] for q in vertices) for i in range(3)]))
require(len(inventory)==2 and len(shapes)==1,'expected_source_inventory')
data=dict(schemaVersion=1,sourceCommit=recover.REVISION,sourceSceneSha256=recover.PINS[recover.SCENE][1],coordinateSystem='source Unity XYZ',mask=(1<<0)|(1<<21)|(1<<28),queriesHitTriggers=True,queriesHitBackfaces=False,shapes=shapes)
raw=(json.dumps(data,sort_keys=True,separators=(',',':'),allow_nan=False)+'\n').encode();out=HERE/'resources';out.mkdir(exist_ok=True);packed=gzip.compress(raw,mtime=0);(out/'ground.json.gz').write_bytes(packed)
manifest=dict(status='SOURCE_GROUND_SIDECAR_NOT_INSTALLED_NOT_OPEN',sourceCommit=recover.REVISION,sourceSceneSha256=data['sourceSceneSha256'],settingsRepository='balbalbal-tech/jianxia2',settingsRevision='10997606fbcb870f23762487239e6a5fa9f7db72',settingsPath='ProjectSettings/DynamicsManager.asset',settingsSha256=hashlib.sha256(settings).hexdigest(),queryPolicyLimitation='Policy is witnessed in the separately pinned Unity source project, not extracted from the Android scene bundle.',colliders=inventory,vertices=len(shapes[0]['vertices'])//3,triangles=len(shapes[0]['indices'])//3,bounds=shapes[0]['bounds'],compressedSha256=hashlib.sha256(packed).hexdigest(),decodedSha256=hashlib.sha256(raw).hexdigest(),samplerSourceSha256=hashlib.sha256((ROOT/'client/World/SourceGroundSampler.cs').read_bytes()).hexdigest(),mapOpened=False)
(out/'manifest.json').write_text(json.dumps(manifest,indent=2)+'\n');print(json.dumps(manifest))
