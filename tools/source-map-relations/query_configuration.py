#!/usr/bin/env python3
"""Read-only, pinned GS/client map configuration queries. Never runtime admission."""
import argparse
import copy
import gzip
import hashlib
import io
import json
from pathlib import Path

GS = '5988037fa7f800370581c30c23d3b12a37655a9c'
UNITY = '10997606fbcb870f23762487239e6a5fa9f7db72'
PINS = {
    'source-map-authoring/maps.v1.json.gz': 'cfe12c12aaf22273f53cfca03dc042b0bfaa38b4f0d9ad18364e5cef4e2c94da',
    'source-map-relations/client-relations.v1.json.gz': 'fc05e8f280a6c97af02b2b0568c57af263b61db5bc7be4d49a0bd5376d758405',
    'source-map-relations/blocked-candidates.v1.json.gz': '06144c64d78d6c66c5e9e7eddc6f3263e1414dc59071c4da932c247d97bdbb8e',
}
MAX_GZIP = 2 * 1024 * 1024
MAX_JSON = 16 * 1024 * 1024


def unique(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError('duplicate_json_property')
        result[key] = value
    return result


def read_pinned(root, relative):
    # Caller-owned offline configuration path, not a secure runtime filesystem boundary.
    with (Path(root) / relative).open('rb') as stream:
        data = stream.read(MAX_GZIP + 1)
    if not data or len(data) > MAX_GZIP:
        raise ValueError('compressed_configuration_budget')
    if hashlib.sha256(data).hexdigest() != PINS[relative]:
        raise ValueError('configuration_pin_mismatch: ' + relative)
    with gzip.GzipFile(fileobj=io.BytesIO(data)) as stream:
        raw = stream.read(MAX_JSON + 1)
    if len(raw) > MAX_JSON:
        raise ValueError('decoded_configuration_budget')
    return json.loads(raw, object_pairs_hook=unique,
                      parse_constant=lambda _: (_ for _ in ()).throw(ValueError('non_finite_json')))


def index(rows, field):
    result = {}
    for row in rows:
        key = row[field]
        if type(key) is not int or key in result:
            raise ValueError('duplicate_or_invalid_source_identity: ' + field)
        result[key] = row
    return result


def source_id(key, revision):
    prefix, separator, number = key.partition(':')
    if prefix != revision or separator != ':' or not number.isascii() or not number.isdecimal():
        raise ValueError('expected_full_source_revision_and_decimal_id')
    if str(int(number)) != number:
        raise ValueError('noncanonical_source_key')
    return int(number)


class MapConfiguration:
    """Pinned snapshot with detached results; source namespaces are always explicit."""
    def __init__(self, configuration_root):
        maps, client, candidates = [read_pinned(configuration_root, p) for p in PINS]
        if (maps['sourceRevisionSha1'] != GS or client['unityRevisionSha1'] != UNITY
                or candidates['gsCatalogSha256'] != PINS['source-map-authoring/maps.v1.json.gz']):
            raise ValueError('source_revision_mismatch')
        if any(x['runtimeActivation'] is not False for x in (maps, client, candidates)):
            raise ValueError('runtime_activation_not_allowed')
        self._gs = index(maps['maps'], 'sourceGsMapId')
        self._clients = index(client['maps'], 'clientMapId')
        self._teleports = index(client['teleportPoints'], 'Id')
        self._zones = index(client['zones'], 'Id')
        self._candidates = index(candidates['candidates'], 'sourceGsMapId')
        self._scenes = {}
        for row in self._clients.values():
            scene = row['originalScene']
            sid = row['originalMap']['sceneId']
            if sid != scene['sceneId'] or row['resourceAddress'] != scene['strSceneFile']:
                raise ValueError('scene_relation_mismatch')
            if sid in self._scenes and self._scenes[sid] != scene:
                raise ValueError('conflicting_scene_identity')
            self._scenes[sid] = scene
        for row in list(self._teleports.values()) + list(self._zones.values()):
            if row['map_id'] not in self._clients:
                raise ValueError('unresolved_original_client_map_key')
        for mid, row in self._gs.items():
            if row['key'] != GS + ':' + str(mid):
                raise ValueError('source_map_key_mismatch')
        for mid, candidate in self._candidates.items():
            if (mid not in self._gs or candidate['sourceMapKey'] != self._gs[mid]['key']
                    or candidate['admitted'] is not False
                    or any(cid not in self._clients for cid in candidate['candidateClientMapIds'])):
                raise ValueError('blocked_candidate_relation_mismatch')

    def summary(self):
        bindings = sum(row['clientBinding'] is not None for row in self._gs.values())
        return {'gsMaps': len(self._gs), 'selectedServer1': sum(row['selectedByServer1'] for row in self._gs.values()),
                'clientMaps': len(self._clients), 'scenes': len(self._scenes),
                'teleportPoints': len(self._teleports), 'zones': len(self._zones),
                'explicitNewBindings': bindings, 'unknownClientBindings': len(self._gs) - bindings,
                'nameOnlyCandidates': len(self._candidates), 'newAdmittedMappings': 0,
                'runtimeActivation': False, 'functionalTestsRun': False}

    def query(self, namespace, key):
        if namespace not in ('gs-map', 'client-map', 'scene', 'teleport'):
            raise ValueError('unknown_source_namespace')
        identity = source_id(key, GS if namespace == 'gs-map' else UNITY)
        result = {'namespace': namespace, 'key': key, 'runtimeActivation': False,
                  'gsForeignKeyProven': False, 'nativeProjection': None,
                  'physicalSceneAssetVerified': False}
        rows = {'gs-map': self._gs, 'client-map': self._clients,
                'scene': self._scenes, 'teleport': self._teleports}[namespace]
        if identity not in rows:
            return {**result, 'status': 'NotFoundInPinnedCatalog', 'configuration': None}
        result.update(status='Configured', configuration=rows[identity])
        if namespace == 'gs-map':
            row = rows[identity]
            result['blockedNameCandidate'] = self._candidates.get(identity)
            result['bindingStatus'] = ('UnknownClientAssociation' if row['clientBinding'] is None
                                       else 'ExplicitNewSemanticAssociationNotOriginalForeignKey')
            result['unresolved'] = [row['readiness']]
            # A name-only candidate or NEW binding does not authorize a cross-version join.
            result['clientRelations'] = None
        elif namespace == 'client-map':
            result['teleportPoints'] = [row for row in self._teleports.values() if row['map_id'] == identity]
            result['zones'] = [row for row in self._zones.values() if row['map_id'] == identity]
            result['sceneKey'] = UNITY + ':' + str(rows[identity]['originalMap']['sceneId'])
            result['unresolved'] = ['GSForeignKey', 'NativeProjection', 'PhysicalSceneAssetClosure', 'RuntimeAdmission']
        elif namespace == 'scene':
            result['clientMapKeys'] = [UNITY + ':' + str(mid) for mid, row in self._clients.items()
                                       if row['originalMap']['sceneId'] == identity]
            result['unresolved'] = ['PhysicalSceneAssetClosure', 'NativeProjection', 'RuntimeAdmission']
        else:
            result['clientMapKey'] = UNITY + ':' + str(rows[identity]['map_id'])
            result['unresolved'] = ['GSTransferRelation', 'NativeCoordinates', 'FreshEntryPolicy', 'RuntimeAdmission']
            result['coordinateNamespace'] = 'OriginalUnityClientTableNotGSNative'
        return copy.deepcopy(result)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--config-root', required=True, type=Path)
    parser.add_argument('--namespace', choices=['gs-map', 'client-map', 'scene', 'teleport'])
    parser.add_argument('--key')
    args = parser.parse_args()
    if (args.namespace is None) != (args.key is None):
        parser.error('--namespace and --key must be supplied together')
    try:
        catalog = MapConfiguration(args.config_root)
        result = catalog.summary() if args.namespace is None else catalog.query(args.namespace, args.key)
    except (OSError, ValueError, KeyError) as error:
        parser.exit(2, 'configuration query rejected: ' + str(error) + '\n')
    print(json.dumps(result, ensure_ascii=False, sort_keys=True, allow_nan=False))


if __name__ == '__main__':
    main()
