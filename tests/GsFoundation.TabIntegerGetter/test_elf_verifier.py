#!/usr/bin/env python3
import copy,importlib.util,json,os,sys,tempfile,unittest
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('tab_verify',ROOT/'tools/gs_tab_integer_getter/verify_elf.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
class GetterContract(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.elf=Path(os.environ['GS_ELF']);cls.dep=Path(os.environ['GS_DEPENDENCY_ROOT']);cls.e,cls.f=v.load(cls.elf,cls.dep)
    def bad(self,pc,op):
        f=copy.deepcopy(self.f)
        for rows in f.values():
            for row in rows:
                if row[0]==pc:row[2]=op
        with self.assertRaises(ValueError):v.prove(f)
    def test_01_complete_contract(self):self.assertEqual(v.build(self.elf,self.dep),json.loads((v.E/'getter-contract.json').read_text()))
    def test_02_row_subtract_is_dword(self):self.bad(0xf5b002,'lea rbx,[rax-0x1]')
    def test_03_column_subtract_is_dword(self):self.bad(0xf5affc,'lea rsi,[rax-0x1]')
    def test_04_exact_raw_reader(self):self.bad(0xf5b01d,'call f5add4')
    def test_05_exact_buffer_capacity(self):self.bad(0xf5b00d,'mov r8d,0x1f')
    def test_06_only_status_one_parses(self):self.bad(0xf5b025,'cmp DWORD PTR [rbp-0x14],0x0')
    def test_07_empty_default_branch(self):self.bad(0xf5b029,'je f5b03f')
    def test_08_integer_parser_call(self):self.bad(0xf5b032,'call 44b008')
    def test_09_source_output_parsed_store(self):self.bad(0xf5b03b,'mov WORD PTR [rdx],ax')
    def test_10_caller_default_not_zero(self):self.bad(0xf5b043,'mov edx,0x0')
    def test_11_default_output_store(self):self.bad(0xf5b046,'mov BYTE PTR [rax],dl')
    def test_12_return_original_status(self):self.bad(0xf5b048,'mov eax,0x1')
    def test_13_signed_row_upper_bound(self):self.bad(0xf5b714,'jbe f5b72e')
    def test_14_signed_column_upper_bound(self):self.bad(0xf5b720,'jbe f5b72e')
    def test_15_negative_row_reject(self):self.bad(0xf5b726,'jns f5b72e')
    def test_16_empty_has_negative_status(self):self.bad(0xf5b786,'mov eax,0x0')
    def test_17_out_of_range_does_not_zero_buffer(self):self.bad(0xf5b72e,'mov BYTE PTR [rax],0x0')
    def test_18_32bytes_copies_then_terminates(self):self.bad(0xf5b7e0,'sub eax,0x0')
    def test_19_nonempty_status_is_one(self):self.bad(0xf5b7ec,'mov eax,0xffffffff')
    def test_20_public_string_uses_same_raw_reader(self):self.bad(0xf5ae1e,'call f5afd8')
    def test_21_no_native_output_on_new_refusal(self):
        p=v.build(self.elf,self.dep);self.assertIn('no native getter return/output claim',p['managedDomain']);self.assertTrue(p['iniSourceUnchanged']);self.assertTrue(p['sharedParserUnchanged'])
    def test_22_int_min_wrap_equivalence(self):
        for height in [0,1,2,1000000]:
            for index in [-2147483648,-2147483647,-1,0,1,2,1000000,1000001,2147483647]:
                raw=((index-1+2147483648)&0xffffffff)-2147483648
                self.assertEqual(0<=raw<height,1<=index<=height)
    def test_23_buffer_logical_prefix_cases(self):
        for length in range(0,97):
            source=bytes((i%127+1)for i in range(length));buffer=[None]*32
            if length==0:buffer[0]=0;status=-1
            else:
                n=min(length,32);buffer[:n]=source[:n];buffer[min(length,31)]=0;status=1
            if status==1:self.assertEqual(bytes(buffer[:buffer.index(0)]),source[:31])
            else:self.assertEqual(buffer[1:],[None]*31)
    def test_24_reject_unapproved_ini_change(self):
        p=importlib.util.spec_from_file_location('prep',ROOT/'tools/gs_tab_integer_getter/prepare_dependencies.py');m=importlib.util.module_from_spec(p);p.loader.exec_module(m)
        with tempfile.TemporaryDirectory(dir=ROOT/'runtime/gs-foundation/tab-integer-getter')as d:
            root=Path(d)
            for path,before,after in m.collect(self.dep):f=root/path;f.parent.mkdir(parents=True,exist_ok=True);f.write_bytes(after)
            f=root/'server/GS/Configuration/KIniFile.cs';f.write_bytes(f.read_bytes()+b'\n')
            with self.assertRaisesRegex(ValueError,'second-file'):m.collect(root)
if __name__=='__main__':unittest.main(verbosity=2)
