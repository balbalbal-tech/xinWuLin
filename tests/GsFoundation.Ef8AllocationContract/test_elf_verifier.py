import copy,hashlib,importlib.util,json,os,sys,tempfile,unittest
from contextlib import contextmanager
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];spec=importlib.util.spec_from_file_location('c',ROOT/'tools/gs_ef8_allocation_contract/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
ELF=Path(os.environ['GS_ELF']);READER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));EV=ROOT/'docs/gs-foundation/ef8-allocation-contract/evidence';RUN=ROOT/'runtime/gs-foundation/ef8-allocation-contract/static-tests';RUN.mkdir(parents=True,exist_ok=True)
@contextmanager
def altered(file,change):
    data=json.loads((EV/file).read_text());change(data)
    with tempfile.TemporaryDirectory(dir=RUN)as d:
        root=Path(d);ev=root/'docs/gs-foundation/ef8-allocation-contract/evidence';ev.mkdir(parents=True)
        for f in ['successful-empty-paths.json','native-runtime-boundaries.json']:(ev/f).write_bytes((EV/f).read_bytes())
        (ev/file).write_text(json.dumps(data));old=(v.ROOT,v.PATH_SHA,v.NATIVE_SHA);v.ROOT=root
        if file.startswith('successful'):v.PATH_SHA=hashlib.sha256((ev/file).read_bytes()).hexdigest()
        else:v.NATIVE_SHA=hashlib.sha256((ev/file).read_bytes()).hexdigest()
        try:yield
        finally:v.ROOT,v.PATH_SHA,v.NATIVE_SHA=old

def row(d,site):return next(x for f in d['functions'] for x in f['path'] if x[0]==site)
class Tests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):cls.r=json.loads(v.build(ELF,READER));cls.functions={f['entry']:f for f in json.loads((EV/'successful-empty-paths.json').read_text())['functions']}
    def test_01_deterministic_frozen_contract(self):
        a=v.build(ELF,READER);self.assertEqual(a,v.build(ELF,READER));self.assertEqual(a,(EV/'allocation-contract.json').read_text())
    def test_02_wrong_elf(self):
        with tempfile.TemporaryDirectory(dir=RUN)as d:
            p=Path(d)/'inert';p.write_bytes(b'wrong source')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,READER)
    def test_03_catalog_pin(self):
        old=v.PATH_SHA;v.PATH_SHA='0'*64
        try:
            with self.assertRaisesRegex(AssertionError,'local catalog pin'):v.build(ELF,READER)
        finally:v.PATH_SHA=old
    def test_04_native_pin(self):
        old=v.NATIVE_SHA;v.NATIVE_SHA='0'*64
        try:
            with self.assertRaisesRegex(AssertionError,'native catalog pin'):v.build(ELF,READER)
        finally:v.NATIVE_SHA=old
    def test_05_local_instruction_tamper(self):
        with altered('successful-empty-paths.json',lambda d:row(d,0x59355b).__setitem__(1,'909090')):
            with self.assertRaisesRegex(AssertionError,'local bytes/PC'):v.build(ELF,READER)
    def test_06_operand_text_not_trusted(self):
        with altered('successful-empty-paths.json',lambda d:row(d,0x59355b).__setitem__(2,'mov    QWORD PTR [rdx+0x8],rax')):
            with self.assertRaisesRegex(AssertionError,'decoded operands'):v.build(ELF,READER)
    def test_07_branch_manifest_tamper(self):
        with altered('successful-empty-paths.json',lambda d:d['branchDecisions'].__setitem__(str(0x5949ff),[True])):
            with self.assertRaisesRegex(AssertionError,'decision manifest'):v.build(ELF,READER)
    def test_08_no_assumed_nonempty_loop(self):
        old=v.BRANCHES[0x5949ff];v.BRANCHES[0x5949ff]=[True]
        try:
            with self.assertRaisesRegex(AssertionError,'decision manifest'):v.build(ELF,READER)
        finally:v.BRANCHES[0x5949ff]=old
    def test_09_missing_local_callee(self):
        with altered('successful-empty-paths.json',lambda d:d['functions'].pop()):
            with self.assertRaisesRegex(AssertionError,'local entry count'):v.build(ELF,READER)
    def test_10_native_body_tamper(self):
        def change(d):d['spans'][0]['bytes']='90'*217
        with altered('native-runtime-boundaries.json',change):
            with self.assertRaisesRegex(AssertionError,'native boundary bytes'):v.build(ELF,READER)
    def test_11_allocator_aliases_are_defined_bodies(self):
        n=self.r['nativeRuntime'];self.assertTrue(n['definedInGivenElf']);self.assertEqual(n['newAliases'],['_Znam','_Znwm']);self.assertIn('free',n['deleteAliases']);self.assertIn('_ZdaPv',n['deleteAliases']);self.assertFalse(n['lowerAllocatorInternalsReconstructed'])
    def test_12_map_geometry_and_unknown_slots(self):
        for width,bytes_ in [(12,504),(20,500)]:
            x=v.empty_layout(width);self.assertEqual(x['mapRequestedBytes'],64);self.assertEqual(x['nodeRequestedBytes'],bytes_);self.assertEqual(x['locallyWrittenMapSlots'],[3]);self.assertEqual(x['locallyUnwrittenMapSlots'],[0,1,2,4,5,6,7]);self.assertEqual(x['nodeBytesLocallyInitialized'],0)
    def test_13_iterator_relations_and_zero_copy_count(self):
        for width in [12,20]:
            x=v.empty_layout(width);self.assertEqual(x['iteratorFacts']['current'],x['iteratorFacts']['first']);self.assertEqual(x['iteratorFacts']['mapPosition'],['map',24]);self.assertEqual(x['iteratorFacts']['last'],['node',x['nodeRequestedBytes']]);self.assertEqual(x['sourceEmptyCopyCount'],0)
    def test_14_nonempty_or_unproved_width_rejected(self):
        for width,count in [(12,1),(20,2),(0,0),(1,0),(8,0),(24,0)]:
            with self.subTest(width=width,count=count),self.assertRaises(AssertionError):v.empty_layout(width,count)
    def test_15_distinct_copy_requests_before_release(self):
        events=self.r['lifetimeEvents'];self.assertEqual(len(events),12)
        for off,width in [(0,12),(6,20)]:
            part=events[off:off+6];self.assertEqual([x['phase'] for x in part],[f'temporary{width}']*2+[f'held{width}']*2+[f'destroy-temporary{width}']*2);self.assertEqual([x['resourceKind'] for x in part],['map','node','map','node','node','map'])
    def test_16_reordered_normal_release_rejected(self):
        f=copy.deepcopy(self.functions);calls=f[0x591fde]['calls'];a=next(i for i,x in enumerate(calls) if x[1]==0x592a58);b=next(i for i,x in enumerate(calls) if x[1]==0x592aa2);calls[a],calls[b]=calls[b],calls[a]
        with self.assertRaisesRegex(AssertionError,'normal lifetime order'):v.lifetime_events(f)
    def test_17_hooks_not_equated_to_ignored_side_effects(self):
        n=self.r['nativeRuntime'];self.assertFalse(n['hookIdentityResolved']);self.assertFalse(n['gsSpecificHookProven']);self.assertFalse(n['globalContentsRead']);self.assertTrue(n['allocationHook']['canHaveSideEffects']);self.assertTrue(n['deletionHook']['canHaveSideEffects']);self.assertIn('pointer before release',n['deletionHook']['arguments'])
    def test_18_explicit_conditions_not_general_proof(self):
        self.assertEqual(len(self.r['requiredAssumptions']),4);self.assertFalse(self.r['scope']['genericAllInputEquivalence']);self.assertFalse(self.r['scope']['automaticGeneralDataflowEquivalenceClaimed']);self.assertFalse(self.r['heldState']['fullNpcPreservationProved'])
    def test_19_unwritten_root_prefix_and_source_stores(self):
        h=self.r['heldState'];self.assertEqual(h['boundedChildPrefix'],0x160);self.assertEqual(len(h['unwrittenRootOffsetsWithinPrefix']),176);self.assertEqual(h['unwrittenRootOffsetsWithinPrefix'],list(range(0xa8))+list(range(0xb8,0xc0)));self.assertFalse(h['nativeSizeofClaimed']);self.assertEqual([x['offset'] for x in h['finalDirectRootStores']],[0xa8,0xb0])
    def test_20_no_fake_adapter_or_completion(self):self.assertFalse(any(self.r['boundaries'].values()))
if __name__=='__main__':unittest.main(verbosity=2)
