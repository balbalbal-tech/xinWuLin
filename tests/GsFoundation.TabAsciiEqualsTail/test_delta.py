#!/usr/bin/env python3
"""Exact single-source delta / historical boundary checks, not a libc emulator."""
import hashlib,importlib.util,json,os,re,tempfile,unittest,sys
from pathlib import Path, PurePosixPath
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/tab-ascii-equals-tail/evidence'
spec=importlib.util.spec_from_file_location('prepare',ROOT/'tools/gs_tab_ascii_equals_tail/prepare_dependencies.py');p=importlib.util.module_from_spec(spec);spec.loader.exec_module(p)
BEFORE=(E/'KTabFile.before.cs.txt').read_bytes();AFTER=(ROOT/p.CHANGED).read_bytes()
def old_bytes(b):
 text=b.decode();text,n=re.subn(r'    // BEGIN NEW ASCII digits-equals-tail compatibility entry\.\n.*?    // END NEW ASCII digits-equals-tail compatibility entry\.\n\n','',text,flags=re.S)
 if n!=1:raise ValueError('Exactly one additive method')
 text,n=re.subn(r'\n// BEGIN NEW ASCII digits-equals-tail result types\.\n.*?// END NEW ASCII digits-equals-tail result types\.\n','',text,flags=re.S)
 if n!=1:raise ValueError('Exactly one additive result group')
 return text.encode()
def delivery_manifest_path(root):
 # Installed repository path is authoritative. Sparse delivery staging keeps the
 # same manifest at its root until the parent installs it under docs.
 installed=root/'docs/gs-foundation/tab-ascii-equals-tail/FILES.sha256'
 return installed if installed.is_file() else root/'FILES.sha256'
def validate_delivery_manifest(root,text):
 rows={}
 for line in text.splitlines():
  match=re.fullmatch(r'([0-9a-f]{64})  ([^\r\n]+)',line)
  if match is None:raise ValueError('Malformed delivery manifest entry')
  digest,name=match.groups();path=PurePosixPath(name)
  if path.is_absolute() or str(path)!=name or any(x in ('','.','..')for x in name.split('/')) or '\\' in name:
   raise ValueError('Noncanonical delivery path')
  if name in rows:raise ValueError('Duplicate delivery path')
  rows[name]=digest
 production=[name for name in rows if name.startswith('server/')]
 if production!=[p.CHANGED]:raise ValueError('Delivery must contain exactly the approved KTab production payload')
 for name,digest in rows.items():
  # Existing unrelated repository files are outside this delivery. Only the
  # explicit manifest-selected files must match their frozen payload hashes.
  q=root/name
  if not q.is_file() or hashlib.sha256(q.read_bytes()).hexdigest()!=digest:
   raise ValueError('Delivery payload hash mismatch '+name)
 return rows
class Tests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):cls.root=Path(os.environ['GS_DEPENDENCY_ROOT']);cls.rows=p.collect(cls.root)
 def test_exact_old_public_source_bytes(self):self.assertEqual(old_bytes(AFTER),BEFORE)
 def test_before_identity(self):self.assertEqual(hashlib.sha256(BEFORE).hexdigest(),'10d452271091e10eb580d31321f4a938656bb056b132ba6d028a3d6999a26d4d')
 def test_single_allowed_delta(self):self.assertEqual(len(json.loads((E/'shared-delta.json').read_text())['changes']),1)
 def test_baseline_count(self):self.assertEqual(len(self.rows),30)
 def test_no_old_method_refactor(self):
  changed=AFTER.replace(b'public Recovered_IntegerResult Recovered_GetInteger(',b'public Recovered_IntegerResult ChangedInteger(')
  self.assertNotEqual(old_bytes(changed),BEFORE)
 def test_missing_marker_rejected(self):
  with self.assertRaises(ValueError):old_bytes(AFTER.replace(b'// END NEW ASCII digits-equals-tail compatibility entry.',b'// lost marker'))
 def check_extra(self,path):
  with tempfile.TemporaryDirectory()as tmp:
   root=Path(tmp)
   for name,before,after in self.rows:
    q=root/name;q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(after)
   q=root/path;q.write_bytes(q.read_bytes()+b'\n')
   with self.assertRaises(ValueError):p.collect(root)
 def test_ini_change_refused(self):self.check_extra('server/GS/Configuration/KIniFile.cs')
 def test_parser_change_refused(self):self.check_extra('server/GS/Configuration/Recovered_ByteContract.cs')
 def test_template_importer_change_refused(self):self.check_extra('server/GS/NpcTemplateQuery/New_NpcTemplateQueryFragment.cs')
 def test_general_change_refused(self):self.check_extra('server/GS/MomentumGeneral/Recovered_MomentumGeneral.cs')
 def test_general_old_test_change_refused(self):self.check_extra('tests/GsFoundation.MomentumGeneral/Program.cs')
 def test_general_historical_manifest_still_strict(self):
  manifest=(E/'historical-momentum-general-delivery-whitelist.json').read_text();self.assertIn('10d452271091e10eb580d31321f4a938656bb056b132ba6d028a3d6999a26d4d',manifest);self.assertNotIn(hashlib.sha256(AFTER).hexdigest(),manifest)
 def test_old_test_change_refused(self):self.check_extra('tests/GsFoundation.TabIntegerGetter/Program.cs')
 def manifest(self):return delivery_manifest_path(ROOT).read_text()
 def test_no_other_production_payload(self):
  rows=validate_delivery_manifest(ROOT,self.manifest())
  self.assertEqual([name for name in rows if name.startswith('server/')],[p.CHANGED])
 def test_manifest_extra_production_path_rejected(self):
  # A real, hash-correct dependency is still forbidden in this delivery.
  name='server/GS/Configuration/KIniFile.cs';data=(self.root/name).read_bytes()
  changed=self.manifest()+hashlib.sha256(data).hexdigest()+'  '+name+'\n'
  with self.assertRaisesRegex(ValueError,'exactly the approved KTab'):validate_delivery_manifest(ROOT,changed)
 def test_manifest_missing_production_path_rejected(self):
  changed='\n'.join(line for line in self.manifest().splitlines()if not line.endswith('  '+p.CHANGED))+'\n'
  with self.assertRaisesRegex(ValueError,'exactly the approved KTab'):validate_delivery_manifest(ROOT,changed)
 def test_manifest_duplicate_path_rejected(self):
  with self.assertRaisesRegex(ValueError,'Duplicate'):validate_delivery_manifest(ROOT,self.manifest()+self.manifest().splitlines()[0]+'\n')
 def test_manifest_tampered_hash_rejected(self):
  changed=self.manifest().replace(hashlib.sha256(AFTER).hexdigest(),'0'*64)
  with self.assertRaisesRegex(ValueError,'hash mismatch'):validate_delivery_manifest(ROOT,changed)
 def test_manifest_noncanonical_paths_rejected(self):
  for path in ['server/../extra.cs','/server/extra.cs','server//extra.cs','server/./extra.cs','server\\extra.cs']:
   with self.subTest(path=path),self.assertRaisesRegex(ValueError,'Noncanonical'):
    validate_delivery_manifest(ROOT,self.manifest()+'0'*64+'  '+path+'\n')
 def test_manifest_malformed_line_rejected(self):
  with self.assertRaisesRegex(ValueError,'Malformed'):validate_delivery_manifest(ROOT,self.manifest()+'not a manifest entry\n')
 def test_manifest_does_not_enumerate_checkout(self):
  # Unrelated checkout files are permitted; a listed changed source is not.
  with tempfile.TemporaryDirectory()as tmp:
   root=Path(tmp);q=root/p.CHANGED;q.parent.mkdir(parents=True);q.write_bytes(AFTER)
   other=root/'server/ExistingUnrelated.cs';other.write_bytes(b'// Existing repository source\n')
   text=hashlib.sha256(AFTER).hexdigest()+'  '+p.CHANGED+'\n'
   self.assertEqual(list(validate_delivery_manifest(root,text)),[p.CHANGED])
   with self.assertRaisesRegex(ValueError,'exactly the approved KTab'):
    validate_delivery_manifest(root,text+hashlib.sha256(other.read_bytes()).hexdigest()+'  server/ExistingUnrelated.cs\n')
 def test_result_provenance_shape(self):
  self.assertIn(b'public readonly record struct New_TabReferenceIntegerResult(int CellStatus, int Value, New_TabIntegerReferenceRoute Route);',AFTER)
  self.assertIn(b'ExistingStrictGetter, NewAsciiDigitEqualsTail',AFTER)
 def test_policy_remains_new(self):
  x=json.loads((E/'policy-contract.json').read_text());self.assertFalse(x['originalLibcIdentified']);self.assertFalse(x['originalOverflowRecovered']);self.assertFalse(x['twelveColumnImporterAdded'])
 def test_verified_shared_dependencies(self):
  m={x['path']:x['sha256']for x in json.loads((E/'baseline-files.json').read_text())['files']}
  self.assertEqual(m['server/GS/Configuration/KIniFile.cs'],'247aa751d87165264a44c9ae6f6c70c73dd074a9e849c95b82577a694d10dbd6')
  self.assertEqual(m['server/GS/Configuration/Recovered_ByteContract.cs'],'16a1ac4e7cc88f8f8a7c4aa0cd19ee96337f0bc8a2e6e4998b5bebfd1dc5b3b0')
if __name__=='__main__':unittest.main(verbosity=2)
