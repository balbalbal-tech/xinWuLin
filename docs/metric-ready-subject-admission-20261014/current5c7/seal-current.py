from pathlib import Path
import json,hashlib,shutil,datetime
R=Path(__file__).resolve().parent;H=R.parent/'mobile-ready-subject-admission-candidate';S=R/'source'
def sha(b):return hashlib.sha256(b).hexdigest()
def rec(p,base):
 b=p.read_bytes();return dict(path=str(p.relative_to(base)),bytes=len(b),sha256=sha(b),gitBlobSha1=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest())
def put(name,value):(R/name).write_text(json.dumps(value,indent=2)+'\n')
assert not (R/'CANDIDATE_SEAL.json').exists()
current=json.loads((R/'CURRENT_INPUTS.json').read_text())['files']
for x in current:assert rec(S/x['path'],S)==x,x['path']
put('FINAL_INPUTS_UNCHANGED.json',dict(count=len(current),manifestSha256=sha((R/'CURRENT_INPUTS.json').read_bytes()),allBytesUnchangedAfterBuild=True))
results={}
for cfg in ['Debug','Release']:
 p=R/f'results-current-MobileRepeatedProfile-{cfg}/RESULT.json';result=json.loads(p.read_text());assert result['status']=='PASS' and result['checks']==70
 log=R/f'logs/current-MobileRepeatedProfile-{cfg}-build.log';v=log.read_text();assert '0 Warning(s)' in v and '0 Error(s)' in v and 'Build succeeded.' in v
 run=R/f'logs/current-MobileRepeatedProfile-{cfg}-run.log';assert '"status":"PASS","checks":70' in run.read_text()
 results[cfg]=dict(checks=70,status='PASS',buildWarnings=0,buildErrors=0,result=rec(p,R),buildLog=rec(log,R),runLog=rec(run,R))
pdb=json.loads((R/'PDB_CLOSURE.json').read_text());changed='client/Networking/MobileBootstrap/MobileBootstrapClient.cs';doc=next(x for x in pdb['uniqueDocuments'] if x['path']==changed);assert doc['sha256']=='4d4f3521021e7554857e0d88c2d9c4644da0f58d0981ec9adae1a82e76b809ab'
assert len([x for x in pdb['assemblies'] if changed in x['documents']])==2
put('CURRENT_VALIDATION.json',dict(status='CURRENT_DEPENDENCY_VALIDATED_AWAITING_FINAL_INDEPENDENT_REVIEW',commit='5c7dae29cc89c404365377898685b583607a3adf',driverSession=66760,driverExitCode=0,runs=results,pdbCounts=pdb['counts'],facadeDocument=doc,otherFiveSuites='No rerun: explicit Compile and physical PDB closure do not contain changed document; all source bytes in their closure unchanged. Historical Debug/Release and directed negative evidence retained.',sdkRunning=False))
hm=json.loads((H/'FINAL_MANIFEST.json').read_text());rm=json.loads((H/'RETAINED_MANIFEST.json').read_text())
for x in hm['files']:assert rec(H/'overlay'/x['path'],H/'overlay')==x,x['path']
# Recheck every historical retained pin without editing the history tree.
retained=rm['files'] if isinstance(rm,dict) else rm
for x in retained:
 p=H/x['path'];b=p.read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'],x['path']
put('HISTORICAL_BINDING.json',dict(candidate='mobile-ready-subject-admission-candidate',publishFiles=len(hm['files']),publishManifestSha256=sha((H/'FINAL_MANIFEST.json').read_bytes()),retainedFiles=len(retained),retainedManifestSha256=sha((H/'RETAINED_MANIFEST.json').read_bytes()),allHistoricalPublishAndRetainedPinsRechecked=True,historicalSourceChanged=False,historicalReportCorrection='The prior report generalized client-only exclusion too broadly. MobileRepeatedProfile directly compiles the facade through client/Networking/**/*.cs; its historical runs used the previous facade. This current appendix supplies both reruns against official5c7; the other five test closures genuinely exclude that file.'))
(R/'APPENDIX_REPORT.md').write_text('''# Ready admission: current5c7 dependency reconciliation

This appendix controls the current-base acceptance claim. The original71-file package remains unchanged historical evidence. Its report generalized the exclusion of later client-only changes too broadly: MobileRepeatedProfile directly compiles client/Networking/**/*.cs and its test DLL contains MobileBootstrapClient.cs. The other five tested entry projects and Host production do not compile that facade. See IMPACT.json for explicit compile directives and actual physical PDB document membership.

## Exact source change

The new bounded448-input tree reuses447 bytes-identical historical Ready inputs and replaces only client/Networking/MobileBootstrap/MobileBootstrapClient.cs with official main5c7dae29cc89c404365377898685b583607a3adf bytes. SHA2564d4f3521021e7554857e0d88c2d9c4644da0f58d0981ec9adae1a82e76b809ab, Git blob6c326de5d0e761364d9676570e4478187d93e0fe. The base64 official receipt was independently decoded and its byte count/SHA256/blob recomputed. The current official Host preimage was also independently decoded and remains exactly the original Ready production preimage. The fixture is a bounded restored closure, not a full main checkout. No additional Ready implementation, test expectation or published client source modification is introduced.

## Minimal current validation

Only MobileRepeatedProfile is affected. Debug and Release each rebuilt with0 warnings/errors and executed70 passing assertions against the actual Host TCP/facade chain. No claim of Godot renderer execution is made. The independent candidate-owned CLI home, NuGet and temp, m1, node reuse disabled and shared compilation disabled were used. Session66760 ended naturally with exit0 and SDK was released. No other five-suite rerun or new mutation was needed: their actual compiled source closure is unchanged. The original real baseline, new93/backing221 and other three suite double-configuration results, three compiled directed negatives and restored two-suite double-configuration results remain historical evidence with unchanged bytes.

PDB_CLOSURE.json binds both current test output folders to actual DLL/PDB identities and every physical document checksum, including the current official facade in each test assembly. CURRENT_VALIDATION.json contains exact counts and logs. The original71 publication/6331 retained pins are rechecked in HISTORICAL_BINDING.json. This appendix adds evidence, not production scope: Metric admission remains delayed until Ready with exact owned-subject rollback, unchanged activation/cursor, and unchanged canonical identity preparation. Full original Ready services, native occupancy, ordinary82 production, cross-world transitions, combat and checker scheduling remain outside scope.

The combined publication overlay contains the original71 byte-for-byte plus this appendix; it does not republish the already-official client facade. Independent final review is a separate gate.
''')
O=R/'overlay';O.mkdir();
for x in hm['files']:
 dst=O/x['path'];dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(H/'overlay'/x['path'],dst)
D=O/'docs/metric-ready-subject-admission-20261014/current5c7';D.mkdir()
names=['APPENDIX_REPORT.md','OFFICIAL_CURRENT_INPUT.json','OFFICIAL_CURRENT_PREIMAGE.json','CURRENT_INPUTS.json','INPUT_DELTA.json','IMPACT.json','PDB_CLOSURE.json','CURRENT_VALIDATION.json','FINAL_INPUTS_UNCHANGED.json','HISTORICAL_BINDING.json','env.sh','run-current.sh','audit_pdb.py','seal-current.py']
for name in names:shutil.copyfile(R/name,D/name)
for p in sorted((R/'logs').glob('*.log')):
 (D/'logs').mkdir(exist_ok=True);shutil.copyfile(p,D/'logs'/p.name)
for cfg in ['Debug','Release']:
 (D/'results').mkdir(exist_ok=True);shutil.copyfile(R/f'results-current-MobileRepeatedProfile-{cfg}/RESULT.json',D/f'results/MobileRepeatedProfile-{cfg}.json')
files=[rec(p,O) for p in sorted(O.rglob('*')) if p.is_file()]
put('FINAL_MANIFEST.json',dict(status='frozen combined historical71 plus current5c7 dependency appendix awaiting independent review',baseCommit='5c7dae29cc89c404365377898685b583607a3adf',historicalFiles=len(hm['files']),appendixFiles=len(files)-len(hm['files']),files=files))
# Retain local build source/physical artifacts and published evidence; exclude CLI caches and synthetic save stores.
ret=[]
for folder in ['source','overlay','logs']:
 for p in sorted((R/folder).rglob('*')):
  if p.is_file():ret.append(rec(p,R))
for name in names+['FINAL_MANIFEST.json']:
 p=R/name;ret.append(rec(p,R))
for cfg in ['Debug','Release']:ret.append(rec(R/f'results-current-MobileRepeatedProfile-{cfg}/RESULT.json',R))
put('RETAINED_MANIFEST.json',dict(note='Local current-source build evidence plus combined overlay. Historical retained6331 are separately immutable and bound by HISTORICAL_BINDING; no duplicate historical bin tree.',files=sorted(ret,key=lambda x:x['path'])))
put('CANDIDATE_SEAL.json',dict(status='FROZEN_CURRENT_APPENDIX_AWAITING_FINAL_REVIEW',frozenUtc=datetime.datetime.now(datetime.timezone.utc).isoformat(),publishFiles=len(files),payloadBytes=sum(x['bytes'] for x in files),historicalFiles=len(hm['files']),appendixFiles=len(files)-len(hm['files']),finalManifestSha256=sha((R/'FINAL_MANIFEST.json').read_bytes()),retainedFiles=len(ret),retainedManifestSha256=sha((R/'RETAINED_MANIFEST.json').read_bytes()),sdkRunning=False,gitPerformed=False))
print((R/'CANDIDATE_SEAL.json').read_text())
