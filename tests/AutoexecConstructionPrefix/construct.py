"""Construct the ordered eight-dependency prefix with no game API mocks or handler calls."""
import ctypes as c, pathlib, re, sys
lua=c.CDLL(str(pathlib.Path(sys.argv[1]).resolve()))
lua.luaL_newstate.restype=c.c_void_p
lua.lua_close.argtypes=[c.c_void_p]
lua.luaL_loadbufferx.argtypes=[c.c_void_p,c.c_char_p,c.c_size_t,c.c_char_p,c.c_char_p];lua.luaL_loadbufferx.restype=c.c_int
lua.lua_pcallk.argtypes=[c.c_void_p,c.c_int,c.c_int,c.c_int,c.c_longlong,c.c_void_p];lua.lua_pcallk.restype=c.c_int
lua.lua_tolstring.argtypes=[c.c_void_p,c.c_int,c.POINTER(c.c_size_t)];lua.lua_tolstring.restype=c.c_void_p
lua.lua_getglobal.argtypes=[c.c_void_p,c.c_char_p];lua.lua_getglobal.restype=c.c_int
lua.lua_settop.argtypes=[c.c_void_p,c.c_int]
lua.luaL_requiref.argtypes=[c.c_void_p,c.c_char_p,c.c_void_p,c.c_int]
state=lua.luaL_newstate()
if not state:raise RuntimeError('lua allocation failed')
try:
 for name,fn in [(b'_G',lua.luaopen_base),(b'table',lua.luaopen_table)]:
  lua.luaL_requiref(state,name,c.cast(fn,c.c_void_p),1);lua.lua_settop(state,0)
 for name in ['01-mission.lua','02-team.lua','03-time.lua','04-string.lua','05-lingshi.lua','06-task-values.lua','07-tongban-strings.lua','08-ktabfile.lua']:
  b=(pathlib.Path(sys.argv[2])/name).read_bytes()
  for status in [lua.luaL_loadbufferx(state,b,len(b),name.encode(),b't')]:
   if status:raise RuntimeError(c.string_at(lua.lua_tolstring(state,-1,None)).decode('utf8','replace'))
  if lua.lua_pcallk(state,0,0,0,0,None):raise RuntimeError(c.string_at(lua.lua_tolstring(state,-1,None)).decode('utf8','replace'))
  functions=re.findall(rb'^function ([A-Za-z_][A-Za-z_0-9]*)\(',b,re.M)
  for fn in functions:
   if lua.lua_getglobal(state,fn)!=6:raise AssertionError(fn)
   lua.lua_settop(state,0)
  print('PASS',name,'actual Lua construction and',len(functions),'global functions; no game APIs installed')
finally:lua.lua_close(state)
