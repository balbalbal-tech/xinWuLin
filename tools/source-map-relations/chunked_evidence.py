#!/usr/bin/env python3
"""Bounded offline transport reassembly; logical evidence bytes remain unchanged."""
import argparse, gzip, hashlib, io, json
from pathlib import Path
CHUNK = 128 * 1024
MAX = 8 * 1024 * 1024
SUFFIX = '.chunks.json'
def digest(raw): return hashlib.sha256(raw).hexdigest()
def unique(pairs):
    result = {}
    for key, value in pairs:
        if key in result: raise ValueError('duplicate transport property')
        result[key] = value
    return result
def bounded(path, limit):
    try:
        with Path(path).open('rb') as f: raw = f.read(limit + 1)
    except OSError as e: raise ValueError('missing evidence component: ' + str(path)) from e
    if not raw or len(raw) > limit: raise ValueError('evidence byte budget')
    return raw
def read_logical(path, limit=MAX):
    path = Path(path); manifest = Path(str(path) + SUFFIX)
    if not manifest.exists():
        if any(path.parent.glob(path.name + '.part*')): raise ValueError('orphan evidence chunks')
        return bounded(path, min(limit, MAX))
    if path.exists(): raise ValueError('ambiguous physical and chunked evidence')
    m = json.loads(bounded(manifest, 32768), object_pairs_hook=unique)
    if m.get('format') != 'bounded-evidence-chunks-v1' or m.get('logicalName') != path.name: raise ValueError('transport identity')
    for field in ('logicalBytes', 'transportBytes'):
        if type(m.get(field)) is not int or not 0 < m[field] <= min(limit, MAX): raise ValueError('transport length budget')
    rows = m.get('chunks')
    if not isinstance(rows, list) or not 0 < len(rows) <= MAX // CHUNK: raise ValueError('chunk count budget')
    parts = []
    for i, row in enumerate(rows):
        name = path.name + '.part%03d' % i
        if row.get('path') != name or type(row.get('bytes')) is not int or not 0 < row['bytes'] <= CHUNK: raise ValueError('chunk ordering/path/length')
        raw = bounded(path.parent / name, CHUNK)
        if len(raw) != row['bytes'] or digest(raw) != row.get('sha256'): raise ValueError('chunk identity')
        parts.append(raw)
    raw = b''.join(parts)
    if len(raw) != m['transportBytes'] or digest(raw) != m.get('transportSha256'): raise ValueError('transport identity')
    if m.get('encoding') == 'gzip':
        try:
            with gzip.GzipFile(fileobj=io.BytesIO(raw)) as f: raw = f.read(min(limit, MAX) + 1)
        except (OSError, EOFError) as e: raise ValueError('invalid transport gzip') from e
    elif m.get('encoding') != 'identity': raise ValueError('transport encoding')
    if len(raw) != m['logicalBytes'] or digest(raw) != m.get('logicalSha256'): raise ValueError('logical identity')
    return raw
if __name__ == '__main__':
    p = argparse.ArgumentParser(); p.add_argument('logical_path', type=Path); a = p.parse_args()
    raw = read_logical(a.logical_path)
    print(json.dumps({'logicalPath': str(a.logical_path), 'bytes': len(raw), 'sha256': digest(raw)}))
