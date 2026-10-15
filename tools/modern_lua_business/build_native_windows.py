#!/usr/bin/env python3
"""Build our bridge with official Lua sources using an installed MSVC x64 compiler.
No network, install, original GS code, or automatic replacement of existing output.
Run inside an x64 Native Tools prompt for Visual Studio 2022 (MSVC 19.28+).
"""
import argparse
import hashlib
import json
import os
import pathlib
import platform
import shutil
import struct
import subprocess
import sys
import tarfile

SHA256 = '1c4b4068d67061f2a2231ad2b5422e77acea1487ea9890f6320af614f4373dce'
URL = 'https://www.lua.org/ftp/lua-5.5.1.tar.gz'
EXCLUDED = {'lua.c', 'luac.c', 'linit.c', 'lbaselib.c', 'lcorolib.c', 'ldblib.c',
            'liolib.c', 'lmathlib.c', 'loadlib.c', 'loslib.c', 'lutf8lib.c'}

def run_compiler(command, out, log_name="compiler.log"):
    # Localized MSVC output may use a Windows code page rather than UTF-8.
    # Preserve both streams as raw bytes, in emission order, even on failure.
    result = subprocess.run(command, cwd=out, stdout=subprocess.PIPE,
                            stderr=subprocess.STDOUT)
    (out / log_name).write_bytes(result.stdout)
    if result.returncode:
        raise SystemExit('MSVC failed; see ' + log_name + '. Use a new output directory after correcting it.')

def build_command(root, source, library):
    bridges = [root / 'server-business/ModernLua/native' / name
               for name in ('business_lua.c', 'wanted_lua.c', 'growth_lua.c',
                            'event_lua.c', 'armory_watch_lua.c', 'isolate_init_lua.c',
                            'local_calendar.c')]
    sources = bridges + [f for f in sorted(source.glob('*.c')) if f.name not in EXCLUDED]
    # Compile C, not C++; /MT avoids a separate MSVC runtime DLL deployment.
    # Do NOT set LUA_BUILD_AS_DLL: the Lua core is private in this one bridge DLL.
    command = ['cl.exe', '/nologo', '/TC', '/std:c11', '/O2', '/MT', '/W3', '/LD',
               '/D_CRT_SECURE_NO_WARNINGS', '/I' + str(source)]
    command += [str(f) for f in sources]
    command += ['/link', '/MACHINE:X64', '/OUT:' + str(library)]
    return bridges, command

def module_loader_command(root, source, library):
    native = root / 'server-business/ModernLua/native'
    # Separate private Lua core: no lua_State/allocator crosses the two DLLs.
    excluded = EXCLUDED - {'lbaselib.c', 'lmathlib.c'}
    bridge = native / 'module_loader_lua.c'
    sources = [bridge] + [f for f in sorted(source.glob('*.c')) if f.name not in excluded]
    command = ['cl.exe', '/nologo', '/TC', '/std:c11', '/O2', '/MT', '/W3', '/LD',
               '/D_CRT_SECURE_NO_WARNINGS', '/I' + str(source)]
    command += [str(f) for f in sources]
    command += ['/link', '/MACHINE:X64', '/OUT:' + str(library)]
    return [bridge, native / 'module_loader_ini.inc'], command

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--archive', type=pathlib.Path, required=True)
    p.add_argument('--output', type=pathlib.Path, required=True)
    p.add_argument('--with-module-loader', action='store_true', help='also build optional fixed_module_lua.dll with its private Lua core')
    args = p.parse_args()
    if os.name != 'nt' or struct.calcsize('P') != 8 or platform.machine().lower() not in ('amd64', 'x86_64'):
        p.error('requires Windows x64 and x64 Python')
    if sys.version_info < (3, 12):
        p.error('requires Python 3.12+ for safe source extraction')
    if os.environ.get('VSCMD_ARG_TGT_ARCH', '').lower() != 'x64' or not shutil.which('cl.exe'):
        p.error('open the x64 Native Tools Command Prompt for your installed Visual Studio; requires VSCMD_ARG_TGT_ARCH=x64 and cl.exe on PATH')
    if os.environ.get('CL') or os.environ.get('_CL_'):
        p.error('clear CL and _CL_ compiler override variables for a reproducible build')
    archive = args.archive.resolve(strict=True)
    if hashlib.sha256(archive.read_bytes()).hexdigest() != SHA256:
        p.error('official Lua 5.5.1 source archive SHA-256 mismatch')
    out = args.output.resolve()
    out.mkdir(parents=True, exist_ok=False)
    build = out / 'source-verified'
    build.mkdir()
    with tarfile.open(archive, 'r:gz') as tar:
        for member in tar.getmembers():
            if not (member.isfile() or member.isdir()) or not (build / member.name).resolve().is_relative_to(build):
                raise ValueError('unsafe source archive member')
        tar.extractall(build, filter='data')
    root = pathlib.Path(__file__).resolve().parents[2]
    source = build / 'lua-5.5.1' / 'src'
    library = out / 'business_lua.dll'
    bridges, command = build_command(root, source, library)
    run_compiler(command, out)
    subprocess.run([sys.executable, str(root / 'tools/modern_lua_business/probe_native.py'),
                    '--library', str(library), '--report', str(out / 'probe.json'),
                    '--require-optional'], check=True)
    module_report = None
    if args.with_module_loader:
        module_library = out / 'fixed_module_lua.dll'
        module_sources, module_command = module_loader_command(root, source, module_library)
        module_hashes = {f.name: hashlib.sha256(f.read_bytes()).hexdigest() for f in module_sources}
        run_compiler(module_command, out, 'module-loader-compiler.log')
        subprocess.run([sys.executable, str(root / 'tools/modern_lua_business/probe_native.py'),
                        '--library', str(module_library), '--kind', 'module-loader',
                        '--report', str(out / 'module-loader-probe.json')], check=True)
        module_report = {'librarySha256': hashlib.sha256(module_library.read_bytes()).hexdigest(),
                         'sources': module_hashes, 'command': module_command,
                         'probe': 'symbols only; no callbacks executed'}
    shutil.copyfile(build / 'lua-5.5.1/doc/readme.html', out / 'LUA-5.5.1-README.html')
    report = {'lua': '5.5.1', 'sourceUrl': URL, 'sourceSha256': SHA256,
              'librarySha256': hashlib.sha256(library.read_bytes()).hexdigest(),
              'bridges': {f.name: hashlib.sha256(f.read_bytes()).hexdigest() for f in bridges},
              'command': command, 'moduleLoader': module_report, 'optionalBridgeProbe': 'required', 'windowsNativeProbe': 'passed', 'gameplayTested': False}
    (out / 'build.json').write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps(report, indent=2))

if __name__ == '__main__':
    main()
