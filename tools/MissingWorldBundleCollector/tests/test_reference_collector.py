import sys,unittest,json,tempfile,hashlib,zipfile,warnings
from pathlib import Path
sys.dont_write_bytecode=True
H=Path(__file__).resolve().parents[1];sys.path.insert(0,str(H))
from reference_collector import *
class Tests(unittest.TestCase):
 def setUp(self):self.catalog=json.loads((H/'missing-eight-scene-bundles.json').read_text())
 def fixture(self,root,name='vn.adnx.jx2/assets/aa/Android/scene.bundle',data=b'actual_fixture_payload'):
  p=root/name;p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes(data);return dict(path=name,bytes=len(data),sha256=sha(data),maps=[518])
 def test_exact_catalog_pin(self):self.assertEqual(sha((H/'missing-eight-scene-bundles.json').read_bytes()),'aa0d8bbcccf791bb2a5ea00f3c65b49f9fd72e14a9f91df2e4bf281bf9f7d25d')
 def test_min518_scene_and_shader(self):
  rows=select(self.catalog,[518]);self.assertEqual(len(rows),2);self.assertEqual(sum(r['bytes'] for r in rows),719817);self.assertEqual(len(partitions(rows)),1)
 def test_all8_dedup_12_and_42798307(self):
  rows=select(self.catalog,self.catalog['mapIds']);self.assertEqual(len(rows),12);self.assertEqual(sum(r['bytes'] for r in rows),42798307);self.assertEqual(len(partitions(rows)),2);self.assertTrue(all(g['budget']<=MAX_ZIP_BYTES for g in partitions(rows)))
 def test_shared_shader_audio_deduplicated(self):self.assertEqual(len(select(self.catalog,[515,516])),5)
 def test_scope_unknown_and_empty_reject(self):
  for scope in [[],[168],[518,999]]:
   with self.assertRaises(ValueError):select(self.catalog,scope)
 def test_unsafe_paths_reject(self):
  for path in ['../x','/x','a/../x','C:/x','a\\x']:
   c={'mapIds':[518],'files':[{'path':path,'maps':[518],'bytes':1,'sha256':'0'*64}]}
   with self.assertRaises(ValueError):select(c,[518])
 def test_missing(self):
  with tempfile.TemporaryDirectory() as t:self.assertEqual(source_check(t,select(self.catalog,[518])[0])['status'],'MISSING')
 def test_130_byte_lfs_pointer_not_payload(self):
  with tempfile.TemporaryDirectory() as t:
   root=Path(t);payload=POINTER+b'\noid sha256:'+b'0'*64+b'\nsize 24849\n';payload=payload.ljust(130,b'\n');self.assertEqual(len(payload),130);row=self.fixture(root,data=payload);self.assertEqual(source_check(root,row)['status'],'LFS_POINTER_NOT_PAYLOAD')
 def test_size_mismatch_before_full_hash(self):
  with tempfile.TemporaryDirectory() as t:
   root=Path(t);row=self.fixture(root);row['bytes']+=1;r=source_check(root,row);self.assertEqual(r['status'],'SIZE_MISMATCH');self.assertIsNone(r['actualSha256'])
 def test_same_size_wrong_version_hash(self):
  with tempfile.TemporaryDirectory() as t:
   root=Path(t);row=self.fixture(root);row['sha256']='0'*64;self.assertEqual(source_check(root,row)['status'],'SHA256_MISMATCH_DIFFERENT_VERSION_OR_CORRUPT')
 def test_symlink_reject(self):
  with tempfile.TemporaryDirectory() as t:
   root=Path(t);row=self.fixture(root);p=root/row['path'];target=root/'payload';p.rename(target);p.symlink_to(target);self.assertEqual(source_check(root,row)['status'],'REPARSE_POINT_REFUSED')
 def test_one_file_over_budget_reject(self):
  with self.assertRaises(ValueError):partitions([{'path':'oversize.bundle','bytes':MAX_ZIP_BYTES,'sha256':'0'*64}])
 def test_success_zip_roundtrip_sources_unchanged_and_output_unique(self):
  with tempfile.TemporaryDirectory() as t:
   base=Path(t);root=base/'source';root.mkdir();row=self.fixture(root);p=root/row['path'];before=(p.read_bytes(),p.stat().st_mtime_ns);out,result=write_fixture_archives(root,base,[row]);other,_=write_fixture_archives(root,base,[row]);self.assertNotEqual(out,other);self.assertEqual(result['status'],'ALL_SELECTED_PAYLOADS_VERIFIED_AND_ZIP_READBACK_PASSED');self.assertTrue(result['archives'][0]['everyEntryHashReadBack']);self.assertEqual(before,(p.read_bytes(),p.stat().st_mtime_ns))
 def test_output_inside_source_reject(self):
  with tempfile.TemporaryDirectory() as t:
   root=Path(t);row=self.fixture(root)
   with self.assertRaises(ValueError):write_fixture_archives(root,root,[row])
 def test_partial_and_missing_report_no_fake_zip(self):
  with tempfile.TemporaryDirectory() as t:
   root=Path(t)/'source';root.mkdir();row=self.fixture(root);missing=dict(row,path='missing.bundle');_,r=write_fixture_archives(root,Path(t),[row,missing]);self.assertEqual(r['status'],'PARTIAL_VERIFIED_PAYLOADS_COLLECTED');self.assertEqual([x['status'] for x in r['files']],['VERIFIED_PAYLOAD','MISSING']);_,r=write_fixture_archives(root,Path(t),[missing]);self.assertFalse(r['archives']);self.assertEqual(r['status'],'NO_VERIFIED_PAYLOADS_COLLECTED')
 def test_zip_readback_hash_rejects_same_size_change(self):
  with tempfile.TemporaryDirectory() as t:
   root=Path(t);row=self.fixture(root,data=b'GOOD');p=root/'bad.zip'
   with zipfile.ZipFile(p,'w') as z:z.writestr(row['path'],b'EVIL')
   with self.assertRaisesRegex(ValueError,'hash'):verify_zip(p,[row])
 def test_zip_extra_duplicate_entries_reject(self):
  with tempfile.TemporaryDirectory() as t:
   root=Path(t);row=self.fixture(root);p=root/'bad.zip'
   with warnings.catch_warnings():
    warnings.simplefilter('ignore')
    with zipfile.ZipFile(p,'w') as z:z.writestr(row['path'],b'x');z.writestr(row['path'],b'x')
   with self.assertRaisesRegex(ValueError,'entry_set'):verify_zip(p,[row])
 def test_all12_real_sizes_synthetic_payloads_two_zip_readbacks(self):
  with tempfile.TemporaryDirectory() as t:
   root=Path(t)/'source';root.mkdir();rows=[];before={}
   for original in select(self.catalog,self.catalog['mapIds']):
    row=dict(original);p=root/row['path'];p.parent.mkdir(parents=True,exist_ok=True);h=hashlib.sha256();block=(b'SYNTHETIC_TEST_NOT_ORIGINAL_BUNDLE_'*4096);remaining=row['bytes']
    with p.open('wb') as f:
     while remaining:
      chunk=block[:min(remaining,len(block))];f.write(chunk);h.update(chunk);remaining-=len(chunk)
    row['sha256']=h.hexdigest();rows.append(row);before[row['path']]=(p.stat().st_size,p.stat().st_mtime_ns)
   out,r=write_fixture_archives(root,Path(t),rows);self.assertEqual(len(r['archives']),2);self.assertEqual(sum(x['bytes'] for x in rows),42798307)
   for archive in r['archives']:self.assertLessEqual(archive['bytes'],MAX_ZIP_BYTES);self.assertTrue(archive['everyEntryHashReadBack'])
   for row in rows:
    p=root/row['path'];self.assertEqual(before[row['path']],(p.stat().st_size,p.stat().st_mtime_ns));self.assertEqual(source_check(root,row)['status'],'VERIFIED_PAYLOAD')
 def test_actual_zip_limit_enforced(self):
  with tempfile.TemporaryDirectory() as t:
   root=Path(t);row=self.fixture(root);p=root/'over.zip'
   with zipfile.ZipFile(p,'w') as z:z.write(root/row['path'],row['path'])
   with self.assertRaisesRegex(ValueError,'actual_zip_exceeds'):verify_zip(p,[row],1)
if __name__=='__main__':unittest.main(verbosity=2)
