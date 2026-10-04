from pathlib import Path
import argparse,json,shutil
from compatibility import contract,validate_foundation,validate_payload,MANIFEST,sha
p=argparse.ArgumentParser();p.add_argument('--historical',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);c=contract(repo);hist=Path(a.historical);checks=0
paths={r['path']for r in c['baselineSources']+c['baselineFiles']}
def create(name,after=True):
 root=out/name;root.mkdir(exist_ok=True)
 for path in paths:
  p=root/path;p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes((hist/path).read_bytes())
 if after:
  for path in [r['path']for r in c['changes']+c['requiredNewSources']+c['requiredEvidence']]+[MANIFEST]+[r['beforeSnapshot']for r in c['changes']]:
   p=root/path;p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes((repo/path).read_bytes())
 return root
before=create('exact-before',False);assert not validate_foundation(before,c);checks+=1
after=create('exact-after');assert validate_foundation(after,c);checks+=1
variants=[('missing-new',c['requiredNewSources'][0]['path'],None),('changed-new',c['requiredNewSources'][0]['path'],b'// mutation\n'),('missing-manifest',MANIFEST,None),('changed-manifest',MANIFEST,b' '),('changed-delta',c['requiredEvidence'][2]['path'],b' '),('changed-witness',c['requiredEvidence'][1]['path'],b' '),('changed-before-copy',c['changes'][0]['beforeSnapshot'],b' ')]
for i,row in enumerate(c['baselineSources']):variants.append(('changed-source-'+str(i),row['path'],b'// unreviewed\n'))
for i,row in enumerate(c['baselineFiles']):variants.append(('changed-project-'+str(i),row['path'],b'\n'))
for name,path,data in variants:
 root=create(name);p=root/path
 if data is None:p.unlink()
 else:p.write_bytes(p.read_bytes()+data)
 try:validate_foundation(root,c)
 except (ValueError,FileNotFoundError):checks+=1
 else:raise AssertionError('Accepted '+name)
root=create('unknown-extra');(root/c['assemblyDirectories'][0]/'Unexpected.cs').write_text('public class Unexpected {}')
try:validate_foundation(root,c)
except ValueError:checks+=1
else:raise AssertionError('Accepted unknown source')
root=create('partial-only-without-hook');row=c['changes'][0];text=(hist/row['path']).read_text().replace('public sealed class Recovered_TableNodes','public sealed partial class Recovered_TableNodes');(root/row['path']).write_text(text)
try:validate_foundation(root,c)
except ValueError:checks+=1
else:raise AssertionError('Accepted partial-only delta')
newpath=c['requiredNewSources'][0]['path']
for name,old,new in [('guard-removed','        if (key.Owner.NewHasPendingStringResizeForNodeWrite) return new(New_TableNodeOutcome.StringProducerIncomplete, null);\n',''),('guard-forced-false','=> _pendingStringResize is not null;','=> false;'),('guard-public-token','internal bool NewHasPendingStringResizeForNodeWrite => _pendingStringResize is not null;','public bool NewHasPendingStringResizeForNodeWrite { get; set; }')]:
 root=create(name);p=root/newpath;text=p.read_text();assert text.count(old)==1;p.write_text(text.replace(old,new))
 try:validate_foundation(root,c)
 except ValueError:checks+=1
 else:raise AssertionError('Accepted '+name)
result={'status':'EXACT_NODES_VARIANT_COMPATIBILITY_PASS','checks':checks};(out/'results.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
