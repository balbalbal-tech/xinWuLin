#!/usr/bin/env python3
"""Fresh ordinary family1 learning/list, stopped-host disk audit, cold-host relog.
Requires the shared heavy/display lease. Never edits a player save or source.
"""
import argparse
from contextlib import ExitStack
import hashlib
import json
import os
from pathlib import Path
import re
import secrets
import subprocess
import tempfile
import time

parser = argparse.ArgumentParser()
parser.add_argument('--tools', type=Path, required=True)
parser.add_argument('--output', type=Path, required=True)
parser.add_argument('--female', action='store_true')
parser.add_argument('--lease-granted', action='store_true')
a = parser.parse_args()
if not a.lease_granted:
    raise SystemExit('heavy/display lease required')
if not (os.environ.get('DISPLAY') or os.environ.get('WAYLAND_DISPLAY')):
    raise SystemExit('existing display required')
root = Path(__file__).resolve().parents[2]
out = a.output.resolve()
out.mkdir(parents=True, exist_ok=False)
tools = json.loads(a.tools.read_text())
sha = lambda path: hashlib.sha256(Path(path).read_bytes()).hexdigest()
assert sha(tools['native']) == tools['nativeSha256'], 'native identity changed'
env = os.environ.copy()
env.update(tools['environment'])
env['DOTNET_PROCESSOR_COUNT'] = '2'
os.umask(0o077)
host = client = None
report = {'Passed': False, 'Female': a.female, 'OriginalGsExecuted': False, 'Checks': []}

def check(value, label):
    if not value:
        raise AssertionError(label)
    report['Checks'].append(label)

def stop(process):
    if process is not None and process.poll() is None:
        process.terminate()
        try:
            process.wait(timeout=15)
        except subprocess.TimeoutExpired:
            process.kill()
            process.wait(timeout=5)

def audit(path):
    saved = json.loads(path.read_text())
    check(len(saved['Accounts']) == len(saved['Characters']) == len(saved['AdventurePlayers']) == 1, 'one actual registered account and created ordinary character')
    identity, player = next(iter(saved['AdventurePlayers'].items()))
    actor, owner = saved['Gameplay']['Actors'][identity], saved['Characters'][identity]
    craft = player['OrdinaryCrafting']
    check(owner['ProvenanceKind'] == 'new-player-onboarding' and player['Gender'] == ('female' if a.female else 'male'), 'normal creation provenance and selected body')
    check(owner['AuthorizedBusinessNpcs'] == [] and actor['Level'] == 1 and player['Experience'] == 0 and actor['Economy']['Cash'] == 0, 'no imported level/economy/NPC access')
    check(actor['Skills'] == {'1': {'Id': 1, 'Level': 1, 'Maximum': 1, 'LearningFlag': 0}}, 'exact sole durable admitted family1 learning')
    check(craft['AdoptionActorRevision'] < actor['Revision'] and craft['AdoptionPlayerRevision'] < player['Revision'], 'durable adoption predates current actor/player revision')
    check(craft['Stamina'] == 98 and len(craft['Receipts']) == 1, 'one paid crafting adoption and receipt')
    receipt = craft['Receipts'][0]
    check(receipt['Status'] == 'completed' and receipt['RecipeId'] == 1, 'actual terminal receipt completed recipe1')
    items = player['Inventory']['Items']
    check(len(items) == 1 and str(receipt['ItemInstanceId']) in items, 'exact one receipt-owned product')
    item = items[str(receipt['ItemInstanceId'])]
    check((item['Genre'], item['Detail'], item['Particular'], item['Quantity']) == (1, 1, 1, 1), 'exact admitted product identity')
    return {'CharacterId': int(identity), 'Skills': actor['Skills'], 'Craft': craft, 'Items': items, 'Tasks': player['Tasks'], 'Inventory': player['Inventory']}

try:
    with tempfile.TemporaryDirectory(prefix='life-learning-private-') as directory, ExitStack() as cleanup:
        # Stop children before TemporaryDirectory removes a failed run's save.
        cleanup.callback(lambda: stop(host))
        cleanup.callback(lambda: stop(client))
        private = Path(directory)
        env.update({'LIFE_SKILL_LEARNING_OUTPUT': str(out), 'LIFE_SKILL_LEARNING_ACCOUNT': 'life' + secrets.token_hex(8),
                    'LIFE_SKILL_LEARNING_PASSWORD': secrets.token_urlsafe(32), 'LIFE_SKILL_LEARNING_FEMALE': '1' if a.female else '0',
                    'XDG_DATA_HOME': str(private / 'data'), 'XDG_CONFIG_HOME': str(private / 'config'), 'XDG_CACHE_HOME': str(private / 'cache')})
        host_dll = root / 'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'
        client_dll = root / 'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll'
        binaries = [host_dll, client_dll, Path(tools['native']), root / 'server-business/Online/bin/Debug/net8.0/Jianxia2.Shared.dll', root / 'client/.godot/mono/temp/bin/Debug/Jianxia2.Shared.dll']
        report['Binaries'] = {str(p): sha(p) for p in binaries}
        cmd = [tools['dotnet'], str(host_dll), '--business-data', str(root / 'server-business/ModernLua/data/npc-learning'),
               '--maps', tools['maps'], '--data-dir', str(private / 'save'), '--adventure-navigation', str(root / 'client/assets/maps/10025_quanzhou/navigation.json.gz'),
               '--starter-story-data', str(root / 'server-business/Online/StarterStory/Resources'), '--city-tour-data', str(root / 'server-business/Online/CityTour/Resources'),
               '--starter-training-data', str(root / 'server-business/Online/StarterTraining/Resources'), '--starter-town-data', str(root / 'server-business/Online/StarterTown/Resources'),
               '--starter-town-teacher-policy', 'new-local-teacher-anti-enthrallment0-v1', '--ordinary-growth-data', str(root / 'server-business/ModernLua/data/player-growth'),
               '--ordinary-growth-experience-data', str(root / 'server-business/Online/WantedCombat/ExperienceSources'),
               '--ordinary-crafting-data', str(root / 'server-business/Online/OrdinaryCrafting/Resources'), '--enable-starter-story', '--port', '0']
        for phase in ['learn', 'cold']:
            env['LIFE_SKILL_LEARNING_PHASE'] = phase
            # New OS host/client processes in both phases. Only the actual saved
            # directory is reused; the second client has no in-memory authority.
            env.update({key: str(private / (phase + '-' + suffix)) for key, suffix in [('XDG_DATA_HOME', 'data'), ('XDG_CONFIG_HOME', 'config'), ('XDG_CACHE_HOME', 'cache')]})
            host_log, client_log = out / (phase + '-host.log'), out / (phase + '-client.log')
            with host_log.open('w') as hl, client_log.open('w') as cl:
                host = subprocess.Popen(cmd, cwd=root, env=env, stdout=hl, stderr=subprocess.STDOUT)
                end = time.monotonic() + 60
                port = None
                while time.monotonic() < end:
                    if host.poll() is not None:
                        raise RuntimeError(phase + '_host_failed')
                    match = re.search(r'business-ui listening 127\.0\.0\.1:(\d+)', host_log.read_text())
                    if match:
                        port = match[1]
                        break
                    time.sleep(.1)
                if port is None:
                    raise RuntimeError(phase + '_host_timeout')
                client = subprocess.Popen([tools['godot'], '--audio-driver', 'Dummy', '--path', str(root / 'client'), 'res://QA/LifeSkillLearningLiveAcceptance.tscn', '--', '--business-port', port], cwd=root, env=env, stdout=cl, stderr=subprocess.STDOUT)
                report[phase + 'ClientExit'] = client.wait(timeout=240)
                check(report[phase + 'ClientExit'] == 0, phase + ' actual client succeeded (exit=' + str(report[phase + 'ClientExit']) + ')')
                stop(host)
                report[phase + 'HostExit'] = host.returncode
                check(host.poll() is not None, phase + ' host exited before disk audit/restart')
            check(not re.search(r'^ERROR:|FAILED|_FAIL ', client_log.read_text() + host_log.read_text(), re.MULTILINE), phase + ' strict logs clean')
            live = json.loads((out / (phase + '-report.json')).read_text())
            check(live['Passed'], phase + ' client report passes')
            disk = audit(private / 'save/business-world.json')
            check(live['CharacterId'] == disk['CharacterId'] and live['Skills'] == [{key: value for key, value in skill.items() if key != 'LearningFlag'} for skill in disk['Skills'].values()], phase + ' displayed identity/skills match durable save')
            check(live['ItemInstanceId'] == disk['Craft']['Receipts'][0]['ItemInstanceId'], phase + ' displayed receipt matches durable item')
            if phase == 'learn':
                learned = disk
                report['Learned'] = disk
            else:
                check(disk == learned, 'cold password relog preserves exact skills adoption receipt inventory tasks with no duplicate grant')
                report['ColdRetained'] = disk
            report[phase + 'ClientChecks'] = len(live['Checks'])
        check(all(sha(path) == digest for path, digest in report['Binaries'].items()), 'same host/client/native/shared binaries across both phases')
        report['Credentials'] = 'Per-run random QA credentials only in subprocess environment; salted server hashes confined to removed private temporary save'
        report['Scope'] = 'Fresh ordinary family1 NEW crafting adoption -> production TCP saved snapshots -> retained original life-list UI -> new host/client process password relog'
        report['Limits'] = 'No ordinary skill3 learning, imported actors, direct player mutations, source mapping expansion, original GS or stopped branches'
        report['Passed'] = True
except Exception as error:
    report['Error'] = str(error)
finally:
    stop(client)
    stop(host)
    (out / 'harness-report.json').write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n')
print(json.dumps({'Passed': report['Passed'], 'Checks': len(report['Checks']), 'Error': report.get('Error')}, ensure_ascii=False))
raise SystemExit(0 if report['Passed'] else 1)
