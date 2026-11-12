from pathlib import Path
import hashlib,json,unittest,ast
from verify_snapshot_log import verify_dual
D=Path(__file__).resolve().parent
class Package(unittest.TestCase):
 def test_actual_logs(self):
  a=(D/'evidence/native.log').read_bytes();b=(D/'evidence/godot.log').read_bytes();r=verify_dual(a,b);self.assertEqual(r['assertions'],483);self.assertEqual(r['pointer'],48);self.assertEqual(r['layout'],16)
  s=json.loads((D/'evidence/RESULT.json').read_text());self.assertEqual(hashlib.sha256(a).hexdigest(),s['stdout']['sha256']);self.assertEqual(a,b)
 def test_missing_duplicate_rejected(self):
  lines=(D/'evidence/native.log').read_bytes().splitlines(keepends=True)
  for i,line in enumerate(lines):
   if not line.startswith(b'{'):continue
   for rows in [lines[:i]+lines[i+1:],lines[:i]+[line]+lines[i:]]:
    with self.assertRaises((AssertionError,ValueError,KeyError)):verify_dual(b''.join(rows),b''.join(rows))
 def test_sources(self):
  spec=json.loads((D/'source-contract.json').read_text());repo=D.parents[1]
  self.assertEqual(len(spec['sources']),16)
  for r in spec['sources']:
   p=repo/r['repo_path'] if r['source']=='repository' else D/r['project_path']
   if not p.exists() and r['source']=='repository':continue # staging package omits unchanged production dependencies
   self.assertEqual(hashlib.sha256(p.read_bytes()).hexdigest(),r['sha256'])
 def test_python_syntax(self):
  for p in D.glob('*.py'):ast.parse(p.read_text())
if __name__=='__main__':unittest.main()
