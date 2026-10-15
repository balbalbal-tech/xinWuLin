"""Pure command/export-rule checks; does not invoke MSVC or execute Lua."""
import ast
import importlib.util
import pathlib
import types
root = pathlib.Path(__file__).resolve().parents[2]
path = root / 'tools/modern_lua_business'
spec = importlib.util.spec_from_file_location('probe', path / 'probe_native.py')
p = importlib.util.module_from_spec(spec); spec.loader.exec_module(p)
checks = 0
def check(value):
    global checks
    assert value
    checks += 1
def rejects(action):
    try: action()
    except RuntimeError: return True
    return False
class Function:
    def __init__(self, value=1): self.value = value
    def __call__(self): return self.value
names = {'event_lua_api_version','event_lua_create','event_lua_watch_support',
         'armory_watch_api_version','armory_watch_create',
         'isolate_init_api_version','isolate_init_create',
         'event_lua_preexport_support','event_lua_register_string_watch'}
old = types.SimpleNamespace()
r = p.optional_exports(old, names)
check(all(row['status']=='absent' for row in r.values()))
check(rejects(lambda: p.optional_exports(old, names, True)))
complete = types.SimpleNamespace(**{name:Function() for name in names})
check(all(row['status']=='complete' for row in p.optional_exports(complete,names,True).values()))
partial = types.SimpleNamespace(event_lua_api_version=Function())
check(p.optional_exports(partial,names)['eventDefinitions']['status']=='partial')
check(rejects(lambda: p.optional_exports(partial,names,True)))
complete.event_lua_api_version = Function(2)
check(rejects(lambda: p.optional_exports(complete,names)))
complete.event_lua_api_version = Function()
new_names = names | {'event_lua_gdata_support','event_lua_gdata_get','armory_gdata_support','armory_gdata_inspect','armory_gdata_show'}
r = p.optional_exports(complete,new_names)
check(r['eventGdata']['status']=='absent' and r['armoryGdata']['status']=='absent')
check(rejects(lambda: p.optional_exports(complete,new_names,True)))
for name in new_names-names: setattr(complete,name,Function())
check(all(row['status']=='complete' for row in p.optional_exports(complete,new_names,True).values()))
source=(path/'build_native_windows.py').read_text()
tree=ast.parse(source)
strings={node.value for node in ast.walk(tree) if isinstance(node,ast.Constant) and isinstance(node.value,str)}
check({'event_lua.c','armory_watch_lua.c','business_lua.c','wanted_lua.c','growth_lua.c','isolate_init_lua.c'} <= strings)
check('--require-optional' in strings)
check('optionalBridgeProbe' in strings)
# New bridges use only table/string library open functions, retained by builder.
ns={}; exec(compile(ast.Module(body=[node for node in tree.body if isinstance(node,ast.Assign)],type_ignores=[]),'constants','exec'),ns)
check('lstrlib.c' not in ns['EXCLUDED'] and 'ltablib.c' not in ns['EXCLUDED'])
check(p.optional_exports(old,set()) == {})
spec = importlib.util.spec_from_file_location('builder', path / 'build_native_windows.py')
builder = importlib.util.module_from_spec(spec); spec.loader.exec_module(builder)
import tempfile
with tempfile.TemporaryDirectory() as temporary:
    folder=pathlib.Path(temporary)
    for name in ('lua.c','luac.c','lstrlib.c','ltablib.c','lapi.c'): (folder/name).touch()
    bridges, command = builder.build_command(root,folder,folder/'business_lua.dll')
    check(len(bridges)==6 and all(str(bridge) in command for bridge in bridges))
    check(str(folder/'lstrlib.c') in command and str(folder/'ltablib.c') in command)
    check(str(folder/'lua.c') not in command and str(folder/'luac.c') not in command)
    check('/TC' in command and '/MACHINE:X64' in command and '/DLUA_BUILD_AS_DLL' not in command)
print(f'PASS {checks} command/export-rule checks; no Windows compiler executed')
