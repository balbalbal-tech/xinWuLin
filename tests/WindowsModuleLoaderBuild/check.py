"""Static command/import checks. Does not execute cl or native loader functions."""
import importlib.util
import pathlib
import tempfile
from unittest.mock import patch
ROOT = pathlib.Path(__file__).resolve().parents[2]
def read(name):
    path=ROOT/'tools/modern_lua_business'/f'{name}.py'
    spec=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m
build=read('build_native_windows');probe=read('probe_native')
with tempfile.TemporaryDirectory() as d:
    root=pathlib.Path(d);src=root/'lua';src.mkdir()
    for name in ['lapi.c','lauxlib.c','lbaselib.c','lmathlib.c','ltablib.c','lstrlib.c','lua.c','luac.c','linit.c','liolib.c','loadlib.c','loslib.c']:(src/name).touch()
    bridges,cmd=build.module_loader_command(root,src,root/'fixed_module_lua.dll')
    actual={pathlib.Path(x).name for x in cmd if x.endswith('.c')}
    assert actual=={'module_loader_lua.c','lapi.c','lauxlib.c','lbaselib.c','lmathlib.c','ltablib.c','lstrlib.c'}
    assert bridges[-1].name=='module_loader_ini.inc'
    assert '/MT' in cmd and not any('LUA_BUILD_AS_DLL' in x for x in cmd)
    assert not any(x.endswith('.lib') for x in cmd)
    native=root/'server-business/ModernLua';native.mkdir(parents=True)
    (native/'Owner.cs').write_text('const string Library="fixed_module_lua"; [DllImport(Library,EntryPoint="module_loader_create")] [DllImport("fixed_module_lua",EntryPoint="module_loader_install_ini")] [DllImport("business_lua",EntryPoint="module_loader_wrong_library")]')
    assert probe.module_loader_exports(root)=={'module_loader_create','module_loader_install_ini'}
    dll=root/'fixed_module_lua.so';dll.write_bytes(b'only-a-test-fixture')
    calls=[]
    class Symbols:
        def __getattr__(self,name):
            calls.append(name)
            def forbidden(*args):raise AssertionError('parameterized symbol was called')
            return forbidden
    with patch.object(probe,'__file__',str(root/'tools/modern_lua_business/probe_native.py')),patch.object(probe.ctypes,'CDLL',return_value=Symbols()):
        result=probe.probe(dll,kind='module-loader')
    assert result['success'] and calls==['module_loader_create','module_loader_install_ini']
    try:probe.module_loader_exports(src)
    except RuntimeError:pass
    else:raise AssertionError('missing imports accepted')
print('PASS: command source selection, DLL isolation, import scoping, symbol-only probe, missing-source guard')
