#!/usr/bin/env python3
"""Pure configuration checks: byte closure never repairs original null textures."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP9_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args()
c=MapConfiguration(a.config_root);e=c.query('client-map',UNITY+':9')['resourceEvidence']['sourceStaticClosureEvidence']
assert e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==689 and e['verifiedSourceMetaFiles']==687
assert e['verifiedOriginalTextureBytes']==187 and e['independentConvertedPngWitnessCount']==187
assert e['sourceSemanticLimitations']=={'activeSourceNullTextureCells':1,'allNullSourceCellsActuallyVerified':True,'tilemapSourceSemanticallyComplete':False,'byteClosureDoesNotRepairOriginalNullTextures':True}
n=e['sourceNullTextureCellEvidence'];assert len(n)==1 and n[0]['cell']==[46,55,0] and n[0]['sourceSpritePath']=='Assets/Sprite/Sprite.asset' and n[0]['sceneCellReferenceVerified'] and n[0]['sourceSpriteNullTextureVerified'] and not n[0]['replacementInvented']
assert not e['renderReady'] and not e['runtimeActivation'] and not e['physicalSceneBindingProven']
e['sourceSemanticLimitations'].clear();assert c.query('client-map',UNITY+':9')['resourceEvidence']['sourceStaticClosureEvidence']['sourceSemanticLimitations']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP9_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved)
 old=MapConfiguration(root);assert old.query('client-map',UNITY+':9')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 assert old.summary()['sourceStaticClosureSummary']['sourceDependencyClosedMaps']==c.summary()['sourceStaticClosureSummary']['sourceDependencyClosedMaps']-1
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map9 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map9 chunk accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','map9SourcePayloads':689,'map9MetaFiles':687,'originalAndConvertedTextures':187,'verifiedOriginalNullTextureCells':1,'sourceSemanticallyComplete':False,'prior25And8QueriesUnchanged':True,'wholeBundleOptional':True,'allThreeMissingAndMutatedLogicalInputsRejected':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
