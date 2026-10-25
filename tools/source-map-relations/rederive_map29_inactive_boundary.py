#!/usr/bin/env python3
"""Bounded exact source-data boundary rederive; no importer/runtime execution."""
from pathlib import Path
import argparse,json,re,hashlib
p=argparse.ArgumentParser(description=__doc__);p.add_argument('--unity-root',type=Path,required=True);p.add_argument('--map-payload',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
def read(path,pin):
 with path.open('rb') as stream:raw=stream.read(64*1024**2+1)
 if len(raw)>64*1024**2 or hashlib.sha256(raw).hexdigest()!=pin:raise ValueError('source byte budget/identity')
 return raw
m=json.loads(read(a.map_payload,'60df984dd80f394ec67f54d02ceb086b776b6fee608a218cd8efe79acd95fc8d'));scenePath='Assets/AssetUse/Scene/10029_yangzhou.unity';scenePin='0dd76227cabd4032cb87cda4cd501d823eb9e3e806bb358250117c513d40028a';raw=read(a.unity_root/scenePath,scenePin)
blocks={int(z[2]):(int(z[1]),z[3]) for z in re.finditer(r'^--- !u!(\d+) &(-?\d+)(?: stripped)?\r?\n(.*?)(?=^--- !u!|\Z)',raw.decode(),re.M|re.S)}
targets=set('697403fb0cb50d94e99a4b5cd99ade79 7af88c2b712ba1f489ed98b5f4185348 7c62533031600554f8147b7a7c688972 9c20d34f43572f1498c384005453b485 9eb297fda0d070e43a0adb162340f556 b037cc64d9d6ce24e8ce19953dbfe1df b0af4f28c1668224aaebbc3c60a9d7ca b1027d3e9dbd5c54e85c1b6cef35758e c2ff492ecd89c804aa6ca7be72eee80f ca074604a5373de4eb70725f96c521be'.split())
typ,body=blocks[7755];gt,go=blocks[54];assert typ==1839735485 and gt==1
assert re.search(r'^  m_GameObject: \{fileID: 54\}$',body,re.M) and re.search(r'^  m_IsActive: 0$',go,re.M)
assert targets<=set(re.findall(r'guid: ([a-f0-9]{32})',body));hits=[t for t in m['tilemaps'] if targets&set(t['spriteGuids'])];assert len(hits)==1 and hits[0]['id']==7755 and hits[0]['active'] is False;assert not targets&set(m['spriteFrames'])
metaGuids=set()
for path in m['sources']:
 if path.startswith('ProjectSettings/'):continue
 with (a.unity_root/(path+'.meta')).open('rb') as f:meta=f.read(1024*1024+1)
 assert len(meta)<=1024*1024
 match=re.search(rb'^guid: ([0-9a-f]{32})\r?$',meta,re.M);assert match;metaGuids.add(match.group(1).decode())
assert not targets&metaGuids
out={'schema':'map29-undeclared-inactive-tile-sprite-boundary-v1','sourceScenePath':scenePath,'sourceSceneSha256':scenePin,'tilemapFileId':7755,'gameObjectFileId':54,'gameObjectLocallyActive':False,'exportedTilemapActive':False,'sourceCellCount':hits[0]['sourceCellCount'],'renderedCellCount':hits[0]['renderedCellCount'],'unknownSpriteGuids':sorted(targets),'allGuidsPresentInActualSourceTilemap':True,'allAbsentFromDeclaredSourceMetaIndex':True,'allAbsentFromExportedSpriteFrames':True,'cachedExactGuidPathsFound':0,'guidPathIdentityInferred':False,'sourceAbsenceClaimed':False,'declaredSourceIndexMutated':False,'closureGateRelaxed':False,'renderReady':False,'runtimeActivation':False}
# cachedExactGuidPathsFound is the separately documented frozen cache lookup result,
# not a claim of source-wide absence. All other identity/activity assertions derive above.
out.update(edgeClassification='AuthoredInactiveTilemapDependencies',activityEvidenceScope='SerializedInitialStateOnly',missingCurrentActiveRenderBytesClaimed=False,runtimeCannotActivateLayerClaimed=False)
a.output.write_text(json.dumps(out,indent=2)+'\n');print(json.dumps({'status':'PASS','unknownGuidCount':len(targets),'locallyInactive':True,'sourceAbsenceClaimed':False}))
