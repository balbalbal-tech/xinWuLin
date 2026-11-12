"""Future native report validator. Selected scalar fields, not event object identity.
Never launches UI. Complete logs/actual exit and business/loaded proof remain required.
"""
import math

FIELDS = {'Kind', 'X', 'Y', 'GlobalX', 'GlobalY', 'WindowId', 'Button', 'Pressed'}
EXPECTED = ['motion', 'motion', 'down', 'up', 'motion', 'down', 'up', 'motion', 'motion', 'down', 'up']
DIAGNOSTIC_COUNTS = [1, 2, 5, 8, 9]


def validate(route, diagnostics):
    assert type(route) is dict and set(route) == {'api', 'osInput', 'submitted', 'observed'}
    assert route['api'] == 'Input.ParseInputEvent' and route['osInput'] is False
    assert type(diagnostics) is list and len(diagnostics) == 5
    for name in ['submitted', 'observed']:
        rows = route[name]
        assert type(rows) is list and len(rows) == 11
        last_motion = None
        for i, row in enumerate(rows):
            assert type(row) is dict and set(row) == FIELDS
            assert type(row['Kind']) is str and row['Kind'] in ('motion', 'button')
            assert type(row['Pressed']) is bool
            assert type(row['WindowId']) is int and row['WindowId'] >= 0
            assert type(row['Button']) is int
            for field in ['X', 'Y', 'GlobalX', 'GlobalY']:
                assert type(row[field]) in (float, int) and math.isfinite(row[field])
            assert row['X'] == row['GlobalX'] and row['Y'] == row['GlobalY']
            assert 0 <= row['X'] < 1440 and 0 <= row['Y'] < 900
            kind = 'motion' if row['Kind'] == 'motion' else 'down' if row['Pressed'] else 'up'
            assert kind == EXPECTED[i]
            if kind == 'motion':
                assert row['Button'] == 0 and row['Pressed'] is False
                last_motion = (row['X'], row['Y'])
            else:
                assert row['Button'] == 1 and (row['X'], row['Y']) == last_motion
        assert len({r['WindowId'] for r in rows}) == 1
    # Equality of exactly FIELDS above, never a claim of all native InputEvent state.
    assert route['submitted'] == route['observed']
    for diagnostic, count in zip(diagnostics, DIAGNOSTIC_COUNTS):
        row = route['submitted'][count - 1]
        assert row['Kind'] == 'motion'
        assert diagnostic['submittedEventCount'] == diagnostic['observedEventCount'] == count
        assert diagnostic['windowId'] == row['WindowId']
        assert diagnostic['submitted'] == diagnostic['viewportMouse'] == [row['X'], row['Y']]
        assert diagnostic['inputRouteValid'] is True
    return dict(status='SELECTED_FIELD_ROUTE_SCHEMA_ONLY_NOT_UI_PASS', motion_events=5, button_events=6,
                selected_fields=sorted(FIELDS), os_input=False, object_identity_compared=False,
                all_InputEvent_fields_compared=False)
