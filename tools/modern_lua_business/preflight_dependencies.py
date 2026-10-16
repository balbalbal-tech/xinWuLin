#!/usr/bin/env python3
"""Read-only fixed-source Lua dependency scan; never loads or executes Lua."""
import argparse
from collections import deque
import hashlib
import json
from pathlib import Path
import re


def normalize(path):
    parts = path.replace('\\', '/').strip('/').split('/')
    if not parts or any(x in ('', '.', '..') for x in parts) or any(':' in x or '\0' in x for x in parts):
        raise ValueError('unsafe dependency path')
    return '/'.join(parts).lower()


def oid(data):
    return hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest()


def tokens(data):
    """Skip comments; keep quoted/long strings atomic, including across lines."""
    s = data.decode('latin1')
    i, line = 0, 1
    while i < len(s):
        start, startline = i, line
        if s[i].isspace():
            line += s[i] == '\n'; i += 1; continue
        comment = s.startswith('--', i)
        at = i + 2 if comment else i
        long = re.match(r'\[(=*)\[', s[at:])
        if long:
            close = ']' + long[1] + ']'
            end = s.find(close, at + len(long[0]))
            if end < 0:
                raise ValueError('unterminated long string/comment at line ' + str(line))
            i = end + len(close)
            line += s[start:i].count('\n')
            if not comment:
                yield ('string', s[at + len(long[0]):end].encode('latin1'), startline)
            continue
        if comment:
            end = s.find('\n', i)
            i = len(s) if end < 0 else end
            continue
        if s[i] in ('"', "'"):
            quote = s[i]; i += 1; value = bytearray()
            while i < len(s) and s[i] != quote:
                ch = s[i]; i += 1
                if ch == '\\':
                    if i == len(s): raise ValueError('unterminated escape')
                    ch = s[i]; i += 1
                    if ch.isascii() and ch.isdigit():
                        digits = ch
                        while i < len(s) and len(digits) < 3 and s[i] in '0123456789':
                            digits += s[i]; i += 1
                        n = int(digits)
                        if n > 255: raise ValueError('decimal escape outside byte range')
                        value.append(n); continue
                    ch = {'a':'\a','b':'\b','f':'\f','n':'\n','r':'\r','t':'\t','v':'\v'}.get(ch, ch)
                value.extend(ch.encode('latin1'))
            if i == len(s): raise ValueError('unterminated quoted string')
            i += 1; line += s[start:i].count('\n')
            yield ('string', bytes(value), startline); continue
        name = re.match(r'[A-Za-z_][A-Za-z_0-9]*', s[i:])
        if name:
            i += len(name[0]); yield ('name', name[0], startline); continue
        i += 1; yield ('symbol', s[start:i], startline)


def dependencies(data, encoding):
    ts = list(tokens(data))
    for i, (kind, name, line) in enumerate(ts):
        if kind != 'name' or name not in ('Include', 'Import'): continue
        if i and ts[i-1][1] in ('.', ':', 'function'): continue
        if i+1 >= len(ts) or ts[i+1][1] != '(': continue
        if i+3 < len(ts) and ts[i+2][0] == 'string' and ts[i+3][1] == ')':
            try:
                yield dict(line=line, kind=name, target=normalize(ts[i+2][1].decode(encoding)))
            except (UnicodeError, ValueError):
                yield dict(line=line, kind=name, reason='literal_path_not_decodable_or_safe')
        else:
            yield dict(line=line, kind=name, reason='nonliteral_arguments')


def scan(source_root, index, roots, encoding='cp936', reader_paths=None):
    catalog = {}
    for row in index:
        path = row.get('gs_path', row.get('path'))
        blob = row.get('git_blob', row.get('blob'))
        key = normalize(path)
        if not isinstance(blob, str) or not re.fullmatch('[0-9a-f]{40}', blob): raise ValueError('invalid Git blob for ' + key)
        file = row.get('file', path.replace('\\', '/').lstrip('/'))
        normalize(file)  # Never trust a catalog path as arbitrary filesystem access.
        if key in catalog and catalog[key] != (blob, file): raise ValueError('conflicting index path ' + key)
        catalog[key] = (blob, file)
    queue = deque(normalize(p) for p in roots)
    seen, nodes, edges, dynamic, missing = set(), [], [], [], []
    source_root = Path(source_root).resolve()
    while queue:
        path = queue.popleft()
        if path in seen: continue
        seen.add(path)
        if path not in catalog:
            missing.append(dict(path=path, reason='not_in_fixed_index')); continue
        blob, file = catalog[path]
        local = (source_root / file.replace('\\', '/')).resolve()
        if not local.is_relative_to(source_root): raise ValueError('source escapes root')
        if not local.is_file():
            missing.append(dict(path=path, reason='source_file_missing', expected_blob=blob)); continue
        data = local.read_bytes(); actual = oid(data)
        if actual != blob:
            missing.append(dict(path=path, reason='git_blob_mismatch', expected_blob=blob, actual_blob=actual)); continue
        nodes.append(dict(path=path, blob=blob, bytes=len(data)))
        try: found = list(dependencies(data, encoding))
        except ValueError as error:
            dynamic.append(dict(source=path, reason='lexical_scan_incomplete', detail=str(error))); continue
        for edge in found:
            edge['source'] = path
            if 'target' in edge: edges.append(edge); queue.append(edge['target'])
            else: dynamic.append(edge)
    coverage = None
    if reader_paths is not None:
        allowed = {normalize(p) for p in reader_paths}
        coverage = dict(scope='declared path list only; not actual reader execution', missing=sorted(seen-allowed))
    return dict(scope='potential lexical closure, including function bodies; not proof of top-level execution',
                roots=[normalize(p) for p in roots], nodes=nodes, edges=edges, dynamic=dynamic, missing=missing,
                reader_coverage=coverage, complete=not missing and not dynamic and (coverage is None or not coverage['missing']))


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--source-root', type=Path, required=True)
    p.add_argument('--index', type=Path, required=True, help='JSON array: path/blob or gs_path/git_blob; optional relative file')
    p.add_argument('--root', action='append', required=True)
    p.add_argument('--path-encoding', default='cp936')
    p.add_argument('--reader-paths', type=Path, help='optional declared JSON path array; does not execute a reader')
    p.add_argument('--paths-output', type=Path, help='JSON path array for the actual aggregate reader preflight')
    p.add_argument('--output', type=Path, required=True)
    a = p.parse_args()
    result = scan(a.source_root, json.loads(a.index.read_text(encoding='utf-8')), a.root, a.path_encoding,
                  None if a.reader_paths is None else json.loads(a.reader_paths.read_text(encoding='utf-8')))
    a.output.write_text(json.dumps(result, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')
    if a.paths_output:
        paths = sorted({x['path'] for x in result['nodes']} | {x['path'] for x in result['missing']})
        a.paths_output.write_text(json.dumps(['\\'+x.replace('/', '\\') for x in paths], ensure_ascii=False, indent=2)+'\n', encoding='utf-8')
    print(json.dumps({key: len(result[key]) for key in ('nodes','edges','dynamic','missing')}))
    return 0 if result['complete'] else 2


if __name__ == '__main__':
    raise SystemExit(main())
