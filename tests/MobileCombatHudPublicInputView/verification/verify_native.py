"""Read-only strict acceptance for actual GameUi HUD execution; never runs an assembly."""
import hashlib
import json
import runpy
import stat
from pathlib import Path


def pinned(row):
    q = Path(row['path'])
    assert q.is_absolute() and q.resolve() == q
    for parent in [q, *q.parents]:
        assert not parent.is_symlink()
    data = q.read_bytes()
    assert len(data) == row['bytes'] and hashlib.sha256(data).hexdigest() == row['sha256']
    return data


def file_pin(q):
    return dict(path=str(q), bytes=q.stat().st_size, sha256=hashlib.sha256(q.read_bytes()).hexdigest())


def sources(plan):
    contract = json.loads(pinned(plan['contract']))
    assert contract['state'] == 'BOUND_TO_ACTUAL_NEW_CLIENT_AND_FIXTURES'
    assert contract['scope'] == 'REAL_GAMEUI_HUD_CONTROLLED_OBSERVATIONS'
    assert contract['expected']['cases'] == 3 and len(contract['expected']['checks']) == 16
    assert len(set(contract['expected']['checks'])) == 16 and contract['expected']['mouse_pairs'] == 3
    assert contract['expected']['viewport'] == [1440, 900]
    assert contract['fixture_input_scope']=='HEADLESS_ROOT_WINDOW_PUBLIC_PARSE_INPUT_NOT_OS'
    assert contract['business_result_scope']=='REAL_HUD_WITH_CONTROLLED_OBSERVATIONS_HEADLESS_ROOT_PUBLIC_INPUT'
    assert contract['expected']['viewport_type']=='Window' and contract['expected']['viewport_parent']=='SceneTreeRoot_exactProbe_UI_prefab_button_hint_viewport'
    assert contract['expected']['root_window_type']=='Window' and contract['expected']['root_window_size']==[1440,900]
    assert contract['expected']['current_mouse_equals_submitted'] is True and contract['expected']['hint_viewport_identity_matches'] is True
    assert contract['expected']['identity_final_and_screen_transform'] is True
    assert contract['expected']['input_api']=='Input.ParseInputEvent' and contract['expected']['direct_PushInput_mirror'] is False
    assert contract['expected']['window_input_events']==11 and contract['expected']['window_input_motion_events']==5 and contract['expected']['window_input_button_events']==6
    assert contract['expected']['window_input_object_identity_compared'] is False and contract['expected']['all_InputEvent_fields_compared'] is False
    pinned(plan['input_route_parser'])
    assert contract['input_route_parser_sha256']==plan['input_route_parser']['sha256']
    route=runpy.run_path(plan['input_route_parser']['path'])
    assert contract['expected']['window_input_order']==route['EXPECTED']
    assert contract['expected']['window_input_selected_fields']==sorted(route['FIELDS'])
    assert contract['expected']['diagnostic_route_counts']==route['DIAGNOSTIC_COUNTS']

    assert contract['expected']['diagnostics'] == 5 and contract['expected']['total_nonbanner_events'] == 26
    assert contract['expected']['diagnostic_targets'] == [41,41,35,41,35]
    pinned(plan['diagnostic_parser']); schema=json.loads(pinned(plan['diagnostic_schema']))
    assert contract['diagnostic_event_schema_sha256']==plan['diagnostic_schema']['sha256'] and contract['diagnostic_parser_sha256']==plan['diagnostic_parser']['sha256']
    assert schema['business_events']==ordered_events(contract) and schema['expected_diagnostics']==5
    assert schema['route_order']==route['EXPECTED'] and schema['route_selected_fields']==sorted(route['FIELDS']) and schema['route_counts']==route['DIAGNOSTIC_COUNTS']
    assert schema['insert_before_zero_based_business_event_index']=={'5':41,'6':41,'7':35,'9':41,'18':35}

    root = Path(plan['output'])
    assert contract['loaded_report_absolute'] == str(root / 'loaded-identity.json') == plan['environment']['MOBILE_HUD_LOADED_REPORT']
    assert contract['business_report_absolute'] == str(root / 'business-result.json') == plan['environment']['MOBILE_SLOT_HINT_REPORT']
    assert plan['commands'][0]['argv'][-3:] == [plan['contract']['path'], '--loaded-contract-sha256', plan['contract']['sha256']]
    cp = json.loads(pinned(plan['compile_plan']))
    pinned(plan['compile_verifier'])
    verifier = runpy.run_path(plan['compile_verifier']['path'])
    proofs = {role: verifier['component'](cp, role) for role in ['probe', 'bootstrap']}
    assert verifier['accept'](cp, proofs) == json.loads((Path(cp['output']) / 'acceptance.json').read_text())
    assert json.loads(pinned(contract['probe_compile_receipt']))['status'] == 'EXTERNAL_COMPILE_METADATA_ACCEPTED'
    assert verifier['accept'](cp, proofs) == json.loads(pinned(contract['selector_compile_acceptance']))
    assert json.loads(pinned(contract['original_probe_compile_receipt']))['status'] == 'FAILED'
    assert len(contract['prior_native_failures']) == 5
    assert all(json.loads(pinned(row))['status'] == 'FAILED' for row in contract['prior_native_failures'])
    assert json.loads(pinned(contract['prior_a6_compile_failure']))['status']=='FAILED'
    independent=json.loads(pinned(contract['probe_independent_result']))
    assert independent['status']=='INDEPENDENT_RAW_REVERIFIED_NOT_NATIVE' and independent['probe']==proofs['probe']
    assert json.loads(pinned(contract['selector_source_manifest']))['production_changes'] == 0
    assert json.loads(pinned(contract['six_slot_resource_audit']))['resource_bytes'] == 44942572
    cleanup = json.loads(pinned(contract['selector_independent_cleanup']))
    assert len(cleanup['scans']) == 3 and all(not s['rows'] for s in cleanup['scans'])
    assert cleanup['initial_pid_start_absent'] and cleanup['flock_reacquired'] and cleanup['flock_released']
    assert json.loads(pinned(contract['bootstrap_compile_receipt']))['status'] == 'EXTERNAL_COMPILE_METADATA_ACCEPTED'
    assert json.loads(pinned(contract['probe_readonly_correction']))['scope'] == 'READONLY_METADATA_AFTER_VERIFIER_CORRECTION_NOT_ORIGINAL_WINDOW_PASS'
    raw = json.loads(pinned(plan['raw_assemblies']))
    assert len(raw) == len(contract['assemblies']) == 9
    for role in ['probe', 'bootstrap']:
        name = proofs[role]['name']
        assert raw[name]['source'] == proofs[role]['dll'] and raw[name]['mvid'] == proofs[role]['mvid']
        assert raw[name]['full_name'] == proofs[role]['full_name']
    # Source deployment exactly follows actual PDB-bound source bytes, not the old selector.
    for role in ['probe', 'bootstrap']:
        for source in cp['components'][role]['sources']:
            rel = 'project/' + role + '/' + Path(source['path']).name
            matches = [d for d in plan['deployment'] if d['relative'] == rel]
            assert len(matches) == 1 and matches[0]['source']['bytes'] == source['bytes'] and matches[0]['source']['sha256'] == source['sha256']

    parser = runpy.run_path(str(Path(plan['guard_root']) / 'artifact_parser.py'))
    for row in contract['assemblies']:
        actual = raw[row['name']]
        pe = parser['parse_pe'](pinned(actual['source']))
        key = bytes.fromhex(pe['assembly_public_key'])
        assert bool(key) == bool(pe['assembly_flags'] & 1)
        token = hashlib.sha1(key).digest()[-8:][::-1].hex() if key else 'null'
        full = pe['assembly_name'] + ', Version=' + pe['assembly_version'] + ', Culture=' + (pe['assembly_culture'] or 'neutral') + ', PublicKeyToken=' + token
        for field, value in [('name', pe['assembly_name']), ('version', pe['assembly_version']), ('culture', pe['assembly_culture']), ('flags', pe['assembly_flags']), ('public_key_hex', pe['assembly_public_key']), ('public_key_token', token), ('mvid', pe['mvid']), ('full_name', full)]:
            assert actual[field] == value
        assert row['full_name'] == full and row['mvid'] == pe['mvid']
        assert row['sha256'] == actual['source']['sha256'] and row['bytes'] == actual['source']['bytes']
        if row['evidence'] == 'controlled-deployment-map':
            matches = [d for d in plan['deployment'] if str(root / d['relative']) == row['path']]
            assert len(matches) == 1 and matches[0]['source'] == actual['source']
            assert row['context_type'] == 'GodotPlugins.PluginLoadContext'
        else:
            assert row['evidence'] == 'actual-location' and row['path'] == actual['source']['path']
    resources = json.loads(pinned(plan['resource_manifest']))
    assert len(resources['files']) == 20
    assert resources['total_file_bytes'] == sum(r['bytes'] for r in resources['files']) == 44942572
    assert contract['resource_identity_manifest_sha256'] == plan['resource_manifest']['sha256']
    for r in resources['files']:
        matches = [d for d in plan['deployment'] if d['relative'] == 'project/' + r['resource'].removeprefix('res://')]
        assert len(matches) == 1
        expected = dict(path=r['local_path'], bytes=r['bytes'], sha256=r['sha256'])
        assert matches[0]['source'] == expected
        data = pinned(expected)
        assert hashlib.sha1(('blob ' + str(len(data)) + '\0').encode() + data).hexdigest() == r['git_blob']
    for item in plan['deployment']:
        pinned(item['source'])
    assert len({d['relative'] for d in plan['deployment']}) == len(plan['deployment']) == 41
    return contract


def deployed(plan, initial=False):
    root = Path(plan['output'])
    project = root / 'project'
    expected = {str(root / row['relative']): row['source'] for row in plan['deployment']}
    seen = set()
    for q in project.rglob('*'):
        mode = q.lstat().st_mode
        assert stat.S_ISREG(mode) or stat.S_ISDIR(mode), 'special deployed entry'
        if q.is_dir():
            continue
        if str(q) in expected:
            pinned(dict(expected[str(q)], path=str(q)))
            seen.add(str(q))
        else:
            assert not initial and q.is_relative_to(project / '.godot/imported'), 'unexpected deployment file: ' + str(q)
    assert seen == set(expected)
    binary = project / '.godot/mono/temp/bin/Debug'
    assert {str(q) for q in binary.iterdir()} == {q for q in expected if Path(q).parent == binary}


def preflight(plan):
    sources(plan)
    deployed(plan, initial=True)


def ordered_events(contract):
    marks = contract['expected']['checks']
    return (['LOADED MOBILE GAMEUI EXACT ASSEMBLIES', 'CASE SLOT_HINT mixed'] +
            ['CHECK SLOT_HINT ' + x for x in marks[:6]] + ['CASE SLOT_HINT state_changes'] +
            ['CHECK SLOT_HINT ' + x for x in marks[6:11]] + ['CASE SLOT_HINT retirement'] +
            ['CHECK SLOT_HINT ' + x for x in marks[11:]] + ['PASS MOBILE_COMBAT_SLOT_HINT_VIEW 3 16 3'])


def verify_log(data, contract):
    diagnostic = runpy.run_path(str(Path(__file__).parent / 'diagnostic_events.py'))
    return diagnostic['one_log'](data, ordered_events(contract))


def accept(plan):
    contract = sources(plan)
    deployed(plan)
    root = Path(plan['output'])
    loaded_path = root / 'loaded-identity.json'
    report_path = root / 'business-result.json'
    assert loaded_path.stat().st_size <= 65536 and report_path.stat().st_size <= 65536
    loaded = json.loads(loaded_path.read_text())
    assert set(loaded) == {'scope', 'contractSha256', 'assemblies', 'gameUiType', 'gameUiModuleMvid', 'casesStarted', 'memoryPeHashProven', 'actualBackingPathProvenForMappedModules'}
    assert loaded['scope'] == contract['scope'] and loaded['contractSha256'] == plan['contract']['sha256']
    assert loaded['gameUiType'] == 'Jianxia2.Client.UI.GameUi' and loaded['gameUiModuleMvid'] == contract['client_mvid']
    for field in ['casesStarted', 'memoryPeHashProven', 'actualBackingPathProvenForMappedModules']:
        assert loaded[field] is False
    assert len(loaded['assemblies']) == 9
    for actual, expected in zip(loaded['assemblies'], contract['assemblies']):
        assert set(actual) == {'name', 'FullName', 'mvid', 'rawLocation', 'evidence', 'contextType', 'deploymentPath', 'deploymentSha256', 'bytes'}
        assert actual['name'] == expected['name'] and actual['FullName'] == expected['full_name'] and actual['mvid'] == expected['mvid']
        assert actual['evidence'] == expected['evidence'] and actual['contextType'] == expected['context_type']
        assert actual['deploymentPath'] == expected['path'] and actual['deploymentSha256'] == expected['sha256'] and actual['bytes'] == expected['bytes']
        assert actual['rawLocation'] == ('' if expected['evidence'] == 'controlled-deployment-map' else expected['path'])
    report = json.loads(report_path.read_text())
    assert set(report) == {'scope', 'cases', 'checks', 'mousePairs', 'mainExecuted', 'serverAdmission', 'persistence', 'inputRoute'}
    assert report['scope'] == contract['business_result_scope'] and type(report['cases']) is int and report['cases'] == 3
    assert report['checks'] == contract['expected']['checks'] and type(report['mousePairs']) is int and report['mousePairs'] == 3
    for field in ['mainExecuted', 'serverAdmission', 'persistence']:
        assert report[field] is False
    stdout = (root / 'native.log').read_bytes()
    engine = (root / 'godot.log').read_bytes()
    assert len(stdout) + len(engine) <= 65536
    a, b = verify_log(stdout, contract), verify_log(engine, contract)
    assert a['records'] == b['records'] and a['business_events'] == b['business_events'] == ordered_events(contract)
    diagnostic = runpy.run_path(plan['diagnostic_parser']['path'])['dual_logs'](stdout,engine,ordered_events(contract))
    assert diagnostic['diagnostics']==5 and diagnostic['business_events']==21
    input_route=runpy.run_path(plan['input_route_parser']['path'])['validate'](report['inputRoute'],diagnostic['records'])
    return dict(status='REAL_GAMEUI_HUD3_16_3_HEADLESS_ROOT_PUBLIC_INPUT_VERIFIED_LIMITED_MAPPING',cases=3,business_assertions=16,actual_public_input_mouse_pairs=3,window_input_selected_field_route=input_route,loaded_modules=9,original_resources=20,ordered_events=a['business_events'],diagnostic_records=diagnostic['records'],diagnostic_count=5,total_nonbanner_events=26,combined_complete_log_bytes=diagnostic['combined_complete_log_bytes'],loaded_identity=file_pin(loaded_path),business_report=file_pin(report_path),stdout=file_pin(root/'native.log'),engine_log=file_pin(root/'godot.log'),Main_auth_Host_Store_network_OSinput_GPU_proven=False,memory_PE_hash_or_actual_backing_path_for_mapped_modules_proven=False,geometry_scope='Headless SceneTree root Window actual1440x900; compiled identity final/screen transform gate; exact UI/source/button/hint viewport, current mouse equals submitted, actual center/hover and public engine dispatch. Not OS or full production root setup.',fixture_input_scope=contract['fixture_input_scope'],headless_root_artificial_input_proven=True,full_production_root_or_OS_input_proven=False,all_native_resources_released_proven=False)


def accept_finished(plan):
    root=Path(plan['output']);receipt=json.loads((root/'RECEIPT.json').read_text())
    assert receipt['status']=='GAMEUI_NATIVE3_16_ACCEPTED', 'terminal guard success required'
    assert len(receipt['commands'])==1 and receipt['commands'][0]['exit_code']==0
    assert receipt['cleanup_confirmed'] and receipt['lock_released'] and receipt['lock_closed']
    assert receipt['preflight_scans']==receipt['final_scans']==[[],[],[]]
    assert not receipt.get('error') and not receipt.get('post_error')
    return accept(plan)
