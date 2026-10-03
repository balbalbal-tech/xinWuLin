#!/usr/bin/env python3
import hashlib,json,os,pathlib,struct,subprocess,sys,zlib
cli=pathlib.Path(sys.argv[1]);out=pathlib.Path(sys.argv[2]);f=out/'owned-cli-fixtures';f.mkdir(exist_ok=True);checks=[]
def check(ok,name):
 if not ok:raise AssertionError(name)
 checks.append(name)
def run(args):
 p=subprocess.run([os.environ['DOTNET'],str(cli),*map(str,args)],capture_output=True,text=True,timeout=90)
 if not p.stdout:raise AssertionError((p.returncode,p.stderr))
 return p.returncode,json.loads(p.stdout)
def write(name,b):p=f/name;p.write_bytes(b);return p
def sha(b):return hashlib.sha256(b).hexdigest()
def clean(o):
 check(o['CleanupComplete'] and o['FinalActiveSessions']==o['FinalSessionOwnedInputBytes']==o['FinalActiveLeases']==o['FinalPoolOwnedBufferBytes']==0,'concrete final two-layer/pool ownership zero')
 check(all(c['Cleanup'] is None or c['Cleanup']['LeaseOwnedBytesAfter']==c['Cleanup']['ObservationOwnedBytesAfter']==0 and not c['Cleanup']['RetainsLoaderAfter'] for c in o['Candidates']),'all candidate session ownership ended')
base=['--package-config',os.environ['GS_PACKAGE_INI']]
for name,env in [('settings_s.pak','GS_SETTINGS_PAK'),('maps_s.pak','GS_MAPS_PAK')]:base+=['--pak',('\\data\\'+name).encode().hex(),os.environ[env]]
selection=['--map-id','100','--server-count','1','--effective-server-indices','1'];root=write('NEW-root.bin',b'/explicit-fixture-root\0PRIVATE_TRAILING');prefix=write('NEW-prefix.bin',bytes(256))
layout=['--region-layout','--layout-root-observation',root,'--layout-prefix-observation',prefix];owned=['--owned-region-members','--world-field08','7'];options=[*selection,*layout,*owned]
originals={k:sha(pathlib.Path(os.environ[k]).read_bytes()) for k in ['GS_PACKAGE_INI','GS_SETTINGS_PAK','GS_MAPS_PAK']}
rc,r=run(base);check(rc==0 and 'OwnedRegionMemberInspection' not in r['Report'],'new owned field absent by default')
rc,r=run([*base,*options]);report=r['Report'];o=report['OwnedRegionMemberInspection'];pre=report['RegionLayoutInspection'];m=report['MapInspection']
check(rc==0 and o['OwnedMemberInspectionSucceeded'] and o['ObservationPassComplete'],'finite classified pass succeeds independently of source loop completion')
check([o[k] for k in ['PackageMembersObserved','UnobservedMembers','ManagedAdaptedReleases','CancelledNpcBoundaries']]==[301,239,265,36],'actual301/239/265/36 original byte profile')
check(o['MemberPrefixSetCountAt6dac80']==540 and o['WorldField08Operand']==7 and o['MapId']==100,'same-context per-member setter and explicit raw world08')
check(all(c['SeparatorComponentMappingProved'] and c['CanonicalPathHex']!=c['RawRequestedPathHex'] for c in o['Candidates']),'all canonical/raw component and hash mappings proved')
check(all(c['SelectedOrigin'] is None or c['SelectedOrigin']['RequestedPathHex']==c['RawRequestedPathHex'] and c['SelectedOrigin']['ConfigurationKey']==3 and c['SelectedOrigin']['MountIndex']==1 for c in o['Candidates']),'original exact FileSource origins retained')
check(o['PostMemberGrids']['KnownBarrierCells']==301*512 and o['PostMemberGrids']['UnknownBarrierCells']==239*512 and pre['HeldState']['UnknownBarrierCells']==540*512,'actual held post-member grids separate from immutable pre-member layout')
check(pre['HeldState']['Sha256']!=o['PostMemberHeldState']['Sha256'] and not pre['MemberLoadingPerformed'],'new actual held-grid changes do not relabel old layout phase')
check(all(c['SourceStop'] is None or c['SourceStop']['OriginalOuterReturn'] is None for c in o['Candidates']),'positive release never invents outer return1')
check(all(c['Cleanup']['Receipt'] is None or c['Cleanup']['Receipt']['ManagedBufferOwnershipEnded'] and c['Cleanup']['Receipt']['NativeCodeExecuted'] is False for c in o['Candidates']),'actual managed cleanup receipts independent from source results')
check(all(o[k] is False for k in ['SourceLoopCompleted','MembersRegistered','NpcCreated','ObjectCreated','ScriptExecuted','HeartbeatRegistered','WorldRegistered','ServerReady']) and not report['ServerReady'],'no callback/spawn/registration or readiness')
check('PRIVATE_TRAILING' not in json.dumps(report) and b'PRIVATE_TRAILING'.hex().upper() not in json.dumps(report),'explicit observation trailing bytes never exported');clean(o)
actual=json.loads((out/'owned-results.json').read_text())['actual'];index=actual['edit']['Index'];path=actual['edit']['RawRequestedPathHex']
def edited_base(name):return ['--package-config',out/'explicit-NEW-package.ini',*base[2:],'--pak',b'/data/edited.pak'.hex(),out/name]
rc,r=run([*edited_base('explicit-NEW-edited.pak'),*options]);edited=r['Report']['OwnedRegionMemberInspection'];c=edited['Candidates'][index]
check(rc==0 and c['SelectedContentSha256']==actual['edit']['editedMemberSha256'] and c['SelectedOrigin']['ConfigurationKey']==1 and c['SelectedOrigin']['MountIndex']==1,'edited actual member read through real earlier package with unchanged origin')
check(edited['PostMemberGrids']['Sha256']!=o['PostMemberGrids']['Sha256'],'edited packaged cell changes actual held grid digest');clean(edited)
rc,r=run([*edited_base('explicit-NEW-object.pak'),*options]);obj=r['Report']['OwnedRegionMemberInspection'];c=obj['Candidates'][index]
check(rc==0 and obj['ManagedAdaptedReleases']==264 and obj['CancelledObjectBoundaries']==1 and c['SourceStop']['PendingObjectHeaderCount']==1 and c['Cleanup']['Action']=='ExplicitNEWCancellation','object header stops before callback and is explicitly cancelled');clean(obj)
rc,r=run([*edited_base('explicit-NEW-npc-header-only.pak'),*options]);header=r['Report']['OwnedRegionMemberInspection'];c=header['Candidates'][index]
check(rc==2 and header['OwnedMemberInspectionSucceeded'] and not header['UpstreamMapInspectionSucceeded'] and not r['Report']['MapInspection']['MapInspectionSucceeded'],'header-only source boundary does not mask old map rejection')
check(c['SourceStop']['PendingNpcHeaderCount']==99 and c['SourceStop']['OriginalNpcLoaderReturn'] is None and c['Cleanup']['EndedState']=='Cancelled','raw NPC header99 is not labelled99 valid or loaded records');clean(header)
rc,r=run([*edited_base('explicit-NEW-unsupported.pak'),*options]);unsupported=r['Report']['OwnedRegionMemberInspection'];c=unsupported['Candidates'][index]
check(rc==2 and not unsupported['OwnedMemberInspectionSucceeded'] and unsupported['CancelledUnsupportedBoundaries']==1 and c['SourceStop']['Phase']=='NewUnsupportedInput' and c['Cleanup']['Receipt']['ManagedBufferOwnershipEnded'],'unsupported source prefix still explicitly releases both copies');clean(unsupported)
rc,r=run([*base,*options,'--map-loose',path,out/'explicit-NEW-edited-member.dat']);loose=r['Report']['OwnedRegionMemberInspection'];c=loose['Candidates'][index]
check(rc==2 and loose['SelectedLooseUnsupported']==1 and c['SelectedOrigin']['Kind']=='LooseMemory' and c['Cleanup'] is None and c['SourceStop'] is None,'selected loose remains unsupported with original origin and no package fallback');clean(loose)
# Decode error in first candidate and a later good archive cannot be masked or retried.
first=o['Candidates'][0];bad=bytearray(49);bad[:4]=b'KAPK';struct.pack_into('<III',bad,4,1,33,32);struct.pack_into('<IIII',bad,33,int(first['CommonFileIdHex'],16),32,3,0x20000001);struct.pack_into('<I',bad,16,zlib.crc32(bad[33:])&0xffffffff)
badfile=write('corrupt.pak',bad);config=write('corrupt.ini',b'[Package]\nPath=\\data\n0=bad.pak\n1=settings_s.pak\n2=maps_s.pak\n')
rc,r=run(['--package-config',config,'--pak',b'/data/bad.pak'.hex(),badfile,*base[2:],*options]);decode=r['Report']['OwnedRegionMemberInspection']
check(rc==2 and not decode['ObservationPassComplete'] and decode['AttemptedCandidates']==1 and decode['Candidates'][0]['SelectedOrigin'] is None and decode['Candidates'][0]['SelectedContentSha256'] is None and not r['Report']['MapInspection']['Complete'],'selected decode error preserves unknown origin/hash and first-failure bound');clean(decode)
for option in ['--member-max-bytes','--member-max-steady-bytes','--member-max-admission-bytes','--member-total-decoded-bytes']:
 rc,r=run([*base,*options,option,'0']);budget=r['Report']['OwnedRegionMemberInspection'];check(rc==2 and not budget['ObservationPassComplete'] and budget['ReadOrAdmissionErrors']==1 and budget['PostMemberGrids']['KnownBarrierCells']==0,'budget admission before any held grid write '+option);clean(budget)
rc,r=run([*base,*selection,'--region-layout','--layout-root-observation',root,'--layout-prefix-observation',write('short.bin',b'\0'),*owned]);check(rc==2 and r['Report']['OwnedRegionMemberInspection']['AttemptedCandidates']==0,'partial layout gate prevents member inspection')
rc,r=run([*base,'--map-id','100','--server-count','1','--effective-server-indices','2',*layout,*owned]);check(rc==2 and not r['Report']['OwnedRegionMemberInspection']['DescriptorAvailable'] and r['Report']['OwnedRegionMemberInspection']['AttemptedCandidates']==0,'unassigned map gate retained')
never=f/'never-open'
for tail,label in [(['--owned-region-members'],'missing raw operand'),(['--world-field08','7'],'missing owned mode'),([*owned,'--owned-region-members'],'duplicate mode'),([*owned,'--world-field08','8'],'duplicate operand'),(['--owned-region-members','--world-field08','2147483648'],'raw signed overflow'),([*owned,'--member-max-bytes','-1'],'negative budget'),([*owned,'--member-max-bytes','8388609'],'member hard cap'),([*owned,'--member-max-steady-bytes','134217729'],'steady hard cap'),([*owned,'--member-max-admission-bytes','142606337'],'admission hard cap'),([*owned,'--member-total-decoded-bytes','67108865'],'total hard cap'),([*owned,'--member-max-bytes','1','--member-max-bytes','2'],'duplicate budget')]:
 rc,r=run(['--package-config',never,*selection,*layout,*tail]);check(rc==64 and r['ErrorType']=='ArgumentException','complete pre-read option validation '+label)
rc,r=run(['--package-config',never,*selection,*owned]);check(rc==64 and 'region-layout' in r['Error'],'owned mode requires complete explicit layout group before reads')
rc,r=run([*base,*selection,*layout,'--owned-region-members','--world-field08','-2147483648']);check(rc==0 and r['Report']['OwnedRegionMemberInspection']['WorldField08Operand']==-2147483648,'raw signed32 minimum remains separate from MapId')
rc,r=run([*base,*options,'--gs-point','46320','88048','--npc-definitions','--script-startup']);combined=r['Report'];check(rc==0 and combined['NpcDefinitionInspection']['FixedRecordCount']==38 and combined['ScriptStartupInspection']['Stages'][1]['CandidateCount']==2 and combined['PointInspection']['Results'][0]['StaticBarrier']['Value']==1 and combined['OwnedRegionMemberInspection']['ManagedAdaptedReleases']==265,'all optional old/new inspections compose without source mutation')
for k,d in originals.items():check(sha(pathlib.Path(os.environ[k]).read_bytes())==d,'original input unchanged '+k)
# Keep runtime reports for independent oracle; frozen evidence is compacted separately.
(out/'owned-cli-results.json').write_text(json.dumps({'passed':True,'checks':len(checks),'assertions':checks,'originalGrid':o['PostMemberGrids'],'editedGrid':edited['PostMemberGrids'],'objectGrid':obj['PostMemberGrids'],'headerOnlyGrid':header['PostMemberGrids'],'sourceCounts':{k:o[k] for k in ['PackageMembersObserved','UnobservedMembers','ManagedAdaptedReleases','CancelledNpcBoundaries']},'originalGsExecuted':False},indent=2)+'\n')
print('GS_OWNED_MEMBER_INSPECTION_CLI PASS checks='+str(len(checks)))
