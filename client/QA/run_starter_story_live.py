#!/usr/bin/env python3
"""Run source-pinned Story 261-263 through a fresh real host and rendered Godot.

Requires the coordinated build/run lease and an existing authorized graphical
display. This launcher does not build, seed players, start a display, change
security settings, or run the original GS binary.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import tempfile
import time


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def stop(process):
    if process is None or process.poll() is not None:
        return
    process.terminate()
    try:
        process.wait(timeout=12)
    except subprocess.TimeoutExpired:
        process.kill()
        process.wait(timeout=5)


def source_files(root):
    for folder in ['client', 'shared', 'server-business/Online', 'server-business/ModernLua']:
        for path in (root / folder).rglob('*'):
            if path.is_file() and path.suffix in {'.cs', '.csproj'} and not {'obj', 'bin', '.godot'}.intersection(path.parts):
                yield path


def require_fresh(root, client_dll, host_dll):
    for binary in [client_dll, host_dll]:
        if not binary.is_file():
            raise RuntimeError('missing_binary_' + binary.name)
    for path in source_files(root):
        relative = path.relative_to(root)
        binaries = [client_dll] if relative.parts[0] == 'client' else [host_dll] if relative.parts[0] == 'server-business' else [client_dll, host_dll]
        if any(path.stat().st_mtime_ns > binary.stat().st_mtime_ns for binary in binaries):
            raise RuntimeError('source_newer_than_binary_' + str(relative))


def durable_summary(save):
    """Check the real saved result, then retain only non-secret finite evidence."""
    data = json.loads(save.read_text())
    players = data['AdventurePlayers']
    if len(players) != 1 or len(data['Characters']) != 1 or len(data['Accounts']) != 1:
        raise RuntimeError('durable_fresh_single_owner_expected')
    key, player = next(iter(players.items()))
    actor = data['Gameplay']['Actors'][key]
    inventory = player['Inventory']
    items = list(inventory['Items'].values())
    if player['Experience'] != 30 or actor['Economy']['Cash'] != 50 or len(items) != 1:
        raise RuntimeError('durable_story_rewards_mismatch')
    item = items[0]
    if (item['Genre'], item['Detail'], item['Particular'], item['Quantity']) != (0, 0, 10015, 1):
        raise RuntimeError('durable_source_item_identity_mismatch')
    if inventory['Equipment'].get('2') != item['InstanceId'] or item['InstanceId'] in inventory['BagSlots']:
        raise RuntimeError('durable_item_location_mismatch')
    tasks = player['Tasks']
    if tasks.get('3359') != 3 or tasks.get('3378') != 0 or tasks.get('3016', 0) & 28672 != 28672 or any(tasks.get(str(slot)) != 0 for slot in range(2968, 2978)):
        raise RuntimeError('durable_story_completion_mismatch')
    return {'characterId': int(key), 'experience': player['Experience'], 'cash': actor['Economy']['Cash'],
            'revision': player['Revision'], 'items': 1, 'itemInstance': item['InstanceId'],
            'itemGdp': [0, 0, 10015], 'equippedSourceSlot': 2, 'completedTasks': [261, 262, 263], 'saveSha256': digest(save)}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--tools', type=Path, required=True, help='Verified tools JSON with dotnet, godot, native, maps, environment')
    parser.add_argument('--output', type=Path, required=True, help='New result directory; existing evidence is never overwritten')
    args = parser.parse_args()
    os.umask(0o077)
    root = Path(__file__).resolve().parents[2]
    output = args.output.resolve()
    output.mkdir(parents=True, exist_ok=False)
    report = {'success': False, 'stage': 'startup',
              'runtime': 'production BusinessHost, fresh normal registration and creation',
              'display': 'inherited existing graphical desktop', 'originalGsExecuted': False,
              'importedPlayer': False, 'syntheticStoryReplies': False,
              'policy': 'explicit NEW starter261-263 enable; original switch remains Unknown'}
    host = client = None
    try:
        tools = json.loads(args.tools.read_text())
        env = os.environ.copy()
        env.update(tools['environment'])
        if not env.get('DISPLAY') and not env.get('WAYLAND_DISPLAY'):
            raise RuntimeError('existing_graphical_desktop_required')
        host_dll = root / 'server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll'
        client_dll = root / 'client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll'
        require_fresh(root, client_dll, host_dll)
        binaries = sorted(set([*host_dll.parent.glob('*.dll'), *client_dll.parent.glob('*.dll'),
                               Path(tools['native']), Path(tools['godot']), Path(tools['dotnet'])]))
        sources = sorted(set(source_files(root)))
        before = {str(path.relative_to(root)): digest(path) for path in sources}
        binary_before = {str(path): digest(path) for path in binaries}
        report['sourceSha256Before'] = before
        report['binarySha256Before'] = binary_before
        harness_files = [Path(__file__).resolve(), root / 'client/QA/StarterStoryLiveAcceptance.tscn']
        report['harnessSha256'] = {str(p.relative_to(root)): digest(p) for p in harness_files}
        resources = root / 'server-business/Online/StarterStory/Resources'
        report['storyResourceSha256'] = {str(p.relative_to(resources)): digest(p) for p in sorted(resources.rglob('*')) if p.is_file()}
        with tempfile.TemporaryDirectory(prefix='starter-story-live-private-') as temp:
            private = Path(temp)
            for name in ['xdg-data', 'xdg-config', 'xdg-cache', 'save']:
                (private / name).mkdir()
            env.update({'DOTNET_ROOT': str(Path(tools['dotnet']).parent), 'DOTNET_CLI_TELEMETRY_OPTOUT': '1',
                        'LD_LIBRARY_PATH': str(Path(tools['native']).parent),
                        'XDG_DATA_HOME': str(private / 'xdg-data'), 'XDG_CONFIG_HOME': str(private / 'xdg-config'),
                        'XDG_CACHE_HOME': str(private / 'xdg-cache'), 'STARTER_STORY_LIVE_QA_OUTPUT': str(output)})
            host_command = [tools['dotnet'], str(host_dll), '--business-data',
                str(root / 'server-business/ModernLua/data/npc-learning'), '--maps', tools['maps'],
                '--data-dir', str(private / 'save'), '--adventure-navigation',
                str(root / 'client/assets/maps/10025_quanzhou/navigation.json.gz'),
                '--starter-story-data', str(resources), '--enable-starter-story', '--port', '0']
            with (output / 'production-host.log').open('w') as host_log, (output / 'client-engine.log').open('w') as client_log:
                host = subprocess.Popen(host_command, cwd=root, env=env, stdout=host_log, stderr=subprocess.STDOUT)
                deadline = time.monotonic() + 60
                port = None
                while time.monotonic() < deadline:
                    if host.poll() is not None:
                        raise RuntimeError('production_host_start_failed')
                    match = re.search(r'business-ui listening 127\.0\.0\.1:(\d+)', (output / 'production-host.log').read_text())
                    if match:
                        port = int(match.group(1))
                        break
                    time.sleep(.1)
                if port is None:
                    raise RuntimeError('production_host_health_timeout')
                report['stage'] = 'rendered_source_story_flow'
                client = subprocess.Popen([tools['godot'], '--audio-driver', 'Dummy', '--path', str(root / 'client'),
                    'res://QA/StarterStoryLiveAcceptance.tscn', '--', '--business-port', str(port)],
                    cwd=root, env=env, stdout=client_log, stderr=subprocess.STDOUT)
                try:
                    report['clientExitCode'] = client.wait(timeout=600)
                finally:
                    stop(client)
                    stop(host)
                report['hostExitCode'] = host.returncode
                detail_path = output / 'starter-story-live-report.json'
                if not detail_path.is_file():
                    raise RuntimeError('client_report_missing')
                detail = json.loads(detail_path.read_text())
                if report['clientExitCode'] != 0 or detail.get('success') is not True:
                    raise RuntimeError('client_validation_failed')
                if not detail.get('captures') or detail.get('acceptedMutations') != 7 or detail.get('movementRequests', 0) < 2 or detail.get('movementTicks', 0) < 2:
                    raise RuntimeError('rendered_story_evidence_incomplete')
                report['durableSummary'] = durable_summary(private / 'save/business-world.json')
                after = {str(path.relative_to(root)): digest(path) for path in sorted(set(source_files(root)))}
                binary_after = {str(path): digest(path) for path in binaries}
                report['sourceSha256After'] = after
                report['binarySha256After'] = binary_after
                if before != after or binary_before != binary_after:
                    raise RuntimeError('source_or_binary_changed_during_run')
                if report['harnessSha256'] != {str(p.relative_to(root)): digest(p) for p in harness_files} or report['storyResourceSha256'] != {str(p.relative_to(resources)): digest(p) for p in sorted(resources.rglob('*')) if p.is_file()}:
                    raise RuntimeError('harness_or_story_resources_changed_during_run')
                report.update({'success': True, 'stage': 'completed', 'assertions': len(detail['cases']),
                               'captures': len(detail['captures']), 'ephemeralSaveRemovedAfterRun': True})
    except Exception as error:
        report['errorType'] = type(error).__name__
        report['errorCode'] = str(error) if isinstance(error, RuntimeError) else 'runner_exception'
    finally:
        stop(client)
        stop(host)
        (output / 'runner-report.json').write_text(json.dumps(report, indent=2) + '\n')
        (output / 'exit-code.txt').write_text('0\n' if report['success'] else '1\n')
    print('STARTER_STORY_RENDER_EXIT', 0 if report['success'] else 1, flush=True)
    return 0 if report['success'] else 1


if __name__ == '__main__':
    raise SystemExit(main())
