#!/usr/bin/env python3
"""Read-only final identity/fixture assertions and allowlisted public result derivation."""
import json,pathlib,hashlib,datetime,argparse
import verify_entry as v
v.RESULTS=json.loads((v.E/'RESULTS.json').read_text());baseline=json.loads((v.E/'EXPECTED_FINAL.json').read_text())
parser=argparse.ArgumentParser();parser.add_argument('--fixture-save',required=True);parser.add_argument('--fixture-admission',required=True);parser.add_argument('--fixture-world-sha',required=True);args=parser.parse_args();fixture=pathlib.Path(args.fixture_save).resolve();admission_path=pathlib.Path(args.fixture_admission).resolve()
admission=json.loads(admission_path.read_text());clone=v.P/'saves/configured-equipment-combat-normal-program'
original_admission_row=next(x for x in v.RESULTS if x['case']=='fixture-admission-isolated-clone')
v.record('fixture-original-state-unchanged',v.sha(fixture/'business-world.json')==args.fixture_world_sha and v.sha(admission_path)==original_admission_row['originalSha256'])
wire=json.loads((v.E/'program-godot-equipment-enabled-reconnect-wire.json').read_text());req=[x['safe'] for x in wire if x['direction']=='C'];res=[x['safe'] for x in wire if x['direction']=='S'];sources=set(admission['AllowedSources'])
v.record('fixture-wire-exact-allowed-sources-and-costs',len(req)==len(res)==2 and req[0]==req[1] and res[0]==res[1] and set(res[0]['configuredSourceOffer']['sourceSha256s'])==sources and res[0]['configuredSourceOffer']['version']==3 and res[0]['configuredSourceOffer']['bindingCount']==1 and all(r['configuredCombatSha256']==req[0]['configuredCombatSha256'] and r['rootMedicineSelectedVersion']==3 and r['skillCostConfigurationSha256'].lower()==v.sha(v.P/'host-equipment-fixture/config/runtime-skill-costs.json') for r in res))
v.record('fixture-all-production-binaries-unchanged',all(v.sha(v.P/'host-equipment-fixture'/n)==h for n,h in baseline.items()) and all(v.sha(v.P/'client-equipment-fixture/.godot/mono/temp/bin/Debug'/n)==h for n,h in baseline.items() if n.startswith(('Jianxia2.Client','Jianxia2.Shared'))))
inv=v.W/'config263-cloud/r2-fix/FINAL_SOURCE_INVENTORY.json';rows=json.loads(inv.read_text());mismatch=[r['path'] for r in rows if v.sha(v.SRC/r['path'])!=r['sha256']];identity=dict(sourceInventorySha256=v.sha(inv),filesVerified=len(rows),mismatches=mismatch,productionModifiedByThisProbe=False,checkedUtc=v.now());(v.E/'SOURCE_UNCHANGED.json').write_text(json.dumps(identity,indent=2)+'\n');v.record('final-production-source-unchanged',not mismatch and len(rows)==4303)
left=[]
for p in pathlib.Path('/proc').iterdir():
 if not p.name.isdigit():continue
 try:
  c=(p/'cmdline').read_bytes().split(b'\0');exe=c[0].decode(errors='replace')
  if ('dotnet' in pathlib.Path(exe).name or 'Godot' in pathlib.Path(exe).name) and any(str(v.P).encode() in x for x in c):left.append(int(p.name))
 except (FileNotFoundError,ProcessLookupError,PermissionError):pass
v.record('final-own-runtime-processes-stopped',not left)
v.verify_binaries();latest={x['case']:x for x in v.RESULTS};summary=dict(revision='r2',authoritativeBuildIdentitySha256=v.sha(v.W/'config263-cloud/root-build-r2/BUILD_IDENTITY.json'),status='PASS' if all(x['passed'] for x in latest.values()) else 'FAIL',uniqueLatestAssertions=len(latest),latestPassed=sum(x['passed'] for x in latest.values()),historicalFailedAttempts=sum(not x['passed'] for x in v.RESULTS),pending=[],sourceIdentity=identity,latest=list(latest.values()));(v.E/'FINAL_RESULT.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n')
# Public summary is derived, not a replacement for the retained actual command/log evidence.
pub=v.P/'release-safe';pub.mkdir(exist_ok=True)
fields={'case','passed','at','exitCode','directoryUnchanged','expectedError','connections','interrupted','originalConfigSha256','newConfigSha256','costManifestSha256','onlyChangedField','allowedAccountCount','allowedCharacterCount','allowedTemplateCount','allowedSourceSha256s'}
public={k:summary[k] for k in ['revision','authoritativeBuildIdentitySha256','status','uniqueLatestAssertions','latestPassed','historicalFailedAttempts','pending']};public['sourceIdentity']=identity;public['coreArtifactSha256']=baseline;public['latest']=[{k:val for k,val in row.items() if k in fields} for row in latest.values()];public['limits']=['Headless real Godot production scene and UI event; no mouse GUI claim','Actual Program/BusinessEntry and loopback TCP; no constructed BusinessServer or networking options','Cost-file failures create existing profile marker before constructor failure; no listener','Original fixture is current263 newly-created state, not legacy262 compatibility','No production rebuild or source edit by this test','Base shipping selected medicine2; authorized current configured fixture selected medicine3']
(pub/'NORMAL_ENTRY_RESULT.json').write_text(json.dumps(public,ensure_ascii=False,indent=2)+'\n')
failures=[]
for row in v.RESULTS:
 if row['passed']:continue
 logs=[{'retainedLogBasename':p.name,'sha256':v.sha(p),'bytes':p.stat().st_size} for p in (v.E/'attempts').glob('*-'+row['case']+'.log')]
 actual=[r['safe'].get('rootMedicineSelectedVersion') for r in row.get('wire',[]) if r['direction']=='S'];failures.append(dict(case=row['case'],at=row['at'],originalPassed=False,actualProcessExitCode=row.get('exitCode'),actualSelectedMedicineVersions=actual,cause='Actual r2 failure retained; inspect the recorded outcome and raw log identity. A later pass requires an actual rerun.',latestRerunPassed=latest[row['case']]['passed'],retainedRawLogs=logs))
(pub/'NORMAL_ENTRY_FAILURE_INDEX.json').write_text(json.dumps(dict(historicalFailures=failures,productionFixToSatisfyHarness=False),indent=2)+'\n')
selected=['program-godot-task3-initial-reconnect','program-godot-root-original','program-godot-root-new','program-godot-registered-targets-initial-reconnect','program-godot-equipment-enabled-reconnect','program-godot-equipment-default-off','program-godot-equipment-no-admission-off','program-godot-equipment-no-admission-reject'];safe_wire={}
for name in selected:
 f=v.E/(name+'-wire.json')
 if f.exists():safe_wire[name]=json.loads(f.read_text())
(pub/'NORMAL_ENTRY_SAFE_WIRE.json').write_text(json.dumps(safe_wire,ensure_ascii=False,indent=2)+'\n')
print(json.dumps({k:summary[k] for k in ['revision','authoritativeBuildIdentitySha256','status','uniqueLatestAssertions','latestPassed','historicalFailedAttempts','pending']}))
