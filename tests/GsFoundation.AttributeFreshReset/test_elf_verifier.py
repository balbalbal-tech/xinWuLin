import copy,hashlib,importlib.util,json,os,sys,tempfile,unittest
from pathlib import Path
from contextlib import contextmanager
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('fresh_reset',ROOT/'tools/gs_attribute_fresh_reset/verify_elf.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
ELF=Path(os.environ['GS_ELF']);READER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));CTOR=Path(os.environ.get('GS_ATTRIBUTE_CONSTRUCTOR_VERIFIER',ROOT/'tools/gs_attribute_construction/verify_elf.py'))
RUNTIME=ROOT/'runtime/gs-foundation/attribute-fresh-reset/static-tests';RUNTIME.mkdir(parents=True,exist_ok=True)
PATH=ROOT/'docs/gs-foundation/attribute-fresh-reset/evidence/fresh-paths.json'
@contextmanager
def altered(change):
    data=json.loads(PATH.read_text());change(data)
    with tempfile.TemporaryDirectory(dir=RUNTIME) as d:
        root=Path(d);p=root/'docs/gs-foundation/attribute-fresh-reset/evidence/fresh-paths.json';p.parent.mkdir(parents=True);p.write_text(json.dumps(data))
        oldroot,oldsha=v.ROOT,v.PATHS_SHA;v.ROOT=root;v.PATHS_SHA=hashlib.sha256(p.read_bytes()).hexdigest()
        try:yield
        finally:v.ROOT=oldroot;v.PATHS_SHA=oldsha

def row(d,site):return next(r for f in d['functions'] for r in f['path'] if r[0]==site)
def mutate_qword(off,value):
    def run(mem,provenance):
        for i in range(8):mem[off+i]=(value>>(8*i))&255;provenance[off+i]=-2
    return run
class Tests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.report=json.loads(v.build(ELF,READER,CTOR));cls.functions={f['entry']:f['path'] for f in json.loads(PATH.read_text())['functions']}
        cls.constructor=json.loads(v.load_module('test_constructor',CTOR).build(ELF,READER))
    def test_01_deterministic_frozen_contract(self):
        a=v.build(ELF,READER,CTOR);self.assertEqual(a,v.build(ELF,READER,CTOR));self.assertEqual(a,(ROOT/'docs/gs-foundation/attribute-fresh-reset/evidence/attribute-fresh-reset-contract.json').read_text())
    def test_02_wrong_elf(self):
        with tempfile.TemporaryDirectory(dir=RUNTIME) as d:
            p=Path(d)/'inert.bytes';p.write_bytes(b'not approved source')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,READER,CTOR)
    def test_03_artifact_pin(self):
        old=v.PATHS_SHA;v.PATHS_SHA='0'*64
        try:
            with self.assertRaisesRegex(AssertionError,'artifact pin'):v.build(ELF,READER,CTOR)
        finally:v.PATHS_SHA=old
    def test_04_instruction_bytes(self):
        with altered(lambda d:row(d,0xb17292).__setitem__(1,'909090909090')):
            with self.assertRaisesRegex(AssertionError,'source bytes'):v.build(ELF,READER,CTOR)
    def test_05_operand_annotation_not_trusted(self):
        with altered(lambda d:row(d,0xb1728b).__setitem__(2,'mov    rax,QWORD PTR [rax+0x18]')):
            with self.assertRaisesRegex(AssertionError,'operand annotation'):v.build(ELF,READER,CTOR)
    def test_06_missing_path_instruction(self):
        with altered(lambda d:next(f for f in d['functions'] if f['entry']==0x606ee2)['path'].pop(2)):
            with self.assertRaisesRegex(AssertionError,'fallthrough PC'):v.build(ELF,READER,CTOR)
    def test_07_missing_callee(self):
        with altered(lambda d:d['functions'].pop()):
            with self.assertRaises(AssertionError):v.build(ELF,READER,CTOR)
    def test_08_unknown_event_owner_stops(self):
        def mutation(mem,p):
            for i in range(0xa80,0xa88):del mem[i]
        with self.assertRaisesRegex(AssertionError,'unknown field read'):v.analyze_fresh(self.constructor,self.functions,mutation)
    def test_09_nonnull_event_owner_is_unsupported(self):
        with self.assertRaisesRegex(AssertionError,'branch left proved fresh path'):v.analyze_fresh(self.constructor,self.functions,mutate_qword(0xa80,1))
    def test_10_each_nonnull_tree_root_is_unsupported(self):
        for off in [0xbf8,0xb98,0xbc8,0x910,0xce8,0x7e0,0x810,0x840,0x870,0x940,0x970,0x9a0,0xa40,0x9e0,0xa10]:
            with self.subTest(offset=hex(off)),self.assertRaisesRegex(AssertionError,'branch left proved fresh path'):
                v.analyze_fresh(self.constructor,self.functions,mutate_qword(off,1))
    def test_11_each_nonempty_list_query_is_unsupported(self):
        # A tail.next changed from null makes the exact getter take its omitted nonempty return path.
        for off in [0xab8,0xae8,0xb78]:
            with self.subTest(offset=hex(off)),self.assertRaisesRegex(AssertionError,'branch left proved fresh path'):
                v.analyze_fresh(self.constructor,self.functions,mutate_qword(off,1))
    def test_12_nonself_ring_is_unsupported(self):
        with self.assertRaisesRegex(AssertionError,'branch left proved fresh path'):
            v.analyze_fresh(self.constructor,self.functions,mutate_qword(0x890,0))
    def test_13_all_unknown_bytes_preserve_observed_values(self):
        unknown=self.report['proof']['unknownOffsets']
        for seed in [0,1,17,127,254,255]:
            r=v.analyze_fresh(self.constructor,self.functions,seed_unknown=seed);facts={x['offset']:x['value'] for x in r['finalByteFacts']}
            self.assertTrue(all(facts[i]==(seed+i)%256 for i in unknown));self.assertFalse(r['unknownOffsets'])
            # Every actually read source byte still derives from a known constructor/reset store.
            self.assertTrue(all(-1 not in x['lastStores'] for x in r['reads']))
    def test_14_all_branches_have_prior_known_facts(self):
        p=self.report['proof'];self.assertEqual(len(p['branches']),29);self.assertEqual(len({x['site'] for x in p['branches']}),14)
        self.assertEqual(len(p['reads']),37);self.assertTrue(all(x['lastStores'] for x in p['reads']))
        self.assertEqual(next(x for x in p['calls'] if x['site']==0x606efb)['secondValue'],1)
    def test_15_owners_have_separate_preserved_provenance(self):
        p=self.report['proof'];event=next(x for x in p['reads'] if x['site']==0xb1728b)
        self.assertEqual(event['offset'],0xa80);self.assertEqual(event['value'],0);self.assertEqual(event['lastStores'],[0xb171df])
        for x in p['writes']:self.assertFalse(set(range(x['offset'],x['offset']+x['width']))&set(range(0xa80,0xa88)))
        self.assertFalse(any(x['offset']==0xa90 for x in p['writes']))
    def test_16_fill_overrides_and_exact_unknown_prefix(self):
        p=self.report['preservation'];self.assertEqual(p['resetUnknownBytesInPrefix'],223);self.assertEqual(len(p['uncontainedUnknownOffsets']),15)
        w=self.report['rootOrderedWrites'];self.assertEqual((w[0]['offset'],w[0]['width'],w[0]['value']),(0,0x7cc,0));self.assertEqual((w[1]['offset'],w[1]['width'],w[1]['value']),(0x2f8,4,10))
    def test_17_vector_leaves_are_proved_actual_noops(self):
        for entry in [0x4be634,0x61b6ba]:
            path=self.functions[entry];self.assertEqual(path[-1][2],'ret');self.assertFalse(any('call ' in x[2] for x in path))
            self.assertTrue(all('[rbp-' in x[2] or '[' not in x[2] for x in path))
    def test_18_no_destructor_factory_or_effect_calls(self):
        targets={x['target'] for x in self.report['proof']['calls']};self.assertFalse(targets & {0xb185a0,0x710bfe,0x4f2344,0xb1ea7c})
        self.assertTrue(all(bytes.fromhex(h)[0]==0xe8 for f in self.functions.values() for _,h,op in f if op.startswith('call')))
    def test_19_repeated_clear_uses_prior_reset_root_store(self):
        reads=[x for x in self.report['proof']['reads'] if x['offset']==0xb98]
        self.assertEqual(len(reads),2);self.assertEqual(reads[0]['lastStores'],[0x4fcc8f]);self.assertEqual(reads[1]['lastStores'],[0x4f5cdb])
    def test_20_same_children_and_no_broader_boundary_claim(self):
        self.assertEqual(len(self.report['sameChildInstances']),26);self.assertTrue(all(x['sameInstanceRequired'] for x in self.report['sameChildInstances']))
        self.assertFalse(any(self.report['boundaries'].values()));self.assertFalse(self.report['scope']['nativeSizeofClaimed'])
    def test_21_npc_attribute_before_character_reset(self):
        spans={x['site']:x['bytes'] for x in self.report['callerSpans']};self.assertEqual(spans[0x5a9999][-10:],'e837d50500');self.assertEqual(spans[0x5a99ab][-10:],'e823610500')
    def test_22_bad_query_fact_cannot_silently_clear(self):
        # Partial pointer facts are rejected rather than defaulted to zero.
        def mutation(mem,p):mem[0xaa0]=23
        with self.assertRaisesRegex(AssertionError,'partial pointer'):v.analyze_fresh(self.constructor,self.functions,mutation)
if __name__=='__main__':unittest.main(verbosity=2)
