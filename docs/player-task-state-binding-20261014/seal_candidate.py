"""Package the independently reproducible retained author candidate. No SDK/GS."""
from pathlib import Path
import hashlib,json,shutil,ast,xml.etree.ElementTree as ET
R=Path(__file__).resolve().parent;S=R/'source';O=R/'overlay';D=O/'docs/player-task-state-binding-20261014'
def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def rec(p,base):
 b=p.read_bytes();return {'path':str(p.relative_to(base)),'bytes':len(b),'sha256':sha(b),'gitBlobSha1':blob(b)}
def save(p,x):p.write_text(json.dumps(x,indent=2)+'\n')
inputs=json.loads((R/'before-final-build.json').read_text());assert len(inputs)==17
for x in inputs:
 b=(S/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'] and blob(b)==x['gitBlobSha1']
 if 'projectReferences' in x:assert [n.get('Include') for n in ET.parse(S/x['path']).iter('ProjectReference')]==x['projectReferences']
closure=json.loads((D/'PDB_CLOSURE.json').read_text());assert len(closure['assemblies'])==12 and len(closure['uniqueDocuments'])==45
for a in closure['assemblies']:
 assert sha((S/a['path']).read_bytes())==a['sha256']
 assert sha((S/a['path']).with_suffix('.pdb').read_bytes())==a['pdbSha256']
for x in closure['uniqueDocuments']:assert sha((S/x['path']).read_bytes())==x['sha256']
tree=ast.parse((R/'negative.py').read_text())
mutations=next(ast.literal_eval(n.value) for n in tree.body if isinstance(n,ast.Assign) and any(isinstance(t,ast.Name) and t.id=='mutations' for t in n.targets))
source=(S/'server/GS/PlayerTaskStateBinding/Recovered_PlayerTaskStateBinding.cs').read_text();negatives=json.loads((R/'logs/negatives.json').read_text())
assert len(mutations)==len(negatives)==16
for (name,before,after,failure),x in zip(mutations,negatives,strict=True):
 assert x['mutation']==name and x['buildExit']==0 and x['runExit']==1 and x['expectedFailure']==failure
 assert source.count(before)==1 and sha(source.replace(before,after).encode())==x['sourceSha256']
 assert 'Build succeeded.' in (R/f'logs/negative-{name}-build.log').read_text()
 assert f'FAIL {failure}:' in (R/f'logs/negative-{name}-run.log').read_text()
outputs=[]
for cfg in ('Debug','Release'):
 build=(R/f'logs/build-{cfg}.log').read_text();run=(R/f'logs/run-{cfg}.log').read_text()
 assert 'Build succeeded.' in build and '0 Warning(s)' in build and '0 Error(s)' in build
 assert run.endswith('RESULT 62 passed, 0 failed\n') and len(run.splitlines())==63
 folder=S/f'tests/GsPlayerTaskStateBinding/bin/{cfg}/net8.0'
 assert sha((folder/'GsPlayerTaskStateBinding.dll').read_bytes())==(R/f'logs/dll-{cfg}.sha256').read_text().split()[0]
 fixture='Fixtures/taskid_status.original-base64.txt'
 assert (folder/fixture).read_bytes()==(S/'tests/GsPlayerTaskStateBinding'/fixture).read_bytes()
 outputs.extend(rec(p,S) for p in sorted(folder.glob('*')) if p.suffix in ('.dll','.pdb'))
 outputs.append(rec(folder/fixture,S))
assert 'MSBuild server shut down successfully.' in (R/'logs/shutdown.log').read_text()
assert 'VB/C# compiler server shut down successfully.' in (R/'logs/shutdown.log').read_text()
deps=json.loads((R/'DEPENDENCIES.json').read_text());assert deps['ref']=='66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4' and len(deps['files'])==11
for x in deps['files']:
 b=(S/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'] and blob(b)==x['gitBlobSha1']
newpaths=[x['path'] for x in inputs if x['path'].startswith(('server/GS/PlayerTaskStateBinding/','tests/GsPlayerTaskStateBinding/'))];assert len(newpaths)==5
for path in newpaths:
 dest=O/path;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(S/path,dest)
# Complete original38-file study closure, including reference-only source.
study=R/'study';pins=json.loads((study/'PINS.json').read_text())
for x in pins['files']:
 b=(study/x['path']).read_bytes();assert sha(b)==x['sha256'] and len(b)==x['bytes']
 dest=D/'evidence/study'/x['path'];dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(b)
shutil.copyfile(study/'PINS.json',D/'evidence/study/PINS.json')
# Keep the independent supplement intact, while carrying original binary-encoded
# table bytes once, as the test's verified ASCII base64 fixture.
for path in ('TABLE_GIT_SEARCH.md','TABLE_GIT_SEARCH_PINS.json','git-table-input/CONFIGURATION_PROJECT_FILES.json','git-table-input/TABLE_OBSERVATIONS.json','git-table-input/SEARCH_RECEIPT.json'):
 dest=D/'evidence/table-supplement'/path;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(study/path,dest)
for name in ('run.sh','negative.py','verify_source.py','audit_pdb.py','seal_candidate.py'):
 shutil.copyfile(R/name,D/name)
for sourceName,destName in [('DEPENDENCIES.json','FIXED_MAIN_DEPENDENCIES.json'),('fixed-main-receipt.json','FIXED_MAIN_READBACK.json'),('FIXTURE_EXPECTED.json','FIXTURE_EXPECTED.json')]:
 shutil.copyfile(R/sourceName,D/destName)
shutil.copytree(R/'logs',D/'logs',dirs_exist_ok=True)
sdk=Path('/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet')
save(D/'BUILD_INPUTS.json',{
 'note':'All17 final compiler/configuration/fixture inputs remain byte-identical to their pre-final snapshot. Generated source is separately checked through PDB_CLOSURE. Existing dependencies were reverified at fixed main66e79 after tests with no compiler input changes.',
 'sourceRoot':str(S),'fixedDependencyRef':deps['ref'],'sourceFiles':inputs,'newOverlaySourceFiles':newpaths,
 'toolchain':{'path':str(sdk),'sha256':sha(sdk.read_bytes()),'expectedSdkVersionFromPath':'8.0.425','targetFramework':'net8.0'},
 'buildControls':{'configurations':['Debug','Release'],'maxCpuCount':1,'nodeReuse':False,'useSharedCompilation':False,'offlineNuGetConfig':'NuGet.Config','warningsAsErrors':True,'checkedArithmetic':True},
 'retainedOutputs':outputs,'sourceChangedAfterFinalBuild':False})
manifest=[rec(p,O) for p in sorted(O.rglob('*')) if p.is_file()]
assert not any('/bin/' in x['path'] or '/obj/' in x['path'] for x in manifest)
for x in manifest:(O/x['path']).read_bytes().decode('utf-8') # prevents silent original fixture transcoding at publication
save(R/'FINAL_MANIFEST.json',manifest)
seal={'status':'sealed author candidate; independent review and parent publication approval remain separate','manifestPath':str(R/'FINAL_MANIFEST.json'),'manifestSha256':sha((R/'FINAL_MANIFEST.json').read_bytes()),'fileCount':len(manifest),'totalBytes':sum(x['bytes'] for x in manifest),'newSourceFiles':newpaths,'fixedDependencyRef':deps['ref'],'debugPassed':62,'releasePassed':62,'semanticMutationsKilled':16,'dllPdbBindingsVerified':12,'uniquePdbSourceDocumentsVerified':45,'finalInputsVerified':17,'asmRangesVerified':22,'originalElfBytesVerified':3632,'originalTableBytes':139423,'originalTableSha256':'703bb89236cf50c6eca0d72a5ed34180d9c9630925aed6c1c1244820ea66cbcd','expectedConfigSha256':'19fc447799cbffa749d8541642e0567619af36e4473a857cfd9aabce524f55ec','originalGsExecuted':False,'scope':'Separately owned task state and explicit owner binding; finite config load with mandatory table reader. Same-object shared memory, source prefixes, documented NEW completed-only gate and double-fault aggregation. Real source fixture via unchanged test-only KTabFile. No Host, network, mobile mapping, persistence or complete Player/mission integration. No Git or Library writes.'}
save(R/'CANDIDATE_SEAL.json',seal);print(json.dumps(seal,indent=2))
