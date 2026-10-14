#!/usr/bin/env python3
"""Fail-closed identity/coverage guard for this bounded integration acceptance."""
import copy, hashlib, json, pathlib, sys

HERE = pathlib.Path(__file__).resolve().parent
EXPECTED_SHA = '5ee7784ae350828bff5220cbe6d7625fe0532720d95296364145c8bf9a259646'
PROJECTION_SHA = 'f9542071fedb02c83500ae44eb44795d0849601dd3c0c9510185eb55103ba8b2'
DISPLAY_SHA = '84969d34e014c9861f85dbff4eaa14ee265b8b9fe1d620b6fe4d6cb6a758b40e'
PROFILE = 'gs-business-lua55-mobile-decompressed-bootstrap-v1'

def require(ok, message):
    if not ok:
        raise RuntimeError(message)

def identity(data, expected, label):
    require(hashlib.sha256(data).hexdigest() == expected, label + ' identity differs')

def expectations():
    raw = (HERE / 'expected-tests.json').read_bytes()
    identity(raw, EXPECTED_SHA, 'Frozen test collection')
    expected = json.loads(raw)
    require(len(expected['host']) == 37 and len(expected['client']) == 21, 'Frozen coverage count differs')
    for names in expected.values():
        require(len(names) == len(set(names)), 'Duplicate frozen test')
    return expected

def projection(data):
    identity(data, PROJECTION_SHA, 'Headless test projection')
    require(json.loads(data)['sourceSha256'] == DISPLAY_SHA, 'Projection source identity differs')

def actual(report, kind):
    expected = expectations()[kind]
    require(report['status'] == 'PASS', 'Suite failed')
    require(type(report['tests']) is int and report['tests'] == len(expected), 'Actual test count differs')
    require(report['passed'] == expected, 'Actual test identities/order differ')
    if kind == 'host':
        require(report['profile'] == PROFILE, 'Host profile differs')
        require(report['projectionSha256'] == PROJECTION_SHA, 'Actual projection identity differs')
        require(report['diagnostics']['LegacyTickerActive'] is False, 'Legacy ticker joined the mobile profile')
    else:
        require(report['kind'] == 'CLIENT_PROTOCOL_FIXTURE_ONLY' and report['productionHostRun'] is False and
                report['nativeLuaLoaded'] is False, 'Synthetic client suite mislabelled')

def self_test():
    expected = expectations()
    raw = (HERE / 'projection/test-projection.json').read_bytes()
    projection(raw)
    names = []
    def rejects(name, action):
        try:
            action()
        except (RuntimeError, KeyError, TypeError, ValueError):
            names.append(name)
            return
        raise RuntimeError('Guard accepted corruption: ' + name)
    altered = json.loads(raw); altered['creatureModelId'] += 1
    rejects('changed_projection_model', lambda: projection(json.dumps(altered).encode()))
    altered = json.loads(raw); altered['sourceSha256'] = '0' * 64
    rejects('changed_projection_source', lambda: projection(json.dumps(altered).encode()))
    rejects('changed_frozen_collection', lambda: identity(b'{}', EXPECTED_SHA, 'Frozen test collection'))
    for kind in ('host', 'client'):
        base = dict(status='PASS', tests=len(expected[kind]), passed=expected[kind].copy())
        if kind == 'host':
            base.update(profile=PROFILE, projectionSha256=PROJECTION_SHA, diagnostics={'LegacyTickerActive': False})
        else:
            base.update(kind='CLIENT_PROTOCOL_FIXTURE_ONLY', productionHostRun=False, nativeLuaLoaded=False)
        actual(base, kind)
        for mutation in ('missing', 'duplicate', 'reordered', 'extra', 'count'):
            bad = copy.deepcopy(base)
            if mutation == 'missing': bad['passed'].pop()
            elif mutation == 'duplicate': bad['passed'][1] = bad['passed'][0]
            elif mutation == 'reordered': bad['passed'][0], bad['passed'][1] = bad['passed'][1], bad['passed'][0]
            elif mutation == 'extra': bad['passed'].append('unreviewed_test')
            else: bad['tests'] += 1
            rejects(kind + '_' + mutation, lambda b=bad, k=kind: actual(b, k))
    return {'status': 'PASS', 'negativeCases': len(names), 'rejected': names, 'frozenHostTests': 37, 'frozenClientTests': 21}

if __name__ == '__main__':
    require(sys.argv[1:] == ['--self-test'], 'Use --self-test')
    print(json.dumps(self_test(), indent=2))
