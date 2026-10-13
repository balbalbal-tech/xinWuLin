#!/usr/bin/env python3
"""Verify frozen slot4 evidence against source bytes; never execute/emulate GS."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess

ROOT = Path(__file__).resolve().parent
SHA = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
RANGES = [
    ('slot4', 0x5305e0, 0x530a04, 1),
    ('helper5329b2', 0x5329b2, 0x532b2e, 0),
    ('constructor', 0x52f1e4, 0x52f381, 0),
    ('full_reset', 0x52f3a2, 0x52f74e, 0),
    ('partial_reset', 0x52fab2, 0x52fc68, 0),
    ('attribute_getter', 0x4d483a, 0x4d4854, 0),
    ('npc_player_flag', 0x4b9eee, 0x4b9f07, 0),
    ('npc_owner_resolver', 0x5ffb94, 0x5ffbe0, 0),
    ('player_pool_resolver', 0x4d4f3c, 0x4d4f79, 0),
]

def digest(data):
    return hashlib.sha256(data).hexdigest()

def dump(name, value):
    (ROOT / name).write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n')

class Elf:
    def __init__(self, path):
        self.raw = path.read_bytes()
        assert digest(self.raw) == SHA, 'Wrong input ELF'
        assert self.raw[:6] == b'\x7fELF\x02\x01'
        ph = struct.unpack_from('<Q', self.raw, 32)[0]
        size, count = struct.unpack_from('<HH', self.raw, 54)
        self.segments = [struct.unpack_from('<IIQQQQQQ', self.raw, ph + i*size) for i in range(count)]
        sh = struct.unpack_from('<Q', self.raw, 40)[0]
        size, count = struct.unpack_from('<HH', self.raw, 58)
        self.sections = [struct.unpack_from('<IIQQQQIIQQ', self.raw, sh + i*size) for i in range(count)]

    def file_offset(self, va, length):
        for kind, _, offset, base, _, size, _, _ in self.segments:
            if kind == 1 and base <= va and va+length <= base+size:
                return offset + va-base
        raise AssertionError(('Unmapped source', hex(va), length))

    def read(self, va, length):
        off = self.file_offset(va, length)
        return self.raw[off:off+length]

    def data_range(self, va, length, role):
        raw = self.read(va, length)
        return {'role': role, 'va': hex(va), 'bytes': length, 'file_offset': self.file_offset(va, length),
                'source_hex': raw.hex(), 'sha256': digest(raw)}

    def relocation(self, got_va):
        hits = []
        for sec in self.sections:
            if sec[1] != 4:
                continue
            for index in range(sec[5] // sec[9]):
                off = sec[4] + index * sec[9]
                va = sec[3] + index * sec[9]
                target, info, addend = struct.unpack_from('<QQq', self.raw, off)
                if target != got_va:
                    continue
                symidx = info >> 32
                sym = self.sections[sec[6]]
                symva = sym[3] + symidx*sym[9]
                symoff = sym[4] + symidx*sym[9]
                stname, stinfo, stother, stshndx, value, size = struct.unpack_from('<IBBHQQ', self.raw, symoff)
                names = self.sections[sym[6]]
                nameoff, nameva = names[4]+stname, names[3]+stname
                end = self.raw.index(b'\0', nameoff)
                hits.append({'got_va': hex(got_va), 'type': info & 0xffffffff,
                             'symbol_index': symidx, 'symbol_value': hex(value), 'symbol_size': size,
                             'symbol_name': self.raw[nameoff:end].decode(), 'addend': addend,
                             'data': [self.data_range(got_va, 8, 'got_raw_before_relocation'),
                                      self.data_range(va, sec[9], 'rela_entry'),
                                      self.data_range(symva, sym[9], 'dynsym_entry'),
                                      self.data_range(nameva, end-nameoff+1, 'dynsym_name')]})
        assert len(hits) == 1
        return hits[0]

def instructions(asm):
    result = []
    for line in asm.splitlines():
        m = re.match(r'^\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t(.*)', line)
        if m:
            result.append({'va': hex(int(m[1], 16)), 'source_hex': bytes.fromhex(m[2]).hex(),
                           'instruction': m[3].split(' <')[0]})
    return result

def validate_contract_metadata(c):
    # These declaration checks bind the machine-readable contract to reviewed
    # anchors below. They are not a general-purpose formal semantics proof.
    assert c['entry']=='0x5305e0' and c['function_end_exclusive']=='0x530a03' and c['capture_end_exclusive']=='0x530a04'
    assert c['npc_null_guard'] is False
    o=c['owner_prelude']
    assert o==dict(flag_call_va='0x530602',flag_target='0x4b9eee',flag_offset='0x138',flag_mask='0x200',resolver_conditional_call_va='0x530617',resolver_target='0x5ffb94',resolver_rereads_flag=True,resolver_index_offset='0x13c',global_got='0x1e8e4c8',global_pool_offset='0x12a9e0',pool_resolver='0x4d4f3c',owner_local='rbp-0x18',owner_local_writes=['0x5305f3','0x53061c'],owner_local_reads=[],affects_stages=False,checker_owner_read=False)
    assert c['composite']==dict(order=6,compare_shift_va='0x530841',compare_add_va='0x53085c',value_shift_va='0x530882',value_add_va='0x53089c',read_order=['0x9e','0x9d'],shift=8,arithmetic_bits=32,add_not_or=True,masks_before_arithmetic=False,clamp=False)
    assert c['helper']==dict(entry='0x5329b2',count_offset='0x1bc',count_bits=8,count_signed=True,normal_accepted_counts=list(range(5)),normal_reject_counts=[5],pending_offset='0x1a8',physical_pairs=5,pair_layout='little-endian type16 then value16',capacity_read_va='0x5329c4',capacity_cmp_va='0x5329cb',capacity_accept_branch_va='0x5329cd',table_va='0x136da24',selector_base='0x34',table_entries=28,default_target='0x532ab4',cache_wire_value='low16(second computed raw32)',failure_no_write=True,success_return=1,failure_return=0,negative_counts='Outside safe domain; signed comparison admits them and signed index arithmetic may write before pending.')
    assert c['getters']==dict(target='0x4d483a',base='NPC+0x1c0',operation='read DWORD[base+sign_extend_i32(index)*4] as raw32',bounds_check=False,complex_getter_gaps=[],business_names_inferred=False)
    assert c['reset']==dict(full='0x52f3a2: clears all nine WORD caches',partial='0x52fab2: clears first eight WORD caches only, preserves +0x104',partial_preserves=['0x104','0xa0','0x1bc','pending pairs'])
    assert c['readiness']['complete_isolated_caller'] is True

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', required=True, type=Path)
    parser.add_argument('--capture', action='store_true', help='Replace frozen source evidence')
    parser.add_argument('--verify-upstream', action='store_true')
    a=parser.parse_args(); elf=Elf(a.elf)
    ranges=[]; rows={}
    frames=subprocess.check_output(['readelf','--debug-dump=frames',str(a.elf)],text=True)
    for name,lo,hi,pad in RANGES:
        fde=next((l.strip() for l in frames.splitlines() if f'pc={lo:016x}..{hi-pad:016x}' in l),None)
        assert fde, ('Missing FDE',name)
        path=ROOT/'asm'/(name+'.asm')
        if a.capture:
            path.write_text(subprocess.check_output(['objdump','-d','-M','intel','--insn-width=16',f'--start-address={lo}',f'--stop-address={hi}',str(a.elf)],text=True))
        asm=path.read_bytes(); insns=instructions(asm.decode()); cursor=lo
        for insn in insns:
            va=int(insn['va'],16); raw=bytes.fromhex(insn['source_hex'])
            assert va==cursor and elf.read(va,len(raw))==raw
            cursor+=len(raw); rows[va]=insn
        assert cursor==hi,(name,hex(cursor),hex(hi))
        raw=elf.read(lo,hi-lo)
        ranges.append(dict(name=name,path=path.relative_to(ROOT).as_posix(),start=hex(lo),end_exclusive=hex(hi),function_end_exclusive=hex(hi-pad),complete_function=True,trailing_alignment_bytes=pad,fde=fde,bytes=hi-lo,file_offset=elf.file_offset(lo,hi-lo),source_hex=raw.hex(),source_sha256=digest(raw),asm_sha256=digest(asm)))
    calls=[r.copy() for va,r in sorted(rows.items()) if 0x5305e0<=va<0x530a03 and r['instruction'].startswith('call ')]
    for r in calls:
        raw=bytes.fromhex(r['source_hex']); va=int(r['va'],16)
        assert raw[0]==0xe8 and len(raw)==5
        r['target']=hex(va+5+struct.unpack('<i',raw[1:])[0])
    assert len(calls)==31
    assert [r['target'] for r in calls]==['0x4b9eee','0x5ffb94']+['0x4d483a','0x4d483a','0x5329b2']*5+['0x4d483a']*4+['0x5329b2']+['0x4d483a','0x4d483a','0x5329b2']*3
    table=elf.data_range(0x136da24,28*4,'helper5329b2_relative_switch_table');table['selector_base']='0x34'
    table['targets']=[hex(0x136da24+d) for d in struct.unpack('<28i',bytes.fromhex(table['source_hex']))]
    expected={0x34:0x532a0c,0x35:0x532a21,0x36:0x532a36,0x37:0x532a48,0x38:0x532a5a,0x3d:0x532a6c,0x3e:0x532a7e,0x3f:0x532a90,0x4f:0x532aa2}
    assert table['targets']==[hex(expected.get(x,0x532ab4)) for x in range(0x34,0x50)]
    relocs=[elf.relocation(0x1e8dc50),elf.relocation(0x1e8e4c8)]
    assert [(r['type'],r['symbol_value'],r['addend']) for r in relocs]==[(6,'0x5305e0',0),(6,'0x1f67ea0',0)]
    assert relocs[0]['symbol_size']==1059
    e=dict(elf_sha256=SHA,scope='Frozen static bytes and FDE boundaries; no GS execution/emulation, production tests or SDK.',ranges=ranges,data_ranges=[table],relocations=relocs)
    if a.capture: dump('EVIDENCE.json',e);dump('DIRECT_CALLS.json',calls)
    else:
        assert e==json.loads((ROOT/'EVIDENCE.json').read_text())
        assert calls==json.loads((ROOT/'DIRECT_CALLS.json').read_text())
    c=json.loads((ROOT/'CONTRACT.json').read_text());validate_contract_metadata(c);stages=c['stages']
    assert len(stages)==9
    assert [s['attribute_indexes'] for s in stages]==[[hex(x)] for x in [0x12,0x13,0x14,0x15,0x16]]+[['0x9e','0x9d']]+[[hex(x)] for x in [0x1b,0x1a,0xe4]]
    assert [int(s['cache_offset'],16) for s in stages]==list(range(0xf4,0x105,2))
    assert [s['selector'] for s in stages]==[hex(x) for x in [0x34,0x35,0x36,0x37,0x38,0x3d,0x3e,0x3f,0x4f]]
    def ins(va):return rows[int(va,16) if isinstance(va,str) else va]['instruction']
    for i,s in enumerate(stages):
        assert ins(s['cache_read_va'])==f"movzx  eax,WORD PTR [rax+{s['cache_offset']}]"
        assert ins(s['cache_sign_extend_va'])=='movsx  ebx,ax'
        assert s['cache_bits']==16 and s['cache_comparison']=='sign_extend_i16_to_raw32'
        for phase in ['compare','value']:
            assert len(s[phase+'_getter_call_vas'])==len(s['attribute_indexes'])
            for site,idx in zip(s[phase+'_getter_call_vas'],s['attribute_indexes']):
                v=int(site,16)
                assert ins(v)=='call   4d483a' and ins(v-8)==f'mov    esi,{idx}'
                assert ins(v-14)=='add    rax,0x1c0'
        assert s['npc_source_offsets']==[hex(0x1c0+4*int(x,16)) for x in s['attribute_indexes']]
        assert ins(s['comparison_va'])=='cmp    ebx,eax'
        assert ins(s['equal_branch_va'])==f"je     {int(s['equal_target_va'],16):x}"
        h=int(s['helper_call_va'],16)
        assert ins(h)=='call   5329b2' and ins(h-8)==f"mov    esi,{s['selector']}"
        assert ins(h+5)=='test   eax,eax' and ins(h+7)=='sete   al' and ins(h+10)=='test   al,al'
        if i<8: assert ins(h+12)==f"jne    {int(s['helper_failure_exit_va'],16):x}"
        else: assert s['helper_failure_exit_va'] is None and ins(h+12)=='jmp    5309fa'
        assert ins(s['helper_cache_store_va'])==f"mov    WORD PTR [rax+{s['cache_offset']}],dx"
        assert s['accepted_normal_counts']==list(range(5)) and s['wire_types']==[s['selector']]
        assert s['order']==i+1 and s['helper_target']=='0x5329b2' and s['source_reread_on_mismatch'] is True
        assert s['helper_write_order']=='cache16, type16, value16, count+1'
        assert s['source_expression']==('wrap32((first_read << 8) + second_read)' if i==5 else 'getter raw32')
    anchors={0x530602:'call   4b9eee',0x53060e:'je     530620',0x530617:'call   5ffb94',0x530841:'shl    r12d,0x8',0x53085c:'lea    eax,[r12+rax*1]',0x530882:'shl    ebx,0x8',0x53089c:'lea    edx,[rbx+rax*1]',0x5329cb:'cmp    al,0x4',0x5329cd:'jle    5329d9',0x5329cf:'mov    eax,0x0',0x5329dc:'sub    eax,0x34',0x5329df:'cmp    eax,0x1b',0x5329e2:'ja     532ab4',0x532ab4:'mov    eax,0x0',0x532ac6:'movsx  eax,al',0x532adf:'mov    WORD PTR [rax+rcx*2+0x8],dx',0x532aef:'movsx  eax,al',0x532b0a:'mov    WORD PTR [rax+rcx*2+0x8],dx',0x532b21:'mov    BYTE PTR [rax+0x1bc],dl',0x532b27:'mov    eax,0x1',0x4b9efa:'mov    eax,DWORD PTR [rax+0x138]',0x4b9f00:'and    eax,0x200',0x5ffba7:'call   4b9eee',0x5ffbb3:'je     5ffbd9',0x5ffbb9:'mov    edx,DWORD PTR [rax+0x13c]',0x5ffbc6:'mov    rax,QWORD PTR [rax+0x12a9e0]',0x5ffbd2:'call   4d4f3c',0x4d4f4b:'js     4d4f72',0x4d4f51:'mov    eax,DWORD PTR [rax+0x8]',0x4d4f57:'jle    4d4f72',0x4d4f5d:'mov    rax,QWORD PTR [rax]',0x4d4f6d:'mov    rax,QWORD PTR [rax]',0x4d484c:'movsxd rdx,edx',0x4d484f:'mov    eax,DWORD PTR [rax+rdx*4]'}
    for va,want in anchors.items():assert ins(va)==want,(hex(va),ins(va),want)
    uses=[r for va,r in sorted(rows.items()) if 0x5305e0<=va<0x530a03 and '[rbp-0x18]' in r['instruction']]
    assert [r['va'] for r in uses]==['0x5305f3','0x53061c']
    prelude=[r for va,r in sorted(rows.items()) if 0x5305e0<=va<=0x530602]
    assert not any(r['instruction'].startswith(('cmp ','test ','j')) for r in prelude)
    # Independently inspect all explicit reset writes to these nine fields.
    reset_stores={}
    for name,lo,hi in [('full',0x52f3a2,0x52f74e),('partial',0x52fab2,0x52fc68)]:
        out=[]
        for va,r in sorted(rows.items()):
            if not lo<=va<hi:continue
            m=re.fullmatch(r'mov    WORD PTR \[rax\+(0x[0-9a-f]+)\],0x0',r['instruction'])
            if m and int(m[1],16) in range(0xf4,0x105,2):out.append(dict(va=hex(va),offset=m[1],bits=16,value=0,source_hex=r['source_hex']))
        reset_stores[name]=out
    assert [x['offset'] for x in reset_stores['full']]==[hex(x) for x in range(0xf4,0x105,2)]
    assert [x['offset'] for x in reset_stores['partial']]==[hex(x) for x in range(0xf4,0x103,2)]
    # Constructor's +0x40 method entry and raw GOT fixup establish slot4 membership.
    ctor=[r for va,r in sorted(rows.items()) if 0x52f1e4<=va<0x52f381]
    load=next(r for r in ctor if '# 1e8dc50' in r['instruction'])
    following=ctor[ctor.index(load)+1]
    assert following['instruction']=='mov    QWORD PTR [rax+0x40],rdx'
    reset_evidence=dict(stores=reset_stores,constructor_slot4_got_load=load,constructor_slot4_store=following,partial_entire_function_no_calls=not any(r['instruction'].startswith('call ') for va,r in rows.items() if 0x52fab2<=va<0x52fc68))
    if a.capture:dump('RESET_EVIDENCE.json',reset_evidence)
    else:assert reset_evidence==json.loads((ROOT/'RESET_EVIDENCE.json').read_text())
    if a.verify_upstream:
        for x in json.loads((ROOT/'INPUTS.json').read_text()):
            raw=(ROOT.parent/x['path']).read_bytes();assert len(raw)==x['bytes'] and digest(raw)==x['sha256']
    print(json.dumps(dict(result='PASS',scope='Static bytes, FDE boundaries and selected semantic anchors. Not an automated proof of full interpretation or production runtime test.',elf_sha256=SHA,complete_function_ranges=len(ranges),source_bytes_including_alignment=sum(r['bytes'] for r in ranges),caller_direct_calls=len(calls),getter_calls_in_caller=20,helper_calls_in_caller=9,switch_table_entries=28,verified_relocations=len(relocs),full_reset_slot4_stores=len(reset_stores['full']),partial_reset_slot4_stores=len(reset_stores['partial']),verified_upstream_inputs=a.verify_upstream),indent=2))
if __name__=='__main__': main()
