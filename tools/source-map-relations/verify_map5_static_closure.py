#!/usr/bin/env python3
"""Pure map5 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP5_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':5')['resourceEvidence']['sourceStaticClosureEvidence']
assert not e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==2087 and e['verifiedSourceMetaFiles']==2085
assert e['verifiedOriginalTextureBytes']==926 and e['independentConvertedPngWitnessCount']==925 and not e['allConvertedPngPayloadsIndependentlyVerified'] and e['allConvertedPngPayloadsVerified']
assert e['verifiedDefaultStateAnimations']==15
assert e['sharedPayloadWitnessCount']==1 and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==7 and e['verifiedSpriteTextureEdges']==1120
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
assert e['sourceMeshRendererComponents']==237 and e['enabledSourceMeshRenderers']==0
assert e['disabledMeshRendererNonBuiltinMaterialGuids']==[]
assert len(e['unsupportedExportMaterials'])==1
assert e['sourceMaterialBoundaryEvidence']['runtimeTextureBindingProven'] is False
assert e['sourceMaterialBoundaryEvidence']['originalTexturePathKnown'] is False
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':5')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP5_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':5')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71,86,134,93,107,33,29,3,27,1,34):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map5 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map5 chunk accepted')
  part.write_bytes(raw)
 for name in ('material-evidence.json','material-texture-discovery-boundary.json','material-source-witnesses.v1.json.gz'):
  part=bundle/name;raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except (ValueError,FileNotFoundError):pass
  else:raise AssertionError('missing map5 mandatory companion accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map5 mandatory companion accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','sourcePayloads':2087,'metaFiles':2085,'verifiedConvertedTextures':926,'independentConvertedTextures':925,'sharedPayloadWitnesses':1,'sceneTileArrays':7,'spriteTextureEdges':1120,'priorSeventeenMapQueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
