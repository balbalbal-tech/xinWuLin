from pathlib import Path
import shutil,os,xml.etree.ElementTree as E,json,hashlib
W=Path.cwd();T=W/'new-world-quest1203-host-20261026';B=W/'new-world-combat-host-20261026/build/client';D=T/'build/client';D.mkdir(exist_ok=True)
for p in B.rglob('*'):
 rel=p.relative_to(B)
 if any(x in ('.godot','obj','bin') for x in rel.parts):continue
 out=D/rel
 if p.is_symlink():raise RuntimeError('symlink rejected '+str(p))
 if p.is_dir():out.mkdir(parents=True,exist_ok=True);continue
 out.parent.mkdir(parents=True,exist_ok=True)
 if rel.parts[0]=='assets':
  if not out.exists():os.link(p,out)
  elif out.read_bytes()!=p.read_bytes():raise RuntimeError('asset conflict '+str(rel))
 else:
  if not out.exists() or out.read_bytes()!=p.read_bytes():shutil.copyfile(p,out)
for folder in [T/'overlay/client',W/'new-world-quest1203-client-20261026/overlay/client',W/'new-world-quest1203-ui-20261026/overlay/client']:
 for p in folder.rglob('*'):
  if not p.is_file():continue
  out=D/p.relative_to(folder);out.parent.mkdir(parents=True,exist_ok=True)
  if not out.exists() or out.read_bytes()!=p.read_bytes():
   if out.exists():out.unlink()
   shutil.copyfile(p,out)
tree=E.parse(D/'Client.csproj');root=tree.getroot()
for g in root.findall('ItemGroup'):
 for n in list(g):
  if n.tag=='Compile':g.remove(n)
for h in root.findall('.//HintPath'):
 if h.text:h.text=h.text.replace('new-world-combat-host-20261026/build/shared','new-world-quest1203-host-20261026/build/shared')
for n in root.findall('.//CompilerGeneratedFilesOutputPath'):n.text=str(T/'build/client-generated')
for n in root.findall('.//WriteLinesToFile'):n.set('File',str(T/'build'/Path(n.get('File')).name))
g=E.SubElement(root,'ItemGroup');rows=[]
for p in sorted(D.rglob('*.cs')):
 if any(x in ('.godot','obj','bin') for x in p.relative_to(D).parts):continue
 rel=p.relative_to(D).as_posix();E.SubElement(g,'Compile',Include=rel);rows.append({'link':rel,'source':str(p),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
E.indent(tree);tree.write(D/'Client.csproj',encoding='utf-8',xml_declaration=True)
inputs=json.loads((T/'source-inputs.json').read_text());inputs['client']=rows;(T/'source-inputs.json').write_text(json.dumps(inputs,indent=2)+'\n');print('client physical sources',len(rows))

import runpy
runpy.run_path(str(T/"build/stage_resources.py"))
