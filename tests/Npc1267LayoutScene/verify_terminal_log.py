import json,re,math
CASES=[str(w)+'_'+n for w in [960,640] for n in ['closed_pending_then_explicit_reopen','expired_old_reply_after_new_snapshot','owner_switch_same_request_id','scroll_resize_lifecycle']]
def verify(data):
 assert isinstance(data,bytes) and 0<len(data)<=65536
 lines=data.decode().splitlines();assert not any(x.lstrip().startswith(('ERROR:','SCRIPT ERROR:','FAIL ')) or 'Exception:' in x for x in lines)
 events=[x for x in lines if x.lstrip().startswith(('CHECK ','PASS ','LOADED '))];assert len(events)==9 and events[:8]==['CHECK '+x for x in CASES]
 m=re.fullmatch(r'PASS NPC1267_LAYOUT ([1-9][0-9]{0,5})',events[-1]);assert m
 diagnostics=[x for x in lines if x.startswith('DIAGNOSTIC NPC1267_LATE_REPLY ')];assert len(diagnostics)==2
 for width,line,label in zip([960,640],diagnostics,[CASES[0],CASES[4]]):
  d=json.loads(line.split(' ',2)[2]);assert d['stage']=='before_dismiss_inside' and d['parentType']=='Godot.CanvasLayer' and d['panelParentType']=='Jianxia2.Client.UI.NewDefault1267View' and d['canvasLayer']==1
  for k in ['viewRect','panelRect','buttonRect','viewportRect','viewSize','panelPosition','viewAnchors','viewOffsets','panelAnchors','panelOffsets','panelParentArea']:
   assert len(d[k])==(4 if k.endswith(('Rect','Anchors','Offsets'))else 2) and all(type(x) in (int,float) and math.isfinite(x) for x in d[k])
  assert d['viewportRect']==[0,0,width,540 if width==960 else 360]
  assert all(d[k] is True for k in ['viewVisible','viewVisibleInTree','panelVisibleInTree','buttonVisibleInTree','positiveWidth','viewportEnclosesButton','stateOpen']) and d['buttonDisabled'] is False
  assert lines.index(line)<lines.index('CHECK '+label)
 return dict(cases=CASES,assertions=int(m[1]),events=events,diagnostic_lines=diagnostics)
def verify_dual(a,b):
 x=verify(a);y=verify(b);assert x==y;return x
