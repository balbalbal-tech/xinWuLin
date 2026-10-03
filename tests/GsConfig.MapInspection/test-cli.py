#!/usr/bin/env python3
"""Runs only the new self-owned CLI with explicit nonsecret source bindings."""
import hashlib,json,os,pathlib,struct,subprocess,sys
cli=pathlib.Path(sys.argv[1]);out=pathlib.Path(sys.argv[2]);fixtures=out/'map-cli-fixtures';fixtures.mkdir(exist_ok=True);passed=[]
def check(ok,label):
 if not ok:raise AssertionError(label)
 passed.append(label)
def run(args):
 p=subprocess.run([os.environ['DOTNET'],str(cli),*map(str,args)],text=True,capture_output=True,timeout=60)
 return p.returncode,json.loads(p.stdout)
selection=['--map-id','100','--server-count','1','--effective-server-indices','1']
rc,r=run(['--map-id','100','--package-config',fixtures/'nonexistent']);check(rc==64 and 'together' in r['Error'],'map parameters require all three explicit values before reads')
rc,r=run(['--map-id','101','--server-count','1','--effective-server-indices','1']);check(rc==64 and 'MapId100' in r['Error'],'untested map IDs rejected')
rc,r=run(['--map-loose',b'/servercfg.ini'.hex(),fixtures/'nonexistent',*selection]);check(rc==64 and 'map inspection' in r['Error'],'map override cannot nominate virtual servercfg')
rc,r=run(['--map-loose',b'/maps/place.wor'.hex(),fixtures/'nonexistent']);check(rc==64 and 'together' in r['Error'],'map override never implicitly enables map inspection')
many=[]
for i in range(33):many+=['--map-loose',('/maps/place'+str(i)+'.wor').encode().hex(),str(fixtures/'nonexistent')]
rc,r=run([*many,*selection]);check(rc==64 and 'At most32' in r['Error'],'33 map overrides rejected before first file read')
oversize=fixtures/'oversized.wor'
with oversize.open('wb') as f:f.truncate(8*1024*1024+1)
rc,r=run(['--map-loose',b'/maps/place.wor'.hex(),oversize,*selection]);check(rc==64 and 'bounded' in r['Error'],'map override has same pre-allocation8MiB cap')
args=['--package-config',os.environ['GS_PACKAGE_INI']]
for name,env in [('settings_s.pak','GS_SETTINGS_PAK'),('maps_s.pak','GS_MAPS_PAK'),('serverlist.pak','GS_SERVERLIST_PAK')]:args+=['--pak',('\\data\\'+name).encode().hex(),os.environ[env]]
rc,r=run([*args,*selection]);m=r['Report']['MapInspection'];original=m
check(rc==0 and r['Report']['ConfigurationReadSuccess'] and not r['Report']['ServerReady'],'real CLI configuration and requested map inspection separate from readiness')
check(m['CandidateCount']==540 and m['ReadableRegionMembers']==301 and m['AbsentRegionMembers']==239 and m['RejectedRegionMembers']==0,'real CLI540/301/239 census')
check(len(m['FixedNpcRecords'])==38 and m['FixedRecordRegions']==36 and not m['NpcCreated'] and not m['WorldCreated'],'38 fixed raw records only, no entity creation')
check(all(not n['ScriptValidatedOrExecuted'] for n in m['FixedNpcRecords']),'original scripts retained but never executed/validated')
check(m['Resources'][2]['File']['Origin']['ConfigurationKey']==3,'original map metadata shares mounted key3 source selection')
# An explicit loose .wor edit must affect the actual query, not a report cache.
wor=fixtures/'edited.wor';wor.write_bytes(b'[MAIN]\nrect=76,85,76,85\n')
wor_hex='5c6d6170735cbdadc4cfc7f85cc8aad6dd2e776f72';before=hashlib.sha256(wor.read_bytes()).hexdigest()
rc,r=run([*args,*selection,'--map-loose',wor_hex,wor]);edited=r['Report']['MapInspection']
check(rc==0 and edited['CandidateCount']==1 and edited['Resources'][2]['File']['Sha256']==before,'source loose wor edit changes actual rectangle and hash')
check(edited['Resources'][2]['File']['Origin']['Kind']=='LooseMemory','edited source origin is explicitly loose, not original package')
check(hashlib.sha256(wor.read_bytes()).hexdigest()==before,'explicit edited input is read-only')
# Present malformed override is a distinct rejection, not absence or fallback.
region=fixtures/'bad-region.dat';region.write_bytes(bytes(52))
regionhex='5c6d6170735cbdadc4cfc7f85cc8aad6dd5c765f3038375c3039305f526567696f6e5f532e646174'
rc,r=run([*args,*selection,'--map-loose',regionhex,region]);bad=r['Report']['MapInspection']
check(rc==2 and bad['RejectedRegionMembers']==1 and bad['AbsentRegionMembers']==239 and not bad['MapInspectionSucceeded'],'present malformed region rejected without becoming absent')
check(any(x['Status']=='RejectedPresentRegionMember' and x['Origin']['Kind']=='LooseMemory' for x in bad['Regions']),'malformed selected loose source never falls back to package')
rc,r=run([*args,'--map-id','100','--server-count','1','--effective-server-indices','2']);no=r['Report']['MapInspection']
check(rc==0 and no['AssignmentMatched'] is False and no['QueriedCandidateCount']==0,'explicit nonmatching ServerIndex does not claim selected world')
(out/'map-cli-results.json').write_text(json.dumps({'passed':True,'checks':len(passed),'assertions':passed,'original':original,'sourceEdited':edited,'originalGsExecuted':False},indent=2)+'\n')
print('GS_MAP_INSPECTION_CLI PASS checks='+str(len(passed)))
