"""Add the optional source-population reference to a fresh schema-2 launch file."""
from pathlib import Path
import argparse, hashlib, json, re

def unique(pairs):
    result = {}
    for key, value in pairs:
        if key in result: raise ValueError('duplicate JSON property: ' + key)
        result[key] = value
    return result

def prepare(original_path, manifest_path, output_path, expected_plan_sha256=None):
    original = json.loads(original_path.read_bytes(), object_pairs_hook=unique)
    if original.get('version') != 1 or original.get('profile') != 'NEW-GS105-source-display-v1' or original.get('launchSchemaVersion') != 2:
        raise ValueError('expected existing source-world launch schema 2')
    if 'populationCatalog' in original: raise ValueError('population reference already present; no silent replacement')
    manifest_path = manifest_path.resolve()
    raw = manifest_path.read_bytes(); manifest = json.loads(raw, object_pairs_hook=unique)
    v2 = manifest.get('schemaVersion') == 2 and manifest.get('format') == 'NEW-source-population-text-shards-v2'
    if v2:
        from map_fragments import read_v2
        read_v2(manifest_path)
    elif manifest.get('format') != 'NEW-source-population-text-shards-v1': raise ValueError('unexpected population format')
    if manifest['metadata']['runtimeBindingConfigurationSha256'] != original['runtimeMapBinding']['configurationSha256']:
        raise ValueError('population catalog was compiled for a different runtime binding')
    seen = set()
    for group in ['mapShards', 'templateShards']:
        for row in manifest[group]:
            name = row['path']
            if not re.fullmatch(r'(maps|templates)-[0-9]{3}\.json', name) or name in seen: raise ValueError('shard path')
            seen.add(name)
            data = (manifest_path.parent / name).read_bytes()
            if len(data) != row['bytes'] or hashlib.sha256(data).hexdigest() != row['sha256']: raise ValueError('shard bytes: ' + name)
    result = {**original, 'populationCatalog': {'configurationPath': str(manifest_path), 'configurationSha256': hashlib.sha256(raw).hexdigest()}}
    if expected_plan_sha256 is not None:
        if not re.fullmatch('[0-9a-f]{64}', expected_plan_sha256): raise ValueError('expected plan SHA256')
        result['expectedPlanSha256'] = expected_plan_sha256
    with output_path.open('x', encoding='utf-8') as output: json.dump(result, output, ensure_ascii=False, indent=2); output.write('\n')
    return result

if __name__ == '__main__':
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--original', required=True, type=Path)
    p.add_argument('--catalog', required=True, type=Path)
    p.add_argument('--output', required=True, type=Path)
    p.add_argument('--expected-plan-sha256', help='Explicitly reviewed plan identity for changed NEW gameplay counts')
    a = p.parse_args(); prepare(a.original, a.catalog, a.output, a.expected_plan_sha256)
    print('Created a new launch file with the verified population catalog reference. No game was started.')
