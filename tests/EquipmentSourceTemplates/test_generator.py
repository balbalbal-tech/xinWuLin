import copy,hashlib,importlib.util,json,pathlib,tempfile,unittest
R=pathlib.Path(__file__).resolve().parents[2];s=importlib.util.spec_from_file_location('g',R/'scripts/generate_weapon_source_templates.py');g=importlib.util.module_from_spec(s);s.loader.exec_module(g)
class Tests(unittest.TestCase):
 def setUp(self):self.raw=(R/g.CONFIG).read_bytes();self.source=(R/g.SOURCE).read_bytes();self.doc=json.loads(self.raw)
 def test_fresh_generated_output(self):g.update(R,True);self.assertEqual(g.render(self.raw,self.source),g.render(self.raw,self.source))
 def test_original_rows_not_handwritten_stats(self):
  d,rows=g.load(self.raw,self.source);self.assertEqual(len(rows),11)
  self.assertEqual({r['unityType']:r['sourceLine'] for r in rows if r['unityType'] in (1005,1009,1001,1010,1006)},{1005:27,1009:68,1001:98,1010:140,1006:154})
  self.assertEqual({r['previewOrdinal'] for r in rows if r['previewOrdinal'] is not None},set(range(9)))
 def test_wrong_bytes_rejected(self):
  with self.assertRaisesRegex(ValueError,'source_sha'):g.render(self.raw,self.source+b'\n')
 def test_config_mapping_duplicate_and_invalid(self):
  mutations=[lambda d:d.update(schemaVersion=True),lambda d:d.update(extra=1),lambda d:d['entries'].append(copy.deepcopy(d['entries'][0])),lambda d:d['entries'][1].update(previewOrdinal=0),lambda d:d['entries'][0].update(previewOrdinal=True),lambda d:d['entries'][0].update(genre=1),lambda d:d['entries'][0].update(particular=2147483647),lambda d:d['entries'][0].update(physical=123),lambda d:d['entries'][0].update(unityType=True)]
  for mutate in mutations:
   d=copy.deepcopy(self.doc);mutate(d)
   with self.assertRaises(ValueError):g.render(json.dumps(d).encode(),self.source)
 def test_duplicate_json_key(self):
  with self.assertRaisesRegex(ValueError,'duplicate_json_key'):g.render(self.raw.replace(b'"schemaVersion": 1',b'"schemaVersion": 2, "schemaVersion": 1'),self.source)
 def test_duplicate_original_identity(self):
  source=self.source+b'\n'+self.source.splitlines()[26]+b'\n';d=copy.deepcopy(self.doc);d['sourceSha256']=hashlib.sha256(source).hexdigest()
  with self.assertRaisesRegex(ValueError,'duplicate_source_identity'):g.render(json.dumps(d).encode(),source)
 def test_range_encoding_inclusive_and_rejected(self):
  self.assertEqual(g.pair('20;40'),(40<<16)+20);self.assertEqual(g.pair('0;29700'),29700<<16);self.assertEqual(g.pair(''),0)
  for cell in ['-1;3','1;29701','29701;1','1;32768','1;2;3','1;x',' 1;3','65536;65536']:
   with self.assertRaises(ValueError):g.pair(cell)
 def test_original_single_and_reversed_pair_semantics(self):
  self.assertEqual(g.pair('5'),5);self.assertEqual(g.pair('40;20'),(20<<16)+40);self.assertEqual(g.pair('29700;29700'),(29700<<16)+29700)
 def test_valid_sha_invalid_gbk_rejected(self):
  source=self.source+b'\x81';d=copy.deepcopy(self.doc);d['sourceSha256']=hashlib.sha256(source).hexdigest()
  with self.assertRaises(UnicodeDecodeError):g.render(json.dumps(d).encode(),source)
 def test_changed_source_reaches_generated_fields(self):
  text=self.source.decode('gbk');lines=text.splitlines(keepends=True);c=lines[97].rstrip('\r\n').split('\t');self.assertEqual(c[0],'戒刀');c[9]='21;40';lines[97]='\t'.join(c)+'\r\n';source=''.join(lines).encode('gbk');d=copy.deepcopy(self.doc);d['sourceSha256']=hashlib.sha256(source).hexdigest();_,rows=g.load(json.dumps(d).encode(),source);self.assertEqual(next(r for r in rows if r['unityType']==1001)['physical'],(40<<16)+21)
if __name__=='__main__':unittest.main(verbosity=2)
