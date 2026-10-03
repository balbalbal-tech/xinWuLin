import importlib.util,json,os,tempfile,unittest,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('character_ctor_verifier',ROOT/'tools/gs_character_construction/verify_elf.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
if not os.environ.get('GS_ELF'):raise RuntimeError('Set GS_ELF to approved static input')
ELF=Path(os.environ['GS_ELF']);READER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
RUNTIME=ROOT/'runtime/gs-foundation/character-construction/static-tests';RUNTIME.mkdir(parents=True,exist_ok=True)
class Tests(unittest.TestCase):
    def test_determinism(self):
        a=v.build(ELF,READER);self.assertEqual(a,v.build(ELF,READER));self.assertEqual(a,(ROOT/'docs/gs-foundation/character-construction/evidence/character-construction-contract.json').read_text())
    def test_wrong_elf(self):
        with tempfile.TemporaryDirectory(dir=RUNTIME) as d:
            p=Path(d)/'inert.bytes';p.write_bytes(b'not approved ELF')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,READER)
    def corrupt(self,a):
        old=v.CHECKS[a];v.CHECKS[a]=('90',old[1])
        try:
            with self.assertRaisesRegex(ValueError,'instruction mismatch'):v.build(ELF,READER)
        finally:v.CHECKS[a]=old
    def test_core_vtype_then_child(self):self.corrupt(0x4f3382)
    def test_character_exact_order(self):self.corrupt(0x5ffa07)
    def test_pair_order_and_unwind_skip(self):self.corrupt(0xd854dd)
    def test_first_tree_zeros_before_sentinel(self):self.corrupt(0xd8d427)
    def test_first_tree_own_sentinel(self):self.corrupt(0xd8d74a)
    def test_second_tree_zeros_before_sentinel(self):self.corrupt(0x4f999f)
    def test_second_tree_own_sentinel(self):self.corrupt(0x4fcc78)
    def test_first_allocator_noop_is_proved(self):self.corrupt(0xd8d7ca)
    def test_second_allocator_noop_is_proved(self):self.corrupt(0x4fe85e)
    def test_knode_vtype_and_two_null_links(self):self.corrupt(0x4b9cce)
    def test_kindexnode_base_then_derived(self):self.corrupt(0x4f24b0)
    def test_existing_null_owner_callee(self):self.corrupt(0x5e9e34)
    def test_existing_reset_overlap(self):self.corrupt(0x5ffb25)
    def test_function_fingerprint(self):
        old=v.FUNCTIONS[0xd854ce];v.FUNCTIONS[0xd854ce]=(old[0],'0'*64)
        try:
            with self.assertRaisesRegex(ValueError,'function fingerprint'):v.build(ELF,READER)
        finally:v.FUNCTIONS[0xd854ce]=old
    def test_missing_call_rejected(self):
        old=v.CALLS.pop()
        try:
            with self.assertRaisesRegex(ValueError,'call inventory fingerprint'):v.build(ELF,READER)
        finally:v.CALLS.append(old)
    def test_unproven_path_reclassification_rejected(self):
        i=next(i for i,c in enumerate(v.CALLS) if c[-1]=='exception-unwind');old=v.CALLS[i];v.CALLS[i]=(*old[:-1],'normal')
        try:
            with self.assertRaisesRegex(ValueError,'call inventory fingerprint'):v.build(ELF,READER)
        finally:v.CALLS[i]=old
    def test_all_normal_callees_closed(self):
        r=json.loads(v.build(ELF,READER));f={x['entry'] for x in r['functions']}
        normal=[x for x in r['calls'] if x['path']=='normal'];self.assertEqual(len(normal),20)
        self.assertTrue(all(x['target'] in f or x['target']==0x44b268 for x in normal))
        self.assertEqual(r['freshTreeConstruction']['unwrittenRanges'],[[0,8],[12,4]])
        self.assertFalse(r['normalCore']['identityAt08Written']);self.assertFalse(r['normalCore']['indexAt0cWritten'])
        self.assertFalse(r['normalCharacter']['identityAt08Written']);self.assertFalse(any(r['boundaries'].values()))
if __name__=='__main__':unittest.main(verbosity=2)
