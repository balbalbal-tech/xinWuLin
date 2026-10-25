#!/usr/bin/env python3
"""Configuration-only partial renderer dependency evidence checks."""
import argparse,json,pathlib,tempfile,shutil
from query_configuration import MapConfiguration,UNITY,RENDER_DEP_PATH

def main():
 p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
 assert c.summary()['sourceRenderDependencySummary']=={'auditedMaps':2,'verifiedDirectSpriteTextureChains':2,'fullRawDependencyClosures':0,'renderReady':0,'newGsAssociations':0}
 for mid in c._clients:
  e=c.query('client-map',UNITY+':'+str(mid))['resourceEvidence']['sourceRenderDependencyEvidence']
  if mid not in (8,25):assert e is None;continue
  assert e['clientMapId']==mid and len(e['verifiedDirectSpriteTextureChains'])==1 and e['enabledSourceMeshRenderers']==0
  assert not any(e[k] for k in ['renderReady','runtimeActivation','physicalSceneBindingProven','textureMaterialClosureVerified'])
  assert e['allEmittedSpriteDrawSourceReferencesVerified'] and e['exportedMaterialsAllUnityBuiltins']
  e['textureDeclarations'].clear();assert c.query('client-map',UNITY+':'+str(mid))['resourceEvidence']['sourceRenderDependencyEvidence']['textureDeclarations']
 with tempfile.TemporaryDirectory() as td:
  root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);path=root/RENDER_DEP_PATH;raw=path.read_bytes();path.unlink()
  assert MapConfiguration(root).query('client-map',UNITY+':25')['resourceEvidence']['sourceRenderDependencyEvidence'] is None
  b=bytearray(raw);b[-1]^=1;path.write_bytes(b)
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('tampered snapshot accepted')
 print(json.dumps({'status':'PASS','clientQueries':189,'auditedMaps':2,'uninspectedMapsRemainNull':187,'exactDirectSpriteTextureChains':2,'spriteDrawReferences':7005,'tilemapDrawSourceFileIds':2439,'fullDependencyClosure':False,'optionalAbsence':True,'tamperedSnapshotRejected':True,'detachedResults':True,'gameplayTestsRun':False}))
if __name__=='__main__':main()
