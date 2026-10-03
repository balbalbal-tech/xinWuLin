#!/usr/bin/env python3
"""Bind compact evidence to exact delivered source; execute no original code."""
from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2]
e=root/'docs/gs-foundation/npc-compact-runtime/evidence'
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
man=json.loads((e/'source-manifest.json').read_text())
for item in man['sourceFiles']:assert digest(root/item['path'])==item['afterSha256'],item['path']
plan=man['unchangedInitializationPlan'];assert digest(root/plan['path'])==plan['sha256']
for item in json.loads((e/'unchanged-regressions.json').read_text())['files']:
    assert digest(root/item['path'])==item['sha256'],item['path']
report=json.loads((e/'validation.json').read_text())
assert len(report['managedReports'])==28 and report['allBuildsZeroWarningsAndErrors']
for item in report['managedReports']:
    assert digest(e/f"{item['project']}-{item['configuration']}-tests.txt")==item['testsSha256']
for filename,count,blocks in [('first-block-memory.jsonl',199,1),('full-pool-memory.jsonl',1990,10)]:
    measured,reclaimed=[json.loads(x) for x in (e/filename).read_text().splitlines()]
    assert measured['actualRoots']==count and measured['releasedRoots']==count
    assert measured['registrySlots']==2000 and measured['sourceStride']==200 and measured['blocks']==blocks
    assert measured['sourceNativeArrayLogicalBytes']==blocks*(199*6704+8)
    assert measured['actualChildLogicalBytes']==count*1644
    assert 0<measured['constructedRetainedBytes']<=measured['activeRetainedBytes']<536870912
    assert measured['availableManagedMemoryBytes']==536870912
    assert reclaimed['weakRootCount']==count and reclaimed['survivingRoots']==0
print('PASS exact source/new profile, unchanged generated plan and26 legacy test files,28 Debug/Release reports, actual199/1990 memory and zero surviving roots')
