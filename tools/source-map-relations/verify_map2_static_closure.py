#!/usr/bin/env python3
"""Pure map2 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP2_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':2')['resourceEvidence']['sourceStaticClosureEvidence']
assert e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==2348 and e['verifiedSourceMetaFiles']==2346
assert e['verifiedOriginalTextureBytes']==1070 and e['independentConvertedPngWitnessCount']==1070 and e['allConvertedPngPayloadsIndependentlyVerified']
assert e['verifiedDefaultStateAnimations']==19
assert not e.get('sharedPayloadWitnessCount') and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==4 and e['verifiedSpriteTextureEdges']==1215
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
assert e['sourceMeshRendererComponents']==119 and e['enabledSourceMeshRenderers']==0
assert e['disabledMeshRendererNonBuiltinMaterialGuids']==[]
assert e['sourceInactiveInstanceAssetCoverageEvidence']['otherActiveInstanceCounts']==[5,6,5,1]
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':2')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP2_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':2')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71,86,134,93,107,33,29,3,27,1,34,5,22,7,4,36,37,35,39,41):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-hierarchy-evidence.json.gz','inactive-source-instance-asset-coverage.json.gz'):
  part=bundle/name;raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except (ValueError,FileNotFoundError):pass
  else:raise AssertionError('missing mandatory companion accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt mandatory companion accepted')
  part.write_bytes(raw)

 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map2 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map2 chunk accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','sourcePayloads':2348,'metaFiles':2346,'originalAndIndependentConvertedTextures':1070,'sceneTileArrays':4,'spriteTextureEdges':1215,'prior26MapQueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'auditMode':'UnchangedDefaultBudgets','runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
