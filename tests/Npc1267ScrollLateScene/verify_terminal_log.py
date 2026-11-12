import re
CASES=[str(w)+'_nonzero_scroll_retired_duplicate_wrong_owner' for w in (960,640)]
def verify(data):
 assert isinstance(data,bytes) and 0<len(data)<=65536
 lines=data.decode('utf-8').splitlines()
 assert not any(x.lstrip().startswith(('ERROR:','SCRIPT ERROR:','FAIL ')) or 'Exception:' in x for x in lines)
 events=[x for x in lines if x.lstrip().startswith(('CHECK ','PASS ','LOADED ','DIAGNOSTIC '))]
 assert len(events)==3 and events[:2]==['CHECK '+x for x in CASES]
 m=re.fullmatch(r'PASS NPC1267_SCROLL_LATE_REPLY ([1-9][0-9]{0,5})',events[-1]);assert m
 assert int(m[1])==44,'source-derived expected Need count, not historical104'
 return dict(cases=CASES,assertions=int(m[1]),events=events)
def verify_dual(a,b):
 x=verify(a);y=verify(b);assert x==y;return x
