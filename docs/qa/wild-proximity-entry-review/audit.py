import pathlib,json,hashlib
B=pathlib.Path('recovery-2350/server/wild-proximity-entry'); O=pathlib.Path('recovery-2350/client/wild-proximity-entry-review')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
changed=[]; unchanged=0
for f in json.loads((B/'BASELINE_INPUTS.json').read_text()):
 p=B/'stage'/f['path'];h=sha(p)
 if h!=f['sha256']:changed.append({'path':f['path'],'beforeSha256':f['sha256'],'sha256':h})
 else:unchanged+=1
expected={'scripts/Start-ConfiguredWorld.ps1','server-business/Online/New_ConfiguredWorldEntry.cs'}
assert {r['path'] for r in changed}==expected
for r in changed:assert sha(B/'overlay'/r['path'])==r['sha256']
(O/'AUDIT.json').write_text(json.dumps({'result':'PASS_STATIC_SOURCE_RECONCILIATION','changed':changed,'unchangedBaselineFiles':unchanged,'runtimeExecuted':False},indent=2)+'\n')
print('PASS only two changed baseline files;',unchanged,'unchanged')
