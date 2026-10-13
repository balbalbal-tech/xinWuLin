"""Source-only full/partial reset boundaries composed with slot6."""
import copy,json
from build_fixtures import base,set_stage,field,dump
from oracle_model import SOURCE_SHA,derive,snapshot
from reset_model import reset

def main():
    cases=[]
    for operation in ['original_full_reset_boundary','original_partial_reset_boundary']:
        for variant in ['all_dirty','zero_sources','owner_null','slot6_sentinels']:
            first=base(0)
            if variant=='all_dirty':
                for off in [0x6820,0x8718c]:field(first,off,[1,1])
                for off in [0x6828,0x682c]:field(first,off,[0x10001]*4)
                set_stage(first,7,60);set_stage(first,8,3);set_stage(first,9,0x12340001)
            elif variant=='owner_null':first['streams']['flags']=[{'raw32_hex':'00000000'}]
            elif variant=='slot6_sentinels':
                from build_fixtures import set_cache
                for i in range(1,10):set_cache(first,i,0x12345678+i)
                first['streams']['flags']=[{'raw32_hex':'00000000'}]
            a=dict(id=variant+'_first',input=first,expected=derive(first))
            owner=0x9988776655443322
            boundary=reset(a['expected']['final_state']['checker_hex'],operation,owner)
            second=copy.deepcopy(first);second['initial_checker_hex']=boundary
            if variant=='owner_null':second['streams']['flags']=[{'raw32_hex':'00000200'},{'raw32_hex':'00000200'}]
            cases.append(dict(id=operation+'_'+variant,first=a,between_calls=dict(operation=operation,opaque_owner_raw64_hex=f'{owner:016x}',expected_state=snapshot(bytearray.fromhex(boundary))),second=dict(id=variant+'_second',input=second,expected=derive(second))))
    dump('reset_scenarios.json',dict(schema_version=1,source_elf_sha256=SOURCE_SHA,scenarios=cases))
    print(json.dumps(dict(reset_cases=len(cases),caller_invocations=2*len(cases))))
if __name__=='__main__':main()
