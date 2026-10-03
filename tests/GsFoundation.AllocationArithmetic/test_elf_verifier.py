import importlib.util,json,os,sys,tempfile,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];s=importlib.util.spec_from_file_location('v',ROOT/'tools/gs_allocation_arithmetic/verify_elf.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
ELF=Path(os.environ['GS_ELF']);READER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));RUNTIME=ROOT/'runtime/gs-foundation/allocation-arithmetic/static-tests';RUNTIME.mkdir(parents=True,exist_ok=True)
class Tests(unittest.TestCase):
    def test_frozen_determinism(self):
        a=v.build(ELF,READER);self.assertEqual(a,v.build(ELF,READER));self.assertEqual(a,(ROOT/'docs/gs-foundation/allocation-arithmetic/evidence/allocation-arithmetic-contract.json').read_text())
    def test_wrong_elf(self):
        with tempfile.TemporaryDirectory(dir=RUNTIME)as d:
            p=Path(d)/'inert';p.write_bytes(b'wrong')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,READER)
    def test_whole_body_tamper(self):
        old=v.FUNCTION_HEX;v.FUNCTION_HEX='90'*41
        try:
            with self.assertRaisesRegex(AssertionError,'complete helper bytes'):v.build(ELF,READER)
        finally:v.FUNCTION_HEX=old
    def test_operand_text_tamper(self):
        doc=json.loads((ROOT/'docs/gs-foundation/allocation-arithmetic/evidence/function.json').read_text());next(x for x in doc['instructions'] if x[0]==0x591c09)[2]='jg     591c1b'
        with tempfile.TemporaryDirectory(dir=RUNTIME)as d:
            p=Path(d)/'docs/gs-foundation/allocation-arithmetic/evidence/function.json';p.parent.mkdir(parents=True);p.write_text(json.dumps(doc));old=v.ROOT;v.ROOT=Path(d)
            try:
                with self.assertRaisesRegex(AssertionError,'operand evidence'):v.build(ELF,READER)
            finally:v.ROOT=old
    def test_exact_width_and_zero_boundary(self):
        r=json.loads(v.build(ELF,READER));self.assertEqual(r['argumentWidthBits'],64);self.assertEqual(r['threshold'],511);self.assertEqual(r['smallBranchNumerator'],512);self.assertIn('#DE',r['zeroSourceBehavior']);self.assertIn('NEW',r['managedZeroBehavior'])
    def test_no_allocation_or_name_fabrication(self):
        r=json.loads(v.build(ELF,READER));self.assertEqual(r['exactEntrySymbols'],[]);self.assertFalse(any(r['sourceEffects'].values()));self.assertFalse(any(r['boundaries'].values()))
if __name__=='__main__':unittest.main(verbosity=2)
