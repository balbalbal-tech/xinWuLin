"""Read a caller-selected GS Git tree to pin loose files and package; no Git writes or network."""
from pathlib import Path
import argparse, hashlib, json, re, subprocess

def prepare(root, revision, catalog_path):
    if not re.fullmatch('[0-9a-f]{40}', revision): raise ValueError('exact_source_revision_required')
    if root.is_symlink(): raise ValueError('symlink_root')
    raw = subprocess.run(['git', '-C', str(root), 'ls-tree', '-rz', revision, '--', 'maps', 'data/maps_s.pak'], check=True, stdout=subprocess.PIPE).stdout
    if len(raw) > 32*1024*1024: raise ValueError('tree_budget')
    files = []; package = None
    for entry in raw.split(b'\0'):
        if not entry: continue
        meta, path = entry.split(b'\t', 1); mode, kind, sha = meta.decode('ascii').split(); path = path.decode('utf-8', errors='strict')
        if kind != 'blob' or mode not in ('100644', '100755'): raise ValueError('nonregular_source_tree_entry')
        row = {'path': path, 'gitBlob': sha}
        if path == 'data/maps_s.pak': package = row
        else: files.append(row)
    if not files: raise ValueError('maps_tree_empty')
    return {'schemaVersion':1, 'sourceRevisionSha1':revision, 'evidence':'git ls-tree exact commit; checkout bytes verified separately',
      'mapCatalogSha256': hashlib.sha256(catalog_path.read_bytes()).hexdigest(), 'looseFiles':files, 'mapsPackage':package}

if __name__ == '__main__':
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--gs-root',type=Path,required=True);p.add_argument('--source-revision',required=True)
    p.add_argument('--map-catalog',type=Path,required=True);p.add_argument('--output',type=Path,required=True)
    a=p.parse_args(); result=prepare(a.gs_root,a.source_revision,a.map_catalog)
    with a.output.open('x',encoding='utf-8') as f: json.dump(result,f,ensure_ascii=False,indent=2);f.write('\n')
