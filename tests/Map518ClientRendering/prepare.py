"""Existing MapLoader static subset; does not activate a configured map."""
import base64,gzip,hashlib,json,pathlib,re,struct,sys
ROOT=pathlib.Path(__file__).resolve().parents[2];HERE=pathlib.Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT/'tools/map518-source-recovery'))
import recover,export_render,UnityPy
R=recover.require
src=json.loads((ROOT/'docs/map518-render-components-20261108/render.source.json').read_text());receipts=json.loads((ROOT/'tests/Map518EngineResources/resources/manifest.json').read_text())
R(src['source']['revision']==recover.REVISION==receipts['sourceCommit'],'source_identity')
tag=(HERE/'source/TagManager.asset').read_bytes();R(hashlib.sha256(tag).hexdigest()=='e42a5bfc038e91da6a5e72e3b3aa2b52a4bd4dca5845d7278b9f811a27307645','sorting_settings_pin');layers={int(x):i for i,x in enumerate(re.findall(r'uniqueID: (\d+)',tag.decode().split('m_SortingLayers:',1)[1]))}
textures={}
for t in receipts['textures']:
 p=ROOT/'tests/Map518EngineResources/resources'/t['path'];R(hashlib.sha256(p.read_bytes()).hexdigest()==t['sha256'],'texture_sha')
 textures[t['source']]=dict(path='res://tests/Map518EngineResources/resources/'+t['path'],width=t['width'],height=t['height'])
def pack(values,fmt):return base64.b64encode(struct.pack('<'+fmt*len(values),*values)).decode()
meshes={k:dict(texture=s['texture'],vertices=pack(sum(s['vertices'],[]),'f'),uv=pack([x for u,v in s['uv'] for x in [u,1-v]],'f'),indices=pack(s['indices'],'i')) for k,s in src['sprites'].items()}
materials={};draws=[]
for r in src['renderers']:
 if not(r['enabled'] and r['activeInHierarchy']):continue
 R(len(r['materials'])==1,'material_count');mid=r['materials'][0];m=src['materials'][mid];R(m['shaderName']=='Sprites/Default','shader')
 colors=dict(m['savedProperties']['m_Colors']);floats=dict(m['savedProperties']['m_Floats']);R(floats['PixelSnap']==0 and floats['_EnableExternalAlpha']==0,'sprite_flags')
 c=colors['_Color'];materials[mid]=dict(shader='Sprites/Default',queue=3000 if m['renderQueue']<0 else m['renderQueue'],blend='alpha',zwrite=False,alphaCut=0,tint=[c[x] for x in 'rgba'],vertexColor=True,uvTransform=[1,1,0,0],source='Existing client built-in sprite conversion policy; source shader reference '+m['shader'])
 lid=r['sortingLayerID']&0xffffffff;R(lid in layers,'missing_sorting_layer')
 draws.append(dict(id=int(r['id'].rsplit(':',1)[1]),name=r['name'],kind='sprite',mesh=r['sprite'],material=mid,matrix=sum(r['worldMatrix'][:3],[]),flip=[int(r['flipX']),int(r['flipY'])],color=[r['color'][x] for x in 'rgba'],layer=layers[lid],sourceLayerID=lid,sourceSerializedLayer=r['sortingLayer'],order=r['sortingOrder'],sourceOrder=r['sortingOrder'],sortPoint=r['spriteSortPoint'],worldZ=r['worldMatrix'][2][3]))
env=UnityPy.load(*(recover.verify(ROOT/'tools/map518-source-recovery/input'/n,*pin) for n,pin in recover.PINS.items()))
cameras=[o for o in env.objects if o.type.name=='Camera'];R(len(cameras)==1,'camera_count');o=cameras[0];cam=o.read_typetree();go=export_render.key(o.read().m_GameObject.deref());tr=next(k for k,v in src['transforms'].items() if v['gameObject']==go)
def world(k):
 t=src['transforms'][k];return export_render.multiply(world(t['parent']),t['local']) if t['parent'] else t['local']
w=world(tr);R(cam['orthographic'] and cam['orthographic size']>0,'orthographic_camera')
camera=dict(position=[w[i][3] for i in range(3)],rotationMatrix=[w[i][j] for i in range(3) for j in range(3)],orthographic=True,size=cam['orthographic size']*2,near=cam['near clip plane'],far=cam['far clip plane'])
render=dict(schemaVersion=1,sourceCommit=recover.REVISION,meshes=meshes,materials=materials,draws=draws,animations={},status='STATIC_INITIAL_STATE_NOT_INSTALLED_NOT_OPEN',omittedActiveAnimators=55)
mp=dict(schemaVersion=1,sourceCommit=recover.REVISION,id=10518,name='10518_tianlao',displayName='天牢',camera=camera,textures=textures,statistics=dict(visibleSpriteRenderers=len(draws),sourceTileCells=0,visibleTileCells=0,sourceTilemaps=0),status=render['status'],limitations=['55 active Animator controllers are not played; serialized initial sprite states only.','Uses existing client sprite shader conversion, not original shader pixel equivalence.','Test-resource texture paths, not a production installation.'])
out=HERE/'resources';out.mkdir(exist_ok=True)
raw=(json.dumps(render,sort_keys=True,separators=(',',':'),ensure_ascii=False,allow_nan=False)+'\n').encode();(out/'rendering.json.gz').write_bytes(gzip.compress(raw,mtime=0));(out/'map.json').write_text(json.dumps(mp,indent=2,ensure_ascii=False)+'\n')
manifest=dict(status=render['status'],sourceCommit=recover.REVISION,draws=len(draws),meshes=len(meshes),textures=len(textures),uniqueTextureFiles=len({v['path'] for v in textures.values()}),sourceCameraId=o.path_id,sourceCameraRawSha256=hashlib.sha256(o.get_raw_data()).hexdigest(),sourceCamera=cam,cameraConversion='original orthographic half-height * 2, as existing convert_maps.py',sortingLayersSource=dict(repository='balbalbal-tech/jianxia2',revision='10997606fbcb870f23762487239e6a5fa9f7db72',path='ProjectSettings/TagManager.asset',sha256=hashlib.sha256(tag).hexdigest()),mapOpened=False,omittedActiveAnimators=55,files={p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in out.iterdir() if p.name!='manifest.json'})
(out/'manifest.json').write_text(json.dumps(manifest,indent=2)+'\n')
# Verbatim production identity-validation methods; ParseSidecar is deliberately
# excluded, not stubbed. This component validates already-decoded inputs.
s=(ROOT/'shared/New_MapBundleIdentityContract.cs').read_text();part=s[s.index('    public static void Validate('):]
(HERE/'Identity.source.cs').write_text('using System.Text.Json;\nnamespace Jianxia2.Shared;\npublic static class NewMapBundleIdentityContract\n{\n'+part)
print(json.dumps({k:v for k,v in manifest.items() if k not in ['sourceCamera']}))
