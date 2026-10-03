import importlib.util,os,tempfile,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('transport_verifier',ROOT/'tools/gs_transport/verify_elf.py');v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
if not os.environ.get('GS_ELF'):raise RuntimeError('Set GS_ELF to the approved local ELF data file')
ELF=Path(os.environ['GS_ELF']);PARSER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
class EvidenceTests(unittest.TestCase):
 def test_deterministic_report(self):
  report=v.build(ELF,PARSER);self.assertEqual(report,v.build(ELF,PARSER));self.assertEqual(report,(ROOT/'docs/gs-foundation/transport/evidence/transport-evidence.json').read_text())
 def test_wrong_input_hash(self):
  with tempfile.TemporaryDirectory(dir=ROOT) as d:
   p=Path(d)/'inert.bytes';p.write_bytes(b'not the approved ELF')
   with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,PARSER)
 def mutate(self,table,key,value,pattern):
  old=table[key];table[key]=value
  try:
   with self.assertRaisesRegex(ValueError,pattern):v.build(ELF,PARSER)
  finally:table[key]=old
 def test_receive_vtable_target(self):self.mutate(v.SLOTS[0x1c20780],0x38,0,'vtable slot mismatch')
 def test_header_width_bytes(self):self.mutate(v.CHECKS,0x4aa2a0,'90','instruction mismatch')
 def test_parser_recv_call(self):self.mutate(v.CALLS,0x4aaece,0,'call mismatch')
 def test_callback_binding(self):self.mutate(v.GOTS,0x1e8e3f8,'invented_decoder','GOT binding mismatch')
 def test_needed_libraries(self):
  old=v.NEEDED;v.NEEDED=[]
  try:
   with self.assertRaisesRegex(ValueError,'DT_NEEDED changed'):v.build(ELF,PARSER)
  finally:v.NEEDED=old
if __name__=='__main__':unittest.main(verbosity=2)
