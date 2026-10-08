#!/usr/bin/env python3
"""Run source-pinned Story 261-278 through a fresh real host and rendered Godot.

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
    """Check the real saved result, then retain only non-secret finite evidence."""
    data = json.loads(save.read_text())
    players = data['AdventurePlayers']
    if len(players) != 1 or len(data['Characters']) != 1 or len(data['Accounts']) != 1:
        raise RuntimeError('durable_fresh_single_owner_expected')
    key, player = next(iter(players.items()))
    actor = data['Gameplay']['Actors'][key]
    if female and (player['Gender'] != 'female' or player['AppearanceId'] != 10212 or player['PolicyId'] != 'new-quanzhou-female-onboarding-v2' or player['PolicyVersion'] != 2 or player['Sect'] != 0 or player['Route'] != 0):
        raise RuntimeError('durable_ordinary_female_identity_mismatch')
    growth = player.get('OrdinaryGrowth')
    if not growth or growth['PolicyId'] != 'new-ordinary-manual1-12-one-shot1000ms-v1' or len(growth['Receipts']) != 7 or any(not r['Timer']['Completed'] for r in growth['Receipts']):
        raise RuntimeError('durable_ordinary_growth_receipts_mismatch')
    inventory = player['Inventory']
    items = list(inventory['Items'].values())
    if player['Experience'] != 146 or actor['Level'] != 8 or actor.get('Potential') != 21 or actor['Economy']['Cash'] != 850 or len(items) != 4 or inventory['Version'] != 2:
        raise RuntimeError('durable_city_rewards_mismatch')
    expected = {(0, 0, 10015): 1, (2, 96, 1): 1, (0, 102, 45): 1, (1, 0, 2): 20}
    if {(i['Genre'], i['Detail'], i['Particular']): i['Quantity'] for i in items} != expected:
        raise RuntimeError('durable_city_source_item_identity_mismatch')
    weapon = next(i for i in items if i['Particular'] == 10015)
    if inventory['Equipment'].get('2') != weapon['InstanceId'] or weapon['InstanceId'] in inventory['BagSlots']:
        raise RuntimeError('durable_source_weapon_location_mismatch')
    if any(i['InstanceId'] not in inventory['BagSlots'] for i in items if i != weapon):
        raise RuntimeError('durable_city_unopened_items_location_mismatch')
    completed = [261, 262, 263, 265, 267, 268, 269, 270, 271, 272] if female else [261, 262, 263, 264, 266, 268, 269, 270, 271, 272]
    completed += list(range(273, 279))
    training=player.get('StarterTraining')
    if not training or training['KillCount'] != 3 or not training['TriggerCompleted'] or len(training['Hits']) != 9 or len(training['Deaths']) != 3 or training['Completion'] is None or any(t['Hp'] != 0 for t in training['Targets']):
        raise RuntimeError('durable_training_death_ledger_mismatch')
    tasks = player['Tasks']
    # Pinned finite completion mapping from StarterStoryPolicy: taskID modulo31 minus1.
    mask = sum(1 << ((task_id % 31) - 1) for task_id in completed)
    if tasks.get('3359') != 16 or tasks.get('3378') != 0 or tasks.get('3016', 0) & mask != mask or any(tasks.get(str(slot)) != 0 for slot in range(2968, 2978)):
        raise RuntimeError('durable_city_completion_mismatch')
    adoption = player.get('CityTour')
    if not adoption or set(map(int, adoption['Completions'])) != set(completed[3:10]):
        raise RuntimeError('durable_city_reward_receipts_missing')
    if player['Sect'] != 0 or player['Route'] != 0 or actor['Skills'] or data.get('CombatSkills') or data.get('ActiveSkills'):
        raise RuntimeError('ordinary_player_gained_unrequested_skill_or_mature_profile')
    town = player.get('StarterTown')
    if not town or town['PolicyId'] != 'new-original-starter274-278-atomic-v1' or town['SourceCatalogSha256'] != '86c437a2f7185f115e62953311ebc47412e60529925fb4cb74f6e2904cabe85a':
        raise RuntimeError('durable_town_source_policy_mismatch')
    if town['TeacherGuardPolicyId'] != 'new-local-teacher-anti-enthrallment0-v1' or town['TeacherAntiEnthrallmentLevel'] != 0:
        raise RuntimeError('durable_teacher_guard_policy_mismatch')
    if set(map(int, town['Acceptances'])) != set(range(274,279)) or set(map(int,town['Completions'])) != set(range(274,279)):
        raise RuntimeError('durable_town_receipts_missing')
    omissions = town['OmittedActions']
    if [o['ActionId'] for o in omissions] != [7001,7002] or any(o['TaskId'] != 274 or o['Status'] != 'Unknown:omitted-by-NEW-policy' or o['PlayerRevision'] != town['Acceptances']['274'] for o in omissions):
        raise RuntimeError('durable_explicit_unknown_omission_ledger_mismatch')
    if not town['Acceptances']['274'] < town['TeacherVisitRevision'] < town['Completions']['274']['PlayerRevision']:
        raise RuntimeError('durable_actual_teacher_visit_receipt_missing')
    team = town.get('Team')
    if not team or team['LeaderId'] != int(key) or team['LeaderGeneration'] != player['CharacterGeneration'] or team['Members'] != [{'CharacterId':int(key), 'Generation':player['CharacterGeneration']}] or team['PolicyId'] != 'new-ordinary-owned-solo-team-v1':
        raise RuntimeError('durable_owned_one_person_team_mismatch')
    events = town['TeamEvents']
    if [e['Action'] for e in events] != ['create','disband','create'] or events[0]['TeamId'] != events[1]['TeamId'] or events[0]['TeamId'] == events[2]['TeamId'] or events[2]['TeamId'] != team['TeamId']:
        raise RuntimeError('durable_create_disband_recreate_history_mismatch')
    if town['Completions']['277']['TeamId'] != team['TeamId'] or town['Completions']['277']['TeamAtFinish'] != team:
        raise RuntimeError('durable277_real_membership_at_turnin_missing')
    balances = [(274,390,470,700,700),(275,470,630,700,750),(276,630,790,750,800),(277,790,950,800,800),(278,950,1110,800,850)]
    for task, before_exp, after_exp, before_cash, after_cash in balances:
        receipt = town['Completions'][str(task)]
        if [receipt['ExperienceBefore'],receipt['ExperienceAfter'],receipt['CashBefore'],receipt['CashAfter']] != [before_exp,after_exp,before_cash,after_cash]:
            raise RuntimeError('durable_town_exact_reward_mismatch_' + str(task))
    return {'characterId': int(key), 'gender': player['Gender'], 'appearanceId': player['AppearanceId'], 'policyId': player['PolicyId'], 'policyVersion': player['PolicyVersion'], 'experience': player['Experience'], 'level': actor['Level'], 'potential': actor['Potential'], 'completedGrowthTimers':len(growth['Receipts']), 'cash': actor['Economy']['Cash'],
            'revision': player['Revision'], 'townCompletionTasks':sorted(map(int,town['Completions'])), 'teacherVisitRevision':town['TeacherVisitRevision'], 'omittedUnknownActionIds':[7001,7002], 'team':team, 'teamEvents':events, 'ordinarySkillRegistriesEmpty':True, 'trainingDeaths':len(training['Deaths']), 'trainingHits':len(training['Hits']), 'trainingReward':training['Completion'], 'inventoryVersion': inventory['Version'],
            'items': [{'instance': i['InstanceId'], 'gdp': [i['Genre'], i['Detail'], i['Particular']], 'quantity': i['Quantity']} for i in items],
            'equippedSourceSlot': 2, 'completedTasks': completed, 'receipts': sorted(map(int, adoption['Completions'])), 'saveSha256': digest(save)}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--tools', type=Path, required=True, help='Verified tools JSON with dotnet, godot, native, maps, environment')
    parser.add_argument('--output', type=Path, required=True, help='New result directory; existing evidence is never overwritten')
    parser.add_argument('--host-configuration', choices=['Debug', 'Release'], default='Debug', help='Use the selected existing host build without rebuilding it')
    parser.add_argument("--female", action="store_true", help="Use the ordinary female creation controls and exact source265/267 route")
    parser.add_argument("--lease-granted", action="store_true", help="Acknowledge a standalone live run using an idle project and display")
    args = parser.parse_args()
    if not args.lease_granted:
        parser.error("--lease-granted is required; use an idle project and display")
    os.umask(0o077)
    root = Path(__file__).resolve().parents[2]
    output = args.output.resolve()
    output.mkdir(parents=True, exist_ok=False)
    scene = 'OrdinaryGrowthLiveAcceptance'
    report = {'female': args.female, 'success': False, 'stage': 'startup',
              'runtime': 'production BusinessHost, fresh normal registration and creation',
              'display': 'inherited existing graphical desktop', 'originalGsExecuted': False,
              'importedPlayer': False, 'syntheticStoryReplies': False,
              'policy': 'explicit NEW starter261-278; Unknown7001/7002 omitted, local teacher AntiEnthrallment=0, owned solo team; original switch remains Unknown'}
    host = client = None
    try:
        tools = json.loads(args.tools.read_text())
        if digest(Path(tools['native'])) != tools['nativeSha256']:
            raise RuntimeError('verified_native_library_identity_changed')
        env = os.environ.copy()
        env.update(tools['environment'])
        if not env.get('DISPLAY') and not env.get('WAYLAND_DISPLAY'):
            raise RuntimeError('existing_graphical_desktop_required')
        host_dll = root / ('server-business/Online/bin/' + args.host_configuration + '/net8.0/Jianxia2.BusinessHost.dll')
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
                        'STARTER_TOWN_SOURCE_CONTRACT':str(town_resources/'source-contract.json')})
            host_command = [tools['dotnet'], str(host_dll), '--business-data',
                str(root / 'server-business/ModernLua/data/npc-learning'), '--maps', tools['maps'],
                '--data-dir', str(private / 'save'), '--adventure-navigation',
                str(root / 'client/assets/maps/10025_quanzhou/navigation.json.gz'),
                '--starter-story-data', str(resources), '--city-tour-data', str(city_resources), '--starter-training-data', str(root/'server-business/Online/StarterTraining/Resources'), '--starter-town-data', str(town_resources), '--starter-town-teacher-policy', 'new-local-teacher-anti-enthrallment0-v1', '--enable-starter-story', '--ordinary-growth-data', str(root/'server-business/ModernLua/data/player-growth'), '--ordinary-growth-experience-data', str(root/'server-business/Online/WantedCombat/ExperienceSources'), '--port', '0']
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
                if not detail.get('captures') or detail.get('acceptedMutations') != 37 or detail.get('movementRequests', 0) < 23 or detail.get('movementTicks', 0) < 2:
                    raise RuntimeError('rendered_story_evidence_incomplete')
                growth_detail = json.loads((output/'ordinary-growth-live-report.json').read_text())
                if not growth_detail.get('Passed') or growth_detail.get('ActualManualPurchases') != 7:
                    raise RuntimeError('ordinary_growth_render_evidence_incomplete')
                report['ordinaryGrowth'] = growth_detail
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
    print('STARTER_TOWN_RENDER_EXIT', 0 if report['success'] else 1, flush=True)
    return 0 if report['success'] else 1


if __name__ == '__main__':
    raise SystemExit(main())
