#!/usr/bin/env python3
"""Pure map36 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP36_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':36')['resourceEvidence']['sourceStaticClosureEvidence']
assert e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==2231 and e['verifiedSourceMetaFiles']==2229
assert e['verifiedOriginalTextureBytes']==939 and e['independentConvertedPngWitnessCount']==936 and not e['allConvertedPngPayloadsIndependentlyVerified'] and e['allConvertedPngPayloadsVerified']
assert e['verifiedDefaultStateAnimations']==17
assert e['sharedPayloadWitnessCount']==3 and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==15 and e['verifiedSpriteTextureEdges']==1238
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
assert e['sourceMeshRendererComponents']==338 and e['enabledSourceMeshRenderers']==0
assert not e['disabledMeshRendererNonBuiltinMaterialGuids']
assert e['sourceSerializedHierarchyBoundaryEvidence']['unexportedNonNullSpriteCount']==1
assert e['sourceSerializedHierarchyBoundaryEvidence']['sourceHierarchyActiveEnabledMeshRendererCount']==0
assert e['sourceInactiveOriginalAssetCoverageEvidence']['mapPayloadRetainsAllOmittedInactiveSpriteRecords']
assert e['sourceInactiveOriginalAssetCoverageEvidence']['verifiedOriginalInactiveSpriteTextureEdgeCount']==1
assert not e['sourceInactiveOriginalAssetCoverageEvidence']['sourceSemanticCompletenessClaimed']
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':36')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP36_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':36')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71,86,134,93,107,33,29,3,27,1,34,5,22,7,4):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map36 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map36 chunk accepted')
  part.write_bytes(raw)
 for name in ('source-hierarchy-evidence.json.gz','omitted-source-asset-coverage.json.gz'):
  part=bundle/name;raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except (ValueError,FileNotFoundError):pass
  else:raise AssertionError('missing mandatory map36 companion accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt mandatory map36 companion accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','sourcePayloads':2231,'metaFiles':2229,'verifiedConvertedTextures':939,'independentConvertedTextures':936,'sharedPayloadWitnesses':3,'sceneTileArrays':15,'spriteTextureEdges':1238,'priorTwentyOneMapQueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
