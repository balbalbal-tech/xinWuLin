#!/usr/bin/env python3
"""Generate independent source fixtures before reading slot4 production."""
import copy,hashlib,json,struct
from pathlib import Path
from oracle_model import SOURCE_SHA,STAGES,derive,snapshot
ROOT=Path(__file__).resolve().parent
TEMPLATE=bytes((i*37+11)&255 for i in range(448))
def r32(v,mutations=None):
    r=dict(raw32_hex=f'{v&0xffffffff:08x}')
    if mutations:r['mutations']=mutations
    return r
def r64(v):return dict(raw64_hex=f'{v:016x}')
def base(count=0):
    m=bytearray(TEMPLATE);struct.pack_into('<I',m,0xa0,4)
    for _,off,_ in STAGES:struct.pack_into('<H',m,off,0)
    for n in range(5):struct.pack_into('<HH',m,0x1a8+4*n,0x7000+n,0x9000+n)
    m[0x1bc]=count
    return dict(initial_checker_hex=m.hex(),npc_present=True,streams=dict(flags=[r32(0)],owner_index=[r32(0)],**{'global':[r64(0x12340000)]},pool_pointer=[r64(0x23450000)],pool_count=[r32(1)],pool_array=[r64(0x34560000)],pool_entry=[r64(0x45670000)],attrs={str(idx):[r32(0),r32(0)] for indexes,_,_ in STAGES for idx in indexes}))
def cache(spec,stage,v):
    m=bytearray.fromhex(spec['initial_checker_hex']);struct.pack_into('<H',m,STAGES[stage-1][1],v&65535);spec['initial_checker_hex']=m.hex()
def attr(spec,stage,first,second=None):
    indexes=STAGES[stage-1][0];second=first if second is None else second
    # Composite generic vectors use high=0, low=desired raw32; specialized cases
    # separately test nonzero/moving high operands and SHL/ADD overflow.
    if len(indexes)==2:spec['streams']['attrs'][str(indexes[0])]=[r32(0),r32(0)]
    spec['streams']['attrs'][str(indexes[-1])]=[r32(first),r32(second)]
def composite(spec,first,second=None):
    second=first if second is None else second
    spec['streams']['attrs']['158']=[r32(first[0]),r32(second[0])]
    spec['streams']['attrs']['157']=[r32(first[1]),r32(second[1])]
def dump(name,data):(ROOT/name).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n')
def main():
    cases=[]
    def add(name,category,spec,scope='source_normal_domain'):
        cases.append(dict(id=name,category=category,source_equivalence_scope=scope,input=spec))
    for count in range(6):
        add(f'all_equal_count{count}','all_equal_capacity',base(count))
        for stage in range(1,10):
            s=base(count);attr(s,stage,0x10203040+stage,0x89abcdef-stage)
            add(f'only_stage{stage}_dirty_count{count}','individual_capacity_matrix',s)
    for name,flags in [('outer_clear',[0]),('outer_high_without_bit',[0xfffffdff]),('inner_clear',[0x200,0]),('inner_high_without_bit',[0x200,0xfffffdff])]:
        s=base();s['streams']['flags']=[r32(x) for x in flags];attr(s,6,0x1234)
        add(name,'conditional_flags',s)
    poolcases=[('negative_index',-1,1,0x45670000),('min_index',-0x80000000,1,0x45670000),('zero_valid',0,1,0x45670000),('zero_null_entry',0,1,0),('last_valid',3,4,0x45670000),('index_eq_count',4,4,0x45670000),('index_above_count',5,4,0x45670000),('empty_pool',0,0,0x45670000),('negative_count',0,-1,0x45670000),('min_count',0,-0x80000000,0x45670000),('max_index_eq_count',0x7fffffff,0x7fffffff,0x45670000),('max_count_valid',0x7ffffffe,0x7fffffff,0x45670000)]
    for name,index,count,entry in poolcases:
        s=base();s['streams']['flags']=[r32(0x200),r32(0x80000201)]
        s['streams']['owner_index']=[r32(index)];s['streams']['pool_count']=[r32(count)];s['streams']['pool_entry']=[r64(entry)];attr(s,6,0x55aa)
        add(name,'signed_pool_boundary',s)
    patterns=[0,1,0x7fff,0x8000,0xffff,0x10000,0xffff8000,0xffffffff,0x80000000,0x12345678]
    for stage in range(1,10):
        indexes,off,_=STAGES[stage-1]
        s=base();cache(s,stage,10);attr(s,stage,11,10);add(f'stage{stage}_second_returns_old','second_value_no_recompare',s)
        s=base();attr(s,stage,0,0xffffffff);add(f'stage{stage}_first_equal_unread_next','equal_avoids_second_read',s)
        for raw in patterns:
            s=base();cache(s,stage,1 if raw&65535==0 else 0);attr(s,stage,raw)
            add(f'stage{stage}_raw_{raw:08x}','raw32_patterns',s)
            s=base();cache(s,stage,raw);attr(s,stage,raw)
            add(f'stage{stage}_cached_{raw:08x}','signed_cache_comparison',s)
        for equal in [False,True]:
            s=base();attr(s,stage,0 if equal else 1,2)
            # Inject at the first source load (9e on composite), after cached EBX
            # has been read but before the comparison operand is complete.
            s['streams']['attrs'][str(indexes[0])][0]['mutations']=[dict(checker_offset_hex=hex(off),bytes_hex=struct.pack('<H',1).hex())]
            add(f'stage{stage}_cache_before_getter_{"equal" if equal else "different"}','cache_read_before_getter',s,'source_order_probe_outside_normal_alias_domain')
    for count in range(6):
        s=base(count)
        for stage in range(1,10):attr(s,stage,stage,stage+0x100)
        add(f'all_dirty_count{count}','early_exit_prefix',s)
    for dirty in [[1],[9],[1,9],[3,5,9],[2,4,6,8,9],[1,2,3,4,5],[1,2,3,4,6,9],[6,7,8,9]]:
        s=base(1)
        for stage in dirty:attr(s,stage,stage)
        add('dirty_subset_'+'_'.join(map(str,dirty)),'early_exit_prefix',s)
    gold=json.loads((ROOT/'ARITHMETIC_GOLDENS.json').read_text())['vectors']
    for n,g in enumerate(gold):
        a,b,out=(int(g[k],16) for k in ['read_9e','read_9d','computed_raw32'])
        for cached in [False,True]:
            s=base();cache(s,6,out if cached else (1 if out%65536==0 else 0));composite(s,(a,b))
            add(f'composite_golden{n:02d}_{"cached" if cached else "new"}','composite_arithmetic',s)
    for name,count,old,first,second in [('moving_both',0,0,(1,2),(2,3)),('moving_both_full',5,0,(1,2),(2,3)),('second_returns_old',0,10,(1,2),(0,10)),('equal_avoids_whole_second_group',0,0x102,(1,2),(2,3)),('high_only_change',0,0,(1,2),(2,2)),('low_only_change',0,0,(1,2),(1,3)),('second_wraps_to_old',0,0,(1,2),(0x1000000,0))]:
        s=base(count);cache(s,6,old);composite(s,first,second);add('composite_'+name,'composite_reread',s)
    for stage in range(1,10):
        for count in [5,0]:
            s=base(count);attr(s,stage,0x12345678,0x87654321)
            add(f'stage{stage}_capacity_retry_count{count}','capacity_retry',s)
    assert len({c['id'] for c in cases})==len(cases)
    env=dict(schema_version=1,source_elf_sha256=SOURCE_SHA,storage_template_hex=TEMPLATE.hex(),provenance='Independent source-only raw-memory specification; frozen before reading slot4 production. No original GS execution or instruction emulation.',scenarios=cases)
    dump('source_inputs.json',env)
    full=copy.deepcopy(env)
    for c in full['scenarios']:c['expected']=derive(c['input'])
    dump('source_scenarios.json',full)
    examples=['zero_valid','composite_moving_both_full','stage6_cache_before_getter_different']
    sample=copy.deepcopy(full);sample['scenarios']=[next(c for c in full['scenarios'] if c['id']==x) for x in examples];dump('SAMPLE.json',sample)
    # Continuous two-call sequences. Second input checker derives from first's
    # source-model output; candidate MUST substitute its actual prior output.
    linked=[]
    def link(name,first,second_template):
        first=copy.deepcopy(first);first_case=dict(id=name+'_first',input=first,expected=derive(first))
        m=bytearray.fromhex(first_case['expected']['final_state']['checker_hex']);m[0x1bc]=0
        second=copy.deepcopy(second_template);second['initial_checker_hex']=m.hex()
        linked.append(dict(id=name,first=first_case,between_calls=dict(operation='external_count_only_drain',checker_offset_hex='0x1bc',raw8_hex='00',preserve_all_other_bytes=True),second=dict(id=name+'_second',input=second,expected=derive(second))))
    for stage in range(1,10):
        for raw in [0x7fff,0x8000,0xffff,0xffff8000,0xffffffff,0x10000,0x80000000]:
            s=base();attr(s,stage,raw);link(f'stage{stage}_stable_{raw:08x}',s,s)
        a=base(5);b=base();attr(a,stage,0x12345678,0x87654321);attr(b,stage,0x12345678,0x87654321)
        link(f'stage{stage}_capacity_failure_then_drain',a,b)
    for n,g in enumerate(gold):
        s=base();a,b=(int(g[k],16) for k in ['read_9e','read_9d']);out=int(g['computed_raw32'],16)
        cache(s,6,1 if out%65536==0 else 0);composite(s,(a,b));link(f'composite_stable_golden{n:02d}',s,s)
    dump('linked_scenarios.json',dict(schema_version=1,source_elf_sha256=SOURCE_SHA,provenance=env['provenance'],scenarios=linked))
    chains=[]
    for canonical in [True,False]:
        current=base();calls=[]
        for stage in range(1,10):attr(current,stage,stage if canonical else 0x10000)
        for n in range(3):
            inp=copy.deepcopy(current);expected=derive(inp);calls.append(dict(id=f'call{n+1}',input=inp,expected=expected))
            current['initial_checker_hex']=expected['final_state']['checker_hex'];m=bytearray.fromhex(current['initial_checker_hex']);m[0x1bc]=0;current['initial_checker_hex']=m.hex()
        chains.append(dict(id='canonical_progression' if canonical else 'noncanonical_prefix_starvation',between_calls=dict(operation='external_count_only_drain',checker_offset_hex='0x1bc',raw8_hex='00',preserve_all_other_bytes=True),calls=calls))
    dump('chained_scenarios.json',dict(schema_version=1,source_elf_sha256=SOURCE_SHA,provenance=env['provenance'],scenarios=chains))
    print(json.dumps(dict(single_cases=len(cases),linked_two_call_cases=len(linked),three_call_chains=len(chains)),indent=2))
if __name__=='__main__':main()
