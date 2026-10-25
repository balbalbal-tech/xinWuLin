#!/usr/bin/env python3
"""Pure map1 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP1_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':1')['resourceEvidence']['sourceStaticClosureEvidence']
assert not e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==1602 and e['verifiedSourceMetaFiles']==1600
assert e['verifiedOriginalTextureBytes']==681 and e['independentConvertedPngWitnessCount']==681 and e['allConvertedPngPayloadsIndependentlyVerified']
assert e['verifiedDefaultStateAnimations']==16
assert not e.get('sharedPayloadWitnessCount') and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==6 and e['verifiedSpriteTextureEdges']==873
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
assert e['sourceMeshRendererComponents']==134 and e['enabledSourceMeshRenderers']==1
assert e['disabledMeshRendererNonBuiltinMaterialGuids']==['61c15a7735bb07044813cc37e6f3ff4b']
assert len(e['unsupportedExportMaterials'])==59
assert e['sourceMaterialBoundaryEvidence']['runtimeTextureBindingProven'] is False
assert e['sourceLocalRendererStateEvidence']['meshRendererEnabledCount']==1
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':1')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP1_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':1')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71,86,134,93,107,33,29,3,27):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map1 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map1 chunk accepted')
  part.write_bytes(raw)
 for name in ('material-evidence.json','source-renderer-states.json','disabled-mesh-material-boundary.json','material-source-witnesses.v1.json.gz'):
  part=bundle/name;raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except (ValueError,FileNotFoundError):pass
  else:raise AssertionError('missing map1 mandatory companion accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map1 mandatory companion accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','sourcePayloads':1602,'metaFiles':1600,'originalAndIndependentConvertedTextures':681,'sceneTileArrays':6,'spriteTextureEdges':873,'priorFifteenMapQueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
