#!/usr/bin/env python3
"""Run source-pinned Story 261-282 plus NEW original-shell storage through fresh host and rendered Godot.

Reconstructed after environment reset; not retained historical evidence.
Requires explicit --lease-granted and an existing authorized graphical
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
import shutil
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


def durable_summary(save, female=False):
    data=json.loads(save.read_text());assert len(data['AdventurePlayers'])==1
    key,player=next(iter(data['AdventurePlayers'].items()));actor=data['Gameplay']['Actors'][key];n=player['NoviceHunting']
    assert player['Experience']==358 and actor['Economy']['Cash']==900 and actor['Level']==10 and actor['Potential']==28
    assert len(n['Rabbits'])==10 and all(r['Hp']==0 for r in n['Rabbits']) and sum(r['PickupRevision']>0 for r in n['Rabbits'])==5
    assert len(n['Hits'])==50 and set(n['Completions'])=={'279','280','281','282'}
    assert len(n['Completions']['279']['Consumed'])==5 and not any(i['Name']=='兔尾' for i in player['Inventory']['Items'].values())
    assert player['Tasks']['3017']==7 and player['Tasks']['3359']==20
    assert len([i for i in player['Inventory']['Items'].values() if (i['Genre'],i['Detail'],i['Particular'])==(2,96,79)])==1
    storage=player['OrdinaryStorage'];receipts=storage['Receipts'];headgear=next(i for i in player['Inventory']['Items'].values() if (i['Genre'],i['Detail'],i['Particular'])==(2,96,79))
    assert storage['PolicyId']=='new-ordinary-storage279-24-singleton-v1' and len(receipts)==2
    assert [r['Deposit'] for r in receipts]==[True,False] and all(r['InstanceId']==headgear['InstanceId'] for r in receipts)
    assert len(player['Inventory']['StorageSlots'])==24 and not any(player['Inventory']['StorageSlots'])
    assert headgear['InstanceId'] in player['Inventory']['BagSlots'] and headgear['Quantity']==1
    return {'storageTransfers':2,'storageCapacity':24,'storedItems':0,'returnedHeadgearInstance':headgear['InstanceId'],'characterId':int(key),'gender':player['Gender'],'experience':player['Experience'],'cash':actor['Economy']['Cash'],'level':actor['Level'],'rabbitDeaths':10,'tailPickups':5,'consumedTails':5,'completedNoviceTasks':[279,280,281,282],'task282':'actual completed recipe1 loaf consumed','manualPurchases':9,'potential':28,'saveSha256':digest(save)}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--tools', type=Path, required=True, help='Verified tools JSON with dotnet, godot, native, maps, environment')
    parser.add_argument('--output', type=Path, required=True, help='New result directory; existing evidence is never overwritten')
    parser.add_argument("--female", action="store_true", help="Use the ordinary female creation controls and exact source265/267 route")
    parser.add_argument("--lease-granted", action="store_true", help="Acknowledge a standalone live run using an idle project and display")
    args = parser.parse_args()
    if not args.lease_granted:
        parser.error("--lease-granted is required; use an idle project and display")
    os.umask(0o077)
    root = Path(__file__).resolve().parents[2]
    output = args.output.resolve()
    output.mkdir(parents=True, exist_ok=False)
    scene = 'StarterTownLiveAcceptance'
    report = {'female': args.female, 'success': False, 'stage': 'startup',
              'runtime': 'production BusinessHost, fresh normal registration and creation',
              'display': 'inherited existing graphical desktop', 'originalGsExecuted': False,
              'importedPlayer': False, 'syntheticStoryReplies': False,
              'policy': 'Source261–282 fresh earned route with explicit NEW24-slot singleton storage, original WarehouseForm visual shell and new controller; original7003 remains unrecovered;283 blocked'}
    host = client = video = None
    try:
        tools = json.loads(args.tools.read_text())
        if digest(Path(tools['native'])) != tools['nativeSha256']:
            raise RuntimeError('verified_native_library_identity_changed')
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
        harness_files = [Path(__file__).resolve(), root / ('client/QA/' + scene + '.tscn')]
        report['harnessSha256'] = {str(p.relative_to(root)): digest(p) for p in harness_files}
        client_ui_resources = [root/'client/assets/ui/source/LegacyPromptBubblingBox.json', root/'client/assets/ui/source/LegacyRoleBagForm.json',root/'client/assets/ui/source/LegacyWarehouseForm.json']
        report['clientUiResourceSha256'] = {str(p.relative_to(root)): digest(p) for p in client_ui_resources}
        town_resources = root / 'server-business/Online/StarterTown/Resources'
        training_resources = root / 'server-business/Online/StarterTraining/Resources'
        resources = root / 'server-business/Online/StarterStory/Resources'
        city_resources = root / 'server-business/Online/CityTour/Resources'
        report['townResourceSha256'] = {str(p.relative_to(town_resources)): digest(p) for p in sorted(town_resources.rglob('*')) if p.is_file()}
        report['trainingResourceSha256'] = {str(p.relative_to(training_resources)): digest(p) for p in sorted(training_resources.rglob('*')) if p.is_file()}
        report['cityResourceSha256'] = {str(p.relative_to(city_resources)): digest(p) for p in sorted(city_resources.rglob('*')) if p.is_file()}
        report['storyResourceSha256'] = {str(p.relative_to(resources)): digest(p) for p in sorted(resources.rglob('*')) if p.is_file()}
        with tempfile.TemporaryDirectory(prefix='starter-town-live-private-') as temp:
            private = Path(temp)
            for name in ['xdg-data', 'xdg-config', 'xdg-cache', 'save']:
                (private / name).mkdir()
            env.update({'DOTNET_ROOT': str(Path(tools['dotnet']).parent), 'DOTNET_CLI_TELEMETRY_OPTOUT': '1',
                        'LD_LIBRARY_PATH': str(Path(tools['native']).parent),
                        'XDG_DATA_HOME': str(private / 'xdg-data'), 'XDG_CONFIG_HOME': str(private / 'xdg-config'),
                        'XDG_CACHE_HOME': str(private / 'xdg-cache'), 'STARTER_TOWN_LIVE_QA_OUTPUT': str(output), 'STARTER_TOWN_FEMALE':'1' if args.female else '0',
                        'STARTER_TOWN_SOURCE_CONTRACT':str(town_resources/'source-contract.json'),'NOVICE_HUNTING_LIVE':'1','ORDINARY_STORAGE_LIVE':'1'})
            env.pop('NOVICE_PRIVATE_QA_AUTH',None)
            host_command = [tools['dotnet'], str(host_dll), '--business-data',
                str(root / 'server-business/ModernLua/data/npc-learning'), '--maps', tools['maps'],
                '--data-dir', str(private / 'save'), '--adventure-navigation',
                str(root / 'client/assets/maps/10025_quanzhou/navigation.json.gz'),
                '--starter-story-data', str(resources), '--city-tour-data', str(city_resources), '--starter-training-data', str(root/'server-business/Online/StarterTraining/Resources'), '--starter-town-data', str(town_resources), '--starter-town-teacher-policy', 'new-local-teacher-anti-enthrallment0-v1', '--ordinary-growth-data',str(root/'server-business/ModernLua/data/player-growth'),'--ordinary-growth-experience-data',str(root/'server-business/Online/WantedCombat/ExperienceSources'),'--novice-hunting-data',str(root/'server-business/Online/NoviceHunting/Resources'),'--ordinary-crafting-data',str(root/'server-business/Online/OrdinaryCrafting/Resources'),'--enable-starter-story', '--enable-ordinary-storage', '--port', '0']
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
                    'res://QA/' + scene + '.tscn', '--', '--business-port', str(port)],
                    cwd=root, env=env, stdout=client_log, stderr=subprocess.STDOUT)
                try:
                    deadline = time.monotonic() + 2400
                    restarted = False
                    while client.poll() is None:
                        if time.monotonic() >= deadline:
                            raise RuntimeError('rendered_town_timeout')
                        if not restarted and (output / 'restart-request.json').is_file():
                            stop(host)
                            report['firstHostExitCode'] = host.returncode
                            report['beforeRestartDurableSummary'] = durable_summary(private / 'save/business-world.json',args.female)
                            first_pid = host.pid
                            host_command[-1] = str(port)
                            host = subprocess.Popen(host_command, cwd=root, env=env, stdout=host_log, stderr=subprocess.STDOUT)
                            restart_deadline = time.monotonic() + 60
                            while time.monotonic() < restart_deadline:
                                if host.poll() is not None:
                                    raise RuntimeError('cold_production_host_failed')
                                count = len(re.findall(r'business-ui listening 127\.0\.0\.1:' + str(port), (output / 'production-host.log').read_text()))
                                if count >= 2:
                                    break
                                time.sleep(.1)
                            else:
                                raise RuntimeError('cold_production_host_health_timeout')
                            report['restart'] = {'firstPid': first_pid, 'secondPid': host.pid, 'samePort': port, 'samePrivateSave': True}
                            (output / 'restart-ready.json').write_text(json.dumps(report['restart']) + '\n')
                            restarted = True
                        if video is None and (output/'rabbit-video-start').exists():
                            video=subprocess.Popen(['ffmpeg','-hide_banner','-loglevel','warning','-y','-f','x11grab','-framerate','30','-i',env['DISPLAY'],'-an','-c:v','libx264','-preset','ultrafast','-crf','22','-pix_fmt','yuv420p',str(output/'real-time-rabbit-quests.mp4')],env=env,stdout=subprocess.DEVNULL,stderr=(output/'video.log').open('w'))
                        if video is not None and video.poll() is None and (output/'rabbit-video-stop').exists():
                            stop(video)
                        time.sleep(.1)
                    report['clientExitCode'] = client.returncode
                    if not restarted and client.returncode == 0:
                        raise RuntimeError('required_cold_restart_not_reached')
                finally:
                    stop(client)
                    stop(host)
                report['hostExitCode'] = host.returncode
                detail_path = output / 'starter-town-live-report.json'
                if not detail_path.is_file():
                    raise RuntimeError('client_report_missing')
                detail = json.loads(detail_path.read_text())
                if report['clientExitCode'] != 0 or detail.get('success') is not True:
                    raise RuntimeError('client_validation_failed')
                if not detail.get('captures') or detail.get('acceptedMutations') != 45 or detail.get('movementRequests', 0) < 23 or detail.get('movementTicks', 0) < 2:
                    raise RuntimeError('rendered_story_evidence_incomplete')
                storage_detail=json.loads((output/'ordinary-storage-live-report.json').read_text())
                if storage_detail.get('Passed') is not True or len(storage_detail.get('Checks',[]))<15:
                    raise RuntimeError('rendered_storage_evidence_incomplete')
                if any('Session' in (r.get('State') or {}) for r in storage_detail.get('Replies',[])):
                    raise RuntimeError('storage_ephemeral_token_must_not_be_logged')
                report['storageAssertions']=len(storage_detail['Checks'])
                report['durableSummary'] = durable_summary(private / 'save/business-world.json',args.female)
                if {k:v for k,v in report['durableSummary'].items() if k != 'saveSha256'} != {k:v for k,v in report['beforeRestartDurableSummary'].items() if k != 'saveSha256'}:
                    raise RuntimeError('cold_relogin_changed_exact_saved_state')
                after = {str(path.relative_to(root)): digest(path) for path in sorted(set(source_files(root)))}
                binary_after = {str(path): digest(path) for path in binaries}
                report['sourceSha256After'] = after
                report['binarySha256After'] = binary_after
                if before != after or binary_before != binary_after:
                    raise RuntimeError('source_or_binary_changed_during_run')
                if report['harnessSha256'] != {str(p.relative_to(root)): digest(p) for p in harness_files} or report['storyResourceSha256'] != {str(p.relative_to(resources)): digest(p) for p in sorted(resources.rglob('*')) if p.is_file()}:
                    raise RuntimeError('harness_or_story_resources_changed_during_run')
                if report['cityResourceSha256'] != {str(p.relative_to(city_resources)): digest(p) for p in sorted(city_resources.rglob('*')) if p.is_file()}:
                    raise RuntimeError('city_resources_changed_during_run')
                if report['townResourceSha256'] != {str(p.relative_to(town_resources)): digest(p) for p in sorted(town_resources.rglob('*')) if p.is_file()} or report['trainingResourceSha256'] != {str(p.relative_to(training_resources)): digest(p) for p in sorted(training_resources.rglob('*')) if p.is_file()}:
                    raise RuntimeError('town_or_training_resources_changed_during_run')
                if report['clientUiResourceSha256'] != {str(p.relative_to(root)): digest(p) for p in client_ui_resources}:
                    raise RuntimeError('original_client_notice_or_bag_resource_changed_during_run')
                report.update({'success': True, 'stage': 'completed', 'assertions': len(detail['cases']),
                               'captures': len(detail['captures']), 'ephemeralSaveRemovedAfterRun': True})
    except Exception as error:
        report['errorType'] = type(error).__name__
        report['errorCode'] = str(error) if isinstance(error, RuntimeError) else 'runner_exception'
    finally:
        stop(client)
        stop(host)
        stop(video)
        (output / 'runner-report.json').write_text(json.dumps(report, indent=2) + '\n')
        (output / 'exit-code.txt').write_text('0\n' if report['success'] else '1\n')
    print('ORDINARY_STORAGE_RENDER_EXIT', 0 if report['success'] else 1, flush=True)
    return 0 if report['success'] else 1


if __name__ == '__main__':
    raise SystemExit(main())
