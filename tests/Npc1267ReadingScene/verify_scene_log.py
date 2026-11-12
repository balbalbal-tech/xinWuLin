"""Bounded strict log parser only. Acceptance here is NOT native execution proof."""
import json,math
BANNER='Godot Engine v4.6.3.stable.mono.official.7d41c59c4 - https://godotengine.org'
PREFIXES=['reading_four_pages_explicit_confirmation_close_','pending_close_reopen_send_failure_','native_focus_notification_unknown_','actual_view_clock_boundaries_']
LABELS=[p+str(w) for w in [960,1280] for p in PREFIXES]
LAYOUTS=[['first_page_wait','page_0','page_1','page_2','page_3','confirmation'],['first_page_wait'],['first_page_wait'],['first_page_wait','first_page_wait']]
POINTERS=[12,10,11,17];PENDING=[1,1,1,2]
TARGETS={'阅读接取对白','确认本页','确认接取','关闭','核验提交'}
def need(v,why):
 if not v:raise ValueError(why)
def pairs(rows):
 d={}
 for k,v in rows:need(k not in d,'duplicate JSON field');d[k]=v
 return d
def integer(v,low=0,high=1000000):return type(v)is int and low<=v<=high
def rect(v):return isinstance(v,list)and len(v)==4 and all(type(x)in(int,float)and math.isfinite(x)and abs(x)<=1000000 for x in v)and v[2]>0 and v[3]>0
def exact(d,keys):need(set(d)==set(keys),'unexpected JSON field set')
def verify(data):
 need(isinstance(data,bytes)and len(data)<=131072,'combined log128KiB cap');need(data.endswith(b'\n'),'truncated log')
 text=data.decode('utf-8',errors='strict');lines=text.splitlines();need(lines and lines[0]==BANNER,'fixed engine banner first')
 cases=[];last_assertions=0;final=None;json_bytes=0;ptr=0;pending=0;layouts=[];observations=0
 for line in lines[1:]:
  if not line:continue
  need(final is None,'record after final marker')
  need(line.startswith('{'),'unexpected engine output or non-JSON record')
  json_bytes+=len(line.encode('utf-8'))+1;need(json_bytes<=65536,'fixture log64KiB cap')
  d=json.loads(line,object_pairs_hook=pairs,parse_constant=lambda x:(_ for _ in ()).throw(ValueError('nonfinite JSON')))
  need(type(d)is dict and isinstance(d.get('kind'),str),'record kind missing');kind=d['kind'];need(kind!='NPC1267_SCENE_FAIL','explicit scene failure')
  if kind=='scene_case':
   exact(d,['kind','name','assertions']);need(len(cases)<8 and d['name']==LABELS[len(cases)],'missing duplicate extra or out-of-order case')
   need(integer(d['assertions'],1)and d['assertions']>last_assertions,'nonincreasing case assertions')
   i=len(cases)%4;need(ptr==POINTERS[i]and pending==PENDING[i]and layouts==LAYOUTS[i],'missing extra or unordered observations for case')
   cases.append(d['name']);last_assertions=d['assertions'];ptr=pending=0;layouts=[]
  elif kind=='NPC1267_SCENE_PASS':
   exact(d,['kind','cases','assertions','sourcePages','actualControls','viewportPointerInput','injectedNativeFocusNotification','syntheticClockAndReplies','HostStoreMainNetwork','osPointerFocus','pixelRendering'])
   need(cases==LABELS and d['cases']==LABELS and ptr==pending==0 and not layouts,'final case list incomplete or extra observations')
   need(integer(d['assertions'],1)and d['assertions']>last_assertions,'final assertion count');need(type(d['sourcePages'])is int and d['sourcePages']==4,'source page count')
   for k in ['actualControls','viewportPointerInput','injectedNativeFocusNotification','syntheticClockAndReplies']:need(d[k]is True,'required scene scope flag')
   for k in ['HostStoreMainNetwork','osPointerFocus','pixelRendering']:need(d[k]is False,'unsupported scene scope claim')
   final=d
  elif kind=='pointer':
   exact(d,['kind','target','bounds','viewport','Disabled']);need(d['target']in TARGETS and type(d['Disabled'])is bool and rect(d['bounds'])and rect(d['viewport']),'pointer shape')
   need(d['viewport']==[0,0,960 if len(cases)<4 else 1280,540 if len(cases)<4 else 720],'actual viewport dimensions')
   ptr+=1;observations+=1
  elif kind=='layout':
   exact(d,['kind','stage','text','body','panel','confirm','dismiss','viewport','lines','visible','fontSize','minimum'])
   need(d['stage']in set(sum(LAYOUTS,[]))and isinstance(d['text'],str)and len(d['text'])<=8192,'layout stage/text')
   need(all(rect(d[k])for k in ['body','panel','confirm','dismiss','viewport']),'layout rectangle')
   need(integer(d['lines'],1)and d['visible']==d['lines']and type(d['visible'])is int and integer(d['fontSize'],1,256),'layout line/font count')
   need(isinstance(d['minimum'],list)and len(d['minimum'])==2 and all(type(x)in(int,float)and math.isfinite(x)and 0<=x<=1000000 for x in d['minimum']),'layout minimum')
   need(d['viewport']==[0,0,960 if len(cases)<4 else 1280,540 if len(cases)<4 else 720],'actual viewport dimensions')
   layouts.append(d['stage']);observations+=1
  elif kind=='pending_begin':
   exact(d,['kind','text','localRemaining','retainedSnapshot']);need(d['retainedSnapshot']is True and type(d['localRemaining'])is int and d['localRemaining']==118999,'pending reading state')
   need(isinstance(d['text'],str)and len(d['text'])<=8192 and all(x in d['text']for x in ['等待来源对白','本地剩余上界约119秒','写入请求在途'])and'到访原landmark8'not in d['text'],'pending reading text')
   pending+=1;observations+=1
  else:raise ValueError('unexpected record kind')
  need(observations<=130,'extra observations')
 need(final is not None and cases==LABELS,'missing final marker or case')
 return dict(status='STRICT_LOG_STRUCTURE_ONLY',cases=cases,assertions=final['assertions'],fixture_log_bytes=json_bytes,observations=observations,native_execution_verified=False,requires_independent_exit_identity_and_preservation=True)

def verify_dual(stdout,engine_log):
 need(isinstance(stdout,bytes)and isinstance(engine_log,bytes),'two raw log streams required')
 need(len(stdout)+len(engine_log)<=131072,'combined two-log128KiB cap')
 need(stdout==engine_log,'engine log and captured stdout differ')
 result=verify(stdout);result.update(two_logs_equal=True,combined_raw_log_bytes=len(stdout)+len(engine_log))
 return result
