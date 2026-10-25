#!/usr/bin/env python3
"""Pure map33 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP33_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':33')['resourceEvidence']['sourceStaticClosureEvidence']
assert e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==1267 and e['verifiedSourceMetaFiles']==1265
assert e['verifiedOriginalTextureBytes']==504 and e['independentConvertedPngWitnessCount']==503 and not e['allConvertedPngPayloadsIndependentlyVerified']
assert e['verifiedConvertedPngWitnessCount']==504 and e['allConvertedPngPayloadsVerified']
assert e['verifiedDefaultStateAnimations']==9
assert e['sharedPayloadWitnessCount']==1 and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==13 and e['verifiedSpriteTextureEdges']==729
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
assert e['sourceNullRendererEvidence']['exactNullSpritePointerCount']==1
assert e['sourceNullRendererEvidence']['nullSpritePointerIsDistinctFromNullTexture']
assert not e['sourceNullRendererEvidence']['sourceSemanticCompletenessClaimed']
assert e['sourceUnexportedDependencyEvidence']['originalSourceTexturePaths']==505
assert e['sourceUnexportedDependencyEvidence']['sourceRenderers'][0]['gameObjectLocallyActive']==0
assert not e['sourceUnexportedDependencyEvidence']['runtimeSemanticsClaimed']
e['sourceUnexportedDependencyEvidence']['sourceRenderers'].clear();assert c.query('client-map',UNITY+':33')['resourceEvidence']['sourceStaticClosureEvidence']['sourceUnexportedDependencyEvidence']['sourceRenderers']
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':33')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP33_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':33')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71,86,134,93,107):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map33 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map33 chunk accepted')
  part.write_bytes(raw)
 for name in ('source-null-sprite-renderers.v1.json','unexported-source-evidence.json'):
  part=bundle/name;raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('missing mandatory boundary evidence accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt boundary evidence accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','sourcePayloads':1267,'metaFiles':1265,'originalAndConvertedTextures':504,'sceneTileArrays':13,'spriteTextureEdges':729,'priorElevenMapQueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
