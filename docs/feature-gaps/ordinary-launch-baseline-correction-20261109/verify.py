"""Check already-published Git blobs; no launches, builds, saves or runtime claims."""
import hashlib
import json
from pathlib import Path
import subprocess

ROOT = Path(__file__).resolve().parents[3]
BASE = 'b40e2c87871573553ad2340f415fc12a3b67d7a2'
PARENT = 'runtime/characters-ordinary-instance-damage-fresh-v3'
CHILD = 'ordinary-training-damage-careers-v3-guides1206-1209'
pins = []
def read(path):
    data = subprocess.check_output(['git', 'show', BASE + ':' + path], cwd=ROOT)
    blob = hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest()
    pins.append({'path': path, 'git_blob': blob, 'sha256': hashlib.sha256(data).hexdigest()})
    return data.decode()

for path, target in [('client.bat', 'Client'), ('server.bat', 'Server')]:
    source = read(path)
    assert f'-Target {target} -All31Combat -All31SourceMotion -ManualLevel -CharacterDirectory %*' in source
script = read('scripts/Start-ConfiguredWorld.ps1')
assert "$DefaultSave = if ($CharacterDirectory) { '" + PARENT + "' }" in script
assert "$TokenDirectory = if ($CharacterDirectory) { Join-Path $SaveDirectory '" + CHILD + "' }" in script
assert 'careers 1/2/3 training (fixed model1011' in script
host = read('server-business/Online/New_ConfiguredWorldEntry.cs')
assert 'string child=Path.Combine(parent,"' + CHILD + '");' in host
assert 'PrepareTrainingDirectory(options.Save)' in host
assert 'NewDefaultGenericQuestStartup.LoadGuides1206And1209(' in host
startup = read('server-business/Online/DefaultGenericQuest/NewDefaultGenericQuestStartup.cs')
assert 'ordinary-guide1206-1209-source-deployment.v2.json' in startup
config = json.loads(read('config/new-configured-world/ordinary-guide1206-1209-source-deployment.v2.json'))
ids = sorted(json.loads(q['sourceJson'])['questTypeID'] for q in config['quests'])
assert ids == list(range(1204,1210))
historical = json.loads(read('docs/qa/ordinary-guide1209-six-task/evidence/final-complete-state.json'))
assert [(q['questId'], q['phase']) for q in historical['facts']['quests']] == [(i,'Completed') for i in (1207,1208,1209)]
assert [(q['questId'], q['amount']) for q in historical['canonicalRewards']] == [(1207,70),(1208,200),(1209,650)]
report = read('docs/qa/ordinary-guide1209-six-task/README.md')
assert '原 K0 观察失败完整保留' in report and '不声明 Windows／GPU 像素验收' in report
updated = (ROOT/'README.md').read_text()
assert PARENT in updated and CHILD in updated
assert '1207／1208仅来源与纯测试覆盖' not in updated
assert '旧 `NEW-generic-root-guide1206-fresh-v2-20261030` 是历史1206版本标记' in updated
print(json.dumps({'status':'PASS','baseline':BASE,'scope':'static published-source and historical-evidence check only',
    'runtime_or_historical_tests_rerun':False,'windows_bat_executed':False,
    'default_parent':PARENT,'child_namespace':CHILD,'deployment_quest_ids':ids,
    'historical_completed_quest_ids':[1207,1208,1209],'published_blobs':pins},ensure_ascii=False,indent=2))
