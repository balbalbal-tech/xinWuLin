#!/usr/bin/env python3
"""Verify frozen slot6 evidence against source bytes; never execute/emulate GS."""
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
    ('slot6', 0x530fb6, 0x5312c8, 1),
    ('helper532e00', 0x532e00, 0x5330b2, 1),
    ('owner_packed_getter', 0x4e291a, 0x4e292e, 0),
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

from contract_definition import contract

ANCHORS = {
    0x530fd5:'call   4b9eee',0x530fe1:'je     530ff3',0x530fea:'call   5ffb94',
    0x530ff3:'cmp    QWORD PTR [rbp-0x10],0x0',0x530ff8:'je     5312c5',
    0x531088:'movzx  edx,ax',0x531096:'movzx  eax,ax',0x5310a7:'movzx  edx,ax',
    0x5310d4:'shr    edx,0x10',0x5310e2:'movzx  eax,ax',0x5310f3:'shr    eax,0x10',
    0x531122:'movzx  edx,ax',0x531130:'movzx  eax,ax',0x531148:'movzx  edx,ax',
    0x531177:'shr    edx,0x10',0x531185:'movzx  eax,ax',0x53119d:'shr    eax,0x10',
    0x5311ca:'mov    edx,0x88888889',0x5311cf:'mov    eax,ecx',0x5311d1:'imul   edx',
    0x5311d3:'lea    eax,[rdx+rcx*1]',0x5311d6:'mov    edx,eax',0x5311d8:'sar    edx,0x5',
    0x5311db:'mov    eax,ecx',0x5311dd:'sar    eax,0x1f',0x5311e0:'mov    ecx,edx',
    0x5311e2:'sub    ecx,eax',0x5311e4:'mov    eax,ecx',0x5311e6:'mov    DWORD PTR [rbp-0x8],eax',
    0x5311e9:'cmp    DWORD PTR [rbp-0x8],0x7d00',0x5311f0:'jle    5311f9',
    0x5311f2:'mov    DWORD PTR [rbp-0x8],0x7d00',0x531204:'cwde',
    0x53120a:'mov    edx,DWORD PTR [rbp-0x8]',0x531240:'cwde',
    0x53126d:'add    rax,0x1c0',0x531273:'mov    esi,0x18a',
    0x531280:'mov    DWORD PTR [rbp-0x4],eax',0x531292:'mov    edx,DWORD PTR [rbp-0x4]',
    0x4e2926:'mov    eax,DWORD PTR [rax+0x682c]',0x4e292d:'ret',
    0x4b9efa:'mov    eax,DWORD PTR [rax+0x138]',0x4b9f00:'and    eax,0x200',
    0x5ffba7:'call   4b9eee',0x5ffbb3:'je     5ffbd9',0x5ffbb9:'mov    edx,DWORD PTR [rax+0x13c]',
    0x5ffbc6:'mov    rax,QWORD PTR [rax+0x12a9e0]',0x5ffbd2:'call   4d4f3c',
    0x4d4f4b:'js     4d4f72',0x4d4f51:'mov    eax,DWORD PTR [rax+0x8]',
    0x4d4f57:'jle    4d4f72',0x4d4f5d:'mov    rax,QWORD PTR [rax]',0x4d4f6d:'mov    rax,QWORD PTR [rax]',
    0x4d484c:'movsxd rdx,edx',0x4d484f:'mov    eax,DWORD PTR [rax+rdx*4]',
    0x532e12:'movzx  eax,BYTE PTR [rax+0x1bc]',0x532e19:'cmp    al,0x4',0x532e1b:'jle    532e27',
    0x532e1d:'mov    eax,0x0',0x532e2a:'sub    eax,0x1c',0x532e2d:'cmp    eax,0x54',
    0x532e30:'ja     533037',0x532e65:'movsx  eax,al',0x532e68:'mov    edx,0x5',
    0x532e6f:'sub    ecx,eax',0x532e73:'cmp    eax,0x2',0x532e76:'jle    532f01',
    0x532e9b:'mov    WORD PTR [rax+rdx*2+0x8],0x1d',0x532eb8:'shr    eax,0x10',
    0x532ee2:'mov    BYTE PTR [rax+0x1bc],dl',0x532ef5:'and    DWORD PTR [rbp-0x10],0xffff',
    0x532f01:'mov    eax,0x0',0x532f16:'movsx  eax,al',0x532f19:'mov    edx,0x5',
    0x532f20:'sub    ecx,eax',0x532f24:'cmp    eax,0x2',0x532f27:'jle    532fb2',
    0x532f4c:'mov    WORD PTR [rax+rdx*2+0x8],0x5f',0x532f69:'shr    eax,0x10',
    0x532f93:'mov    BYTE PTR [rax+0x1bc],dl',0x532fa6:'and    DWORD PTR [rbp-0x10],0xffff',
    0x532fb2:'mov    eax,0x0',0x533037:'mov    eax,0x0',0x533049:'movsx  eax,al',
    0x533062:'mov    WORD PTR [rax+rcx*2+0x8],dx',0x533072:'movsx  eax,al',
    0x53308d:'mov    WORD PTR [rax+rcx*2+0x8],dx',0x5330a4:'mov    BYTE PTR [rax+0x1bc],dl',
    0x5330aa:'mov    eax,0x1',0x5312c5:'leave',0x5312c6:'ret',
}

def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf',required=True,type=Path)
    p.add_argument('--capture',action='store_true',help='Explicitly replace evidence files')
    p.add_argument('--verify-upstream',action='store_true')
    a=p.parse_args();elf=Elf(a.elf);rows={};ranges=[]
    frames=subprocess.check_output(['readelf','--debug-dump=frames',str(a.elf)],text=True)
    for name,lo,hi,pad in RANGES:
        fde=next((l.strip() for l in frames.splitlines() if f'pc={lo:016x}..{hi-pad:016x}' in l),None)
        assert fde,('Missing FDE',name)
        path=ROOT/'asm'/(name+'.asm')
        if a.capture:
            path.write_text(subprocess.check_output(['objdump','-d','-M','intel','--insn-width=16',f'--start-address={lo}',f'--stop-address={hi}',str(a.elf)],text=True))
        asm=path.read_bytes();cursor=lo;parsed=instructions(asm.decode())
        for row in parsed:
            va=int(row['va'],16);raw=bytes.fromhex(row['source_hex'])
            assert va==cursor and elf.read(va,len(raw))==raw,(name,hex(va))
            cursor+=len(raw);rows[va]=row
        assert cursor==hi,(name,hex(cursor),hex(hi))
        raw=elf.read(lo,hi-lo)
        ranges.append(dict(name=name,path=path.relative_to(ROOT).as_posix(),start=hex(lo),end_exclusive=hex(hi),function_end_exclusive=hex(hi-pad),complete_function=True,trailing_alignment_bytes=pad,fde=fde,bytes=hi-lo,file_offset=elf.file_offset(lo,hi-lo),source_hex=raw.hex(),source_sha256=digest(raw),asm_sha256=digest(asm)))
    def ins(va):return rows[int(va,16) if isinstance(va,str) else va]['instruction']
    calls=[r.copy() for va,r in sorted(rows.items()) if 0x530fb6<=va<0x5312c7 and r['instruction'].startswith('call ')]
    for r in calls:
        raw=bytes.fromhex(r['source_hex']);va=int(r['va'],16)
        assert raw[0]==0xe8 and len(raw)==5
        r['target']=hex(va+5+struct.unpack('<i',raw[1:])[0])
    assert [r['target'] for r in calls]==['0x4b9eee','0x5ffb94']+['0x532e00']*4+['0x4e291a','0x4e291a','0x532e00']*2+['0x532e00']*2+['0x4d483a','0x532e00']
    for va,want in ANCHORS.items():assert ins(va)==want,(hex(va),ins(va),want)
    assert not any(r['instruction'].startswith(('cmp ','test ','j')) for va,r in rows.items() if 0x530fb6<=va<0x530fd5)
    assert not any('[rax+0x1a0]' in r['instruction'] for va,r in rows.items() if 0x530fb6<=va<0x5312c7)
    packed=[r for va,r in sorted(rows.items()) if 0x4e291a<=va<0x4e292e]
    assert [r['instruction'] for r in packed]==['push   rbp','mov    rbp,rsp','mov    QWORD PTR [rbp-0x8],rdi','mov    rax,QWORD PTR [rbp-0x8]','mov    eax,DWORD PTR [rax+0x682c]','leave','ret']
    c=contract()
    for s in c['stages']:
        n=s['order'];cr=int(s['cache_read_va'],16);site=int(s['source_compare_site'],16);h=int(s['helper_call_va'],16)
        assert (site<cr)==s['source_before_cache']
        assert ins(cr)==(f"mov    edx,DWORD PTR [rax+{s['cache_offset']}]" if n<=2 else f"mov    eax,DWORD PTR [rax+{s['cache_offset']}]" if n==9 else f"movzx  eax,WORD PTR [rax+{s['cache_offset']}]")
        assert ins(s['comparison_va'])==('cmp    eax,DWORD PTR [rbp-0x8]' if n==7 else 'cmp    eax,DWORD PTR [rbp-0x4]' if n==9 else 'cmp    edx,eax')
        for phase in ['source_compare_site','source_mismatch_reread_site']:
            if s[phase] is None:continue
            actual=ins(s[phase])
            if s['source_getter']:assert actual==f"call   {int(s['source_getter'],16):x}"
            else:
                reg='ecx' if n==7 else 'edx' if n==8 or (n<=2 and phase=='source_mismatch_reread_site') else 'eax'
                assert actual==f"mov    {reg},DWORD PTR [rax+{s['source_offset']}]"
        assert ins(s['equal_branch_va'])==f"je     {int(s['equal_target_va'],16):x}"
        assert ins(h)=='call   532e00' and ins(h-8)==f"mov    esi,{s['selector']}"
        assert [ins(h+i) for i in (5,7,10)]==['test   eax,eax','sete   al','test   al,al']
        assert ins(s['helper_failure_branch_va'])==f"{'jmp' if n==9 else 'jne'}    {int(s['helper_failure_exit_va'],16):x}"
        assert ins(s['helper_cache_store_va'])==f"mov    {'DWORD' if s['cache_bits']==32 else 'WORD'} PTR [rax+{s['cache_offset']}],{'edx' if s['cache_bits']==32 else 'dx'}"
    table=elf.data_range(0x136dbb8,85*4,'helper532e00_relative_switch_table')
    table.update(selector_base='0x1c',targets=[hex(0x136dbb8+x) for x in struct.unpack('<85i',bytes.fromhex(table['source_hex']))])
    expected={0x1c:0x532e5a,0x59:0x532fbc,0x5a:0x532fce,0x5b:0x532fe0,0x5c:0x532ff2,0x60:0x532f0b,0x61:0x533004,0x69:0x533016,0x70:0x533028}
    assert table['targets']==[hex(expected.get(x,0x533037)) for x in range(0x1c,0x71)]
    relocs=[elf.relocation(0x1e8e058),elf.relocation(0x1e8e4c8)]
    assert [(r['type'],r['symbol_value'],r['addend']) for r in relocs]==[(6,'0x530fb6',0),(6,'0x1f67ea0',0)]
    assert relocs[0]['symbol_size']==785 and relocs[0]['symbol_name']=='_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc'
    assert '# 1e8e058' in ins(0x52f2d1) and ins(0x52f2d8)=='mov    QWORD PTR [rax+0x60],rdx'
    # Enumerate every explicit reset store to the nine fields, not a selected subset.
    reset={}
    for name,lo,hi in [('full',0x52f3a2,0x52f74e),('partial',0x52fab2,0x52fc68)]:
        out=[]
        for va,r in sorted(rows.items()):
            if not lo<=va<hi:continue
            m=re.fullmatch(r'mov    (DWORD|WORD) PTR \[rax\+(0x[0-9a-f]+)\],(0x[0-9a-f]+)',r['instruction'])
            if m and m[2] in c['reset']['full_values']:
                out.append(dict(va=hex(va),offset=m[2],bits=32 if m[1]=='DWORD' else 16,value=int(m[3],16),source_hex=r['source_hex']))
        reset[name]=out
    assert {x['offset']:x['value'] for x in reset['full']}==c['reset']['full_values']
    assert len(reset['full'])==9 and reset['partial']==[]
    reset['partial_entire_function_no_calls']=not any(r['instruction'].startswith('call ') for va,r in rows.items() if 0x52fab2<=va<0x52fc68)
    assert reset['partial_entire_function_no_calls']
    # Match the selected helper contract and switch evidence to prior closure artifacts.
    if a.verify_upstream:
        for x in json.loads((ROOT/'INPUTS.json').read_text()):
            raw=(ROOT.parent/x['path']).read_bytes();assert len(raw)==x['bytes'] and digest(raw)==x['sha256']
        up=ROOT.parent/'gs-attribute-helper-closure-20261013'
        hc=next(x for x in json.loads((up/'helpers/CONTRACT.json').read_text())['switch_helpers'] if x['function']=='0x532e00')
        for s in c['stages']:
            old=next(x for x in hc['cases'] if x['selector']==s['selector'])
            assert old['accept_normal_counts']==s['accepted_normal_counts']
            assert [x['type'] for x in old['pairs']]==s['wire_types']
            assert old['cache_writes'][0]['offset']==s['cache_offset'] and old['cache_writes'][0]['width_bits']==s['cache_bits']
        he=json.loads((up/'helpers/EVIDENCE.json').read_text())
        ut=next(x for x in he['switch_tables'] if x['function']=='0x532e00')
        assert ut['source_hex']==table['source_hex']
        uf=next(x for x in he['functions'] if x['start']=='0x532e00')
        assert uf['source_sha256']==digest(elf.read(0x532e00,0x2b1))
    e=dict(elf_sha256=SHA,scope='Static source byte, exact FDE and reviewed semantic anchors. No GS execution/emulation, production tests or SDK.',ranges=ranges,data_ranges=[table],relocations=relocs,semantic_anchors=[rows[x] for x in sorted(ANCHORS)])
    outputs={'EVIDENCE.json':e,'DIRECT_CALLS.json':calls,'CONTRACT.json':c,'RESET_EVIDENCE.json':reset}
    for name,data in outputs.items():
        if a.capture:dump(name,data)
        else:assert data==json.loads((ROOT/name).read_text()),('Evidence mismatch',name)
    print(json.dumps(dict(result='PASS',scope='Static bytes, full FDE boundaries, complete switch and selected semantic anchors; not a general formal proof or runtime test.',elf_sha256=SHA,
        complete_function_ranges=len(ranges),source_bytes_including_alignment=sum(x['bytes'] for x in ranges),caller_direct_calls=len(calls),owner_packed_getter_calls_in_caller=4,attribute_getter_calls_in_caller=1,helper_calls_in_caller=9,switch_table_entries=85,verified_relocations=2,semantic_anchors=len(ANCHORS),full_reset_slot6_stores=9,partial_reset_slot6_stores=0,verified_upstream_inputs=a.verify_upstream),indent=2))
if __name__=='__main__':main()
