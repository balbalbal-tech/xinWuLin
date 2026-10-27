from pathlib import Path
import json,hashlib,xml.etree.ElementTree as E,difflib
D=Path(__file__).resolve().parent;W=D.parent;L=D/'layout';rows={};pins=[]
def read(rel,kind='old'):
 p=W/rel;m=json.loads(p.read_text());pins.append({'path':rel,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
 for f in m['files']:
  t=f.get('targetPath',f['path']);s=Path(f.get('sourcePath',str(p.parent/f['path'])));s=s if s.is_absolute() else W/s
  if kind=='component':t=m['recommendedProductionRoot']+'/'+f['path']
  if kind=='old' and not (t.startswith('server-business/') and not t.startswith('server-business/Online/')):continue
  if kind=='component' and not (f['path'].startswith(('core/','src/','store/','config/')) or f['path'] in ['Directory.Build.props','NuGet.Config']):continue
  b=s.read_bytes();assert hashlib.sha256(b).hexdigest()==f['sha256'];assert len(b)==f['bytes'];dst=L/t;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(b);rows[t]={'target':t,'source':str(s),'sha256':f['sha256'],'bytes':len(b)}
for rel in ['quest1201-main-integration-20261026/staged-manifest.json','combat1202-main-integration-20261026/manifest.json','guide1203-main-integration-20261026/manifest.json']:read(rel)
for name in ['registry','core','aggregate']:read('new-world-all31-combat-'+name+'-20261026/manifest.json','component')
read('new-world-all31-combat-host-20261026/manifest.json','host')
base=W/'guide1203-main-integration-20261026/overlay/server-business/Online/Jianxia2.BusinessHost.csproj';b=base.read_text();refs=[x.get('Include') for x in E.fromstring(b).iter('ProjectReference')];assert len(refs)==27
adds=['../All31MonsterRegistry/src/All31Registry.csproj','../All31Combat/core/All31Combat.csproj','../All31CombatAggregate/store/All31CombatAggregate.csproj'];n=b.replace('</Project>','  <ItemGroup>'+''.join('<ProjectReference Include="'+x+'" />' for x in adds)+'</ItemGroup>\n</Project>');assert [x.get('Include') for x in E.fromstring(n).iter('ProjectReference')]==refs+adds
out=D/'overlay/server-business/Online/Jianxia2.BusinessHost.csproj';out.parent.mkdir(parents=True,exist_ok=True);out.write_text(n)
(D/'host-project.patch').write_text(''.join(difflib.unified_diff(b.splitlines(True),n.splitlines(True),fromfile='a/server-business/Online/Jianxia2.BusinessHost.csproj',tofile='b/server-business/Online/Jianxia2.BusinessHost.csproj')))
(D/'host-delta.json').write_text(json.dumps({'base':str(base),'baseSha256':hashlib.sha256(base.read_bytes()).hexdigest(),'afterSha256':hashlib.sha256(out.read_bytes()).hexdigest(),'oldReferences':refs,'addReferences':adds,'oldCount':27,'newCount':30,'otherwiseByteIdentical':True,'fullHostBuilt':False},indent=2))
(D/'stage.json').write_text(json.dumps({'pins':pins,'files':list(rows.values())},indent=2))
(D/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
# Isolated compile probe: both original and NEW assembly families, no Host/client compilation.
p=L/'probe';p.mkdir(exist_ok=True)
projects=['../server-business/All31CombatAggregate/store/All31CombatAggregate.csproj','../server-business/WorldCombatQuestAggregate/store/CombatQuestAggregate.csproj','../server-business/WorldCombatQuestAggregate1203/store/CombatQuestAggregate1203.csproj','../server-business/WorldGuide1203Authority/src/Adapter.csproj','../server-business/CombatHealthReplication/CombatHealthReplication.csproj']
(p/'Probe.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><TreatWarningsAsErrors>true</TreatWarningsAsErrors></PropertyGroup><ItemGroup>'+''.join('<ProjectReference Include="'+x+'" />' for x in projects)+'</ItemGroup></Project>')
(p/'Program.cs').write_text('''using System.Reflection;
var expected=new[]{"All31CombatAggregate","All31Combat","All31MonsterRegistry","CombatQuestAggregate","CombatQuestAggregate1203","WorldCombatCore","GuideAuthority1203"};
foreach(var name in expected){var a=Assembly.Load(name);if(a.GetName().Name!=name)throw new Exception(name);Console.WriteLine(name+" "+a.GetTypes().Length);}
Console.WriteLine("PASS 7 distinct new/old assemblies loaded together");
''')
print('Staged',len(rows),'manifest-verified files; refs 27 -> 30')
