#!/usr/bin/env python3
"""Read only the source-evidenced LuaMgr script.bin container. Never executes Lua.
Original source: LuaMgr.ReadAllScriptIndex/ReadScriptIndex, Utils uint7 and Unity Utils0.
Audit validation is stricter than the original: duplicate names, overflows and tails fail closed.
"""
from __future__ import annotations
import argparse
from collections import Counter
import hashlib
import json
import math
from pathlib import Path
import re
import zlib

EXPECTED_SHA256 = 'ececaca03d542ecc22567c10d0bbfa2f3489487cfa1593a25ac63ed18b9ca1e3'
EXPECTED_BYTES = 60611
MAX_INPUT = 8 * 1024 * 1024
MAX_DECODED = 16 * 1024 * 1024
MAX_ENTRIES = 100000

class FormatError(ValueError):
    pass

def sha(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()

class Reader:
    def __init__(self, data: bytes):
        self.data, self.pos = data, 0
    def take(self, count: int) -> bytes:
        if count < 0 or count > len(self.data) - self.pos:
            raise FormatError(f'truncated field at offset {self.pos}: requested {count}')
        result = self.data[self.pos:self.pos + count]
        self.pos += count
        return result
    def uint7(self) -> int:
        value = 0
        for shift in range(0, 35, 7):
            byte = self.take(1)[0]
            if shift == 28 and byte > 7:
                raise FormatError('uint7 exceeds positive Int32 body length')
            value |= (byte & 127) << shift
            if byte < 128:
                if shift and byte == 0:
                    raise FormatError('noncanonical uint7 length')
                return value
        raise FormatError('unterminated uint7')

def decompress(data: bytes, maximum: int = MAX_DECODED) -> tuple[bytes, str]:
    if not data or len(data) > MAX_INPUT:
        raise FormatError('empty or oversized input')
    if data.startswith(b'version https://git-lfs.github.com/spec/v1'):
        raise FormatError('Git LFS pointer is not a script payload')
    for kind, bits in [('deflate', -15), ('gzip', 31)]:
        obj = zlib.decompressobj(bits)
        try:
            raw = obj.decompress(data, maximum + 1)
        except zlib.error:
            continue
        if len(raw) > maximum or obj.unconsumed_tail:
            raise FormatError('decoded byte budget exceeded')
        if not obj.eof:
            continue  # A raw directory may resemble an incomplete deflate stream.
        if obj.unused_data:
            raise FormatError('trailing bytes after compressed stream')
        return raw, kind
    if len(data) > maximum:
        raise FormatError('raw byte budget exceeded')
    return data, 'none'

def index_directory(raw: bytes) -> tuple[list[dict], int]:
    reader = Reader(raw)
    rows, seen, total = [], set(), 0
    while True:
        offset = reader.pos
        name_length = reader.take(1)[0]
        if name_length == 0:
            break
        if len(rows) >= MAX_ENTRIES:
            raise FormatError('entry count budget exceeded')
        name_bytes = reader.take(name_length)
        try:
            name = name_bytes.decode('utf-8', errors='strict')
        except UnicodeDecodeError as error:
            raise FormatError('invalid UTF-8 directory name') from error
        if not name or any(ord(c) < 32 or ord(c) == 127 for c in name):
            raise FormatError('empty/control-containing directory name')
        if name in seen:
            raise FormatError('duplicate logical name: ' + name)
        seen.add(name)
        length = reader.uint7()
        if total + length > MAX_DECODED:
            raise FormatError('cumulative body budget exceeded')
        rows.append({'name': name, 'indexOffset': offset, 'nameBytes': name_length,
                     'bodyRelativeOffset': total, 'length': length})
        total += length
    index_end = reader.pos
    if index_end + total != len(raw):
        raise FormatError(f'body spans do not consume exact EOF: index={index_end}, bodies={total}, bytes={len(raw)}')
    for row in rows:
        row['offset'] = index_end + row['bodyRelativeOffset']
        body = raw[row['offset']:row['offset'] + row['length']]
        row['sha256'] = sha(body)
    return rows, index_end

def describe_body(body: bytes) -> dict:
    if not body:
        return {'representation': 'empty', 'prefixHex': '', 'text': None}
    result = {'prefixHex': body[:24].hex(), 'text': None}
    if body.startswith(b'\x1bLua'):
        result['representation'] = 'lua-bytecode-signature'
    elif body.startswith(b'\x1bLJ'):
        result['representation'] = 'luajit-bytecode-signature'
    else:
        try:
            text = body.decode('utf-8-sig', errors='strict')
            bad = [c for c in text if (ord(c) < 32 and c not in '\r\n\t') or ord(c) == 127]
            if bad:
                result['representation'] = 'utf8-with-binary-controls-unknown'
            else:
                result.update(representation='utf8-text', text=text)
        except UnicodeDecodeError:
            result['representation'] = 'binary-unknown-not-declared-encrypted'
    counts = Counter(body)
    result['entropyBitsPerByte'] = round(-sum((n/len(body))*math.log2(n/len(body)) for n in counts.values()), 4)
    return result

def audit(path: Path, output: Path) -> dict:
    # One shared input copy: read, never materialize/download/modify it here.
    if path.stat().st_size != EXPECTED_BYTES:
        raise FormatError('payload byte count does not match pinned jx2Res pointer')
    data = path.read_bytes()
    if sha(data) != EXPECTED_SHA256:
        raise FormatError('payload SHA-256 does not match pinned jx2Res pointer')
    raw, compression = decompress(data)
    rows, index_end = index_directory(raw)
    hits = []
    pattern = re.compile(r'scriptable|effectArgs|CreateEffect|PlaySfx|playScript|sfx_|(?:^|[/_])(?:16|373)(?:\D|$)', re.I)
    for row in rows:
        body = raw[row['offset']:row['offset'] + row['length']]
        description = describe_body(body)
        text = description.pop('text')
        row.update(description)
        row['nameSignalOnly'] = bool(pattern.search(row['name']))
        if text is not None:
            for number, line in enumerate(text.splitlines(), 1):
                if pattern.search(line):
                    hits.append({'entry': row['name'], 'line': number, 'text': line[:500],
                                 'meaning': 'literal text occurrence, not validated handler/FX binding'})
    summary = {'sourceRepository': 'balbalbal-tech/jx2Res', 'sourceRevision': '80d85636b0cd82bd5f334a2a6a360f507f4abdb7',
               'sourcePath': 'vn.adnx.jx2/assets/script.bin', 'inputBytes': len(data), 'inputSha256': sha(data),
               'compression': compression, 'decodedBytes': len(raw), 'decodedSha256': sha(raw),
               'indexBytesIncludingTerminator': index_end, 'entryCount': len(rows),
               'bodyBytes': sum(row['length'] for row in rows), 'unreadBytes': 0,
               'representationCounts': dict(Counter(row['representation'] for row in rows)),
               'luaExecuted': False, 'nativeCodeExecuted': False, 'scope': 'outer container + representation inventory only',
               'handlerMeaningValidated': False, 'entries': rows}
    output.mkdir(parents=True, exist_ok=True)
    (output / 'script-index.json').write_text(json.dumps(summary, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')
    (output / 'literal-text-hits.json').write_text(json.dumps(hits, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')
    # Fixed output name only; never trust entry names as filesystem paths.
    (output / 'script-bundle.decoded.bin').write_bytes(raw)
    return summary

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('input', type=Path)
    parser.add_argument('--output', required=True, type=Path)
    args = parser.parse_args()
    result = audit(args.input, args.output)
    print(json.dumps({key: value for key, value in result.items() if key != 'entries'}, ensure_ascii=False, indent=2))

if __name__ == '__main__':
    main()
