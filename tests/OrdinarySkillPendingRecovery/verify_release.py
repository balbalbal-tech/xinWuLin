#!/usr/bin/env python3
"""Read-only verification of released pending source/evidence; never launches SDK."""
import argparse,hashlib,json,re
from pathlib import Path

def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text())
def reverse_patch(text,patch):
    lines=text.splitlines(True);out=[];cursor=0;body=patch.splitlines(True);i=0
    while i<len(body):
        h=re.match(r'@@ -(\d+)(?:,(\d+))? \+(\d+)(?:,(\d+))? @@',body[i])
        if not h:i+=1;continue
        start=int(h.group(3))-1;assert start>=cursor;out+=lines[cursor:start];cursor=start;i+=1
        while i<len(body) and not body[i].startswith('@@ '):
            row=body[i];i+=1
            if row.startswith(('--- ','+++ ')):continue
            if row.startswith((' ','+')):assert lines[cursor]==row[1:];cursor+=1
            if row.startswith((' ','-')):out.append(row[1:])
    return ''.join(out+lines[cursor:])

def main():
    a=argparse.ArgumentParser();a.add_argument('root',type=Path);a.add_argument('--runtime',type=Path);a.add_argument('--producer',choices=['r2','r3'],default='r3');o=a.parse_args()
    root=o.root.resolve();d=root/'docs/ordinary-skill-pending-recovery-validation-20261010'
    b=read(d/'source-bindings.json');v=read(d/'validation.json');inputs=read(d/'tested-inputs.json')
    assert b['baseCommit']==v['baseCommit']=='bfac1cadd918171d0f1b0af1efce795ee1d70ae6'
    assert len(b['files'])==15 and len({x['path'] for x in b['files']})==15
    assert sum(x['kind']=='production' for x in b['files'])==6 and sum(x['kind']=='qa' for x in b['files'])==9
    for row in b['files']:
        p=root/row['path'];assert not p.is_symlink() and p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],row['path']
    r2={x['path']:x for x in inputs['files']};r3=r2|{x['path']:x for x in inputs['r3Overrides']}
    assert len(r2)==len(inputs['files'])==3299 and len(inputs['r3Overrides'])==1
    changed=[p for p in r2 if r2[p]!=r3[p]];assert changed==['client/QA/BusinessMain.OrdinarySkillXuanmingProbe.cs']
    source=root/changed[0];assert sha(source)==r3[changed[0]]['sha256']
    old=reverse_patch(source.read_text(),(d/'r2-to-r3-qa.patch').read_text()).encode()
    assert hashlib.sha256(old).hexdigest()==r2[changed[0]]['sha256'] and len(old)==r2[changed[0]]['bytes']
    for row in b['files']:assert row['sha256']==r3[row['path']]['sha256']
    scopes=v['passingScopes'];assert len(scopes)==39 and len({x['stage'] for x in scopes})==39
    assert sum(x['assertions'] for x in scopes)==v['passingAssertions']==sum(v['groups'].values())==4615
    producers={x['id']:x for x in v['producers']};assert set(producers)=={'r2-client','r3-client','r2-portable-travel','r2-portable-quest','r2-portable-xuanming'}
    for row in scopes:assert row['producerId'] in producers and row['exitCode']==0 and row['assertions']>0 and sum(row['counts'].values())==row['assertions']
    for p in producers.values():
        assert p['buildExitCode']==p['buildWarnings']==p['buildErrors']==0
        assert p['pdbSourceDocumentCount']==(413 if p['id'].endswith('-client') else 50 if p['id']=='r2-portable-quest' else 48)
    assert sum(x['assertions'] for x in scopes if x['producerId'].startswith('r2-'))==4399
    assert sum(x['assertions'] for x in scopes if x['producerId']=='r3-client')==216
    failed=v['retainedFailures'];assert len(failed)==2 and sum(x['excludedPartialPassAssertions'] for x in failed)==154
    assert {x['stage'] for x in failed}=={'new-held-world-first','new-held-actor-first'}
    for x in failed:assert x['exitCode']==1 and x['producerId']=='r2-client'
    assert len(v['r3Diagnostics'])==2
    for row in v['r3Diagnostics']:
        x=row['observed'];assert x['PendingNull'] is False and x['PendingOpcode']==2450 and x['PendingRequestId']!=x['CommitRequestId']
        assert not x['OriginalPendingRetained'] and not x['OriginalGenericPending'] and not x['HeldFlightPresent']
        assert x['Phase']=='completed' and x['UiSuccesses']==x['CommitConsumptions']==1
        assert sum(f['Kind']=='consumed' and f['Opcode']==2452 for f in x['Flow'])==1
    if o.runtime:
        for rel,row in (r2 if o.producer=='r2' else r3).items():
            p=o.runtime/rel;assert not p.is_symlink() and p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],rel
    print('PENDING_RELEASE_SOURCE_EVIDENCE_PASS files=15 runtime_scopes=39 passed_assertions=4615 retained_failures=2 sdk=false')
if __name__=='__main__':main()
