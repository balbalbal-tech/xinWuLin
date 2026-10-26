from pathlib import Path
import hashlib,json,shutil,os
here=Path(__file__).resolve().parent;overlay=here.parents[1];task=overlay.parent;root=task.parent
out=task/'build/client';source=root/'map168-runtime-acceptance-20261026/project';render=root/'map170-render-source-recovery-20261026/overlay/client'
def link(src,dst):
 # SourceModelLoader rejects symlink ancestors: use actual directories and
 # read-only shared file bytes, never weaken the production loader policy.
 source=src.resolve(strict=True);source.relative_to(root.resolve())
 dst.absolute().relative_to(out.absolute())
 if dst.is_symlink():raise RuntimeError(('existing symlink must be retained/moved before staging',dst))
 dst.parent.mkdir(parents=True,exist_ok=True)
 if source.is_dir():
  if dst.exists() and not dst.is_dir():raise RuntimeError(('directory collision',dst))
  dst.mkdir(exist_ok=True)
  for child in sorted(source.iterdir()):link(child,dst/child.name)
 elif source.is_file():
  if dst.exists():
   if not dst.is_file() or hashlib.sha256(dst.read_bytes()).digest()!=hashlib.sha256(source.read_bytes()).digest():raise RuntimeError(('file identity collision',dst))
  else:os.link(source,dst)
 else:raise RuntimeError(('nonregular source',source))

for src in (source/'assets').iterdir():
 if src.name!='maps':link(src,out/'assets'/src.name)
for src in (source/'assets/maps').iterdir():
 if src.name not in ['textures','10170_dongfanghuazhu']:link(src,out/'assets/maps'/src.name)
textures=out/'assets/maps/textures';textures.mkdir(parents=True,exist_ok=True)
for tree in [source/'assets/maps/textures',render/'assets/maps/textures']:
 for src in tree.iterdir():
  dst=textures/src.name
  if dst.exists():
   if hashlib.sha256(dst.read_bytes()).digest()!=hashlib.sha256(src.read_bytes()).digest():raise RuntimeError(('texture identity collision',src))
  else:link(src,dst)
mapdir=out/'assets/maps/10170_dongfanghuazhu';mapdir.mkdir(parents=True,exist_ok=True)
for name in ['map.json','ground.json.gz','rendering.json.gz']:link(render/'assets/maps/10170_dongfanghuazhu'/name,mapdir/name)
link(overlay/'client/assets/maps/10170_dongfanghuazhu/NEW-navigation170.json',mapdir/'NEW-navigation170.json')
assert not any(p.is_symlink() for p in (out/'assets').rglob('*')), 'runtime assets must not contain symbolic links'
print(json.dumps({'project':str(out),'template':str(source),'sourceAssetsReadOnly':True,'configuration':str(overlay/'config/configured-world/maps.NEW168-170.v1.json'),'navigationUse':'NEW-map168-map170-point-agent-isolated-test-v1','suggestedNewSave':'runtime/new-configured-world-road168-170-v1-save'},indent=2))
