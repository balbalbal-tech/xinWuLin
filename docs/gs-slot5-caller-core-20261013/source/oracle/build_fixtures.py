#!/usr/bin/env python3
"""Build compact independent oracle fixtures; no candidate/production imports."""
import argparse, hashlib, json
from pathlib import Path
from oracle_model import STAGES, COUNT, PENDING, Oracle, base_state, run_case, u32, signed
ROOT=Path(__file__).resolve().parent

def cache_case(order,value,count=0,old=0):
    idx,off,bits,sel=STAGES[order-1]
    key='owner_92a90' if idx is None else f'attribute_{idx:x}'
    return dict(count=count,cache_values=[dict(offset=hex(off),bits=bits,value=old)],inputs={key:[value,value] if idx is None else [value,'POISON']})

def compact(result):
    return dict(final_checker_hex=result['final_checker_hex'],state_sha256=hashlib.sha256(bytes.fromhex(result['final_checker_hex'])).hexdigest(),count=result['count'],pending_pairs=result['pending_pairs'],
                sources=[{k:e[k] for k in ('source','ordinal','bits','value','arguments','state_before_sha256')} for e in result['events'] if e['kind']=='source_read'],
                attempts=[{k:e[k] for k in ('stage','selector','value')} for e in result['helper_attempts']],stop=result['stop'],stop_stage=result['stop_stage'],
                invalid_source=[{k:v for k,v in e.items() if k!='kind'} for e in result['events'] if e['kind']=='invalid_source_read'])

def all_cases():
    out=[]
    def add(name,case,assertion):
        case=dict(id=name,**case); result=run_case(case);assertion(result)
        out.append(dict(case=case,expected=compact(result)))
    def expect(ok,message):
        assert ok,message
    # One changed stage at every normal capacity; first prefix all equal.
    for order,(idx,off,bits,sel) in enumerate(STAGES,1):
        for count in range(6):
            value=0x12345678
            def check(r,order=order,idx=idx,off=off,bits=bits,sel=sel,count=count,value=value):
                success=count<(3 if idx is None else 5)
                expect(len(r['helper_attempts'])==1,'one attempt')
                expect(r['helper_attempts'][0]['value']==value,'full raw32 helper value')
                expect(r['count']==count+(2 if idx is None else 1)*success,'count result')
                before=bytes.fromhex(r['initial_checker_hex']);after=bytes.fromhex(r['final_checker_hex'])
                if not success:
                    expect(before==after,'refusal leaves all bytes unchanged')
                    expect(r['stop']=='helper_refused' and r['stop_stage']==order,'refusal point')
                else:
                    expect(int.from_bytes(after[off:off+bits//8],'little')==value&((1<<bits)-1),'exact cache width')
                    pairs=([[0x46,0x1234],[0x47,0x5678]] if idx is None else [[sel,0x5678]])
                    expect(r['pending_pairs'][count:count+len(pairs)]==pairs,'wire pair sequence')
                    allowed=set(range(off,off+bits//8))|set(range(PENDING+count*4,PENDING+(count+len(pairs))*4))|{COUNT}
                    expect(all(a==b or i in allowed for i,(a,b) in enumerate(zip(before,after))),'no unrelated mutation')
                if idx is None:expect(r['source_read_counts']['owner_92a90']==2,'owner refusal still second read')
                else:expect(r['source_read_counts'][f'attribute_{idx:x}']==1,'single read must ignore poison')
            add(f'changed_{order:02d}_count_{count}',cache_case(order,value,count),check)
    for count in range(6):
        add(f'all_equal_count_{count}',dict(count=count),lambda r:expect(r['stop']=='finished' and len(r['helper_attempts'])==0 and r['initial_checker_hex']==r['final_checker_hex'],'full equal traversal'))
    # Stable after a successful prior low16 cache write; no need repeated snapshots.
    values=[0,1,0x7fff,0xffff8000,0xffffffff,0x8000,0xffff,0x10000,0x80000000]
    for order,(idx,off,bits,sel) in enumerate(STAGES,1):
        if bits!=16:continue
        for value in values:
            def check(r,value=value):
                expected=(u32(signed(value,16))!=value)
                expect(len(r['helper_attempts'])==int(expected),'stable signed16 normalization')
            add(f'word_stable_{order:02d}_{value:08x}',cache_case(order,value,old=value&0xffff),check)
    add('dword44_high_change',cache_case(3,0x00030002,old=0x00010002),lambda r:expect(r['pending_pairs'][0]==[0x44,2] and r['count']==1,'44 one low pair'))
    add('dword44_stable_full',cache_case(3,0x8000ffff,old=0x8000ffff),lambda r:expect(len(r['helper_attempts'])==0,'44 full width stable'))
    for raw in [0,0x00010002,0x8000ffff,0xffffffff]:
        case=cache_case(4,raw,old=raw^1)
        add(f'owner_split_{raw:08x}',case,lambda r,raw=raw:expect(r['pending_pairs'][:2]==[[0x46,raw>>16],[0x47,raw&0xffff]],'high then low'))
    for first,second in [(11,10),(11,12),(10,'POISON')]:
        case=cache_case(4,first,old=10);case['inputs']['owner_92a90']=[first,second]
        add(f'owner_drift_{first}_{second}',case,lambda r,first=first,second=second:expect(r['count']==(0 if first==10 else 2) and (first==10 or r['pending_pairs'][1]==[0x47,second]),'owner second read consumes current value'))
    for count in (3,4,5):
        case=cache_case(4,0,count=count);case['inputs']['owner_92a90']=[0x10001,0x8000ffff]
        add(f'owner_refusal_second_read_{count}',case,lambda r:expect(r['source_read_counts']['owner_92a90']==2 and r['initial_checker_hex']==r['final_checker_hex'],'refused after owner second read'))
    case=dict(count=0,inputs={'attribute_92':1,'attribute_a2':2,'attribute_3c':3,'owner_92a90':[4,5]})
    add('prefix_three_then_strict_owner_reject',case,lambda r:expect(r['count']==3 and r['stop_stage']==4 and 'attribute_33' not in r['source_read_counts'],'count3 strict double rejection retains prefix'))
    # Controlled source-hook fixtures discriminate source-before-cache vs cache-before-source.
    for order,(idx,off,bits,sel) in enumerate(STAGES,1):
        if idx is None:continue
        case=cache_case(order,11,old=10)
        case['inputs']['source_hooks']=[dict(source=f'attribute_{idx:x}',offset=hex(off),bits=bits,value=11)]
        add(f'attribute_source_before_cache_{order:02d}',case,lambda r:expect(len(r['helper_attempts'])==0,'attribute comparison uses updated cache'))
    case=cache_case(4,11,old=10)
    case['inputs']['owner_92a90']=[11,12]
    case['inputs']['source_hooks']=[dict(source='owner_92a90',offset='0x114',bits=32,value=11)]
    add('owner_cache_before_source',case,lambda r:expect(r['pending_pairs'][:2]==[[0x46,0],[0x47,12]],'owner compares previously cached10'))
    # Prelude branches. Null owner fault remains at stage4 after prior work.
    variants=[('outer_flag_zero',{'npc_flag':[0,'POISON']}),('inner_flag_zero',{'npc_flag':[0x200,0]}),('negative_index',{'npc_owner_index':-1}),('index_equal_count',{'npc_owner_index':1,'pool_count':1}),('signed_negative_pool_count',{'pool_count':0xffffffff}),('null_owner_entry',{'owner_entry':0})]
    for name,inputs in variants:
        for behavior in ['reach_stage4','prefix_committed','early_refused']:
            chosen=dict(inputs)
            if behavior=='prefix_committed':chosen.update(attribute_92=1,attribute_a2=2,attribute_3c=3)
            if behavior=='early_refused':chosen.update(attribute_92=1)
            case=dict(count=5 if behavior=='early_refused' else 0,inputs=chosen)
            def check(r,name=name,behavior=behavior):
                expect(r['stop']==('helper_refused' if behavior=='early_refused' else 'invalid_source_precondition'),'path-sensitive null outcome')
                expect(r['stop_stage']==(1 if behavior=='early_refused' else 4),'null fault timing')
                if behavior=='prefix_committed':expect(r['count']==3 and r['pending_pairs'][:3]==[[0x42,1],[0x43,2],[0x44,3]],'preserve prefix before invalid owner')
                keys=r['source_read_counts']
                if name=='outer_flag_zero':expect(keys['npc_flag']==1 and 'npc_owner_index' not in keys,'outer flag skips resolver')
                if name=='inner_flag_zero':expect(keys['npc_flag']==2 and 'npc_owner_index' not in keys,'inner flag skips index')
                if name=='negative_index':expect('global_pool' in keys and 'pool_count' not in keys,'negative index still obtains global/pool')
                if name in ('index_equal_count','signed_negative_pool_count'):expect('pool_count' in keys and 'pool_array' not in keys,'index check skips array')
            add(name+'_'+behavior,case,check)
    add('index_zero_valid',dict(inputs={'npc_owner_index':0,'pool_count':1}),lambda r:expect(r['stop']=='finished' and r['source_read_counts']['owner_92a90']==1,'index0 legal'))
    add('last_owner_array_index_valid',dict(inputs={'npc_owner_index':2,'pool_count':3}),lambda r:expect(r['stop']=='finished','last legal index'))
    return out

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--write',action='store_true');a=p.parse_args()
    cases=all_cases(); payload=''.join(json.dumps(c,separators=(',',':'))+'\n' for c in cases).encode()
    if a.write:(ROOT/'fixtures.jsonl').write_bytes(payload)
    else:assert (ROOT/'fixtures.jsonl').read_bytes()==payload,'frozen fixtures drifted'
    report=dict(result='PASS',scope='Independent source-reference oracle self-checks and frozen expectation reproduction only; no candidate or production result.',cases=len(cases),fixture_bytes=len(payload),fixture_sha256=hashlib.sha256(payload).hexdigest(),full_state_compared_in_memory=True,canonical_full_snapshots_duplicated=False)
    print(json.dumps(report,indent=2))
if __name__=='__main__':main()
