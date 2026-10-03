#!/usr/bin/env python3
"""Decode script.bin/text.bin without executing Lua, DLLs, or any uploaded program.

text.bin uses the source string_text_list schema. Script pack framing matches
DBMgr's index framing and is byte-validated; its original loader is absent.
"""
from __future__ import annotations
import argparse
import hashlib
from pathlib import Path, PurePosixPath
from decode_unity_worlddb import (DecodeError, Schemas, SOURCE_COMMIT, decompress,
                                  decode_table, indexed_blocks, sha256, write_json)


def decode_scripts(data: bytes):
    raw, compression = decompress(data, 'script.bin')
    records = indexed_blocks(raw, 'script.bin')
    scripts, catalogue = {}, []
    for record in records:
        name = record['name']
        path = PurePosixPath(name)
        if (path.is_absolute() or '..' in path.parts or '\\' in name or
                str(path) != name or not name.endswith('.lua')):
            raise DecodeError(f'Unsafe or unexpected script filename {name!r}')
        # Decode only. Never evaluate or invoke an external Lua runtime.
        content = record['data'].decode('utf-8-sig', errors='strict')
        scripts[name] = content
        catalogue.append({'name': name, 'offset': record['offset'], 'bytes': record['length'],
                          'sha256': sha256(record['data'])})
    return scripts, {'input': {'name': 'script.bin', 'bytes': len(data), 'sha256': sha256(data)},
                     'compression': compression, 'decodedBytes': len(raw), 'decodedSha256': sha256(raw),
                     'fileCount': len(scripts), 'duplicateNames': 0, 'unreadBytes': 0,
                     'loaderSourceStatus': 'missing; index framing independently matches DBMgr and all bytes',
                     'executed': False, 'files': catalogue}


def validate_hotfix(data: bytes, inputs: dict[str, bytes]):
    results, seen = [], set()
    for ordinal, line in enumerate(data.decode('utf-8-sig').splitlines(), 1):
        if not line:
            continue
        parts = line.split(',')
        if len(parts) != 4:
            raise DecodeError(f'hotfix line {ordinal}: expected four fields')
        name, expected_md5, expected_size, version = parts
        if name in seen:
            raise DecodeError(f'hotfix duplicate {name}')
        seen.add(name)
        item = {'name': name, 'md5': expected_md5, 'bytes': int(expected_size), 'version': version,
                'status': 'not_supplied'}
        if name in inputs:
            content = inputs[name]
            actual = hashlib.md5(content).hexdigest()  # Original manifest integrity, not security.
            if actual != expected_md5 or len(content) != int(expected_size):
                raise DecodeError(f'hotfix checksum/size mismatch: {name}')
            item['status'] = 'verified'
        results.append(item)
    return results


def decode_runtime(directory: Path, schemas: Schemas):
    inputs = {name: (directory / name).read_bytes() for name in ('script.bin', 'text.bin', 'worlddb.bin')}
    scripts, script_report = decode_scripts(inputs['script.bin'])
    texts, text_report = decode_table(inputs['text.bin'], schemas.tables['string_text_list'], schemas, 'text.bin')
    hotfix = (directory / 'hotfix.txt').read_bytes()
    manifest = validate_hotfix(hotfix, inputs)
    return scripts, texts, {'formatVersion': 1, 'sourceCommit': SOURCE_COMMIT, 'script': script_report,
                           'text': {'input': {'name': 'text.bin', 'bytes': len(inputs['text.bin']),
                                              'sha256': sha256(inputs['text.bin'])},
                                    'sourceClass': 'string_text_list', **text_report},
                           'hotfix': {'bytes': len(hotfix), 'sha256': sha256(hotfix), 'entries': manifest}}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source-root', type=Path, required=True)
    parser.add_argument('--input-dir', type=Path, required=True)
    parser.add_argument('--catalogue', type=Path, required=True)
    parser.add_argument('--text-output', type=Path)
    parser.add_argument('--scripts-dir', type=Path)
    parser.add_argument('--script-archive', type=Path, help='Optional inert UTF-8 source-text JSON archive for review')
    args = parser.parse_args()
    scripts, texts, report = decode_runtime(args.input_dir, Schemas(args.source_root))
    write_json(args.catalogue, report)
    if args.text_output:
        write_json(args.text_output, {'source': report['text'], 'records': texts})
    if args.script_archive:
        hashes = {entry['name']: entry['sha256'] for entry in report['script']['files']}
        write_json(args.script_archive, {'sourceCommit': SOURCE_COMMIT, 'inputSha256': report['script']['input']['sha256'],
                   'executed': False, 'scripts': [{'path': name, 'sha256': hashes[name], 'sourceText': scripts[name]} for name in sorted(scripts)]})
    if args.scripts_dir:
        for name, content in scripts.items():
            path = args.scripts_dir / name
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_text(content, encoding='utf-8', newline='')
    print(f'Validated {len(scripts)} scripts (not executed), {len(texts)} bootstrap text rows and supplied hotfix checksums')


if __name__ == '__main__':
    main()
