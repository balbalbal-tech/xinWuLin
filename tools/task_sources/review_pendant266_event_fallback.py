#!/usr/bin/env python3
"""Pinned original Lua source assertions; no Lua execution or task authority."""
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def check(b,pin):
    if hashlib.sha256(b).hexdigest()!=pin: raise ValueError('source hash changed')
def main():
    pins=json.loads(Path(__file__).with_name('pendant266-event-fallback-pins.json').read_text());sources={};checks=0
    for path,pin in pins.items():
        b=(ROOT/path).read_bytes();check(b,pin);sources[Path(path).name]=b.decode('gb18030');checks+=1
        bad=bytearray(b);bad[len(b)//2]^=1
        try:check(bad,pin)
        except ValueError:checks+=1
        else:raise AssertionError('mutation accepted')
    s=sources['event_impl.lua']
    anchors=['_trigger_npc_talk_event(tHandler,data)','function _trigger_npc_talk_event(tList, data)','if 1 == _check_new_date() then return 0','local nIndex = data[3]','_npc_talk_main(nIndex)','function _npc_talk_main(nIndex)','local bRet = TriggerMisEvent("event_talk_npc", GetNpcName(nIndex), nIndex,','if bRet and bRet > 0 then','local script = _get_obj_script(nIndex, EventImpl.OBJ_NPC)','SetPlayerScript(script)','SendScript2VM(script,format("main()"))']
    for a in anchors:
        assert a in s,a;checks+=1
    start=s.index('function _npc_talk_main(nIndex)');end=s.index('function _item_talk_main',start);body=s[start:end]
    assert body.index('TriggerMisEvent(')<body.index('if bRet and bRet > 0 then')<body.index('local script =')<body.index('SetPlayerScript(script)')<body.index('SendScript2VM(');checks+=1
    assert 'global_task' not in body and 'npc_talk.lua' not in body;checks+=1
    assert 'self:define_event("event_npc_talk", "data={nIndex}->{szName,nMap,nIndex}",2, data_convert_func_npc)' in sources['event_def_ks.lua'];checks+=1
    rows=[r for r in sources['function_list.lua'].splitlines() if 'global_task' in r and 'gtask_event.lua' in r]
    assert len(rows)==1 and rows[0].lstrip().startswith('--');checks+=1
    print(json.dumps(dict(status='PASS',checks=checks,luaExecuted=False,globalTaskHookProved=False,rewardAuthorized=False)))
if __name__=='__main__':main()
