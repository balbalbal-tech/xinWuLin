"""Run only against the built FixedVisualExtensionPreparation test DLL."""
from pathlib import Path
import argparse,copy,json,subprocess,tempfile
p=argparse.ArgumentParser();p.add_argument('--test-dll',required=True,type=Path);a=p.parse_args()
e=json.loads(Path(__file__).with_name('gs100-pawn-extension.expected.json').read_bytes());checks=0
with tempfile.TemporaryDirectory(prefix='visual-fixture-negative-') as t:
 for name,mutate in [('unknown',lambda x:x.update(unknown=1)),('missing',lambda x:x.pop('sourceKind')),('bool',lambda x:x.update(sourceRecords=True)),('fraction',lambda x:x.update(sourceRecords=38.5)),('count',lambda x:x.update(addedRecords=6)),('name',lambda x:x.update(addedSourceTemplate=''))]:
  x=copy.deepcopy(e);mutate(x);f=Path(t)/(name+'.json');f.write_text(json.dumps(x));r=subprocess.run(['dotnet',str(a.test_dll.resolve()),*['/nonexistent-input']*5,str(f)],capture_output=True,text=True)
  if r.returncode==0 or 'fixture_' not in r.stderr:raise AssertionError((name,r.stdout,r.stderr))
  checks+=1
 f=Path(t)/'duplicate.json';f.write_text(json.dumps(e)[:-1]+',"sourceKind":6}');r=subprocess.run(['dotnet',str(a.test_dll.resolve()),*['/nonexistent-input']*5,str(f)],capture_output=True,text=True)
 if r.returncode==0 or 'fixture_fields' not in r.stderr:raise AssertionError(('duplicate',r.stdout,r.stderr))
 checks+=1
print(json.dumps({'negativeFixtureChecks':checks,'rejectedBeforeStartup':True,'fixtureIsOnlyTestOracle':True}))
