#!/usr/bin/env python3
"""Finite, read-only extraction of the two hash-pinned Unity scene trigger relations.
No movement overlap algorithm, physics approximation, or runtime consumer is installed.
"""
from pathlib import Path
import re,json,hashlib,gzip,bisect,collections,argparse
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('--scene-directory',type=Path,required=True,help='Directory containing the two exact original Unity scene files')
parser.add_argument('--rendering-directory',type=Path,required=True,help='Directory containing exact 8.rendering.json.gz and 25.rendering.json.gz')
parser.add_argument('--output-root',type=Path,required=True,help='Independent output root; only two trigger sidecar paths are written')
parser.add_argument('--receipt',type=Path,help='Optional independent generation receipt path')
args=parser.parse_args()
GUID='d37470363e74c7e3170f7bcb03969304'
SOURCES=[(8,'10008_quanzhoufuxi','990fc5595e747ed6aba3beb672ed564b46bd475f','9f27e55d64ad4518a02efe9c2391b46fa9d89df91c35377c407d455645f813b6','e9ad878d373f2e0e33865413d68e1e2314656742e4e0b847054ef976e747511b',735),(25,'10025_quanzhou','d1f9e012948b2d97f108d457d419d7d6bccb15ee','45f662b274c95d140e8c868e928c8b36052c751e338c14667ab126c04d8b8441','10dda4a286338955769b2ccc3d2b4c01a19d86d17b59fcee442692a9de781de5',800)]
def require(condition,message='source_trigger_identity'):
 if not condition:raise ValueError(message)
def digest(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def field(text,name):
 m=re.search(r'^  '+re.escape(name)+r': (.*)$',text,re.M)
 if not m:raise ValueError('missing '+name)
 return m.group(1)
def ref(text,name):return int(re.fullmatch(r'\{fileID: (\d+)\}',field(text,name))[1])
def vector(text,name,size):
 value=field(text,name);keys=('x','y','z','w')[:size];result=[]
 for k in keys:
  m=re.search(r'(?:\{|, )'+k+r': ([^,}]+)',value)
  if not m:raise ValueError('vector '+name)
  result.append(float(m[1]))
 return result
def boolean(text,name):
 value=field(text,name)
 if value not in ('0','1'):raise ValueError('bool '+name)
 return value=='1'
receipts=[]
for map,name,expected_blob,expected_sha,render_sha,expected_count in SOURCES:
 path=args.scene_directory/f'{name}.unity';raw=path.read_bytes();require(digest(raw)==expected_sha and blob(raw)==expected_blob,'source_scene_identity')
 text=raw.decode('utf-8');newlines=[m.start() for m in re.finditer('\n',text)]
 blocks={int(m[2]):dict(classId=int(m[1]),body=m[3],sourceLine=bisect.bisect_left(newlines,m.start())+1) for m in re.finditer(r'(?ms)^--- !u!(\d+) &(\d+)\n(.*?)(?=^--- !u!|\Z)',text)}
 gtr={ref(x['body'],'m_GameObject'):i for i,x in blocks.items() if x['classId']==4}
 def ancestors(tr):
  result=[];seen=set()
  while tr:
   require(tr not in seen,'source_transform_cycle');seen.add(tr);result.append(tr);tr=ref(blocks[tr]['body'],'m_Father')
  return result
 compressed=(args.rendering_directory/f'{map}.rendering.json.gz').read_bytes();require(digest(compressed)==render_sha,'source_rendering_identity')
 rendering=json.loads(gzip.decompress(compressed));require(rendering['sourceSceneSha256']==expected_sha,'source_rendering_scene_identity')
 draws={int(x['id']):x for x in rendering['draws']}
 descendants=collections.defaultdict(list)
 for i,x in blocks.items():
  if x['classId'] in (212,23) and i in draws:
   for tr in ancestors(gtr[ref(x['body'],'m_GameObject')]):descendants[tr].append(i)
 scripts=[];needed=set();colliders={};renderers={}
 for i,x in blocks.items():
  if x['classId']!=114 or GUID not in x['body']:continue
  s=x['body'];go=ref(s,'m_GameObject');tr=gtr[go];original_target=ref(s,'mTarget');target=original_target or tr
  components=[int(v) for v in re.findall(r'component: \{fileID: (\d+)\}',blocks[go]['body'])]
  boxes=[c for c in components if blocks[c]['classId']==65];require(len(boxes)==1,'source_trigger_box_count')
  box=boxes[0];b=blocks[box]['body'];require(boolean(b,'m_IsTrigger') and boolean(b,'m_Enabled'),'source_trigger_box_flags')
  colliders[str(box)]=dict(sourceLine=blocks[box]['sourceLine'],gameObjectId=go,transformId=tr,classId=65,isTrigger=boolean(b,'m_IsTrigger'),enabled=boolean(b,'m_Enabled'),center=vector(b,'m_Center',3),size=vector(b,'m_Size',3))
  affected=sorted(descendants[target]);needed.update(ancestors(tr));needed.update(ancestors(target))
  for rid in affected:
   rtr=gtr[ref(blocks[rid]['body'],'m_GameObject')];needed.update(ancestors(rtr));renderers[str(rid)]=dict(transformId=rtr,sourceLine=blocks[rid]['sourceLine'],kind=draws[rid]['kind'])
  scripts.append(dict(id=i,sourceLine=x['sourceLine'],gameObjectId=go,transformId=tr,enabled=boolean(s,'m_Enabled'),serializedTargetTransformId=original_target,resolvedTargetTransformId=target,colliderIds=boxes,affectedDrawIds=affected))
 require(len(scripts)==expected_count,'source_trigger_instance_count')
 transforms={};gameobjects={}
 for tr in sorted(needed):
  s=blocks[tr]['body'];go=ref(s,'m_GameObject');g=blocks[go]['body']
  transforms[str(tr)]=dict(sourceLine=blocks[tr]['sourceLine'],gameObjectId=go,parentId=ref(s,'m_Father'),localPosition=vector(s,'m_LocalPosition',3),localRotation=vector(s,'m_LocalRotation',4),localScale=vector(s,'m_LocalScale',3))
  gameobjects[str(go)]=dict(sourceLine=blocks[go]['sourceLine'],name=field(g,'m_Name'),layer=int(field(g,'m_Layer')),tag=field(g,'m_TagString'),active=boolean(g,'m_IsActive'))
 groups=collections.defaultdict(list)
 for script in scripts:groups[script['resolvedTargetTransformId']].append(script['id'])
 out=dict(schemaVersion=1,kind='source-trigger-sprite-metadata',mapId=map,coordinateSystem='Unity XYZ; local matrices retain original ancestry; Godot reflection not applied',source=dict(repository='balbalbal-tech/jianxia2',commit='10997606fbcb870f23762487239e6a5fa9f7db72',path=f'Assets/AssetUse/Scene/{name}.unity',gitBlob=expected_blob,sha256=expected_sha,bytes=len(raw),renderingCompressedSHA256=render_sha),script=dict(className='TriggerSprite',guid=GUID,originalRepository='balbalbal-tech/jian2Code',originalCommit='28a9d045635b830e32b03ef55364de13c1c4f6d8',originalGitBlob='6bc4e9c10d711acd76cc33aeadee0f5f55470d90',instanceState='one bool per script; initial false',otherFilter='none in callback body',enter='if false: target.localPosition += (0,1,0); bool=true',exit='if true: bool=false; target.localPosition += (0,-1,0)',disableHook=False,stayHook=False),scripts=sorted(scripts,key=lambda x:x['id']),transforms=transforms,gameObjects=gameobjects,colliders=colliders,renderers=renderers,sharedTargets=[dict(targetTransformId=k,scriptIds=sorted(v)) for k,v in sorted(groups.items()) if len(v)>1],runtimeEnabled=False)
 data=(json.dumps(out,ensure_ascii=False,sort_keys=True,separators=(',',':'))+'\n').encode();gz=gzip.compress(data,compresslevel=9,mtime=0)
 relative=Path('client/assets/maps')/name/'trigger-sprites.json.gz'
 outpath=args.output_root/relative;outpath.parent.mkdir(parents=True,exist_ok=True);outpath.write_bytes(gz)
 require(json.loads(gzip.decompress(outpath.read_bytes()))==out,'source_trigger_roundtrip')
 receipts.append(dict(path=str(relative),bytes=len(gz),sha256=digest(gz),decodedBytes=len(data),decodedSHA256=digest(data),scripts=len(scripts),transforms=len(transforms),colliders=len(colliders),renderers=len(renderers),sharedTargets=len(out['sharedTargets']),zeroAffectedDrawScripts=sum(not x['affectedDrawIds'] for x in scripts)))
 print(json.dumps(receipts[-1]))
if args.receipt:
 args.receipt.parent.mkdir(parents=True,exist_ok=True)
 args.receipt.write_text(json.dumps(dict(generatorSHA256=digest(Path(__file__).read_bytes()),files=receipts,checks='fixed source hashes; exact instance counts; referenced transform closure; collider identity; existing draw identity; deterministic gzip decode equality',runtimeConsumer=False),indent=2)+'\n')
