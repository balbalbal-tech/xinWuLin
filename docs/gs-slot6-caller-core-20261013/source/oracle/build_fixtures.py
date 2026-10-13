"""Freeze source-only fixtures; never imports or reads slot6 production."""
import copy,json,struct,gzip
from pathlib import Path
from oracle_model import SOURCE_SHA,STAGES,derive
ROOT=Path(__file__).resolve().parent
TEMPLATE=bytes((i*29+17)&255 for i in range(448))
def r32(v):return dict(raw32_hex=f'{v&0xffffffff:08x}')
def r64(v):return dict(raw64_hex=f'{v:016x}')
def base(count=0):
    m=bytearray(TEMPLATE);struct.pack_into('<I',m,0xa0,6)
    for _,off,width,_ in STAGES:m[off:off+width]=(2 if off==0x146 else 0).to_bytes(width,'little')
    for n in range(5):struct.pack_into('<HH',m,0x1a8+n*4,0x7000+n,0x9000+n)
    m[0x1bc]=count
    return dict(initial_checker_hex=m.hex(),npc_present=True,npc_handle_raw64_hex='0000000078912340',streams=dict(flags=[r32(0x200),r32(0x200)],owner_index=[r32(0)],**{'global':[r64(0x12340000)]},pool_pointer=[r64(0x23450000)],pool_count=[r32(1)],pool_array=[r64(0x34560000)],pool_entry=[r64(0x45670000)],owner_fields={str(src):[r32(2 if src==0x3a8 else 0) for _ in range(4)] for _,_,_,src in STAGES if src is not None},attrs={str(0x18a):[r32(0),r32(0xdeadbeef)]}))
def set_cache(s,stage,v):
    _,off,width,_=STAGES[stage-1];m=bytearray.fromhex(s['initial_checker_hex']);m[off:off+width]=(v%2**(width*8)).to_bytes(width,'little');s['initial_checker_hex']=m.hex()
def field(s,offset,values):s['streams']['owner_fields'][str(offset)]=[r32(x) for x in values]
def set_stage(s,stage,first,second=None):
    # first/second are the raw value of this stage's projection (or predivision
    # raw input for stage7); packed sibling halves remain baseline zero.
    if second is None:second=first
    _,_,_,src=STAGES[stage-1]
    if stage==9:s['streams']['attrs'][str(0x18a)]=[r32(first),r32(second)]
    elif stage in (3,5):field(s,src,[first&65535,second&65535,0,0])
    elif stage in (4,6):field(s,src,[0,(first&65535)<<16,(second&65535)<<16])
    else:field(s,src,[first,second])
def dump(name,x):
    # Compact bulk fixtures reduce duplicated snapshot storage; sample remains pretty.
    raw=(json.dumps(x,ensure_ascii=False,indent=2 if name=='SAMPLE.json' else None,separators=None if name=='SAMPLE.json' else (',',':'))+'\n').encode()
    if name=='SAMPLE.json':(ROOT/name).write_bytes(raw)
    else:(ROOT/(name+'.gz')).write_bytes(gzip.compress(raw,mtime=0))
def main():
    cases=[]
    def add(id,category,s,scope='source_normal_domain'):
        cases.append(dict(id=id,category=category,source_equivalence_scope=scope,input=s))
    for n in range(6):
        add(f'all_equal_count{n}','all_equal',base(n))
        for stage in range(1,10):
            s=base(n);set_stage(s,stage,60 if stage==7 else 3,120 if stage==7 else 4)
            add(f'stage{stage}_dirty_count{n}','capacity_matrix',s)
        s=base(n)
        for off in [0x6820,0x8718c]:field(s,off,[1,1])
        for off in [0x6828,0x682c]:field(s,off,[0x10001]*4)
        field(s,0x87198,[60]);field(s,0x3a8,[3,3]);s['streams']['attrs'][str(0x18a)]=[r32(0x12340001)]
        add(f'all_dirty_count{n}','prefix_capacity',s)
    for stage in range(1,10):
        old=2 if stage==8 else 0
        s=base();set_stage(s,stage,old,0x1234);add(f'stage{stage}_equal_no_second','read_count',s)
        if stage not in (7,9):
            for count in (0,5):
                s=base(count);set_stage(s,stage,old+1,old);add(f'stage{stage}_second_returns_old_count{count}','second_no_recompare',s)
        for value in [0,1,0x7fff,0x8000,0xffff,0x10000,0xffff8000,0xffffffff,0x80000000,0x12345678]:
            s=base();set_stage(s,stage,value);set_cache(s,stage,0x5a5a5a5a);add(f'stage{stage}_raw_{value:08x}','bit_patterns',s)
        for first in [0,1]:
            s=base();set_cache(s,stage,0);set_stage(s,stage,(60*first if stage==7 else first),2)
            _,off,width,src=STAGES[stage-1]
            queue=s['streams']['attrs'][str(0x18a)] if stage==9 else s['streams']['owner_fields'][str(src)]
            index=1 if stage in (4,6) else 0
            queue[index]['mutations']=[dict(checker_offset_hex=hex(off),bytes_hex=(1).to_bytes(width,'little').hex())]
            add(f'stage{stage}_mutation_first{first}','cache_source_order',s,'synthetic_order_probe_outside_normal_alias_domain')
    for name,flags in [('outer_clear',[0]),('outer_other_bits',[0xfffffdff]),('inner_clear',[0x200,0]),('inner_other_bits',[0x200,0xfffffdff])]:
        s=base();s['streams']['flags']=[r32(x) for x in flags];set_stage(s,9,999);add(name,'owner_gate',s)
    for name,index,count,entry in [('index_negative',-1,1,1),('index_min',-0x80000000,1,1),('zero_valid',0,1,0x45670000),('entry_null',0,1,0),('last_valid',3,4,0xabcde000),('index_eq_count',4,4,1),('index_gt_count',5,4,1),('pool_empty',0,0,1),('pool_negative',0,-1,1),('pool_min',0,-0x80000000,1),('max_count_valid',0x7ffffffe,0x7fffffff,0xabcde000)]:
        s=base();s['streams']['owner_index']=[r32(index)];s['streams']['pool_count']=[r32(count)];s['streams']['pool_entry']=[r64(entry)];set_stage(s,9,999);add(name,'owner_gate',s)
    for off in [0x6828,0x682c]:
        for n in [0,5]:
            s=base(n);field(s,off,[0x11112222,0x33334444,0x55556666,0x77778888]);add(f'packed_{off:x}_moving_count{n}','independent_halves',s)
        s=base();field(s,off,[0x11110000,0x22220000,0x33330000]);add(f'packed_{off:x}_low_equal_high_changes','independent_halves',s)
    gold=json.loads((ROOT.parent/'ARITHMETIC_GOLDENS.json').read_text())['goldens']
    for g in gold:
        s=base();set_stage(s,7,g['input_i32']);set_cache(s,7,0x5a5a);add(f'div60_{g["input_raw32"]}','arithmetic_goldens',s)
    s=base();set_cache(s,9,0x10001);set_stage(s,9,0x20001);add('stage9_same_wire_different_high','full_cache_single_pair',s)
    assert len(cases)==len({x['id'] for x in cases})
    envelope=dict(schema_version=1,source_elf_sha256=SOURCE_SHA,storage_template_hex=TEMPLATE.hex(),provenance='Frozen source-only slot6 fixtures before reading candidate production; no original ELF execution/emulation',scenarios=cases)
    dump('source_inputs.json',envelope);full=copy.deepcopy(envelope)
    for c in full['scenarios']:c['expected']=derive(c['input'])
    dump('source_scenarios.json',full)
    sample=copy.deepcopy(full);sample['scenarios']=[c for c in full['scenarios'] if c['id'] in ('entry_null','all_dirty_count0','stage9_same_wire_different_high')];dump('SAMPLE.json',sample)
    linked=[]
    def link(id,first,second):
        a=dict(id=id+'_first',input=copy.deepcopy(first),expected=derive(first));m=bytearray.fromhex(a['expected']['final_state']['checker_hex']);m[0x1bc]=0
        b=copy.deepcopy(second);b['initial_checker_hex']=m.hex()
        linked.append(dict(id=id,first=a,between_calls=dict(operation='external_count_only_drain',preserve_all_other_bytes=True),second=dict(id=id+'_second',input=b,expected=derive(b))))
    for stage in range(1,10):
        for value in [0x8000,0xffff,0xffff8000,0xffffffff,0x10000,0x80000000]:
            s=base();set_stage(s,stage,value);link(f'stage{stage}_stable_{value:08x}',s,s)
        s=base(5);set_stage(s,stage,60 if stage==7 else 3);link(f'stage{stage}_reject_drain_retry',s,s)
    for n in [-1966139,-1966140,-2147483648,1920060]:
        s=base();set_stage(s,7,n);link(f'div60_stable_{n}',s,s)
    dump('linked_scenarios.json',dict(schema_version=1,source_elf_sha256=SOURCE_SHA,scenarios=linked))
    template=next(c['input'] for c in cases if c['id']=='all_dirty_count0');chains=[]
    current=copy.deepcopy(template);calls=[]
    for n in range(4):
        expected=derive(current);calls.append(dict(id=f'call{n+1}',input=copy.deepcopy(current),expected=expected));m=bytearray.fromhex(expected['final_state']['checker_hex']);m[0x1bc]=0;current['initial_checker_hex']=m.hex()
    chains.append(dict(id='canonical_four_visit_progression',between_calls=dict(operation='external_count_only_drain',preserve_all_other_bytes=True),calls=calls))
    assert [c['expected']['final_state']['count'] for c in calls]==[5,5,1,0]
    dump('chained_scenarios.json',dict(schema_version=1,source_elf_sha256=SOURCE_SHA,scenarios=chains))
    print(json.dumps(dict(standalone=len(cases),linked=len(linked),four_call_chains=1,caller_invocations=len(cases)+2*len(linked)+4)))
if __name__=='__main__':main()
