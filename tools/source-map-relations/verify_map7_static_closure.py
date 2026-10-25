#!/usr/bin/env python3
"""Pure map7 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP7_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':7')['resourceEvidence']['sourceStaticClosureEvidence']
assert e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==2027 and e['verifiedSourceMetaFiles']==2025
assert e['verifiedOriginalTextureBytes']==881 and e['independentConvertedPngWitnessCount']==880 and not e['allConvertedPngPayloadsIndependentlyVerified'] and e['allConvertedPngPayloadsVerified']
assert e['verifiedDefaultStateAnimations']==10
assert e['sharedPayloadWitnessCount']==1 and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==7 and e['verifiedSpriteTextureEdges']==1098
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
assert e['sourceMeshRendererComponents']==172 and e['enabledSourceMeshRenderers']==1
assert not e['disabledMeshRendererNonBuiltinMaterialGuids']
assert e['sourceSerializedHierarchyBoundaryEvidence']['unexportedNonNullSpriteCount']==87
assert e['sourceSerializedHierarchyBoundaryEvidence']['sourceHierarchyActiveEnabledMeshRendererCount']==0
assert e['sourceInactiveOriginalAssetCoverageEvidence']['mapPayloadRetainsAll87InactiveSpriteRecords']
assert e['sourceInactiveOriginalAssetCoverageEvidence']['verifiedOriginalInactiveSpriteTextureEdgeCount']==8
assert not e['sourceInactiveOriginalAssetCoverageEvidence']['sourceSemanticCompletenessClaimed']
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':7')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP7_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':7')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71,86,134,93,107,33,29,3,27,1,34,5,22):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map7 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map7 chunk accepted')
  part.write_bytes(raw)
 for name in ('source-hierarchy-evidence.json.gz','omitted-source-asset-coverage.json.gz'):
  part=bundle/name;raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except (ValueError,FileNotFoundError):pass
  else:raise AssertionError('missing mandatory map7 companion accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt mandatory map7 companion accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','sourcePayloads':2027,'metaFiles':2025,'verifiedConvertedTextures':881,'independentConvertedTextures':880,'sharedPayloadWitnesses':1,'sceneTileArrays':7,'spriteTextureEdges':1098,'priorNineteenMapQueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
