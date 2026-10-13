#!/usr/bin/env python3
"""Generate continuous caller→real reset boundary→caller fixture expectations."""
import copy,struct
from build_fixtures import ROOT,base,attr,cache,composite,dump
from oracle_model import SOURCE_SHA,derive,snapshot
from reset_model import reset

def seed(count):
    s=base(count)
    m=bytearray.fromhex(s['initial_checker_hex'])
    # Distinct valid opaque values make the source relation finish=begin write
    # observable without dereferencing addresses in this raw-memory model.
    struct.pack_into('<QQQ',m,0x150,0x1111222233334444,0x5555666677778888,0x9999aaaabbbbcccc)
    s['initial_checker_hex']=m.hex()
    for stage in range(1,10):cache(s,stage,stage);attr(s,stage,stage)
    return s

def main():
    cases=[]
    def add(name,first,second,operation,owner=0):
        first_case=dict(id=name+'_first',input=first,expected=derive(first))
        after=reset(first_case['expected']['final_state']['checker_hex'],operation,owner)
        second=copy.deepcopy(second);second['initial_checker_hex']=after
        between=dict(operation=operation,expected_state=snapshot(bytes.fromhex(after)),scope='Original reset raw-memory boundary only; call actual NEW reset method on actual first output. Not Host runtime wiring.')
        if operation=='original_full_reset_boundary':between['opaque_owner_raw64_hex']=f'{owner:016x}'
        cases.append(dict(id=name,first=first_case,between_calls=between,second=dict(id=name+'_second',input=second,expected=derive(second))))
    partial='original_partial_reset_boundary';full='original_full_reset_boundary'
    a=seed(2);b=base();attr(b,1,5);attr(b,9,9)
    add('partial_preserves_last_equal',a,b,partial)
    a=seed(2);b=base();attr(b,1,5);attr(b,9,0)
    add('partial_preserved_last_now_zero_is_dirty',a,b,partial)
    a=seed(3);b=base();attr(b,9,9)
    add('partial_clears_exact_eight',a,b,partial)
    a=seed(5);b=base();composite(b,(1,2),(2,3));attr(b,9,9)
    add('partial_preserves_full_count_composite_rejects',a,b,partial)
    a=seed(5);b=base();attr(b,9,9)
    add('full_clears_last_rebase_owner',a,b,full,0x0123456789abcdef)
    add('full_zero_source_no_delta',seed(4),base(),full,0)
    a=seed(3);b=base();attr(b,1,7);composite(b,(1,2),(2,3))
    add('full_then_first_and_composite',a,b,full,0xfedcba9876543210)
    a=seed(1);b=base();attr(b,9,0x8000)
    add('full_then_noncanonical_last',a,b,full,0)
    dump('reset_scenarios.json',dict(schema_version=1,source_elf_sha256=SOURCE_SHA,provenance='Source-only full/partial reset write sets from pinned init closure; no production code read, original GS execution or emulation.',scenarios=cases))
    print('reset linked scenarios',len(cases))
if __name__=='__main__':main()
