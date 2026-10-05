#!/usr/bin/env python3
"""Read-only static source checks. Never loads or executes the original GS.

Inputs must be existing authorized original bytes, supplied separately. This
does not download resources or assert original target/animation readiness.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct
import zlib


def need(test, message):
    if not test:
        raise ValueError(message)


def bounded(path, limit):
    with path.open('rb') as stream:
        data = stream.read(limit + 1)
    need(len(data) <= limit, f'oversize input: {path.name}')
    return data


def blob(data):
    return hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest()


def sha(data):
    return hashlib.sha256(data).hexdigest()


def filename_id(path):
    value = 0
    for index, c in enumerate(path.replace('/', '\\').encode('gbk')):
        if 65 <= c <= 90:
            c += 32
        if c >= 128:
            c -= 256
        value = (value + (index + 1) * c) & 0xffffffff
        if value >= 0x8000000b:
            value -= 0x8000000b
        value = (-17 * value) & 0xffffffff
    return value ^ 0x12345678


def decode_method2(data, size):
    # Read-only adapter of accepted Recovered_KapkArchive.DecompressMethod2.
    # No NPC template or executable code is parsed.
    position = 0
    bits = 0
    output = bytearray()
    last = 1

    def byte():
        nonlocal position
        need(position < len(data), 'truncated compressed stream')
        result = data[position]
        position += 1
        return result

    def bit():
        nonlocal bits
        bits = bits * 2 if bits & 0x7f else byte() * 2 + 1
        return (bits >> 8) & 1

    while True:
        while bit():
            need(len(output) < size, 'literal beyond output')
            output.append(byte())
        offset = 1
        while True:
            offset = offset * 2 + bit()
            need(offset <= 0x1000002, 'invalid offset prefix')
            if bit():
                break
        if offset == 2:
            offset = last
        else:
            offset = ((offset - 3) * 256 + byte()) & 0xffffffff
            if offset == 0xffffffff:
                break
            offset += 1
            last = offset
        length = bit() * 2 + bit()
        if length == 0:
            length = 1
            while True:
                length = length * 2 + bit()
                need(length <= size, 'oversize copy prefix')
                if bit():
                    break
            length += 2
        length += (1 if offset > 0xd00 else 0) + 1
        need(0 < offset <= len(output) and length <= size - len(output), 'invalid backreference')
        for _ in range(length):
            output.append(output[-offset])
    need(position == len(data) and len(output) == size, 'compressed/output length mismatch')
    return bytes(output)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--gs-input', required=True, type=Path)
    parser.add_argument('--maps', required=True, type=Path)
    parser.add_argument('--avatar-manifest', required=True, type=Path)
    args = parser.parse_args()
    root = Path(__file__).resolve().parent
    manifest = json.loads((root / 'sources.json').read_text())
    avatar = json.loads((root / 'avatar-profile.json').read_text())
    originals = {}
    for entry in manifest['files']:
        path = Path(entry['path'])
        need(not path.is_absolute() and '..' not in path.parts, 'unsafe source path')
        data = bounded(args.gs_input / path, 1024 * 1024)
        need(len(data) == entry['bytes'] and blob(data) == entry['gitBlob'] and sha(data) == entry['sha256'], 'source identity mismatch: ' + str(path))
        originals[str(path)] = data

    auto = originals['script/global/autoexec.lua'].decode('gbk')
    lines = auto.splitlines()
    need('AddNpcMz()' in lines[60] and not lines[60].lstrip().startswith('--'), 'missing enabled call')
    tuples = re.findall(r'CreateNpc\("新手练功木桩",\s*"新手练功木桩",\s*108,\s*(\d+),\s*(\d+)\)', auto)
    need(tuples == [('1451', '3190'), ('1444', '3190'), ('1444', '3200'), ('1451', '3200')], 'source spawn-call tuples differ')
    need(b'World_108=1' in originals['maps/worldset_1.ini'].splitlines(), 'missing worldset declaration')
    need('108=江南区\\泉州府北'.encode('gbk') in originals['maps/map_list.ini'].splitlines(), 'map path mismatch')
    rows = originals['settings/skill/skills.txt'].decode('gbk').splitlines()
    header = rows[0].split('\t')
    matches = [dict(zip(header, line.split('\t'))) for line in rows[1:] if line.split('\t')[0] == '1']
    need(len(matches) == 1, 'skill1 not unique')
    expected = {'Name': '空手普通攻击', 'MaxLevel': '1', 'Series': '7', 'DamageType': '0', 'CastInCity': '0', 'UseAR': '1', 'MissleID': '74', 'UseRange': '96', 'ValidObject': '456'}
    need(all(matches[0][key] == value for key, value in expected.items()), 'selected skill fields differ')

    package = manifest['package']
    raw = bounded(args.maps, package['archiveBytes'])
    need(len(raw) == package['archiveBytes'] and sha(raw) == package['archiveSha256'], 'package identity mismatch')
    need(raw[:4] == b'KAPK', 'package signature')
    count, index, data_at, crc = struct.unpack_from('<4I', raw, 4)
    need(32 <= data_at <= index and index + count * 16 == len(raw), 'package directory bounds')
    need(zlib.crc32(raw[index:]) == crc, 'package directory CRC')
    entries = [struct.unpack_from('<4I', raw, index + i * 16) for i in range(count)]
    need(all(a[0] < b[0] for a, b in zip(entries, entries[1:])), 'directory IDs unordered')
    by_id = {entry[0]: entry for entry in entries}
    for entry in package['entries']:
        file_id = filename_id(entry['path'])
        need(file_id == int(entry['fileId'], 16), 'path hash differs')
        found = by_id[file_id]
        need(found == (file_id, entry['offset'], entry['decodedBytes'], int(entry['flags'], 16)), 'entry metadata differs')
        _, start, size, flags = found
        stored = flags & 0x7ffffff
        need(flags >> 28 == 2 and data_at <= start <= index and stored <= index - start and size <= 1024 * 1024, 'unsupported entry')
        decoded = decode_method2(raw[start:start + stored], size)
        need(sha(decoded) == entry['sha256'], 'decoded entry identity mismatch')

    data = bounded(args.avatar_manifest, 4 * 1024 * 1024)
    identity = avatar['provenance']['manifest']
    need(len(data) == identity['bytes'] and blob(data) == identity['gitBlob'] and sha(data) == identity['localSha256'], 'avatar manifest identity mismatch')
    need(len(avatar['missingResources']) == 6 and sum(x['bytes'] for x in avatar['missingResources']) == 1727592, 'resource closure totals differ')
    need({x['alias'] for x in avatar['animationAvailability']['core']} == {'idle', 'attack', 'hurt', 'death'}, 'core clip records differ')
    for entry in avatar['animationAvailability']['core']:
        need(entry['source'] in data.decode('utf8') and entry['sha256'] in data.decode('utf8'), 'recorded clip absent from verified manifest')
    print(json.dumps({'status': 'PASS', 'gsOriginalFiles': len(originals), 'verifiedPackageEntries': len(package['entries']), 'map108CreateNpcStatements': len(tuples), 'selectedSkillRows': len(matches), 'verifiedAvatarManifests': 1, 'coreClipRecords': 4, 'avatarAssetBytesDownloadedOrRehashed': 0, 'originalGsExecuted': False, 'runtimeOrRenderingAccepted': False}, indent=2))


if __name__ == '__main__':
    main()
