#!/usr/bin/env python3
"""Source-only oracle for 4dc7a0..4dc7f8. Does not load production or execute GS."""
import copy, hashlib, json, pathlib, struct

ROOT = pathlib.Path(__file__).resolve().parent
MASK = 0xffffffff

def h(value): return f'0x{value:016x}'
def dump(path, data): path.write_text(json.dumps(data, sort_keys=True, separators=(',', ':'))+'\n')
def s32(value): return value if value < 0x80000000 else value - 0x100000000

def make_case(id, category, counter, link=7, player=0x100000, visits=None, seed=1):
    checker = bytes(((i * 29 + seed * 17) & 255) for i in range(448))
    return {'id':id,'category':category,'playerAddress':h(player),'initialCounter':counter,
            'initialLink':link,'checkerBytesHex':checker.hex(),'visits':visits or [{}]}

def source_expected(case):
    p=int(case['playerAddress'],16)
    state={'counter':case['initialCounter'],'link':case['initialLink'],
           'checkerBytesHex':case['checkerBytesHex']}
    visits=[]
    for visit_index,visit in enumerate(case['visits']):
        events=[]; tape=visit.get('readTape'); consumed=0
        continuation=None; error=None; checker_calls=0
        class FixtureFault(Exception): pass
        def snap(): return copy.deepcopy(state)
        def boundary(event, effect):
            event['boundaryIndex']=len(events)
            if visit.get('faultAtBoundary')==len(events):
                event.update(outcome='threw',error='FIXTURE_BEFORE_EFFECT',state=snap())
                events.append(event); raise FixtureFault('FIXTURE_BEFORE_EFFECT')
            try:
                effect(event)
                event['outcome']='returned'
            except FixtureFault as ex:
                event.update(outcome='threw',error=str(ex),state=snap());events.append(event);raise
            event['state']=snap();events.append(event)
        def read_counter():
            def effect(ev):
                nonlocal consumed
                value=state['counter'] if tape is None else tape[consumed]
                consumed+=1;ev['value']=value
            boundary({'event':'read32','address':h(p+0x8731c),'width':4},effect)
            return events[-1]['value']
        def write(offset,key,value):
            boundary({'event':'write32','address':h(p+offset),'width':4,'value':value},
                     lambda ev:state.__setitem__(key,value))
        def call_checker():
            def effect(ev):
                nonlocal checker_calls
                checker_calls+=1
                action=visit.get('checkerEffect',{})
                for key in ('counter','link'):
                    if key in action:state[key]=action[key]
                b=bytearray.fromhex(state['checkerBytesHex'])
                for item in action.get('byteWrites',[]):b[item['offset']]=item['value']
                state['checkerBytesHex']=b.hex()
                if action.get('throws'):raise FixtureFault('FIXTURE_CHECKER_AFTER_EFFECT')
            boundary({'event':'checker-call','address':h(p+0x5cf0)},effect)
        try:
            # 7a4/7ac: first DWORD read and signed positive test.
            if s32(read_counter())>0:
                # 7b2/7b8/7bf: distinct second load, wrapping decrement, immediate store.
                write(0x8731c,'counter',(read_counter()-1)&MASK)
                # 7c9/7d1: third load; only observed zero takes the link write and skip.
                if read_counter()==0:
                    write(0x2fc,'link',MASK)
                    continuation='0x4dcea0'
            if continuation is None:
                call_checker();continuation='0x4dc7f8'
        except FixtureFault as ex:error=str(ex)
        if tape is not None and error is None:assert consumed==len(tape),case['id']
        if 'faultAtBoundary' in visit:assert error=='FIXTURE_BEFORE_EFFECT',case['id']
        visits.append({'visitIndex':visit_index,'events':events,'continuation':continuation,
                       'error':error,'checkerCalls':checker_calls,'readTapeConsumed':consumed if tape is not None else None,
                       'after':snap()})
    return {'id':case['id'],'category':case['category'],'visits':visits,'after':copy.deepcopy(state)}

def cases():
    rows=[]
    counters=[0x80000000,0xfffffffe,0xffffffff,0,1,2,3,127,32767,65535,0x7fffffff]
    for pi,p in enumerate([0x100000,0x123456780000]):
        for c in counters:
            for link in [0,7,0xffffffff]:
                rows.append(make_case(f'normal_p{pi}_c{c:08x}_l{link:08x}',
                    'normal_boundary',c,link,p,seed=len(rows)+1))
    rows.append(make_case('normal_three_explicit_entries','normal_boundary',3,visits=[{},{},{}],seed=91))
    rows.append(make_case('explicit_reentry_after_skip','entry_sequence_probe',3,visits=[{},{},{},{}],seed=92))
    tapes=[('fresh_second_increase',[1,2,1]),('fresh_second_to_one',[2,1,0]),
           ('second_zero_wrap',[2,0,MASK]),('second_min_wrap',[2,0x80000000,0x7fffffff]),
           ('second_minus_one',[2,MASK,MASK-1]),('third_nonzero_after_zero_store',[1,1,7]),
           ('third_zero_after_nonzero_store',[2,2,0]),('first_zero',[0]),
           ('first_minus_one',[MASK]),('first_min',[0x80000000]),
           ('third_zero_after_wrap',[0x7fffffff,0x80000000,0])]
    for i,(name,tape) in enumerate(tapes):
        rows.append(make_case('tape_'+name,'read_tape_probe',91,visits=[{'readTape':tape}],seed=110+i))
    for c,n in [(0,2),(1,5),(2,5)]:
        for index in range(n):
            rows.append(make_case(f'fault_c{c}_boundary{index}','exception_prefix_probe',c,
                                 visits=[{'faultAtBoundary':index}],seed=140+len(rows)))
    for thrown in [False,True]:
        rows.append(make_case('checker_effect_'+('throw' if thrown else 'return'),
          'callback_effect_probe',2,visits=[{'checkerEffect':{'counter':77,'link':0xffffffff,
          'byteWrites':[{'offset':0,'value':0xab},{'offset':160,'value':0xcd},
                        {'offset':444,'value':0xef},{'offset':447,'value':0x12}], 'throws':thrown}}],seed=201))
    return rows

def verify_expected(rows,expected):
    assert len(rows)==len(expected) and len({r['id'] for r in rows})==len(rows)
    for row, result in zip(rows,expected):
        assert row['id']==result['id']
        if row['category']=='normal_boundary':
            counter=row['initialCounter'];link=row['initialLink']
            for v in result['visits']:
                if s32(counter)<=0: names=['read32','checker-call'];calls=1
                else:
                    counter=(counter-1)&MASK
                    if counter==0:names=['read32','read32','write32','read32','write32'];link=MASK;calls=0
                    else:names=['read32','read32','write32','read32','checker-call'];calls=1
                assert [x['event'] for x in v['events']]==names
                assert v['checkerCalls']==calls and v['error'] is None
                assert v['after']=={'counter':counter,'link':link,'checkerBytesHex':row['checkerBytesHex']}
        for v in result['visits']:
            assert all(e['boundaryIndex']==i for i,e in enumerate(v['events']))
            assert v['after']==v['events'][-1]['state']
            assert len(v['after']['checkerBytesHex'])==896
            assert (v['error'] is None)==(v['continuation'] is not None)

if __name__=='__main__':
    rows=cases();expected=[source_expected(r) for r in rows];verify_expected(rows,expected)
    dump(ROOT/'INPUTS.json',{'schema':'player-checker-tail-v1','cases':rows})
    dump(ROOT/'EXPECTED.json',{'schema':'player-checker-tail-v1','cases':expected})
    groups={k:sum(r['category']==k for r in rows) for k in sorted({r['category'] for r in rows})}
    dump(ROOT/'ORACLE_METRICS.json',{'cases':len(rows),'categories':groups,
        'visits':sum(len(r['visits']) for r in rows),'events':sum(len(v['events']) for e in expected for v in e['visits']),
        'status':'source_projection_self_checks_only_no_production_run'})
    print(json.dumps({'cases':len(rows),'categories':groups}))
