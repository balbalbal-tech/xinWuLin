#!/usr/bin/env python3
"""Static text inventory + reuse of validated catalog records. No Lua evaluation."""
from pathlib import Path
import argparse
from collections import Counter
import hashlib
import json
import re

sha = lambda b: hashlib.sha256(b).hexdigest()
QUERIES = {
    'scriptable': r'(?i)scriptable',
    'static_object': r'(?i)sobj|staticobject',
    'portal_terms': r'(?i)portal|teleport|chuansong|传送',
    'effect_api_or_asset_literal': r'(?i)effectArgs|CreateEffect|PlaySfx|playScript|sfx_|SpawnEffect|CreateSObj',
    'dynamic_load_call': r'\b(?:require|dofile|loadfile|loadstring|load)\s*\(',
    'script_metadata_or_db_api': r'(?i)scriptId|scriptType|scriptFile|SObjPlay|GetDBEntry',
    'standalone_number_16': r'(?<![\w.])16(?![\w.])',
    'standalone_number_373': r'(?<![\w.])373(?![\w.])',
}

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--decoded', type=Path, required=True)
    parser.add_argument('--script-index', type=Path, required=True)
    parser.add_argument('--catalog-index', type=Path, required=True)
    parser.add_argument('--catalog-json', type=Path, required=True)
    parser.add_argument('--lfs-pointers', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    raw = args.decoded.read_bytes()
    index = json.loads(args.script_index.read_text())
    assert sha(raw) == index['decodedSha256'] == '9106aa90fd77469907d24bd9578d664b7f21c1fb04a86d9c6e0dc70374400c1a'
    counts, hits, functions = Counter(), {name: [] for name in QUERIES}, Counter()
    main_count = 0
    for entry in index['entries']:
        body = raw[entry['offset']:entry['offset'] + entry['length']]
        assert len(body) == entry['length'] and sha(body) == entry['sha256']
        text = body.decode('utf-8', errors='strict')
        counts[entry['name'].split('/')[0]] += 1
        if re.search(r'\bfunction\s+main\s*\(', text): main_count += 1
        functions.update(re.findall(r'\bfunction\s+([A-Za-z_][A-Za-z_0-9]*)\s*\(', text))
        for query, pattern in QUERIES.items():
            for number, line in enumerate(text.splitlines(), 1):
                if re.search(pattern, line):
                    hits[query].append({'entry': entry['name'], 'line': number, 'text': line[:250]})
    assert len(index['entries']) == 907 and counts == {'skills': 907} and main_count == 907
    assert all(not hits[name] for name in QUERIES if name != 'standalone_number_16')
    scan = {'scope': 'all 907 exact decoded UTF-8 entry bodies; lexical search, not Lua execution or a general semantic proof',
            'decodedSha256': sha(raw), 'entryCount': len(index['entries']), 'directoryCounts': dict(counts),
            'entriesWithFunctionMain': main_count, 'functionNameCounts': dict(functions.most_common()),
            'queries': [{'name': name, 'regex': pattern, 'matchingLineCount': len(hits[name]),
                         'firstExamples': hits[name][:5]} for name, pattern in QUERIES.items()],
            'script16HandlerRecovered': False, 'script373HandlerRecovered': False,
            'portalEffectBindingRecovered': False, 'luaExecuted': False,
            'caution': 'Numeral 16 occurs in numeric skill-data lines; those occurrences do not identify scriptId16.'}
    catalog_bytes = args.catalog_json.read_bytes()
    catsha = sha(catalog_bytes)
    git_blob = hashlib.sha1(b'blob ' + str(len(catalog_bytes)).encode() + b'\0' + catalog_bytes).hexdigest()
    assert len(catalog_bytes) == 8540936 and git_blob == 'c6cffc8e7a5b98ce440ee0f158b4193b85a336d9'
    catalog = json.loads(args.catalog_index.read_text())
    assert catalog['catalogSha256'] == catsha and catalog['catalogGitBlob'] == git_blob
    assert catalog['validation']['status'] == 'PASS'
    entries = {row['entryIndex']: row for row in catalog['entries']}
    keys = {row['key']: row for row in catalog['keys'] if isinstance(row['key'], str)}
    assert 'main.lua' in keys
    main_key = keys['main.lua']
    assert len(main_key['entryIndices']) == 1
    main_entry = entries[main_key['entryIndices'][0]]
    assert main_entry['internalId'] == 'Assets/Lua/main.lua.txt'
    assert main_entry['provider'] == 'UnityEngine.ResourceManagement.ResourceProviders.BundledAssetProvider'
    assert len(main_entry['dependencyEntryIndices']) == 1
    bundle = entries[main_entry['dependencyEntryIndices'][0]]
    assert bundle['provider'] == 'UnityEngine.ResourceManagement.ResourceProviders.AssetBundleProvider'
    assert bundle['internalId'].endswith('\\Android\\lua_assets_all.bundle')
    assert bundle['extraData']['data']['m_BundleSize'] == 11328
    lua_entries = [row for row in catalog['entries'] if row['internalId'].startswith('Assets/Lua/')]
    asset_records = []
    for entry in lua_entries:
        linked_keys = [{'keyIndex': row['keyIndex'], 'key': row['key']} for row in catalog['keys'] if entry['entryIndex'] in row['entryIndices']]
        asset_records.append({'entryIndex': entry['entryIndex'], 'provider': entry['provider'], 'internalId': entry['internalId'],
                              'dependencyKey': entry['dependencyKey'], 'dependencyEntryIndices': entry['dependencyEntryIndices'],
                              'locatorKeys': linked_keys})
    assert len(asset_records) == 7
    pointers = json.loads(args.lfs_pointers.read_text())
    pointer = next(row for row in pointers if row['path'] == 'vn.adnx.jx2/assets/aa/Android/lua_assets_all.bundle')
    assert pointer['lfs_object_bytes'] == 11328
    chain = {'catalogSha256': catsha, 'catalogGitBlob': git_blob, 'catalogIndexSha256': sha(args.catalog_index.read_bytes()),
             'validatedCatalogIndexReused': True, 'sourceAnchor': 'LuaMgr.SyncInitEnv explicitly loads address main.lua',
             'mainKey': main_key, 'mainEntry': main_entry, 'bundleEntry': bundle, 'environmentTextAssets': asset_records,
             'nextInputPointer': pointer, 'actualEnvironmentTextRead': False,
             'caution': 'Exact asset/provider/dependency mapping is proven; bundle payload/text and portal binding are not.'}
    args.output.mkdir(parents=True, exist_ok=True)
    (args.output/'script-text-scan.json').write_text(json.dumps(scan,ensure_ascii=False,indent=2)+'\n')
    (args.output/'main-lua-catalog-chain.json').write_text(json.dumps(chain,ensure_ascii=False,indent=2)+'\n')
    print(f'TEXT_SCAN entries={len(index["entries"])} directory=skills mainFunctions={main_count} portalBinding=false')
    print(f'CATALOG_CHAIN main.lua key={main_key["keyIndex"]} entry={main_entry["entryIndex"]} bundleEntry={bundle["entryIndex"]} environmentAssets={len(asset_records)} payloadBytes=11328 payloadRead=false')

if __name__ == '__main__':
    main()
