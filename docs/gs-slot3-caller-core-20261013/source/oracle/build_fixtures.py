#!/usr/bin/env python3
"""Generate frozen synthetic inputs and source-specification expectations. No production imports."""
import copy
import argparse
import gzip
import hashlib
import json
from pathlib import Path
import struct
from oracle_model import STAGES,SOURCE_SHA,derive
ROOT=Path(__file__).resolve().parent
TEMPLATE=bytes((i*37+11)%256 for i in range(448))

def r32(n,**kw): return {'raw32_hex':f'{n&0xffffffff:08x}',**kw}
def r16(n,**kw): return {'raw16_hex':f'{n&0xffff:04x}',**kw}
def r64(n): return {'raw64_hex':f'{n:016x}'}
def response(port,n,**kw):return (r16 if port=='direct16' else r32)(n,**kw)

def base(count=0):
    m=bytearray(TEMPLATE); struct.pack_into('<I',m,0xa0,3); m[0x1bc]=count
    for port,key,offset,selector in STAGES:struct.pack_into('<H',m,offset,0)
    streams={'flags':[r32(0)],'owner_index':[r32(0)],'global':[r64(0x12340000)],
             'pool_pointer':[r64(0x23450000)],'pool_count':[r32(1)],
             'pool_array':[r64(0x34560000)],'pool_entry':[r64(0x45670000)],
             'direct16':{},'direct32':{},'attrs':{}}
    for port,key,offset,selector in STAGES:streams['attrs' if port=='attr' else port][str(key)]=[response(port,0),response(port,0)]
    return {'initial_checker_hex':m.hex(),'npc_present':True,'streams':streams}

def putcache(inp,stage,value):
    m=bytearray.fromhex(inp['initial_checker_hex']);struct.pack_into('<H',m,STAGES[stage-1][2],value&0xffff);inp['initial_checker_hex']=m.hex()

def values(inp,stage,first,second=None,mutation=None):
    port,key,offset,selector=STAGES[stage-1]
    kw={'mutations':[{'checker_offset_hex':hex(offset),'bytes_hex':struct.pack('<H',mutation).hex()}]} if mutation is not None else {}
    inp['streams']['attrs' if port=='attr' else port][str(key)]=[response(port,first,**kw),response(port,first if second is None else second)]

def case(name,cat,inp,scope='source_normal_domain'):
    return {'id':name,'category':cat,'source_equivalence_scope':scope,'input':inp}

OUTPUT=ROOT

def save(name,data):
    if name != 'source_scenarios.json':
        (OUTPUT/name).write_text(json.dumps(data,ensure_ascii=False,separators=(',',':'))+'\n')
        return
    destination=OUTPUT/(name+'.gz');decoded_hash=hashlib.sha256();decoded_bytes=0
    with destination.open('wb') as out:
        with gzip.GzipFile(filename='',mode='wb',fileobj=out,mtime=0,compresslevel=9) as z:
            for text in json.JSONEncoder(ensure_ascii=False,separators=(',',':')).iterencode(data):
                raw=text.encode('utf-8');z.write(raw);decoded_hash.update(raw);decoded_bytes+=len(raw)
            z.write(b'\n');decoded_hash.update(b'\n');decoded_bytes+=1
    assert decoded_bytes==30616497 and decoded_hash.hexdigest()=='ef746833c1ba5c4bc948b625a85e969fc90352ea826dafb2f86da2bf71a5fa0e','canonical decoded fixture changed'
    (OUTPUT/'GENERATED_STORAGE_IDENTITY.json').write_text(json.dumps({'logical_path':name,'stored_path':name+'.gz','encoding':'gzip','gzip_mtime':0,'gzip_filename':'','compressed_bytes':destination.stat().st_size,'compressed_sha256':hashlib.sha256(destination.read_bytes()).hexdigest(),'decoded_bytes':decoded_bytes,'decoded_sha256':decoded_hash.hexdigest()},indent=2)+'\n')

def main():
    cases=[]; linked=[]
    def add(n,c,i,scope='source_normal_domain'):cases.append(case(n,c,i,scope))
    for count in range(6):
        i=base(count);i['npc_present']=False;add(f'null_npc_count{count}','null',i)
        add(f'all_equal_count{count}','equal',base(count))
        for stage in range(1,9):
            i=base(count);values(i,stage,stage,stage+100)
            add(f'only_stage{stage}_dirty_count{count}','single_dirty',i)
        for mask in range(256):
            i=base(count)
            for stage in range(1,9):
                if mask & (1<<(stage-1)):values(i,stage,stage)
            add(f'mask{mask:02x}_count{count}','dirty_subsets',i)
    owners=[('outer_clear',0,None,0,1,0x45670000),('outer_other_bits',0x800001ff,None,0,1,0x45670000),
            ('inner_clear',0x200,0,0,1,0x45670000),('negative_index',0x200,0x200,-1,1,0x45670000),
            ('negative_index_intmin',0x200,0x200,-0x80000000,1,0x45670000),
            ('zero_valid',0x200,0x80000201,0,1,0x45670000),('zero_null_entry',0x200,0x200,0,1,0),
            ('index_eq_count',0x200,0x200,2,2,0x45670000),('index_gt_count',0x200,0x200,3,2,0x45670000),
            ('pool_count_zero',0x200,0x200,0,0,0x45670000),('pool_count_negative',0x200,0x200,0,-1,0x45670000),
            ('positive_valid',0x200,0x200,2,3,0x45670000)]
    for name,f0,f1,index,count,entry in owners:
        i=base();i['streams']['flags']=[r32(f0)]+([r32(f1)] if f1 is not None else [])
        i['streams']['owner_index']=[r32(index)];i['streams']['pool_count']=[r32(count)];i['streams']['pool_entry']=[r64(entry)]
        values(i,8,0x1234);add(name,'owner_prelude',i)
    for stage in range(1,9):
        i=base();putcache(i,stage,10);values(i,stage,11,10);add(f'stage{stage}_second_returns_old','reread',i)
        i=base();putcache(i,stage,10);values(i,stage,10,11);add(f'stage{stage}_first_equal_unread_next','no_reread',i)
        i=base();values(i,stage,1,0x8000 if STAGES[stage-1][0]=='direct16' else 0xffff8000);add(f'stage{stage}_second_highbit','different_second',i)
        for eq in (False,True):
            i=base();putcache(i,stage,1);values(i,stage,1 if eq else 2,3,mutation=2)
            add(f'stage{stage}_cache_before_source_{"equal" if eq else "different"}','ordering_injection',i,'synthetic_checker_alias_injection_outside_normal_no_alias_domain')
    width=json.loads((ROOT.parent/'WIDTH_GOLDENS.json').read_text())
    for vector in width:
        stage=vector['stage'];raw=int(vector['stable_source'],16);i=base();putcache(i,stage,(raw&0xffff)^1);values(i,stage,raw)
        name=f'stage{stage}_stable_{raw:08x}';first=case(name+'_first','width_persistence',i)
        first['expected']=derive(i)
        secondinput=copy.deepcopy(i);m=bytearray.fromhex(first['expected']['final_state']['checker_hex']);m[0x1bc]=0
        secondinput['initial_checker_hex']=m.hex()
        second=case(name+'_second','width_persistence',secondinput);second['expected']=derive(secondinput)
        linked.append({'id':name,'first':first,'between_calls':{'action':'external_count_only_drain','offset_hex':'0x1bc','value':0},'second':second,'width_golden':vector})
        add(name,'width',copy.deepcopy(i))
    for stage in range(1,9):
        i=base(5);values(i,stage,0x1234);first=case(f'retry_stage{stage}_first','failure_retry',i);first['expected']=derive(i)
        secondinput=copy.deepcopy(i);m=bytearray.fromhex(first['expected']['final_state']['checker_hex']);m[0x1bc]=0;secondinput['initial_checker_hex']=m.hex()
        second=case(f'retry_stage{stage}_second','failure_retry',secondinput);second['expected']=derive(secondinput)
        linked.append({'id':f'failure_retry_stage{stage}','first':first,'between_calls':{'action':'external_count_only_drain','offset_hex':'0x1bc','value':0},'second':second})
    i=base()
    for stage in range(1,9):values(i,stage,stage)
    first=case('all_dirty_first','two_visit_drain',i);first['expected']=derive(i)
    secondinput=copy.deepcopy(i);m=bytearray.fromhex(first['expected']['final_state']['checker_hex']);m[0x1bc]=0;secondinput['initial_checker_hex']=m.hex()
    second=case('all_dirty_second','two_visit_drain',secondinput);second['expected']=derive(secondinput)
    linked.append({'id':'all_dirty_two_visits','first':first,'between_calls':{'action':'external_count_only_drain','offset_hex':'0x1bc','value':0},'second':second})
    header={'schema_version':1,'source_elf_sha256':SOURCE_SHA,'storage_template_hex':TEMPLATE.hex(),
            'provenance':'Source-only slot3 specification and synthetic inputs frozen before reading production. Original GS not run/emulated; named callbacks are NEW test abstractions. No production imports.'}
    save('source_inputs.json',{**header,'scenarios':cases})
    expected=[{**copy.deepcopy(s),'expected':derive(s['input'])} for s in cases]
    save('source_scenarios.json',{**header,'scenarios':expected})
    save('linked_scenarios.json',{**header,'scenarios':linked})
    sample={'schema_version':1,'source_elf_sha256':SOURCE_SHA,'scenarios':[s for s in expected if s['id'] in ('zero_valid','stage2_second_highbit','stage6_cache_before_source_different')]}
    (OUTPUT/'SAMPLE.json').write_text(json.dumps(sample,indent=2)+'\n')
    print(json.dumps({'single_scenarios':len(cases),'linked_scenarios':len(linked),'original_elf_executed':False,'production_imported':False}))

if __name__=='__main__':
    parser=argparse.ArgumentParser();parser.add_argument('--output',type=Path,default=ROOT);args=parser.parse_args();OUTPUT=args.output.resolve();OUTPUT.mkdir(parents=True,exist_ok=True);main()
