import importlib.util,os,tempfile,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('connections_verifier',ROOT/'tools/gs_connections/verify_elf.py')
v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
if not os.environ.get('GS_ELF'):raise RuntimeError('GS_ELF must identify the approved local ELF data file')
ELF=Path(os.environ['GS_ELF']);PARSER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
class EvidenceTests(unittest.TestCase):
 def test_deterministic_artifacts(self):
  a=v.build(ELF,PARSER);self.assertEqual(a,v.build(ELF,PARSER))
  self.assertEqual(a[0],(ROOT/'server/GS/Connections/Recovered_LinkEvidence.g.cs').read_text())
  self.assertEqual(a[1],(ROOT/'docs/gs-foundation/connections/evidence/connection-evidence.json').read_text())
 def test_wrong_elf(self):
  with tempfile.TemporaryDirectory(dir=ROOT) as d:
   p=Path(d)/'inert.bytes';p.write_bytes(b'not an ELF')
   with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,PARSER)
 def test_noop_bytes_are_checked(self):
  old=v.CHECKS[0x4862f2];v.CHECKS[0x4862f2]='90'
  try:
   with self.assertRaisesRegex(ValueError,'instruction mismatch'):v.build(ELF,PARSER)
  finally:v.CHECKS[0x4862f2]=old
 def test_cleanup_target_is_checked(self):
  old=v.CALLS[0x486326];v.CALLS[0x486326]=0
  try:
   with self.assertRaisesRegex(ValueError,'call mismatch'):v.build(ELF,PARSER)
  finally:v.CALLS[0x486326]=old
 def test_diagnostic_label_is_checked(self):
  old=v.LABELS[4];v.LABELS[4]='invented-original-enum'
  try:
   with self.assertRaisesRegex(ValueError,'diagnostic state label mismatch'):v.build(ELF,PARSER)
  finally:v.LABELS[4]=old
if __name__=='__main__':unittest.main(verbosity=2)
