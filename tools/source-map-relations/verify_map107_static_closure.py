#!/usr/bin/env python3
"""Pure map107 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP107_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':107')['resourceEvidence']['sourceStaticClosureEvidence']
assert not e['declaredRenderingSourceDependenciesByteClosed']
assert len(e['unsupportedExportMaterials'])==1
assert e['verifiedSourcePayloads']==1201 and e['verifiedSourceMetaFiles']==1199
assert e['verifiedOriginalTextureBytes']==504 and e['independentConvertedPngWitnessCount']==504 and e['allConvertedPngPayloadsIndependentlyVerified']
assert e['verifiedDefaultStateAnimations']==6
assert not e.get('sharedPayloadWitnessCount') and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==6 and e['verifiedSpriteTextureEdges']==673
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
assert e['sourceNullRendererEvidence']['exactNullSpritePointerCount']==32
assert e['sourceNullRendererEvidence']['nullSpritePointerIsDistinctFromNullTexture']
assert not e['sourceNullRendererEvidence']['sourceSemanticCompletenessClaimed']
assert e['sourceMaterialBoundaryEvidence']['unresolvedSerializedTextureGuid']=='779b09663d62cdd4abe18005d5b5085c'
assert not e['sourceMaterialBoundaryEvidence']['allSourceDependenciesResolved']
e['sourceMaterialBoundaryEvidence']['shaderIncludes'].clear();assert c.query('client-map',UNITY+':107')['resourceEvidence']['sourceStaticClosureEvidence']['sourceMaterialBoundaryEvidence']['shaderIncludes']==['UnityCG.cginc']
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':107')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP107_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':107')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71,86,134,93):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map107 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map107 chunk accepted')
  part.write_bytes(raw)
 for name in ('source-null-sprite-renderers.v1.json','material-evidence.json'):
  part=bundle/name;raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('missing mandatory boundary evidence accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt boundary evidence accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','declaredRenderingSourceDependenciesByteClosed':False,'unsupportedExportMaterials':1,'sourcePayloads':1201,'metaFiles':1199,'originalAndIndependentConvertedTextures':504,'sceneTileArrays':6,'spriteTextureEdges':673,'priorTenMapQueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
