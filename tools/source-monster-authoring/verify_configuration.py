#!/usr/bin/env python3
"""NEW read-only strict import and referential-integrity check. Never activates a map."""
import argparse, hashlib, json, pathlib, gzip, io

def unique(pairs):
    result = {}
    for key, value in pairs:
        if key in result: raise ValueError('duplicate_json_key:' + key)
        result[key] = value
    return result

def load(path):
    if path.is_symlink() or not path.is_file() or path.stat().st_size > 32 * 1024 * 1024:
        raise ValueError('configuration_file_budget_or_type')
    data = path.read_bytes()
    if path.name.endswith('.gz'):
        with gzip.GzipFile(fileobj=io.BytesIO(data), mode='rb') as stream:
            data = stream.read(32 * 1024 * 1024 + 1)
        if len(data) > 32 * 1024 * 1024: raise ValueError('configuration_decompressed_budget')
    return json.loads(data.decode('utf-8'), object_pairs_hook=unique)

def import_configuration(root):
    root = pathlib.Path(root).resolve()
    manifest = load(root / 'manifest.json')
    if manifest['schemaVersion'] != 1: raise ValueError('manifest_schema')
    documents = {}
    for entry in manifest['files']:
        name = entry['path']
        if pathlib.PurePosixPath(name).name != name or name in documents: raise ValueError('manifest_path_or_duplicate')
        data = (root / name).read_bytes()
        if len(data) != entry['bytes'] or hashlib.sha256(data).hexdigest() != entry['sha256']: raise ValueError('manifest_pin:' + name)
        if name.endswith('.gz'):
            if entry.get('codec') != 'gzip' or not 0 < entry.get('decodedBytes', 0) <= 32 * 1024 * 1024: raise ValueError('codec_or_decoded_budget')
            with gzip.GzipFile(fileobj=io.BytesIO(data), mode='rb') as stream:
                decoded = stream.read(entry['decodedBytes'] + 1)
            if len(decoded) != entry['decodedBytes'] or hashlib.sha256(decoded).hexdigest() != entry['decodedSha256']: raise ValueError('decoded_pin')
        doc = load(root / name)
        if doc['schemaVersion'] != 1 or doc['sourceRevisionSha1'] != manifest['sourceRevisionSha1']: raise ValueError('document_identity')
        documents[name] = doc
    if set(p.name for p in root.glob('*.json*')) != set(documents) | {'manifest.json'}: raise ValueError('unlisted_configuration_file')
    templates = {}
    maps = {}
    for name, doc in documents.items():
        if name.startswith('templates-'):
            if len(doc['headers']) != 54: raise ValueError('template_headers')
            for row in doc['templates']:
                key = row['templateKey']
                expected = f"npcs:{doc['sourceTableSha256']}:{row['physicalLine']}:{row['rawRowSha256']}"
                raw = '\t'.join(row['sourceCells']).encode('gbk')
                if key != expected or key in templates or len(row['sourceCells']) != 54: raise ValueError('template_identity')
                if hashlib.sha256(raw).hexdigest() != row['rawRowSha256'] or row['rawTemplateName'] != row['sourceCells'][0]: raise ValueError('template_row_pin')
                if bytes.fromhex(row['rawNameGbkHex']) != row['rawTemplateName'].encode('gbk'): raise ValueError('template_raw_name')
                if row['runtimeEnabled'] or row['clientModel'] is not None: raise ValueError('template_activation')
                templates[key] = row
        elif name.startswith('placements-'):
            for item in doc['maps']:
                key = item['sourceGsMapId']
                if key in maps or item['runtimeEnabled']: raise ValueError('map_identity_or_activation')
                maps[key] = item
    dynamic = anchors = fixed = 0
    origins = set()
    def reference(row):
        t = row['template']
        if any(key not in templates for key in t['candidateTemplateKeys']): raise ValueError('template_reference')
        selected = t['selectedTemplateKey']
        if selected is not None and (t['resolution'] != 'Unique' or t['candidateTemplateKeys'] != [selected]): raise ValueError('template_resolution')
        origin = row['originKey']
        # Distinct map IDs share source aliases; each retains a separate stable origin key.
        if origin in origins: raise ValueError('duplicate_origin')
        origins.add(origin)
        if row['runtimeEnabled'] or row['coordinateSpace'] != 'GS-native-source-integer': raise ValueError('placement_activation')
    for item in maps.values():
        if item.get('status') == 'BLOCKED_STRICT_SOURCE_PARSE':
            if not item.get('reason'): raise ValueError('missing_blocker')
            continue
        for row in item['dynamicRecords']:
            reference(row); dynamic += 1
            for point in row['nativeCandidateAnchors']:
                if type(point['x']) is not int or type(point['y']) is not int: raise ValueError('native_point')
                anchors += 1
        for region in item['regions']:
            for row in region['fixedNpcs']:
                reference(row); fixed += 1
                if type(row['nativeX']) is not int or type(row['nativeY']) is not int: raise ValueError('fixed_native_point')
    coverage = documents.get('coverage.json', documents.get('coverage.json.gz'))
    if coverage is None: raise ValueError('missing_coverage')
    if set(maps) != {m['sourceGsMapId'] for m in coverage['maps']} or len(maps) != coverage['totalMaps']: raise ValueError('coverage_map_set')
    if (len(templates), dynamic, anchors, fixed) != tuple(coverage[k] for k in ('totalTemplateRows','dynamicRecords','nativeCandidateAnchors','fixedRecords')): raise ValueError('coverage_counts')
    return {'valid': True, 'maps': len(maps), 'templates': len(templates), 'dynamicRecords': dynamic, 'nativeCandidateAnchors': anchors, 'fixedRecords': fixed, 'runtimeEnabledMaps': 0}

if __name__ == '__main__':
    parser = argparse.ArgumentParser(); parser.add_argument('configuration_root'); args = parser.parse_args()
    print(json.dumps(import_configuration(args.configuration_root), indent=2))
