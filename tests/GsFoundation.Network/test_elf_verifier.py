"""Tests only our static extractor; the original ELF is always treated as bytes."""
import importlib.util
import json
import os
from pathlib import Path
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('verify_elf',ROOT/'tools/gs_network/verify_elf.py')
verifier=importlib.util.module_from_spec(spec);spec.loader.exec_module(verifier)
if not os.environ.get('GS_ELF'):
    raise RuntimeError('Set GS_ELF to the approved local GS ELF data file before testing')
ELF=Path(os.environ['GS_ELF'])
EVIDENCE=Path(os.environ.get('GS_EVIDENCE',ROOT/'docs/gs-static-recovery/evidence'))
NAMES=('network-opcodes-framing.json','network-dispatch-table.json','network-session-state-table.json')

class StaticVerifierTests(unittest.TestCase):
    def test_reproducible_artifacts(self):
        first=verifier.build(ELF,EVIDENCE)
        self.assertEqual(first,verifier.build(ELF,EVIDENCE))
        self.assertEqual(first[0],(ROOT/'server/GS/Network/Recovered_ProtocolCatalog.g.cs').read_text())
        self.assertEqual(first[1],(ROOT/'docs/gs-foundation/network/evidence/elf-verification.json').read_text())
    def test_wrong_elf_hash_rejected(self):
        with tempfile.TemporaryDirectory(dir=ROOT) as directory:
            path=Path(directory)/'not-executable.bytes';path.write_bytes(b'not the approved ELF')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA-256'):verifier.build(path,EVIDENCE)
    def test_tampered_frame_evidence_rejected(self):
        self.tamper(NAMES[0],lambda rows:rows[0].update(framing_size=999),'length disagreement')
    def test_tampered_handler_evidence_rejected(self):
        self.tamper(NAMES[1],lambda rows:rows[0].update(address=0),'handler evidence disagreement')
    def test_tampered_session_evidence_rejected(self):
        self.tamper(NAMES[2],lambda doc:doc['entries'][0].update(target='0x0'),'session branch table mismatch')
    def tamper(self,name,mutate,message):
        with tempfile.TemporaryDirectory(dir=ROOT) as directory:
            output=Path(directory)
            for filename in NAMES:
                doc=json.loads((EVIDENCE/filename).read_text())
                if filename==name:mutate(doc)
                (output/filename).write_text(json.dumps(doc))
            with self.assertRaisesRegex(ValueError,message):verifier.build(ELF,output)

if __name__=='__main__':unittest.main(verbosity=2)
