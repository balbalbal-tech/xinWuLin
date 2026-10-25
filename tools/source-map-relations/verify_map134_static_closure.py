#!/usr/bin/env python3
"""Pure map134 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP134_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':134')['resourceEvidence']['sourceStaticClosureEvidence']
assert not e['declaredRenderingSourceDependenciesByteClosed']
assert len(e['unsupportedExportMaterials'])==17
assert e['verifiedSourcePayloads']==1169 and e['verifiedSourceMetaFiles']==1167
assert e['verifiedOriginalTextureBytes']==466 and e['independentConvertedPngWitnessCount']==466 and e['allConvertedPngPayloadsIndependentlyVerified']
assert e['verifiedDefaultStateAnimations']==5
assert not e.get('sharedPayloadWitnessCount') and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==6 and e['verifiedSpriteTextureEdges']==677
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':134')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP134_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':134')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71,86):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map134 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map134 chunk accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','declaredRenderingSourceDependenciesByteClosed':False,'unsupportedExportMaterials':17,'sourcePayloads':1169,'metaFiles':1167,'originalAndIndependentConvertedTextures':466,'sceneTileArrays':6,'spriteTextureEdges':677,'priorEightMapQueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
