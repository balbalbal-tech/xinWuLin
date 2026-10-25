#!/usr/bin/env python3
"""Pure map67 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP67_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':67')['resourceEvidence']['sourceStaticClosureEvidence']
assert e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==472 and e['verifiedSourceMetaFiles']==470
assert e['verifiedOriginalTextureBytes']==171 and e['independentConvertedPngWitnessCount']==171 and e['allConvertedPngPayloadsIndependentlyVerified']
assert not e.get('sharedPayloadWitnessCount') and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==3 and e['verifiedSpriteTextureEdges']==291
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':67')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP67_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':67')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map67 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map67 chunk accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','sourcePayloads':472,'metaFiles':470,'originalAndIndependentConvertedTextures':171,'sceneTileArrays':3,'spriteTextureEdges':291,'prior25And8And9And105QueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
