#!/usr/bin/env python3
"""Independent linked-state and original reset boundary fixtures; no production imports."""
import argparse,hashlib,json,re
from pathlib import Path
from oracle_model import Oracle, STAGES, base_state, COUNT
from build_fixtures import compact
ROOT=Path(__file__).resolve().parent


def verify_spec():
    spec=json.loads((ROOT/'RESET_SPEC.json').read_text())
    # Every explicit reset store is matched to current slot5-captured source rows.
    for key,file in [('full_stores','full_reset.asm'),('partial_stores','partial_reset.asm')]:
        asm=(ROOT.parent/'asm'/file).read_text(); found=[]
        for line in asm.splitlines():
            m=re.search(r'^\s*([0-9a-f]+):.*\tmov    (BYTE|WORD|DWORD|QWORD) PTR \[rax\+(0x[0-9a-f]+)\],(0x[0-9a-f]+)$',line)
            if m:found.append(dict(site=hex(int(m[1],16)),offset=m[3],width={'BYTE':1,'WORD':2,'DWORD':4,'QWORD':8}[m[2]],value=int(m[4],16)))
        assert found==spec[key],key
    assert spec['bulk_zero']==[dict(site='0x52f6a8',offset='0x17c',size=36),dict(site='0x52f747',offset='0x168',size=20)]
    assert spec['owner_store']['offset']=='0x1a0'
    return spec


def boundary(state,operation,owner=0):
    m=bytearray(state)
    if operation=='none':return m
    if operation=='count_only_drain':m[COUNT]=0;return m
    spec=verify_spec()
    if operation=='original_partial_reset_boundary':stores=spec['partial_stores']
    else:
        assert operation=='original_full_reset_boundary'
        stores=spec['full_stores'];m[0x1a0:0x1a8]=owner.to_bytes(8,'little')
    for s in stores:
        off=int(s['offset'],16);width=s['width'];m[off:off+width]=s['value'].to_bytes(width,'little')
    if operation=='original_full_reset_boundary':
        m[0x158:0x160]=m[0x150:0x158]
        for b in spec['bulk_zero']:
            off=int(b['offset'],16);m[off:off+b['size']]=bytes(b['size'])
    return m


def all_scenarios():
    scenarios=[]
    def add(name,initial,plans):
        state=bytes(initial);calls=[]
        for operation,inputs,owner in plans:
            state=boundary(state,operation,owner)
            image=state.hex();res=Oracle(state,inputs).run()
            calls.append(dict(before=dict(operation=operation,owner=owner),expected_boundary_checker_hex=image,case=dict(inputs=inputs),expected=compact(res)))
            state=bytes.fromhex(res['final_checker_hex'])
        obj=dict(id=name,initial_checker_hex=bytes(initial).hex(),calls=calls);scenarios.append(obj);return obj
    zero=base_state()
    c=add('canonical_scalar_converges',zero,[('none',{'attribute_92':123},0)]*2)
    assert [x['expected']['count'] for x in c['calls']]==[1,1]
    c=add('word_noncanonical_repeats_until_full',zero,[('none',{'attribute_92':0x8000},0)]*6)
    assert [x['expected']['count'] for x in c['calls']]==[1,2,3,4,5,5] and c['calls'][-1]['expected']['stop_stage']==1
    all_changed={f'attribute_{idx:x}':i for i,(idx,off,bits,sel) in enumerate(STAGES,1) if idx is not None}
    all_changed['owner_92a90']=[4,4]
    c=add('all18_eventual_after_count_only_drains',zero,[('none' if i==0 else 'count_only_drain',all_changed,0) for i in range(6)])
    assert [x['expected']['stop_stage'] for x in c['calls']]==[4,8,13,18,None,None]
    assert [x['expected']['count'] for x in c['calls']]==[3,5,5,5,1,0]
    assert c['calls'][-1]['expected']['attempts']==[]
    c=add('owner_race_repeats_same_cached_value',zero,[('none',{'owner_92a90':[1,0]},0)]*3)
    assert [x['expected']['count'] for x in c['calls']]==[2,4,4] and c['calls'][-1]['expected']['stop_stage']==4
    inputs=dict(npc_flag=[0],attribute_92=1,attribute_a2=2,attribute_3c=3)
    good=dict(attribute_92=1,attribute_a2=2,attribute_3c=3,owner_92a90=[4,4])
    c=add('null_owner_prefix_then_real_owner_next_visit',zero,[('none',inputs,0),('count_only_drain',good,0)])
    assert c['calls'][0]['expected']['stop']=='invalid_source_precondition' and c['calls'][0]['expected']['count']==3
    assert c['calls'][1]['expected']['stop']=='finished' and c['calls'][1]['expected']['count']==2
    # All 18 nonzero caches initially match their live sources.
    matched=base_state()
    for i,(_,off,bits,_) in enumerate(STAGES,1):matched[off:off+bits//8]=i.to_bytes(bits//8,'little')
    c=add('partial_preserves_all18_then_full_clears_all18',matched,[('original_partial_reset_boundary',all_changed,0),('original_full_reset_boundary',all_changed,0x55667788)])
    assert c['calls'][0]['expected']['attempts']==[]
    pre=bytes.fromhex(c['calls'][1]['expected_boundary_checker_hex'])
    for _,off,bits,_ in STAGES:assert pre[off:off+bits//8]==bytes(bits//8)
    assert c['calls'][1]['expected']['stop_stage']==4 and c['calls'][1]['expected']['count']==3
    c=add('full_reset_zero_does_not_force_send',matched,[('original_full_reset_boundary',{},0x12345678)])
    assert c['calls'][0]['expected']['attempts']==[]
    # Independent byte-level sanity for reset boundaries across the entire image.
    before=bytearray((i*37+11)&255 for i in range(448));before[COUNT]=3
    for op in ('original_partial_reset_boundary','original_full_reset_boundary'):
        c=add(op+'_patterned_mirror',before,[(op,{},0x1020304050607080)])
        m=bytes.fromhex(c['calls'][0]['expected_boundary_checker_hex'])
        if op=='original_partial_reset_boundary':
            for _,off,bits,_ in STAGES:assert m[off:off+bits//8]==before[off:off+bits//8]
            assert m[COUNT]==3
        else:
            for _,off,bits,_ in STAGES:assert m[off:off+bits//8]==bytes(bits//8)
            assert m[0x1a0:0x1a8]==bytes.fromhex('8070605040302010') and m[COUNT]==0
            assert m[0x158:0x160]==before[0x150:0x158]
    return scenarios


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--write',action='store_true');a=p.parse_args()
    scenarios=all_scenarios();payload=''.join(json.dumps(c,separators=(',',':'))+'\n' for c in scenarios).encode()
    if a.write:(ROOT/'linked_fixtures.jsonl').write_bytes(payload)
    else:assert (ROOT/'linked_fixtures.jsonl').read_bytes()==payload
    print(json.dumps(dict(result='PASS',scope='Independent reference linked/reset self-check only; no candidate or production execution.',scenarios=len(scenarios),calls=sum(len(c['calls']) for c in scenarios),bytes=len(payload),sha256=hashlib.sha256(payload).hexdigest()),indent=2))
if __name__=='__main__':main()
