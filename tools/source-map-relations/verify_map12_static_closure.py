#!/usr/bin/env python3
"""Pure map12 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP12_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':12')['resourceEvidence']['sourceStaticClosureEvidence']
assert e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==3420 and e['verifiedSourceMetaFiles']==3418
assert e['verifiedOriginalTextureBytes']==1405 and e['independentConvertedPngWitnessCount']==1405 and e['allConvertedPngPayloadsIndependentlyVerified']
assert e['verifiedDefaultStateAnimations']==23
assert not e.get('sharedPayloadWitnessCount') and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==8 and e['verifiedSpriteTextureEdges']==1813
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
assert e['sourceMeshRendererComponents']==395 and e['enabledSourceMeshRenderers']==0
assert e['disabledMeshRendererNonBuiltinMaterialGuids']==[]
assert e['sourceInactiveInstanceAssetCoverageEvidence']['otherActiveInstanceCounts']==[0]
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':12')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP12_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':12')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71,86,134,93,107,33,29,3,27,1,34,5,22,7,4,36,37,35,39,41,2,14):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-hierarchy-evidence.json.gz','inactive-original-only-asset-coverage.json.gz'):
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
  else:raise AssertionError('partial map12 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map12 chunk accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','sourcePayloads':3420,'metaFiles':3418,'originalAndIndependentConvertedTextures':1405,'sceneTileArrays':8,'spriteTextureEdges':1813,'prior28MapQueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'auditMode':'UnchangedDefaultBudgets','runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
