#!/usr/bin/env python3
"""Explicit observation-only layout CLI checks. Never execute original GS."""
import hashlib,json,os,pathlib,subprocess,sys
cli=pathlib.Path(sys.argv[1]);out=pathlib.Path(sys.argv[2]);fixtures=out/'layout-cli-fixtures';fixtures.mkdir(exist_ok=True);checks=[]
def check(ok,label):
 if not ok:raise AssertionError(label)
 checks.append(label)
def run(args):
 p=subprocess.run([os.environ['DOTNET'],str(cli),*map(str,args)],capture_output=True,text=True,timeout=90)
 return p.returncode,json.loads(p.stdout)
def write(name,data):
 p=fixtures/name;p.write_bytes(data);return p
def sha(data):return hashlib.sha256(data).hexdigest()
base=['--package-config',os.environ['GS_PACKAGE_INI']]
for name,env in [('settings_s.pak','GS_SETTINGS_PAK'),('maps_s.pak','GS_MAPS_PAK')]:base+=['--pak',('\\data\\'+name).encode().hex(),os.environ[env]]
selection=['--map-id','100','--server-count','1','--effective-server-indices','1']
root=write('explicit-NEW-root-observation.bin',b'/NEW-test-root\0SECRET_TRAILING_ROOT');prefix=write('explicit-NEW-prefix-observation.bin',bytes(128))
layout=['--region-layout','--layout-root-observation',root,'--layout-prefix-observation',prefix]
originals={n:sha(pathlib.Path(os.environ[n]).read_bytes()) for n in ['GS_PACKAGE_INI','GS_SETTINGS_PAK','GS_MAPS_PAK']}
rc,r=run(base);check(rc==0 and 'RegionLayoutInspection' not in r['Report'],'layout option absent preserves old output shape')
rc,r=run([*base,*selection,*layout]);l=r['Report']['RegionLayoutInspection'];m=r['Report']['MapInspection'];h=l['HeldState']
check(rc==0 and l['LayoutInspectionSucceeded'] and l['Complete'] and l['Phase']=='LayoutBoundaryAt6dac3f','actual normal boundary through CLI')
check(l['ConstructedCount']==l['PlacedCount']==l['PrefixSetCount']==540 and h['NeighborIndexStores']==4320,'actual540 regions4320 held neighbor stores')
check(m['ReadableRegionMembers']==301 and m['AbsentRegionMembers']==239 and len(m['FixedNpcRecords'])==38,'existing raw map census untouched')
check(h['DistinctHeldLists']==3240 and h['DistinctSentinels']==6480 and h['UnknownBarrierCells']==h['KnownZeroMapTrapCells']==276480,'actual held object/knowledge summary')
check(l['RootObservation']['Sha256']==sha(root.read_bytes()) and l['PrefixObservation']['Sha256']==sha(prefix.read_bytes()),'full explicit observations hashed including trailing bytes')
check(l['HeldRootObservation']['Sha256']==l['RootObservation']['Sha256'] and l['HeldPrefixObservation']['Sha256']!=l['PrefixObservation']['Sha256'],'actual root retained and actual setter changes prefix state')
serialized=json.dumps(l);check(len(serialized)<12000 and 'SECRET_TRAILING_ROOT' not in serialized and b'SECRET_TRAILING_ROOT'.hex().upper() not in serialized,'compact report never dumps observation bytes or state arrays')
check(not r['Report']['ServerReady'] and all(l[k] is False for k in ['ServerReady','MemberLoadingPerformed','MembersRegistered','NpcCreated','NpcRegistered','ScriptRegistered','ScriptExecuted','HeartbeatRegistered','WorldRegistered']),'all execution/readiness flags stay false')
rc,repeat=run([*base,*selection,*layout]);check(rc==0 and repeat['Report']['RegionLayoutInspection']==l,'independent CLI instances deterministic with same observations')
wor=next(x for x in m['Resources'] if x['Role']=='wor');edited=out/'explicit-NEW-layout.wor'
rc,r=run([*base,*selection,*layout,'--map-loose',wor['File']['QueryPathHex'],edited]);changed=r['Report']['RegionLayoutInspection']
check(rc==0 and changed['ConstructedCount']==4 and changed['HeldState']['NeighborIndexStores']==32 and changed['HeldState']['Sha256']!=h['Sha256'],'explicit original wor rect edit creates4 held objects')
check(next(x for x in changed['MetadataSources'] if x['Role']=='wor')['File']['Sha256']==sha(edited.read_bytes()),'edited descriptor source hash is live file bytes')
# Prefix admission fails after all constructors/publication and format, not an invented rollback.
short=write('short-prefix.bin',b'\0');rc,r=run([*base,*selection,'--region-layout','--layout-root-observation',root,'--layout-prefix-observation',short]);partial=r['Report']['RegionLayoutInspection']
check(rc==2 and not partial['Complete'] and not partial['LayoutInspectionSucceeded'] and partial['Phase']=='NewUnsupportedPrefixObservation','unsupported prefix partial state exits2')
check(partial['ConstructedCount']==540 and partial['PlacedCount']==partial['PrefixSetCount']==0 and partial['ArrayPublishedAt6da9d1'] and partial['LastCompletedSourceCheckpoint']=='0x6da9f2','actual source-earlier progress retained')
check(partial['HeldState']['NeighborIndexStores']==0 and partial['HeldState']['KnownZeroMapTrapCells']==276480 and partial['HeldState']['Sha256']!=h['Sha256'] and partial['HeldPrefixObservation']['Sha256']==sha(b'\0'),'partial held state and rejected unchanged prefix hashed')
for option,value in [('--layout-max-regions','539'),('--layout-max-accounted-bytes',str(l['AccountedManagedPayloadBytes']-1))]:
 rc,r=run([*base,*selection,*layout,option,value]);g=r['Report']['RegionLayoutInspection'];check(rc==2 and g['DescriptorAvailable'] and g['Phase'] is None and g['ConstructedCount']==0 and g['HeldState'] is None and g['Status'].startswith('layout_budget_admission_rejected'),'budget prevents construction '+option)
rc,r=run([*base,*selection,*layout,'--layout-max-regions','540','--layout-max-accounted-bytes',l['AccountedManagedPayloadBytes']]);check(rc==0 and r['Report']['RegionLayoutInspection']['HeldState']==h,'exact count/payload budgets admitted')
rc,r=run([*base,'--map-id','100','--server-count','1','--effective-server-indices','2',*layout]);unassigned=r['Report']['RegionLayoutInspection'];check(rc==2 and unassigned['AssignmentMatched'] is False and unassigned['HeldState'] is None and r['Report']['MapInspection']['QueriedCandidateCount']==0,'unassigned map does not create array')
# A malformed selected member must remain failure even though metadata suffices for layout.
bad=write('bad-region.dat',bytes(52));rc,r=run([*base,*selection,*layout,'--map-loose',m['Regions'][0]['QueryPathHex'],bad]);upstream=r['Report']['RegionLayoutInspection']
check(rc==2 and upstream['LayoutInspectionSucceeded'] and not upstream['UpstreamMapInspectionSucceeded'] and not r['Report']['MapInspection']['MapInspectionSucceeded'],'successful layout cannot mask upstream present-region rejection')
# Put a selected corrupt member in an earlier explicitly supplied archive. Retain the map failure.
import struct,zlib
member_id=int(m['Regions'][0]['FileIdHex'],16);badpak=bytearray(49);badpak[:4]=b'KAPK';struct.pack_into('<III',badpak,4,1,33,32);struct.pack_into('<IIII',badpak,33,member_id,32,3,0x20000001);struct.pack_into('<I',badpak,16,zlib.crc32(badpak[33:])&0xffffffff)
corrupt=write('explicit-corrupt.pak',badpak);config=write('explicit-corrupt-package.ini',b'[Package]\nPath=\\data\n0=bad.pak\n1=settings_s.pak\n2=maps_s.pak\n')
newbase=['--package-config',config,'--pak',b'/data/bad.pak'.hex(),corrupt,*base[2:]]
rc,r=run([*newbase,*selection,*layout]);g=r['Report']['RegionLayoutInspection'];check(rc==2 and g['LayoutInspectionSucceeded'] and not g['UpstreamMapInspectionComplete'] and not r['Report']['MapInspection']['Complete'] and r['Report']['MapInspection']['QueriedCandidateCount']==1,'fail-fast decode failure stays visible despite completed actual layout')
# Descriptor failures and candidate cap remain admission gates.
for contents,label in [(b'not-an-ini','malformed wor'),(b'[MAIN]\nrect=0,0,2048,0\n','2048 candidate cap')]:
 f=write(label.replace(' ','-')+'.wor',contents);rc,r=run([*base,*selection,*layout,'--map-loose',wor['File']['QueryPathHex'],f]);g=r['Report']['RegionLayoutInspection'];check(rc==2 and not g['DescriptorAvailable'] and g['ConstructedCount']==0 and g['HeldState'] is None,'metadata gate '+label)
# Fully validate all options before any host-file read.
never=fixtures/'never-open'
invalid=[(['--region-layout'],'missing observations'),(['--layout-root-observation',root],'missing explicit feature'),([*layout,'--region-layout'],'duplicate mode'),([*layout,'--layout-root-observation',root],'duplicate root'),([*layout,'--layout-prefix-observation',prefix],'duplicate prefix'),([*layout,'--layout-max-regions','0'],'zero regions'),([*layout,'--layout-max-regions','4097'],'hard count cap'),([*layout,'--layout-max-accounted-bytes','268435457'],'hard byte cap'),([*layout,'--layout-max-accounted-bytes','1.5'],'fractional budget'),([*layout,'--layout-max-regions','4','--layout-max-regions','5'],'duplicate budget'),([*layout,'--layout-prior-json','x'],'no report import')]
for tail,label in invalid:
 rc,r=run(['--package-config',never,*selection,*tail]);check(rc==64 and r['ErrorType'] in ['ArgumentException','FormatException'],'pre-read argument validation '+label)
rc,r=run(['--package-config',never,*layout]);check(rc==64 and r['ErrorType']=='ArgumentException','explicit map selection required before I/O')
for data,label in [(b'','empty'),(b'no NUL','missing NUL'),(bytes(4097),'oversized')]:
 f=write(label.replace(' ','-')+'.bin',data)
 for flag in ['--layout-root-observation','--layout-prefix-observation']:
  options=['--region-layout','--layout-root-observation',f if flag.endswith('root-observation') else root,'--layout-prefix-observation',f if flag.endswith('prefix-observation') else prefix]
  rc,r=run([*base,*selection,*options]);check(rc==64 and r['ErrorType'] in ['ArgumentException','Recovered_PathContextException'],'observation bound '+label+' '+flag)
link=fixtures/'symlink-root.bin'
if link.is_symlink():link.unlink()
link.symlink_to(root.resolve());rc,r=run([*base,*selection,'--region-layout','--layout-root-observation',link,'--layout-prefix-observation',prefix]);check(rc==64 and 'Symlink' in r['Error'],'observation uses existing sequential symlink guard')
rc,r=run([*base,*selection,'--region-layout','--layout-root-observation',fixtures/'servercfg.ini','--layout-prefix-observation',prefix]);check(rc==64 and 'servercfg' in r['Error'],'credential basename rejected before reads')
rc,r=run([*base,*selection,*layout,'--gs-point','46320','88048','--npc-definitions','--script-startup']);r=r['Report'];check(rc==0 and r['RegionLayoutInspection']['ConstructedCount']==540 and r['PointInspection']['Results'][0]['StaticBarrier']['Value']==1 and r['NpcDefinitionInspection']['FixedRecordCount']==38 and r['ScriptStartupInspection']['Stages'][1]['CandidateCount']==2,'all optional features compose without readiness')
for n,digest in originals.items():check(sha(pathlib.Path(os.environ[n]).read_bytes())==digest,'original input unchanged '+n)
(out/'layout-cli-results.json').write_text(json.dumps({'passed':True,'checks':len(checks),'assertions':checks,'actualLayout':l,'edited':changed,'partial':partial,'unassigned':unassigned,'upstreamFailure':upstream,'originalGsExecuted':False},indent=2)+'\n')
print('GS_LAYOUT_INSPECTION_CLI PASS checks='+str(len(checks)))
