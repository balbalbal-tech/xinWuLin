"""Strict structure only. Does not prove process exit or loaded PE identity."""
import json
LABELS=['modal_open_actual_Main_properties','close_clear_pending','unknown_and_new_State_admission','actual_receive_negative_fences']
BANNER='Godot Engine v4.6.3.stable.mono.official.7d41c59c4 - https://godotengine.org'
def require(b,message):
 if not b:raise ValueError(message)
def pairs(items):
 d={}
 for k,v in items:require(k not in d,'duplicate key');d[k]=v
 return d
def reject_constant(value):raise ValueError('nonfinite')
def verify(raw):
 require(type(raw)is bytes and len(raw)<=65536,'budget/type');lines=raw.decode('utf-8').splitlines()
 require(len(lines)==8 and lines[:2]==[BANNER,''],'banner/count/error')
 rows=[json.loads(s,object_pairs_hook=pairs,parse_constant=reject_constant)for s in lines[2:]];last=0
 for name,r in zip(LABELS,rows[:4]):
  require(type(r)is dict and set(r)=={'kind','name','assertions'},'case fields')
  require(r['kind']=='main_method_case'and r['name']==name and type(r['assertions'])is int and last<r['assertions']<10000,'case order/count');last=r['assertions']
 c=rows[4];require(type(c)is dict and set(c)=={'kind','mainFreed','providersFreed','transportDisposed','assertions'},'cleanup fields')
 require(c['kind']=='main_cleanup'and c['mainFreed']is True and c['transportDisposed']is True and type(c['providersFreed'])is int and c['providersFreed']==6 and type(c['assertions'])is int and last<c['assertions']<10000,'cleanup before PASS')
 r=rows[5];expected={'actualMainMethods':True,'syntheticStateAdmission':True,'MainReady':False,'WorldStateDispatch':False,'admitted63076':False,'HostNetwork':False,'actualHudPresentation':False}
 require(type(r)is dict and set(r)=={'kind','cases','assertions',*expected},'final fields')
 require(r['kind']=='NPC1267_DETACHED_MAIN_METHOD_PASS'and r['cases']==LABELS and type(r['assertions'])is int and r['assertions']==c['assertions'],'final')
 require(all(r[k]is v for k,v in expected.items()),'scope');return dict(cases=LABELS,assertions=r['assertions'],cleanup_record_present=True,native_verified=False)
def verify_dual(a,b):require(a==b,'dual mismatch');return verify(a)
