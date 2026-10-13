#!/usr/bin/env python3
"""Verify source-only slot4 fixtures, source anchors and hand-checked boundaries.
This does not execute GS, load production, or claim production conformance.
"""
import copy,hashlib,json,re,struct
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).resolve().parent.parent/"source/oracle"))
from source_io import decoded_bytes, load_json
from oracle_model import STAGES,SOURCE_SHA,derive,snapshot
from reset_model import reset,SPEC
ROOT=Path(__file__).resolve().parent.parent/"source/oracle"

def load(p):return load_json(ROOT/p)
def check_case(c):
    assert c['input']['npc_present'] is True
    assert derive(c['input'])==c['expected'],c['id']
    exp=c['expected'];assert len(bytes.fromhex(exp['final_state']['checker_hex']))==448
    assert 0<=exp['final_state']['count']<=5
    # Normal caller has no stores outside its 9 WORD caches, count and pending.
    before=bytes.fromhex(c['input']['initial_checker_hex']);after=bytes.fromhex(exp['final_state']['checker_hex'])
    allowed=set(range(0xf4,0x106))|set(range(0x1a8,0x1bd))
    for streams in c['input']['streams'].values():
        queues=streams.values() if isinstance(streams,dict) else [streams]
        for q in queues:
            for response in q:
                for mutation in response.get('mutations',[]):
                    o=int(mutation['checker_offset_hex'],16);allowed.update(range(o,o+len(bytes.fromhex(mutation['bytes_hex']))))
    assert all(a==b or n in allowed for n,(a,b) in enumerate(zip(before,after))),c['id']
    for ev in exp['observable_reads']:
        for key in ['state_before','state_after_injected_mutation']:
            if key in ev:
                s=ev[key];assert snapshot(bytes.fromhex(s['checker_hex']))==s
    assert snapshot(after)==exp['final_state']

# Independently replay each trace against source order with explicit raw source
# array indexes and byte writes, rather than trusting derive's final state.
def independent_replay(c):
    data=bytearray.fromhex(c['input']['initial_checker_hex']);trace=c['expected']['observable_reads'];at=0
    def consume(name,index=None,arg=None):
        nonlocal at
        e=trace[at];at+=1
        assert e['port']==name
        assert e.get('index')==index
        assert e.get('argument_raw64_hex')==(None if arg is None else f'{arg:016x}')
        assert e['state_before']['checker_hex']==data.hex()
        q=c['input']['streams']['attrs'][str(index)] if name=='attr' else c['input']['streams']['flags' if name=='flag' else name]
        r=q[e['ordinal']]
        for mu in r.get('mutations',[]):
            off=int(mu['checker_offset_hex'],16);bs=bytes.fromhex(mu['bytes_hex']);data[off:off+len(bs)]=bs
        if r.get('mutations'):assert e['state_after_injected_mutation']['checker_hex']==data.hex()
        return int(r.get('raw32_hex',r.get('raw64_hex')),16)
    if consume('flag')&512:
        if consume('flag')&512:
            owner=consume('owner_index');owner=owner if owner<2**31 else owner-2**32
            global_address=consume('global');pool=consume('pool_pointer',arg=global_address)
            if owner>=0:
                bound=consume('pool_count',arg=pool);bound=bound if bound<2**31 else bound-2**32
                if owner<bound:
                    array=consume('pool_array',arg=pool);consume('pool_entry',owner,array)
    order=[(18,0xf4,52),(19,0xf6,53),(20,0xf8,54),(21,0xfa,55),(22,0xfc,56),(-1,0xfe,61),(27,0x100,62),(26,0x102,63),(228,0x104,79)]
    def get(idx):
        if idx>=0:return consume('attr',idx)
        high=consume('attr',158);low=consume('attr',157)
        return (((high&0xffffff)*256)+low)&0xffffffff
    stop='completed_nine_stages'
    for ordinal,(idx,off,sel) in enumerate(order,1):
        old=int.from_bytes(data[off:off+2],'little',signed=True)
        first=get(idx);first_signed=first if first<2**31 else first-2**32
        if old!=first_signed:
            second=get(idx);n=data[0x1bc]
            if n==5:stop=f'helper_rejected_stage{ordinal}';break
            low=second&65535
            data[off:off+2]=low.to_bytes(2,'little')
            data[0x1a8+4*n:0x1ac+4*n]=sel.to_bytes(2,'little')+low.to_bytes(2,'little')
            data[0x1bc]=n+1
    assert at==len(trace),c['id']
    assert data.hex()==c['expected']['final_state']['checker_hex'],c['id']
    assert stop==c['expected']['stop_reason']


def main():
    raw=load('source_inputs.json');full=load('source_scenarios.json')
    assert len(full['scenarios'])==355 and len(raw['scenarios'])==355
    assert full['source_elf_sha256']==SOURCE_SHA
    for a,b in zip(raw['scenarios'],full['scenarios']):assert a=={k:v for k,v in b.items() if k!='expected'}
    allcases=[]
    for c in full['scenarios']:check_case(c);independent_replay(c);allcases.append(c)
    by={c['id']:c for c in full['scenarios']}
    # Source arithmetic goldens are independently fixed, not outputs from derive.
    for n,g in enumerate(json.loads((ROOT/'ARITHMETIC_GOLDENS.json').read_text())['vectors']):
        c=by[f'composite_golden{n:02d}_new'];m=bytes.fromhex(c['expected']['final_state']['checker_hex'])
        assert m[0xfe:0x100].hex()==int(g['cache_wire16'],16).to_bytes(2,'little').hex()
        assert m[0x1a8:0x1aa]==bytes.fromhex('3d00')
        assert m[0x1aa:0x1ac]==m[0xfe:0x100] and m[0x1bc]==1
    # Explicit source-order witnesses independent from fixture generator loops.
    c=by['composite_moving_both_full'];e=c['expected'];ports=e['observable_reads']
    assert [(x['index'],x['raw32_hex']) for x in ports if x['port']=='attr']==[(18,'00000000'),(19,'00000000'),(20,'00000000'),(21,'00000000'),(22,'00000000'),(158,'00000001'),(157,'00000002'),(158,'00000002'),(157,'00000003')]
    assert e['final_state']['checker_hex']==c['input']['initial_checker_hex'] and e['stop_reason']=='helper_rejected_stage6'
    c=by['negative_index'];assert [x['port'] for x in c['expected']['observable_reads']][:5]==['flag','flag','owner_index','global','pool_pointer']
    assert not any(x['port'] in ['pool_count','pool_array','pool_entry'] for x in c['expected']['observable_reads'])
    for stage in range(1,10):
        for rawv,expected_count in [(0x8000,1),(0xffff,1),(0x10000,1),(0x80000000,1),(0xffff8000,0),(0xffffffff,0),(0x7fff,0)]:
            assert by[f'stage{stage}_cached_{rawv:08x}']['expected']['final_state']['count']==expected_count
    links=load('linked_scenarios.json')['scenarios'];assert len(links)==84
    for link in links:
        a,b=link['first'],link['second'];check_case(a);check_case(b);independent_replay(a);independent_replay(b)
        m=bytearray.fromhex(a['expected']['final_state']['checker_hex']);m[0x1bc]=0
        assert b['input']['initial_checker_hex']==m.hex();allcases.extend([a,b])
    chains=load('chained_scenarios.json')['scenarios'];assert len(chains)==2
    assert [c['expected']['final_state']['count'] for c in chains[0]['calls']]==[5,4,0]
    assert [c['expected']['final_state']['count'] for c in chains[1]['calls']]==[5,5,5]
    for chain in chains:
        for n,c in enumerate(chain['calls']):
            check_case(c);independent_replay(c);allcases.append(c)
            if n:
                previous=bytearray.fromhex(chain['calls'][n-1]['expected']['final_state']['checker_hex']);previous[0x1bc]=0
                assert c['input']['initial_checker_hex']==previous.hex()
    # Validate full/partial frozen write sets independently against captured ASM.
    for kind,fn in [('full','full_reset'),('partial','partial_reset')]:
        asm=(ROOT/'reset_source'/(fn+'.asm')).read_text();found=[]
        for line in asm.splitlines():
            match=re.search(r'^\s*([0-9a-f]+):.*\tmov\s+(BYTE|WORD|DWORD|QWORD) PTR \[rax\+(0x[0-9a-f]+)\],(0x[0-9a-f]+)$',line)
            if match:
                found.append(dict(site='0x'+match[1],offset=match[3],width={'BYTE':1,'WORD':2,'DWORD':4,'QWORD':8}[match[2]],value=int(match[4],16)))
        assert found==SPEC[kind+'_stores']
    relation=load('RESET_RELATION_EVIDENCE.json')
    for f in relation['functions']:
        assert hashlib.sha256(bytes.fromhex(f['source_hex'])).hexdigest()==f['source_sha256']
    resets=load('reset_scenarios.json')['scenarios'];assert len(resets)==8
    for case in resets:
        a,b=case['first'],case['second'];between=case['between_calls']
        check_case(a);check_case(b);independent_replay(a);independent_replay(b);allcases.extend([a,b])
        before=a['expected']['final_state']['checker_hex']
        after=reset(before,between['operation'],int(between.get('opaque_owner_raw64_hex','0'),16))
        assert snapshot(bytes.fromhex(after))==between['expected_state']
        assert b['input']['initial_checker_hex']==after
        x,y=bytes.fromhex(before),bytes.fromhex(after)
        assert x[0x1a8:0x1bc]==y[0x1a8:0x1bc]
        if between['operation']=='original_partial_reset_boundary':
            assert x[0x104:0x106]==y[0x104:0x106] and x[0x1bc]==y[0x1bc] and x[0xa0:0xa4]==y[0xa0:0xa4]
        else:
            assert y[0x104:0x106]==bytes(2) and y[0x1bc]==0 and y[0xa0:0xa4]==bytes(4)
            assert y[0x158:0x160]==x[0x150:0x158]
    assert len(allcases)==545
    # Unsafe preconditions must not silently acquire normal-return fixtures.
    invalid=copy.deepcopy(raw['scenarios'][0]['input']);invalid['npc_present']=False
    try:derive(invalid)
    except AssertionError:pass
    else:raise AssertionError('Null NPC accidentally modeled as no-op')
    for n in [6,127,128,255]:
        invalid=copy.deepcopy(raw['scenarios'][0]['input']);m=bytearray.fromhex(invalid['initial_checker_hex']);m[0x1bc]=n;invalid['initial_checker_hex']=m.hex()
        try:derive(invalid)
        except AssertionError:pass
        else:raise AssertionError(('Invalid count admitted to normal oracle',n))
    print(json.dumps(dict(result='PASS',scope='Independent source specification regeneration, second event-replay formulation, fixed arithmetic/source-order assertions and reset-byte boundary checks. No production tests or original GS execution/emulation.',single_scenarios=355,linked_two_call_scenarios=84,chained_three_call_scenarios=2,reset_linked_scenarios=8,total_caller_invocations=545,null_normal_cases=0,source_scenarios_sha256=hashlib.sha256(decoded_bytes(ROOT/'source_scenarios.json')).hexdigest(),linked_scenarios_sha256=hashlib.sha256(decoded_bytes(ROOT/'linked_scenarios.json')).hexdigest(),reset_scenarios_sha256=hashlib.sha256((ROOT/'reset_scenarios.json').read_bytes()).hexdigest()),indent=2))
if __name__=='__main__':main()
