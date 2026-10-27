"""Read exact uncompressed evidence, retaining historical inventory verification.

The delivery bridge is a new manifest, not a rewrite of historical evidence.
It records both original and delivered hashes; trust it with the delivery manifest.
"""
import gzip
import hashlib
import json
from pathlib import Path

BRIDGE = 'docs/uncompressed-delivery-20261027/conversion-manifest.json'
BRIDGE_SHA256 = '7c60c2235088876ad7ad42c57906c5ace730bddf839da162bd99f24139b5b5bb'

def _bridge(path):
    path = Path(path).absolute()
    for root in path.parents:
        candidate = root / BRIDGE
        if candidate.is_file():
            assert not candidate.is_symlink(), 'symlink_bridge'
            bridge_bytes = candidate.read_bytes()
            assert hashlib.sha256(bridge_bytes).hexdigest() == BRIDGE_SHA256, 'bridge_sha256'
            data = json.loads(bridge_bytes)
            rows = [dict(oldPath=r['originalPath'], oldSha256=r['compressedSha256'], oldBytes=r.get('compressedBytes'), newPath=r['path'], newBytes=r['bytes'], newSha256=r['sha256'], parts=r.get('parts')) for r in data['converted']] + data.get('readerAdaptations', [])
            matches = [r for r in rows if r['oldPath'] == path.relative_to(root).as_posix()]
            assert len(matches) <= 1, 'duplicate_bridge_entry'
            return root, candidate, matches[0] if matches else None
    return None, None, None

def _bytes(path):
    assert path.is_file() and not path.is_symlink() and path.stat().st_nlink == 1, str(path)
    return path.read_bytes()

MAX_PART_BYTES = 8 * 1024 * 1024

def _safe_path(root, relative):
    relative = Path(relative)
    assert not relative.is_absolute() and '..' not in relative.parts and relative.parts, 'unsafe_bridge_path'
    path = root / relative
    for component in [path, *path.parents]:
        if component == root:
            break
        assert not component.is_symlink(), 'symlink_evidence_path'
    return path

def _delivered(root, row):
    p = _safe_path(root, row['newPath'])
    parts = row.get('parts')
    if parts is not None:
        assert isinstance(parts, list) and parts, 'empty_parts'
        assert not p.exists() and not p.is_symlink(), 'ambiguous_parts_and_full'
        chunks = []
        seen = set()
        for number, part in enumerate(parts, 1):
            expected = row['newPath'] + '.part' + format(number, '03d')
            assert part['path'] == expected and part['path'] not in seen, 'parts_order_or_duplicate'
            seen.add(part['path'])
            chunk = _bytes(_safe_path(root, part['path']))
            assert 0 < len(chunk) <= MAX_PART_BYTES and len(chunk) == part['bytes'], 'part_bytes'
            assert hashlib.sha256(chunk).hexdigest() == part['sha256'], 'part_sha256'
            chunk.decode('utf-8', errors='strict')
            chunks.append(chunk)
        assert {x.name for x in p.parent.glob(p.name + '.part*')} == {Path(x).name for x in seen}, 'unlisted_parts'
        b = b''.join(chunks)
    else:
        assert not any(p.parent.glob(p.name + '.part*')), 'ambiguous_full_and_parts'
        b = _bytes(p)
    assert len(b) == row['newBytes'] and hashlib.sha256(b).hexdigest() == row['newSha256'], str(p)
    return p, b

def _utf8_chunks(raw):
    raw.decode('utf-8', errors='strict')
    start = 0
    while start < len(raw):
        end = min(start + MAX_PART_BYTES, len(raw))
        while end < len(raw) and raw[end] & 0xC0 == 0x80:
            end -= 1
        assert end > start, 'utf8_chunk_progress'
        yield raw[start:end]
        start = end

def read_bytes(path):
    path = Path(path)
    if path.is_file():
        b = _bytes(path)
        return gzip.decompress(b) if path.suffix == '.gz' else b
    root, _, row = _bridge(path)
    assert row is not None and path.suffix == '.gz', str(path)
    assert row['newPath'] == row['oldPath'][:-3], 'invalid_plaintext_mapping'
    return _delivered(root, row)[1]

def verify_item(root, item):
    p = Path(root) / item['path']
    bridge_root, _, row = _bridge(p)
    if row is not None:
        assert (row['oldBytes'] is None or row['oldBytes'] == item['bytes']) and row['oldSha256'] == item['sha256'], item['path']
        actual, data = _delivered(bridge_root, row)
        if p.suffix == '.gz':
            assert row['newPath'] == row['oldPath'][:-3], 'invalid_plaintext_mapping'
            assert not p.exists(), 'ambiguous_compressed_and_plain_evidence'
        else:
            assert row['newPath'] == row['oldPath'], 'invalid_reader_mapping'
        return p
    data = _bytes(p)
    assert len(data) == item['bytes'] and hashlib.sha256(data).hexdigest() == item['sha256'], item['path']
    return p

def mutate_json(root, relative, mutate, inventory_path):
    """Test-only rehash of temporary copies; never modifies historic source packets."""
    path = Path(root) / relative
    raw = read_bytes(path)
    lines = relative.endswith(('.jsonl', '.jsonl.gz'))
    value = [json.loads(x) for x in raw.decode().splitlines()] if lines else json.loads(raw)
    mutate(value)
    raw = ('\n'.join(json.dumps(x) for x in value) + '\n').encode() if lines else (json.dumps(value) + '\n').encode()
    bridge_root, bridge_path, row = _bridge(path)
    if row:
        target = bridge_root / row['newPath']
        data = json.loads(bridge_path.read_text())
        entry = next(r for r in data['converted'] if r['originalPath'] == relative)
        if row.get('parts') is not None:
            # Test-only mutations preserve plaintext multipart delivery; no full duplicate.
            for part in row['parts']:
                _safe_path(bridge_root, part['path']).unlink()
            new_parts = []
            for number, chunk in enumerate(_utf8_chunks(raw), 1):
                part_path = row['newPath'] + '.part' + format(number, '03d')
                _safe_path(bridge_root, part_path).write_bytes(chunk)
                new_parts.append(dict(path=part_path, bytes=len(chunk), sha256=hashlib.sha256(chunk).hexdigest()))
            entry['parts'] = new_parts
        else:
            target.write_bytes(raw)
        entry.update(bytes=len(raw), sha256=hashlib.sha256(raw).hexdigest())
        bridge_path.write_text(json.dumps(data) + '\n')
        repin_test_bridge(root, bridge_path)
    else:
        raw = gzip.compress(raw, mtime=0) if path.suffix == '.gz' else raw
        path.write_bytes(raw)
        inventory = json.loads(inventory_path.read_text())
        entry = next(r for r in inventory['files'] if r['path'] == relative)
        entry.update(bytes=len(raw), sha256=hashlib.sha256(raw).hexdigest())
        inventory_path.write_text(json.dumps(inventory) + '\n')

def repin_test_bridge(root, bridge_path):
    """Only called on disposable test copies after intentional evidence mutation."""
    global BRIDGE_SHA256
    old = BRIDGE_SHA256
    BRIDGE_SHA256 = hashlib.sha256(bridge_path.read_bytes()).hexdigest()
    for helper in (Path(root) / 'tools').glob('new-world-*/evidence_io.py'):
        helper.write_text(helper.read_text().replace(old, BRIDGE_SHA256))
