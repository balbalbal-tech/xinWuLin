#!/usr/bin/env python3
import copy,importlib.util,json,os,sys,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('nodes_verifier',ROOT/'tools/gs_identity_registry_nodes/verify_elf.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
C=json.loads((ROOT/'docs/gs-foundation/identity-registry-nodes/evidence/node-contract.json').read_text())
class TestNodes(unittest.TestCase):
    def setUp(self):self.functions={x['start']:copy.deepcopy(x['instructions']) for x in C['functions']}
    def edit(self,pc,op):
        for rows in self.functions.values():
            for row in rows:
                if row[0]==pc:row[2]=op;return
        self.fail('instruction missing')
    def reject(self):
        with self.assertRaises(ValueError):v.prove_local(self.functions)
    def test_01_actual_elf(self):self.assertEqual(v.build(Path(os.environ['GS_ELF']),Path(os.environ.get('GS_DEPENDENCY_ROOT',ROOT))),C)
    def test_02_dependency_hashes(self):self.assertEqual(v.verify_dependencies(Path(os.environ.get('GS_DEPENDENCY_ROOT',ROOT))),47)
    def test_03_full_normal_closure(self):self.assertEqual(v.prove_local(self.functions),C['localProof'])
    def test_04_source_unknown_prefix(self):self.assertEqual(C['localProof']['sourceUnknownRange'],[0,32]);self.assertEqual(C['localProof']['copyOffset'],32);self.assertEqual(C['localProof']['copyWidth'],8)
    def test_05_fixed_count_one_and40(self):self.assertEqual(C['localProof']['allocatorCount'],1);self.assertEqual(C['localProof']['allocationBytes'],40)
    def test_06_normal_release_order(self):self.assertEqual([x[1] for x in C['localProof']['release']['expandedCalls'] if x[0]==0x4d6d7e],[0x4d6da7,0x4d6db6,0x4d6de3,0x4d6df6])
    def test_07_no_native_unwind_claim(self):self.assertFalse(C['localProof']['nativeUnwindImplemented']);self.assertFalse(C['originalNativeOrLuaExecution'])
    def test_08_rebalance_real_import_then_count(self):self.assertEqual(C['rebalance']['got'],0x1e8eed0);self.assertFalse(C['rebalance']['bodyProvided']);self.assertEqual(C['rebalance']['countIncrementStoreAfterReturn'],0x4d79b1)
    def test_09_query_contract_does_not_fake_linked_tree(self):self.assertEqual(C['queryContract']['unsignedLessComparator'],0x45d3a8);self.assertFalse(C['queryContract']['implementedInThisSlice']);self.assertFalse(C['localProof']['nonemptyLinkStateEstablished'])
    def test_10_mapped_value_layer_distinct_from_node_reuse(self):self.assertEqual(C['mappedValueStore']['nodeOffset'],36);self.assertEqual(C['mappedValueStore']['width'],4);self.assertFalse(C['mappedValueStore']['registryPublicationEstablished']);self.assertIn('still overwrites mapped index',C['repeatedKeyLayers'])
    def test_11_reject_count_change(self):self.edit(0x4d86b9,'mov esi,0x2');self.reject()
    def test_12_reject_capacity_change(self):self.edit(0x4d876a,'movabs rax,0x0');self.reject()
    def test_13_reject_size_arithmetic_change(self):self.edit(0x4d8753,'shl rax,0x2');self.reject()
    def test_14_reject_pair_offset_change(self):self.edit(0x4d84a9,'lea rbx,[rax+0x18]');self.reject()
    def test_15_reject_copy_width_change(self):self.edit(0x4d86fc,'mov DWORD PTR [rax],edx');self.reject()
    def test_16_reject_leaf_host_callback(self):self.edit(0x4d85f0,'call 4d78f0');self.reject()
    def test_17_reject_leaf_external_write(self):self.edit(0x4d85ec,'mov DWORD PTR [rdi],eax');self.reject()
    def test_18_reject_unclosed_constructor_callee(self):self.edit(0x4d849c,'call 4d6656');self.reject()
    def test_19_reject_missing_return(self):self.functions[0x4d86c8]=[r for r in self.functions[0x4d86c8] if r[0]!=0x4d8700];self.reject()
    def test_20_reject_unknown_branch(self):self.edit(0x4d86dc,'je 4d86ff');self.reject()

if __name__=='__main__':unittest.main(verbosity=2)
