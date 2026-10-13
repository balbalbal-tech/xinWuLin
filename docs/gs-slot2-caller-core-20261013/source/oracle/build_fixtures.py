#!/usr/bin/env python3
"""Create source-only synthetic slot2 fixtures; no original GS or production code."""
import copy
import hashlib
import json
from pathlib import Path
import struct
from oracle_model import SOURCE_SHA, STAGES, derive

ROOT=Path(__file__).resolve().parent
TEMPLATE=bytes((i*37+11)&255 for i in range(448))

def r32(value,mutations=None):
    result={'raw32_hex':f'{value&0xffffffff:08x}'}
    if mutations: result['mutations']=mutations
    return result

def r64(value): return {'raw64_hex':f'{value:016x}'}

def base(count=0):
    memory=bytearray(TEMPLATE)
    struct.pack_into('<I',memory,0xa0,2)
    for _,offset,_ in STAGES: struct.pack_into('<I',memory,offset,0)
    for n in range(5): struct.pack_into('<HH',memory,0x1a8+4*n,0x7000+n,0x9000+n)
    memory[0x1bc]=count
    return {'initial_checker_hex':memory.hex(),'npc_present':True,
            'streams':{'flags':[r32(0)],'owner_index':[r32(0)],'global':[r64(0x0000000012340000)],
                       'pool_pointer':[r64(0x0000000023450000)],'pool_count':[r32(1)],
                       'pool_array':[r64(0x0000000034560000)],'pool_entry':[r64(0x0000000045670000)],
                       'attrs':{str(index):[r32(0),r32(0)] for index,_,_ in STAGES}}}

def cache(spec,offset,value):
    memory=bytearray.fromhex(spec['initial_checker_hex'])
    struct.pack_into('<I',memory,offset,value&0xffffffff)
    spec['initial_checker_hex']=memory.hex()

def attr(spec,stage,first,second=None):
    index=STAGES[stage-1][0]
    spec['streams']['attrs'][str(index)]=[r32(first),r32(first if second is None else second)]

def main():
    scenarios=[]
    def add(name,category,spec,scope='source_normal_domain'):
        scenarios.append({'id':name,'category':category,'source_equivalence_scope':scope,'input':spec})
    for count in range(6):
        s=base(count); s['npc_present']=False
        add(f'null_npc_count{count}','null_npc',s)
        add(f'all_equal_count{count}','all_equal_capacity',base(count))
        for stage in range(1,9):
            s=base(count); attr(s,stage,0x10203040+stage,0x89abcdef-stage)
            add(f'only_stage{stage}_dirty_count{count}','individual_capacity_matrix',s)
    for name,flags in [('outer_clear',[0]),('outer_nonzero_without_bit',[0xfffffdff]),
                       ('inner_clear',[0x200,0]),('inner_nonzero_without_bit',[0x200,0xfffffdff])]:
        s=base(); s['streams']['flags']=[r32(v) for v in flags]
        attr(s,3,0x4444)
        add(name,'conditional_flags',s)
    poolcases=[('negative_index',-1,1,0x45670000),('min_index',-0x80000000,1,0x45670000),
               ('zero_valid',0,1,0x45670000),('zero_null_entry',0,1,0),('last_valid',3,4,0x45670000),
               ('index_eq_count',4,4,0x45670000),('index_above_count',5,4,0x45670000),
               ('empty_pool',0,0,0x45670000),('negative_count',0,-1,0x45670000),
               ('max_index_eq_count',0x7fffffff,0x7fffffff,0x45670000),
               ('max_count_valid',0x7ffffffe,0x7fffffff,0x45670000)]
    for name,index,count,entry in poolcases:
        s=base(); s['streams']['flags']=[r32(0x200),r32(0x80000201)]
        s['streams']['owner_index']=[r32(index)]; s['streams']['pool_count']=[r32(count)]
        s['streams']['pool_entry']=[r64(entry)]; attr(s,3,0x55aa)
        add(name,'signed_pool_boundary',s)
    for stage in range(1,9):
        index,offset,_=STAGES[stage-1]
        s=base(); cache(s,offset,10); attr(s,stage,11,10)
        add(f'stage{stage}_second_returns_old','second_value_no_recompare',s)
        s=base(); attr(s,stage,0,0xffffffff)
        add(f'stage{stage}_first_equal_unread_next','equal_avoids_second_read',s)
        for raw in [0,1,0x7fffffff,0x80000000,0xffffffff,0x00008000,0xffff8000,0x0000ffff,0x89abcdef]:
            s=base(); cache(s,offset,raw^0xffffffff); attr(s,stage,raw)
            add(f'stage{stage}_raw_{raw:08x}','raw32_patterns',s)
        for cached_first_equal in (False,True):
            s=base(); initial=0; first=0 if cached_first_equal else 1
            mutation=[{'checker_offset_hex':hex(offset),'bytes_hex':struct.pack('<I',1).hex()}]
            s['streams']['attrs'][str(index)]=[r32(first,mutation),r32(2)]
            add(f'stage{stage}_cache_before_getter_{"equal" if cached_first_equal else "different"}',
                'cache_read_before_getter',s,'source_order_probe_outside_normal_alias_domain')
    sequences=[('four_pairs_remaining_equal',0,[1,2]),('four_pairs_scalar_fills',0,[1,2,3]),
               ('five_pairs_scalar_rejects',0,[1,2,3,4]),('scalars_then_dual_then_reject',0,[3,4,5,6]),
               ('exact_two_free_dual_rejects',1,[1,2]),('all_dirty_count0',0,list(range(1,9))),
               ('all_dirty_count2',2,list(range(1,9))),('all_dirty_count5',5,list(range(1,9))),
               ('scalar_then_late_dual',1,[3,5]),('two_scalars_then_last_dual',0,[3,4,8]),
               ('all_remaining_equal_at_five',4,[3]),('tail_dual_strict_count3',3,[8])]
    for name,count,dirty in sequences:
        s=base(count)
        for stage in dirty: attr(s,stage,stage,0xa0000000+stage)
        add(name,'early_exit_prefix',s)
    for stage in (3,4):
        _,offset,_=STAGES[stage-1]
        for old,new in [(0x1234,0x11234),(0x8000,0xffff8000),(0,0x80000000),(0,0xffffffff)]:
            s=base(); cache(s,offset,old); attr(s,stage,new)
            add(f'stage{stage}_widecache_{new:08x}_first','widecache_recurrence_first',s)
            s=base(); cache(s,offset,new); attr(s,stage,new)
            add(f'stage{stage}_widecache_{new:08x}_second','widecache_recurrence_second',s)
    for stage in range(1,9):
        s=base(5); attr(s,stage,0x12345678,0x87654321)
        add(f'stage{stage}_after_reject_before_drain','capacity_retry_first',s)
        s=base(0); attr(s,stage,0x12345678,0x87654321)
        add(f'stage{stage}_retry_after_external_drain','capacity_retry_second',s)
    assert len({s['id'] for s in scenarios})==len(scenarios)
    envelope={'schema_version':1,'source_elf_sha256':SOURCE_SHA,'storage_template_hex':TEMPLATE.hex(),
              'provenance':'Independent source-only specification and raw synthetic tests, frozen before reading production slot2 source. No original GS execution/instruction emulation.',
              'scenarios':scenarios}
    (ROOT/'source_inputs.json').write_text(json.dumps(envelope,ensure_ascii=False,indent=2)+'\n')
    full=copy.deepcopy(envelope)
    for scenario in full['scenarios']: scenario['expected']=derive(scenario['input'])
    (ROOT/'source_scenarios.json').write_text(json.dumps(full,ensure_ascii=False,indent=2)+'\n')
    sample=copy.deepcopy(full); sample['scenarios']=[next(s for s in full['scenarios'] if s['id']=='zero_valid'),
                                                  next(s for s in full['scenarios'] if s['id']=='stage1_cache_before_getter_different')]
    (ROOT/'SAMPLE.json').write_text(json.dumps(sample,ensure_ascii=False,indent=2)+'\n')
    by_id={s['id']:s for s in full['scenarios']}
    links=[]
    for stage in (3,4):
        for raw in [0x11234,0xffff8000,0x80000000,0xffffffff]:
            prefix=f'stage{stage}_widecache_{raw:08x}'
            links.append((prefix,prefix+'_first',prefix+'_second'))
    for stage in range(1,9):
        links.append((f'stage{stage}_capacity_retry',f'stage{stage}_after_reject_before_drain',f'stage{stage}_retry_after_external_drain'))
    linked={'schema_version':1,'source_elf_sha256':SOURCE_SHA,'scope':'Two actual calls with external count-only drain between them; use actual first-call state for the second call.', 'scenarios':[]}
    for name,firstid,secondid in links:
        first=copy.deepcopy(by_id[firstid]); second=copy.deepcopy(by_id[secondid])
        memory=bytearray.fromhex(first['expected']['final_state']['checker_hex'])
        memory[0x1bc]=0
        second['input']['initial_checker_hex']=memory.hex()
        second['expected']=derive(second['input'])
        linked['scenarios'].append({'id':name,'first':first,'between_calls':{'action':'external_count_only_drain','checker_offset_hex':'0x1bc','value':0,'preserve_all_other_bytes':True},'second':second})
    (ROOT/'linked_scenarios.json').write_text(json.dumps(linked,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({'result':'GENERATED','scenarios':len(scenarios),'fixture_sha256':hashlib.sha256((ROOT/'source_scenarios.json').read_bytes()).hexdigest()},indent=2))

if __name__=='__main__': main()
