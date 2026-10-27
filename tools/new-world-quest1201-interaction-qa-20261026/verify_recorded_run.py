#!/usr/bin/env python3
"""Verify a published immutable quest1201 engine evidence packet without a game install."""
import argparse,gzip,hashlib,json
from pathlib import Path
from replay_quest_wire import replay,scan

def verify(repo):
    doc=repo/'docs/new-world-quest1201-interaction-qa-20261026'
    inventory=json.loads((doc/'evidence-inventory.json').read_text())
    for row in inventory['files']:
        relative=Path(row['path']);assert not relative.is_absolute() and '..' not in relative.parts
        p=repo/relative;assert p.is_file() and not p.is_symlink()
        data=p.read_bytes();assert len(data)==row['bytes'] and hashlib.sha256(data).hexdigest()==row['sha256'],str(relative)
        if 'uncompressedSha256' in row:assert hashlib.sha256(gzip.decompress(data)).hexdigest()==row['uncompressedSha256']
    run=doc/'passed-run';process=json.loads((run/'process-result.json').read_text());scan(process)
    assert process['status']=='PASS_NEW_QUEST1201_UI_AND_ACTUAL_HOST_RESTART_XP70_ONCE' and process['allOwnedProcessesStopped'] and process['frozenInputsUnchanged']
    assert len(process['hostRestarts'])==1 and process['hostRestarts'][0]['previousProcessExitedBeforeRestart'] and process['hostRestarts'][0]['samePrivateSaveDirectory']
    assert process['hostRestarts'][0]['newPid']!=process['hostRestarts'][0]['previousPid']
    summaries=[]
    for phase in ('fresh','reopened'):
        out=run/phase;wire=gzip.decompress((out/'wire.jsonl.gz').read_bytes()).decode();rows=[json.loads(x) for x in wire.splitlines()]
        summary=replay(rows,reopened=phase=='reopened');summaries.append(summary)
        trace=json.loads(gzip.decompress((out/'pointer-result.json.gz').read_bytes()));scan(trace)
        assert trace['status']=='PASS_PENDING_QUEST_AUDIT' and trace['checks'] and all(x['passed'] for x in trace['checks'])
        assert trace['samples'] and trace['questSnapshots']
        audit=json.loads((out/'runtime-audit.json').read_text());assert audit['status']=='PASS' and audit['errorCount']==0
        assert audit['taskTransitions']==(3 if phase=='fresh' else 0) and audit['rewardWrites']==(1 if phase=='fresh' else 0)
        engine=(out/'engine.log').read_text();assert not any(line.startswith(('ERROR:','SCRIPT ERROR:')) for line in engine.splitlines())
    first,last=process['phases'];previous=first['audit']['questSnapshots'][-1]
    assert all(x['phase']=='Completed' and x['xp']==70 and x['revision']==previous['revision'] and x['checkpoint']==previous['checkpoint'] for x in last['audit']['questSnapshots'])
    return {'status':'PASS_PORTABLE_RECORDED_ENGINE_PACKET','files':len(inventory['files']),'wireReplays':summaries,'originalNavigationAuditorReexecuted':False,'windowsGpuOrPowerLossVerified':False}
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('repository',type=Path);a=p.parse_args();print(json.dumps(verify(a.repository),indent=2))
