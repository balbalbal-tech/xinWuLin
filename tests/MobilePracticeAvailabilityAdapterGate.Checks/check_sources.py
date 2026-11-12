"""Read-only source binding checks. Does not compile or execute business tests."""
from pathlib import Path
import argparse, hashlib, json, re
p=argparse.ArgumentParser(); p.add_argument('--source-root',type=Path,required=True); a=p.parse_args()
test=Path(__file__).resolve().parent; root=a.source_root.resolve()
id=json.loads((test/'SOURCE-IDENTITY.json').read_text())
for row in id['whole_files']+id['source_only_files']:
 assert hashlib.sha256((root/row['path']).read_bytes()).hexdigest()==row['sha256'],row['path']
for row in id['spans']:
 b=(root/row['path']).read_bytes();assert hashlib.sha256(b).hexdigest()==row['source_sha256'],row['path']
 s=b.decode();start=s.index(row['start']);end=s.index(row['end'],start)
 expected=(row['prefix']+s[start:end]+row['suffix']).encode()
 assert expected==(test/row['target']).read_bytes(),row['target']
 assert hashlib.sha256(expected).hexdigest()==row['sha256'],row['target']
# The fixture constant is anchored to the exact production declaration, not a new policy.
constant='internal const string Id="new-mobile-task261-earned10-level1to2-v1";'
assert constant in (root/'server-business/Online/BusinessStore.MobileGrowthPolicy.cs').read_text()
assert constant.replace('Id=','Id = ') in (test/'FixtureDoubles.cs').read_text()
labels=re.findall(r'Check\("([a-z0-9_]+)"',(test/'Program.cs').read_text())
assert len(labels)==32 and len(set(labels))==32
assert ['CHECK '+x for x in labels]+['PASS availability_adapter_gate 32']==json.loads((test/'EXPECTED-STDOUT.json').read_text())
print(json.dumps({'static_identity_checked':True,'whole_files':len(id['whole_files']),'exact_spans':len(id['spans']),'planned_checks':len(labels),'SDK_executed':False}))
