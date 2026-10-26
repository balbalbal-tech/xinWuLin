#!/usr/bin/env python3
"""Prepare or verify an isolated source-only handoff. Never writes Git or active config."""
from pathlib import Path
import hashlib,json,shutil,sys
ROOT=Path(__file__).resolve().parent
DEST='tools/PopulationTaskAcceptance'
def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def selected():
 pins=json.loads((ROOT/'input-pins.json').read_text())
 names={x['path'] for x in pins['localInputs']}
 names.update(['README.md','MAP-MATRIX.md','acceptance_catalog.py','test_acceptance_catalog.py','map_plan.py','input-pins.json','prepare_handoff.py','config/population-task-acceptance.v1.json.gz','evidence/dialogue-reference-gaps.json','evidence/npc-quest-table-decode-receipts.json'])
 names.update(str(p.relative_to(ROOT)) for p in (ROOT/'verification').iterdir() if p.is_file() and p.stat().st_size)
 for name in ['README.md','build_runtime_source.py','test_runtime_source.py','bundle-manifest.json','npc-readonly-source.v1.json.gz','evidence/text-stage-sources.json','evidence/string-def-source.json','verification/tests.log','verification/bundle-validation.json','verification/source-payload-sizing.json']:names.add('runtime-source-v1/'+name)
 return sorted(names)
def verify(doc):
 paths=[];total=0
 for r in doc['files']:
  p=Path(r['sourcePath']);b=p.read_bytes();assert p.is_file() and not p.is_symlink();assert (len(b),sha(b),blob(b),r['mode'])==(r['bytes'],r['sha256'],r['gitBlob'],'100644');paths.append(r['path']);total+=len(b)
 assert len(paths)==len(set(paths))==doc['fileCount'];assert total==doc['totalBytes']
 assert all(p.startswith(DEST+'/') and '..' not in Path(p).parts for p in paths)
 return dict(status='PASS',fileCount=len(paths),totalBytes=total,duplicateTargets=0,engineStarted=False,gitWritten=False)
def main():
 manifest=ROOT/'publication-manifest.json'
 if sys.argv[1:]==['--verify']:
  doc=json.loads(manifest.read_text());print(json.dumps(verify(doc)));return
 assert not manifest.exists(),'frozen handoff exists; use --verify'
 files=[]
 for name in selected():
  src=ROOT/name;dst=ROOT/'publication-overlay'/DEST/name;assert src.is_file() and not src.is_symlink();dst.parent.mkdir(parents=True,exist_ok=True);assert not dst.exists();shutil.copyfile(src,dst);dst.chmod(0o644);b=dst.read_bytes()
  files.append(dict(path=DEST+'/'+name,sourcePath=str(dst),sha256=sha(b),gitBlob=blob(b),mode='100644',bytes=len(b)))
 doc=dict(schemaVersion=1,kind='population-task-source-preparation-handoff-v1',sourceContextCommit='561a84f4f59c36fcabc4d3a54ef41080042a53d5',remoteCollisionCheck='PENDING_ROOT_CURRENT_MAIN',fileCount=len(files),totalBytes=sum(x['bytes'] for x in files),excludes=['expanded catalog JSON','expanded runtime JSON','original worlddb.bin','original uploads','bin/obj','tokens','saves','venvs','unrelated backups'],executionEnabled=False,files=files)
 manifest.write_text(json.dumps(doc,ensure_ascii=False,indent=2)+'\n');report=verify(doc);report['manifestSha256']=sha(manifest.read_bytes());(ROOT/'handoff-verification.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report))
if __name__=='__main__':main()
