"""Strict reader for the portable fixed-region text input, consumed by compile.py."""
from pathlib import Path
import hashlib, json, re

def unique(pairs):
    result = {}
    for k,v in pairs:
        if k in result: raise ValueError('fixed_input_duplicate_json')
        result[k] = v
    return result

def read_input(path, source_revision, catalog_sha256):
    raw = path.read_bytes()
    if len(raw) > 2*1024*1024: raise ValueError('fixed_input_manifest_budget')
    doc = json.loads(raw, object_pairs_hook=unique)
    if doc.get('format') != 'NEW-GS-fixed-region-text-input-v1' or doc.get('schemaVersion') != 1: raise ValueError('fixed_input_format')
    provenance = doc['provenance']
    if provenance['sourceRevisionSha1'] != source_revision or provenance['mapCatalogSha256'] != catalog_sha256: raise ValueError('fixed_input_source_pin')
    seen = set(); total = 0
    def read_shards(group, prefix):
        nonlocal total
        rows = []
        for entry in doc[group]:
            name = entry['path']
            if not re.fullmatch(prefix+r'-[0-9]{4}\.json',name) or name in seen: raise ValueError('fixed_input_path')
            seen.add(name); file = path.parent/name
            if file.is_symlink(): raise ValueError('fixed_input_symlink')
            data = file.read_bytes(); total += len(data)
            if len(data) > 128*1024 or total > 128*1024*1024 or len(data) != entry['bytes'] or hashlib.sha256(data).hexdigest() != entry['sha256']: raise ValueError('fixed_input_shard')
            chunk = json.loads(data,object_pairs_hook=unique)
            if len(chunk) != entry['rows']: raise ValueError('fixed_input_rows')
            rows.extend(chunk)
        return rows
    maps = read_shards('mapShards','maps'); regions = read_shards('regionShards','regions')
    by_map = {}; by_stem = {}; regions_by_path = {}
    for row in regions:
        region = row['path']; stem = region.rsplit('\\v_',1)[0]
        metadata = {k:v for k,v in row.items() if k != 'record'}
        existing = regions_by_path.setdefault(region, {'metadata':metadata,'records':{}})
        if existing['metadata'] != metadata: raise ValueError('fixed_input_region_conflict')
        record = row['record']
        if record is not None:
            index = record['index']
            if row['source']['status'] != 'Resolved' or index in existing['records']: raise ValueError('fixed_input_record_conflict')
            existing['records'][index] = record
            by_stem.setdefault(stem,[]).append({'regionSource':row['source'],'record':record})
    for region in regions_by_path.values():
        meta = region['metadata']; records = region['records']; count = meta['decodedRecordCount']
        if meta['source']['status'] == 'Resolved':
            if type(count) is not int or count != len(records) or set(records) != set(range(count)): raise ValueError('fixed_input_region_count')
        elif count is not None or records: raise ValueError('fixed_input_unresolved_records')
    for row in maps:
        mid = row['gsMapId']
        if mid in by_map: raise ValueError('fixed_input_duplicate_map')
        records = by_stem.get('\\maps\\'+row['sourceStem'],[])
        if len(records) != row['fixedRecords']: raise ValueError('fixed_input_map_count')
        by_map[mid] = {'summary':row,'records':records}
    if len(by_map) != doc['coverage']['maps'] or len(regions_by_path) != doc['coverage']['uniqueRegions']: raise ValueError('fixed_input_coverage')
    return by_map, {'manifestSha256':hashlib.sha256(raw).hexdigest(),'provenance':provenance,'coverage':doc['coverage']}
