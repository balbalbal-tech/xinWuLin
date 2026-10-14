"""Seal exact build inputs, retained artifacts and publication overlay; no external writes."""
from pathlib import Path
import hashlib, json, shutil, sys, xml.etree.ElementTree as ET
R=Path(__file__).resolve().parent; S=R/'source'; O=R/'overlay'; D=O/'docs/player-prechecker-leaf-20261014'
def record(p,root):
    b=p.read_bytes()
    return dict(path=str(p.relative_to(root)),bytes=len(b),sha256=hashlib.sha256(b).hexdigest(),gitBlobSha1=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest())
def save(p,value):p.write_text(json.dumps(value,indent=2)+'\n')
def inputs():
    result=[]
    for p in sorted(S.rglob('*')):
        if not p.is_file() or 'bin' in p.parts or 'obj' in p.parts:continue
        if p.suffix not in ['.cs','.csproj'] and p.name!='NuGet.Config':continue
        item=record(p,S)
        if p.suffix=='.csproj':
            tree=ET.parse(p)
            assert not tree.findall('.//PackageReference')
            item['projectReferences']=[x.attrib['Include'] for x in tree.findall('.//ProjectReference')]
            for ref in item['projectReferences']: assert (p.parent/ref).resolve().is_file()
        result.append(item)
    return result
if sys.argv[1:] == ['before']:
    save(R/'before-final-build.json',inputs())
    print('sealed',len(inputs()),'prebuild input records')
    raise SystemExit
assert json.loads((R/'before-final-build.json').read_text())==inputs(),'build inputs changed after prebuild seal'
save(D/'BUILD_INPUTS.json',inputs())
deps=json.loads((R/'remote-dependencies.json').read_text())
for item in deps['files']:
    item.update(record(S/item['path'],S))
    assert item['gitBlobSha1']==item['remoteBlob']
save(D/'FIXED_MAIN_DEPENDENCIES.json',deps)
for folder in ['server/GS/PlayerPreCheckerLeaves','tests/GsPlayerPreCheckerLeaves']:
    for p in (S/folder).iterdir():
        if p.is_file() and p.suffix in ['.cs','.csproj']:
            dst=O/p.relative_to(S);dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,dst)
artifacts=[]
for cfg in ['Debug','Release']:
    for p in sorted((S/f'tests/GsPlayerPreCheckerLeaves/bin/{cfg}/net8.0').iterdir()):
        if p.suffix in ['.dll','.pdb','.json']:artifacts.append(record(p,R))
assert len([x for x in artifacts if x['path'].endswith('.dll')])==10
assert len([x for x in artifacts if x['path'].endswith('.pdb')])==10
save(D/'ARTIFACTS.json',{'note':'Actual files retained at candidate-relative paths. Debug and Release each contain the executable plus four dependency DLL/PDB pairs. Runtime/deps JSON is also retained. Binary files are not Git source overlays.','files':artifacts})
closure=json.loads((D/'PDB_CLOSURE.json').read_text());assert len(closure['assemblies'])==10
for cfg in ['Debug','Release']:
    log=(R/f'logs/run-{cfg}.log').read_text();assert log.endswith('RESULT 71 passed, 0 failed\n')
    build=(R/f'logs/build-{cfg}.log').read_text();assert '0 Warning(s)' in build and '0 Error(s)' in build
neg=json.loads((R/'logs/negatives.json').read_text());assert len(neg['mutations'])==18 and neg['restoredSourceMatches']
assert neg['originalSha256']==hashlib.sha256((S/'server/GS/PlayerPreCheckerLeaves/Recovered_PlayerPreCheckerLeaves.cs').read_bytes()).hexdigest()
(D/'logs').mkdir(exist_ok=True)
for p in (R/'logs').iterdir():
    if p.is_file():shutil.copyfile(p,D/'logs'/p.name)
for name in ['run.sh','verify_source.py','negative.py','audit_pdb.py','seal.py']:
    shutil.copyfile(R/name,D/name)
files=[record(p,O) for p in sorted(O.rglob('*')) if p.is_file()]
manifest={'repository':'balbalbal-tech/xinWuLin','baseCommit':deps['commit'],'allowedExisting':[],
          'scope':'New isolated PlayerPreCheckerLeaves module/tests and bounded evidence. No dependency edits, Host integration, full Player segment/visit eligibility, task-owner rebinding, network or chat lifecycle. No Git or Library writes performed.',
          'fileCount':len(files),'totalBytes':sum(x['bytes'] for x in files),'files':files}
save(R/'OVERLAY_MANIFEST.json',manifest)
save(R/'FINAL_MANIFEST.json',files)
allfiles=[]
for root in [S,R/'logs']:
    for p in sorted(root.rglob('*')):
        if p.is_file():allfiles.append(record(p,R))
save(R/'RETAINED_FILES.json',{'note':'Retained build inputs, generated PDB documents, object outputs, actual binaries and logs. Excludes SDK home/cache and the separately sealed overlay.','files':allfiles})
print('FROZEN',len(files),'overlay files;',len(artifacts),'runtime artifact files;',len(closure['assemblies']),'DLL/PDB pairs;',len(closure['uniqueDocuments']),'PDB documents')
for name in ['OVERLAY_MANIFEST.json','FINAL_MANIFEST.json','RETAINED_FILES.json']: print(name,hashlib.sha256((R/name).read_bytes()).hexdigest())
