"""Compile pinned GS source facts for every map; never activate a world or invent bindings."""
from pathlib import Path
import argparse, collections, gzip, hashlib, json

REVISION = '5988037fa7f800370581c30c23d3b12a37655a9c'
CATALOG_COMMIT = '2dfd68d3f3bca035baff9d801ee1ea66f6d53f3a'
PINS = {
    'effective-map-catalog.json': '855188d2b61a589a285cfaacd7e800d10fdcd07a',
    'configured-dynamic-spawns.json.gz': 'ccf6cf7b8d7e54fb8795391c65f750c6112741d0',
    'all-dynamic-spawn-records.json.gz': 'bccabe7025d49b6c8ef01f5b770a695be84f7b7e',
    'source-npc-template-joins.json.gz': 'b11429dd46f49064d4a3744e65536d99be6d773b',
    'priority-fixed-npcs.json': 'af1792fa6a4c37815dff46fab146dafa654a8c44',
    'region-catalog.json.gz': '71bf3cda512ab872e812aac9e8f789326c2b5fed',
}
MAX_BYTES = 64 * 1024 * 1024

def unique(pairs):
    result = {}
    for key, value in pairs:
        if key in result: raise ValueError('duplicate_json_property:' + key)
        result[key] = value
    return result

def decode(raw):
    return json.loads(raw, object_pairs_hook=unique,
                      parse_constant=lambda x: (_ for _ in ()).throw(ValueError('nonfinite_json')))

def read_pinned(root, name, receipts):
    path = root / name
    if path.is_symlink(): raise ValueError('symlink_input:' + name)
    raw = path.read_bytes()
    if not 0 < len(raw) <= MAX_BYTES: raise ValueError('input_budget:' + name)
    blob = hashlib.sha1(b'blob ' + str(len(raw)).encode() + b'\0' + raw).hexdigest()
    if blob != PINS[name]: raise ValueError('input_blob:' + name)
    receipts.append({'name': name, 'gitBlob': blob, 'bytes': len(raw), 'sha256': hashlib.sha256(raw).hexdigest()})
    if name.endswith('.gz'):
        import io
        with gzip.GzipFile(fileobj=io.BytesIO(raw)) as stream: raw = stream.read(MAX_BYTES + 1)
        if len(raw) > MAX_BYTES: raise ValueError('decompression_budget:' + name)
    return decode(raw)

POLICY_ID = 'NEW-source-population-attempt-overrides-v1'

def apply_runtime_policies(catalog, policies):
    if policies.get('policyId') != POLICY_ID: raise ValueError('runtime_policy_version')
    maps = {m['gsMapId']: m for m in catalog['maps']}
    seen = set()
    for row in policies['maps']:
        mid = row['gsMapId']
        if type(mid) is not int or mid not in maps or mid in seen: raise ValueError('runtime_policy_map')
        seen.add(mid); known = {d['iniSort'] for d in maps[mid]['dynamicDeclarations']}; entries = []; sorts = set()
        for entry in row['initialAttemptOverrides']:
            index = entry['iniSort']; count = entry['requestedAttempts']; reason = entry['reason']
            if type(index) is not int or index not in known or index in sorts: raise ValueError('runtime_policy_sort')
            if type(count) is not int or not 0 <= count <= 10000: raise ValueError('runtime_policy_count')
            if not isinstance(reason, str) or not reason.strip() or len(reason) > 512: raise ValueError('runtime_policy_reason')
            sorts.add(index); entries.append({'iniSort': index, 'requestedAttempts': count, 'reason': reason})
        maps[mid]['runtimePolicy'] = {'policyId': POLICY_ID, 'initialAttemptOverrides': sorted(entries, key=lambda x: x['iniSort'])}
    return catalog

def read_binding_configuration(raw):
    """Recognize explicit binding versions without calculating or approving projections.

    Production remains responsible for definition, affine identity and admission checks.
    The original bytes, not a reserialization, remain the catalog configuration pin.
    """
    if not 0 < len(raw) <= 32768: raise ValueError('binding_budget')
    config = decode(raw)
    fields = {'version', 'policyId', 'definitionPlanIdentitySha256', 'sourceDisplayBindingKey', 'bindings'}
    if type(config) is not dict or set(config) != fields: raise ValueError('binding_fields')
    versions = {1: 'NEW-explicit-source-runtime-map-binding-v1',
                2: 'NEW-explicit-source-runtime-affine-binding-v2'}
    if type(config['version']) is not int or versions.get(config['version']) != config['policyId']:
        raise ValueError('binding_policy')
    if type(config['bindings']) is not list or len(config['bindings']) != 2: raise ValueError('binding_rows')
    required = {'key', 'sourceGsMapId', 'mobileMapId', 'resourceMapId', 'sourceDefinitionIdentitySha256',
                'admission', 'projectionState', 'projectionPolicyId', 'projectionIdentitySha256'}
    affine_fields = {'nativeAnchorX', 'nativeAnchorY', 'metricAnchorX', 'metricAnchorZ',
                     'metricUnitsPerScriptX', 'metricUnitsPerScriptY'}
    for row in config['bindings']:
        if type(row) is not dict or not required <= set(row) or set(row) - required - {'affine'}:
            raise ValueError('binding_row_fields')
        if type(row['sourceGsMapId']) is not int: raise ValueError('binding_source_map')
        affine = row.get('affine')
        if config['version'] == 1 and affine is not None: raise ValueError('binding_v1_affine')
        if affine is not None and (type(affine) is not dict or set(affine) != affine_fields):
            raise ValueError('binding_affine_fields')
    return config

def compile_catalog(root, bindings_path, full_regions=False, runtime_policies=None, fixed_input=None):
    receipts = []
    source = read_pinned(root, 'effective-map-catalog.json', receipts)
    declarations = read_pinned(root, 'configured-dynamic-spawns.json.gz', receipts)
    dynamic = read_pinned(root, 'all-dynamic-spawn-records.json.gz', receipts)
    templates = read_pinned(root, 'source-npc-template-joins.json.gz', receipts)
    priority = read_pinned(root, 'priority-fixed-npcs.json', receipts)
    regions = read_pinned(root, 'region-catalog.json.gz', receipts) if full_regions else None
    binding_bytes = bindings_path.read_bytes()
    binding_config = read_binding_configuration(binding_bytes)
    bindings = {b['sourceGsMapId']: b for b in binding_config['bindings']}
    if len(bindings) != len(binding_config['bindings']): raise ValueError('duplicate_binding')
    by_map = collections.defaultdict(list)
    for row in declarations: by_map[row['mapId']].append(row)
    ids = [m['mapId'] for m in source['maps']]
    if len(ids) != len(set(ids)) or len(ids) != 693: raise ValueError('source_map_identity')
    if set(by_map) - set(ids) or set(map(int, dynamic)) - set(ids): raise ValueError('orphan_dynamic_map')
    template_keys = {t['templateKey'] for t in templates['templates']}
    if len(template_keys) != len(templates['templates']): raise ValueError('duplicate_template_registry_key')
    indexed_regions = collections.defaultdict(list)
    if regions is not None:
        seen = set()
        for region in regions:
            path = region['path']
            if path.casefold() in seen: raise ValueError('duplicate_region_path')
            seen.add(path.casefold())
            # Match the exact directory before v_###, not a partial map-name prefix.
            stem = path.rsplit('\\v_', 1)[0]
            indexed_regions[stem.casefold()].append(region)
    imported = None; fixed_receipt = None
    if fixed_input is not None:
        if full_regions: raise ValueError('fixed_input_conflicting_modes')
        from read_fixed_input import read_input
        source_hash = next(r['sha256'] for r in receipts if r['name'] == 'effective-map-catalog.json')
        imported, fixed_receipt = read_input(fixed_input, REVISION, source_hash)
        if set(imported) != set(ids): raise ValueError('fixed_input_map_coverage')
    maps = []
    for m in sorted(source['maps'], key=lambda x: x['mapId']):
        mid = m['mapId']; records = dynamic.get(str(mid), []); sorts = by_map.get(mid, [])
        if len(records) != m['dynamicSortRecords'] or sum(r['pointCount'] for r in records) != m['dynamicCandidatePoints']:
            raise ValueError('dynamic_coverage:' + str(mid))
        dat = {r['sort']: r for r in records}
        if len(dat) != len(records): raise ValueError('duplicate_dat_sort')
        for r in records:
            if r['templateKey'] not in template_keys or len(r['points']) != r['pointCount']: raise ValueError('dynamic_record')
            if [p['index'] for p in r['points']] != list(range(r['pointCount'])): raise ValueError('candidate_point_order')
        for row in sorts:
            if row['stem'] != m['stem']: raise ValueError('declaration_map_stem')
            selected = row['selectedDatSort']
            if selected is not None:
                r = dat[selected]
                if (row['templateKey'], row['datRecordSha256'], row['candidatePointCount']) != (r['templateKey'], r['recordSha256'], r['pointCount']):
                    raise ValueError('declaration_dat_join')
        fixed = []
        if imported is not None:
            fixed = imported[mid]['records']
            fixed_status = 'VerifiedCheckoutTextInput'
            if imported[mid]['summary']['sourceStem'] != m['stem']: raise ValueError('fixed_input_stem')
        elif regions is not None:
            for reg in indexed_regions.get(('\\maps\\' + m['stem']).casefold(), []):
                if reg.get('effectiveResolved') is True and reg.get('fixedRecords') is not None:
                    for rec in reg['fixedRecords']:
                        fixed.append({'regionSource': {k:v for k,v in reg.items() if k != 'fixedRecords'}, 'record': rec})
            fixed_status = 'AllDecodedSourceRecordsImported'
        elif str(mid) in priority:
            for reg in priority[str(mid)]:
                for rec in reg['records']:
                    fixed.append({'regionSource': reg['source'], 'record': rec})
            fixed_status = 'PrioritySourceRecordsImported'
        else: fixed_status = 'RecordsNotMaterialized' if m['fixedRecordsDecoded'] else 'NoDecodedRecordsInSourceCatalog'
        if imported is None and (len(fixed) > m['fixedRecordsDecoded'] or (regions is not None and len(fixed) != m['fixedRecordsDecoded'])):
            raise ValueError('fixed_coverage:' + str(mid))
        binding = bindings.get(mid)
        blockers = []
        if not m['selectedByServer1']: blockers.append('source_worldset_not_selected_for_server1')
        if m['sources']['wor'] is None: blockers.append('source_wor_missing')
        if m['sources']['ini'] is None: blockers.append('source_ini_missing')
        if any(s['selectedDatSort'] is None for s in sorts): blockers.append('dynamic_name_join_unresolved')
        if any(s['selectedDatSort'] is not None and s['selectedDatSort'] != s['iniSort'] for s in sorts): blockers.append('dynamic_ini_dat_index_difference')
        unresolved = imported[mid]['summary']['unresolvedRegions'] if imported is not None else m['regionFilesUnresolved']
        if unresolved: blockers.append('source_regions_unresolved')
        if imported is None and len(fixed) != m['fixedRecordsDecoded']: blockers.append('decoded_fixed_records_not_materialized')
        if binding is None: blockers.append('client_map_binding_missing')
        elif binding['projectionState'] == 'Unknown': blockers.append('coordinate_projection_unknown')
        keys = {r['templateKey'] for r in records} | {r['record']['templateKey'] for r in fixed}
        missing_keys = sorted(keys - template_keys)
        if missing_keys: blockers.append('fixed_template_rows_not_materialized')
        ambiguous = [t['templateKey'] for t in templates['templates'] if t['templateKey'] in keys and t['joinStatus'] != 'unique raw key and unique native hash']
        if ambiguous: blockers.append('template_duplicate_or_hash_ambiguous')
        # These categories are intentionally not inferred from a GS key or model name.
        blockers += ['display_bindings_require_runtime_catalog', 'behavior_and_scripts_require_runtime_policy']
        maps.append({'runtimePolicy': {'policyId': POLICY_ID, 'initialAttemptOverrides': []}, 'gsMapId': mid, 'sourceEntry': m, 'runtimeBinding': binding,
                     'dynamicDeclarations': sorts, 'dynamicRecords': records, 'fixedRecords': fixed,
                     'fixedRecordsInputStatus': fixed_status, 'ambiguousTemplateKeys': ambiguous,
                     'importedFixedInput': imported[mid]['summary'] if imported is not None else None, 'missingFixedTemplateKeys': missing_keys,
                     'activationBlockers': blockers, 'activatesWorld': False})
        if imported is None:
            maps[-1].pop('importedFixedInput'); maps[-1].pop('missingFixedTemplateKeys')
    counts = {'mapsConfigured': len(maps), 'server1SelectedMaps': sum(m['sourceEntry']['selectedByServer1'] for m in maps),
              'dynamicDeclarations': sum(len(m['dynamicDeclarations']) for m in maps),
              'dynamicRecords': sum(len(m['dynamicRecords']) for m in maps),
              'dynamicCandidatePoints': sum(r['pointCount'] for m in maps for r in m['dynamicRecords']),
              'fixedRecordsReportedBySource': sum(m['sourceEntry']['fixedRecordsDecoded'] for m in maps),
              'fixedRecordsMaterialized': sum(len(m['fixedRecords']) for m in maps),
              'unresolvedRegionsReportedBySource': sum(m['sourceEntry']['regionFilesUnresolved'] for m in maps),
              'templateKeys': len(templates['templates']), 'runtimeMapsActivatedByCompiler': 0}
    result = {'schemaVersion': 1, 'sourceRevisionSha1': REVISION, 'sourceCatalogCommit': CATALOG_COMMIT,
            'policyId': 'NEW-all-map-source-population-config-v1', 'inputPins': receipts,
            'runtimeBindingConfigurationSha256': hashlib.sha256(binding_bytes).hexdigest(),
            'coverage': counts, 'sourceTemplateCatalog': templates, 'maps': maps,
            'limitations': ['Configuration loading is not world activation.', 'Source counts are not live populations.',
                            'Native XY and anchors are retained; no generic map8 coordinate fallback.',
                            'Unknown scripts, native direction, original projection and resource bindings are not invented.']}
    if fixed_receipt is not None: result['fixedInputReceipt'] = fixed_receipt
    return apply_runtime_policies(result, runtime_policies) if runtime_policies is not None else result

def write_catalog(catalog, output):
    # Keep the original v1 path byte-for-byte for maps fitting its existing threshold.
    if any(len(json.dumps(m, ensure_ascii=False, separators=(',', ':'), allow_nan=False).encode()) + 1 > 128 * 1024 for m in catalog['maps']):
        from map_fragments import write_large_catalog
        return write_large_catalog(catalog, output)
    # A fresh directory protects previously generated manifests and test evidence.
    output.mkdir(parents=True, exist_ok=False)
    encode = lambda x: json.dumps(x, ensure_ascii=False, separators=(',', ':'), allow_nan=False).encode()
    def shards(prefix, values):
        chunks = []; current = []; size = 2
        for value in values:
            row_size = len(encode(value)) + 1
            if row_size > 128 * 1024: raise ValueError('single_record_shard_budget')
            if current and size + row_size > 128 * 1024:
                chunks.append(current); current = []; size = 2
            current.append(value); size += row_size
        if current: chunks.append(current)
        result = []
        for i, rows in enumerate(chunks):
            name = prefix + '-' + str(i).zfill(3) + '.json'; raw = encode(rows)
            (output / name).write_bytes(raw)
            result.append({'path': name, 'bytes': len(raw), 'sha256': hashlib.sha256(raw).hexdigest(), 'records': len(rows)})
        return result
    manifest = {'schemaVersion': 1, 'format': 'NEW-source-population-text-shards-v1',
                'metadata': {k:v for k,v in catalog.items() if k not in ('maps', 'sourceTemplateCatalog')},
                'templateMetadata': {k:v for k,v in catalog['sourceTemplateCatalog'].items() if k != 'templates'},
                'mapShards': shards('maps', catalog['maps']),
                'templateShards': shards('templates', catalog['sourceTemplateCatalog']['templates'])}
    raw = encode(manifest)
    (output / 'source-populations-v1.manifest.json').write_bytes(raw)
    receipt = {'schemaVersion': 1, 'configurationFile': 'source-populations-v1.manifest.json',
               'bytes': len(raw), 'sha256': hashlib.sha256(raw).hexdigest(),
               'shards': len(manifest['mapShards']) + len(manifest['templateShards']),
               'coverage': catalog['coverage'], 'gameplayAcceptanceRun': False}
    return receipt

if __name__ == '__main__':
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--source-catalog', required=True, type=Path)
    p.add_argument('--runtime-bindings', required=True, type=Path)
    p.add_argument('--full-regions', action='store_true')
    p.add_argument('--fixed-input', type=Path, help='Verified text input produced by import_fixed_regions.py')
    p.add_argument('--runtime-policies', type=Path, help='Explicit NEW count overrides; source facts remain unchanged')
    p.add_argument('--output', required=True, type=Path)
    a = p.parse_args()
    print(json.dumps(write_catalog(compile_catalog(a.source_catalog, a.runtime_bindings, a.full_regions, decode(a.runtime_policies.read_bytes()) if a.runtime_policies else None, a.fixed_input), a.output), ensure_ascii=False))
