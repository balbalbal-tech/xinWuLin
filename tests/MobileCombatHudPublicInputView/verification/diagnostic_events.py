"""Future native-only strict diagnostic parser. Python source, never launches UI.
The unchanged 21 business events must still pass. Diagnostics cannot replace them.
"""
import json
import math

PREFIX = 'DIAG SLOT_HINT '
INSERT_BEFORE = {5: 41, 6: 41, 7: 35, 9: 41, 18: 35}
KEYS = set('phase processFrame target targetInstance name sourcePath roleName roleId currentSourceInstance currentSourceMatches submitted viewportMouse hovered exactHover viewport globalRect transformedRect clips actualReadonlyPointerInside Disabled buttonVisible buttonQueued hintVisible hintProcessing processMode treePaused applicationFocused windowFocused presentationBlocked showWhenDisabled raw dirty fits elapsed delay trackedViewport panelVisible panelVisibleInTree panelRect panelMinimum displayed labelVisible labelFontSize displayedHasDenial displayedAffirmative waiting'.split())
BOOLS = set('currentSourceMatches exactHover actualReadonlyPointerInside Disabled buttonVisible buttonQueued hintVisible hintProcessing treePaused applicationFocused windowFocused showWhenDisabled dirty fits panelVisible panelVisibleInTree labelVisible displayedHasDenial displayedAffirmative'.split())
TEXTS = set('target name sourcePath roleName roleId processMode raw displayed waiting'.split())
VECTORS = {'submitted': 2, 'viewportMouse': 2, 'viewport': 4, 'globalRect': 4, 'transformedRect': 4, 'trackedViewport': 2, 'panelRect': 4, 'panelMinimum': 2}
ROLE_IDS = {35: '1323043809134354', 41: '1697390079980026'}
KEYS |= set('inputScope viewportType viewportInstance rootWindowInstance rootWindowSize hintViewportInstance hintViewportMatches windowId submittedEventCount observedEventCount inputRouteValid inputAccumulated emulateTouchFromMouse displayMouseFeature'.split())
BOOLS |= set('hintViewportMatches inputRouteValid inputAccumulated emulateTouchFromMouse displayMouseFeature'.split())
TEXTS |= {'inputScope','viewportType'}
VECTORS.update(rootWindowSize=2)
ROUTE_COUNTS = [1,2,5,8,9]


def no_duplicate_keys(pairs):
    result = {}
    for key, value in pairs:
        assert key not in result, 'duplicate diagnostic JSON key'
        result[key] = value
    return result


def finite(x):
    return type(x) in (int, float) and math.isfinite(x)


def vector(value, count):
    assert type(value) is list and len(value) == count and all(finite(x) for x in value)


def diagnostic(line, expected_id):
    assert line.startswith(PREFIX) and expected_id in ROLE_IDS
    payload = line[len(PREFIX):]
    # Exactly the compiled fixture payload counter: JSON + newline, not prefix.
    payload_bytes = len(payload.encode('utf-8')) + 1
    assert payload_bytes <= 8192
    value = json.loads(payload, object_pairs_hook=no_duplicate_keys,
                       parse_constant=lambda _: (_ for _ in ()).throw(AssertionError('nonfinite JSON')))
    assert type(value) is dict and set(value) == KEYS
    for field in BOOLS:
        assert type(value[field]) is bool
    assert value['presentationBlocked'] is None or type(value['presentationBlocked']) is bool
    for field in TEXTS:
        assert type(value[field]) is str and len(value[field].encode('utf-8')) <= 8192
    assert value['hovered'] is None or type(value['hovered']) is str
    for field in ['processFrame', 'targetInstance', 'currentSourceInstance', 'labelFontSize']:
        assert type(value[field]) is int and value[field] >= 0
    assert value['targetInstance'] > 0 and value['currentSourceInstance'] > 0
    for field in ['elapsed', 'delay']:
        assert finite(value[field])
    for field, count in VECTORS.items():
        vector(value[field], count)
    assert type(value['clips']) is list and len(value['clips']) <= 32
    for clip in value['clips']:
        assert type(clip) is dict and set(clip) == {'path', 'rect'} and type(clip['path']) is str
        vector(clip['rect'], 4)
    assert value['phase'] == 'after_original_hover_gate'
    assert value['sourcePath'] == 'Assets/Resources/MainWindow.prefab'
    assert value['roleName'] == '$Icon' and value['roleId'] == ROLE_IDS[expected_id]
    assert value['name'] == 'MobileCombatCast' + str(expected_id)
    assert value['target'].endswith('/' + value['name'])
    assert value['currentSourceMatches'] and value['exactHover'] and value['hovered'] == value['target']
    assert value['waiting'] == 'original Frames(3), no added wait; no observed _Process invocation count'
    assert value['displayedHasDenial'] == ('本技能当前不可提交' in value['displayed'])
    assert value['displayedAffirmative'] == ('本技能：点击提交一次施放。' in value['displayed'])
    assert value['inputScope'] == 'HEADLESS_ROOT_WINDOW_PUBLIC_PARSE_INPUT_NOT_OS'
    assert value['viewportType'] == 'Window'
    for field in ['viewportInstance','rootWindowInstance','hintViewportInstance']:
        assert type(value[field]) is int and value[field] > 0
    assert value['viewportInstance'] == value['rootWindowInstance'] == value['hintViewportInstance']
    assert value['hintViewportMatches'] and value['inputRouteValid']
    assert value['rootWindowSize'] == [1440,900] and value['viewport'] == [0,0,1440,900]
    assert value['viewportMouse'] == value['submitted']
    for field in ['windowId','submittedEventCount','observedEventCount']:
        assert type(value[field]) is int and value[field] >= 0
    assert value['submittedEventCount'] == value['observedEventCount'] and value['submittedEventCount'] in ROUTE_COUNTS
    assert not value['emulateTouchFromMouse'] and not value['displayMouseFeature']
    # Other visibility/focus/fit/pointer/delay values are observations, NOT forced
    # success values. Only unchanged real business checks can establish a pass.
    return value, payload_bytes


def one_log(data, business_events):
    assert type(data) is bytes and len(data) <= 65536 and len(business_events) == 21
    lines = data.decode('utf-8').splitlines()
    events = []; banner = 0
    for line in lines:
        if not line.strip():
            continue
        if line.startswith('Godot Engine v4.6.3.stable.mono.official.'):
            assert not events
            banner += 1
            assert banner <= 1
            continue
        events.append(line)
    assert len(events) == 26, '21 original business + exactly five diagnostic records'
    cursor = 0; records = []; payload_total = 0
    for index, expected in enumerate(business_events):
        if index in INSERT_BEFORE:
            observed, count = diagnostic(events[cursor], INSERT_BEFORE[index])
            records.append(observed); payload_total += count; cursor += 1
        assert events[cursor] == expected, 'unchanged exact ordered business event'
        cursor += 1
    assert cursor == len(events) and payload_total <= 24576
    assert [x['submittedEventCount'] for x in records] == ROUTE_COUNTS
    for field in ['windowId','viewportInstance','rootWindowInstance','hintViewportInstance']:
        assert len({x[field] for x in records}) == 1
    return dict(records=records,JSON_payload_plus_newline_bytes=payload_total,complete_log_bytes=len(data),business_events=business_events)


def dual_logs(stdout, engine, business_events):
    # Counts prefix + JSON + newline + banner + business lines in BOTH logs.
    assert len(stdout) + len(engine) <= 65536, 'complete combined dual log cap'
    a = one_log(stdout, business_events); b = one_log(engine, business_events)
    assert a['records'] == b['records'] and a['business_events'] == b['business_events']
    return dict(status='STRICT_DIAGNOSTIC_LOG_SCHEMA_ONLY_NOT_UI_PASS',diagnostics=5,business_events=21,records=a['records'],combined_complete_log_bytes=len(stdout)+len(engine))
