"""Bind retained official immutable blob receipts to the new fixed commit. No network fetch."""
from pathlib import Path
import json,hashlib
R=Path(__file__).resolve().parent
P=Path('/tmp/jianxia-player-prechecker-business-leaves-git-publication-20261014')
D=R/'overlay/docs/player-script-bridge-20261014'
sha=lambda b:hashlib.sha256(b).hexdigest()
git=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
assert sha((P/'RECEIPT_MANIFEST.json').read_bytes())=='8635f1bd2924559abb41252a7eb53dff4452efc4c37935fd6854c3586557ee9a'
for x in json.loads((P/'RECEIPT_MANIFEST.json').read_text()):
 b=(P/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256']
base=json.loads((P/'RECOVERY_BASE_TREES.json').read_text());trees=json.loads((P/'OFFICIAL_NEW_TREES.json').read_text());commit=json.loads((P/'OFFICIAL_COMMIT_METADATA.json').read_text());old=json.loads((P/'RECOVERY_DEPENDENCY_READBACK.json').read_text());blobs=json.loads((P/'OFFICIAL_BLOB_BYTES.json').read_text())
ref='6878b0d09b2ee02ed761c7eb71114d15914faf07';previous='187f4ccc6455efc91a3a75ac94d22544330dd4c5'
assert commit['sha']==ref and commit['parents'][0]['sha']==previous and commit['tree']['sha']==trees['']['sha']
def entries(t):return {x['path']:x for x in t['tree']}
def verify_tree(t):
 assert not t['truncated'];records=[]
 for x in sorted(t['tree'],key=lambda x:(x['path']+('/' if x['type']=='tree' else '')).encode()):
  mode=x['mode'].lstrip('0');records.append(mode.encode()+b' '+x['path'].encode()+b'\0'+bytes.fromhex(x['sha']))
 b=b''.join(records);assert hashlib.sha1(b'tree '+str(len(b)).encode()+b'\0'+b).hexdigest()==t['sha']
for x in [base['server/GS']]+[trees[k] for k in ['', 'server', 'server/GS', 'server/GS/PlayerPreCheckerBusinessLeaves']]:verify_tree(x)
for parent,name in [('', 'server'),('server','GS'),('server/GS','PlayerPreCheckerBusinessLeaves')]:
 child=(parent+'/' if parent else '')+name;assert entries(trees[parent])[name]['sha']==trees[child]['sha']
oldmap={x['path']:x['result']['structuredContent'] for x in old};deps=json.loads((R/'DEPENDENCIES.json').read_text());assert len(deps)==52
rows=[];proof=[]
for x in deps:
 path=x['path'];parent,name=path.rsplit('/',1)
 if path in oldmap:
  row=oldmap[path];assert f'/blob/{previous}/' in row['display_url']
  dirname=parent.removeprefix('server/GS/');assert '/' not in dirname
  oldentry=entries(base['server/GS'])[dirname];newentry=entries(trees['server/GS'])[dirname]
  assert oldentry['sha']==newentry['sha'] and oldentry['type']==newentry['type']=='tree'
  content=row['content'];blob=row['sha'];origin='retained official base-ref file readback, unchanged subtree bound to new commit'
  proof.append({'path':path,'baseReadbackRef':previous,'unchangedSubtree':parent,'treeSha':newentry['sha'],'officialReadbackUrl':row['display_url']})
 else:
  assert parent=='server/GS/PlayerPreCheckerBusinessLeaves'
  entry=entries(trees[parent])[name];blob=entry['sha'];content=blobs[blob];origin='retained official blob readback, new subtree bound to new commit'
 b=content.encode();assert git(b)==blob==x['gitBlobSha1'] and sha(b)==x['sha256'] and len(b)==x['bytes'] and b==(R/'source'/path).read_bytes()
 rows.append({'path':path,'content':content,'sha':blob,'encoding':'utf-8','officialRef':ref,'provenance':origin})
receipt={'ref':ref,'repository':'balbalbal-tech/xinWuLin','method':'Retained official receipts with independently verified Git tree identities and unchanged-directory binding; not 52 fresh network fetches.','publicationReceiptManifestSha256':sha((P/'RECEIPT_MANIFEST.json').read_bytes()),'files':rows}
(R/'fixed-main-receipt.json').write_text(json.dumps(receipt,indent=2)+'\n')
closure={'commit':commit,'baseServerGsTree':base['server/GS'],'newTrees':{k:trees[k] for k in ['','server','server/GS','server/GS/PlayerPreCheckerBusinessLeaves']},'inheritedFileProofs':proof,'filesVerified':52,'allGitTreeHashesRecomputed':True,'allBlobHashesAndLocalBytesMatched':True,'freshNetworkFetches':0}
(D/'FIXED_MAIN_REF_BINDING.json').write_text(json.dumps(closure,indent=2)+'\n')
(D/'derive_fixed_main.py').write_bytes(Path(__file__).read_bytes())
print('52 exact dependencies bound to',ref,'via retained official receipts and verified immutable trees')
