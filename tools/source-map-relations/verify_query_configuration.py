#!/usr/bin/env python3
"""Bounded source-catalog/index integrity checks, not gameplay regression."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import sys
from query_configuration import GS, UNITY, MapConfiguration, PINS, read_pinned


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--config-root', required=True, type=Path)
    args = parser.parse_args()
    catalog = MapConfiguration(args.config_root)
    source = [read_pinned(args.config_root, name) for name in PINS]
    maps, client, candidates = source
    expected = {
        'gs-map': {row['sourceGsMapId']: row for row in maps['maps']},
        'client-map': {row['clientMapId']: row for row in client['maps']},
        'scene': {row['originalScene']['sceneId']: row['originalScene'] for row in client['maps']},
        'teleport': {row['Id']: row for row in client['teleportPoints']},
    }
    counts = {}
    for namespace, rows in expected.items():
        revision = GS if namespace == 'gs-map' else UNITY
        for identity, row in rows.items():
            result = catalog.query(namespace, revision + ':' + str(identity))
            assert result['configuration'] == row
            assert result['runtimeActivation'] is False
            if namespace == 'client-map':
                assert result['teleportPoints'] == [r for r in client['teleportPoints'] if r['map_id'] == identity]
                assert result['zones'] == [r for r in client['zones'] if r['map_id'] == identity]
            elif namespace == 'scene':
                assert result['clientMapKeys'] == [UNITY + ':' + str(r['clientMapId']) for r in client['maps'] if r['originalMap']['sceneId'] == identity]
            elif namespace == 'gs-map':
                assert result['clientRelations'] is None
                assert result['blockedNameCandidate'] == next((r for r in candidates['candidates'] if r['sourceGsMapId'] == identity), None)
        counts[namespace] = len(rows)
        missing = max(rows) + 1
        assert catalog.query(namespace, revision + ':' + str(missing))['status'] == 'NotFoundInPinnedCatalog'
    for namespace, key in [('gs-map', '100'), ('gs-map', UNITY + ':100'),
                           ('client-map', GS + ':100'), ('scene', UNITY + ':01'),
                           ('teleport', UNITY + ':-1'), ('map', GS + ':100')]:
        try:
            catalog.query(namespace, key)
        except ValueError:
            pass
        else:
            raise AssertionError('ambiguous or invalid key accepted')
    key = GS + ':' + str(next(iter(expected['gs-map'])))
    detached = catalog.query('gs-map', key)
    detached['configuration'].clear()
    assert catalog.query('gs-map', key)['configuration']
    command = [sys.executable, str(Path(__file__).with_name('author_relations.py')),
               'query', '--config-root', str(args.config_root)]
    assert json.loads(subprocess.check_output(command)) == catalog.summary()
    print(json.dumps({'configurationIntegrity': 'PASS', 'queriedSourceKeys': counts,
                      'queryEntryPoint': 'author_relations.py query',
                      'files': [{'path': name, 'sha256': hashlib.sha256((args.config_root / name).read_bytes()).hexdigest()} for name in PINS],
                      'summary': catalog.summary(), 'gameplayTestsRun': False}, sort_keys=True))


if __name__ == '__main__':
    main()
