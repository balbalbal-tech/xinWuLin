from pathlib import Path
import json,hashlib,glob,xml.etree.ElementTree as ET
R=Path(__file__).resolve().parent;S=R/'source'
def row(p):
 b=p.read_bytes();return dict(path=str(p.relative_to(S)),bytes=len(b),sha256=hashlib.sha256(b).hexdigest(),gitBlobSha1=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest())
closure=json.loads((R/'PDB_CLOSURE.json').read_text());paths={S/e['path'] for e in closure['uniqueDocuments'] if not e['generated']};projects=set();refs=set();resources=set()
for assets in S.rglob('project.assets.json'):
 restore=json.loads(assets.read_text())['project']['restore'];p=Path(restore['projectPath']);p.relative_to(S);projects.add(p)
 for fw in restore['frameworks'].values():
  for ref in fw.get('projectReferences',{}):refs.add(Path(ref))
assert refs<=projects,sorted(map(str,refs-projects))
for p in projects:
 paths.add(p)
 for node in ET.parse(p).iter('Content'):
  pattern=node.get('Include')
  if not pattern:continue
  assert '$(' not in pattern,pattern
  for text in glob.glob(str(p.parent/pattern),recursive=True):
   item=Path(text).resolve()
   if item.is_file():item.relative_to(S);resources.add(item)
for root in [S/'server-business/ModernLua/data/npc-learning']:
 resources.update(p for p in root.rglob('*') if p.is_file())
resources.add(S/'docs/mobile-bootstrap-godot/godot-static-projection.json');resources.add(S/'NuGet.Config')
paths|=resources
rows=[row(p) for p in sorted(paths)]
prior=R.parent/'connection-map-channel-candidate/overlay/docs/connection-map-channel-20261014/BUILD_INPUTS.json';old={e['path']:e for e in json.loads(prior.read_text())['files']};scope={e['path'] for e in json.loads((R/'review-snapshot-v11/MANIFEST.json').read_text())};special={'shared/MobileWorldProtocol/MobileMovementCodec.cs','client/Networking/GameConnection.cs'}
fresh={e['path']:e for e in json.loads((R/'SUPPLEMENTAL_RESOURCE_BINDINGS.json').read_text())};unchanged=[];candidate=[];supplemental=[];exceptions=[]
for e in rows:
 p=e['path']
 if p in scope|special:candidate.append(e)
 elif p in old and old[p]['sha256']==e['sha256']:unchanged.append(e)
 elif p in fresh and fresh[p]['sha256']==e['sha256']:supplemental.append(e)
 else:exceptions.append(e)
assert not exceptions,exceptions
out={'note':'Actual portable-PDB non-generated source, restored project/reference closure, explicit Content, actual Lua data and launch projection/config. Reuses earlier sealed byte bindings, not new per-file network reads. NuGet.Config is validation-only.','files':rows,'projectCount':len(projects),'resourceCount':len(resources),'unchangedPriorInputs':len(unchanged),'freshSupplementalResources':len(supplemental),'candidateOrApprovedDependencies':candidate,'priorInputManifest':str(prior),'priorInputManifestSha256':hashlib.sha256(prior.read_bytes()).hexdigest(),'notACompleteMainCheckout':True}
(R/'BUILD_INPUTS.json').write_text(json.dumps(out,indent=2)+'\n');print('bound',len(rows),'inputs,',len(projects),'projects,',len(resources),'resource/config files')
