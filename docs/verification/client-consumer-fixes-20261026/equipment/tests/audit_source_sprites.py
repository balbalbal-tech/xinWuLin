#!/usr/bin/env python3
"""Read-only source/asset audit; no engine, network, saves or extracted assets."""
import gzip, hashlib, json, pathlib, re, struct, sys
root=pathlib.Path(sys.argv[1]).resolve() if len(sys.argv)>1 else pathlib.Path(__file__).resolve().parents[2]
out=pathlib.Path(__file__).resolve().parents[1]/'evidence/source-sprite-audit.json'
def sha(b):return hashlib.sha256(b).hexdigest()
def load(p):return json.loads(p.read_bytes())
server=root/'semantic-integration-20261025/src'
client=root/'map-carrier-consumption-20261025/project-evaluation/client'
inputs=load(root/'npc-configured-click-reach-20261026/final-combination/client-source-inputs.json')
row=next(x for x in inputs if x['link']=='Business/CombatTestItemIconCatalog.cs')
assert pathlib.Path(row['path'])==client/row['link']
original=(client/row['link']).read_bytes();assert sha(original)==row['sha256']
pattern=r'new\((0),(\d+),(\d+),"([^"]+)",(\d+),"([a-f0-9]+)",(\d+),"([^"]+)","([^"]+)",(\d+),(\d+),(\d+),(\d+),(\d+),(\d+),(\d+),(\d+)\)'
icons=[]
for m in re.finditer(pattern,original.decode()):
 g,d,p,name,slot,h,i,key,texture,*rect=m.groups()
 icons.append(dict(genre=int(g),detail=int(d),particular=int(p),name=name,slot=int(slot),sourceSha256=h,iconId=int(i),iconKey=key,texturePath=texture,region=list(map(int,rect[:4])),padding=list(map(int,rect[4:]))))
assert len(icons)==29
parts=server/'config/item-configuration';manifest=load(parts/'all-source-items.v1.parts.json');compressed=[]
for part in manifest['parts']:
 b=(parts/'chunks'/(part['name']+'.bin')).read_bytes();assert len(b)==part['bytes'] and sha(b)==part['sha256'];compressed.append(b)
b=b''.join(compressed);assert len(b)==manifest['compressedBytes'] and sha(b)==manifest['compressedSha256']
raw=gzip.decompress(b);assert len(raw)==manifest['expandedBytes'] and sha(raw)==manifest['expandedSha256'];canonical=json.loads(raw)
weapon=next(t for t in canonical['tables'] if t['sourcePath']=='settings/item/weapon.txt')
assert weapon['sha256']=='6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e'
rows={tuple(map(int,r['cells'][1:4])):r for r in weapon['rows'] if len(r['cells'])==30 and all(c.isdigit() for c in r['cells'][1:4])}
plan_path=server/'server-business/Online/CombatTestItems/Resources/configured-equipment.v1.json'
plan=load(plan_path);assert len(plan['entries'])==28
asset_root=root/'endurance-camp-expanded-host/checkout/client'
def item_key(x):return (x['genre'],x['detail'],x['particular'])
def canonical_icon(x):
 r=rows[item_key(x)];assert r['cells'][0].strip()==x['name'],(item_key(x),r['cells'][0],x['name']);assert r['cells'][19]=='\\image\\item\\weapon\\'+x['iconKey'].split(':')[1]+'.spr';return r
by_sprite={canonical_icon(x)['cells'][19]:x for x in icons if x['detail']<=14}
result=[]
for e in plan['entries']:
 r=rows[item_key(e)];assert r['physicalLine']==e['physicalLine'] and r['rawRowSha256']==e['rawRowSha256'] and r['cells']==e['sourceCells']
 sprite=r['cells'][19];existing=next((x for x in icons if item_key(x)==item_key(e)),None);donor=by_sprite.get(sprite)
 v=dict(tuple=list(item_key(e)),name=r['cells'][0],sourcePath=weapon['sourcePath'],sourceSha256=weapon['sha256'],physicalLine=r['physicalLine'],rawRowSha256=r['rawRowSha256'],sourceSprite=sprite,status='already-registered' if existing else 'no-registered-sprite')
 if donor:
  dr=canonical_icon(donor);path=asset_root/donor['texturePath'][6:];exists=path.is_file()
  v['donor']=dict(tuple=list(item_key(donor)),name=donor['name'],physicalLine=dr['physicalLine'],rawRowSha256=dr['rawRowSha256'],sourceSprite=dr['cells'][19],**{k:donor[k] for k in ['iconId','iconKey','texturePath','region','padding']})
  v['asset']=dict(localPath=str(path),exists=exists)
  if exists:
   b=path.read_bytes();assert b[:8]==b'\x89PNG\r\n\x1a\n';w,h=struct.unpack('>II',b[16:24]);x,y,rw,rh=donor['region'];assert x+rw<=w and y+rh<=h
   v['asset'].update(bytes=len(b),sha256=sha(b),width=w,height=h,checked='PNG header and crop bounds, not Godot render')
  if not existing:v['status']='actionable-exact-source-sprite' if exists else 'metadata-only-exact-source-sprite'
 result.append(v)
# Also exhaust the two established grant actions; these add 21 equipment tuples.
other=[]
for filename,action in [('catalog.json','grant-equipment'),('appearance-weapons.catalog.json','grant-appearance-weapons')]:
 for e in load(plan_path.parent/filename)['items']:
  if e['genre']!=0:continue
  table=next(t for t in canonical['tables'] if t['sourcePath']=='settings/item/'+e['file'])
  r=next(r for r in table['rows'] if r['physicalLine']==e['line'])
  assert table['sha256']==e['sourceSha256'] and r['cells']==e['sourceCells']
  registered=next((x for x in icons if item_key(x)==item_key(e)),None)
  sprite=r['cells'][19]
  candidate=next((x for x in icons if x['iconKey'].split(':')[1]+'.spr'==sprite.split('\\')[-1]),None)
  assert registered is not None or candidate is None # no silently omitted same-sprite candidates
  other.append(dict(action=action,tuple=list(item_key(e)),name=e['name'],sourcePath=table['sourcePath'],sourceSha256=table['sha256'],physicalLine=r['physicalLine'],rawRowSha256=r['rawRowSha256'],sourceSprite=sprite,status='already-registered' if registered else 'no-registered-sprite'))
assert len(other)==21 and sum(r['status']=='already-registered' for r in other)==17
# Verify current published descriptors agree with existing cropped texture bytes.
contract_path=out.parent/'remote-equipment-source-contract.json';contract=load(contract_path)
item_descriptor_path=root/'skill-icon-binding-audit-20261026/evidence/remote-item-icons.json';item_descriptor=load(item_descriptor_path)
for v in result:
 if v['status'] not in ['actionable-exact-source-sprite','metadata-only-exact-source-sprite']:continue
 d=v['donor'];match=next((r for r in contract['records'] if r.get('atlas','')+':'+r.get('sprite','')==d['iconKey']),None)
 if match:
  assert match['rect']==d['region'] and match['padding']==d['padding'] and match['texture']==d['texturePath'] and match['textureSha256']==v['asset']['sha256']
  v['descriptorEvidence']=dict(path='docs/EquipmentItemIcons/source-contract.json',localPath=str(contract_path),sha256=sha(contract_path.read_bytes()))
 else:
  match=item_descriptor['icons'][d['iconKey']]
  assert match['rect']==d['region'] and match['padding']==d['padding'] and match['texture']==d['texturePath']
  if v['asset']['exists']:assert match['sourceTextureSha256']==v['asset']['sha256']
  else:
   remote=load(out.parent/'remote-missing-texture-metadata.json')
   assert remote['path']=='client/'+d['texturePath'][6:] and remote['size']==5747703 and remote['gitBlob']=='827db3e893cc4a6b2df9e5ea69e7b5b98d20dc18' and remote['binaryFetched']==False
   v['publishedAssetMetadata']=remote
   v['publishedAssetMetadata'].update(declaredSha256=match['sourceTextureSha256'],declaredDimensions=[2048,2048],localBytesSha256Measured=False,renderVerified=False)
  v['descriptorEvidence']=dict(path='client/assets/ui/source/runtime-item-icons.json',localPath=str(item_descriptor_path),sha256=sha(item_descriptor_path.read_bytes()))
report=dict(scope='28-entry current configured grant plan; presentation only',canonicalExpandedSha256=manifest['expandedSha256'],originalClientSource=row,planPath=str(plan_path),planSha256=sha(plan_path.read_bytes()),counts={s:sum(x['status']==s for x in result) for s in sorted(set(x['status'] for x in result))},entries=result,otherGrantEquipment=other,allGrantEquipmentTuples=len(result)+len(other),allGrantBoundIconsBefore=19,allGrantBoundIconsAfter=22)
assert report['counts']=={'actionable-exact-source-sprite':2,'already-registered':2,'metadata-only-exact-source-sprite':1,'no-registered-sprite':23}
out.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n');print(json.dumps(report['counts'],ensure_ascii=False));print(out)
