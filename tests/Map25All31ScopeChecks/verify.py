"""Check source identity and exact43 output. Does not build or run any program."""
from pathlib import Path
import argparse,hashlib,json,xml.etree.ElementTree as ET
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--shared',type=Path);ap.add_argument('--log',type=Path);ap.add_argument('--repo-root',type=Path);a=ap.parse_args()
i=json.loads((P/'SOURCE-IDENTITY.json').read_text())
for r in i['sources']:
 b=(P/r['path']).read_bytes();assert len(b)==r['bytes'] and hashlib.sha256(b).hexdigest()==r['sha256'],r['path']
assert len(i['sources'])==7 and len({r['path'] for r in i['sources']})==7
project=ET.parse(P/'Map25All31ScopeChecks.csproj');assert {x.attrib['Include'] for x in project.findall('.//Compile')}=={r['path'] for r in i['sources']}
assert project.find('.//EnableDefaultItems').text=='false' and project.find('.//GenerateAssemblyInfo').text=='false' and project.find('.//GenerateTargetFrameworkAttribute').text=='false'
if a.repo_root:
 for copy,target in i['production_copies'].items():assert (P/'src'/copy).read_bytes()==(a.repo_root/target).read_bytes(),target
if a.shared:
 b=a.shared.read_bytes();assert len(b)==i['shared']['bytes'] and hashlib.sha256(b).hexdigest()==i['shared']['sha256'],'Shared identity differs; do not claim historical run equivalence'
cases=json.loads((P/'CASES.json').read_text())['cases'];names=[x['name'] for x in cases];assert len(names)==len(set(names))==43
expected=['CHECK '+name for name in names]+['PASS 43 pure synthetic catalog scope checks; no Entry, Store, Host, assets, default-road input or player execution']
actual=(P/'ACTUAL-CHECKS.log').read_bytes();assert hashlib.sha256(actual).hexdigest()==i['actual_checks_sha256'] and actual.decode().splitlines()==expected
if a.log:assert a.log.read_text().splitlines()==expected,'43 ordered checks and exact PASS required; do not accept failure or count alone'
print('PASS static package/source identity and recorded43-line log; no build or runtime executed')
