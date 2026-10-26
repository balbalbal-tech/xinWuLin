from pathlib import Path
import hashlib,json,shutil
here=Path(__file__).resolve().parent; overlay=here.parents[1]; task=overlay.parent; root=task.parent
out=task/'build/runtime/client';out.mkdir(parents=True,exist_ok=True)
native=root/'full-world-asset-materialization-20261026/client/assets';render=root/'map168-render-source-recovery-20261026/overlay/client/assets'
def link(src,dst):
 dst.parent.mkdir(parents=True,exist_ok=True)
 if dst.is_symlink():
  if dst.resolve()!=src.resolve():raise RuntimeError(('wrong existing link',dst))
 elif dst.exists():raise RuntimeError(('not link',dst))
 else:dst.symlink_to(src,target_is_directory=src.is_dir())
for name in ['fonts','characters']:link(native/name,out/'assets'/name)
for src in (native/'maps').iterdir():
 if src.is_dir() and src.name not in ['textures','10168_yanzhixiaozhu']:link(src,out/'assets/maps'/src.name)
textures=out/'assets/maps/textures';textures.mkdir(parents=True,exist_ok=True)
for tree in [native/'maps/textures',render/'maps/textures']:
 for src in tree.iterdir():
  dst=textures/src.name
  if dst.exists():
   if hashlib.sha256(dst.read_bytes()).digest()!=hashlib.sha256(src.read_bytes()).digest():raise RuntimeError(('texture identity collision',src))
  else:link(src,dst)
mapdir=out/'assets/maps/10168_yanzhixiaozhu';mapdir.mkdir(parents=True,exist_ok=True)
for name in ['map.json','ground.json.gz','rendering.json.gz']:link(render/'maps/10168_yanzhixiaozhu'/name,mapdir/name)
link(overlay/'client/assets/maps/10168_yanzhixiaozhu/NEW-navigation168.json',mapdir/'NEW-navigation168.json')
print(json.dumps({'clientAssetsRoot':str(out),'configuration':str(overlay/'config/configured-world/maps.NEW168.v1.json'),'saveMustBeSeparate':str(task/'build/runtime/save-NEW168'),'navigationUse':'NEW-map168-point-agent-isolated-test-v1'},indent=2))
