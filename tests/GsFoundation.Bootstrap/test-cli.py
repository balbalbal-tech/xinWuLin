#!/usr/bin/env python3
"""Runs only our newly compiled CLI; never loads or executes the original GS."""
import hashlib,json,os,pathlib,subprocess,sys
cli=pathlib.Path(sys.argv[1]);out=pathlib.Path(sys.argv[2]);fixture=out/'cli-fixtures';fixture.mkdir(exist_ok=True)
checks=[]
def check(ok,label):
 if not ok:raise AssertionError(label)
 checks.append(label)
def run(args):
 p=subprocess.run([os.environ['DOTNET'],str(cli),*map(str,args)],text=True,capture_output=True,timeout=30)
 return p.returncode,json.loads(p.stdout)
config=fixture/'server_package.ini';version=fixture/'gs_version.ini'
config.write_bytes(b'[Package]\r\nPath=\\data\r\n0=missing.pak\r\n');version.write_bytes(b'[version]\r\nGameSvrVerion=309\r\n')
before={p:hashlib.sha256(p.read_bytes()).hexdigest() for p in (config,version)}
rc,r=run(['--package-config',config,'--gs-version',version]);check(rc==0 and r['Report']['ConfigurationReadSuccess'] and not r['Report']['ServerReady'],'explicit-only read success/readiness separation')
check(len(r['ExplicitBindings'])==2 and len(r['Report']['ConfiguredInputs'])==2,'reports exactly configured CLI input set')
check(r['Report']['Mounts'][0]['Status']=='not_supplied_in_explicit_catalog','no disk auto-discovery for configured missing package')
rc,r=run([]);check(rc==2 and not r['Report']['ConfigurationReadSuccess'],'empty CLI returns explicit missing-input result')
rc,r=run(['--package-config',fixture/'does-not-exist','--unknown']);check(rc==64 and r['Error']=='Unknown or incomplete option','validates every option before any file read')
rc,r=run(['--package-config',fixture/'servercfg.ini']);check(rc==64 and 'credentials' in r['Error'],'servercfg filename rejected before file access')
rc,r=run(['--package-config',str(fixture/'servercfg.ini')+'/.']);check(rc==64 and 'credentials' in r['Error'],'normalized servercfg dot suffix rejected before access')
rc,r=run(['--pak',b'/data/../secret'.hex(),fixture/'does-not-exist']);check(rc==64 and 'component' in r['Error'],'virtual traversal rejected before explicit file read')
many=[]
for i in range(33):many+=['--pak',('/data/'+str(i)+'.pak').encode().hex(),str(fixture/'does-not-exist')]
rc,r=run(many);check(rc==64 and '32 explicit' in r['Error'],'33rd package rejected before reading first input')
link=fixture/'version-link.ini'
if not link.exists():link.symlink_to(version.name)
rc,r=run(['--package-config',config,'--gs-version',link]);check(rc==64 and 'Symlink' in r['Error'],'explicit symlink input rejected')
for p,h in before.items():check(hashlib.sha256(p.read_bytes()).hexdigest()==h,'input bytes unchanged '+p.name)
oversized=fixture/'oversized.ini'
with oversized.open('wb') as f:f.truncate(8*1024*1024+1)
rc,r=run(['--gs-version',oversized]);check(rc==64 and 'bounded' in r['Error'],'oversized INI rejected before allocating contents')
budget_sparse=fixture/'aggregate-limit.pak'
# Sparse metadata-only fixture: after the small INI, this exact512MiB size must
# exceed remaining budget before any package content allocation/read occurs.
with budget_sparse.open('wb') as f:f.truncate(512*1024*1024)
rc,r=run(['--package-config',config,'--pak',b'/data/aggregate-limit.pak'.hex(),budget_sparse]);check(rc==64 and 'bounded' in r['Error'],'aggregate remaining budget rejects before second content allocation')
original=None
names=['GS_PACKAGE_INI','GS_SETTINGS_PAK','GS_MAPS_PAK','GS_SERVERLIST_PAK']
if all(os.environ.get(n) for n in names):
 args=['--package-config',os.environ[names[0]]]
 for name,env in [('settings_s.pak',names[1]),('maps_s.pak',names[2]),('serverlist.pak',names[3])]:args+=['--pak',('\\data\\'+name).encode().hex(),os.environ[env]]
 rc,r=run(args);check(rc==0 and r['Report']['RequiredGsVersion']['Value']==309,'real CLI reads version309 from supplied original settings package')
 check(len(r['Report']['Mounts'])==5 and sum(m['Status']=='mounted' for m in r['Report']['Mounts'])==2,'real CLI reports five configured/two mounted')
 check(len(r['ExplicitBindings'])==4 and not r['Report']['ServerReady'],'real CLI has four explicit inputs/no server startup')
 # Report contains no machine-local host paths; full user-requested bindings stay stdout-only.
 original=r['Report']
(out/'cli-results.json').write_text(json.dumps({'passed':True,'checks':len(checks),'assertions':checks,'original':original,'originalGsExecuted':False},indent=2)+'\n')
print('GS_BOOTSTRAP_CLI PASS checks='+str(len(checks)))
