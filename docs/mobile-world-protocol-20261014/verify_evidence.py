"""Portable Python-only source/fixture/reviewer checks. No SDK and no writes to evidence."""
from pathlib import Path
import hashlib,importlib.util,json,sys
sys.dont_write_bytecode=True
D=Path(__file__).resolve().parent
EXPECTED_FIELDS_SHA='9ce6de674b60a060fbdaf74dbe3dd44be2bee8e7a3ac97c321d4d867ca702dfa'
def require(ok,msg):
 if not ok:raise ValueError(msg)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 require(not sys.flags.optimize,'Use ordinary Python without -O; archived independent reader uses assertions')
 from check_frozen_fixtures import main as guard
 guard()
 fm=json.loads((D/'fixtures/manifest.json').read_text())
 require({p.name for p in (D/'fixtures').glob('*.bin')}=={x['file'] for x in fm['fixtures']},'Extra/missing frozen binary')
 sources=json.loads((D/'source-contract/source-index.json').read_text())
 require(len(sources)==44,'Expected exactly44 pinned source files')
 for s in sources:
  b=(D/'source-contract/source'/s['path']).read_bytes()
  require(hashlib.sha256(b).hexdigest()==s['sha256'],'source SHA256: '+s['path'])
  require(hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==s['git_blob_sha1'],'source Git blob: '+s['path'])
 review=json.loads((D/'review/MANIFEST.json').read_text())
 require(len(review['files'])==19,'Expected exactly19 archived world review files')
 for s in review['files']:require(sha(D/'review'/s['path'])==s['sha256'],'Archived review changed: '+s['path'])
 require(sha(D/'review/SOURCE_FIELD_EXPECTED.json')==EXPECTED_FIELDS_SHA,'Independent expected fields changed')
 spec=importlib.util.spec_from_file_location('independent_world_reader',D/'review/source_fixture_reader.py');m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
 expected=json.loads((D/'review/SOURCE_FIELD_EXPECTED.json').read_text())
 actual=[m.parse(f,(D/'fixtures'/f['file']).read_bytes(),int(fm['ids']['hero'],16)) for f in fm['fixtures']]
 require(actual==expected['cases'],'Independent source reader differs from sealed fields')
 result={'passed':True,'sourceFiles':44,'frozenCases':53,'reviewFiles':19,'independentSourceFields':sum(len(x['fields']) for x in actual),'sdkRun':False}
 print(json.dumps(result,indent=2));return result
if __name__=='__main__':main()
