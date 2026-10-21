"""Execute extracted unchanged original condition functions against explicit mock APIs.
This checks source semantics only, not original-server execution or game authorization.
"""
import ctypes,hashlib,json,re,sys
from pathlib import Path
root=Path(sys.argv[1]); library=Path(sys.argv[2]); report=Path(sys.argv[3])
p=root/'server-business/Online/StarterStory/Resources/original/script/task/global_task/gtask_head.lua'
raw=p.read_bytes(); text=raw.decode('gb18030')
manifest=json.loads((p.parents[4]/'manifest.json').read_text())
entry=next(e for e in manifest['files'] if e['path']=='script/task/global_task/gtask_head.lua')
assert hashlib.sha256(raw).hexdigest()==entry['sha256']
functions=[]
for name in ['check_lv','check_tv','check_ex_task','check_player_route','check_equip']:
 start=text.index('function tGtCondition:'+name+'(')
 ends=[i for token in ['\nfunction ','\ntGtCondition.tConditionType'] if (i:=text.find(token,start+1))>=0]
 functions.append(text[start:min(ends)])
script='''tGtCondition={}; tGtTask={GT_TEMP_TASK_ID=1}
level=1; reborn=0; taskValue=0; taskId=262; priorDone=1; route=0
function gf_GetPlayerRebornCount() return reborn end
function GetLevel() return level end
function GetTask(id) assert(id==3359); return taskValue end
function GetTaskTemp(id) return taskId end
function tGtCondition:check_taskid(id,state) assert(id==taskId-1 and state==1); return priorDone end
function gf_IsPlayerRoute() return route end
function GetPlayerEquipInfo(slot) assert(slot==2); return genre,detail,particular end
'''+ '\n'.join(functions)+'''
assert(tGtCondition:check_lv('1')==1)
assert(tGtCondition:check_lv('2')==nil)
assert(tGtCondition:check_tv('3359','0','1'))
taskValue=1; assert(not tGtCondition:check_tv('3359','0','1'))
assert(tGtCondition:check_ex_task()==1)
priorDone=0; assert(tGtCondition:check_ex_task()==nil)
taskId=0; assert(tGtCondition:check_ex_task()==nil)
assert(tGtCondition:check_player_route('1')==1)
route=1; assert(tGtCondition:check_player_route('1')==nil)
genre=0; detail=0; particular=10015; assert(tGtCondition:check_equip('2','0','0','10015')==1)
particular=10016; assert(tGtCondition:check_equip('2','0','0','10015')==nil)
'''
lib=ctypes.CDLL(str(library.resolve()));lib.luaL_newstate.restype=ctypes.c_void_p
state=lib.luaL_newstate()
for name,args,result in [('luaopen_base',[ctypes.c_void_p],ctypes.c_int),('lua_settop',[ctypes.c_void_p,ctypes.c_int],None),('luaL_loadstring',[ctypes.c_void_p,ctypes.c_char_p],ctypes.c_int),('lua_pcallk',[ctypes.c_void_p,ctypes.c_int,ctypes.c_int,ctypes.c_int,ctypes.c_longlong,ctypes.c_void_p],ctypes.c_int),('lua_tolstring',[ctypes.c_void_p,ctypes.c_int,ctypes.c_void_p],ctypes.c_char_p),('lua_close',[ctypes.c_void_p],None)]:
 f=getattr(lib,name);f.argtypes=args;f.restype=result
try:
 lib.luaopen_base(state);lib.lua_settop(state,0)
 status=lib.luaL_loadstring(state,script.encode())
 if status==0:status=lib.lua_pcallk(state,0,0,0,0,None)
 if status:raise RuntimeError(lib.lua_tolstring(state,-1,None).decode())
 report.write_text(json.dumps({'passed':True,'checks':11,'originalSha256':hashlib.sha256(raw).hexdigest(),'scope':'unchanged extracted Lua functions with mock native APIs; no original server claim'},indent=2))
 print('PASS 11 original Lua condition semantics')
finally:lib.lua_close(state)
