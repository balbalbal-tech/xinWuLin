#!/usr/bin/env python3
"""Offline byte/source checks; no build, map activation, source regeneration or writes."""
from pathlib import Path
import csv, hashlib, json, sys
ROOT = Path(__file__).resolve().parents[1]
BASE = Path(sys.argv[1]).resolve()
MODULE = ROOT / 'server-business/DetachedShaolinQuest'
RAW = BASE / 'server-business/Online/StarterStory/Resources/original'
manifest = (MODULE/'Resources/sources.json').read_bytes()
assert len(manifest) == 2639 and hashlib.sha256(manifest).hexdigest() == '666f7c731e91f95a441c31d1cc89590b854e1f4b095b5d584a83ded81bfad927'
m = json.loads(manifest)
assert m['schema'] == 1 and m['sourceCommit'] == '5988037fa7f800370581c30c23d3b12a37655a9c' and m['originalExecuted'] is False
raw = {}
for f in m['files']:
    p = MODULE/'Resources/original'/f['path'] if f['path'] == 'settings/item/quest.txt' else RAW/f['path']
    b = p.read_bytes()
    assert len(b) == f['bytes']
    assert hashlib.sha256(b).hexdigest() == f['sha256']
    assert hashlib.sha1(f'blob {len(b)}\0'.encode() + b).hexdigest() == f['gitBlob']
    raw[f['path']] = b
assert len(raw) == 11

def table(path, key):
    data = list(csv.DictReader(raw[path].decode('gbk').splitlines(), delimiter='\t'))
    return {int(r[key]): r for r in data if r.get(key, '').isdigit()}
main = table('settings/gtask/gtask_main.txt', 'Task_ID')
cond = table('settings/gtask/gtask_condition.txt', 'Condition_ID')
prize = table('settings/gtask/gtask_prize.txt', 'Prize_ID')
assert main[283]['Ex_Condition'] == '(347|302)&822&805&304'
assert main[283]['Task_Action'] == '969&1098' and main[283]['Task_Prize'] == '251&783'
assert prize[1098]['Type'] == 'Tv' and [prize[1098][f'Value_{i}'] for i in range(1,4)] == ['3359','21','1']
assert cond[1]['Type'] == 'ExTask'
assert main[293]['Ex_Condition'] == '305'
assert all(main[i]['Ex_Condition'] == '1' for i in range(294, 301))
assert all(main[i]['Task_Action'] == '257' for i in range(293, 304))
assert [prize[257][f'Value_{i}'] for i in range(1,4)] == ['3360','1','']
assert main[297]['Finish_Condition'] == '823' and main[298]['Finish_Condition'] == '824'
assert [cond[823][f'Value_{i}'] for i in range(1,5)] == ['1','1','1','3']
assert [cond[824][f'Value_{i}'] for i in range(1,5)] == ['2','0','5','1']
assert main[299]['Task_Prize'] == '246&258' and prize[258]['Value_1'] == '2,96,80,1'
assert all(main[i]['Ex_Condition'] == '306&307' for i in range(301,304))
assert main[302]['Task_Prize'] == '261&981&761&793&794&782&851'
assert [prize[i]['Value_1'] for i in [261,981,761,793,794,782,851]] == ['0,0,10001,1,1,-1,-1,-1,-1,-1,-1','MainTask_MenPai4E','SetPlayerRoute(4)','LearnSkill(33)','LearnSkill(34)','ResetProperty()','2,96,105,1']
head = raw['script/task/global_task/gtask_head.lua'].decode('gb18030')
assert 'self:check_taskid(nTaskID-1,1)' in head
assert 'nTabIdx = ceil(nTaskID/31)' in head
assert 'SetTask(nValue1, nValue2 + GetTask(nValue1))' in head
assert 'nValue3 = tonumber(nValue3)' in head
assert 'GetFreeItemRoom() < nNeedRoom or GetMaxItemWeight()-GetCurItemWeight() < nNeedWeight' in raw['script/lib/globalfunctions.lua'].decode('gb18030')
# Overlay contains no production source modifications, references or opcodes.
host_project = ROOT/'server-business/Online/Jianxia2.BusinessHost.csproj'
if host_project.exists():
    assert 'DetachedShaolinQuest' not in host_project.read_text(), 'Detached module must remain unregistered in BusinessHost'
project = (MODULE/'DetachedShaolinQuest.csproj').read_text()
assert 'ProjectReference' not in project and 'PackageReference' not in project
planner = (MODULE/'ShaolinRulePlanner.cs').read_text()
assert 'RequireProductionAdmission() => throw' in planner
print(json.dumps({'status':'PASS_SOURCE_ONLY','verifiedFullOriginalFiles':len(raw),'sourceTasks':12,'questBytes':len(raw['settings/item/quest.txt']), 'sourceCommit':m['sourceCommit'],'productionAdmission':False,'build':'NOT_RUN_BY_THIS_CHECK','originalGsExecuted':False}))
