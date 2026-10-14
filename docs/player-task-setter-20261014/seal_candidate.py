"""Seal retained source, logs and proof artifacts without running the SDK or GS."""
from pathlib import Path
import ast,hashlib,json,shutil,xml.etree.ElementTree as ET
R=Path(__file__).resolve().parent;S=R/'source';O=R/'overlay';D=O/'docs/player-task-setter-20261014'
def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def record(p,base):
 b=p.read_bytes();return {'path':str(p.relative_to(base)),'bytes':len(b),'sha256':sha(b),'gitBlobSha1':blob(b)}
def save(p,data):p.write_text(json.dumps(data,indent=2)+'\n')
inputs=json.loads((R/'before-final-build.json').read_text())
for x in inputs:
 p=S/x['path'];b=p.read_bytes()
 assert len(b)==x['bytes'] and sha(b)==x['sha256'] and blob(b)==x['gitBlobSha1'],x['path']
 if 'projectReferences' in x:assert [n.get('Include') for n in ET.parse(p).iter('ProjectReference')]==x['projectReferences']
closure=json.loads((D/'PDB_CLOSURE.json').read_text())
assert len(closure['assemblies'])==8 and len(closure['uniqueDocuments'])==28
for a in closure['assemblies']:
 assert sha((S/a['path']).read_bytes())==a['sha256']
 assert sha((S/a['path']).with_suffix('.pdb').read_bytes())==a['pdbSha256']
for d in closure['uniqueDocuments']:assert sha((S/d['path']).read_bytes())==d['sha256']
negatives=json.loads((R/'logs/negatives.json').read_text())
tree=ast.parse((R/'negative.py').read_text())
mutations=next(ast.literal_eval(n.value) for n in tree.body if isinstance(n,ast.Assign) and any(isinstance(t,ast.Name) and t.id=='mutations' for t in n.targets))
original=(S/'server/GS/PlayerTaskSetter/Recovered_PlayerTaskSetter.cs').read_text()
assert len(mutations)==len(negatives)==12
for (name,before,after,expected),x in zip(mutations,negatives,strict=True):
 assert original.count(before)==1 and x['mutation']==name and x['expectedFailure']==expected
 assert sha(original.replace(before,after).encode())==x['sourceSha256']
 build=(R/f'logs/negative-{name}-build.log').read_text();run=(R/f'logs/negative-{name}-run.log').read_text()
 assert x['buildExit']==0 and x['runExit']==1 and 'Build succeeded.' in build and '0 Error(s)' in build
 assert 'FAIL '+expected+':' in run
for cfg in ('Debug','Release'):
 build=(R/f'logs/build-{cfg}.log').read_text();run=(R/f'logs/run-{cfg}.log').read_text()
 assert 'Build succeeded.' in build and '0 Warning(s)' in build and '0 Error(s)' in build
 assert run.endswith('RESULT 49 passed, 0 failed\n') and len(run.splitlines())==50
 assert sha((S/f'tests/GsPlayerTaskSetter/bin/{cfg}/net8.0/GsPlayerTaskSetter.dll').read_bytes())==(R/f'logs/dll-{cfg}.sha256').read_text().split()[0]
assert 'MSBuild server shut down successfully.' in (R/'logs/shutdown.log').read_text()
assert 'VB/C# compiler server shut down successfully.' in (R/'logs/shutdown.log').read_text()
# Preserve the complete original study pin set in evidence, with source bytes
# under documentation-only names. None of this reference code is compiled.
study=R.parent/'player-task-setter-study';study_pins=json.loads((study/'PINS.json').read_text())
for x in study_pins['files']:assert sha(Path(x['path']).read_bytes())==x['sha256']
shutil.copyfile(study/'PINS.json',D/'evidence/ORIGINAL_STUDY_PINS.json')
shutil.copyfile(study/'CALLS.json',D/'evidence/ORIGINAL_CALLS.json')
shutil.copyfile(study/'source/Recovered_PlayerChild3a8.cs',D/'evidence/Recovered_PlayerChild3a8.reference.txt')
for x in json.loads((D/'evidence/PRECISION_PINS.json').read_text())['files']:assert sha(Path(x['path']).read_bytes())==x['sha256']
# Only four NEW project/source paths are candidates for publication. Existing
# source dependencies and the offline NuGet.Config stay in the local input tree.
newpaths=[x['path'] for x in inputs if x['path'].startswith(('server/GS/PlayerTaskSetter/','tests/GsPlayerTaskSetter/'))]
assert len(newpaths)==4
for path in newpaths:
 dest=O/path;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(S/path,dest)
for name in ('run.sh','negative.py','audit_pdb.py','verify_source.py','seal_candidate.py'):
 shutil.copyfile(R/name,D/name)
shutil.copytree(R/'logs',D/'logs',dirs_exist_ok=True)
outputs=[]
for cfg in ('Debug','Release'):
 for p in sorted((S/f'tests/GsPlayerTaskSetter/bin/{cfg}/net8.0').iterdir()):
  if p.suffix in ('.dll','.pdb'):outputs.append(record(p,S))
sdk=Path('/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet')
save(D/'BUILD_INPUTS.json',{
 'note':'Final retained compiler inputs rechecked byte-for-byte against before-final-build.json. This seal did not invoke the SDK. Generated compiler source is separately covered by PDB_CLOSURE.json. SDK path identifies the retained toolchain used by the archived scripts; no new SDK version query was run.',
 'sourceRoot':str(S),'fixedMainDependencyRef':'260ac26e1c9de649b2320e49d664c5902c2663c8',
 'toolchain':{'path':str(sdk),'sha256':sha(sdk.read_bytes()),'expectedSdkVersionFromPath':'8.0.425','targetFramework':'net8.0'},
 'sourceFiles':inputs,'newOverlaySourceFiles':newpaths,'retainedOutputs':outputs,
 'buildControls':{'configurations':['Debug','Release'],'maxCpuCount':1,'nodeReuse':False,'useSharedCompilation':False,'offlineNuGetConfig':'NuGet.Config','warningsAsErrors':True,'checkedArithmetic':True},
 'commandsArchive':['run.sh','negative.py'],'sourceChangedAfterFinalBuild':False})
# This file deliberately lives outside overlay so the manifest has no self hash.
manifest=[record(p,O) for p in sorted(O.rglob('*')) if p.is_file()]
assert not any('/bin/' in x['path'] or '/obj/' in x['path'] for x in manifest)
save(R/'FINAL_MANIFEST.json',manifest)
save(R/'CANDIDATE_SEAL.json',{
 'status':'sealed author candidate; independent review and parent publication approval remain required',
 'manifestPath':str(R/'FINAL_MANIFEST.json'),'manifestSha256':sha((R/'FINAL_MANIFEST.json').read_bytes()),
 'fileCount':len(manifest),'totalBytes':sum(x['bytes'] for x in manifest),'newSourceFiles':newpaths,
 'fixedDependencyRef':'260ac26e1c9de649b2320e49d664c5902c2663c8',
 'debugPassed':49,'releasePassed':49,'semanticMutationsKilled':12,'dllPdbBindingsVerified':8,'uniquePdbSourceDocumentsVerified':28,
 'asmSlicesVerified':8,'originalElfBytesVerified':1693,'sdkInvokedDuringSeal':False,'originalGsExecuted':False,
 'scope':'Isolated source-derived Player task setter. Mandatory live providers. No Host, network, mobile mapping, persistence or Player visit integration. No Git or Library write.'})
print(json.dumps(json.loads((R/'CANDIDATE_SEAL.json').read_text()),indent=2))
