#!/usr/bin/env python3
"""Fresh earned281 -> original Use -> original warehouse deposit -> cold withdraw -> cold GUI.
Run only with the existing native display and an explicitly granted heavy lease.
"""
import contextlib
import datetime
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import socket
import struct
import subprocess
import sys
import tempfile
import time
import uuid

ROOT = Path(__file__).resolve().parents[2]
assert len(sys.argv) == 5 and sys.argv[4] == '--lease-granted', 'exclusive_heavy_display_lease_required'
output = Path(sys.argv[1]).resolve()
tools = json.loads(Path(sys.argv[2]).read_text())
fixture = Path(sys.argv[3]).resolve()
assert not output.exists(), 'fresh_output_required'
output.mkdir(parents=True)
sha = lambda path: hashlib.sha256(Path(path).read_bytes()).hexdigest()
manifest = json.loads((fixture / 'fixture.json').read_text())
assert manifest['schema'] == 'headgear-earned-fixture-v1'
assert fixture.parent.parent == Path('/tmp') and not fixture.is_symlink(), 'fresh_private_fixture_location'
assert manifest['earnedHeadgear']['headgearDomainAbsent']
assert all(manifest['ready'][key] for key in ['coldLoginVerified', 'hostDisposed', 'movementStopped'])
assert not manifest['ready']['craftPending'] and not manifest['ready']['growthPending']
assert 0 <= (datetime.datetime.now(datetime.timezone.utc) - datetime.datetime.fromisoformat(manifest['exportedAtUtc'])).total_seconds() < 3600
assert all(path.stat().st_mode & 0o077 == 0 for path in [fixture, fixture / 'auth.json', fixture / 'save', fixture / 'save/business-world.json'])
assert sha(fixture / 'save/business-world.json') == manifest['save']['sha256']
assert sha(tools['native']) == tools['nativeSha256']
assert os.environ.get('DISPLAY') or os.environ.get('WAYLAND_DISPLAY'), 'existing_native_display_required'
auth = json.loads((fixture / 'auth.json').read_text())
assert auth['characterId'] == manifest['characterId'] and auth['gender'] == manifest['gender']
character = str(auth['characterId'])
choice = 2 if auth['gender'] == 'male' else 38
report = {'passed': False, 'gender': auth['gender'], 'sourceBodyBridge': False, 'originalGsExecuted': False,
          'input': 'Engine pointer press/release on original controls, not a claim of human mouse input'}
os.umask(0o077)


def write(name, value):
    (output / name).write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n')


def stop(process):
    if process is not None and process.poll() is None:
        process.terminate()
        try:
            process.wait(timeout=15)
        except subprocess.TimeoutExpired:
            process.kill()
            process.wait(timeout=5)


def carried_weight(inventory):
    ids = [item for item in inventory["BagSlots"] if item] + list(inventory["Equipment"].values())
    return sum(inventory["Items"][str(item)]["Weight"] * inventory["Items"][str(item)]["Quantity"] for item in ids)


def extract(path):
    world = json.loads(path.read_text())
    return world, world['AdventurePlayers'][character], world['Gameplay']['Actors'][character]


def ready_host(process, logfile):
    deadline = time.monotonic() + 60
    while time.monotonic() < deadline:
        assert process.poll() is None, 'production_host_exited'
        match = re.search(r'business-ui listening 127\.0\.0\.1:(\d+)', logfile.read_text())
        if match:
            return int(match[1])
        time.sleep(.1)
    raise TimeoutError('production_host_ready')


class Wire:
    def __init__(self, port):
        self.socket = socket.create_connection(('127.0.0.1', port), timeout=15)

    def read(self, count):
        data = b''
        while len(data) < count:
            piece = self.socket.recv(count - len(data))
            if not piece:
                raise RuntimeError('production_tcp_closed')
            data += piece
        return data

    def call(self, opcode, value):
        request = {'version': 1, 'requestId': uuid.uuid4().hex, **value}
        body = json.dumps(request, separators=(',', ':')).encode()
        self.socket.sendall(struct.pack('<HH', len(body) + 4, opcode) + body)
        while True:
            length, reply_opcode = struct.unpack('<HH', self.read(4))
            reply = json.loads(self.read(length - 4))
            if reply.get('requestId') == request['requestId']:
                return reply_opcode, reply

    def close(self):
        self.socket.close()


host = client = None
try:
    with tempfile.TemporaryDirectory(prefix='headgear-ui-private-') as temp, contextlib.ExitStack() as cleanup:
        cleanup.callback(lambda: stop(host))
        cleanup.callback(lambda: stop(client))
        private = Path(temp)
        for name in ['data', 'cache', 'config', 'save']:
            (private / name).mkdir()
        save = private / 'save/business-world.json'
        shutil.copy2(fixture / 'save/business-world.json', save)
        world_before, player_before, actor_before = extract(save)
        bag = manifest['earnedHeadgear']['bagId']
        bag_cell = player_before['Inventory']['BagSlots'].index(bag)
        assert player_before.get('HeadgearUse') is None
        assert player_before['NoviceHunting']['Completions']['281']['GrantedItem'] == bag
        assert player_before['Inventory']['Items'][str(bag)] == manifest['earnedHeadgear']['item']
        # Save provenance is written before the first UI process starts.
        write('before-ui-earned-receipt.json', {
            'savedSha256': sha(save), 'fixtureSha256': sha(fixture / 'fixture.json'),
            'genuineTask281': player_before['NoviceHunting']['Completions']['281'],
            'earnedBag': player_before['Inventory']['Items'][str(bag)], 'bagCell': bag_cell,
            'headgearDomainAbsent': True, 'appearanceId': player_before['AppearanceId'],
            'gender': player_before['Gender'], 'level': actor_before['Level'], 'experience': player_before['Experience'],
            'cash': actor_before['Economy']['Cash'], 'playerRevision': player_before['Revision'],
            'actorRevision': actor_before['Revision'], 'nextInstanceId': player_before['Inventory']['NextInstanceId'],
            'originalGsExecuted': False, 'fakeGrants': False,
        })
        env = {**os.environ, **tools['environment'], 'XDG_DATA_HOME': str(private / 'data'),
               'XDG_CACHE_HOME': str(private / 'cache'), 'XDG_CONFIG_HOME': str(private / 'config'),
               'HEADGEAR_UI_AUTH': str(fixture / 'auth.json')}
        host_dll = ROOT / 'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'
        client_dll = ROOT / 'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll'
        binary_identity = {path: sha(path) for path in [host_dll, client_dll, Path(tools['native'])]}
        report['binaries'] = {str(path.relative_to(ROOT)) if path.is_relative_to(ROOT) else path.name: sha(path)
                              for path in [host_dll, client_dll, Path(tools['native'])]}
        command = [tools['dotnet'], str(host_dll), '--business-data', str(ROOT / 'server-business/ModernLua/data/npc-learning'),
                   '--maps', tools['maps'], '--data-dir', str(private / 'save'),
                   '--adventure-navigation', str(ROOT / 'client/assets/maps/10025_quanzhou/navigation.json.gz'),
                   '--starter-story-data', str(ROOT / 'server-business/Online/StarterStory/Resources'),
                   '--city-tour-data', str(ROOT / 'server-business/Online/CityTour/Resources'),
                   '--starter-training-data', str(ROOT / 'server-business/Online/StarterTraining/Resources'),
                   '--starter-town-data', str(ROOT / 'server-business/Online/StarterTown/Resources'),
                   '--starter-town-teacher-policy', 'new-local-teacher-anti-enthrallment0-v1',
                   '--ordinary-growth-data', str(ROOT / 'server-business/ModernLua/data/player-growth'),
                   '--ordinary-growth-experience-data', str(ROOT / 'server-business/Online/WantedCombat/ExperienceSources'),
                   '--novice-hunting-data', str(ROOT / 'server-business/Online/NoviceHunting/Resources'),
                   '--ordinary-crafting-data', str(ROOT / 'server-business/Online/OrdinaryCrafting/Resources'),
                   '--enable-starter-story', '--enable-ordinary-combat', '--enable-ordinary-storage', '--port', '0']
        for phase in ['use', 'deposit', 'withdraw', 'cold']:
            phase_output = output / phase
            phase_output.mkdir()
            env['HEADGEAR_UI_OUTPUT'] = str(phase_output)
            env['HEADGEAR_UI_PHASE'] = phase
            host_log = output / f'{phase}-host.log'
            with host_log.open('w') as h, (output / f'{phase}-client.log').open('w') as c:
                host = subprocess.Popen(command, cwd=ROOT, env=env, stdout=h, stderr=subprocess.STDOUT)
                port = ready_host(host, host_log)
                if phase != 'use':
                    # New process, normal credentials and selection; replay the same
                    # receipt-bound operation intent. Session is intentionally new.
                    wire = Wire(port)
                    try:
                        _, result = wire.call(1001, {'username': auth['username'], 'password': auth['password']})
                        assert result['success']
                        _, result = wire.call(1012, {'characterId': auth['characterId']})
                        assert result['success']
                        _, player_now, _ = extract(save)
                        receipt = player_now['HeadgearUse']
                        request = {'session': 'cold-operation-replay', 'operationId': receipt['OperationId'],
                                   'expectedRevision': receipt['ExpectedPlayerRevision'], 'expectedActorRevision': receipt['ExpectedActorRevision'],
                                   'instanceId': receipt['Consumed']['InstanceId'], 'itemGeneration': receipt['Consumed']['Generation']}
                        before_replay = save.read_bytes()
                        opcode, replay = wire.call(2112, request)
                        assert opcode == 2107 and replay['accepted'] and replay['saved'] and replay['wasReplay'] and not replay['effects']
                        assert save.read_bytes() == before_replay
                        opcode, conflict = wire.call(2112, {**request, 'instanceId': receipt['GrantedInstanceId']})
                        assert opcode == 2107 and not conflict['accepted'] and conflict['code'] == 'headgear_operation_conflict'
                        assert save.read_bytes() == before_replay
                        opcode, repeated = wire.call(2112, {**request, 'operationId': uuid.uuid4().hex})
                        assert opcode == 2107 and not repeated['accepted'] and repeated['code'] == 'headgear_already_used'
                        assert save.read_bytes() == before_replay
                        transfers = player_now.get('OrdinaryStorage', {}).get('Receipts', [])
                        if transfers:
                            prior = transfers[-1]
                            replay_request = {'requestId': prior['RequestId'], 'session': 'cold-storage-replay',
                                'generation': prior['Generation'], 'expectedActorRevision': prior['ExpectedActorRevision'],
                                'expectedPlayerRevision': prior['ExpectedPlayerRevision'], 'instanceId': prior['InstanceId'],
                                'itemGeneration': prior['ItemGeneration'], 'quantity': 1, 'deposit': prior['Deposit']}
                            opcode, stored_replay = wire.call(2421, replay_request)
                            assert opcode == 2422 and stored_replay['accepted'] and stored_replay['wasReplay'] and stored_replay['saved']
                            assert save.read_bytes() == before_replay
                            report[phase + 'ColdStorageReplay'] = {'passed': True, 'deposit': prior['Deposit'], 'durableBytesUnchanged': True}
                        wire.call(1014, {})
                        wire.call(1004, {})
                        report[phase + 'ColdServerReplay'] = {'passed': True, 'exactDurableBytesPreserved': True,
                            'conflictCode': conflict['code'], 'repeatCode': repeated['code'],
                            'mode': 'Same receipt-bound operation parameters over new authenticated connection in a new host process'}
                    finally:
                        wire.close()
                client = subprocess.Popen([tools['godot'], '--audio-driver', 'Dummy', '--path', str(ROOT / 'client'),
                    ('res://QA/HeadgearUseLiveAcceptance.tscn' if phase == 'use' else 'res://QA/HeadgearStorageLiveAcceptance.tscn'), '--', '--business-port', str(port)], cwd=ROOT, env=env, stdout=c, stderr=subprocess.STDOUT)
                client.wait(timeout=420)
                assert client.returncode == 0, f'{phase}_client_failed'
                result = json.loads((phase_output / 'live-report.json').read_text())
                assert result['passed']
                report[phase + 'Checks'] = len(result['checks'])
                stop(host)
                world_after, player_after, actor_after = extract(save)
                assert world_after.get('ActiveSkills') == world_before.get('ActiveSkills'), 'storage_native_preserves_complete_active_skill_owner'
                assert world_after.get('ActiveSkillWorld') == world_before.get('ActiveSkillWorld'), 'storage_native_preserves_active_target_world'
                receipt = player_after['HeadgearUse']
                inventory = player_after['Inventory']
                cap_id = receipt['GrantedInstanceId']
                cap = inventory['Items'][str(cap_id)]
                assert cap_id == player_before['Inventory']['NextInstanceId']
                assert inventory['NextInstanceId'] == cap_id + 1
                assert str(bag) not in inventory['Items']
                is_stored = phase == 'deposit'
                assert inventory['BagSlots'].count(cap_id) == (0 if is_stored else 1)
                assert (inventory.get('StorageSlots') or []).count(cap_id) == (1 if is_stored else 0)
                assert cap['Genre'] == 0 and cap['Detail'] == 103 and cap['Particular'] == choice
                assert cap['Quantity'] == 1 and cap['Weight'] == 5 and cap['EquipmentSlot'] == 0
                assert len(inventory['Items']) == len(player_before['Inventory']['Items'])
                assert carried_weight(inventory) == carried_weight(player_before['Inventory']) + (0 if is_stored else 5)
                assert inventory['Equipment'] == player_before['Inventory']['Equipment']
                transfers = player_after.get('OrdinaryStorage', {}).get('Receipts', [])
                expected_transfers = {'use': 0, 'deposit': 1, 'withdraw': 2, 'cold': 2}[phase]
                assert len(transfers) == expected_transfers and all(r['InstanceId'] == cap_id for r in transfers)
                assert [r['Deposit'] for r in transfers] == [True, False][:expected_transfers]
                if phase == 'use':
                    issued_receipt = receipt
                else:
                    assert receipt == issued_receipt
                if phase == 'cold':
                    assert sha(save) == after_withdraw_sha
                if phase == 'withdraw':
                    after_withdraw_sha = sha(save)
                assert player_after['Experience'] == player_before['Experience'] and actor_after['Economy'] == actor_before['Economy']
                assert actor_after['Level'] == actor_before['Level'] and actor_after['Potential'] == actor_before['Potential']
                assert {key: value for key, value in actor_after.items() if key != 'Revision'} == {key: value for key, value in actor_before.items() if key != 'Revision'}
                player_excluded = {'Revision', 'Inventory', 'HeadgearUse', 'OrdinaryStorage'}
                assert {key: value for key, value in player_after.items() if key not in player_excluded} == {key: value for key, value in player_before.items() if key not in player_excluded}
                for key, item in player_before['Inventory']['Items'].items():
                    if key != str(bag):
                        assert inventory['Items'][key] == item
                write(phase + '-durable-receipt.json', {'passed': True, 'saveSha256': sha(save),
                    'headgearReceipt': receipt, 'cap': cap, 'bagCell': bag_cell, 'nextInstanceId': inventory['NextInstanceId'],
                    'weight': carried_weight(inventory), 'onlyHeadgearAndStorageDelta': True, 'storageReceipts': transfers,
                    'equipmentUnchanged': True, 'cashExpLevelPotentialUnchanged': True})
        assert all(sha(path) == digest for path, digest in binary_identity.items()), 'same_binaries_across_use_and_cold'
        report['sameBinariesAcrossPhases'] = True
        report['passed'] = True
        report['credentials'] = 'Random fresh setup credentials remained only in private mode0600 files and process memory; no user account or auth logged'
except Exception as error:
    report['error'] = str(error)
    raise
finally:
    stop(client)
    stop(host)
    write('runner-report.json', report)
print('HEADGEAR_STORAGE_RENDERED_PASS', {phase: report.get(phase + 'Checks') for phase in ['use', 'deposit', 'withdraw', 'cold']})
