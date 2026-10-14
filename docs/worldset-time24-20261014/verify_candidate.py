"""Read-only verification of the sealed local candidate and its retained artifacts."""
from pathlib import Path
import hashlib,json,subprocess,sys
R=Path(__file__).resolve().parent;O=R/'overlay';D=O/'docs/worldset-time24-20261014';S=R/'source'
def check(root,items):
    for item in items:
        p=root/item['path'];b=p.read_bytes()
        assert len(b)==item['bytes'] and hashlib.sha256(b).hexdigest()==item['sha256'],p
        if 'gitBlobSha1' in item:assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==item['gitBlobSha1'],p
files=json.loads((R/'FINAL_MANIFEST.json').read_text());check(O,files)
manifest=json.loads((R/'OVERLAY_MANIFEST.json').read_text());assert manifest['files']==files
assert manifest['fileCount']==len(files) and manifest['totalBytes']==sum(x['bytes'] for x in files)
assert sorted(x['path'] for x in files)==sorted(str(p.relative_to(O)) for p in O.rglob('*') if p.is_file())
check(R,json.loads((R/'RETAINED_FILES.json').read_text())['files'])
inputs=json.loads((D/'BUILD_INPUTS.json').read_text());check(S,inputs)
assert inputs==json.loads((R/'before-final-build.json').read_text()) and len(inputs)==9
for folder in ['server/GS/WorldSetTime24','tests/GsWorldSetTime24']:
    for p in (O/folder).iterdir():assert p.read_bytes()==(S/p.relative_to(O)).read_bytes()
artifacts=json.loads((D/'ARTIFACTS.json').read_text())['files'];check(R,artifacts)
closure=json.loads((D/'PDB_CLOSURE.json').read_text());assert len(closure['assemblies'])==8
for assembly in closure['assemblies']:
    p=S/assembly['path'];assert hashlib.sha256(p.read_bytes()).hexdigest()==assembly['sha256']
    assert hashlib.sha256(p.with_suffix('.pdb').read_bytes()).hexdigest()==assembly['pdbSha256']
    assert assembly['codeViewPdbIdMatches'] and assembly['embeddedSha256OfPdbWithIdZeroedMatches']
    for doc in assembly['documents']:
        p=S/doc['path'];assert hashlib.sha256(p.read_bytes()).hexdigest()==doc['sha256']
for cfg in ['Debug','Release']:
    assert (R/f'logs/run-{cfg}.log').read_text().endswith('RESULT 51 passed, 0 failed\n')
neg=json.loads((R/'logs/negatives.json').read_text());assert len(neg['mutations'])==18 and neg['restoredSourceMatches']
assert neg['originalSha256']==hashlib.sha256((S/'server/GS/WorldSetTime24/Recovered_WorldSetTime24.cs').read_bytes()).hexdigest()
subprocess.run([sys.executable,str(R/'verify_source.py')],check=True)
print('PASS sealed overlay',len(files),'files;',len(artifacts),'actual artifact files; 8 DLL/PDB pairs;',len(closure['uniqueDocuments']),'source documents; 51 x 2 tests; 18 rejected mutations. No SDK invocation.')
