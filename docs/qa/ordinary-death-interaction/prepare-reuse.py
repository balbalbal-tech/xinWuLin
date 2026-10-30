from pathlib import Path
import os,json,shutil,hashlib,xml.etree.ElementTree as ET,glob
b=Path('recovery-2350/client/ordinary-death-interaction');held=Path('recovery-2350/client/ordinary-death-display');stage=held/'stage';base=Path('recovery-2350/integration-guide-destination/stage');archive=held/'archive-hp-candidate';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert not archive.exists();archive.mkdir();inputs=json.loads((held/'INPUTS.json').read_text())
for row in inputs['changes']:
 p=stage/row['path'];q=archive/'sources'/row['path'];q.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,q)
for n in ['INPUTS.json','HOLD.json']:shutil.copy2(held/n,archive/n)
binpath=stage/'client/.godot/mono/temp/bin';binrows=[{'path':str(p.relative_to(binpath)),'sha256':sha(p),'bytes':p.stat().st_size} for p in binpath.rglob('*') if p.is_file()];binpath.rename(archive/'client-bin');(archive/'BIN_MANIFEST.json').write_text(json.dumps(binrows,indent=2)+'\n')
for row in inputs['changes']:
 rel=row['path'];p=stage/rel
 if (base/rel).exists():shutil.copy2(base/rel,p)
 else:p.rename(archive/('removed-'+p.name))
changes=[]
for overlay in [b/'overlay',Path('recovery-2350/client/death-interaction-gate/overlay')]:
 for p in overlay.rglob('*.cs'):
  rel=p.relative_to(overlay);q=stage/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,q);changes.append({'path':str(rel),'source':str(p),'sha256':sha(p),'before':sha(base/rel) if (base/rel).exists() else None})
def files(root):
 out={}
 for d,dirs,names in os.walk(root):
  dirs[:]=[x for x in dirs if x not in {'.godot','bin','obj','.git'}]
  for n in names:
   p=Path(d)/n;out[str(p.relative_to(root))]=p
 return out
before,after=files(base),files(stage);diff=[n for n in set(before)|set(after) if n not in before or n not in after or sha(before[n])!=sha(after[n])];assert set(diff)=={r['path'] for r in changes},diff
embedded=[]
for project in [stage/'client/Jianxia2.Client.csproj',*list((stage/'shared').rglob('*.csproj'))]:
 for node in ET.parse(project).iter('EmbeddedResource'):
  inc=node.get('Include')
  if not inc or '$' in inc:continue
  matches=glob.glob(str(project.parent/inc),recursive=True);assert matches,(project,inc)
  for v in matches:
   p=Path(v);rel=p.relative_to(stage) if p.is_relative_to(stage) else None
   assert p.is_file();original=base/rel if rel else None;assert original and original.is_file() and sha(p)==sha(original),(project,p)
   embedded.append({'project':str(project),'include':inc,'path':str(p),'sha256':sha(p),'bytes':p.stat().st_size})
(b/'SOURCE_DIFF.json').write_text(json.dumps({'baseline':str(base),'baselineClient':'3e55a75911e4e853bf1dd4a22079bef8177935c31909e387cc8ca801351b5fff','stage':str(stage),'changes':changes,'fullStageDifferences':sorted(diff),'oldHPStageArchived':str(archive),'oldHPProductsAbsent':not (stage/'client/World/ActorView.OrdinaryDeath.cs').exists() and not(stage/'client/Business/NewOrdinaryDeathPlaybackState.cs').exists()},indent=2)+'\n');(b/'EMBEDDED_PREFLIGHT.json').write_text(json.dumps({'passed':True,'resources':embedded},indent=2)+'\n');print('fullstage differences',len(diff),'embedded exact',len(embedded))
