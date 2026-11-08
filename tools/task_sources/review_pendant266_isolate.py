#!/usr/bin/env python3
"""Verify exact candidate module sources; not a general Lua parser or executor."""
import hashlib,json,re
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def verify(b,p):
    assert hashlib.sha256(b).hexdigest()==p['sha256'],'source hash'
    if 'blob' in p: assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==p['blob'],'Git blob'
def main():
    pins=json.loads(Path(__file__).with_name('pendant266-isolate-pins.json').read_text());sources={};checks=0
    for path,pin in pins.items():
        b=(ROOT/path).read_bytes();verify(b,pin);sources[Path(path).name]=b;checks+=1
        try:verify(b+b' ',pin)
        except AssertionError:checks+=1
        else:raise AssertionError('changed source accepted')
    main=sources['main.lua'];config=sources['talk_event_config.lua'];handler=sources['handler.lua']
    rows=[r for r in sources['function_list.lua'].splitlines() if b'functions\\\\gtask\\\\main.lua' in r]
    assert len(rows)==1 and rows[0].lstrip().startswith(b'--');checks+=1
    body=main.split(b'function on_add_watches()',1)[1].split(b'end',1)[0]
    executable=[r.strip() for r in body.splitlines() if r.strip() and not r.lstrip().startswith(b'--')]
    assert not executable and b'fn_reg_talk_events()' in body;checks+=1
    table=config.split(b't_npc_or_item_talk = {',1)[1].split(b'--never modify below',1)[0]
    ids=[int(m[1]) for m in re.finditer(rb'^\s*\{(\d+),',table,re.M)]
    assert ids==[433,436,445,453,460];checks+=1
    assert b'isolate_watch_event(szEventId,szFunc, unpack(tPara))' in config;checks+=1
    assert b'if tGtTask:check_cur_task(nTaskId)==1 then' in handler;checks+=1
    assert b'fn(tPara, tTaskCfg)' in handler;checks+=1
    assert all(b'npc_talk.lua' not in b for b in (main,config,handler));checks+=1
    print(json.dumps(dict(status='PASS',checks=checks,configuredTaskIds=ids,luaExecuted=False,globalTaskHookProved=False,rewardAuthorized=False)))
if __name__=='__main__':main()
