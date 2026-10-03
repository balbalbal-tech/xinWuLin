#!/usr/bin/env python3
"""Export exact initial-item icon/atlas joins without changing existing runtime data.

Reads three validated worlddb tables and source Unity atlas/material/PNG metadata.
Does not modify/crop image pixels, execute uploaded code, or embed the full tables.
"""
from __future__ import annotations
import argparse
from pathlib import Path
import re
import struct
from decode_unity_worlddb import DecodeError, Schemas, SOURCE_COMMIT, decode_table, indexed_blocks, sha256, write_json

SPRITE_FIELDS = ('x', 'y', 'width', 'height', 'borderLeft', 'borderRight', 'borderTop',
                 'borderBottom', 'paddingLeft', 'paddingRight', 'paddingTop', 'paddingBottom')


def parse_atlas_sprites(source: str):
    if '\n  mSprites:' not in source:
        return {}
    sprites = {}
    for match in re.finditer(r'(?m)^  - name: (.+)\n((?:    \w+: [^\n]*\n?)+)', source):
        name = match[1].strip()
        values = dict(re.findall(r'(?m)^    (\w+): (-?\d+)\s*$', match[2]))
        if set(values) != set(SPRITE_FIELDS):
            raise DecodeError(f'{name}: incomplete or unsupported atlas sprite fields')
        if name in sprites:
            raise DecodeError(f'Duplicate sprite in atlas: {name}')
        sprites[name] = {'name': name, **{field: int(values[field]) for field in SPRITE_FIELDS}}
    return sprites


def sprite_layout(sprite, texture_width, texture_height):
    if any(sprite[field] < 0 for field in SPRITE_FIELDS):
        raise DecodeError(f"{sprite['name']}: negative atlas sprite dimensions")
    x, y, width, height = [sprite[field] for field in ('x', 'y', 'width', 'height')]
    if not width or not height or x + width > texture_width or y + height > texture_height:
        raise DecodeError(f"{sprite['name']}: atlas rectangle exceeds texture bounds")
    if sprite['borderLeft'] + sprite['borderRight'] > width or sprite['borderTop'] + sprite['borderBottom'] > height:
        raise DecodeError(f"{sprite['name']}: invalid sprite borders")
    return {'rect': [x, y, width, height],
            'padding': {'left': sprite['paddingLeft'], 'top': sprite['paddingTop'],
                        'right': sprite['paddingRight'], 'bottom': sprite['paddingBottom']},
            'logicalSize': {'width': width + sprite['paddingLeft'] + sprite['paddingRight'],
                            'height': height + sprite['paddingTop'] + sprite['paddingBottom']}}


def guid_of(path: Path):
    match = re.search(r'(?m)^guid:\s*([a-f0-9]+)\s*$', path.read_text(encoding='utf-8-sig'))
    if not match:
        raise DecodeError(f'Missing source GUID: {path.name}')
    return match[1]


def index_guids(directory: Path, pattern):
    result = {}
    for meta in sorted(directory.glob(pattern)):
        guid = guid_of(meta)
        if guid in result:
            raise DecodeError(f'Duplicate source GUID {guid}')
        result[guid] = Path(str(meta)[:-5])
    return result


def source_record(path: Path, root: Path, guid: str):
    return {'source': str(path.relative_to(root)), 'guid': guid, 'sha256': sha256(path.read_bytes()),
            'metaSha256': sha256(Path(str(path) + '.meta').read_bytes())}


def export_icons(source_root: Path, worlddb: bytes):
    schemas = Schemas(source_root)
    wanted = ['auto_create_role', 'item_prototype', 'auto_resource_texture']
    blocks = {record['name']: record for record in indexed_blocks(worlddb)}
    tables, table_sources = {}, []
    for name in wanted:
        record, schema = blocks[name], schemas.tables[name]
        rows, validation = decode_table(record['data'], schema, schemas, name)
        tables[name] = rows
        table_sources.append({'name': name, 'source': schema.source, 'sourceSha256': schema.source_sha256,
                              'offset': record['offset'], 'storedBytes': record['length'],
                              'storedSha256': sha256(record['data']), **validation})
    item_ids = {identity for role in tables['auto_create_role'] for identity in role['item'] or []}
    items = {r['itemTypeID']: r for r in tables['item_prototype']}
    textures = {r['Id']: r for r in tables['auto_resource_texture']}
    sprite_names = set()
    for identity in item_ids:
        if identity not in items or items[identity]['itemIconId'] not in textures:
            raise DecodeError(f'Initial item {identity}: missing item/icon resource join')
        sprite_names.add(textures[items[identity]['itemIconId']]['strFile'])
    # UI_ atlas assets are original NGUI metadata; no replacement sprite is selected.
    atlas_matches = {name: [] for name in sprite_names}
    for prefab in sorted((source_root / 'Assets/Resources').glob('UI_*.prefab')):
        text = prefab.read_text(encoding='utf-8-sig')
        for name, sprite in parse_atlas_sprites(text).items():
            if name in atlas_matches:
                atlas_matches[name].append((prefab, text, sprite))
    materials = index_guids(source_root / 'Assets/Material', '*.mat.meta')
    images = index_guids(source_root / 'Assets/Texture2D', '*.png.meta')
    atlas_cache = {}
    records = []
    for identity in sorted(item_ids):
        item = items[identity]
        icon = textures[item['itemIconId']]
        matches = atlas_matches[icon['strFile']]
        if len(matches) != 1:
            raise DecodeError(f"Item {identity}: expected unique sprite {icon['strFile']}, found {len(matches)}")
        prefab, text, sprite = matches[0]
        if prefab not in atlas_cache:
            material_ref = re.search(r'(?m)^  material: \{fileID: \d+, guid: ([a-f0-9]+), type: \d+\}', text)
            if not material_ref or material_ref[1] not in materials:
                raise DecodeError(f'{prefab.name}: missing exact material GUID reference')
            material = materials[material_ref[1]]
            material_text = material.read_text(encoding='utf-8-sig')
            texture_ref = re.search(r'- _MainTex:\s*\n\s*m_Texture: \{fileID: \d+, guid: ([a-f0-9]+), type: \d+\}', material_text)
            if not texture_ref or texture_ref[1] not in images:
                raise DecodeError(f'{material.name}: missing exact PNG texture GUID reference')
            texture = images[texture_ref[1]]
            data = texture.read_bytes()
            if data[:8] != b'\x89PNG\r\n\x1a\n' or data[12:16] != b'IHDR':
                raise DecodeError(f'{texture.name}: invalid PNG header')
            width, height = struct.unpack('>II', data[16:24])
            atlas_cache[prefab] = {'name': prefab.stem,
                'prefab': source_record(prefab, source_root, guid_of(Path(str(prefab) + '.meta'))),
                'material': source_record(material, source_root, material_ref[1]),
                'texture': {**source_record(texture, source_root, texture_ref[1]), 'width': width, 'height': height}}
        atlas = atlas_cache[prefab]
        layout = sprite_layout(sprite, atlas['texture']['width'], atlas['texture']['height'])
        records.append({'itemTypeID': identity, 'itemIconId': item['itemIconId'], 'iconResource': icon,
                        'iconAtlas': {**atlas, 'sprite': sprite, **layout}})
    return {'formatVersion': 1,
            'provenance': {'sourceRepository': 'balbalbal-tech/jianxia2', 'sourceCommit': SOURCE_COMMIT,
                           'worlddbSha256': sha256(worlddb), 'sourceTables': table_sources},
            'scope': 'All distinct initial-inventory items referenced by native auto_create_role',
            'coordinateConvention': 'Source NGUI atlas sprite pixel coordinates; preserve explicit padding and logical size',
            'records': records}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source-root', type=Path, required=True)
    parser.add_argument('--worlddb', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    parser.add_argument('--report', type=Path, required=True)
    args = parser.parse_args()
    result = export_icons(args.source_root, args.worlddb.read_bytes())
    write_json(args.output, result)
    report = {'formatVersion': 1, 'sourceCommit': SOURCE_COMMIT,
              'worlddbSha256': result['provenance']['worlddbSha256'],
              'itemCount': len(result['records']),
              'distinctResourceCount': len({r['itemIconId'] for r in result['records']}),
              'atlases': sorted({r['iconAtlas']['name'] for r in result['records']}),
              'missingJoins': 0, 'ambiguousJoins': 0, 'rectBoundsFailures': 0,
              'output': {'name': args.output.name, 'bytes': args.output.stat().st_size,
                         'sha256': sha256(args.output.read_bytes())}}
    write_json(args.report, report)
    print(f"Validated {report['itemCount']} exact initial-item icon joins across {len(report['atlases'])} original atlases")


if __name__ == '__main__':
    main()
