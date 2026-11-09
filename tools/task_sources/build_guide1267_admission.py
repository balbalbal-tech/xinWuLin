#!/usr/bin/env python3
"""Build the isolated Core admission candidate, never a live Host configuration."""
import hashlib, json, sys
from pathlib import Path
root=Path(__file__).resolve().parents[2]
raw=(root/'docs/qa/task-guide1267-source-review/source-review.json').read_bytes()
if hashlib.sha256(raw).hexdigest()!='e94d654dd0e9ead3310bea870c147f6444ba125e60a210f44bfb61d937997829':
    raise ValueError('review packet changed; a new review is required')
review=json.loads(raw)
version='NEW-guide1267-1269-admission-only-v1-20261108'
registry='d226981f9b5a5912cae6f5bb69bec307efd666b0c6dd5b8fa23ab0c89fec2eb0'
def npc(n):
    return dict(EntityId=n['entityId'],SpawnId=n['spawnId'],PrototypeId=n['prototypeId'],MapId=n['mapId'],SourceSha256=n['sourceRecordSha256'])
quests=[]
for t in review['tasks']:
    source=json.dumps(t['sourceFields'],ensure_ascii=False,sort_keys=True,separators=(',',':'))
    if hashlib.sha256(source.encode()).hexdigest()!=t['sourceFieldsCanonicalSha256']:
        raise ValueError('original source mismatch')
    row=t['landmarkSource']['row']
    target=dict(LandmarkId=row['Id'],MapId=row['map_id'],MapType=row['map_type'],SourceIdentity=t['landmarkSource']['canonicalDecodedRowSha256'],X=row['x'],Y=row['y'],Z=row['z'])
    quests.append(dict(sourceJson=source,sourceSha256=t['sourceFieldsCanonicalSha256'],reviewPolicyVersion=version,reviewRegistrySha256=registry,publishers=[npc(t['publisher'])],verifiers=[npc(t['verifier'])],talkTargets=[],killTargets=[],guideTarget=target))
data=(json.dumps(dict(policyVersion=version,registrySha256=registry,quests=quests),ensure_ascii=False,indent=2)+'\n').encode()
output=root/'config/reviewed-task-candidates/guide1267-1269-admission.v1.json'
if sys.argv[1:]==['--check']:
    if output.read_bytes()!=data:raise ValueError('candidate differs from reviewed source')
    print('PASS exact candidate reproducible from pinned original source review')
else:
    output.parent.mkdir(parents=True,exist_ok=True); output.write_bytes(data)
