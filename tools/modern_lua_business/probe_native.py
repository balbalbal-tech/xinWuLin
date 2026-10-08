#!/usr/bin/env python3
"""Resolve all current managed bridge imports and run pure version probes only."""
import argparse
import ctypes
import hashlib
import json
import os
import pathlib
import re
import struct


def probe(library):
    library = pathlib.Path(library).resolve(strict=True)
    if struct.calcsize('P') != 8:
        raise RuntimeError('x64 Python required')
    if os.name == 'nt':
        data = library.read_bytes()
        if data[:2] != b'MZ':
            raise RuntimeError('expected Windows PE DLL')
        offset = struct.unpack_from('<I', data, 0x3c)[0]
        if data[offset:offset+4] != b'PE\0\0' or struct.unpack_from('<H', data, offset+4)[0] != 0x8664:
            raise RuntimeError('expected x64 PE DLL')
    root = pathlib.Path(__file__).resolve().parents[2]
    required = set()
    for source in (root / 'server-business/ModernLua').rglob('*.cs'):
        required.update(re.findall(r'EntryPoint\s*=\s*"((?:business|wanted|growth)_lua_\w+)"', source.read_text(encoding='utf-8')))
    if not required:
        raise RuntimeError('managed ABI source missing')
    dll = ctypes.CDLL(str(library))  # cdecl matches every managed DllImport.
    for name in sorted(required):
        getattr(dll, name)
    dll.business_lua_version.argtypes = []
    dll.business_lua_version.restype = ctypes.c_char_p
    version = dll.business_lua_version().decode('ascii')
    if version != 'Lua 5.5.1':
        raise RuntimeError('lua_version_mismatch: ' + version)
    api = {}
    for name in ('wanted_lua_death_api_version', 'wanted_lua_warrant_api_version',
                 'growth_lua_api_version', 'growth_lua_ordinary_api_version'):
        f = getattr(dll, name)
        f.argtypes = []
        f.restype = ctypes.c_int
        api[name] = f()
        if api[name] != 1:
            raise RuntimeError('bridge_api_version_mismatch: ' + name)
    return {'success': True, 'library': str(library), 'sha256': hashlib.sha256(library.read_bytes()).hexdigest(),
            'lua': version, 'exports': sorted(required), 'apiVersions': api,
            'scope': 'load, symbol resolution and pure versions only; no gameplay or callback execution'}

if __name__ == '__main__':
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--library', type=pathlib.Path, required=True)
    p.add_argument('--report', type=pathlib.Path)
    args = p.parse_args()
    result = probe(args.library)
    text = json.dumps(result, indent=2) + '\n'
    if args.report:
        with args.report.open('x', encoding='utf-8') as f:
            f.write(text)
    print(text)
