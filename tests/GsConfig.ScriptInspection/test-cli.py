#!/usr/bin/env python3
"""Read-only script candidate integration with explicit live byte sources."""
import hashlib,json,os,pathlib,subprocess,sys
cli=pathlib.Path(sys.argv[1]);out=pathlib.Path(sys.argv[2]);fixtures=out/'script-cli-fixtures';fixtures.mkdir(exist_ok=True);checks=[]
def check(ok,label):
 if not ok:raise AssertionError(label)
 checks.append(label)
def run(args):
 p=subprocess.run([os.environ['DOTNET'],str(cli),*map(str,args)],text=True,capture_output=True,timeout=90)
 return p.returncode,json.loads(p.stdout)
def write(name,data):
 p=fixtures/name;p.write_bytes(data);return p
init_path=b'\\settings\\script_init.txt'.hex();manifest_path=b'\\data\\settings_s.pak.txt'.hex();selector_path=b'\\settings\\xx_config.ini'.hex()
base=['--package-config',os.environ['GS_PACKAGE_INI'],'--pak',b'\\data\\settings_s.pak'.hex(),os.environ['GS_SETTINGS_PAK']]
select=['--script-startup'];loose=['--script-loose',init_path,os.environ['GS_SCRIPT_INIT']]
input_hashes={n:hashlib.sha256(pathlib.Path(os.environ[n]).read_bytes()).hexdigest() for n in ['GS_PACKAGE_INI','GS_SETTINGS_PAK','GS_SCRIPT_INIT']}
rc,r=run(base);check(rc==0 and r['Report']['ScriptStartupInspection'] is None,'default CLI has no script inspection')
profiles=[]
for use_loose in (False,True):
 rc,r=run([*base,*select,*(loose if use_loose else [])]);s=r['Report']['ScriptStartupInspection'];stage=s['Stages'][1]
 check(rc==0 and s['Complete'] and s['ScriptInspectionSucceeded'] and not r['Report']['ServerReady'],'actual profile successful read only')
 check(s['Stages'][0]['Status']=='NotSupplied' and stage['DataRowCount']==2 and stage['CandidateCount']==(0 if use_loose else 2),'actual 0/2 profile and manifest not supplied')
 check(s['SourceProfile']==('script_init_selected_from_explicit_loose' if use_loose else 'script_init_selected_from_mounted_package'),'profile from actual selected origin')
 check(s['Selector']['SwitchValue']==0 and stage['SelectorDecision']['ObservationsConsumed']==1,'actual allowed selector initialized once')
 profiles.append(s)
# Explicit edit of actual live loose Enable cell; do not modify original.
raw=pathlib.Path(os.environ['GS_SCRIPT_INIT']).read_bytes();lines=raw.splitlines(keepends=True);column=lines[0].rstrip(b'\r\n').split(b'\t').index(b'Enable');row=profiles[1]['Stages'][1]['InitRows'][0]['SourceRow']-1
line=lines[row];ending=b'\r\n' if line.endswith(b'\r\n') else b'\n' if line.endswith(b'\n') else b'';cells=(line[:-len(ending)] if ending else line).split(b'\t');check(cells[column]==b'0','actual loose first Enable verified before edit');cells[column]=b'1';lines[row]=b'\t'.join(cells)+ending;edited=write('explicit-NEW-script_init.txt',b''.join(lines))
rc,r=run([*base,*select,'--script-loose',init_path,edited]);changed=r['Report']['ScriptStartupInspection']['Stages'][1]
check(rc==0 and changed['CandidateCount']==1 and changed['InitRows'][0]['Enable']==1,'Enable edit changes runtime candidate count')
check(changed['File']['Sha256']==hashlib.sha256(edited.read_bytes()).hexdigest() and changed['File']['Sha256']!=profiles[1]['Stages'][1]['File']['Sha256'],'changed source hash reflected, no report cache')
manifest=write('synthetic-manifest.txt',b'a\tb\tc\td\n1\t2\t3\t4\nx\ty\tz\t\\settings\\static_scriptX\nx\ty\tz\t\\settings\\static_scriptX\nx\ty\tz\t\\Settings\\static_scriptX\n')
rc,r=run([*base,*select,'--script-loose',manifest_path,manifest]);m=r['Report']['ScriptStartupInspection']
check(rc==0 and m['Stages'][0]['CandidateCount']==2 and m['Stages'][0]['DataRowCount']==3,'synthetic manifest prefix/case/duplicates differ from actual absence')
check(m['Stages'][0]['SelectorDecision']['ObservationsConsumed']==1 and m['Stages'][1]['SelectorDecision']['ObservationsConsumed']==0 and m['Stages'][1]['StateAfter']['InitializationAttempts']==1,'manifest then init share selector without reset')
selector=write('explicit-NEW-selector.ini',b'[Main]\nSwitch=1\nPrivate=SECRET_MARKER_NO_EXPORT\n[FilePath_X]\nCount=1\nX_1=\\settings\\script_init.txt\n');sha=hashlib.sha256(selector.read_bytes()).hexdigest();override=['--script-loose',selector_path,selector]
rc,r=run([*base,*select,*override]);check(rc==2 and 'Rejected' in r['Report']['ScriptStartupInspection']['Selector']['ObservationStatus'],'changed selector without expected hash rejected')
rc,r=run([*base,*select,*override,'--script-selector-sha256',sha]);u=r['Report']['ScriptStartupInspection']
check(rc==2 and u['Stages'][1]['Status']=='UnsupportedSelector' and u['Stages'][1]['SelectorDecision']['Route']=='UnsupportedTransform','explicit verified selector cannot bypass transform')
check('SECRET_MARKER_NO_EXPORT' not in json.dumps(r) and b'SECRET_MARKER_NO_EXPORT'.hex() not in json.dumps(r).lower(),'selector body marker absent in text and hex')
check(u['Stages'][1]['File']['Sha256']==profiles[0]['Stages'][1]['File']['Sha256'] and u['Stages'][1]['File']['Origin'] is not None,'unsupported input retains real source metadata')
empty=write('empty.txt',b'');rc,r=run([*base,*select,*override,'--script-selector-sha256',sha,'--script-loose',init_path,empty]);check(rc==0 and r['Report']['ScriptStartupInspection']['Stages'][1]['Status']=='EmptyTable','empty stream recognized even when transform selected')
rc,r=run([*base,*select,'--script-loose',init_path,write('malformed.txt',b'\0')]);check(rc==2 and 'Parser' in r['Report']['ScriptStartupInspection']['Stages'][1]['Status'],'malformed present loose source not replaced by valid package')
for args,needle in [(['--script-loose',init_path,fixtures/'missing'],'--script-startup'),([*select,'--script-loose',b'/settings/unknown.txt'.hex(),fixtures/'missing'],'permit only'),([*select,'--script-selector-sha256','bad'],'selector hash'),([*select,'--script-startup'],'Duplicate')]:
 rc,r=run(args);check(rc==64 and needle in r['Error'],'invalid option rejected before disk read '+needle)
for path,size,name in [(init_path,1048577,'oversize-init.txt'),(selector_path,65537,'oversize-selector.ini')]:
 f=fixtures/name
 with f.open('wb') as stream:stream.truncate(size)
 rc,r=run([*select,'--script-loose',path,f]);check(rc==64 and 'bounded' in r['Error'],'preallocation bound '+name)
rc,r=run([*select,'--map-id','100','--server-count','1','--effective-server-indices','1','--npc-definitions','--npc-loose',selector_path,fixtures/'missing-npc','--script-loose',b'/settings/xx_config.ini'.hex(),fixtures/'missing-script']);check(rc==64 and 'Duplicate' in r['Error'],'cross-feature normalized loose selector duplicate rejected before missing file read')
# All optional features use the same source catalog while each inspector has its own cold selector.
rc,r=run([*base,*select,'--pak',b'\\data\\maps_s.pak'.hex(),os.environ['GS_MAPS_PAK'],'--map-id','100','--server-count','1','--effective-server-indices','1','--npc-definitions']);report=r['Report'];check(rc==0 and report['MapInspection']['FixedNpcRecords'] and report['NpcDefinitionInspection']['FixedRecordCount']==38 and report['ScriptStartupInspection']['Stages'][1]['CandidateCount']==2,'all features enabled retain map/NPC/script results independently')
for env,h in input_hashes.items():check(hashlib.sha256(pathlib.Path(os.environ[env]).read_bytes()).hexdigest()==h,'original input unchanged '+env)
summary={'passed':True,'checks':len(checks),'assertions':checks,'profiles':profiles,'editedInit':changed,'syntheticManifest':m,'unsupportedSelector':u,'originalGsExecuted':False}
(out/'script-cli-results.json').write_text(json.dumps(summary,indent=2)+'\n');print('GS_SCRIPT_INSPECTION_CLI PASS checks='+str(len(checks)))
