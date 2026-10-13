#!/usr/bin/env python3
"""Check frozen fixture consistency plus independent explicit invariants; no GS/production/SDK."""
from collections import Counter
import hashlib
import gzip
import json
from pathlib import Path
import struct
from oracle_model import SOURCE_SHA,STAGES,derive,sx16
ROOT=Path(__file__).resolve().parent

def check_case(case):
    e=case['expected']; assert e==derive(case['input'])
    assert 'source_internal_trace' not in e
    before=bytes.fromhex(case['input']['initial_checker_hex']);after=bytes.fromhex(e['final_state']['checker_hex'])
    mutable=set(range(0xe4,0xf4))|set(range(0x1a8,0x1bd))
    assert all(a==b for offset,(a,b) in enumerate(zip(before,after)) if offset not in mutable)
    for snap in [e['final_state']]+[r['state_before'] for r in e['observable_reads']]+[r['state_after_injected_mutation'] for r in e['observable_reads'] if 'state_after_injected_mutation' in r]:
        raw=bytes.fromhex(snap['checker_hex']);assert len(raw)==448
        assert snap['checker_sha256']==hashlib.sha256(raw).hexdigest()
        assert snap['count']==raw[0x1bc] and 0<=snap['count']<=5
        assert snap['cache_a8_14c_hex']==raw[0xa8:0x14c].hex()
        assert snap['pending_pairs_hex']==raw[0x1a8:0x1bc].hex()
    return after

def main():
    inp=json.loads((ROOT/'source_inputs.json').read_text());fx=json.loads(gzip.decompress((ROOT/'source_scenarios.json.gz').read_bytes()))
    assert inp['source_elf_sha256']==fx['source_elf_sha256']==SOURCE_SHA
    assert len(inp['scenarios'])==len(fx['scenarios'])==1713
    byid={c['id']:c for c in fx['scenarios']};assert len(byid)==1713
    for a,b in zip(inp['scenarios'],fx['scenarios']):
        assert a=={k:v for k,v in b.items() if k!='expected'}
        check_case(b)
    def mem(name):return bytes.fromhex(byid[name]['expected']['final_state']['checker_hex'])
    def reads(name):return byid[name]['expected']['observable_reads']
    def sources(name):return [(r['port'],r.get('offset',r.get('index'))) for r in reads(name) if r['port'] in ('direct16','direct32','attr')]
    def cache(name,stage):return struct.unpack_from('<H',mem(name),STAGES[stage-1][2])[0]
    seq=[(s[0],s[1]) for s in STAGES]; checks=0
    for count in range(6):
        assert reads(f'null_npc_count{count}')==[]
        assert sources(f'all_equal_count{count}')==seq
        for name in [f'null_npc_count{count}',f'all_equal_count{count}']:
            assert mem(name).hex()==byid[name]['input']['initial_checker_hex'];checks+=1
        for stage in range(1,9):
            name=f'only_stage{stage}_dirty_count{count}'; accepted=count<5
            expected=seq[:stage-1]+[seq[stage-1]]*2+(seq[stage:] if accepted else [])
            assert sources(name)==expected
            assert mem(name)[0x1bc]==count+accepted
            assert cache(name,stage)==(stage+100 if accepted else 0)
            if accepted:assert struct.unpack_from('<HH',mem(name),0x1a8+4*count)==(STAGES[stage-1][3],stage+100)
            else:assert mem(name).hex()==byid[name]['input']['initial_checker_hex']
            checks+=1
        for mask in range(256):
            name=f'mask{mask:02x}_count{count}';expected=[];current=count;successes=[];rejected=None
            for stage in range(1,9):
                expected.append(seq[stage-1])
                if mask&(1<<(stage-1)):
                    expected.append(seq[stage-1])
                    if current==5:rejected=stage;break
                    successes.append(stage);current+=1
            assert sources(name)==expected
            assert mem(name)[0x1bc]==current
            for stage in range(1,9):assert cache(name,stage)==(stage if stage in successes else 0)
            for slot,stage in enumerate(successes,count):assert struct.unpack_from('<HH',mem(name),0x1a8+4*slot)==(STAGES[stage-1][3],stage)
            assert byid[name]['expected']['stop_reason']==(f'helper_rejected_stage{rejected}' if rejected else 'completed_eight_stages')
            checks+=1
    for stage in range(1,9):
        name=f'stage{stage}_second_returns_old';assert cache(name,stage)==10 and mem(name)[0x1bc]==1
        assert sources(name).count(seq[stage-1])==2
        name=f'stage{stage}_first_equal_unread_next';assert cache(name,stage)==10 and mem(name)[0x1bc]==0
        assert sources(name).count(seq[stage-1])==1
        for suffix,cachevalue,numreads in [('equal',2,1),('different',3,2)]:
            name=f'stage{stage}_cache_before_source_{suffix}'
            assert cache(name,stage)==cachevalue and sources(name).count(seq[stage-1])==numreads
        checks+=4
    def ports(name):return [r['port'] for r in reads(name)]
    assert ports('outer_other_bits')[:2]==['flag','direct32']
    assert ports('inner_clear')[:3]==['flag','flag','direct32']
    for name in ('negative_index','negative_index_intmin'):
        assert ports(name)[:6]==['flag','flag','owner_index','global','pool_pointer','direct32']
    for name in ('index_eq_count','index_gt_count','pool_count_zero','pool_count_negative'):
        assert ports(name)[:7]==['flag','flag','owner_index','global','pool_pointer','pool_count','direct32']
    for name in ('zero_valid','zero_null_entry','positive_valid'):
        assert ports(name)[:8]==['flag','flag','owner_index','global','pool_pointer','pool_count','pool_array','pool_entry']
        assert len(reads(name))==17 and mem(name)[0x1bc]==1
    assert mem('zero_valid')==mem('zero_null_entry')
    checks+=12
    linked=json.loads((ROOT/'linked_scenarios.json').read_text())['scenarios'];assert len(linked)==74
    for link in linked:
        first,second=link['first'],link['second'];ma=check_case(first);mb=check_case(second)
        bridge=bytearray(ma);bridge[0x1bc]=0
        assert bytes(bridge).hex()==second['input']['initial_checker_hex']
        if 'width_golden' in link:
            golden=link['width_golden'];stage=golden['stage'];port,key,offset,selector=STAGES[stage-1]
            expectedrepeat=golden['repeat_on_next_visit_after_harness_drain']
            assert ma[0x1bc]==1 and mb[0x1bc]==int(expectedrepeat)
            assert struct.unpack_from('<H',ma,offset)[0]==int(golden['cache_after_success'],16)
            stream=[r for r in second['expected']['observable_reads'] if r['port']==port and r.get('offset',r.get('index'))==key]
            assert len(stream)==(2 if expectedrepeat else 1)
        elif link['id'].startswith('failure_retry'):
            assert ma.hex()==first['input']['initial_checker_hex'] and mb[0x1bc]==1
        else:
            assert link['id']=='all_dirty_two_visits' and ma[0x1bc]==5 and mb[0x1bc]==3
            assert first['expected']['stop_reason']=='helper_rejected_stage6'
            for stage,(_,_,offset,_) in enumerate(STAGES,1):assert struct.unpack_from('<H',mb,offset)[0]==stage
        checks+=1
    # Pure algebra coverage only: this does not run196608 production scenarios.
    for raw in range(65536):
        assert sx16(raw)&0xffff==raw
        assert raw==struct.unpack('<H',struct.pack('<H',raw))[0]
    print(json.dumps({'result':'PASS','single_scenarios':1713,'linked_scenarios':74,'linked_calls':148,
      'explicit_invariant_cases':checks,'word_domain_algebra_values':65536,
      'production_tested':False,'original_elf_executed_or_emulated':False,
      'scope':'Specification replay, full state/trace consistency and separately stated branch/width/owner/linked invariants; no proof of production/helper internal callback order.'},indent=2))

if __name__=='__main__':main()
