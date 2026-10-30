import pathlib,json,hashlib,os
r=pathlib.Path('recovery-2350');d=r/'server/wild-return-home';o=r/'client/wild-return-peer-review';s=d/'stage';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
baseline=json.loads((d/'BASELINE_INPUTS.json').read_text());old={f['path']:f['sha256'] for f in baseline['files']};new={}
for directory,dirs,files in os.walk(s):
 dirs[:]=[n for n in dirs if n not in {'.godot','bin','obj','.git'}]
 for n in files:
  p=pathlib.Path(directory)/n;new[str(p.relative_to(s))]=sha(p)
changes=sorted(k for k in old.keys()|new.keys() if old.get(k)!=new.get(k))
overlay={str(p.relative_to(d/'overlay')):sha(p) for p in (d/'overlay').rglob('*.cs')}
assert set(changes)==set(overlay),changes
for k,h in overlay.items():assert new[k]==h
assert overlay['server-business/Online/New_ConfiguredOrdinaryReturnRoute.cs']=='39f85bef81cc86a2e9ae2b946e1b5dc97bb9fce473a9afa5b77ecfc8772374dd'
(o/'SOURCE_AUDIT.json').write_text(json.dumps({'result':'PASS_STATIC_FINAL4','baseline':baseline['basis'],'changes':[{'path':k,'sha256':overlay[k]} for k in changes],'unchangedFiles':sum(old.get(k)==h for k,h in new.items()),'pure39ActualHelperUnchanged':True,'runtimeExecuted':False},indent=2)+'\n')
print('PASS exact4 and unchanged',sum(old.get(k)==h for k,h in new.items()))
