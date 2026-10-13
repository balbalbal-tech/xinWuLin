#!/usr/bin/env python3
"""Verify reviewed slot5 static evidence only. Never execute or emulate GS."""
import argparse, hashlib, json, re, struct, subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parent
SHA='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
RANGES=[('slot5',0x530a04,0x530fb6),('helper532b2e',0x532b2e,0x532e00),
('constructor',0x52f1e4,0x52f381),('full_reset',0x52f3a2,0x52f74e),
('partial_reset',0x52fab2,0x52fc68),('attribute_getter',0x4d483a,0x4d4854),
('npc_player_flag',0x4b9eee,0x4b9f07),('npc_owner_resolver',0x5ffb94,0x5ffbe0),
('player_pool_resolver',0x4d4f3c,0x4d4f79)]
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


def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf',required=True,type=Path)
    p.add_argument('--capture',action='store_true')
    p.add_argument('--verify-upstream',action='store_true')
    a=p.parse_args(); elf=Elf(a.elf); rows={}; ranges=[]
    frames=subprocess.check_output(['readelf','--debug-dump=frames',str(a.elf)],text=True)
    for name,lo,hi in RANGES:
        fde=next((l.strip() for l in frames.splitlines() if f'pc={lo:016x}..{hi:016x}' in l),None)
        assert fde,('FDE',name)
        path=ROOT/'asm'/(name+'.asm')
        if a.capture:
            path.write_text(subprocess.check_output(['objdump','-d','-M','intel','--insn-width=16',f'--start-address={lo}',f'--stop-address={hi}',str(a.elf)],text=True))
        asm=path.read_bytes(); cursor=lo
        for r in instructions(asm.decode()):
            va=int(r['va'],16); raw=bytes.fromhex(r['source_hex'])
            assert va==cursor and elf.read(va,len(raw))==raw,(name,hex(va))
            cursor+=len(raw);rows[va]=r
        assert cursor==hi
        raw=elf.read(lo,hi-lo)
        ranges.append(dict(name=name,path=path.relative_to(ROOT).as_posix(),start=hex(lo),end_exclusive=hex(hi),complete_function=True,fde=fde,bytes=hi-lo,file_offset=elf.file_offset(lo,hi-lo),source_hex=raw.hex(),source_sha256=digest(raw),asm_sha256=digest(asm)))
    def ins(va):return rows[int(va,16) if isinstance(va,str) else va]['instruction']
    calls=[]
    for va,r in sorted(rows.items()):
        if 0x530a04<=va<0x530fb6 and r['instruction'].startswith('call '):
            raw=bytes.fromhex(r['source_hex']);assert raw[0]==0xe8 and len(raw)==5
            calls.append(dict(**r,target=hex(va+5+struct.unpack('<i',raw[1:])[0])))
    assert len(calls)==37
    expected_calls=['0x4b9eee','0x5ffb94']+['0x4d483a','0x532b2e']*3+['0x532b2e']+['0x4d483a','0x532b2e']*14
    assert [x['target'] for x in calls]==expected_calls
    c=json.loads((ROOT/'CONTRACT.json').read_text());stages=c['stages']
    assert (c['entry'],c['function_end_exclusive'],c['npc_null_guard'],c['owner_null_guard'],c['checker_owner_read'])==('0x530a04','0x530fb6',False,False,False)
    expected=[(0x92,0x106,0x42,16),(0xa2,0x108,0x43,16),(0x3c,0x10c,0x44,32),(None,0x114,0x47,32),(0x33,0x110,0x48,16),(0x35,0x118,0x4a,16),(0x34,0x11a,0x4b,16),(0xb4,0x11c,0x4d,16),(0xb3,0x11e,0x4e,16),(0x1ca,0x120,0x82,16),(0x1cd,0x122,0x83,16),(0x1cb,0x124,0x84,16),(0x1ce,0x126,0x85,16),(0x1d0,0x12c,0x86,16),(0x1d2,0x12e,0x87,16),(0x10e,0x130,0x88,16),(0x1db,0x128,0x89,16),(0x1dc,0x12a,0x8a,16)]
    assert len(stages)==len(expected)==18
    case_targets={0x42:0x532b88,0x43:0x532b9d,0x44:0x532bb2,0x47:0x532bc4,0x48:0x532c75,0x4a:0x532c8a,0x4b:0x532c9f,0x4d:0x532cb4,0x4e:0x532cc9,0x82:0x532cde,0x83:0x532cf3,0x84:0x532d08,0x85:0x532d1a,0x86:0x532d2c,0x87:0x532d3e,0x88:0x532d50,0x89:0x532d62,0x8a:0x532d74}
    for i,(s,(idx,off,sel,bits)) in enumerate(zip(stages,expected)):
        assert (s['order'],s['attribute_index'],s['source_bits'],s['cache_offset'],s['selector'],s['cache_bits'])==(i+1,hex(idx) if idx is not None else None,32,hex(off),hex(sel),bits)
        assert s['source_read_target']==('0x4d483a' if idx is not None else None)
        assert s['source_offset']==(hex(0x1c0+4*idx) if idx is not None else '0x92a90')
        assert s['source_reads_when_equal']==1 and s['source_reads_when_different']==(1 if idx is not None else 2)
        assert s['source_reread_on_mismatch']==(idx is None)
        cr=int(s['cache_read_va'],16); sr=int(s['source_read_vas'][0],16); h=int(s['helper_call_va'],16)
        reg='edx' if idx is None else 'eax'
        assert ins(cr)==(f'movzx  eax,WORD PTR [rax+{hex(off)}]' if bits==16 else f'mov    {reg},DWORD PTR [rax+{hex(off)}]')
        assert s['cache_extension']==('sign_extend_i16_to_raw32' if bits==16 else 'raw32')
        if bits==16:assert ins(s['cache_sign_extend_va'])=='cwde'
        if idx is not None:
            assert s['source_kind']=='attribute_array_dword' and s['read_order']=='source32, cache, compare, reuse saved source32'
            assert ins(sr)=='call   4d483a' and ins(sr-8)==f'mov    esi,{hex(idx)}' and ins(sr-14)=='add    rax,0x1c0'
            assert len(s['source_read_vas'])==1 and sr<cr
            local=s['source_local'];assert ins(sr+5)==f'mov    DWORD PTR [{local}],eax'
            assert ins(s['comparison_va'])==f'cmp    eax,DWORD PTR [{local}]'
            assert ins(h-15)==f'mov    edx,DWORD PTR [{local}]'
        else:
            assert s['source_kind']=='owner_memory_dword' and s['read_order']=='cache32, owner32, compare, owner32 on mismatch'
            assert s['source_read_vas']==['0x530b31','0x530b3f'] and cr<sr
            assert ins(sr)=='mov    eax,DWORD PTR [rax+0x92a90]' and ins('0x530b3f')=='mov    edx,DWORD PTR [rax+0x92a90]'
            assert ins(s['comparison_va'])=='cmp    edx,eax'
        assert ins(s['equal_branch_va'])==f"je     {int(s['equal_target_va'],16):x}"
        assert ins(h)=='call   532b2e' and ins(h-8)==f'mov    esi,{hex(sel)}'
        assert ins(h+5)=='test   eax,eax' and ins(h+7)=='sete   al' and ins(h+10)=='test   al,al'
        if i<17:
            assert s['helper_failure_exit_va']==hex(0x530f83+3*i)
            assert ins(h+12)==f'jne    {0x530f83+3*i:x}'
        else:assert s['helper_failure_exit_va'] is None and ins(h+12)=='jmp    530fb4'
        assert s['helper_case_target']==hex(case_targets[sel])
        assert ins(s['helper_cache_store_va'])==f"mov    {'WORD' if bits==16 else 'DWORD'} PTR [rax+{hex(off)}],{'dx' if bits==16 else 'edx'}"
        assert s['accepted_normal_counts']==list(range(3 if idx is None else 5))
        assert s['wire_pairs']==([{'type':'0x46','value':'(v >> 16) & 0xffff'},{'type':'0x47','value':'v & 0xffff'}] if idx is None else [{'type':hex(sel),'value':'v & 0xffff'}])
    anchors={
    0x530a14:'mov    QWORD PTR [rbp-0x48],0x0',0x530a23:'call   4b9eee',0x530a2f:'je     530a41',0x530a38:'call   5ffb94',0x530a3d:'mov    QWORD PTR [rbp-0x48],rax',0x530b2d:'mov    rax,QWORD PTR [rbp-0x48]',0x530b3b:'mov    rax,QWORD PTR [rbp-0x48]',0x530fb4:'leave',0x530fb5:'ret',
    0x4b9efa:'mov    eax,DWORD PTR [rax+0x138]',0x4b9f00:'and    eax,0x200',0x5ffba7:'call   4b9eee',0x5ffbb3:'je     5ffbd9',0x5ffbb9:'mov    edx,DWORD PTR [rax+0x13c]',0x5ffbc6:'mov    rax,QWORD PTR [rax+0x12a9e0]',0x5ffbd2:'call   4d4f3c',0x4d4f4b:'js     4d4f72',0x4d4f51:'mov    eax,DWORD PTR [rax+0x8]',0x4d4f54:'cmp    eax,DWORD PTR [rbp-0xc]',0x4d4f57:'jle    4d4f72',0x4d4f5d:'mov    rax,QWORD PTR [rax]',0x4d4f63:'movsxd rdx,edx',0x4d4f6d:'mov    rax,QWORD PTR [rax]',0x4d484c:'movsxd rdx,edx',0x4d484f:'mov    eax,DWORD PTR [rax+rdx*4]',
    0x532b40:'movzx  eax,BYTE PTR [rax+0x1bc]',0x532b47:'cmp    al,0x4',0x532b49:'jle    532b55',0x532b4b:'mov    eax,0x0',0x532b58:'sub    eax,0x42',0x532b5b:'cmp    eax,0x48',0x532b5e:'ja     532d86',0x532b86:'jmp    rax',0x532bc8:'movzx  eax,BYTE PTR [rax+0x1bc]',0x532bcf:'movsx  eax,al',0x532bd2:'mov    edx,0x5',0x532bd9:'sub    ecx,eax',0x532bdd:'cmp    eax,0x2',0x532be0:'jle    532c6b',0x532c05:'mov    WORD PTR [rax+rdx*2+0x8],0x46',0x532c22:'shr    eax,0x10',0x532c35:'mov    WORD PTR [rax+rcx*2+0x8],dx',0x532c4c:'mov    BYTE PTR [rax+0x1bc],dl',0x532c59:'mov    DWORD PTR [rax+0x114],edx',0x532c5f:'and    DWORD PTR [rbp-0x10],0xffff',0x532c6b:'mov    eax,0x0',0x532d86:'mov    eax,0x0',0x532d98:'movsx  eax,al',0x532db1:'mov    WORD PTR [rax+rcx*2+0x8],dx',0x532dc1:'movsx  eax,al',0x532ddc:'mov    WORD PTR [rax+rcx*2+0x8],dx',0x532df3:'mov    BYTE PTR [rax+0x1bc],dl',0x532df9:'mov    eax,0x1',0x52f2bd:'mov    QWORD PTR [rax+0x50],rdx',0x52f2c5:'mov    QWORD PTR [rax+0x58],0x0'}
    for va,want in anchors.items():assert ins(va)==want,(hex(va),ins(va),want)
    caller=[r for va,r in sorted(rows.items()) if 0x530a04<=va<0x530fb6]
    assert [r['va'] for r in caller if '[rbp-0x48]' in r['instruction']]==['0x530a14','0x530a3d','0x530b2d','0x530b3b']
    assert not any(r['instruction'].startswith(('cmp ','test ','j')) for r in caller if int(r['va'],16)<0x530a23)
    assert not any('[rax+0x1a0]' in r['instruction'] for r in caller)
    assert c['getters']['complex_getter_gaps']==[] and c['getters']['owner_source_is_direct_load'] is True
    assert c['caller_arithmetic']['arithmetic'] is False and c['caller_arithmetic']['packed_source_extracts'] is False
    assert c['reset']['full_clears_all_18_caches'] is True and c['reset']['partial_clears_no_slot5_caches'] is True
    assert c['readiness']['source_contract_closed'] and c['readiness']['complete_isolated_caller']
    assert not c['readiness']['production_ready'] and not c['readiness']['host_identity_proven'] and not c['readiness']['gs_unity_translation_proven']
    table=elf.data_range(0x136da94,73*4,'helper532b2e_relative_switch_table')
    table['selector_base']='0x42';table['targets']=[hex(0x136da94+d) for d in struct.unpack('<73i',bytes.fromhex(table['source_hex']))]
    assert table['targets']==[hex(case_targets.get(x,0x532d86)) for x in range(0x42,0x8b)]
    relocs=[elf.relocation(0x1e8c458),elf.relocation(0x1e8e4c8)]
    assert [(r['type'],r['symbol_value'],r['addend']) for r in relocs]==[(6,'0x530a04',0),(6,'0x1f67ea0',0)]
    assert relocs[0]['symbol_size']==1458 and relocs[0]['symbol_name']==c['symbol']
    assert '# 1e8c458' in ins(0x52f2b6) and '# 1e8e4c8' in ins(0x5ffbbf)
    slots={off:bits for _,off,_,bits in expected};resets={}
    for name,lo,hi in [('full',0x52f3a2,0x52f74e),('partial',0x52fab2,0x52fc68)]:
        stores=[]
        for va,r in sorted(rows.items()):
            if not lo<=va<hi:continue
            m=re.fullmatch(r'mov    (BYTE|WORD|DWORD|QWORD) PTR \[rax\+(0x[0-9a-f]+)\],0x0',r['instruction'])
            if not m:continue
            bits={'BYTE':8,'WORD':16,'DWORD':32,'QWORD':64}[m[1]];off=int(m[2],16)
            if any(off<s+b//8 and s<off+bits//8 for s,b in slots.items()):
                assert off in slots and slots[off]==bits
                stores.append(dict(va=hex(va),offset=hex(off),bits=bits,value=0,source_hex=r['source_hex']))
        resets[name]=stores
    assert {int(x['offset'],16):x['bits'] for x in resets['full']}==slots
    assert resets['partial']==[]
    assert not any(r['instruction'].startswith('call ') for va,r in rows.items() if 0x52fab2<=va<0x52fc68)
    evidence=dict(elf_sha256=SHA,scope='Frozen static source bytes and FDE ranges; no original binary execution/emulation.',ranges=ranges,data_ranges=[table],relocations=relocs)
    reset_evidence=dict(stores=resets,constructor_got_load=rows[0x52f2b6],constructor_slot5_store=rows[0x52f2bd],constructor_adjustment_store=rows[0x52f2c5],partial_has_no_calls=True)
    for name,value in [('EVIDENCE.json',evidence),('DIRECT_CALLS.json',calls),('RESET_EVIDENCE.json',reset_evidence)]:
        if a.capture:dump(name,value)
        else:assert value==json.loads((ROOT/name).read_text()),name
    if a.verify_upstream:
        for x in json.loads((ROOT/'INPUTS.json').read_text()):
            raw=(ROOT.parent/x['path']).read_bytes();assert len(raw)==x['bytes'] and digest(raw)==x['sha256']
    print(json.dumps(dict(result='PASS',scope='Static byte/FDE/call/switch/relocation verification plus reviewed semantic anchors, not full automatic semantics proof or runtime test.',elf_sha256=SHA,complete_function_ranges=len(ranges),source_bytes=sum(r['bytes'] for r in ranges),caller_direct_calls=len(calls),attribute_calls=17,helper_calls=18,source_stages=18,switch_table_entries=73,verified_relocations=2,full_reset_stores=len(resets['full']),partial_reset_stores=len(resets['partial']),verified_upstream_inputs=a.verify_upstream),indent=2))
if __name__=='__main__':main()
