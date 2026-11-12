"""Strict snapshot16 log structure only; not native exit/loaded-identity proof."""
import json,math
BANNER='Godot Engine v4.6.3.stable.mono.official.7d41c59c4 - https://godotengine.org'
CASES=[(w,p,r)for w in (960,1280)for p in ('NotAccepted','Active','Ready','Completed')for r in ('publisher','verifier')]
def need(x,m):
 if not x:raise ValueError(m)
def pairs(items):
 d={}
 for k,v in items:need(k not in d,'duplicate key');d[k]=v
 return d
def rect(r):return type(r)is list and len(r)==4 and all(type(n)in(int,float)and math.isfinite(n)for n in r)and r[2]>0 and r[3]>0
def inside(a,b):return a[0]>=b[0]-.5 and a[1]>=b[1]-.5 and a[0]+a[2]<=b[0]+b[2]+.5 and a[1]+a[3]<=b[1]+b[3]+.5
def verify(raw):
 need(type(raw)is bytes and len(raw)<=65536,'raw budget');lines=raw.decode('utf-8').splitlines();need(lines[:2]==[BANNER,''],'banner');rows=[]
 for l in lines[2:]:
  need(l.startswith('{'),'non-json warning/error');rows.append(json.loads(l,object_pairs_hook=pairs,parse_constant=lambda s:(_ for _ in()).throw(ValueError('nonfinite'))))
 need(len(rows)==81,'exact 16*(layout+3pointer+case)+final');last=0;labels=[]
 for i,(w,phase,role)in enumerate(CASES):
  height=540 if w==960 else 720;vp=[0,0,w,height];name=f'snapshot_{phase}_{role}_{w}';labels.append(name);layout,*rest=rows[i*5:i*5+5];need(set(layout)=={'kind','stage','text','body','panel','confirm','dismiss','viewport','lines','visible','fontSize','minimum'},'layout fields');need(layout['kind']=='layout'and layout['stage']==f'snapshot_{phase}_{role}'and layout['viewport']==vp,'layout order/viewport')
  for k in ['body','panel','confirm','dismiss']:need(rect(layout[k])and inside(layout[k],vp),'bounds')
  need(type(layout['lines'])is int and layout['lines']>0 and layout['visible']==layout['lines'],'visible text');need(type(layout['text'])is str,'text');t=layout['text'];stage={'NotAccepted':'未接取','Active':'进行中','Ready':'到访已记录，尚未提交','Completed':'服务端记录已完成'}[phase]
  need('当前状态：'+stage in t and '不是完整任务历史'in t and '累计经验 '+str(812 if phase=='Completed'else 71)in t and '650'not in t and 'synthetic_scene_reply'not in t,'status/reward text')
  enabled=phase=='NotAccepted'and role=='publisher'or phase=='Ready'and role=='verifier'
  label={'NotAccepted':'阅读接取对白'if role=='publisher'else '前往发布NPC','Active':'进行中','Ready':'核验提交'if role=='verifier'else '前往核验NPC','Completed':'已完成'}[phase]
  for j,p in enumerate(rest[:3]):
   need(set(p)=={'kind','target','bounds','viewport','Disabled'}and p['kind']=='pointer'and p['viewport']==vp,'pointer structure');need(rect(p['bounds'])and inside(p['bounds'],vp),'pointer bounds');need(p['target']==('关闭'if j==2 else label)and type(p['Disabled'])is bool and p['Disabled']==(False if j==2 else not enabled if j==0 else True),'pointer target/disabled')
  case=rest[3];need(set(case)=={'kind','name','assertions'}and case['kind']=='scene_case'and case['name']==name,'case order');n=case['assertions'];need(type(n)is int and last<n<100000,'assertions monotonic');last=n
 final=rows[-1];need(set(final)=={'kind','cases','assertions','sourcePages','actualControls','viewportPointerInput','injectedNativeFocusNotification','syntheticClockAndReplies','HostStoreMainNetwork','osPointerFocus','pixelRendering'},'final fields');need(final['kind']=='NPC1267_SNAPSHOT_SCENE_PASS'and final['cases']==labels and type(final['assertions'])is int and last<final['assertions']<100000 and final['sourcePages']==4,'final pass')
 for k in ['actualControls','viewportPointerInput','syntheticClockAndReplies']:need(final[k]is True,'scope flag')
 for k in ['injectedNativeFocusNotification','HostStoreMainNetwork','osPointerFocus','pixelRendering']:need(final[k]is False,'scope inflation')
 return dict(status='LOG_STRUCTURE_ONLY',cases=labels,assertions=final['assertions'],pointer=48,layout=16,native_verified=False)
def verify_dual(a,b):need(a==b,'dual logs differ');return verify(a)
