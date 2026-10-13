#!/usr/bin/env python3
"""Check independent source fixture consistency and manually specified invariants."""
from collections import Counter
import hashlib
import json
from pathlib import Path
import struct
from oracle_model import SOURCE_SHA, STAGES, derive

ROOT=Path(__file__).resolve().parent

def main():
    inputs=json.loads((ROOT/'source_inputs.json').read_text())
    fixtures=json.loads((ROOT/'source_scenarios.json').read_text())
    assert inputs['source_elf_sha256']==fixtures['source_elf_sha256']==SOURCE_SHA
    assert len(inputs['scenarios'])==len(fixtures['scenarios'])==223
    scenarios={s['id']:s for s in fixtures['scenarios']}
    assert len(scenarios)==223
    for source,fixture in zip(inputs['scenarios'],fixtures['scenarios']):
        assert {k:v for k,v in fixture.items() if k!='expected'}==source
        assert fixture['expected']==derive(source['input'])
        expected=fixture['expected']
        for state in [expected['final_state']]+[x['state_before'] for x in expected['observable_reads']]:
            b=bytes.fromhex(state['checker_hex'])
            assert hashlib.sha256(b).hexdigest()==state['checker_sha256']
            assert state['count']==b[0x1bc] and 0<=state['count']<=5
            assert state['cache_a8_14c_hex']==b[0xa8:0x14c].hex()
            assert state['pending_pairs_hex']==b[0x1a8:0x1bc].hex()
        before=bytes.fromhex(source['input']['initial_checker_hex'])
        after=bytes.fromhex(expected['final_state']['checker_hex'])
        mutable=set(range(0x1a8,0x1bd))|set(range(0xc4,0xe4))
        assert all(a==b for i,(a,b) in enumerate(zip(before,after)) if i not in mutable)
        assert 'source_internal_trace' not in expected

    def final(name): return bytes.fromhex(scenarios[name]['expected']['final_state']['checker_hex'])
    def events(name): return scenarios[name]['expected']['observable_reads']
    def ports(name): return [x['port'] for x in events(name)]
    def attrs(name): return [x['index'] for x in events(name) if x['port']=='attr']

    checks=0
    for count in range(6):
        for prefix in ['null_npc','all_equal']:
            key=f'{prefix}_count{count}'
            assert final(key).hex()==scenarios[key]['input']['initial_checker_hex']
            if prefix=='null_npc': assert events(key)==[]
            else: assert attrs(key)==[x[0] for x in STAGES]
            checks+=1
        for stage,(index,offset,selector) in enumerate(STAGES,1):
            key=f'only_stage{stage}_dirty_count{count}'
            e=scenarios[key]['expected']; m=final(key)
            dual=selector not in (0x18,0x19)
            accepted=count<=(2 if dual else 4)
            amount=2 if dual else 1
            assert m[0x1bc]==count+(amount if accepted else 0)
            value=0x89abcdef-stage
            assert struct.unpack_from('<I',m,offset)[0]==(value if accepted else 0)
            expectedattrs=[x[0] for x in STAGES[:stage-1]]+[index,index]
            if accepted: expectedattrs += [x[0] for x in STAGES[stage:]]
            assert attrs(key)==expectedattrs
            if accepted:
                if dual:
                    assert struct.unpack_from('<HHHH',m,0x1a8+4*count)==(selector-1,value>>16,selector,value&0xffff)
                else:
                    assert struct.unpack_from('<HH',m,0x1a8+4*count)==(selector,value&0xffff)
            else:
                assert m.hex()==scenarios[key]['input']['initial_checker_hex']
            checks+=1
    for stage,(index,offset,selector) in enumerate(STAGES,1):
        for suffix,value,reads in [('different',2,2),('equal',1,1)]:
            key=f'stage{stage}_cache_before_getter_{suffix}'
            assert struct.unpack_from('<I',final(key),offset)[0]==value
            assert attrs(key).count(index)==reads
            checks+=1
        key=f'stage{stage}_second_returns_old'
        assert struct.unpack_from('<I',final(key),offset)[0]==10
        assert final(key)[0x1bc]==(1 if selector in(0x18,0x19) else 2)
        assert attrs(key).count(index)==2
        key=f'stage{stage}_first_equal_unread_next'
        assert final(key)[0x1bc]==0 and attrs(key).count(index)==1
        checks+=2
    assert ports('inner_clear')[:3]==['flag','flag','attr']
    assert ports('negative_index')[:6]==['flag','flag','owner_index','global','pool_pointer','attr']
    assert ports('index_eq_count')[:7]==['flag','flag','owner_index','global','pool_pointer','pool_count','attr']
    assert ports('zero_valid')[:8]==['flag','flag','owner_index','global','pool_pointer','pool_count','pool_array','pool_entry']
    for key in ['zero_valid','zero_null_entry']:
        assert len(events(key))==17 and final(key)[0x1bc]==1
    checks+=6
    prefix_counts={'four_pairs_remaining_equal':4,'four_pairs_scalar_fills':5,'five_pairs_scalar_rejects':5,
                   'scalars_then_dual_then_reject':4,'exact_two_free_dual_rejects':3,'all_dirty_count0':5,
                   'all_dirty_count2':4,'all_dirty_count5':5,'scalar_then_late_dual':4,
                   'two_scalars_then_last_dual':4,'all_remaining_equal_at_five':5,'tail_dual_strict_count3':3}
    for name,count in prefix_counts.items():
        assert final(name)[0x1bc]==count
        checks+=1
    assert attrs('five_pairs_scalar_rejects')==[1,1,14,14,16,16,17,17]
    assert attrs('all_dirty_count2')==[1,1,14,14]
    assert attrs('all_dirty_count5')==[1,1]
    for stage in (3,4):
        _,offset,_=STAGES[stage-1]
        for raw in [0x11234,0xffff8000,0x80000000,0xffffffff]:
            key=f'stage{stage}_widecache_{raw:08x}'
            assert final(key+'_first')[0x1bc]==1 and final(key+'_second')[0x1bc]==0
            assert struct.unpack_from('<I',final(key+'_first'),offset)[0]==raw
            assert struct.unpack_from('<I',final(key+'_second'),offset)[0]==raw
            checks+=1
    linked=json.loads((ROOT/'linked_scenarios.json').read_text())
    assert len(linked['scenarios'])==16
    for sequence in linked['scenarios']:
        first,second=sequence['first'],sequence['second']
        assert derive(first['input'])==first['expected']
        assert derive(second['input'])==second['expected']
        after_first=bytearray.fromhex(first['expected']['final_state']['checker_hex'])
        after_first[0x1bc]=0
        assert after_first.hex()==second['input']['initial_checker_hex']
        assert sequence['between_calls']['preserve_all_other_bytes'] is True
        if 'widecache' in sequence['id']:
            assert second['expected']['final_state']['count']==0
            assert second['expected']['final_state']['checker_hex']==after_first.hex()
        else:
            assert first['expected']['final_state']['count']==5
            assert second['expected']['final_state']['count'] in (1,2)
    # Externally observed read-order differences are inferred from real mutation
    # callbacks and final buffers, never from invented implementation labels.
    result={'result':'PASS','scope':'Independent specification self-consistency plus source-derived manual invariant checks. No production caller executed; not original ELF execution/emulation.',
            'scenarios':223,'linked_two_call_sequences':16,'categories':dict(Counter(x['category'] for x in fixtures['scenarios'])),
            'manual_invariant_groups_checked':checks+3,
            'fixture_sha256':hashlib.sha256((ROOT/'source_scenarios.json').read_bytes()).hexdigest(),
            'linked_fixture_sha256':hashlib.sha256((ROOT/'linked_scenarios.json').read_bytes()).hexdigest()}
    print(json.dumps(result,indent=2))

if __name__=='__main__': main()
