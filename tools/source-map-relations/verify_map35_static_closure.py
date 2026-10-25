#!/usr/bin/env python3
"""Pure map35 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP35_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':35')['resourceEvidence']['sourceStaticClosureEvidence']
assert e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==2422 and e['verifiedSourceMetaFiles']==2420
assert e['verifiedOriginalTextureBytes']==1065 and e['independentConvertedPngWitnessCount']==1064 and not e['allConvertedPngPayloadsIndependentlyVerified']
assert e['verifiedDefaultStateAnimations']==18
assert e.get('sharedPayloadWitnessCount')==1 and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==11 and e['verifiedSpriteTextureEdges']==1309
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
assert e['sourceMeshRendererComponents']==2 and e['enabledSourceMeshRenderers']==0
assert e['disabledMeshRendererNonBuiltinMaterialGuids']==['66948ff6349ca4641a423429d0284a60']
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':35')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP35_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':35')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71,86,134,93,107,33,29,3,27,1,34,5,22,7,4,36,37):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 companion=bundle/'exact-input-budget-evidence.json';raw=companion.read_bytes();companion.unlink()
 try:MapConfiguration(root)
 except (ValueError,FileNotFoundError):pass
 else:raise AssertionError('missing mandatory budget evidence accepted')
 companion.write_bytes(raw+b'x')
 try:MapConfiguration(root)
 except ValueError:pass
 else:raise AssertionError('corrupt mandatory budget evidence accepted')
 companion.write_bytes(raw)

 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map35 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map35 chunk accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','sourcePayloads':2422,'metaFiles':2420,'convertedTextures':1065,'independentConvertedTextures':1064,'sharedPayloads':1,'sceneTileArrays':11,'spriteTextureEdges':1309,'prior23MapQueriesUnchanged':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
