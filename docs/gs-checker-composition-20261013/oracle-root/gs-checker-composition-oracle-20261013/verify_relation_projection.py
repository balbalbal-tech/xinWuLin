#!/usr/bin/env python3
"""Crosscheck slot7+reset against all frozen binding source fixtures, no production."""
import copy,json,pathlib
from source_model import Composition,binding,hx,put
HERE=pathlib.Path(__file__).resolve().parent;ROOT=HERE.parent
cases=json.loads((ROOT/'gs-relation-vector-binding-review-20261013/oracle/binding_cases.json').read_text())
expected=json.loads((ROOT/'gs-relation-vector-binding-review-20261013/oracle/binding_expected.json').read_text())
assert len(cases)==len(expected)
ops=sends=0
for c,expect in zip(cases,expected,strict=True):
    assert binding.run(c)==expect,c['id']
    ins={'id':c['id'],'memory':[],'checkers':[],'arenas':[],'relation_state':copy.deepcopy(c['source_state']),'operations':[],
         'boundaries':{'direct_return':c.get('send_return',1)}}
    def mem(a,w,v):ins['memory'].append({'address':hx(a),'hex':(v%(1<<(8*w))).to_bytes(w,'little').hex()})
    mem(0x1e8e4c8,8,0x300000);mem(0x300000+0x130b20,8,0x900001 if c['sender_present'] else 0)
    for o in c['owners']:mem(o['token']+0x2fc,4,o['link'])
    for x in c['checkers']:
        ins['checkers'].append({'id':x['id'],'hex':x['checker_hex'],'arena':x['id'],'generation':'1'})
        ins['arenas'].append({'id':x['id'],'hex':x['arena_hex'],'begin':hx(x['begin_token']),'generation':'1'})
    m=Composition(ins)
    for op,want in zip(c['operations'],expect['steps'],strict=True):
        m.current=op.get('checker','A');m.c=m.checkers[m.current];start=len(m.events);kind=op['kind']
        if kind=='slot7':m.slot7(0)
        elif kind=='full_reset':m.reset(True,hx(op['owner_token']))
        elif kind=='partial_reset':m.reset(False)
        elif kind=='set_owner':m.putc(0x1a0,8,op['owner_token'])
        elif kind=='set_active':m.putc(0x158,8,m.getc(0x150,8)+op['count']*132)
        elif kind=='set_default':m.source['records'][op['record']]['default_relation']=op['value']
        elif kind=='set_link':
            for i,v in enumerate((op['link']%(1<<32)).to_bytes(4,'little')):m.m[op['token']+0x2fc+i]=v
        else:raise AssertionError(kind)
        es=m.events[start:];trace=[e['values'] for e in es if e['event']=='relation_observe']
        assert trace==want['trace'],(c['id'],kind,'trace')
        packets=[{k:e[k] for k in ('link','length','packet_hex')} for e in es if e['event']=='direct130b20']
        assert packets==want['packets'],(c['id'],kind,'packets')
        assert m.source['overrides']==want['overrides'],c['id']
        state=m.state()
        for k,v in want['checkers'].items():
            assert state['checkers'][k]==v['checker_hex'] and state['arenas'][k]==v['arena_hex'],(c['id'],kind,'state')
        snaps=[{'checker_hex':e['state']['checkers'][m.current],'arena_hex':e['state']['arenas'][m.current],
                'overrides':e['state']['relation_state']['overrides'],'packet_hex':e['packet_hex'],'link':e['link']}
               for e in es if e['event']=='direct130b20']
        assert snaps==want['sender_snapshots'],(c['id'],kind,'sender snapshots')
        ops+=1;sends+=len(packets)
result={'status':'PASS_SOURCE_MODELS_ONLY','cases':len(cases),'operations':ops,'direct88':sends,'full_trace_state_packets_sender_snapshots':True}
(HERE/'RELATION_CROSSCHECK.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
