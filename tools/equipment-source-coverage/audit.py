"""Read-only source/config coverage, not runtime eligibility or original rule recovery."""
import argparse
import collections
import gzip
import hashlib
import io
import json
from pathlib import Path

MAX_EXPANDED = 64 * 1024 * 1024
FAMILIES = ('weapon', 'cloth', 'cap', 'shoe', 'ring')


def sha(data):
    return hashlib.sha256(data).hexdigest()


def require(ok, label):
    if not ok:
        raise ValueError(label)


def verified(data, size, digest, label):
    require(len(data) == size and sha(data) == digest, label)
    return data


def expand(data, size, digest):
    require(0 < size <= MAX_EXPANDED, 'expanded_budget')
    with gzip.GzipFile(fileobj=io.BytesIO(data)) as stream:
        raw = stream.read(size + 1)
    return verified(raw, size, digest, 'expanded_identity')


def key(cells):
    return '/'.join(cells[1:4])


def audit(root):
    resource = root / 'server-business/Online/CombatTestItems/Resources'
    config = root / 'config/item-configuration'
    manifest = json.loads((config / 'all-source-items.v1.parts.json').read_bytes())
    parts = []
    for i, part in enumerate(manifest['parts']):
        require(part['index'] == i and part['name'] == f'part-{i:03d}', 'part_order')
        require(0 < part['bytes'] <= 1024 * 1024, 'part_budget')
        parts.append(verified((config / 'chunks' / (part['name'] + '.bin')).read_bytes(),
                              part['bytes'], part['sha256'], 'part_identity'))
    packed = verified(b''.join(parts), manifest['compressedBytes'], manifest['compressedSha256'], 'compressed_identity')
    document = json.loads(expand(packed, manifest['expandedBytes'], manifest['expandedSha256']))
    tables = {t['sourcePath']: t for t in document['tables']}
    require(len(tables) == len(document['tables']), 'duplicate_table')
    directory = json.loads((resource / 'configured-equipment-directory.v1.json').read_bytes())
    selected = {}
    for i, chunk in enumerate(directory['chunks'], 1):
        require(chunk['resource'] == f'ConfiguredEquipment.Definitions.{i}', 'directory_chunk_order')
        raw = (resource / f'configured-equipment-definitions-{i}.v1.json').read_bytes()
        require(sha(raw) == chunk['sha256'], 'directory_chunk_identity')
        for entry in json.loads(raw)['entries']:
            k = '/'.join(str(entry[x]) for x in ('genre', 'detail', 'particular'))
            require(k not in selected, 'duplicate_directory_key')
            selected[k] = entry
    legacy = json.loads((resource / 'catalog.json').read_bytes())
    sources = {f['path'].removeprefix('original/'): f for f in legacy['files']}
    legacy_sets = {}
    legacy_entries = []
    for name in ('catalog.json', 'appearance-weapons.catalog.json', 'basic-source-weapons.catalog.json'):
        data = json.loads((resource / name).read_bytes())
        legacy_entries.extend(e for e in data['items'] if e['genre'] == 0)
        legacy_sets[name] = {'/'.join(str(e[x]) for x in ('genre', 'detail', 'particular')) for e in data['items'] if e['genre'] == 0}
    legacy_keys = set.union(*legacy_sets.values())
    results = []
    verified_rows = 0
    matched = set()
    for family in FAMILIES:
        path = f'settings/item/{family}.txt'
        table, origin = tables[path], sources[path]
        for column, title in ((14, '要求等级'), (15, '要求性别'), (16, '要求体型'), (17, '要求门派'), (23, '脚本文件'), (27, '流派需求')):
            require(table['columns'][column] == title, 'restriction_column_binding')
        original = verified((resource / 'original' / path).read_bytes(), origin['bytes'], origin['sha256'], 'original_table_identity')
        require(table['sha256'] == origin['sha256'] and table['gitBlob'] == origin['gitBlob'], 'canonical_table_provenance')
        git_blob = hashlib.sha1(f'blob {len(original)}\0'.encode() + original).hexdigest()
        require(git_blob == origin['gitBlob'], 'original_git_blob')
        raw_rows = original.split(b'\n')
        if raw_rows[-1] == b'':
            raw_rows.pop()
        raw_rows = [r.removesuffix(b'\r') for r in raw_rows]
        require(len(raw_rows) == len(table['rows']), 'row_count')
        rows = []
        for index, (raw, row) in enumerate(zip(raw_rows, table['rows']), 1):
            require(row['physicalLine'] == index and sha(raw) == row['rawRowSha256'], 'row_identity')
            cells = raw.decode(table['encoding'], errors='strict').split('\t')
            require(cells == row['cells'], 'canonical_cells')
            verified_rows += 1
            source_key = row['sourceKey']
            if source_key is None or source_key['genre'] != 0:
                continue
            require(len(cells) == len(table['columns']) == 30, 'equipment_row_shape')
            k = key(cells)
            require(k == '/'.join(str(source_key[x]) for x in ('genre', 'detail', 'particular')), 'source_key')
            if k in selected:
                entry = selected[k]
                require(entry['sourcePath'] == path and entry['physicalLine'] == index and entry['sourceSha256'] == origin['sha256'] and entry['rawRowSha256'] == sha(raw) and entry['sourceCells'] == cells, 'selected_source_binding')
                matched.add(k)
            for entry in legacy_entries:
                if entry['file'] == family + '.txt' and entry['line'] == index:
                    require(entry['sourceCells'] == cells and entry['sourceSha256'] == origin['sha256'] and '/'.join(str(entry[x]) for x in ('genre', 'detail', 'particular')) == k, 'legacy_source_binding')
            fields = {name: cells[column] for name, column in (('gender', 15), ('body', 16), ('faction', 17), ('school', 27), ('script', 23))}
            rows.append({'key': k, 'physicalLine': index, 'name': cells[0], 'requiredLevelRaw': cells[14], 'fields': fields,
                         'inConfiguredDirectory': k in selected, 'inLegacySelections': k in legacy_keys, 'rawRowSha256': sha(raw)})
        frequencies = collections.Counter(r['key'] for r in rows)
        omitted = [r for r in rows if not r['inConfiguredDirectory'] and not r['inLegacySelections']]
        empty = [r for r in omitted if not any(r['fields'].values())]
        results.append({'family': family, 'sourcePath': path, 'sourceUrl': origin['sourceUrl'], 'sha256': origin['sha256'], 'gitBlob': git_blob,
                        'sourceEquipmentRows': len(rows), 'duplicateKeyCount': sum(v > 1 for v in frequencies.values()),
                        'configuredDirectoryRows': sum(r['inConfiguredDirectory'] for r in rows),
                        'legacySelectionRows': sum(r['inLegacySelections'] for r in rows),
                        'outsideBothSelections': len(omitted), 'outsideBothWithFiveEmptyFields': len(empty),
                        'outsideBothNonemptyFieldCounts': {field: sum(bool(r['fields'][field]) for r in omitted) for field in ('gender', 'body', 'faction', 'school', 'script')},
                        'firstFiveOutsideSelectionsWithEmptyFields': empty[:5]})
    require(matched == set(selected), 'directory_closure')
    return {'schema': 'equipment-source-selection-coverage-v1', 'canonicalSourceCommit': document['commit'],
            'canonicalExpandedSha256': manifest['expandedSha256'], 'verifiedPhysicalRows': verified_rows,
            'configuredDirectoryDefinitions': len(selected), 'legacySelectionUniqueEquipmentKeys': len(legacy_keys),
            'authority': 'read-only-source-coverage-not-runtime-admission',
            'emptyFieldMeaning': 'Only literal empty source cells; not evidence of unrestricted original behavior or permission to grant/equip.',
            'families': results}


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('root', type=Path)
    args = parser.parse_args()
    print(json.dumps(audit(args.root.resolve()), ensure_ascii=False, indent=2))
