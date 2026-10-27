#!/usr/bin/env python3
"""Explicit source re-extraction, not needed by offline verify. Inputs are supplied local files."""
import argparse,base64,gzip,hashlib,json,pathlib
ap=argparse.ArgumentParser();ap.add_argument('--source-facts',required=True,type=pathlib.Path);ap.add_argument('--packed-population',required=True,type=pathlib.Path);ap.add_argument('--output',required=True,type=pathlib.Path);a=ap.parse_args()
f=json.loads(a.source_facts.read_text());p=json.loads(a.packed_population.read_text());b=gzip.decompress(base64.b64decode(p['data']));assert hashlib.sha256(b).hexdigest()==p['decodedSha256']=='0cc8f13dd07f5bd1923fb9e1c5cc66f4f0c826708b14b8110aab26b4933f9816'
w=json.loads(b);raw={x['sourceFields']['spawnId']:x for x in f['creatureSpawns1087']};rows=[]
for x in w['entities']:
 if x['role']=='Monster' and x['prototypeId']==1087 and x['clientMapId']==1:
  v=raw[x['sourceId']];s=v['sourceFields'];assert x['sourceTable']=='creature_spawn' and s['x']==x['x'] and s['z']==x['z']
  rows.append(dict(entityId=x['entityId'],spawnId=x['sourceId'],mapId=1,prototypeId=1087,role='Monster',sourceTable=x['sourceTable'],binarySpawnRowSha256=x['sourceRecordSha256'],canonicalDecodedSpawnSha256=v['rawSourceRowSha256'],x=x['x'],y=x['y'],z=x['z'],respawn=x['respawn']))
assert len(rows)==len(raw)==210
out=dict(version=1,policyId='NEW-world-map1-monster1087-fixed-combat-v1',worlddbSha256=f['worlddbSha256'],schemaRevision=f['schemaRevision'],populationDecodedSha256=p['decodedSha256'],hashDomains={'binarySpawnRowSha256':'SHA256 original binary serialized creature_spawn row slice','canonicalDecodedSpawnSha256':'SHA256 canonical decoded sourceFields JSON; not runtime identity'},monsters=sorted(rows,key=lambda x:x['entityId']))
b=(json.dumps(out,ensure_ascii=False,indent=2)+'\n').encode();assert hashlib.sha256(b).hexdigest()=='9cce02369e903265a499a791a8ca6454b3f4058590aa92fea0a758788c1c8073'
with a.output.open('xb') as stream:stream.write(b)
print(json.dumps({'sha256':hashlib.sha256(b).hexdigest(),'bytes':len(b),'monsters':210}))
