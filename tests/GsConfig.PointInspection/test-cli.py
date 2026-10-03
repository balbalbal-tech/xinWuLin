#!/usr/bin/env python3
"""Optional explicit GS integer queries; compact live-result evidence only."""
import hashlib,json,os,pathlib,subprocess,sys
cli=pathlib.Path(sys.argv[1]);out=pathlib.Path(sys.argv[2]);fixtures=out/'point-cli-fixtures';fixtures.mkdir(exist_ok=True);checks=[]
def check(ok,label):
 if not ok:raise AssertionError(label)
 checks.append(label)
def run(args):
 p=subprocess.run([os.environ['DOTNET'],str(cli),*map(str,args)],text=True,capture_output=True,timeout=90)
 return p.returncode,json.loads(p.stdout)
def write(name,data):
 p=fixtures/name;p.write_bytes(data);return p
base=['--package-config',os.environ['GS_PACKAGE_INI']]
for name,env in [('settings_s.pak','GS_SETTINGS_PAK'),('maps_s.pak','GS_MAPS_PAK')]:base+=['--pak',('\\data\\'+name).encode().hex(),os.environ[env]]
selection=['--map-id','100','--server-count','1','--effective-server-indices','1']
points=[]
for x,y in [(46320,88048),(46320,88049),(41983,89760),(41984,89760),(0,0),(46320,88048)]:points+=['--gs-point',str(x),str(y)]
originals={n:hashlib.sha256(pathlib.Path(os.environ[n]).read_bytes()).hexdigest() for n in ['GS_PACKAGE_INI','GS_SETTINGS_PAK','GS_MAPS_PAK']}
rc,r=run(base);check(rc==0 and r['Report']['PointInspection'] is None,'point inspection is opt-in')
rc,r=run([*base,*selection,*points]);p=r['Report']['PointInspection'];results=p['Results'];m=r['Report']['MapInspection']
check(rc==0 and p['PointInspectionSucceeded'] and p['Complete'] and not r['Report']['ServerReady'],'actual combined read success is not startup')
check(results[0]['StaticBarrier']['Value']==1 and results[1]['StaticBarrier']['Value']==0 and results[0]['ContentSha256']=='12e266b9610bce61e101c3cbee1c61832a1a4d93218afb6a7203318dc3a96c02','actual strict triangle edge46320,88048/88049')
check(results[2]['MapTrapScriptId']['Value']==0x3d72c6a5 and results[3]['MapTrapScriptId']['Value']==0x3d72c6a5 and results[2]['Location']['Region']!=results[3]['Location']['Region'],'actual cross-region trap raw uint preserved')
check(results[4]['StaticBarrier']['Value']==255 and results[4]['MapTrapScriptId']['Status']=='NotApplicable','outside original255 and no trap permission inferred')
check(p['Cache']=={'Entries':3,'OwnedGridBytes':12288,'SourceReadAttempts':3,'Hits':2},'actual cache statistics separated from independent full-map reads')
check(p['Movement']=='NotPerformed' and all(x['Movement']=='NotPerformed' and not x['ScriptExecuted'] for x in results),'no result code performs movement or script')
check(len(p['MetadataSources'])==3 and all(x['File']['Sha256'] for x in p['MetadataSources']),'point descriptor provenance is actual three metadata sources')
# Coordinate of an unobserved member chosen from this live source query, never archived evidence.
absent=next(x for x in m['Regions'] if x['Status']=='AbsentRegionMember')
rc,r=run([*base,*selection,'--gs-point',absent['X']*512,absent['Y']*1024]);unknown=r['Report']['PointInspection']
check(rc==2 and unknown['Complete'] and unknown['Results'][0]['Status']=='RegionNotObserved' and unknown['Results'][0]['StaticBarrier']['Status']=='NotObserved' and unknown['Results'][0]['MapTrapScriptId']['Status']=='NotObserved','missing package member is unobserved, not clearing success')
region_path=results[0]['RequestedPathHex']
for size in (0,51):
 f=write('short-'+str(size)+'.dat',bytes(size));rc,r=run([*base,*selection,'--gs-point','46320','88048','--map-loose',region_path,f]);short=r['Report']['PointInspection']['Results'][0]
 check(rc==2 and short['StaticBarrier']['Status']=='Known' and short['StaticBarrier']['Value']==0 and short['MapTrapScriptId']['Status']=='MissingPrior' and not short['UsedExplicitPrior'],'short byte source partial knowledge without prior '+str(size))
bad=write('bad-region.dat',bytes(52));rc,r=run([*base,*selection,'--gs-point','46320','88048','--map-loose',region_path,bad]);rejected=r['Report']['PointInspection'];x=rejected['Results'][0]
check(rc==2 and rejected['DescriptorAvailable'] and x['Status']=='RegionFormatRejected' and x['ContentSha256']==hashlib.sha256(bad.read_bytes()).hexdigest() and x['Origin']['Kind']=='LooseMemory','bad loose selected region rejected with provenance despite full-map failure')
# File produced by the own C# test from the exact source package member, one explicit cell edit.
edited=out/'explicit-NEW-point-region.dat';rc,r=run([*base,*selection,'--gs-point','46320','88048','--map-loose',region_path,edited]);changed=r['Report']['PointInspection'];x=changed['Results'][0]
check(rc==0 and x['StaticBarrier']['Value']==2 and x['ContentSha256']==hashlib.sha256(edited.read_bytes()).hexdigest() and x['ContentSha256']!=results[0]['ContentSha256'],'explicit loose cell edit changes code and hash through fresh CLI')
# Unknown, invalid, count and dependency options are rejected before nonexistent host input can be read.
for tail,label in [(['--gs-point','1'],'missing coordinate'),(['--gs-point','1.5','2'],'fractional coordinate'),(['--gs-point','2147483648','0'],'signed32 overflow'),(['--point-prior','anything'],'no prior import'),(['--gs-point','1','2']*65,'65 point budget')]:
 rc,r=run(['--package-config',fixtures/'never-open',*selection,*tail]);check(rc==64 and r['ErrorType'] in ('ArgumentException','FormatException'),'pre-read argument guard '+label)
rc,r=run(['--package-config',fixtures/'never-open','--gs-point','1','2']);check(rc==64 and 'explicit MapId' in r['Error'],'points require explicit map selection before file I/O')
# Actual Map100 worldset_1 assignment is1; explicit unmatched index2 must not query regions.
rc,r=run([*base,'--map-id','100','--server-count','1','--effective-server-indices','2',*points]);not_selected=r['Report']['PointInspection']
check(rc==2 and not_selected['AssignmentMatched']==False and not_selected['Results']==[] and not_selected['Cache']['SourceReadAttempts']==0 and r['Report']['MapInspection']['QueriedCandidateCount']==0,'unselected assignment performs neither full-map nor point region reads')
rc,r=run([*base,*selection,'--gs-point','0','0']);outside=r['Report']['PointInspection'];check(rc==0 and outside['Cache']['SourceReadAttempts']==0 and outside['Cache']['Entries']==0,'outside-only request has zero point source reads')
rc,r=run([*base,*selection,'--gs-point','46320','88048','--npc-definitions','--script-startup']);report=r['Report'];check(rc==0 and report['NpcDefinitionInspection']['FixedRecordCount']==38 and report['ScriptStartupInspection']['Stages'][1]['CandidateCount']==2 and report['PointInspection']['Results'][0]['StaticBarrier']['Value']==1,'all four optional inspections compose with unchanged source rules')
for n,h in originals.items():check(hashlib.sha256(pathlib.Path(os.environ[n]).read_bytes()).hexdigest()==h,'original input unchanged '+n)
(out/'point-cli-results.json').write_text(json.dumps({'passed':True,'checks':len(checks),'assertions':checks,'actualPoints':p,'unobserved':unknown,'badLoose':rejected,'explicitCellEdit':changed,'notAssigned':not_selected,'originalGsExecuted':False},indent=2)+'\n')
print('GS_POINT_INSPECTION_CLI PASS checks='+str(len(checks)))
