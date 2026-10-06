"""Audit only package directory entries, map assignments and .wor rectangle metadata.
Region payloads are never decoded, parsed, or interpreted by this audit.
"""
from pathlib import Path
import argparse
import collections
import hashlib
import json
import struct
import zlib

PACKAGE_BYTES = 27_162_910
PACKAGE_SHA256 = '97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585'


def filename_hash(path):
    value = 0
    for index, current in enumerate(path):
        current = current + 32 if 65 <= current <= 90 else 92 if current == 47 else current
        value = (value + (index + 1) * (current if current < 128 else current - 256)) & 0xffffffff
        if value >= 0x8000000b:
            value -= 0x8000000b
        value = (-17 * value) & 0xffffffff
    return value ^ 0x12345678


def decompress(data, size, method):
    if not method:
        assert len(data) == size
        return data
    assert method == 0x20000000
    position = bits = 0
    output = bytearray()
    last_offset = 1

    def byte():
        nonlocal position
        result = data[position]
        position += 1
        return result

    def bit():
        nonlocal bits
        bits = (bits * 2) & 0xffffffff if bits & 0x7f else byte() * 2 + 1
        return (bits >> 8) & 1

    while True:
        while bit():
            output.append(byte())
            assert len(output) <= size
        offset = 1
        while True:
            offset = offset * 2 + bit()
            assert offset <= 0x1000002
            if bit():
                break
        if offset == 2:
            offset = last_offset
        else:
            offset = ((offset - 3) * 256 + byte()) & 0xffffffff
            if offset == 0xffffffff:
                break
            offset += 1
            last_offset = offset
        length = bit() * 2 + bit()
        if length == 0:
            length = 1
            while True:
                length = length * 2 + bit()
                assert length <= size
                if bit():
                    break
            length += 2
        length += (1 if offset > 0xd00 else 0) + 1
        assert 0 < offset <= len(output) and length <= size - len(output)
        for _ in range(length):
            output.append(output[-offset])
    assert position == len(data) and len(output) == size
    return bytes(output)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('package')
    parser.add_argument('repository')
    parser.add_argument('acceptance_config')
    parser.add_argument('output')
    args = parser.parse_args()
    with Path(args.package).open('rb') as stream:
        package = stream.read(PACKAGE_BYTES + 1)
    assert len(package) == PACKAGE_BYTES and hashlib.sha256(package).hexdigest() == PACKAGE_SHA256
    assert package[:4] == b'KAPK'
    count, index_offset, data_offset, directory_crc = struct.unpack_from('<IIII', package, 4)
    assert index_offset + 16 * count == len(package)
    assert zlib.crc32(package[index_offset:]) == directory_crc
    entries = {}
    for index in range(count):
        file_id, offset, decoded_size, flags = struct.unpack_from('<IIII', package, index_offset + 16 * index)
        assert file_id not in entries and data_offset <= offset <= index_offset
        assert offset + (flags & 0x07ffffff) <= index_offset
        entries[file_id] = (offset, decoded_size, flags)

    def get(path):
        entry = entries.get(filename_hash(path))
        if entry is None:
            return None
        offset, size, flags = entry
        payload = package[offset:offset + (flags & 0x07ffffff)]
        method = flags & 0xf0000000
        if method != 0x10000000:
            return decompress(payload, size, method)
        fragments, table = struct.unpack_from('<II', payload)
        assert table + fragments * 12 == len(payload)
        decoded = []
        for index in range(fragments):
            start, length, fragment_flags = struct.unpack_from('<III', payload, table + 12 * index)
            decoded.append(decompress(payload[start:start + (fragment_flags & 0x07ffffff)], length, fragment_flags & 0xf0000000))
        result = b''.join(decoded)
        assert len(result) == size
        return result

    def ini(data, section):
        current = None
        result = {}
        # Preserve original bytes; unrelated comments need not be valid GBK.
        for raw in data.split(b'\n'):
            line = raw.strip(b' \t\r')
            if not line or line.startswith(b';'):
                continue
            if line.startswith(b'[') and line.endswith(b']'):
                current = line[1:-1]
                continue
            if current == section and b'=' in line:
                key, value = line.split(b'=', 1)
                key = key.strip(b' \t')
                result.setdefault(key, []).append(value.strip(b' \t\r'))
        return result

    list_bytes = get(b'\\maps\\map_list.ini')
    worldset_bytes = get(b'\\maps\\worldset_1.ini')
    maps, worldset = ini(list_bytes, b'List'), ini(worldset_bytes, b'WorldList')
    position_path = Path(args.repository) / 'server-business/Online/MonsterConfiguration/Sources/killer_pos.txt'
    positions = position_path.read_bytes()
    position_blob = hashlib.sha1(b'blob ' + str(len(positions)).encode() + b'\0' + positions).hexdigest()
    assert position_blob == '9209288c1d3691be6eb1de6fce4ba900ff6f331d'
    source_rows = [line.split(b'\t') for line in positions.splitlines()[2:] if line]
    assert len(source_rows) == 329
    per_map = collections.Counter(int(row[3]) for row in source_rows)
    map_names = collections.defaultdict(set)
    for row in source_rows:
        map_names[int(row[3])].add(row[2].decode('gbk'))
    acceptance = json.loads(Path(args.acceptance_config).read_text())
    assert sorted(per_map) == list(map(int, acceptance['reachableMapIds'])) and len(per_map) == 22
    worlds = []
    for map_id in sorted({100, 713, 718, 723} | set(per_map)):
        key = str(map_id).encode()
        stems = maps.get(key, [])
        flags = worldset.get(b'World_' + key, [])
        stem = stems[0] if stems and len(set(stems)) == 1 else None
        flag = flags[0] if flags and len(set(flags)) == 1 else None
        result = dict(map=map_id, sourcePositionCount=per_map[map_id], stem=stem.decode('gbk') if stem else None,
                      mapAssignments=len(stems), worldsetAssignments=len(flags),
                      worldsetValue=flag.decode('ascii') if flag else None, status='source_unavailable',
                      sourceMapNames=sorted(map_names[map_id]),
                      sourceMapNameMatchesStem=(map_names[map_id] == {stem.decode('gbk').rsplit('\\', 1)[-1]}) if map_names[map_id] and stem else None)
        if stem:
            path = b'\\maps\\' + stem
            wor = get(path + b'.wor')
            if wor:
                rect = list(map(int, ini(wor, b'MAIN')[b'rect'][0].split(b',')))
                assert len(rect) == 4
                result.update(worBytes=len(wor), worSha256=hashlib.sha256(wor).hexdigest(), rect=rect,
                              presentRegions=0, missingRegions=0, declaredRegionBytes=0)
                for y in range(rect[1], rect[3] + 1):
                    for x in range(rect[0], rect[2] + 1):
                        entry = entries.get(filename_hash(path + f'\\v_{y:03d}\\{x:03d}_Region_S.dat'.encode()))
                        if entry:
                            result['presentRegions'] += 1
                            result['declaredRegionBytes'] += entry[1]
                        else:
                            result['missingRegions'] += 1
                result['status'] = ('source_available' if result['presentRegions'] else 'missing_server_regions') if flag == b'1' else 'disabled_in_worldset' if flag else 'worldset_assignment_ambiguous' if flags else 'worldset_assignment_missing'
            else:
                result['status'] = 'wor_missing'
        else:
            result['status'] = 'map_assignment_ambiguous' if stems else 'map_assignment_missing'
        worlds.append(result)
    report = dict(schemaVersion=1, scope='directory availability and .wor metadata only; server region payload internals not inspected',
                  package=dict(bytes=len(package), sha256=PACKAGE_SHA256),
                  mapList=dict(bytes=len(list_bytes), sha256=hashlib.sha256(list_bytes).hexdigest()),
                  worldset=dict(bytes=len(worldset_bytes), sha256=hashlib.sha256(worldset_bytes).hexdigest()),
                  positionSource=dict(gitBlob=position_blob, totalRows=len(source_rows), distinctMapCount=len(per_map)),
                  acceptanceConfigSha256=hashlib.sha256(Path(args.acceptance_config).read_bytes()).hexdigest(),
                  worlds=worlds,
                  disabledExamples=[dict(map=int(key[6:]), values=[v.decode('ascii') for v in values]) for key, values in worldset.items()
                                    if key.startswith(b'World_') and any(value != b'1' for value in values)][:10],
                  missingWorldsetExamples=[dict(map=int(key), stem=values[0].decode('gbk')) for key, values in maps.items()
                                           if key.isdigit() and b'World_' + key not in worldset][:10])
    Path(args.output).write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n')
    for result in worlds:
        print(json.dumps(result, ensure_ascii=False))
    print(json.dumps({key: report[key] for key in ['disabledExamples', 'missingWorldsetExamples']}, ensure_ascii=False))


if __name__ == '__main__':
    main()
