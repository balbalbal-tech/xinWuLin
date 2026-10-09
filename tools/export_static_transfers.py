#!/usr/bin/env python3
"""Export inert static-transfer source records; never resolve a character model or run scripts.

Input: three schema-decoded original worlddb JSON arrays. Output preserves every
selected spawn/prototype/destination field. Source-byte digests are provenance,
not a client resource hash gate. This tool does not authorize a map transition.
"""
from __future__ import annotations
import argparse
import copy
import hashlib
import json
import math
from pathlib import Path

MAX_TABLE_BYTES = 8 * 1024 * 1024
MAX_ROWS = 10000
MAX_OBJECTS = 256
SPAWN_UINT = 'spawnId entry map_id map_type stageIndex trait'.split()
SPAWN_FLOAT = 'x y z o triggerRadius'.split()
SPAWN_FLAGS = 'isRespawn isPlaceholder'.split()
PROTO_UINT = ('sobjTypeId modelId minimapIconId minimapFontSize titleColor minRespawnTime maxRespawnTime '
              'teleportPointID teleportDelayTime lootSetID triggerSpellID triggerSpellLv triggerAnimTime sobjReqTrait delayEffective').split()
PROTO_FLOAT = 'modelScale interactiveBestDist triggerRadius'.split()
PROTO_FLAGS = ('isExclusiveTrigger isRemoveAfterTriggerDone isPlayerInteresting isCreatureInteresting isClientInvisible '
               'isShowUIAlways isShowMinimap isActivity is2DModel isHideName isCheckSpellLevel isTransfer').split()
SCRIPT_KINDS = 'spawn play trigger triggerReq'.split()
DEST_UINT = 'Id map_id map_type trait'.split()
DEST_FLOAT = 'x y z o r'.split()


def fail(message):
    raise ValueError(message)


def fields(value, names, label):
    if not isinstance(value, dict) or set(value) != set(names):
        fail(f'{label}: unexpected/missing fields')


def uint(value):
    if type(value) is not int or not 0 <= value <= 0xffffffff:
        fail('invalid uint')
    return value


def number(value):
    if type(value) not in (int, float) or not math.isfinite(value) or abs(value) > 1_000_000:
        fail('invalid finite bounded number')
    return value


def string(value):
    if value is not None and (not isinstance(value, str) or len(value) > 256 or any(ord(c) < 32 for c in value)):
        fail('invalid source text')


def sequence(value, validate):
    if value is not None:
        if not isinstance(value, list) or len(value) > 64:
            fail('invalid source sequence')
        for item in value:
            validate(item)


def flags(value, names):
    fields(value, names, 'flags')
    if any(type(item) is not bool for item in value.values()):
        fail('invalid flag')


def spawn(value):
    fields(value, SPAWN_UINT + SPAWN_FLOAT + ['flags'], 'spawn')
    for name in SPAWN_UINT: uint(value[name])
    for name in SPAWN_FLOAT: number(value[name])
    flags(value['flags'], SPAWN_FLAGS)
    if value['triggerRadius'] < 0: fail('negative spawn radius')


def prototype(value):
    extra = ['sobjFlags', 'modelSfx', 'sobjRemark', 'triggerCostItems', 'sobjReqQuestDoings']
    fields(value, PROTO_UINT + PROTO_FLOAT + extra + [kind + suffix for kind in SCRIPT_KINDS for suffix in ('ScriptIds', 'ScriptArgs')], 'prototype')
    for name in PROTO_UINT: uint(value[name])
    for name in PROTO_FLOAT: number(value[name])
    flags(value['sobjFlags'], PROTO_FLAGS)
    string(value['modelSfx']); string(value['sobjRemark'])
    if value['modelScale'] < 0 or value['interactiveBestDist'] < 0 or value['triggerRadius'] < 0: fail('invalid prototype geometry')
    def item(row):
        fields(row, ['itemId', 'itemNum'], 'cost item'); uint(row['itemId']); uint(row['itemNum'])
    sequence(value['triggerCostItems'], item)
    sequence(value['sobjReqQuestDoings'], uint)
    for kind in SCRIPT_KINDS:
        ids, args = value[kind + 'ScriptIds'], value[kind + 'ScriptArgs']
        sequence(ids, uint); sequence(args, string)
        if len(ids or []) != len(args or []): fail('script id/argument count mismatch')


def destination(value):
    fields(value, DEST_UINT + DEST_FLOAT + ['name'], 'destination')
    for name in DEST_UINT: uint(value[name])
    for name in DEST_FLOAT: number(value[name])
    string(value['name'])
    if value['r'] < 0: fail('negative destination radius')


def indexed(rows, key, validate):
    if not isinstance(rows, list) or len(rows) > MAX_ROWS: fail('table row budget')
    result = {}
    for row in rows:
        validate(row)
        identity = row[key]
        if identity == 0 or identity in result: fail(f'invalid/duplicate key {key}:{identity}')
        result[identity] = row
    return result


def export_tables(spawns, prototypes, destinations, input_evidence):
    source = indexed(spawns, 'spawnId', spawn)
    proto = indexed(prototypes, 'sobjTypeId', prototype)
    dest = indexed(destinations, 'Id', destination)
    objects = []
    for identity, row in sorted(source.items()):
        if (row['map_id'], row['map_type']) != (25, 1): continue
        if row['entry'] not in proto: fail('missing static prototype')
        model = proto[row['entry']]
        if not model['sobjFlags']['isTransfer']: continue
        if model['teleportPointID'] not in dest: fail('missing static destination')
        if not model['sobjRemark']: fail('missing static transfer remark')
        objects.append({'key': f"static:25:1:{identity}:{row['entry']}", 'spawn': copy.deepcopy(row),
                        'prototype': copy.deepcopy(model), 'destination': copy.deepcopy(dest[model['teleportPointID']])})
    if not 1 <= len(objects) <= MAX_OBJECTS: fail('static object budget')
    return {'formatVersion': 1, 'kind': 'static-transfer-source-catalogue',
            'scope': {'sourceMapId': 25, 'sourceMapType': 1, 'clientMapId': 10025, 'gsMapId': 100,
                      'bindingOrigin': 'new-presentation-binding'},
            'provenance': {'declaredSchemaRepository': 'balbalbal-tech/jian2Code',
                           'declaredSchemaCommit': '28a9d045635b830e32b03ef55364de13c1c4f6d8',
                           'inputTables': input_evidence},
            'presentation': {'mode': 'new-source-label-only', 'originalFx': 'unresolved',
                             'originalTriggerMode': 'unresolved', 'transferEnabled': False},
            'objects': objects}


def unique_object(pairs):
    result = {}
    for key, value in pairs:
        if key in result: fail('duplicate JSON property')
        result[key] = value
    return result


def load_table(path):
    if path.is_symlink() or not path.is_file() or not 0 < path.stat().st_size <= MAX_TABLE_BYTES:
        fail('invalid table path/size')
    with path.open('rb') as stream:
        data = stream.read(MAX_TABLE_BYTES + 1)
    if len(data) > MAX_TABLE_BYTES: fail('table byte budget')
    return json.loads(data, object_pairs_hook=unique_object,
                      parse_constant=lambda _: fail('non-finite JSON constant')), {'file': path.name, 'bytes': len(data), 'sha256': hashlib.sha256(data).hexdigest()}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--tables', required=True, type=Path, help='Directory of inert schema-decoded worlddb JSON arrays')
    parser.add_argument('--out', required=True, type=Path)
    args = parser.parse_args()
    loaded = [load_table(args.tables / name) for name in ('staticobject_spawn.json', 'sobj_prototype.json', 'teleport_point.json')]
    result = export_tables(*(row[0] for row in loaded), [row[1] for row in loaded])
    args.out.parent.mkdir(parents=True, exist_ok=True)
    args.out.write_text(json.dumps(result, ensure_ascii=False, indent=2, allow_nan=False) + '\n', encoding='utf-8')
    print(f'Exported {len(result["objects"])} source static transfers; transport and original FX remain disabled.')


if __name__ == '__main__':
    main()
