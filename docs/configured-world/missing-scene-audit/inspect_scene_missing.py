"""Read-only attribution of logged missing GUIDs to exact Unity YAML records.

This does not rewrite a scene, suppress a dependency, convert geometry, or admit
a map. It accepts a pinned scene payload only after exact Git-blob verification.
"""
import argparse, collections, hashlib, json, re
from pathlib import Path

DOC=re.compile(r'^--- !u!(\d+) &(-?\d+)(?: stripped)?\r?\n',re.M)
GUID=re.compile(r'guid: ([0-9a-f]{32})')
CLASS={1:'GameObject',4:'Transform',20:'Camera',23:'MeshRenderer',33:'MeshFilter',64:'MeshCollider',65:'BoxCollider',95:'Animator',104:'RenderSettings',114:'MonoBehaviour',157:'LightmapSettings',196:'NavMeshSettings',212:'SpriteRenderer',483693784:'TilemapRenderer',1839735485:'Tilemap'}

def gitblob(raw):return hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()
def inspect(raw, expected_blob, missing):
    if gitblob(raw)!=expected_blob:raise ValueError('source Git blob mismatch')
    text=raw.decode('utf-8');matches=list(DOC.finditer(text));records={};occurrences=[];nav=[]
    if not matches:raise ValueError('no Unity YAML documents')
    for i,m in enumerate(matches):
        typ,fid=int(m[1]),int(m[2]);body=text[m.end():matches[i+1].start() if i+1<len(matches) else len(text)]
        if fid in records:raise ValueError('duplicate Unity object id')
        records[fid]=(typ,body)
        go=re.search(r'^  m_GameObject: \{fileID: (-?\d+)\}',body,re.M)
        for gm in GUID.finditer(body):
            guid=gm[1]
            start=body.rfind('\n',0,gm.start())+1;end=body.find('\n',gm.end())
            line=body[start:end if end>=0 else len(body)]
            fields=list(re.finditer(r'^  ([A-Za-z_][A-Za-z_0-9]*):',body[:gm.start()],re.M))
            field=fields[-1][1] if fields else None
            fileid=re.search(r'fileID: (-?\d+)',line)
            row={'guid':guid,'objectClassId':typ,'objectClass':CLASS.get(typ,'Unknown'),'objectFileId':fid,'field':field,'gameObjectFileId':int(go[1]) if go else None,'referenceFileId':int(fileid[1]) if fileid else None,'line':line.strip()[:1000],'commentLine':line.lstrip().startswith('#'),'suppressed':False}
            if typ==196 and field=='m_NavMeshData':nav.append(row)
            if guid in missing:occurrences.append(row)
    for row in occurrences:
        go=records.get(row['gameObjectFileId'])
        if go and go[0]==1:
            name=re.search(r'^  m_Name: (.*)$',go[1],re.M);active=re.search(r'^  m_IsActive: ([01])\s*$',go[1],re.M)
            row['gameObjectName']=name[1].rstrip('\r') if name else None
            row['gameObjectLocalActive']=bool(int(active[1])) if active else None
    found={row['guid'] for row in occurrences}
    return {'sceneBytes':len(raw),'sceneGitBlob':expected_blob,'sceneSha256':hashlib.sha256(raw).hexdigest(),'documentCount':len(records),'objectClassCounts':dict(collections.Counter(typ for typ,_ in records.values())),'missingGuidCount':len(missing),'unlocatedMissingGuids':sorted(set(missing)-found),'missingGuidOccurrences':occurrences,'navigationReferences':nav,'mapAdmitted':False,'sourceMutated':False,'classificationScope':'Exact serialized document/field only; local activity is not inherited hierarchy activity; no reference is ignored automatically.'}

def main():
    ap=argparse.ArgumentParser(description=__doc__);ap.add_argument('--scene',type=Path,required=True);ap.add_argument('--git-blob',required=True);ap.add_argument('--missing-guids-json',type=Path,required=True);ap.add_argument('--max-bytes',type=int,default=16*1024*1024);args=ap.parse_args()
    with args.scene.open('rb') as f:raw=f.read(args.max_bytes+1)
    if len(raw)>args.max_bytes:raise ValueError('scene exceeds explicit read budget')
    guids=json.loads(args.missing_guids_json.read_text())
    print(json.dumps(inspect(raw,args.git_blob,set(guids)),ensure_ascii=False,indent=2))
if __name__=='__main__':main()
