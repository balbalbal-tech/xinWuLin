from pathlib import Path
import xml.etree.ElementTree as E,shutil,json,hashlib
W=Path.cwd();T=W/'new-world-combat-host-20261026';B=W/'new-world-quest1201-host-20261026';inputs={}
for kind,project in [('shared','Jianxia2.Shared.csproj'),('server','Jianxia2.BusinessHost.csproj')]:
 tree=E.parse(B/'build'/kind/project);root=tree.getroot();prefix=T/'overlay'/('shared' if kind=='shared' else 'server-business/Online');seen=set();rows=[]
 for node in root.findall('.//Compile'):
  rel=node.get('Link');src=prefix/rel
  if not src.exists():src=Path(node.get('Include'))
  node.set('Include',str(src));seen.add(rel);rows.append((rel,src))
 for node in root.findall('.//HintPath'):
  if node.text:node.text=node.text.replace(str(B/'build/shared'),str(T/'build/shared'))
 for node in root.findall('.//ProjectReference'):
  if 'build/shared' in node.get('Include'):node.set('Include',str(T/'build/shared/Jianxia2.Shared.csproj'))
 g=E.SubElement(root,'ItemGroup')
 for src in prefix.rglob('*.cs'):
  rel=src.relative_to(prefix).as_posix()
  if rel not in seen:E.SubElement(g,'Compile',Include=str(src),Link=rel);rows.append((rel,src))
 if kind=='server':
  for src in (W/'new-world-combat-host-bridge-20261026/src').glob('*.cs'):E.SubElement(g,'Compile',Include=str(src),Link='CombatBridge/'+src.name);rows.append(('CombatBridge/'+src.name,src))
  for projectref in ['new-world-combat-health-replication-20261026/src/CombatHealthReplication.csproj','new-world-combat-quest-aggregate-20261026/store/CombatQuestAggregate.csproj']:E.SubElement(g,'ProjectReference',Include=str(W/projectref))
 E.indent(tree);tree.write(T/'build'/kind/project,encoding='utf-8',xml_declaration=True)
 inputs[kind]=[{'link':r,'source':str(p),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for r,p in rows]
shutil.copyfile(B/'build/NuGet.Config',T/'build/NuGet.Config');(T/'source-inputs.json').write_text(json.dumps(inputs,indent=2)+'\n')
