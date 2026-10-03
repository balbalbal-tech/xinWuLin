import importlib.util,json,os,tempfile,unittest,sys,hashlib
from pathlib import Path
from contextlib import contextmanager
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('attribute_verifier',ROOT/'tools/gs_attribute_construction/verify_elf.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
if not os.environ.get('GS_ELF'):raise RuntimeError('Set GS_ELF to approved static input')
ELF=Path(os.environ['GS_ELF']);READER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
RUNTIME=ROOT/'runtime/gs-foundation/attribute-construction/static-tests';RUNTIME.mkdir(parents=True,exist_ok=True)
PATH=ROOT/'docs/gs-foundation/attribute-construction/evidence/normal-paths.json'
@contextmanager
def altered(transform):
    data=json.loads(PATH.read_text());transform(data)
    with tempfile.TemporaryDirectory(dir=RUNTIME) as d:
        root=Path(d);p=root/'docs/gs-foundation/attribute-construction/evidence/normal-paths.json';p.parent.mkdir(parents=True);p.write_text(json.dumps(data))
        oldroot,oldsha=v.ROOT,v.PATHS_SHA;v.ROOT=root;v.PATHS_SHA=hashlib.sha256(p.read_bytes()).hexdigest()
        try:yield
        finally:v.ROOT=oldroot;v.PATHS_SHA=oldsha

def instruction(data,site):
    return next(row for f in data['functions'] for row in f['normal'] if row[0]==site)
class Tests(unittest.TestCase):
    def test_determinism_and_frozen_evidence(self):
        a=v.build(ELF,READER);self.assertEqual(a,v.build(ELF,READER));self.assertEqual(a,(ROOT/'docs/gs-foundation/attribute-construction/evidence/attribute-construction-contract.json').read_text())
    def test_wrong_elf(self):
        with tempfile.TemporaryDirectory(dir=RUNTIME) as d:
            p=Path(d)/'inert.bytes';p.write_bytes(b'not approved ELF')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,READER)
    def test_path_artifact_tamper(self):
        old=v.PATHS_SHA;v.PATHS_SHA='0'*64
        try:
            with self.assertRaisesRegex(ValueError,'artifact fingerprint'):v.build(ELF,READER)
        finally:v.PATHS_SHA=old
    def test_machine_bytes_tamper(self):
        with altered(lambda d:instruction(d,0x4b9cdd).__setitem__(1,'90')):
            with self.assertRaisesRegex(ValueError,'path bytes/PC'):v.build(ELF,READER)
    def test_false_operand_text_rejected_by_disassembler(self):
        with altered(lambda d:instruction(d,0x4b9cdd).__setitem__(2,'mov    QWORD PTR [rax+0x8],rdx')):
            with self.assertRaisesRegex(ValueError,'disassembly operand mismatch'):v.build(ELF,READER)
    def test_missing_instruction_rejected(self):
        def change(d):next(f for f in d['functions'] if f['entry']==0xb171b8)['normal'].pop(1)
        with altered(change):
            with self.assertRaisesRegex(ValueError,'path bytes/PC'):v.build(ELF,READER)
    def test_missing_callee_rejected(self):
        with altered(lambda d:d['functions'].pop()):
            with self.assertRaisesRegex(ValueError,'function count'):v.build(ELF,READER)
    def test_false_call_inventory_rejected(self):
        def change(d):next(f for f in d['functions'] if f['entry']==0xb171b8)['calls'][0][1]=0
        with altered(change):
            with self.assertRaisesRegex(ValueError,'call/return inventory'):v.build(ELF,READER)
    def mutation(self,index,new,pattern):
        old=v.CHILDREN[index];v.CHILDREN[index]=new
        try:
            with self.assertRaisesRegex(ValueError,pattern):v.build(ELF,READER)
        finally:v.CHILDREN[index]=old
    def test_wrong_child_argument_offset(self):
        o,t,n,s=v.CHILDREN[0];self.mutation(0,(o+4,t,n,s),'root child order/argument')
    def test_too_small_child_write_range(self):
        o,t,n,s=v.CHILDREN[0];self.mutation(0,(o,t,16,s),'child out-of-range')
    def test_child_overlap_not_allowed(self):
        o,t,n,s=v.CHILDREN[0];self.mutation(0,(o,t,49,s),'overlap')
    def test_shape_name_not_inferred_from_extent(self):
        o,t,n,s=v.CHILDREN[0];self.mutation(0,(o,t,n,'vector'),'shape or unwritten-byte')
    def report(self):return json.loads(v.build(ELF,READER))
    def test_26_children_and_closed_calls(self):
        r=self.report();self.assertEqual(len(r['children']),26);self.assertEqual(r['normalPathArtifact']['functions'],80);self.assertEqual(r['normalPathArtifact']['callInstructions'],93)
        self.assertTrue(r['constructor']['allNormalCalleesClosed']);self.assertEqual(r['constructor']['onlyExternalImport'],'memset')
    def test_exact_unknown_count_relative_to_prefix(self):
        r=self.report();p=r['preservationProof'];self.assertEqual(r['constructor']['representedExtent'],0xd38);self.assertFalse(r['constructor']['nativeSizeofClaimed']);self.assertEqual(len(p['unknownByteOffsets']),484)
        self.assertIn(0x7cc,p['unknownByteOffsets']);self.assertIn(0x9c0,p['unknownByteOffsets']);self.assertIn(0xa60,p['unknownByteOffsets']);self.assertIn(0xa8c,p['unknownByteOffsets'])
    def test_zero_count_at_constructor_not_reset_ten(self):
        r=self.report();ops=r['rootOrderedWrites'];last=[o for o in ops if o['offset']<=0x2f8<o['offset']+o['width']][-1];self.assertEqual(last['value'],['constant',0])
    def test_root_fill_after_children_and_owner_last(self):
        r=self.report();self.assertEqual(r['rootOrderedWrites'][-2]['width'],0x7cc);self.assertEqual(r['rootOrderedWrites'][-1]['offset'],0xa90);self.assertEqual(r['rootOrderedWrites'][-1]['width'],8)
    def test_event_normal_ctor_no_factory(self):
        r=self.report();f={x['entry']:x for x in r['normalFunctionEffects']};self.assertIn(0xb171b8,f);self.assertNotIn(0xb185a0,f);self.assertNotIn(0xb1727a,f)
        event=next(x for x in r['children'] if x['shape']=='event');self.assertEqual(event['orderedLocalWrites'][-2]['offset'],0x18);self.assertEqual(event['orderedLocalWrites'][-1]['offset'],0x10)
    def test_no_later_cleanup_or_pool_success(self):self.assertFalse(any(self.report()['boundaries'].values()))
if __name__=='__main__':unittest.main(verbosity=2)
