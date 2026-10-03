#!/usr/bin/env python3
import copy,importlib.util,json,os,sys,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('heartbeat_verifier',ROOT/'tools/gs_npc_heartbeat_entry/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
CONTRACT=json.loads((ROOT/'docs/gs-foundation/npc-heartbeat-entry/evidence/entry-contract.json').read_text())

class TestEntry(unittest.TestCase):
    def setUp(self):self.code={p:(h,op) for span in CONTRACT['ranges'] for p,h,op in span['instructions']}
    def analyze(self,stamp=0,kind=0,index=0,frame=1):return v.analyze(self.code,stamp,kind,index,frame)
    def edit(self,pc,op):self.code[pc]=(self.code[pc][0],op)
    def test_01_actual_bytes_and_relocation(self):self.assertEqual(v.build(Path(os.environ['GS_ELF']),Path(os.environ.get('GS_DEPENDENCY_ROOT',ROOT))),CONTRACT)
    def test_02_pinned_inputs(self):self.assertEqual(v.verify_dependencies(Path(os.environ.get('GS_DEPENDENCY_ROOT',ROOT))),62)
    def test_03_fresh_constructor_last_write_proof(self):self.assertEqual(CONTRACT['freshRootFinalDwords'],{'0xc':0,'0x15c':0,'0x18e8':0})
    def test_04_same_frame_never_kind(self):
        a=self.analyze(0,None,None,0);self.assertEqual(a['outcome'],'SameFrameReturned');self.assertEqual([x[2] for x in a['trace'] if x[1]=='RootRead'],[0x18e8]);self.assertFalse(a['stampWritten'])
    def test_05_unknown_kind_retains_write(self):
        a=self.analyze(0,None,0,1);self.assertEqual(a['boundaryPc'],0x5aa0d8);self.assertTrue(a['stampWritten']);self.assertEqual(a['trace'][-2][1],'StampWrite')
    def test_06_unknown_stamp_has_no_frame_observation(self):
        a=self.analyze(None,0,0,1);self.assertEqual(len(a['trace']),1);self.assertFalse(a['stampWritten'])
    def test_07_unknown_index_after_three_kind_reads(self):
        a=self.analyze(0,0,None,1);self.assertEqual(a['boundaryPc'],0x5aa8b3);self.assertTrue(a['stampWritten']);self.assertEqual([r[0] for r in a['trace'] if r[1]=='RootRead' and r[2]==0x15c],[0x5aa0d8,0x5aa0eb,0x5aa792])
    def test_08_kind11_real_return(self):self.assertEqual(self.analyze(0,11,None,1)['outcome'],'Kind11Returned')
    def test_09_kind4_pending_before_pool(self):self.assertEqual(self.analyze(0,4,None,1)['boundaryPc'],0x5aa0fa)
    def test_10_kind14_pending_before_pool(self):self.assertEqual(self.analyze(0,14,None,1)['boundaryPc'],0x5aa7a1)
    def test_11_signed_nonpositive_boundaries(self):
        for n in [0,0x80000000,0xffffffff]:self.assertEqual(self.analyze(index=n)['outcome'],'NonPositiveIndexReturned')
        for n in [1,0x7fffffff]:self.assertEqual(self.analyze(index=n)['boundaryPc'],0x5aa8be)
    def test_12_all_selected_paths_have_no_calls(self):self.assertTrue(all(not op.startswith('call') for h,op in self.code.values()))
    def test_13_reject_external_read(self):
        self.edit(0x5aa0eb,'mov eax,DWORD PTR [rax+0x1348]')
        with self.assertRaises(ValueError):self.analyze()
    def test_14_reject_other_global(self):
        self.edit(0x5aa0ae,'mov rax,QWORD PTR [rip+0x18e441b]')
        with self.assertRaises(ValueError):self.analyze()
    def test_15_reject_other_write(self):
        self.edit(0x5aa0ce,'mov DWORD PTR [rax+0x18ec],edx')
        with self.assertRaises(ValueError):self.analyze()
    def test_16_reject_inserted_callback(self):
        self.edit(0x5aa0ca,'call 5aaec6')
        with self.assertRaises(ValueError):self.analyze()
    def test_17_reject_jump_into_unclosed_body(self):
        self.edit(0x5aa0f4,'jne 5aa907')
        with self.assertRaises(ValueError):self.analyze()
    def test_18_detect_reordered_kind_read(self):
        self.edit(0x5aa0a8,'mov edx,DWORD PTR [rax+0x15c]');a=self.analyze(0,None,0,0);self.assertEqual(a['outcome'],'UnknownCurrentField');self.assertNotEqual(a['outcome'],'SameFrameReturned')
    def test_19_detect_wrong_kind_constant(self):
        self.edit(0x5aa0de,'cmp eax,0xa');self.assertNotEqual(self.analyze(0,11,None,1)['outcome'],'Kind11Returned')
    def test_20_detect_signed_gate_changed(self):
        self.edit(0x5aa8b8,'je 5aaeb1');self.assertNotEqual(self.analyze(index=0xffffffff)['outcome'],'NonPositiveIndexReturned')
    def test_21_reject_incomplete_return(self):
        self.code.pop(0x5aaec4)
        with self.assertRaises(ValueError):self.analyze()
    def test_22_declared_bound_and_unnamed_entry(self):
        self.assertEqual(CONTRACT['exactEntrySymbols'],[]);self.assertTrue(all(len(w['analysis']['trace'])<=14 for w in CONTRACT['witnesses']));self.assertFalse(CONTRACT['nativeExecution']);self.assertFalse(CONTRACT['worlddbUsed'])

if __name__=='__main__':unittest.main(verbosity=2)
