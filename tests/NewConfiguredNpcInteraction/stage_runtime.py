from pathlib import Path
import os,shutil,hashlib,json
here=Path(__file__).resolve().parent;overlay=here.parents[1];task=overlay.parent;root=task.parent
source=root/'experimental-road170-profile-integration-20261026/build/client';output=task/'build/client';ui=root/'new-world-npc-dialogue-ui-20261026/overlay/client/assets'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
planned={}
for tree in [source/'assets',ui]:
 for directory,names,files in os.walk(tree,followlinks=False):
  directory=Path(directory)
  if directory.is_symlink() or any((directory/n).is_symlink() for n in names+files):raise RuntimeError('runtime assets must have real ancestors and regular files: '+str(directory))
  for name in files:
   src=directory/name;rel=src.relative_to(tree)
   if rel in planned and sha(planned[rel])!=sha(src):raise RuntimeError('conflicting source asset '+str(rel))
   planned[rel]=src
# Preflight all collisions before materialization; never write through a shared hardlink.
for rel,src in planned.items():
 dst=output/'assets'/rel
 if dst.is_symlink() or dst.exists() and sha(dst)!=sha(src):raise RuntimeError('output asset collision '+str(dst))
for rel,src in planned.items():
 dst=output/'assets'/rel;dst.parent.mkdir(parents=True,exist_ok=True)
 if not dst.exists():os.link(src,dst)
for src in source.rglob('*.tscn'):
 if not any(p in {'.godot','assets','assets-symlink-staging-retained','bin','obj'} for p in src.relative_to(source).parts):
  dst=output/src.relative_to(source);dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dst)
shutil.copyfile(source/'project.godot',output/'project.godot')
report={'files':len(planned),'regularFileHardlinks':True,'symlinks':0,'originalAssetsNeverWritten':True,'uiManifest':'new-world-npc-dialogue-ui-20261026/manifest.json','uiManifestSha256':sha(root/'new-world-npc-dialogue-ui-20261026/manifest.json')}
(task/'results/asset-materialization.json').write_text(json.dumps(report,indent=2)+'\n');print(report)
