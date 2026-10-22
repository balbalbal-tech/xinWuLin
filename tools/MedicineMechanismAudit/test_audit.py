import copy, importlib.util, json, tempfile, unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('audit',Path(__file__).with_name('audit.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
ROOT=Path(__file__).resolve().parents[2];REPORT=ROOT/'docs/configuration262/medicine-capabilities.json'
class Checks(unittest.TestCase):
 def test_complete(self):
  r=m.build(ROOT,REPORT);self.assertEqual(len(r['rows']),480);self.assertTrue(all(len(x['all30OriginalCells'])==30 for x in r['rows']));self.assertEqual(len(r['columnConsumption']),30)
 def bad(self,change):
  d=json.loads(REPORT.read_text());change(d)
  with tempfile.TemporaryDirectory() as t:
   p=Path(t)/'report.json';p.write_text(json.dumps(d))
   with self.assertRaises(ValueError):m.build(ROOT,p)
 def test_raw_cell_tamper(self):self.bad(lambda d:d['Rows'][472]['OriginalColumns'].__setitem__(27,'0'))
 def test_raw_row_hash(self):self.bad(lambda d:d['Rows'][0].__setitem__('RawRowSha256','0'*64))
 def test_missing_row(self):self.bad(lambda d:d['Rows'].pop())
 def test_fake_parser_permission(self):self.bad(lambda d:d['Rows'][0].__setitem__('ParserReadable',True))
 def test_candidate_exact(self):
  d=m.build(ROOT,REPORT);r=[x for x in d['rows'] if x['all30OriginalCells'][1:4]==['1','0','422']][0]
  self.assertEqual(r['physicalLine'],474);self.assertEqual(r['all30OriginalCells'][8],'66');self.assertEqual(r['all30OriginalCells'][27],'18');self.assertFalse(r['grantAuthorityAdded']);self.assertEqual(r['classification'],'parser-readable-no-grant-or-use-authority')
if __name__=='__main__':unittest.main()
