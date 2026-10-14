"""Seal the retained finite scalar candidate; no SDK or original GS execution."""
from pathlib import Path
import hashlib,json,ast,shutil,xml.etree.ElementTree as ET
R=Path(__file__).resolve().parent;S=R/'source';O=R/'overlay';D=O/'docs/player-runtime-state-leaf-20261014'
def sha(b):return hashlib.sha256(b).hexdigest()
def git(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def record(p,base):
 b=p.read_bytes();return {'path':str(p.relative_to(base)),'bytes':len(b),'sha256':sha(b),'gitBlobSha1':git(b)}
def save(p,value):p.write_text(json.dumps(value,indent=2)+'\n')
inputs=json.loads((R/'before-final-build.json').read_text());assert len(inputs)==14
for x in inputs:
 b=(S/x['path']).read_bytes();assert sha(b)==x['sha256'] and len(b)==x['bytes'] and git(b)==x['gitBlobSha1']
 if 'projectReferences' in x:assert [n.get('Include') for n in ET.parse(S/x['path']).iter('ProjectReference')]==x['projectReferences']
closure=json.loads((D/'PDB_CLOSURE.json').read_text());assert len(closure['assemblies'])==10 and len(closure['uniqueDocuments'])==38
for x in closure['assemblies']:
 assert sha((S/x['path']).read_bytes())==x['sha256'] and sha((S/x['path']).with_suffix('.pdb').read_bytes())==x['pdbSha256']
for x in closure['uniqueDocuments']:assert sha((S/x['path']).read_bytes())==x['sha256']
root=ast.parse((R/'negative.py').read_text());mutations=next(ast.literal_eval(x.value) for x in root.body if isinstance(x,ast.Assign) and any(isinstance(n,ast.Name) and n.id=='mutations' for n in x.targets))
negatives=json.loads((R/'logs/negatives.json').read_text());assert len(negatives)==len(mutations)==18
source=(S/'server/GS/PlayerRuntimeStateLeaf/Recovered_PlayerRuntimeStateLeaf.cs').read_text()
for (name,before,after,failure),x in zip(mutations,negatives,strict=True):
 assert x['mutation']==name and x['expectedFailure']==failure and x['buildExit']==0 and x['runExit']==1
 assert source.count(before)==1 and sha(source.replace(before,after).encode())==x['sourceSha256']
 assert 'Build succeeded.' in (R/f'logs/negative-{name}-build.log').read_text()
 assert f'FAIL {failure}:' in (R/f'logs/negative-{name}-run.log').read_text()
outputs=[]
for cfg in ('Debug','Release'):
 b=(R/f'logs/build-{cfg}.log').read_text();run=(R/f'logs/run-{cfg}.log').read_text()
 assert 'Build succeeded.' in b and '0 Warning(s)' in b and '0 Error(s)' in b and run.endswith('RESULT 54 passed, 0 failed\n') and len(run.splitlines())==55
 folder=S/f'tests/GsPlayerRuntimeStateLeaf/bin/{cfg}/net8.0'
 assert sha((folder/'GsPlayerRuntimeStateLeaf.dll').read_bytes())==(R/f'logs/dll-{cfg}.sha256').read_text().split()[0]
 outputs.extend(record(p,S) for p in sorted(folder.iterdir()) if p.suffix in ('.dll','.pdb'))
shutdown=(R/'logs/shutdown.log').read_text();assert 'MSBuild server shut down successfully.' in shutdown and 'VB/C# compiler server shut down successfully.' in shutdown
newpaths=[x['path'] for x in inputs if x['path'].startswith(('server/GS/PlayerRuntimeStateLeaf/','tests/GsPlayerRuntimeStateLeaf/'))];assert len(newpaths)==4
for path in newpaths:
 dest=O/path;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(S/path,dest)
pins=json.loads((R/'study/PINS.json').read_text())
for x in pins['files']:
 p=R/'study'/x['path'];b=p.read_bytes();assert sha(b)==x['sha256'] and len(b)==x['bytes'];dest=D/'evidence/study'/x['path'];dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(b)
shutil.copyfile(R/'study/PINS.json',D/'evidence/study/PINS.json')
for name in ('run.sh','negative.py','audit_pdb.py','verify_source.py','seal_candidate.py'):shutil.copyfile(R/name,D/name)
shutil.copytree(R/'logs',D/'logs',dirs_exist_ok=True)
for sourceName,destName in [('DEPENDENCIES.json','FIXED_MAIN_DEPENDENCIES.json'),('fixed-main-receipt.json','FIXED_MAIN_READBACK.json')]:shutil.copyfile(R/sourceName,D/destName)
sdk=Path('/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet')
save(D/'BUILD_INPUTS.json',{'note':'Fourteen final source/project/config inputs unchanged from their pre-final snapshot; generated compiler source is separately covered by PDB closure. All9 existing dependency sources/projects are the exact fixed-main official bytes.','sourceRoot':str(S),'fixedDependencyRef':'66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4','sourceFiles':inputs,'newOverlaySourceFiles':newpaths,'retainedOutputs':outputs,'toolchain':{'path':str(sdk),'sha256':sha(sdk.read_bytes()),'expectedSdkVersionFromPath':'8.0.425','targetFramework':'net8.0'},'buildControls':{'configurations':['Debug','Release'],'maxCpuCount':1,'nodeReuse':False,'useSharedCompilation':False,'offlineNuGetConfig':'NuGet.Config','warningsAsErrors':True,'checkedArithmetic':True},'sourceChangedAfterFinalBuild':False})
manifest=[record(p,O) for p in sorted(O.rglob('*')) if p.is_file()]
assert not any('/bin/' in x['path'] or '/obj/' in x['path'] for x in manifest)
for x in manifest:(O/x['path']).read_bytes().decode('utf-8')
save(R/'FINAL_MANIFEST.json',manifest)
seal={'status':'sealed author candidate; independent review and parent publication approval remain separate','manifestPath':str(R/'FINAL_MANIFEST.json'),'manifestSha256':sha((R/'FINAL_MANIFEST.json').read_bytes()),'fileCount':len(manifest),'totalBytes':sum(x['bytes'] for x in manifest),'newSourceFiles':newpaths,'fixedDependencyRef':'66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4','debugPassed':54,'releasePassed':54,'semanticMutationsKilled':18,'dllPdbBindingsVerified':10,'uniquePdbSourceDocumentsVerified':38,'finalInputsVerified':14,'asmRangesVerified':6,'originalElfBytesVerified':576,'runtimeRecoveredFunctionBytes':333,'signed16ExhaustiveDomainSize':65536,'exhaustiveArithmeticTestsWithin54':2,'originalGsExecuted':False,'scope':'Four isolated read-only raw-pool/resolver/mask/scalar entries over unchanged exact-width memory interface. No production provider, pool membership substitution, movement snapshot, Host, scheduling, caller accumulator store/clamp, network, task or complete Player-visit integration.'}
save(R/'CANDIDATE_SEAL.json',seal);print(json.dumps(seal,indent=2))
