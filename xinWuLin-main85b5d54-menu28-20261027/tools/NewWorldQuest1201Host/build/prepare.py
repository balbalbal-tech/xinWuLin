from pathlib import Path
import json,xml.etree.ElementTree as E,shutil,os
W=Path.cwd();T=W/'new-world-quest1201-host-20261026';B=W/'new-configured-world-npc-interaction-20261026';S=json.loads((B/'source-inputs.json').read_text())
for kind,project in [('shared','Jianxia2.Shared.csproj'),('server','Jianxia2.BusinessHost.csproj')]:
 d=T/'build'/kind;d.mkdir(exist_ok=True)
 tree=E.parse(B/'build'/kind/project);root=tree.getroot()
 for g in root.findall('ItemGroup'):
  for n in list(g):
   if n.tag=='Compile':g.remove(n)
   elif n.tag=='ProjectReference':n.set('Include',str(T/'build/shared/Jianxia2.Shared.csproj'))
 
 for hint in root.findall('.//HintPath'):
  if hint.text and 'new-configured-world-npc-interaction-20261026/build/shared/' in hint.text:hint.text=hint.text.replace('new-configured-world-npc-interaction-20261026','new-world-quest1201-host-20261026')
 g=E.SubElement(root,'ItemGroup'); rows=[]
 for item in S[kind]:
  rel=item['link']; key=('server-business/Online/'+rel if kind=='server' else 'shared/'+rel)
  override=T/'overlay'/key;src=override if override.exists() else Path(item['source']);rows.append((rel,src))
 keys={p for p,s in rows};prefix=T/'overlay'/('shared' if kind=='shared' else 'server-business/Online')
 for p in prefix.rglob('*.cs'):
  rel=p.relative_to(prefix).as_posix()
  if rel not in keys:rows.append((rel,p))
 for rel,src in rows:E.SubElement(g,'Compile',Include=str(src),Link=rel)
 if kind=='server':E.SubElement(g,'ProjectReference',Include=str(W/'new-world-quest1201-persistence-20261026/authority/QuestAuthority.csproj'))
 E.indent(tree);tree.write(d/project,encoding='utf-8',xml_declaration=True)
shutil.copyfile(B/'build/NuGet.Config',T/'build/NuGet.Config')
# Physical Godot project: no external Compile Link ScriptPath, no asset symlink ancestors.
d=T/'build/client';d.mkdir(exist_ok=True)
for p in (B/'build/client').rglob('*'):
 rel=p.relative_to(B/'build/client')
 if any(v in ('.godot','bin','obj') for v in rel.parts) or p.suffix=='.cs' or p.name=='Client.csproj':continue
 out=d/rel
 if p.is_symlink():raise RuntimeError('no symlink '+str(p))
 if p.is_dir():out.mkdir(exist_ok=True,parents=True)
 elif not out.exists():
  out.parent.mkdir(parents=True,exist_ok=True)
  if rel.parts[0]=='assets':os.link(p,out)
  else:shutil.copyfile(p,out)
rows=[]
for item in S['client']:
 rel=item['link'];src=T/'overlay/client'/rel
 if not src.exists():src=Path(item['source'])
 rows.append((rel,src))
keys={r for r,s in rows}
for folder in [T/'overlay/client',W/'new-world-quest1201-ui-20261026/overlay/client',W/'new-world-quest1201-dialogue-ui-20261026/overlay/client']:
 for p in folder.rglob('*.cs'):
  rel=p.relative_to(folder).as_posix()
  if rel not in keys:rows.append((rel,p));keys.add(rel)
for rel,src in rows:
 out=d/rel;out.parent.mkdir(exist_ok=True,parents=True)
 if out.exists():out.unlink()
 shutil.copyfile(src,out)
for folder in [W/'new-world-quest1201-ui-20261026/overlay/client/assets',W/'new-world-quest1201-dialogue-ui-20261026/overlay/client/assets',W/'new-world-quest1201-ui-20261026/overlay/assets',W/'new-world-quest1201-dialogue-ui-20261026/overlay/assets']:
 if folder.exists():
  for src in folder.rglob('*'):
   if not src.is_file():continue
   out=d/'assets'/src.relative_to(folder);out.parent.mkdir(exist_ok=True,parents=True)
   if out.exists():out.unlink()
   shutil.copyfile(src,out)
tree=E.parse(B/'build/client/Client.csproj');root=tree.getroot()
for node in root.findall('.//CompilerGeneratedFilesOutputPath'):node.text=str(T/'build/client-generated')
for g in root.findall('ItemGroup'):
 for n in list(g):
  if n.tag=='Compile':g.remove(n)
for h in root.findall('.//HintPath'):
 if h.text and 'new-configured-world-npc-interaction-20261026/build/shared/' in h.text:h.text=h.text.replace('new-configured-world-npc-interaction-20261026','new-world-quest1201-host-20261026')
for n in root.findall('.//WriteLinesToFile'):
 n.set('File',str(T/'build'/Path(n.get('File')).name))
g=E.SubElement(root,'ItemGroup')
for rel,src in rows:E.SubElement(g,'Compile',Include=rel)
E.indent(tree);tree.write(d/'Client.csproj',encoding='utf-8',xml_declaration=True)
print('physical client sources',len(rows))

# Manifests declare reused resources outside their code-only overlays. Stage their full closure.
import runpy
asset_stage=runpy.run_path(str(T/"build/stage_ui_assets.py"))["stage"]()
(T/"results/ui-asset-stage-proof.json").write_text(json.dumps(asset_stage,indent=2)+"\n")
