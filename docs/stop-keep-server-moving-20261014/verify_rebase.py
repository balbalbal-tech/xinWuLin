from pathlib import Path
import json,hashlib,shutil
R=Path(__file__).resolve().parent
h=lambda b:hashlib.sha256(b).hexdigest()
read=lambda p:json.loads(p.read_text())
changes=read(R/'CHANGES.json'); changed={x['path'] for x in changes};base=read(R/'BASELINE.json');old=read(R.parent/'stop-keep-server-moving-candidate/BASELINE.json');old={x['path']:x for x in old['files']}
newdeps={'client/Networking/GameConnection.cs','client/Networking/MobileBootstrap/MobileBootstrapClient.cs'}
chain=[];parent='fa5de83e228d10a44b7104e17c1cb49b00724848'
for name in ['worldset-frame-notifier','core-frame-gate','connection-map-channel']:
 p=Path('/tmp')/f'jianxia-{name}-git-publication-20261014';receipt=read(p/'PUBLISHED_RECEIPT.json');assert receipt['parent']==parent;parent=receipt['commit']
 a=read(p/'RECOVERY_BASE_TREES.json');b=read(p/'OFFICIAL_NEW_TREES.json');modified=[];added=[]
 def walk(d):
  assert not a[d].get('truncated') and not b[d].get('truncated')
  aa={x['path']:x for x in a[d]['tree']};bb={x['path']:x for x in b[d]['tree']}
  assert aa.keys()<=bb.keys()
  for k,v in aa.items():
   w=bb[k];path=f'{d}/{k}'.lstrip('/');assert v['mode']==w['mode'] and v['type']==w['type']
   if v['sha']!=w['sha']:
    if v['type']=='tree':walk(path)
    else:modified.append(path)
  added.extend(f'{d}/{k}'.lstrip('/') for k in bb.keys()-aa.keys())
 walk('');assert set(modified)==(newdeps if name=='connection-map-channel' else set())
 chain.append(dict(parent=receipt['parent'],commit=parent,modifiedExistingBlobs=modified,addedEntryCount=len(added),evidence=[dict(path=str(p/n),sha256=h((p/n).read_bytes())) for n in ['PUBLISHED_RECEIPT.json','RECOVERY_BASE_TREES.json','OFFICIAL_NEW_TREES.json']]))
assert parent==base['ref']
unchanged=[]
for x in base['files']:
 path=x['path']
 if path in changed or path in newdeps:continue
 assert x==old[path];data=(R/'source'/path).read_bytes();assert h(data)==x['sha256'];assert hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()==x['gitBlobSha1'];unchanged.append(path)
assert len(unchanged)==455
fresh=[]
for x in changes:
 p=Path('/tmp/jianxia-stop49-preflight-20261014')/(x['path'].replace('/','_')+'.json');s=read(p)['structuredContent'];data=s['content'].encode();assert data==(R/'preimages'/x['path']).read_bytes();assert h(data)==x['preimageSha256'];assert hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()==s['sha'];fresh.append(dict(path=x['path'],gitBlobSha1=s['sha'],sha256=h(data),receiptSha256=h(p.read_bytes())))
proof=Path('/tmp/jianxia-stop49-preflight-20261014/STOP49_DEPENDENCY_UNCHANGED_TO_4B.json');assert h(proof.read_bytes())=='bf30c2234a9b6fce741bd1d04308a4898f43b06c0ebed96971e3b0d42e7e1144'
result=dict(fixedRef=parent,unchangedDependencies=len(unchanged),method='455 byte/blob identities inherit frozen v1 baseline. Independently traversed all changed existing trees across three official transitions; only two fresh-read dependencies modified. No455 fresh-fetch claim.',chain=chain,freshSixPreimages=fresh,writerReceiptSha256=h(proof.read_bytes()))
(R/'docs/CURRENT_DEPENDENCY_PROOF.json').write_text(json.dumps(result,indent=2)+'\n');shutil.copyfile(proof,R/'docs/WRITER_DEPENDENCY_PROOF.json');shutil.copyfile(__file__,R/'docs/verify_rebase.py');print('PASS 455 inherited dependencies, 6 fresh preimages, 3 complete changed-tree comparisons')
