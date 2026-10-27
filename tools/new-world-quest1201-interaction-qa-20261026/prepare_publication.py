#!/usr/bin/env python3
"""Package only explicitly allowlisted public QA artifacts after actual root acceptance."""
import argparse,gzip,hashlib,json,shutil
from pathlib import Path
from replay_quest_wire import scan
Q=Path(__file__).resolve().parent

def main():
    p=argparse.ArgumentParser();p.add_argument('run',type=Path);a=p.parse_args();run=a.run.resolve();run.relative_to(Q/'runs')
    process=json.loads((run/'process-result.json').read_text());assert process['status']=='PASS_NEW_QUEST1201_UI_AND_ACTUAL_HOST_RESTART_XP70_ONCE' and process['allOwnedProcessesStopped'] and process['frozenInputsUnchanged']
    out=Q/'publication-overlay';assert not out.exists(),'never_overwrite_frozen_publication'
    doc=Path('docs/new-world-quest1201-interaction-qa-20261026');tool=Path('tools/new-world-quest1201-interaction-qa-20261026');inventory=[]
    def put(relative,data,uncompressed=None):
        dest=out/relative;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(data)
        row={'path':relative.as_posix(),'bytes':len(data),'sha256':hashlib.sha256(data).hexdigest()}
        if uncompressed is not None:row['uncompressedSha256']=hashlib.sha256(uncompressed).hexdigest()
        inventory.append(row)
    def copy(src,relative):
        data=src.read_bytes()
        if src.suffix=='.json':scan(json.loads(data))
        if src.suffix=='.jsonl':
            for line in data.decode().splitlines():scan(json.loads(line))
        put(relative,data)
    for name in ('replay_quest_wire.py','verify_recorded_run.py','run_root_serial.py','wire_observer.py','capability_redaction.py','test_redaction.py','test_observer.py','test_replay_quest_wire.py','raw_tcp_quest1201.py','prepare_publication.py','runtime-pins.json','qa/plan.json','qa/quest1201_acceptance.gd','qa/quest1201_acceptance.tscn','pure/QuestRuntimeAudit.cs','route-audit/Program.cs','route-audit/result.json'):
        copy(Q/name,tool/name)
    copy(Q/'QA-PLAN.md',doc/'QA-PLAN.md');copy(run/'process-result.json',doc/'passed-run/process-result.json')
    for phase in ('fresh','reopened'):
        for name in ('engine.log','host.log','runtime-audit.json','portable-wire-replay.json'):
            copy(run/phase/name,doc/'passed-run'/phase/name)
        for name in ('wire.jsonl','pointer-result.json'):
            data=(run/phase/name).read_bytes()
            if name.endswith('.jsonl'):
                for line in data.decode().splitlines():scan(json.loads(line))
            else:scan(json.loads(data))
            put(doc/'passed-run'/phase/(name+'.gz'),gzip.compress(data,mtime=0),data)
        optional=run/phase/'transport-events.jsonl'
        if optional.exists():copy(optional,doc/'passed-run'/phase/optional.name)
    put(doc/'evidence-inventory.json',(json.dumps({'schema':'NEW-quest1201-engine-evidence-inventory-v1','files':list(inventory)},indent=2)+'\n').encode())
    files=[]
    for row in inventory:
        dest=out/row['path'];data=dest.read_bytes();files.append({**row,'sourcePath':str(dest),'sourceSha256':row['sha256'],'gitBlob':hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest(),'transformation':'deterministic_gzip' if 'uncompressedSha256' in row else 'unchanged_published_bytes'})
    manifest={'schema':'NEW-quest1201-engine-qa-publication-v1','run':run.name,'status':process['status'],'fileCount':len(files),'totalBytes':sum(x['bytes'] for x in files),'rawTokensIncluded':False,'savesIncluded':False,'rawBinariesIncluded':False,'files':files}
    (Q/'publication-manifest.json').write_text(json.dumps(manifest,indent=2)+'\n')
    from verify_recorded_run import verify
    print(json.dumps(verify(out),indent=2))
if __name__=='__main__':main()
