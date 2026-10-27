from pathlib import Path
import json,hashlib,subprocess
R=Path(__file__).resolve().parent.parent;D=Path(__file__).resolve().parent;L=D/'production-layout';pins=[]
def copy(target,source,sha):
 b=source.read_bytes();assert hashlib.sha256(b).hexdigest()==sha;out=L/target;out.parent.mkdir(parents=True,exist_ok=True);out.write_bytes(b)
for rel,prefix in [('new-world-all31-combat-core-20261026/manifest.json','server-business/All31Combat'),('new-world-all31-combat-registry-20261026/manifest.json','server-business/All31MonsterRegistry'),('new-world-combat-quest-aggregate-20261026/manifest.json',None),('new-world-combat-restore-20261026/manifest.json',None),('new-world-quest1203-aggregate-namespaced-20261026/manifest.json',None),('quest1201-main-integration-20261026/staged-manifest.json',None)]:
 p=R/rel;m=json.loads(p.read_text());pins.append({'manifest':rel,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
 for f in m['files']:
  if 'staged-manifest' in rel and not f['path'].startswith('server-business/Quest1201/'):continue
  target=(prefix+'/'+f['path']) if prefix else f.get('targetPath',f['path']);source=Path(f['sourcePath']) if 'sourcePath' in f else p.parent/f['path'];source=source if source.is_absolute() else R/source;copy(target,source,f['sha256'])
for folder in ['store','tests']:
 for p in (D/folder).glob('*'):
  if p.is_file():copy('server-business/All31CombatAggregate/'+folder+'/'+p.name,p,hashlib.sha256(p.read_bytes()).hexdigest())
for n in ['Directory.Build.props','NuGet.Config']:copy('server-business/All31CombatAggregate/'+n,D/n,hashlib.sha256((D/n).read_bytes()).hexdigest())
policy=R/'new-world-quest-execution-source-20261026/config/quest1201-new-policy.v1.json';copy('inputs/quest1201-policy.json',policy,hashlib.sha256(policy.read_bytes()).hexdigest())
P=L/'coexist';P.mkdir(exist_ok=True);(P/'Coexist.csproj').write_text('''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><TreatWarningsAsErrors>true</TreatWarningsAsErrors></PropertyGroup><ItemGroup><ProjectReference Include="../server-business/All31CombatAggregate/store/All31CombatAggregate.csproj"/><ProjectReference Include="../server-business/WorldCombatQuestAggregate/store/CombatQuestAggregate.csproj"/><ProjectReference Include="../server-business/WorldCombatQuestAggregate1203/store/CombatQuestAggregate1203.csproj"/></ItemGroup></Project>''');(P/'Program.cs').write_text('''var names=new[]{typeof(XinWuLin.All31Combat.Persistence.FreshCombatQuestStore),typeof(XinWuLin.NewWorldCombat.Persistence.FreshCombatQuestStore),typeof(XinWuLin.NewWorldGuide1203.Aggregate.FreshCombatQuestStore)}.Select(t=>t.Assembly.GetName().Name).ToArray();if(names.Distinct().Count()!=3)throw new Exception("assemblycollision");Console.WriteLine("PASS "+string.Join(",",names));''')
queue=[P/'Coexist.csproj'];seen={}
while queue:
 p=queue.pop().resolve()
 if str(p) in seen:continue
 r=subprocess.run(['dotnet','msbuild',str(p),'-getItem:ProjectReference','--nologo'],text=True,capture_output=True,check=True);j=json.loads(r.stdout);seen[str(p)]=j
 for f in j['Items']['ProjectReference']:
  q=Path(f['FullPath']).resolve();assert q.is_relative_to(L) and q.is_file();queue.append(q)
(D/'results/production-references.json').write_text(json.dumps({'allInsideLayout':True,'projects':seen,'dependencies':pins},indent=2))
for project,log in [(P/'Coexist.csproj','production-coexist-build.log'),(L/'server-business/All31CombatAggregate/tests/Tests.csproj','production-tests-build.log')]:
 r=subprocess.run(['dotnet','build',str(project),'--configfile',str(D/'NuGet.Config'),'--nologo','-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],capture_output=True,text=True);(D/'results'/log).write_text(r.stdout+r.stderr);assert r.returncode==0 and '0 Warning(s)' in r.stdout and '0 Error(s)' in r.stdout,log
coexist=D/'build-artifacts/bin/Coexist/Debug/net8.0/Coexist.dll';r=subprocess.run(['dotnet',str(coexist)],capture_output=True,text=True,check=True);(D/'results/production-coexist-run.log').write_text(r.stdout)
dll=L/'server-business/All31CombatAggregate/build-artifacts/bin/Tests/Debug/net8.0/Tests.dll';r=subprocess.run(['dotnet',str(dll),str(L/'inputs/quest1201-policy.json'),str(L/'server-business/All31MonsterRegistry/config/registry.v1.json'),str(D/'fixtures/production-run')],capture_output=True,text=True);(D/'results/production-tests.json').write_text(r.stdout);assert r.returncode==0,r.stderr
print('PASS production layout, old1202+1203+All31 coexistence and actualdisk tests')
