from pathlib import Path
import ctypes as C,hashlib,json
root=Path('docs/skill695-source-records-20261108');src=root/'source'
inputs=[('skillfunctions.original.lua','2df0ce373692db6a3e2b807351070e50c304bce7'),('695.original.lua','f2a664cae9eed1a7b076724635b706583edb6b9c')]
for name,blob in inputs:
 b=(src/name).read_bytes();assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==blob
lib=C.CDLL('liblua5.4.so.0')
def bind(n,args,ret):
 f=getattr(lib,n);f.argtypes=args;f.restype=ret;return f
new=bind('luaL_newstate',[],C.c_void_p);openlibs=bind('luaL_openlibs',[C.c_void_p],None);close=bind('lua_close',[C.c_void_p],None)
load=bind('luaL_loadbufferx',[C.c_void_p,C.c_char_p,C.c_size_t,C.c_char_p,C.c_char_p],C.c_int)
pcall=bind('lua_pcallk',[C.c_void_p,C.c_int,C.c_int,C.c_int,C.c_longlong,C.c_void_p],C.c_int)
typ=bind('lua_type',[C.c_void_p,C.c_int],C.c_int);getstr=bind('lua_tolstring',[C.c_void_p,C.c_int,C.POINTER(C.c_size_t)],C.c_void_p);getint=bind('lua_tointegerx',[C.c_void_p,C.c_int,C.POINTER(C.c_int)],C.c_longlong);pop=bind('lua_settop',[C.c_void_p,C.c_int],None)
s=new();assert s;openlibs(s)
def string():
 size=C.c_size_t();p=getstr(s,-1,C.byref(size));return C.string_at(p,size.value).decode('ascii')
def run(b,result=False):
 if load(s,b,len(b),b'pinned-695',b't') or pcall(s,0,1 if result else 0,0,0,None):raise RuntimeError(string())
 if not result:return
 t=typ(s,-1)
 if t==3:
  valid=C.c_int();r=getint(s,-1,C.byref(valid));assert valid.value and r==-1
 elif t==4:r=string()
 else:raise AssertionError(t)
 pop(s,-2);return r
try:
 run(b'getn=function(t) return #t end; floor=function(x) return math.tointeger(math.floor(x)) end; Include=function(p) assert(p=="\\\\script\\\\skill\\\\skillfunctions.lua") end; os=nil;io=nil;package=nil;require=nil;dofile=nil;loadfile=nil')
 for name,_ in inputs:run((src/name).read_bytes())
 categories=['SKILL_LEVEL_BASE_ATTRIB','SKILL_LEVEL_COST_ATTRIB','SKILL_LEVEL_MISSLE_ATTRIB','SKILL_MAGIC_DAMAGE_ATTRIB','SKILL_MAGIC_STATE_ATTRIB','SKILL_MAGIC_IMME_ATTRIB']
 rows=[]
 for level in range(1,21):
  for category,name in enumerate(categories):
   for index in range(1,4):
    value=run(f'return GetSkillLevelData("{name}",{index},{level})'.encode(),True)
    rows.append(dict(level=level,category=category,index=index,value=value))
 root.joinpath('generated.json').write_text(json.dumps(dict(engine='system Lua 5.4; explicit getn/floor compatibility',originalGsExecuted=False,rows=rows),indent=2)+'\n')
 print(json.dumps(dict(passed=True,queries=len(rows),originalBlobsVerified=True)))
finally:close(s)
