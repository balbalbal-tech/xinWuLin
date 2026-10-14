from pathlib import Path
import hashlib,json,shutil,xml.etree.ElementTree as ET
R=Path(__file__).resolve().parent; W=R.parent; S=R/'source'
roots=[W/(n+'-candidate')/'source' for n in ['player-task-state-binding','player-prechecker-leaf','player-runtime-state-leaf','player-localqueue-consumer','player-visit-context']]
seen=set();records=[]
def copyproject(module):
 if module in seen:return
 seen.add(module);relative=Path('server/GS')/module
 choices=[r/relative for r in roots if (r/relative).exists()]
 assert choices,module
 src=choices[0]; dest=S/relative;dest.mkdir(parents=True,exist_ok=True)
 for p in sorted(src.iterdir()):
  if p.suffix not in ['.cs','.csproj']:continue
  b=p.read_bytes()
  for other in choices[1:]:
   if (other/p.name).exists():assert (other/p.name).read_bytes()==b,(module,p.name)
  (dest/p.name).write_bytes(b);records.append({'path':str(relative/p.name),'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest(),'gitBlobSha1':hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest(),'source':str(p)})
 for p in dest.glob('*.csproj'):
  for node in ET.parse(p).iter('ProjectReference'):copyproject(Path(node.attrib['Include']).parts[1])
  for node in ET.parse(p).iter('Compile'):
   inc=node.attrib.get('Include','')
   if not inc.startswith('../'):continue
   rel=(relative/Path(inc)).as_posix(); rel=Path(__import__('os').path.normpath(rel))
   candidates=[r/rel for r in roots if (r/rel).is_file()];assert candidates,rel
   q=candidates[0];b=q.read_bytes();target=S/rel;target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(b)
   records.append({'path':str(rel),'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest(),'gitBlobSha1':hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest(),'source':str(q)})
for module in ['PlayerLifetime','PlayerTaskStateBinding','PlayerPreCheckerLeaves','PlayerRuntimeStateLeaf','PlayerLocalQueueConsumer','CheckerComposition']:copyproject(module)
(R/'DEPENDENCIES.json').write_text(json.dumps(sorted(records,key=lambda x:x['path']),indent=2)+'\n')
(S/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
shutil.copytree(W/'player-prechecker-composition-plan',R/'study',dirs_exist_ok=True)
print(len(records),len(seen))
