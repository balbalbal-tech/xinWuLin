#!/usr/bin/env python3
"""Deterministic gzip authoring transport, not a gameplay configuration relaxation."""
import argparse, gzip, hashlib, json, pathlib
from verify_configuration import import_configuration, load

def encode(doc):
    return (json.dumps(doc, ensure_ascii=False, sort_keys=True, separators=(',', ':')) + '\n').encode('utf-8')
def pack(source, destination):
    source, destination = pathlib.Path(source).resolve(), pathlib.Path(destination).resolve()
    if source == destination or destination.exists(): raise ValueError('fresh_distinct_destination_required')
    import_configuration(source)
    manifest = load(source / 'manifest.json'); destination.mkdir(parents=True)
    entries = []; placement_index = 0
    def write(name, doc):
        raw = encode(doc)
        if len(raw) > 32 * 1024 * 1024: raise ValueError('decoded_budget')
        data = gzip.compress(raw, compresslevel=9, mtime=0)
        # Normalize gzip OS byte for reproducibility across supported Python zlib builds.
        data = data[:9] + b'\xff' + data[10:]
        (destination / name).write_bytes(data)
        entries.append(dict(path=name,sha256=hashlib.sha256(data).hexdigest(),bytes=len(data),codec='gzip',decodedBytes=len(raw),decodedSha256=hashlib.sha256(raw).hexdigest()))
    def placement(doc):
        nonlocal placement_index
        data = gzip.compress(encode(doc), compresslevel=9, mtime=0)
        if len(data) > 200 * 1024 and len(doc['maps']) > 1:
            middle = len(doc['maps']) // 2
            placement(dict(doc,maps=doc['maps'][:middle])); placement(dict(doc,maps=doc['maps'][middle:])); return
        write(f'placements-{placement_index:03}.json.gz',doc); placement_index += 1
    for entry in manifest['files']:
        name = entry['path']; doc = load(source / name)
        if name.startswith('placements-'): placement(doc)
        else: write(name+'.gz',doc)
    output = dict(schemaVersion=1,sourceRevisionSha1=manifest['sourceRevisionSha1'],inputs=manifest['inputs'],files=entries,encoding='deterministic-gzip-v1',decodedFileBudget=32*1024*1024)
    (destination / 'manifest.json').write_bytes(encode(output))
    return import_configuration(destination)
if __name__ == '__main__':
    p=argparse.ArgumentParser();p.add_argument('source');p.add_argument('destination');a=p.parse_args()
    print(json.dumps(pack(a.source,a.destination),indent=2))
