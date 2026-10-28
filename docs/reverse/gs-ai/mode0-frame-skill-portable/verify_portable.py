from pathlib import Path
import json,hashlib,argparse,xml.etree.ElementTree as ET
parser=argparse.ArgumentParser();parser.add_argument('--upstream-root',type=Path);args=parser.parse_args()
p=Path(__file__).resolve().parent;closure=json.loads((p/'closure.json').read_text());seen=set();occurrences=0
for project in closure['projects']:
 expected={}
 for x in project['inputs']:
  q=(p/x['destination']).resolve();assert p in q.parents
  b=q.read_bytes();assert len(b)==x['bytes'] and hashlib.sha256(b).hexdigest()==x['sha256'];expected[(x['kind'],q)]=x
  seen.add(q);occurrences+=1
  if args.upstream_root:assert (args.upstream_root/x['origin']).read_bytes()==b
 proj=p/project['project'];tree=ET.parse(proj);actual=set()
 for e in tree.iter():
  if e.tag in ['Compile','None'] and e.get('Include'):
   q=(proj.parent/e.get('Include')).resolve();assert p in q.parents and q.is_file();key=(e.tag,q);assert key in expected and key not in actual;actual.add(key)
   assert e.get('Link')==expected[key]['link']
 assert actual==set(expected)
 for tag in ['ImportDirectoryBuildProps','ImportDirectoryBuildTargets','ImportDirectoryPackagesProps']:
  assert tree.find('.//'+tag).text=='false'
 assert tree.find('.//TargetFramework').text=='net8.0'
 assert tree.find('.//CheckForOverflowUnderflow').text=='true'
 assert tree.find('.//TreatWarningsAsErrors').text=='true'
 assert tree.find('.//EnableDefaultCompileItems').text=='false'
 assert tree.find('.//RestoreConfigFile').text=='$(MSBuildThisFileDirectory)../../NuGet.Config'
assert len(seen)==closure['uniqueInputFiles']
manifest=p/'manifest.json'
if manifest.exists():
 for f in json.loads(manifest.read_text())['files']:
  b=(p/f['path']).read_bytes();assert len(b)==f['bytes'] and hashlib.sha256(b).hexdigest()==f['sha256']
print(json.dumps({'status':'PASS_PORTABLE_STATIC_CLOSURE_ONLY_NOT_BUILD_OR_RUN','projects':len(closure['projects']),'uniqueFiles':len(seen),'inputOccurrences':occurrences,'upstreamChecked':args.upstream_root is not None}))
