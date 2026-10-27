#!/usr/bin/env python3
"""Source-only frozen handoff; never publishes Git or writes a running profile."""
from pathlib import Path
import hashlib,json,shutil,sys
ROOT=Path(__file__).resolve().parent
TARGET='tools/WorldQuestExecutionSource'
def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def selected():
 review=ROOT/'source-chain-review/review-manifest.json';require(sha(review.read_bytes())=='584a091536eb16aac948bc1a98c1a0a25e37607b3244e6fcaed6d5ed7c1ea133','review_manifest')
 rows=json.loads(review.read_text())['files'];names={}
 for r in rows:
  name='source-chain-review/'+r['path'];b=(ROOT/name).read_bytes();require(len(b)==r['bytes'] and sha(b)==r['sha256'],'review_file:'+name);names[name]='100644'
 model=ROOT/'pure-model/delivery-manifest.json';require(sha(model.read_bytes())=='328760b648a4ab0f11d32f5e043f31ad3ac030332714c877f529cbdb5f9674f5','model_manifest')
 for r in json.loads(model.read_text())['files']:
  b=(ROOT/r['path']).read_bytes();require((len(b),sha(b),blob(b))==(r['bytes'],r['sha256'],r['gitBlob']),'model_file:'+r['path']);names[r['path']]=r['mode']
 for name in ['README.md','NEW-POLICY-DIFFERENCES.md','INTEGRATION-GATES.md','capability_catalog.py','test_capability_catalog.py','prepare_handoff.py','source-chain-review/review-manifest.json','pure-model/delivery-manifest.json','config/quest-execution-capabilities.v1.json','config/quest-execution-capabilities.pin.json','config/quest1201-new-policy.v1.json','config/quest1201-new-policy.pin.json','evidence/current-new-profile-contracts.json','evidence/current-new-save-cbfb.fetch.json','evidence/reward-repeat-enums.json','evidence/quest-status-enum.json','evidence/explicit-talk-candidates.json','verification/catalog-validation.json','verification/field-enum-tests.log','verification/quest1201-host-denied.json','verification/independent-model-build.log','verification/independent-model-tests.json']:names[name]='100644'
 return sorted(names.items())
def require(ok,why):
 if not ok:raise ValueError(why)
def verify(doc):
 seen=set();size=0
 for row in doc['files']:
  require(row['path'].startswith(TARGET+'/') and '..' not in Path(row['path']).parts and row['path'] not in seen,'unsafe_or_duplicate_target');seen.add(row['path']);p=Path(row['sourcePath']);require(p.is_file() and not p.is_symlink(),'missing_or_link');b=p.read_bytes();require((len(b),sha(b),blob(b))==(row['bytes'],row['sha256'],row['gitBlob']),'file_hash');require(row['mode'] in ['100644','100755'],'mode');size+=len(b)
 require(len(seen)==doc['fileCount'] and size==doc['totalBytes'],'totals');return dict(status='PASS',fileCount=len(seen),totalBytes=size,duplicateTargets=0,hostModified=False,engineStarted=False,gitWritten=False)
def main():
 manifest=ROOT/'publication-manifest.json'
 if sys.argv[1:]==['--verify']:print(json.dumps(verify(json.loads(manifest.read_text()))));return
 require(not manifest.exists(),'already_frozen_use_verify');files=[]
 for name,mode in selected():
  src=ROOT/name;require(src.is_file() and not src.is_symlink(),'source_missing');dst=ROOT/'publication-overlay'/TARGET/name;require(not dst.exists(),'destination_exists');dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dst);dst.chmod(int(mode[-3:],8));b=dst.read_bytes();files.append(dict(path=TARGET+'/'+name,sourcePath=str(dst),sha256=sha(b),gitBlob=blob(b),mode=mode,bytes=len(b)))
 doc=dict(schemaVersion=1,kind='worlddb-quest-source-and-pure-new1201-handoff-v1',sourceContextCommit='561a84f4f59c36fcabc4d3a54ef41080042a53d5',sceneProfileCommit='cbfb4bfba34a4481995b7c17e011d27d86aa5959',remoteCollisionCheck='PENDING_ROOT_CURRENT_MAIN',fileCount=len(files),totalBytes=sum(r['bytes'] for r in files),originalServerSemanticsRecovered=False,hostExecutionEnabled=False,freshQuestEnabledSaveRequired=True,tests=dict(fieldEnum=32,pureModel=104,independentRebuild=True),excluded=['expanded capability JSON','worlddb.bin','build-artifacts/bin/obj','SDK home','actual saves','tokens','original uploads'],files=files)
 manifest.write_text(json.dumps(doc,ensure_ascii=False,indent=2)+'\n');v=verify(doc);v['manifestSha256']=sha(manifest.read_bytes());(ROOT/'handoff-verification.json').write_text(json.dumps(v,indent=2)+'\n');print(json.dumps(v))
if __name__=='__main__':main()
