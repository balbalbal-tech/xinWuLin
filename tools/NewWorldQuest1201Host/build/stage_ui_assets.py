"""Stage the complete pinned TaskForm+DialogueForm closure; no network or original code execution."""
from pathlib import Path
import hashlib,json,os
W=Path(__file__).absolute().parents[2];T=W/'new-world-quest1201-host-20261026';P=T/'build/client'
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def regular(p):
 if not p.is_file() or any(x.is_symlink() for x in (p,*p.parents)):raise ValueError('not regular/no-symlink: '+str(p))
def requirements():
 rows={}
 for name in ['new-world-quest1201-ui-20261026','new-world-quest1201-dialogue-ui-20261026']:
  for row in json.loads((W/name/'manifest.json').read_text())['existingAssetDependencies']:
   r=dict(row);path=r['path'];r['path']='client/'+path[6:] if path.startswith('res://') else path
   if r['path'] in rows:
    old=rows[r['path']];assert (old['bytes'],old['sha256'],old['gitBlob'])==(r['bytes'],r['sha256'],r['gitBlob'])
   rows[r['path']]=r
 assert len(rows)==10
 return list(rows.values())
def stage(verify_only=False):
 rows=requirements();outputs=[]
 # Verify full source closure BEFORE any filesystem mutation.
 for r in rows:
  src=W/r['sourcePath'];regular(src);assert src.stat().st_size==r['bytes'] and digest(src)==r['sha256']
 for r in rows:
  src=W/r['sourcePath'];dest=P/Path(r['path']).relative_to('client');existed=dest.exists()
  if existed:regular(dest);assert dest.stat().st_size==r['bytes'] and digest(dest)==r['sha256']
  else:
   if verify_only:raise ValueError('missing runtime dependency: '+str(dest))
   assert not any(p.is_symlink() for p in dest.parents);dest.parent.mkdir(parents=True,exist_ok=True);os.link(src,dest)
  regular(dest);assert dest.stat().st_size==r['bytes'] and digest(dest)==r['sha256']
  outputs.append(dict(path=r['path'],sourcePath=r['sourcePath'],bytes=r['bytes'],sha256=r['sha256'],gitBlob=r['gitBlob'],runtimePath=str(dest.relative_to(W)),physicalRegularFile=True,alreadyPresent=existed))
 return dict(status='PASS',uniqueAssets=len(outputs),sourceClosureVerifiedBeforeWrites=True,verifyOnly=verify_only,rows=outputs)
if __name__=='__main__':
 import argparse
 a=argparse.ArgumentParser();a.add_argument('--verify-only',action='store_true');a=a.parse_args();result=stage(a.verify_only)
 (T/'results/ui-asset-stage-proof.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(dict(status=result['status'],uniqueAssets=result['uniqueAssets'],verifyOnly=result['verifyOnly'])))
