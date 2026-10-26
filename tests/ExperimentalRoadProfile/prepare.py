from pathlib import Path
import json,hashlib,xml.etree.ElementTree as E,shutil
here=Path(__file__).resolve().parent; overlay=here.parents[1]; task=overlay.parent; root=task.parent
base=root/'semantic-integration-20261025/src'; build=task/'build';build.mkdir(exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def project(name,base_proj,source_dir,override_dir):
 p=E.parse(base_proj);r=p.getroot();props=r.find('PropertyGroup');E.SubElement(props,'EnableDefaultCompileItems').text='false';E.SubElement(props,'AssemblyName').text=name
 # Replace source relative items. Existing built dependency assemblies are read-only inputs.
 for group in r.findall('ItemGroup'):
  for item in list(group):
   if item.tag=='Compile' and 'Remove' in item.attrib:group.remove(item);continue
   for attr in ('Include','Update'):
    if attr in item.attrib and item.tag in {'Compile','EmbeddedResource','Content','ProjectReference','None'}:item.set(attr,str((base_proj.parent/item.attrib[attr]).resolve()))
   if item.tag=='ProjectReference':
    path=Path(item.attrib['Include']);group.remove(item)
    if path.name=='Jianxia2.Shared.csproj':dll=build/'shared/bin/Release/net8.0/Jianxia2.Shared.dll'
    else:
     dlls=list((base/'server-business/Online/bin/Release/net8.0').glob('*.dll'))
     ns=E.parse(path).findtext('.//AssemblyName') or path.stem
     dll=next((d for d in dlls if d.stem==ns),None)
     if dll is None:raise RuntimeError(('missing assembly',path,ns))
    ref=E.SubElement(group,'Reference',Include=dll.stem);E.SubElement(ref,'HintPath').text=str(dll)
 sources={p.relative_to(source_dir).as_posix():p for p in source_dir.rglob('*.cs') if not set(p.relative_to(source_dir).parts)&{'bin','obj','MobileWorldProtocol','MobileMovementProtocol','MobileAttributeProtocol'}}
 sources.update({p.relative_to(override_dir).as_posix():p for p in override_dir.rglob('*.cs')})
 g=E.SubElement(r,'ItemGroup')
 for rel,p in sorted(sources.items()):E.SubElement(g,'Compile',Include=str(p),Link=rel)
 target=build/('shared' if name=='Jianxia2.Shared' else 'server');target.mkdir(exist_ok=True);out=target/(name+'.csproj');E.indent(r);E.ElementTree(r).write(out,encoding='utf-8',xml_declaration=True)
 return out,sources
shared,_=project('Jianxia2.Shared',base/'shared/Jianxia2.Shared.csproj',base/'shared',overlay/'shared')
server,_=project('Jianxia2.BusinessHost',base/'server-business/Online/Jianxia2.BusinessHost.csproj',base/'server-business/Online',overlay/'server-business/Online')
p=E.parse(server);r=p.getroot();g=E.SubElement(r,'ItemGroup');existing={x.get('Include') for x in r.iter('Reference')}
dependency_manifest=json.loads((base/'server-business/Online/bin/Release/net8.0/Jianxia2.BusinessHost.deps.json').read_text())
runtime_names={name for target in dependency_manifest['targets'].values() for library in target.values() for name in library.get('runtime',{})}
for dll in sorted((base/'server-business/Online/bin/Release/net8.0').glob('*.dll')):
 if dll.name not in runtime_names:continue
 if dll.stem in existing or dll.stem in {'Jianxia2.BusinessHost','Jianxia2.Shared'}:continue
 ref=E.SubElement(g,'Reference',Include=dll.stem);E.SubElement(ref,'HintPath').text=str(dll)
E.indent(r);p.write(server,encoding='utf-8',xml_declaration=True)
client_base=root/'world-map-count-clarity-20261026/full-client-check/Client.csproj';p=E.parse(client_base);r=p.getroot()
for x in r.iter('CompilerGeneratedFilesOutputPath'):x.text=str(build/'client/generated')
for item in r.iter('Compile'):
 rel=item.get('Link');override=overlay/'client'/rel
 if override.exists():item.set('Include',str(override))
for item in r.iter('HintPath'):
 if item.text.endswith('Jianxia2.Shared.dll'):item.text=str(build/'shared/bin/Release/net8.0/Jianxia2.Shared.dll')
existing={x.get('Link') for x in r.iter('Compile')};g=E.SubElement(r,'ItemGroup')
for new in (overlay/'client').rglob('*.cs'):
 rel=new.relative_to(overlay/'client').as_posix()
 if rel not in existing:E.SubElement(g,'Compile',Include=str(new),Link=rel)
(build/'client').mkdir(exist_ok=True);E.indent(r);p.write(build/'client/Client.csproj',encoding='utf-8',xml_declaration=True)
config_path=base/'config/configured-world/maps.v1.json';config=json.loads(config_path.read_bytes());row=next(m for m in config['maps'] if m['clientMapId']==168)
render=root/'map168-render-source-recovery-20261026/overlay/client/assets/maps/10168_yanzhixiaozhu'
row['experimentalNavigation']={'kind':'NEW-source-road-point-navigation-v1','rule':'NEW-point-agent-on-source-road-v1','artifactSha256':sha(overlay/'docs/experimental-road-profile/NEW-navigation168.json'),'entryPolicy':'NEW-max-triangle-inradius-entry-v1-not-original-spawn','entryX':17.777938801303524,'entryY':0,'entryZ':8.04623803528476,'bundle':{'mapSha256':sha(render/'map.json'),'groundSha256':sha(render/'ground.json.gz'),'renderingSha256':sha(render/'rendering.json.gz')}}
(here/'data').mkdir(exist_ok=True);(here/'data/maps.NEW168.integration-test.json').write_text(json.dumps(config,ensure_ascii=False,indent=2)+'\n')
(overlay/'config/configured-world').mkdir(parents=True,exist_ok=True)
shutil.copyfile(here/'data/maps.NEW168.integration-test.json',overlay/'config/configured-world/maps.NEW168.v1.json')
(build/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
# Run pure tests against the actual new shared assembly + configured-world sources; no Godot, server or Lua execution.
check=build/'check';check.mkdir(exist_ok=True)
r=E.Element('Project',Sdk='Microsoft.NET.Sdk');p=E.SubElement(r,'PropertyGroup')
for k,v in {'TargetFramework':'net8.0','OutputType':'Exe','ImplicitUsings':'enable','Nullable':'enable','EnableDefaultCompileItems':'false','TreatWarningsAsErrors':'true'}.items():E.SubElement(p,k).text=v
g=E.SubElement(r,'ItemGroup');ref=E.SubElement(g,'Reference',Include='Jianxia2.Shared');E.SubElement(ref,'HintPath').text=str(build/'shared/bin/Release/net8.0/Jianxia2.Shared.dll')
for p in [here/'Program.cs',overlay/'server-business/Online/New_ConfiguredWorldCatalog.cs',overlay/'server-business/Online/New_ConfiguredWorldTravel.cs',base/'server-business/Online/New_ConfiguredWorldSave.cs',overlay/'server-business/Online/New_ConfiguredWorldRoadCandidateAssets.cs',overlay/'client/Business/New_ConfiguredWorldLaunchOptions.cs',root/'world-map-count-clarity-20261026/full-client-check/client/World/SourceGroundSampler.cs']:
 E.SubElement(g,'Compile',Include=str(p))
E.indent(r);E.ElementTree(r).write(check/'Check.csproj',encoding='utf-8',xml_declaration=True)
print(json.dumps({'shared':str(shared),'server':str(server),'client':str(build/'client/Client.csproj'),'originalConfigSha256':sha(config_path),'testConfigSha256':sha(here/'data/maps.NEW168.integration-test.json'),'bundle':row['experimentalNavigation']['bundle']},indent=2))
