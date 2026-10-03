import importlib.util,json,os,tempfile,unittest,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('npc_child_verifier',ROOT/'tools/gs_npc_construction_prerequisites/verify_elf.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
if not os.environ.get('GS_ELF'):raise RuntimeError('Set GS_ELF to approved static input')
ELF=Path(os.environ['GS_ELF']);READER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
RUNTIME=ROOT/'runtime/gs-foundation/npc-construction-prerequisites/static-tests';RUNTIME.mkdir(parents=True,exist_ok=True)
class Tests(unittest.TestCase):
    def test_determinism(self):
        a=v.build(ELF,READER);self.assertEqual(a,v.build(ELF,READER));self.assertEqual(a,(ROOT/'docs/gs-foundation/npc-construction-prerequisites/evidence/npc-construction-prerequisites-contract.json').read_text())
    def test_wrong_elf(self):
        with tempfile.TemporaryDirectory(dir=RUNTIME) as d:
            p=Path(d)/'inert.bytes';p.write_bytes(b'not approved ELF')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,READER)
    def corrupt(self,a):
        old=v.CHECKS[a];v.CHECKS[a]=('90',old[1])
        try:
            with self.assertRaisesRegex(ValueError,'instruction mismatch'):v.build(ELF,READER)
        finally:v.CHECKS[a]=old
    def test_constructor_order(self):self.corrupt(0x5f083c)
    def test_reset_widths_and_order(self):self.corrupt(0x5f0874)
    def test_separate_state_fields(self):self.corrupt(0x5f0aa2)
    def test_parent_child_offset(self):self.corrupt(0x5a8fdb)
    def test_parent_reuse_call(self):self.corrupt(0x5a9f0b)
    def test_sentinel_constructor(self):self.corrupt(0x4b9d06)
    def test_knode_initial_null_links(self):self.corrupt(0x4b9cce)
    def test_sentinel_query(self):self.corrupt(0x4f2314)
    def test_attribute_list_sites(self):self.corrupt(0x60647d)
    def test_attribute_final_direct_writes(self):self.corrupt(0x60651f)
    def test_event_owner_after_opaque_inner_call(self):self.corrupt(0xb171c4)
    def test_whole_function(self):
        old=v.FUNCTIONS[0x5f086c];v.FUNCTIONS[0x5f086c]=(old[0],'0'*64)
        try:
            with self.assertRaisesRegex(ValueError,'function fingerprint'):v.build(ELF,READER)
        finally:v.FUNCTIONS[0x5f086c]=old
    def test_attribute_prefix_not_whole_function(self):
        old=v.PREFIXES[0x60633c];v.PREFIXES[0x60633c]=(old[0],'0'*64,old[2])
        try:
            with self.assertRaisesRegex(ValueError,'bounded prefix fingerprint'):v.build(ELF,READER)
        finally:v.PREFIXES[0x60633c]=old
    def test_inventory_tamper(self):
        old=v.CALLS.pop()
        try:
            with self.assertRaisesRegex(ValueError,'call inventory fingerprint'):v.build(ELF,READER)
        finally:v.CALLS.append(old)
    def test_nine_offsets_tamper(self):
        old=v.CHILDREN[2];v.CHILDREN[2]=(old[0]+4,old[1],old[2])
        try:
            with self.assertRaisesRegex(ValueError,'child this offset'):v.build(ELF,READER)
        finally:v.CHILDREN[2]=old
    def test_exact_write_union_and_bounds(self):
        r=json.loads(v.build(ELF,READER));c=r['child1058'];covered=set()
        for x in c['resetAt5f086c']+c['resetAt5f0a9a']:covered.update(range(x['offset'],x['offset']+x['width']))
        self.assertEqual(len(covered),31);self.assertEqual(max(covered),0xbc)
        self.assertEqual(set(range(189))-covered,set(range(1,0x50))|set(range(0x51,0xa0)))
        self.assertFalse(any(r['boundaries'].values()));self.assertTrue(r['attributeFacts']['laterOpaqueCallsMayInvalidateUnprovedWholeObjectPostconditions'])
if __name__=='__main__':unittest.main(verbosity=2)
