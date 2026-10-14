"""Seal evidence without SDK, network, publication or changes to old candidates."""
from pathlib import Path
import json,hashlib,shutil,ast
R=Path(__file__).resolve().parent;S=R/'source';O=R/'overlay';D=O/'docs/owner-hp-wire-20261014'
sha=lambda b:hashlib.sha256(b).hexdigest()
git=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def save(p,v):p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(v,indent=2)+'\n')
def record(p,base):
 b=p.read_bytes();return {'path':str(p.relative_to(base)),'bytes':len(b),'sha256':sha(b),'gitBlobSha1':git(b)}
inputs=json.loads((R/'before-final-build.json').read_text())
for x in inputs:
 b=(S/x['path']).read_bytes();assert sha(b)==x['sha256'] and git(b)==x['gitBlobSha1'] and len(b)==x['bytes'],x['path']
index=json.loads((R/'evidence/BASELINE_INDEX.json').read_text());changes=[]
for p in sorted(S.rglob('*')):
 if not p.is_file() or any(x in ('bin','obj','.godot','assets','docs') for x in p.relative_to(S).parts):continue
 if p.suffix not in ('.cs','.csproj','.md','.ps1','.tscn'):continue
 rel=str(p.relative_to(S));b=p.read_bytes();h=git(b)
 if rel in index and index[rel]['sha']==h:continue
 dest=O/rel;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,dest)
 row=record(p,S);row['new']=rel not in index;row['preimageGitBlobSha1']=None
 if rel in index:
  before=R/'preimages'/rel;raw=before.read_bytes();assert git(raw)==index[rel]['sha'];row['preimageGitBlobSha1']=git(raw)
  dest=D/'preimages'/rel;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(before,dest)
 changes.append(row)
assert len(changes)==31 and sum(x['new'] for x in changes)==12
save(D/'CHANGE_SCOPE.json',changes)
# Actual final source artifacts, never merely project linkage.
from audit_outputs import load_closure
closure=load_closure()
for x in closure['assemblies']:
 p=S/x['path'];assert sha(p.read_bytes())==x['sha256'] and sha(p.with_suffix('.pdb').read_bytes())==x['pdbSha256']
for x in closure['identicalCopies']:
 p=S/x['path'];assert sha(p.read_bytes())==x['sha256'] and sha(p.with_suffix('.pdb').read_bytes())==x['pdbSha256']
for x in closure['uniqueDocuments']:assert sha((S/x['path']).read_bytes())==x['sha256'],x['path']
# Prove all six controls compile and fail the specific intended assertion.
tree=ast.parse((R/'negative.py').read_text());env={}
class Expand(ast.NodeTransformer):
 def visit_Name(self,node):return ast.copy_location(ast.Constant(env[node.id]),node) if node.id in env else node
for n in tree.body:
 if isinstance(n,ast.Assign) and len(n.targets)==1 and isinstance(n.targets[0],ast.Name) and n.targets[0].id in ('client','state','presentation','guard','mutations'):
  env[n.targets[0].id]=ast.literal_eval(Expand().visit(n.value))
mutations=env['mutations'];neg=json.loads((R/'logs/negatives.json').read_text());assert len(neg)==len(mutations)==6
for (name,path,before,after,expected),row in zip(mutations,neg,strict=True):
 source=(S/path).read_text();assert source.count(before)==1 and row['mutation']==name and row['expectedFailure']==expected
 assert sha(source.replace(before,after).encode())==row['mutatedSourceSha256'] and row['buildExit']==0 and row['runExit']!=0
 assert 'Build succeeded.' in (R/f'logs/negative-{name}-build.log').read_text()
 assert f'InvalidOperationException: {expected}' in (R/f'logs/negative-{name}-run.log').read_text()
results=[]
for cfg in ('Debug','Release'):
 for name in ('MobileAttributeAdmission','MobileAttributeAdmissionServer','MobileBootstrapPresentation','MobileBootstrapGodotControl','MobileMovementClient','MobileRepeatedClient','MobileRunAnimation','MobileClockContract','MobileNativePing','MobileRepeatedProfile','MobileDisconnectFaultCleanup','MobileMapSessionIsolation','MobileBootstrapHost','MobileTransportLifecycle','MobileDisconnectLifecycle','MobileMetricWire'):
  prefix='restored' if name=='MobileAttributeAdmission' else 'affected' if name in ('MobileDisconnectFaultCleanup','MobileMapSessionIsolation','MobileBootstrapHost','MobileTransportLifecycle','MobileDisconnectLifecycle','MobileMetricWire') else 'final'
  build=R/f'logs/{prefix}-{name}-build-{cfg}.log';run=R/f'logs/{prefix}-{name}-run-{cfg}.log'
  text=build.read_text();assert 'Build succeeded.' in text and '0 Warning(s)' in text and '0 Error(s)' in text
  lines=run.read_text().splitlines();last=lines[-1]
  assert 'PASS' in last or 'passed, 0 failed' in last,(name,last)
  if name=='MobileAttributeAdmission':assert json.loads(last)['checks']==128
  if name=='MobileAttributeAdmissionServer':assert last=='RESULT 33 passed, 0 failed'
  results.append({'configuration':cfg,'test':name,'buildLog':str(build.relative_to(R)),'runLog':str(run.relative_to(R)),'result':last})
 for p in (R/f'results-restored-MobileAttributeAdmission-{cfg}').glob('*.json'):
  dest=D/'results'/cfg/p.name;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,dest)
for cfg in ('Debug','ExportRelease'):
 text=(R/f'logs/Godot-final-{cfg}.log').read_text();assert 'Build succeeded.' in text and '0 Warning(s)' in text and '0 Error(s)' in text
report=json.loads((R/'godot-final/client/report.json').read_text());assert report['status']=='PASS' and report['initialHpText']=='100/100' and report['updatedHpText']=='75/100' and report['hpWidgetFill']==0.75 and report['heroCreationIdentityPreserved'] and report['actorReferencePreserved'] and report['displayServer']=='headless' and not report['visualPixelInspection']
host=json.loads((R/'godot-final/host/result-1.json').read_text());assert host['Slot']==2 and host['PendingCount']==0 and host['CacheHp']==75
for rel in ['client/report.json','host/result-1.json','godot.log','host.log']:
 dest=D/'godot-final'/rel;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(R/'godot-final'/rel,dest)
shutdown=(R/'logs/shutdown.log').read_text();assert 'MSBuild server shut down successfully.' in shutdown and 'VB/C# compiler server shut down successfully.' in shutdown
# Old sealed packages and physical retained outputs remain independent inputs.
frozen=[]
for name,expected in [('player-script-bridge','35214813a8cb9a32ef965f942f289f6399fe3213d831c8c9542582ce2cca72ba'),('player-prechecker-business-leaves','1224aa01221f7795a488f401dc6189bb71eb8a3b2142d1b91a74bd55702e49da')]:
 root=R.parent/(name+'-candidate');assert sha((root/'FINAL_MANIFEST.json').read_bytes())==expected
 rows=json.loads((root/'FINAL_MANIFEST.json').read_text())
 for x in rows:assert sha((root/'overlay'/x['path']).read_bytes())==x['sha256']
 for x in json.loads((root/'before-final-build.json').read_text()):assert sha((root/'source'/x['path']).read_bytes())==x['sha256']
 c=json.loads((root/f'overlay/docs/{name}-20261014/PDB_CLOSURE.json').read_text())
 for x in c['assemblies']:
  p=root/'source'/x['path'];assert sha(p.read_bytes())==x['sha256'] and sha(p.with_suffix('.pdb').read_bytes())==x['pdbSha256']
 for x in c['uniqueDocuments']:assert sha((root/'source'/x['path']).read_bytes())==x['sha256']
 frozen.append({'candidate':name,'manifestSha256':expected,'overlayFiles':len(rows),'retainedBuildAndPdbInputsUnchanged':True})
save(D/'FROZEN_INPUTS_UNCHANGED.json',frozen)
for directory in ('evidence','windows-launcher-validation','logs'):
 shutil.copytree(R/directory,D/directory,dirs_exist_ok=True)
for name in ['env.sh','run-suite.sh','run-affected-regressions.sh','run-final-primary.sh','run-godot.sh','build-godot.sh','snapshot_inputs.py','audit_outputs.py','audit_baseline.py','negative.py','seal_candidate.py','SERVER_HANDOFF.md','SERVER_SOURCE_PINS.json']:
 shutil.copyfile(R/name,D/name)
# Unchanged compile dependencies can be restored at this exact official commit.
changed={x['path'] for x in changes};deps=[]
for x in inputs:
 if x['path'] in changed or x['path']=='NuGet.Config':continue
 assert x['path'] in index and index[x['path']]['sha']==x['gitBlobSha1'],x['path']
 deps.append(dict(x,officialRef='6878b0d09b2ee02ed761c7eb71114d15914faf07'))
save(D/'DEPENDENCIES.json',{'repository':'balbalbal-tech/xinWuLin','ref':'6878b0d09b2ee02ed761c7eb71114d15914faf07','files':deps,'notStandalone':'Overlay requires the exact official baseline and existing original assets/native/maps. Full SDK, NuGet, native binaries, maps and assets are intentionally not packaged.'})
save(D/'BUILD_INPUTS.json',{'sourceRoot':str(S),'files':inputs,'sourceChangedAfterFinalPrimaryBuild':False,'generatedDocumentsVerifiedInPdbClosure':True,'configs':['Debug','Release','Godot Debug','Godot ExportRelease'],'semanticMutationsKilled':6,'dotnet':{'path':'/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet','sha256':sha(Path('/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet').read_bytes())},'allActualPdbBindings':len(closure['assemblies']),'copiedBindings':len(closure['identicalCopies']),'uniqueDocuments':len(closure['uniqueDocuments'])})
save(D/'TEST_RESULTS.json',{'status':'PASS for explicit fixture and bounded regressions','suiteRuns':results,'godot':report,'windows':json.loads((R/'windows-launcher-validation/VALIDATION.json').read_text()),'negativeControls':neg})
manifest=[record(p,O) for p in sorted(O.rglob('*')) if p.is_file()]
assert not any('/bin/' in x['path'] or '/obj/' in x['path'] or '/.godot/' in x['path'] for x in manifest)
for x in manifest:(O/x['path']).read_bytes().decode('utf-8')
save(R/'FINAL_MANIFEST.json',manifest)
seal={'status':'sealed author candidate; independent review and publication remain separate','manifestSha256':sha((R/'FINAL_MANIFEST.json').read_bytes()),'files':len(manifest),'totalBytes':sum(x['bytes'] for x in manifest),'sourceOverlayFiles':31,'newFiles':12,'modifiedPreimages':19,'fixedBaseRef':'6878b0d09b2ee02ed761c7eb71114d15914faf07','sdkShutdown':True,'socketChecksPerConfiguration':128,'serverChecksPerConfiguration':33,'suiteRuns':len(results),'semanticMutationsKilled':6,'godotHeadlessHp':'100/100 -> 75/100; actual widget fill 0.75; creation and actor references preserved','windowsRun':False,'scope':'Opt-in source-qualified checker fixture -> real socket -> mobile85 -> existing Godot HP widget; not combat, live Player state/scheduling, saved HP, arbitrary wire replay detection, or pixel visual acceptance.'}
save(R/'CANDIDATE_SEAL.json',seal);print(json.dumps(seal,indent=2))
