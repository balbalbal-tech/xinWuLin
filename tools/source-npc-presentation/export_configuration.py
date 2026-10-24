#!/usr/bin/env python3
"""Import the frozen complete GS template inventory into display-only authoring data.

No GS package is decoded here. Original template rows belong to the source-monster
inventory. This exporter preserves its row identities and raw model-reference
cells, keeps every Unity source mapping null, and names an explicit NEW fallback.
It does not enable a runtime map, roster, task contact, shop, AI or combat.
"""
from __future__ import annotations
import argparse
import collections
import hashlib
import json
import re
from pathlib import Path

PROFILE = 'NEW-all-source-npc-presentation-authoring-v1'
FALLBACK = 'NEW-generic-source-npc-placeholder-v1'
SEMANTICS = 'NEW-display-only-placeholder-not-original-source-mapping'
HEX64 = re.compile(r'^[0-9a-f]{64}$')

def sha(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()

def unique(pairs):
    out, seen = {}, set()
    for key, value in pairs:
        if key.casefold() in seen:
            raise ValueError('duplicate JSON property')
        seen.add(key.casefold()); out[key] = value
    return out

def read(path: Path, budget: int) -> bytes:
    if path.is_symlink() or not path.is_file():
        raise ValueError('input must be an ordinary file')
    if not 0 < path.stat().st_size <= budget:
        raise ValueError('input budget')
    data = path.read_bytes()
    if not 0 < len(data) <= budget:
        raise ValueError('input changed or exceeds budget')
    return data

def load(data: bytes):
    return json.loads(data.decode('utf-8'), object_pairs_hook=unique,
                      parse_constant=lambda _: (_ for _ in ()).throw(ValueError('non-finite JSON')))

def native_hash(raw: bytes) -> int:
    if not raw:
        return 0
    if len(raw) > 256 or b'\0' in raw:
        raise ValueError('unsupported raw name capacity')
    h = 0
    for i, value in enumerate(raw):
        if 65 <= value <= 90:
            value += 32
        signed = value if value < 128 else value - 256
        h = (h + (i + 1) * signed) & 0xffffffff
        if h >= 0x8000000b:
            h -= 0x8000000b
        h = (-17 * h) & 0xffffffff
    return h ^ 0x12345678

def export(args):
    manifest_bytes = read(args.templates_manifest, 1024 * 1024)
    if not HEX64.fullmatch(args.templates_manifest_sha256) or sha(manifest_bytes) != args.templates_manifest_sha256:
        raise ValueError('template manifest pin')
    manifest = load(manifest_bytes)
    if set(manifest) != {'files'} or not 1 <= len(manifest['files']) <= 100:
        raise ValueError('template manifest shape')
    root = args.templates_root.resolve(strict=True)
    revision = table_hash = headers = None
    rows, inputs = [], []
    for ordinal, entry in enumerate(manifest['files']):
        relative = f'config/source-monster-authoring/templates-{ordinal:03}.json'
        if set(entry) != {'path', 'sha256', 'bytes'} or entry['path'] != relative:
            raise ValueError('template manifest path/order')
        path = root / relative
        if path.resolve(strict=True).parent != (root / 'config/source-monster-authoring').resolve(strict=True):
            raise ValueError('template path escape')
        data = read(path, 1024 * 1024)
        if sha(data) != entry['sha256'] or len(data) != entry['bytes']:
            raise ValueError('template shard pin')
        shard = load(data)
        if shard.get('schemaVersion') != 1 or shard.get('kind') != 'NEW-source-monster-template-authoring':
            raise ValueError('template shard schema')
        if revision is None:
            revision, table_hash, headers = shard['sourceRevisionSha1'], shard['sourceTableSha256'], shard['headers']
        if (shard['sourceRevisionSha1'], shard['sourceTableSha256'], shard['headers']) != (revision, table_hash, headers):
            raise ValueError('mixed source table/revision/header')
        if len(headers) != 54 or headers[0] != '模板名字' or headers[10] != 'NpcResType' or headers[11] != '武器资源名称':
            raise ValueError('source presentation columns')
        source_rows = shard['templates']
        if not 1 <= len(source_rows) <= 128:
            raise ValueError('template shard row budget')
        inputs.append({'path': path.name, 'sha256': sha(data), 'rows': len(source_rows)})
        for source in source_rows:
            cells = source['sourceCells']
            raw_name = bytes.fromhex(source['rawNameGbkHex'])
            line, row_hash = source['physicalLine'], source['rawRowSha256']
            if len(cells) != 54 or source['rawTemplateName'] != cells[0] or cells[0].encode('gbk', 'strict') != raw_name:
                raise ValueError('source name/column identity')
            raw_row = '\t'.join(cells).encode('gbk', 'strict')
            if line != len(rows) + 2 or sha(raw_row) != row_hash or source['templateKey'] != f'npcs:{table_hash}:{line}:{row_hash}':
                raise ValueError('source row identity')
            if source['nativeLookupHash'] != native_hash(raw_name):
                raise ValueError('recovered source name hash')
            rows.append({'sourceRowId': source['templateKey'], 'physicalLine': line, 'rawRowSha256': row_hash,
                         'originalTemplateName': cells[0], 'rawNameGbkHex': raw_name.hex(),
                         'nativeLookupHash': source['nativeLookupHash'], 'originalNpcResType': cells[10],
                         'originalWeaponResource': cells[11], 'lookupState': '', 'sourceModelMapping': None,
                         'fallbackPolicyId': FALLBACK})
    if not 1 <= len(rows) <= 10000:
        raise ValueError('complete row budget')
    names = collections.Counter(row['originalTemplateName'] for row in rows)
    hashes = collections.Counter(row['nativeLookupHash'] for row in rows)
    for row in rows:
        size = len(row['rawNameGbkHex']) // 2
        row['lookupState'] = ('EmptySourceName' if size == 0 else 'OverlongSourceName' if size > 63 else
                              'AmbiguousSourceName' if names[row['originalTemplateName']] > 1 else
                              'AmbiguousLookupHash' if hashes[row['nativeLookupHash']] > 1 else 'UniqueSourceName')
    evidence_bytes = read(args.fallback_evidence, 4 * 1024 * 1024)
    if not HEX64.fullmatch(args.fallback_evidence_sha256) or sha(evidence_bytes) != args.fallback_evidence_sha256:
        raise ValueError('fallback evidence pin')
    evidence = load(evidence_bytes)
    descriptors = [d for d in evidence['clientDescriptors'] if d['descriptorId'] == args.fallback_descriptor]
    if len(descriptors) != 1:
        raise ValueError('fallback descriptor must be unique in exact evidence')
    descriptor = descriptors[0]
    if descriptor['presentationKind'] != 'FixedIdleOnly' or descriptor['animations'] != ['idle']:
        raise ValueError('fallback is an idle-only display, not gameplay')
    fallback = {'policyId': FALLBACK, 'evidenceSha256': sha(evidence_bytes), 'evidenceDescriptorId': descriptor['descriptorId'],
                **{key: descriptor[key] for key in ['resourceName', 'scene', 'sceneGitBlob', 'bufferPath', 'bufferGitBlob',
                                                   'bufferByteLength', 'texturePath', 'textureGitBlob', 'modelScale']},
                'animation': 'idle', 'semantics': SEMANTICS}
    result = {'schemaVersion': 1, 'profile': PROFILE, 'runtimeActivationSupported': False,
              'source': {'repository': 'balbalbal-tech/gs', 'revisionSha1': revision, 'tablePath': 'settings/npcs.txt',
                         'tableSha256': table_hash, 'inventoryManifestSha256': sha(manifest_bytes), 'physicalDataRows': len(rows)},
              'inputs': inputs, 'fallback': fallback, 'rows': rows}
    def encoded(value):
        return (json.dumps(value, ensure_ascii=False, indent=2, allow_nan=False) + '\n').encode('utf-8')
    chunks = []
    args.output.mkdir(parents=True, exist_ok=True)
    for offset in range(0, len(rows), 128):
        selected = rows[offset:offset + 128]
        name = f'presentation-{len(chunks):03}.json'
        data = encoded({'schemaVersion': 1, 'profile': PROFILE, 'sourceTableSha256': table_hash, 'rows': selected})
        if len(data) > 200 * 1024:
            raise ValueError('presentation chunk exceeds 200 KiB')
        (args.output / name).write_bytes(data)
        chunks.append({'path': name, 'sha256': sha(data), 'bytes': len(data), 'rows': len(selected), 'firstPhysicalLine': offset + 2})
    del result['rows']
    result['chunks'] = chunks
    data = encoded(result)
    if len(data) > 65536:
        raise ValueError('presentation manifest budget')
    (args.output / 'manifest.json').write_bytes(data)
    receipt = {'kind': 'schema-and-integrity-only', 'manifestSha256': sha(data), 'manifestBytes': len(data),
               'maximumChunkBytes': max(item['bytes'] for item in chunks), 'presentationChunks': len(chunks),
               'sourceRevisionSha1': revision, 'sourceTableSha256': table_hash, 'inputManifestSha256': sha(manifest_bytes),
               'sourceRows': len(rows), 'sourceShards': len(inputs), 'nonemptySourceNameRows': sum(bool(r['originalTemplateName']) for r in rows),
               'uniqueNonemptyNames': len({r['originalTemplateName'] for r in rows if r['originalTemplateName']}),
               'lookupStates': dict(sorted(collections.Counter(r['lookupState'] for r in rows).items())),
               'nullSourceModelMappings': sum(r['sourceModelMapping'] is None for r in rows),
               'explicitNewFallbackRows': len(rows), 'runtimeEnabledMaps': 0, 'functionalTestsRun': False}
    if args.receipt:
        args.receipt.parent.mkdir(parents=True, exist_ok=True)
        args.receipt.write_text(json.dumps(receipt, ensure_ascii=False, indent=2) + '\n')
    print(json.dumps(receipt, ensure_ascii=False))

if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--templates-root', type=Path, required=True)
    parser.add_argument('--templates-manifest', type=Path, required=True)
    parser.add_argument('--templates-manifest-sha256', required=True)
    parser.add_argument('--fallback-evidence', type=Path, required=True)
    parser.add_argument('--fallback-evidence-sha256', required=True)
    parser.add_argument('--fallback-descriptor', required=True)
    parser.add_argument('--output', type=Path, required=True)
    parser.add_argument('--receipt', type=Path)
    export(parser.parse_args())
