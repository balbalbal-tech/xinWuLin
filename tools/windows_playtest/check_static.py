#!/usr/bin/env python3
"""Bounded bootstrap source checks; never substitutes for PowerShell/Windows QA."""
import ast
import pathlib
import re
import runpy
import subprocess
import sys
import tempfile
from types import SimpleNamespace
from unittest import mock
root = pathlib.Path(__file__).resolve().parents[2]
base = pathlib.Path(sys.argv[1]).resolve()
checks = []
for name in ('business_lua.c', 'wanted_lua.c', 'growth_lua.c'):
    rel = pathlib.Path('server-business/ModernLua/native') / name
    old = (base / rel).read_bytes()
    new = (root / rel).read_bytes()
    macro = b'#define EXPORT __attribute__((visibility("default")))'
    expected = old.replace(macro, b'#if defined(_WIN32)\n#define EXPORT __declspec(dllexport)\n#else\n' + macro + b'\n#endif')
    assert new == expected
    checks.append(name + ': export-macro-only')
for rel in ('.gitattributes', 'scripts/Run-Server.ps1', 'scripts/Run-Client.ps1', 'client/project.godot'):
    assert (root / rel).read_bytes() == (base / rel).read_bytes()
    checks.append(rel + ': unchanged')
for rel in ('build_native_windows.py', 'probe_native.py'):
    ast.parse((root / 'tools/modern_lua_business' / rel).read_text())
    checks.append(rel + ': Python syntax')
builder = runpy.run_path(str(root / 'tools/modern_lua_business/build_native_windows.py'))
# Model localized compiler bytes (invalid UTF-8), not a real Windows compile.
compiler_output = b'MSVC \xd6\xd0\xce\xc4\r\nwarning: \x81\xff\r\n'
for returncode in (0, 2):
    with tempfile.TemporaryDirectory(prefix='windows-bootstrap-log-') as temporary:
        out = pathlib.Path(temporary)
        command = ['cl.exe', '/nologo', '/TC']
        result = SimpleNamespace(returncode=returncode, stdout=compiler_output)
        with mock.patch.object(subprocess, 'run', return_value=result) as run:
            try:
                builder['run_compiler'](command, out)
            except SystemExit as error:
                assert returncode != 0 and 'MSVC failed; see compiler.log.' in str(error)
            else:
                assert returncode == 0, 'compiler failure must stop the build'
            run.assert_called_once_with(command, cwd=out, stdout=subprocess.PIPE,
                                        stderr=subprocess.STDOUT)
        assert (out / 'compiler.log').read_bytes() == compiler_output
        assert not (out / 'business_lua.dll').exists()
    checks.append(f'compiler log: invalid UTF-8 preserved, mocked exit {returncode}')
guide = (root / 'docs/WINDOWS-BUSINESS-PLAYTEST.md').read_text(encoding='utf-8')
assert 'tools/windows_playtest/VALIDATION.json' not in guide
assert 'tools/windows_playtest/DELTA_MANIFEST.json' not in guide
assert '/workspace/' not in guide and 'NOT RUN' in guide
checks.append('guide: self-contained evidence; Windows execution explicitly NOT RUN')
server = (root / 'scripts/Run-BusinessServer.ps1').read_text()
client = (root / 'scripts/Run-BusinessClient.ps1').read_text()
reference = (root / 'tests/StoragePreview/run_focused.py').read_text()
flags = set(re.findall(r"'(--[\w-]+)'", reference.split('cmd=[')[1].split('with (output')[0]))
actual = set(re.findall(r"'(--[\w-]+)'", server))
assert flags == actual, (flags - actual, actual - flags)
assert '--import-' not in server and '--enable-isolated-combat-qa' not in server and '--combat-qa-seed' not in server
assert 'res://Business/Business.tscn' in client and '--business-port' in client
assert 'IPAddress.Loopback' in (root / 'server-business/Online/BusinessServer.cs').read_text()
checks += ['server flags match current ordinary production runner', 'explicit Business scene/port', 'server loopback binding unchanged']
print('\n'.join(checks))
