#!/usr/bin/env python3
"""Pure map27 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP27_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':27')['resourceEvidence']['sourceStaticClosureEvidence']
assert e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==1505 and e['verifiedSourceMetaFiles']==1503
assert e['verifiedOriginalTextureBytes']==621 and e['independentConvertedPngWitnessCount']==621 and e['allConvertedPngPayloadsIndependentlyVerified']
assert e['verifiedDefaultStateAnimations']==19
assert not e.get('sharedPayloadWitnessCount') and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==12 and e['verifiedSpriteTextureEdges']==819
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
assert e['sourceMeshRendererComponents']==111 and e['enabledSourceMeshRenderers']==0
assert not e['disabledMeshRendererNonBuiltinMaterialGuids']
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':27')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP27_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':27')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71,86,134,93,107,33,29,3):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map27 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map27 chunk accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','sourcePayloads':1505,'metaFiles':1503,'originalAndIndependentConvertedTextures':621,'sceneTileArrays':12,'spriteTextureEdges':819,'priorFourteenMapQueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
