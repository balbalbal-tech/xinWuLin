import copy,hashlib,importlib.util,json,os,sys,tempfile,unittest
from contextlib import contextmanager
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('ef8',ROOT/'tools/gs_npc_child_ef8/verify_elf.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
ELF=Path(os.environ['GS_ELF']);READER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
EVIDENCE=ROOT/'docs/gs-foundation/npc-child-ef8/evidence';RUNTIME=ROOT/'runtime/gs-foundation/npc-child-ef8/static-tests';RUNTIME.mkdir(parents=True,exist_ok=True)
@contextmanager
def altered(filename,change):
    data=json.loads((EVIDENCE/filename).read_text());change(data)
    with tempfile.TemporaryDirectory(dir=RUNTIME) as d:
        root=Path(d);p=root/'docs/gs-foundation/npc-child-ef8/evidence';p.mkdir(parents=True)
        for f in ['header-normal-paths.json','blocked-constructor-boundaries.json']:(p/f).write_bytes((EVIDENCE/f).read_bytes())
        (p/filename).write_text(json.dumps(data));old=(v.ROOT,v.PATHS_SHA,v.BOUNDARY_SHA);v.ROOT=root
        if filename.startswith('header'):v.PATHS_SHA=hashlib.sha256((p/filename).read_bytes()).hexdigest()
        else:v.BOUNDARY_SHA=hashlib.sha256((p/filename).read_bytes()).hexdigest()
        try:yield
        finally:v.ROOT,v.PATHS_SHA,v.BOUNDARY_SHA=old

def row(d,site):return next(r for f in d['functions'] for r in f['normal'] if r[0]==site)
class Tests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):cls.report=json.loads(v.build(ELF,READER));cls.functions={f['entry']:f for f in json.loads((EVIDENCE/'header-normal-paths.json').read_text())['functions']}
    def test_01_frozen_evidence_and_determinism(self):
        x=v.build(ELF,READER);self.assertEqual(x,v.build(ELF,READER));self.assertEqual(x,(EVIDENCE/'npc-child-ef8-contract.json').read_text())
    def test_02_elf_identity_guard(self):
        with tempfile.TemporaryDirectory(dir=RUNTIME) as d:
            p=Path(d)/'inert.bytes';p.write_bytes(b'not source')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,READER)
    def test_03_path_artifact_pin(self):
        old=v.PATHS_SHA;v.PATHS_SHA='0'*64
        try:
            with self.assertRaisesRegex(AssertionError,'path artifact pin'):v.build(ELF,READER)
        finally:v.PATHS_SHA=old
    def test_04_boundary_artifact_pin(self):
        old=v.BOUNDARY_SHA;v.BOUNDARY_SHA='0'*64
        try:
            with self.assertRaisesRegex(AssertionError,'boundary artifact pin'):v.build(ELF,READER)
        finally:v.BOUNDARY_SHA=old
    def test_05_machine_bytes_tamper(self):
        with altered('header-normal-paths.json',lambda d:row(d,0x592829).__setitem__(1,'90')):
            with self.assertRaisesRegex(AssertionError,'source bytes/PC'):v.build(ELF,READER)
    def test_06_false_operand_rejected(self):
        with altered('header-normal-paths.json',lambda d:row(d,0x592834).__setitem__(2,'mov    QWORD PTR [rax+0x10],0x0')):
            with self.assertRaisesRegex(AssertionError,'operand annotation'):v.build(ELF,READER)
    def test_07_missing_function(self):
        with altered('header-normal-paths.json',lambda d:d['functions'].pop()):
            with self.assertRaisesRegex(AssertionError,'function count'):v.build(ELF,READER)
    def test_08_false_call_inventory(self):
        def change(d):next(f for f in d['functions'] if f['entry']==0x59280a)['calls'][0][1]=0
        with altered('header-normal-paths.json',change):
            with self.assertRaisesRegex(AssertionError,'call/restore inventory'):v.build(ELF,READER)
    def test_09_call_path_instruction_removed(self):
        def change(d):next(f for f in d['functions'] if f['entry']==0x59280a)['normal'].pop(2)
        with altered('header-normal-paths.json',change):
            with self.assertRaises(AssertionError):v.build(ELF,READER)
    def test_10_first_allocation_code_tamper(self):
        def change(d):next(x for x in d['codeSpans'] if x['start']==0x1355000)['bytes']='90'*16
        with altered('blocked-constructor-boundaries.json',change):
            with self.assertRaisesRegex(AssertionError,'boundary code bytes'):v.build(ELF,READER)
    def test_11_both_variants_have_exact_ten_writes(self):
        for x in self.report['headers']:
            self.assertEqual([w['offset'] for w in x['orderedWrites']],list(range(0,80,8)));self.assertTrue(all(w['width']==8 and w['value']==0 for w in x['orderedWrites']));self.assertFalse(x['unknownByteOffsetsInPrefix']);self.assertFalse(x['nativeSizeofClaimed'])
    def test_12_noop_base_leaves_are_actual_bodies(self):
        effects={x['entry']:x['orderedWrites'] for x in self.report['normalFunctionEffects']}
        for entry in [0x593c30,0x593d60]:
            self.assertEqual(effects[entry],[]);f=self.functions[entry];self.assertEqual(f['calls'],[]);self.assertEqual(f['normal'][-1][2],'ret')
    def test_13_no_global_or_object_read_permitted(self):
        f=copy.deepcopy(self.functions);row({'functions':list(f.values())},0x592829)[2]='mov    QWORD PTR [rax],QWORD PTR [rax+0x8]'
        with self.assertRaisesRegex(AssertionError,'object/global read'):v.analyze(f)
    def test_14_no_silent_nonzero_initialization(self):
        f=copy.deepcopy(self.functions);row({'functions':list(f.values())},0x592829)[2]='mov    QWORD PTR [rax],0x1'
        with self.assertRaisesRegex(AssertionError,'nonzero/nonconstant'):v.analyze(f)
    def test_15_preallocation_is_not_empty_temporary_completion(self):
        b=self.report['firstAllocationBoundary'];self.assertEqual(b['exactSymbol']['symbol'],'_Znam');self.assertEqual(b['exactSymbol']['address'],0x1355000);self.assertEqual(b['exactSymbol']['size'],217)
        self.assertEqual((b['emptyElementCount'],b['elementsPerNode'],b['pointerMapEntries'],b['requestedBytes']),(0,42,8,64));self.assertFalse(b['allocatorNormalBehaviorClosed']);self.assertFalse(b['allocatorGlobalContentsRead'])
    def test_16_phase_order_includes_normal_temporary_destruction(self):
        self.assertEqual([x['entry'] for x in self.report['callerPhases']],[0x591cae,0x591d5c,0x591cc8,0x591d82,0x591e30,0x591d9c])
        self.assertFalse(self.report['boundaries']['copyOrDestructorImplemented'])
    def test_17_helper_preservation_not_whole_child_preservation(self):
        p=self.report['preservation'];self.assertTrue(p['outsidePrefixUntouchedByTheseHelpers']);self.assertEqual(p['allHelperWritesWithinOwnPrefix'],[0,80]);self.assertTrue(p['fullChildPreservesAttributeAndBase'].startswith('UNPROVED'))
        self.assertFalse(p['closedHelperReadsObjectOrGlobalState']);self.assertFalse(p['closedHelperHasExternalCalls'])
    def test_18_no_readiness_or_guessed_original_name(self):
        self.assertFalse(any(self.report['boundaries'].values()));self.assertEqual(self.report['exactEntrySymbols'],[])
if __name__=='__main__':unittest.main(verbosity=2)
