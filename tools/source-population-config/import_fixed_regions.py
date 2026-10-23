"""Read explicit GS source inputs into portable fixed-NPC text shards. Never execute GS."""
from pathlib import Path
import argparse, hashlib, json, re, struct, zlib

MAX_INPUT = 128 * 1024 * 1024
MAX_REGION = 16 * 1024 * 1024
MAX_SHARD = 128 * 1024

def blob(raw): return hashlib.sha1(b'blob ' + str(len(raw)).encode() + b'\0' + raw).hexdigest()
def unique(pairs):
    result = {}
    for key, value in pairs:
        if key in result: raise ValueError('duplicate_json_property')
        result[key] = value
    return result

def read_json(path):
    raw = path.read_bytes()
    if len(raw) > MAX_INPUT: raise ValueError('json_budget')
    return json.loads(raw, object_pairs_hook=unique), hashlib.sha256(raw).hexdigest()

def relative(path):
    if not isinstance(path, str) or '\x00' in path: raise ValueError('source_path')
    parts = path.replace('\\', '/').lstrip('/').split('/')
    if any(p in ('', '.', '..') or ':' in p for p in parts): raise ValueError('source_path')
    return '/'.join(parts)

def under(root, name):
    # Reject all symlink components, not only links whose target happens to be outside root.
    root = Path(root).absolute()
    for parent in (root, *root.parents):
        if parent.is_symlink(): raise ValueError('symlink_root')
    path = root
    for part in relative(name).split('/'):
        path /= part
        if path.is_symlink(): raise ValueError('symlink_source')
    if not path.resolve().is_relative_to(root.resolve()): raise ValueError('source_escape')
    return path

def checked_file(root, name, expected, limit):
    path = under(root, name)
    if path.stat().st_size > limit: raise ValueError('source_budget')
    raw = path.read_bytes()
    if len(raw) > limit or blob(raw) != expected: raise ValueError('source_blob_mismatch')
    return raw

def path_hash(path):
    h = 0
    for i, c in enumerate(path.encode('gbk', errors='strict')):
        c = c + 32 if 65 <= c <= 90 else 92 if c == 47 else c
        c = c if c < 128 else c - 256
        h = (h + (i + 1) * c) & 0xffffffff
        if h >= 0x8000000b: h -= 0x8000000b
        h = (-17 * h) & 0xffffffff
    return h ^ 0x12345678

def decompress(src, expected):
    pos = 0; bits = 0; out = bytearray(); last = 1
    def byte():
        nonlocal pos
        if pos >= len(src): raise ValueError('compressed_truncated')
        value = src[pos]; pos += 1; return value
    def bit():
        nonlocal bits
        bits = bits * 2 if bits & 0x7f else byte() * 2 + 1
        return (bits >> 8) & 1
    while True:
        while bit():
            if len(out) >= expected: raise ValueError('compressed_output_bound')
            out.append(byte())
        off = 1
        while True:
            off = off * 2 + bit()
            if off > 0x1000002: raise ValueError('compressed_offset')
            if bit(): break
        if off == 2: off = last
        else:
            off = ((off - 3) * 256 + byte()) & 0xffffffff
            if off == 0xffffffff: break
            off += 1; last = off
        length = bit() * 2 + bit()
        if length == 0:
            length = 1
            while True:
                length = length * 2 + bit()
                if length > expected: raise ValueError('compressed_length')
                if bit(): break
            length += 2
        length += (1 if off > 0xd00 else 0) + 1
        if off > len(out) or length > expected - len(out): raise ValueError('compressed_reference')
        for _ in range(length): out.append(out[-off])
    if pos != len(src) or len(out) != expected: raise ValueError('compressed_end')
    return bytes(out)

def decode(src, size, flags, depth=0):
    if not 0 <= size <= MAX_REGION or depth > 8: raise ValueError('member_budget')
    method = flags & 0xf0000000
    if method == 0:
        if len(src) != size: raise ValueError('stored_size')
        return src
    if method == 0x20000000: return decompress(src, size)
    if method != 0x10000000 or len(src) < 8: raise ValueError('compression_method')
    count, offset = struct.unpack_from('<II', src)
    if count > 65536 or offset < 8 or offset + count * 12 > len(src): raise ValueError('fragment_directory')
    out = bytearray()
    for i in range(count):
        p, n, f = struct.unpack_from('<III', src, offset + i * 12); packed = f & 0x7ffffff
        if p + packed > len(src) or n > size - len(out): raise ValueError('fragment_bounds')
        out.extend(decode(src[p:p + packed], n, f, depth + 1))
    if len(out) != size: raise ValueError('fragment_size')
    return bytes(out)

class Pak:
    def __init__(self, raw):
        if len(raw) < 20 or raw[:4] != b'KAPK': raise ValueError('package_header')
        count, index, data, crc = struct.unpack_from('<4I', raw, 4)
        if count > 1000000 or index < 20 or index + count * 16 != len(raw) or zlib.crc32(raw[index:]) != crc: raise ValueError('package_index')
        self.raw = raw; self.entries = {}
        for key, off, size, flags in struct.iter_unpack('<4I', raw[index:]):
            if key in self.entries or off < 20 or off + (flags & 0x7ffffff) > index: raise ValueError('package_entry')
            self.entries[key] = (off, size, flags)
    def read(self, path):
        entry = self.entries.get(path_hash(path))
        if entry is None: return None
        off, size, flags = entry
        return decode(self.raw[off:off + (flags & 0x7ffffff)], size, flags)

class Resolver:
    def __init__(self, root, manifest, package=None):
        self.root = root; self.package = package; self.files = {}
        if manifest.get('schemaVersion') != 1 or not re.fullmatch('[0-9a-f]{40}', manifest['sourceRevisionSha1']): raise ValueError('source_manifest')
        for row in manifest['looseFiles']:
            path = relative(row['path']); key = path.casefold()
            if not key.startswith('maps/') or key in self.files or not re.fullmatch('[0-9a-f]{40}', row['gitBlob']): raise ValueError('loose_manifest')
            self.files[key] = (path, row['gitBlob'])
    def read(self, virtual):
        key = relative(virtual).casefold()
        if key in self.files:
            path, expected = self.files[key]
            try: raw = checked_file(self.root, path, expected, MAX_REGION)
            except FileNotFoundError: return None, {'status': 'LooseFileMissing', 'expectedGitBlob': expected}
            except ValueError as e: return None, {'status': 'LooseFileRejected', 'reason': str(e), 'expectedGitBlob': expected}
            origin = 'loose'
        else:
            # An unlisted loose file would shadow the package at runtime; do not silently ignore it.
            if under(self.root, relative(virtual)).exists(): return None, {'status': 'UnmanifestedLooseFile'}
            if self.package is None: return None, {'status': 'PackageNotSupplied'}
            try: raw = self.package.read(virtual)
            except (ValueError, struct.error, UnicodeError) as e: return None, {'status': 'PackageDecodeRejected', 'reason': str(e)}
            if raw is None: return None, {'status': 'AbsentFromLooseAndPackage'}
            origin = 'package'
        return raw, {'status': 'Resolved', 'origin': origin, 'path': virtual, 'gitBlob': blob(raw), 'sha256': hashlib.sha256(raw).hexdigest(), 'bytes': len(raw)}

def cstr(raw): return raw.split(b'\0', 1)[0].decode('gbk', errors='strict')
def parse_fixed(raw):
    if len(raw) < 4: raise ValueError('region_header_truncated')
    n = struct.unpack_from('<I', raw)[0]
    if not 6 <= n <= 64 or 4 + n * 8 > len(raw): raise ValueError('region_directory')
    head = 4 + n * 8; off, size = struct.unpack_from('<II', raw, 20)
    if not size: return []
    if size < 12 or head + off + size > len(raw): raise ValueError('npc_section_bounds')
    p = head + off; end = p + size; count = struct.unpack_from('<I', raw, p)[0]; p += 12
    if count > 65536 or count * 80 > end - p: raise ValueError('npc_count_bound')
    result = []
    for i in range(count):
        if p + 80 > end: raise ValueError('npc_record_truncated')
        start = p; key, name, x, y, a, b, c, sl = struct.unpack_from('<32s32sii4H', raw, p); p += 80
        if p + sl > end: raise ValueError('npc_script_truncated')
        script = raw[p:p + sl]; p += sl
        result.append({'index': i, 'offset': start, 'templateKey': cstr(key), 'templateKeyHex': key.split(b'\0', 1)[0].hex(),
          'name': cstr(name), 'nameHex': name.split(b'\0', 1)[0].hex(), 'x': x, 'y': y, 'raw72': a, 'raw74': b, 'raw76': c,
          'script': cstr(script), 'scriptHex': script.split(b'\0', 1)[0].hex(), 'recordSha256': hashlib.sha256(raw[start:p]).hexdigest()})
    if p != end: raise ValueError('npc_section_trailing_bytes')
    return result

def trunc_div(value, unit): return value // unit if value >= 0 else -((-value) // unit)
def scan_maps(catalog, resolver):
    regions = {}; maps = []; seen = set()
    for source in catalog['maps']:
        mid = source['mapId']
        if type(mid) is not int or mid in seen: raise ValueError('duplicate_map')
        seen.add(mid); stats = {'gsMapId': mid, 'sourceStem': source['stem'], 'resolvedRegions': 0, 'missingRegions': 0, 'unresolvedRegions': 0, 'fixedRecords': 0, 'regionPaths': []}
        if not source.get('rect'):
            stats['status'] = 'SourceRectangleMissing'; maps.append(stats); continue
        left, top, right, bottom = map(int, source['rect'].split(','))
        if right < left or bottom < top or (right-left+1)*(bottom-top+1) > 100000: raise ValueError('source_rectangle')
        stem = relative('maps/' + source['stem'])
        for y in range(top, bottom + 1):
            for x in range(left, right + 1):
                path = '\\' + stem.replace('/', '\\') + f'\\v_{y:03}\\{x:03}_Region_S.dat'; stats['regionPaths'].append(path)
                if path not in regions:
                    raw, evidence = resolver.read(path); entry = {'path': path, 'regionX': x, 'regionY': y, 'source': evidence, 'fixedRecords': None}
                    if raw is not None:
                        try:
                            records = parse_fixed(raw)
                            if any(trunc_div(r['x'], 512) != x or trunc_div(r['y'], 1024) != y for r in records): raise ValueError('fixed_region_coordinates')
                            entry['fixedRecords'] = records
                        except (ValueError, struct.error, UnicodeError) as e: entry['source'] = {**evidence, 'status': 'DecodeRejected', 'reason': str(e)}
                    regions[path] = entry
                entry = regions[path]; status = entry['source']['status']
                if status == 'Resolved': stats['resolvedRegions'] += 1; stats['fixedRecords'] += len(entry['fixedRecords'])
                elif status == 'AbsentFromLooseAndPackage': stats['missingRegions'] += 1
                else: stats['unresolvedRegions'] += 1
        stats['status'] = 'Enumerated'; maps.append(stats)
    return maps, list(regions.values())

def write_output(output, maps, regions, provenance):
    output.mkdir(parents=True, exist_ok=False)
    encode = lambda value: json.dumps(value, ensure_ascii=False, separators=(',', ':'), allow_nan=False).encode()
    # One row per record (or explicit region status), so a populous region cannot exceed a shard as one giant row.
    rows = []
    for region in regions:
        common = {k: v for k, v in region.items() if k != 'fixedRecords'}
        records = region['fixedRecords']
        for record in records or [None]: rows.append({**common, 'decodedRecordCount': len(records) if records is not None else None, 'record': record})
    def shard(prefix, values):
        entries = []; batch = []
        def flush():
            raw = encode(batch); name = f'{prefix}-{len(entries):04}.json'; (output/name).write_bytes(raw)
            entries.append({'path': name, 'bytes': len(raw), 'sha256': hashlib.sha256(raw).hexdigest(), 'rows': len(batch)})
        for row in values:
            if len(encode([row])) > MAX_SHARD: raise ValueError('row_shard_budget')
            if batch and len(encode(batch + [row])) > MAX_SHARD: flush(); batch = []
            batch.append(row)
        if batch: flush()
        return entries
    # Map summaries omit huge duplicated path lists; stem/rectangle/source catalog define membership.
    summaries = [{k:v for k,v in m.items() if k != 'regionPaths'} for m in maps]
    manifest = {'schemaVersion': 1, 'format': 'NEW-GS-fixed-region-text-input-v1', 'provenance': provenance,
      'mapShards': shard('maps', summaries), 'regionShards': shard('regions', rows),
      'coverage': {'maps': len(maps), 'uniqueRegions': len(regions), 'uniqueDecodedFixedRecords': sum(len(r['fixedRecords'] or []) for r in regions),
        'mapReferencedFixedRecords': sum(m['fixedRecords'] for m in maps), 'unresolvedMapRegionReferences': sum(m['unresolvedRegions'] for m in maps)},
      'runtimeMapsActivated': 0}
    (output/'fixed-regions.manifest.json').write_bytes(encode(manifest)); return manifest

if __name__ == '__main__':
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--gs-root', required=True, type=Path); p.add_argument('--source-manifest', required=True, type=Path)
    p.add_argument('--map-catalog', required=True, type=Path); p.add_argument('--output', required=True, type=Path)
    a = p.parse_args(); source, source_sha = read_json(a.source_manifest); catalog, catalog_sha = read_json(a.map_catalog)
    if source.get('mapCatalogSha256') != catalog_sha: raise ValueError('map_catalog_pin')
    package = source.get('mapsPackage'); pak = None
    if package is not None: pak = Pak(checked_file(a.gs_root, package['path'], package['gitBlob'], MAX_INPUT))
    maps, regions = scan_maps(catalog, Resolver(a.gs_root, source, pak))
    result = write_output(a.output, maps, regions, {'sourceRevisionSha1': source['sourceRevisionSha1'], 'sourceManifestSha256': source_sha,
      'mapCatalogSha256': catalog_sha, 'sourceCommitAttestation': 'Caller-supplied manifest; every read byte is blob-verified',
      'package': package, 'decoderBasis': '2dfd68d3f3bca035baff9d801ee1ea66f6d53f3a tools/gs-map-source-catalog/extract.py and effective_catalog.py'})
    print(json.dumps(result['coverage']))
