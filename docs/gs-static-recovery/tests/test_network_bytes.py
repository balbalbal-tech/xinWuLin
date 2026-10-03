#!/usr/bin/env python3
"""Independent, stdlib-only byte/catalog tests. Never executes or maps the ELF.

Run: GS_STATIC_ELF=/path/to/same-hash-derived.elf python tests/test_network_bytes.py -v
This verifies static reconstruction evidence, not runtime/client compatibility.
"""
import hashlib
import os
import json
from pathlib import Path
import struct
import unittest

OUT = Path(__file__).resolve().parents[1]
E = OUT / 'evidence'
ELF = Path(os.environ.get('GS_STATIC_ELF', '/nonexistent/GS_STATIC_ELF'))
EXPECTED_SHA = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'

class StaticElfBytes:
    """Data-only ELF64 LE parser; no loading, execution, ctypes or subprocesses."""
    def __init__(self, path):
        self.data = path.read_bytes()
        if self.data[:6] != b'\x7fELF\x02\x01':
            raise ValueError('Expected ELF64 little endian')
        phoff, shoff = struct.unpack_from('<QQ', self.data, 32)
        phsize, phnum, shsize, shnum, shstr = struct.unpack_from('<HHHHH', self.data, 54)
        self.loads = []
        for i in range(phnum):
            typ, flags, off, va, pa, fsz, msz, align = struct.unpack_from('<IIQQQQQQ', self.data, phoff+i*phsize)
            if typ == 1:
                self.loads.append((va, off, fsz))
        sections = [struct.unpack_from('<IIQQQQIIQQ', self.data, shoff+i*shsize) for i in range(shnum)]
        names = self.data[sections[shstr][4]:sections[shstr][4]+sections[shstr][5]]
        self.sections = {self.cstring(names, s[0]): s for s in sections}
        ds = self.sections['.dynsym']
        st = sections[ds[6]]
        strings = self.data[st[4]:st[4]+st[5]]
        self.symbols = []
        for pos in range(ds[4], ds[4]+ds[5], ds[9]):
            name, info, other, shndx, value, size = struct.unpack_from('<IBBHQQ', self.data, pos)
            self.symbols.append({'name': self.cstring(strings, name), 'type': info & 15, 'value': value, 'size': size})
        self.relocs = {}
        r = self.sections['.rela.dyn']
        for pos in range(r[4], r[4]+r[5], r[9]):
            addr, info, addend = struct.unpack_from('<QQq', self.data, pos)
            self.relocs[addr] = {'type': info & 0xffffffff, 'symbol': self.symbols[info >> 32], 'addend': addend}

    @staticmethod
    def cstring(data, off):
        return data[off:data.index(b'\0', off)].decode('ascii')

    def at(self, va, size):
        for start, off, fsz in self.loads:
            if start <= va and va+size <= start+fsz:
                p = off+va-start
                return self.data[p:p+size]
        raise ValueError(f'VA not backed by ELF bytes: {va:#x}')

class TestNetworkCatalog(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        if not ELF.exists():
            raise unittest.SkipTest('Authorized same-hash derived ELF is required; it is not included in the report package')
        cls.elf = StaticElfBytes(ELF)
        cls.dispatch = json.loads((E/'network-dispatch-table.json').read_text())
        cls.frames = json.loads((E/'network-opcodes-framing.json').read_text())
        cls.sizes = struct.unpack('<85i', cls.elf.at(0x1e98620, 85*4))
        cls.by_op = {r['opcode']:r for r in cls.dispatch}

    def test_01_source_fingerprint(self):
        self.assertEqual(hashlib.sha256(self.elf.data).hexdigest(), EXPECTED_SHA)

    def test_02_all_71_targets_are_real_dynamic_function_entries(self):
        self.assertEqual(len(self.dispatch), 71)
        self.assertEqual(len(self.by_op), 71)
        raw_funcs = {s['value']:s for s in self.elf.symbols if s['type']==2}
        for h in self.dispatch:
            with self.subTest(opcode=h['opcode_hex']):
                self.assertIn(h['address'], raw_funcs)
                sym=raw_funcs[h['address']]
                self.assertGreater(sym['size'], 0)
                self.assertTrue(sym['name'].startswith('_ZN16KProtocolProcess'))
                self.assertTrue(h['name'].startswith('KProtocolProcess::C2S_'))
                self.assertEqual(h['opcode']*16, int(h['member_offset'],16))
                self.assertLess(h['opcode'], 0x74)

    def test_03_all_71_stores_and_got_loads_match_machine_bytes(self):
        for h in self.dispatch:
            site=int(h['constructor_store'],16); member=int(h['member_offset'],16); got=int(h['got'],16)
            with self.subTest(opcode=h['opcode_hex']):
                self.assertTrue(0x663124 <= site < 0x663a70)
                self.assertEqual(self.elf.at(site,7), b'\x48\x89\x90'+struct.pack('<I',member))
                load=self.elf.at(site-7,7)
                self.assertEqual(load[:3],b'\x48\x8b\x15')
                self.assertEqual(site+struct.unpack('<i',load[3:])[0],got)
                # Reload this, followed by adjustment-word zero store.
                self.assertEqual(self.elf.at(site+7,4),b'\x48\x8b\x45\xf8')
                self.assertEqual(self.elf.at(site+11,11), b'\x48\xc7\x80'+struct.pack('<I',member+8)+b'\0'*4)

    def test_04_all_71_got_relocations_resolve_to_catalog_target(self):
        for h in self.dispatch:
            with self.subTest(opcode=h['opcode_hex']):
                rel=self.elf.relocs[int(h['got'],16)]
                self.assertEqual(rel['type'],6) # R_X86_64_GLOB_DAT
                self.assertEqual(rel['addend'],0)
                self.assertEqual(rel['symbol']['value'],h['address'])

    def test_05_frame_table_all_84_entries_match_elf_data(self):
        self.assertEqual(len(self.frames),84)
        self.assertEqual(self.sizes[0],-1)
        self.assertEqual([r['opcode'] for r in self.frames],list(range(0x20,0x74)))
        for r in self.frames:
            self.assertEqual(r['framing_size'],self.sizes[r['opcode']-0x1f])
            self.assertEqual(r['framing'],'u16le(packet+1)+1' if r['framing_size']==-1 else 'fixed')

    def test_06_fixed_length_representatives(self):
        for op, n in [(0x20,5),(0x21,97),(0x22,1),(0x24,18),(0x25,7),(0x26,6),(0x55,10),(0x5e,33)]:
            self.assertEqual(self.sizes[op-0x1f],n)

    def test_07_variable_length_representatives(self):
        for op in [0x23,0x2b,0x42,0x48,0x69]:
            self.assertEqual(self.sizes[op-0x1f],-1)
        # Safe static oracle examples only, not packets sent to a server.
        self.assertEqual((struct.unpack('<H',b'\x19\x00')[0]+1)&0xffff,26)
        self.assertEqual((struct.unpack('<H',b'\x2b\x01')[0]+1)&0xffff,300)

    def test_08_unknown_opcode_boundary_model(self):
        supported=lambda op: 0x20 <= op <= 0x73
        for op in list(range(0x20))+list(range(0x74,0x100)):
            self.assertFalse(supported(op))
        self.assertTrue(supported(0x20));self.assertTrue(supported(0x73))
        self.assertEqual(self.elf.at(0x67b852,4),b'\x80\x7d\xef\x73')
        self.assertEqual(self.elf.at(0x67b858,4),b'\x80\x7d\xef\x1f')
        asm=(E/'network-selected.asm').read_text()
        self.assertIn('cmp    BYTE PTR [rbp-0x11],0x73',asm)
        self.assertIn('cmp    BYTE PTR [rbp-0x11],0x1f',asm)
        self.assertIn('lea    edx,[rax-0x1f]',asm)

    def test_09_no_handler_is_distinct_from_invalid_frame_opcode(self):
        empty={r['opcode'] for r in self.frames if 'address' not in r}
        self.assertEqual(empty,{0x20,0x21,0x22,0x2f,0x4e,0x4f,0x56,0x5d,0x5e,0x70,0x71,0x72,0x73})
        self.assertNotIn(0x21,self.by_op)
        self.assertEqual(self.by_op[0x23]['address'],0x663bd4)
        self.assertEqual(self.by_op[0x24]['address'],0x663d08)

    def test_10_secondary_switches_match_signed_relative_bytes(self):
        data=json.loads((E/'network-secondary-switches.json').read_text())
        self.assertEqual([len(x['entries']) for x in data],[111,10])
        for switch in data:
            base=int(switch['table'],16)
            for entry in switch['entries']:
                rel=struct.unpack('<i',self.elf.at(base+entry['selector']*4,4))[0]
                self.assertEqual(hex(base+rel),entry['target'])

    def test_11_session_jump_table_matches_raw_bytes(self):
        data=json.loads((E/'network-session-state-table.json').read_text())
        targets=struct.unpack('<5Q',self.elf.at(0x135b098,40))
        self.assertEqual(targets,(0x486fb2,0x486ba1,0x486c18,0x486a9a,0x4874a8))
        self.assertEqual([int(x['target'],16) for x in data['entries']],list(targets))

    def test_12_handler_direct_call_sites_match_rel32_instruction_bytes(self):
        data=json.loads((E/'network-handler-direct-calls.json').read_text())
        self.assertEqual(len(data),71)
        count=0
        for handler in data:
            for edge in handler['direct_calls']:
                site=int(edge['callsite'],16);target=int(edge['target'],16)
                raw=self.elf.at(site,5)
                self.assertEqual(raw[0],0xe8)
                self.assertEqual(site+5+struct.unpack('<i',raw[1:])[0],target)
                count+=1
        self.assertEqual(count,695)

if __name__ == '__main__':
    unittest.main()
