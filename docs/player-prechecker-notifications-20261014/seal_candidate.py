"""Seal retained evidence only. No SDK, Git write or original GS execution."""
from pathlib import Path
import hashlib,json,ast,shutil,xml.etree.ElementTree as ET
R=Path(__file__).resolve().parent;S=R/'source';O=R/'overlay';D=O/'docs/player-prechecker-notifications-20261014'
sha=lambda b:hashlib.sha256(b).hexdigest()
git=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def record(p,base):
 b=p.read_bytes();return {'path':str(p.relative_to(base)),'bytes':len(b),'sha256':sha(b),'gitBlobSha1':git(b)}
def save(p,v):p.write_text(json.dumps(v,indent=2)+'\n')
inputs=json.loads((R/'before-final-build.json').read_text());assert len(inputs)==52
for x in inputs:
 p=S/x['path'];b=p.read_bytes();assert sha(b)==x['sha256'] and git(b)==x['gitBlobSha1'] and len(b)==x['bytes']
 if p.suffix=='.csproj':
  assert [n.get('Include') for n in ET.parse(p).iter('ProjectReference')]==x['projectReferences']
  assert [n.get('Include') for n in ET.parse(p).iter('Compile')]==x['explicitCompileIncludes']
receipt=json.loads((R/'fixed-main-receipt.json').read_text());deps=json.loads((R/'DEPENDENCIES.json').read_text());assert len(deps)==len(receipt['files'])==46
assert {x['path'] for x in deps}=={x['path'] for x in receipt['files']}
for x in receipt['files']:
 b=x['content'].encode();assert b==(S/x['path']).read_bytes() and git(b)==x['sha']
closure=json.loads((D/'PDB_CLOSURE.json').read_text());assert len(closure['assemblies'])==44
for x in closure['assemblies']:
 assert sha((S/x['path']).read_bytes())==x['sha256'] and sha((S/x['path']).with_suffix('.pdb').read_bytes())==x['pdbSha256']
for x in closure['uniqueDocuments']:assert sha((S/x['path']).read_bytes())==x['sha256']
mutations=next(ast.literal_eval(n.value) for n in ast.parse((R/'negative.py').read_text()).body if isinstance(n,ast.Assign) and any(isinstance(a,ast.Name) and a.id=='mutations' for a in n.targets))
negatives=json.loads((R/'logs/negatives.json').read_text());assert len(mutations)==len(negatives)==24
source=(S/'server/GS/PlayerPreCheckerNotifications/Recovered_PlayerPreCheckerNotifications.cs').read_text()
for (name,before,after,failure),x in zip(mutations,negatives,strict=True):
 assert x['mutation']==name and x['expectedFailure']==failure and x['buildExit']==0 and x['runExit']==1
 assert source.count(before)==1 and sha(source.replace(before,after).encode())==x['sourceSha256']
 assert 'Build succeeded.' in (R/f'logs/negative-{name}-build.log').read_text()
 assert f'FAIL {failure}:' in (R/f'logs/negative-{name}-run.log').read_text()
outputs=[]
for cfg in ('Debug','Release'):
 build=(R/f'logs/build-{cfg}.log').read_text();run=(R/f'logs/run-{cfg}.log').read_text()
 assert 'Build succeeded.' in build and '0 Warning(s)' in build and '0 Error(s)' in build
 assert run.endswith('RESULT 63 passed, 0 failed\n') and len(run.splitlines())==64
 folder=S/f'tests/GsPlayerPreCheckerNotifications/bin/{cfg}/net8.0'
 assert sha((folder/'GsPlayerPreCheckerNotifications.dll').read_bytes())==(R/f'logs/dll-{cfg}.sha256').read_text().split()[0]
 outputs.extend(record(p,S) for p in sorted(folder.iterdir()) if p.suffix in ('.dll','.pdb'))
shutdown=(R/'logs/shutdown.log').read_text();assert 'MSBuild server shut down successfully.' in shutdown and 'VB/C# compiler server shut down successfully.' in shutdown
# Previous packages are immutable inputs, not republished overlay content.
frozen=[]
for name,expected in [('player-task-setter','e5555a182357eaed38db9112a1dec9eaa6e12333dfa67e3c702820c7946a6e50'),('player-task-state-binding','7e443e5c4ac71edc67796f1401ad18cf973cce1c944f25f70ba7c846e69e14c6'),('player-prechecker-leaf','5a0387b6218bc761b85854157ee543925c5e8c532558f650401c71a831ceb50f'),('player-runtime-state-leaf','76577311916e21cdf6d2876e7840f2807935f5b1de23618684201c105451f5ce'),('player-prechecker-segments','166f22f935fedbb4d2bdbdc946a80a4f5a14013eccb1c062e8266dee6ee78c88')]:
 root=R.parent/(name+'-candidate');manifest=root/'FINAL_MANIFEST.json';assert sha(manifest.read_bytes())==expected
 rows=json.loads(manifest.read_text());actual={str(p.relative_to(root/'overlay')) for p in (root/'overlay').rglob('*') if p.is_file()};assert actual=={x['path'] for x in rows}
 for x in rows:assert sha((root/'overlay'/x['path']).read_bytes())==x['sha256']
 frozen.append({'candidate':name,'manifestSha256':expected,'files':len(rows),'exactOverlayUnchanged':True})
save(D/'FROZEN_INPUTS_UNCHANGED.json',frozen)
new=[]
for directory in ('server/GS/PlayerPreCheckerNotifications','tests/GsPlayerPreCheckerNotifications'):
 for p in sorted((S/directory).iterdir()):
  if p.is_file() and p.suffix in ('.cs','.csproj','.md'):
   rel=p.relative_to(S);dest=O/rel;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,dest);new.append(str(rel))
assert len(new)==6
for name in ('study',):
 root=R/name;pins=json.loads((root/'PINS.json').read_text())
 for x in pins['files']:
  b=(root/x['path']).read_bytes();assert sha(b)==x['sha256'] and len(b)==x['bytes'];dest=D/'evidence'/name/x['path'];dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(b)
 shutil.copyfile(root/'PINS.json',D/'evidence'/name/'PINS.json')
for name in ('run.sh','negative.py','audit_pdb.py','verify_source.py','snapshot_inputs.py','seal_candidate.py'):shutil.copyfile(R/name,D/name)
shutil.copytree(R/'logs',D/'logs',dirs_exist_ok=True)
shutil.copyfile(R/'DEPENDENCIES.json',D/'FIXED_MAIN_DEPENDENCIES.json');shutil.copyfile(R/'fixed-main-receipt.json',D/'FIXED_MAIN_READBACK.json')
sdk=Path('/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet')
save(D/'BUILD_INPUTS.json',{'sourceRoot':str(S),'fixedDependencyRef':receipt['ref'],'sourceFiles':inputs,'newOverlaySourceAndReadmeFiles':new,'retainedOutputs':outputs,'toolchain':{'path':str(sdk),'sha256':sha(sdk.read_bytes()),'expectedSdkVersionFromPath':'8.0.425','targetFramework':'net8.0'},'buildControls':{'configurations':['Debug','Release'],'maxCpuCount':1,'nodeReuse':False,'useSharedCompilation':False,'offlineNuGetConfig':'NuGet.Config','warningsAsErrors':True,'checkedArithmetic':True},'sourceChangedAfterFinalBuild':False,'all46DependencyFilesMatchOfficialBytes':True})
manifest=[record(p,O) for p in sorted(O.rglob('*')) if p.is_file()]
assert not any('/bin/' in x['path'] or '/obj/' in x['path'] for x in manifest)
for x in manifest:(O/x['path']).read_bytes().decode('utf-8')
save(R/'FINAL_MANIFEST.json',manifest)
seal={'status':'sealed author candidate; independent review and parent publication approval remain separate','manifestPath':str(R/'FINAL_MANIFEST.json'),'manifestSha256':sha((R/'FINAL_MANIFEST.json').read_bytes()),'fileCount':len(manifest),'totalBytes':sum(x['bytes'] for x in manifest),'newSourceAndReadmeFiles':new,'fixedDependencyRef':receipt['ref'],'debugPassed':63,'releasePassed':63,'semanticMutationsKilled':24,'dllPdbBindingsVerified':len(closure['assemblies']),'uniquePdbSourceDocumentsVerified':len(closure['uniqueDocuments']),'finalInputsVerified':52,'fixedDependencyFiles':46,'sourceAsmRanges':7,'sourceAsmBytes':1054,'completeFunctionBytes':226,'recoveredFunctions':2,'closedCallerNotificationSites':4,'remainingDirectBusinessAndDateSites':6,'firstZeroSenderNormalSkip':True,'secondZeroStillInvoked':True,'originalGsExecuted':False,'scope':'Two complete native-PC notification bodies and thin same-memory/sender composition with frozen segment runner. Actual sender resolution/transport, three business calls, three date calls and remaining lifecycle boundaries remain mandatory. No mobile translation, Host, clock sampling, DB fill or field business-name inference.'}
save(R/'CANDIDATE_SEAL.json',seal);print(json.dumps(seal,indent=2))
