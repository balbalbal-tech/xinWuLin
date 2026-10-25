#!/usr/bin/env python3
"""Pure map86 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP86_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':86')['resourceEvidence']['sourceStaticClosureEvidence']
assert e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==739 and e['verifiedSourceMetaFiles']==737
assert e['verifiedOriginalTextureBytes']==253 and e['independentConvertedPngWitnessCount']==253 and e['allConvertedPngPayloadsIndependentlyVerified']
assert e['verifiedDefaultStateAnimations']==2
assert not e.get('sharedPayloadWitnessCount') and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==11 and e['verifiedSpriteTextureEdges']==468
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':86')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP86_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':86')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map86 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map86 chunk accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','sourcePayloads':739,'metaFiles':737,'originalAndIndependentConvertedTextures':253,'sceneTileArrays':11,'spriteTextureEdges':468,'priorSevenMapQueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
