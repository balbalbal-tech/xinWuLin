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


# Optional groups are derived from the checked-out managed imports, not a future
# ABI list. Historical DLLs may lack an entire group or a later extension.
def optional_group(name):
    if name.startswith('local_calendar_'): return 'localCalendar'
    if name.startswith('isolate_init_'): return 'isolateInit'
    if name.startswith('event_lua_preexport_') or name == 'event_lua_register_string_watch': return 'eventPreexport'
    if name.startswith('event_lua_gdata_'): return 'eventGdata'
    if name in ('event_lua_watch_support', 'event_lua_register_watch', 'event_lua_inspect_watch'): return 'eventWatch'
    if name.startswith('event_lua_'): return 'eventDefinitions'
    if name.startswith('armory_gdata_'): return 'armoryGdata'
    if name.startswith('armory_watch_'): return 'armoryWatch'
    return None


def optional_exports(dll, names, require=False):
    groups = {}
    for name in sorted(names):
        group = optional_group(name)
        if group:
            row = groups.setdefault(group, {'present': [], 'missing': []})
            row['present' if hasattr(dll, name) else 'missing'].append(name)
    for group, row in groups.items():
        row['status'] = 'complete' if not row['missing'] else ('partial' if row['present'] else 'absent')
        row['apiVersions'] = {}
        for name in row['present']:
            if name.endswith('_api_version'):
                f = getattr(dll, name)
                f.argtypes = []
                f.restype = ctypes.c_int
                row['apiVersions'][name] = f()
                if row['apiVersions'][name] != 1:
                    raise RuntimeError('optional_bridge_api_version_mismatch: ' + name)
    if require and (not {'eventDefinitions', 'eventWatch', 'armoryWatch'} <= groups.keys()
                    or any(row['missing'] for row in groups.values())):
        raise RuntimeError('optional_bridge_exports_incomplete: ' + json.dumps(groups, sort_keys=True))
    return groups


def module_loader_exports(root):
    names = set()
    for source in (root / 'server-business/ModernLua').rglob('*.cs'):
        text = source.read_text(encoding='utf-8')
        constants = dict(re.findall(r'const\s+string\s+(\w+)\s*=\s*"([^"\n]+)"', text))
        for attribute in re.findall(r'\[DllImport\((.*?)\)\]', text, re.S):
            target = attribute.split(',', 1)[0].strip()
            library = target[1:-1] if target.startswith('"') and target.endswith('"') else constants.get(target)
            if library != 'fixed_module_lua':
                continue
            entry = re.search(r'EntryPoint\s*=\s*"(\w+)"', attribute)
            if not entry:
                raise RuntimeError('module_loader_explicit_entrypoint_required: ' + str(source))
            names.add(entry.group(1))
    if not names:
        raise RuntimeError('module_loader_managed_imports_missing')
    return names


def probe(library, require_optional=False, kind="business"):
    if kind not in ("business", "module-loader"):
        raise ValueError("unknown native library kind")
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
    if kind == 'module-loader':
        names = module_loader_exports(root)
        dll = ctypes.CDLL(str(library))
        for name in sorted(names):
            getattr(dll, name)  # Resolve only. These functions take parameters.
        return {'success': True, 'kind': kind, 'library': str(library),
                'sha256': hashlib.sha256(library.read_bytes()).hexdigest(),
                'exports': sorted(names), 'scope': 'symbol resolution only; no loader functions called'}
    required = set()
    optional = set()
    for source in (root / 'server-business/ModernLua').rglob('*.cs'):
        text = source.read_text(encoding='utf-8')
        required.update(re.findall(r'EntryPoint\s*=\s*"((?:business|wanted|growth)_lua_\w+)"', text))
        optional.update(name for name in re.findall(r'EntryPoint\s*=\s*"(\w+)"', text) if optional_group(name))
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
            'optionalCapabilities': optional_exports(dll, optional, require_optional),
            'scope': 'load, symbol resolution and pure versions only; no gameplay or callback execution'}

if __name__ == '__main__':
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--library', type=pathlib.Path, required=True)
    p.add_argument('--kind', choices=('business', 'module-loader'), default='business')
    p.add_argument('--report', type=pathlib.Path)
    p.add_argument('--require-optional', action='store_true', help='require all optional imports in this source tree (new builds only)')
    args = p.parse_args()
    result = probe(args.library, args.require_optional, args.kind)
    text = json.dumps(result, indent=2) + '\n'
    if args.report:
        with args.report.open('x', encoding='utf-8') as f:
            f.write(text)
    print(text)
