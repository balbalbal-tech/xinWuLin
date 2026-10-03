#!/usr/bin/env python3
import copy
import importlib.util
import json
import os
from pathlib import Path
import sys
import tempfile
import unittest
sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[2]
DEP = Path(os.environ.get('GS_DEPENDENCY_ROOT', ROOT))
spec = importlib.util.spec_from_file_location('ef8_storage_check', ROOT/'tools/gs_ef8_managed_storage/verify_dependencies.py')
v = importlib.util.module_from_spec(spec); spec.loader.exec_module(v)

class Checks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.contract, cls.manifest = v.verify_dependencies(ROOT, DEP)
        cls.observed = json.loads((ROOT/'docs/gs-foundation/ef8-managed-storage/evidence/managed-observations.json').read_text())
    def rejected(self, change):
        x=copy.deepcopy(self.observed); change(x)
        with self.assertRaises((ValueError, KeyError, TypeError)): v.verify_observations(self.contract,x)
    def test_published_pins(self): self.assertEqual(len(self.manifest['publishedDependencies']),7)
    def test_each_dependency_mutation_rejected(self):
        with tempfile.TemporaryDirectory() as d:
            out=Path(d)
            for item in self.manifest['publishedDependencies']:
                p=out/item['path']; p.parent.mkdir(parents=True,exist_ok=True); p.write_bytes((DEP/item['path']).read_bytes())
            for item in self.manifest['publishedDependencies']:
                p=out/item['path']; old=p.read_bytes(); p.write_bytes(old+b'\n')
                with self.assertRaisesRegex(ValueError,'dependency mismatch'): v.verify_dependencies(ROOT,out)
                p.write_bytes(old)
    def test_observed_success_matches_source(self): self.assertEqual(v.verify_observations(self.contract,self.observed)['retainedLogicalBytes'],1132)
    def test_order(self): self.rejected(lambda x:x['events'].__setitem__(slice(4,6),list(reversed(x['events'][4:6]))))
    def test_alias_copy(self): self.rejected(lambda x:x['events'][2].__setitem__('ordinal',1))
    def test_size(self): self.rejected(lambda x:x['events'][1].__setitem__('bytes',512))
    def test_late_stores(self): self.rejected(lambda x:x['events'].__setitem__(slice(10,14),x['events'][12:14]+x['events'][10:12]))
    def test_unknown_count(self): self.rejected(lambda x:x.__setitem__('scalarUnknown',0))
    def test_unwritten_zero_fill(self): self.rejected(lambda x:x['scalarKnownOffsets'].append(0))
    def test_pointer_kind_relation(self): self.rejected(lambda x:x['headers'][0].__setitem__('mapPosition',0))
    def test_unknown_map_slots(self): self.rejected(lambda x:x['headers'][0].__setitem__('knownMapSlots',list(range(8))))
    def test_unknown_payload(self): self.rejected(lambda x:x['headers'][1].__setitem__('knownPayloadBytes',500))
    def test_wrong_header_entry(self): self.rejected(lambda x:x['headers'][0].__setitem__('headerEntry',0x59280a))
    def test_budget_conflation(self): self.rejected(lambda x:x['counters'].__setitem__('PeakLiveLogicalBytes',2264))
    def test_wrong_authority(self): self.rejected(lambda x:x.__setitem__('authority','original native allocator equivalent'))
    def test_new_disposal_not_normal_constructor(self): self.rejected(lambda x:x['events'].append(dict(action='NewOwnerDisposal')))
    def test_boundaries_remain_explicit(self):
        r=self.manifest['representation']
        for key in ['nativeHooksExecuted','nativeAllocatorEquivalence','nativeUnwindEquivalent','rawNativePointerNumbers','fullNpcPreservationProved','npcReady','poolReady','runtimeBound','logicalBudgetsIncludeClrOverhead']: self.assertIs(r[key],False)
    def test_actual_source_root_stores(self):
        c=json.loads((DEP/'docs/gs-foundation/ef8-allocation-contract/evidence/successful-empty-paths.json').read_text())
        p=next(x['path'] for x in c['functions'] if x['entry']==0x58af20)
        self.assertIn([0x58afee,'48c780a800000000000000','mov    QWORD PTR [rax+0xa8],0x0'],p)
        self.assertIn([0x58b000,'48c780b000000000000000','mov    QWORD PTR [rax+0xb0],0x0'],p)
if __name__=='__main__': unittest.main(verbosity=2)
