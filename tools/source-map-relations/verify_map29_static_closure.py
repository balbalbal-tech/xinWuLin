#!/usr/bin/env python3
"""Pure map29 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP29_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':29')['resourceEvidence']['sourceStaticClosureEvidence']
assert not e['declaredRenderingSourceDependenciesByteClosed']
assert e['verifiedSourcePayloads']==1621 and e['verifiedSourceMetaFiles']==1619
assert e['verifiedOriginalTextureBytes']==657 and e['independentConvertedPngWitnessCount']==657 and e['allConvertedPngPayloadsIndependentlyVerified']
assert e['verifiedDefaultStateAnimations']==8
assert not e.get('sharedPayloadWitnessCount') and not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert e['verifiedSceneTileArrays']==17 and e['verifiedSpriteTextureEdges']==933
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
assert len(e['unknownEdges'])==10 and not e['unsupportedExportMaterials']
boundary=e['sourceInactiveTilemapBoundaryEvidence']
assert boundary['unknownSpriteGuids']==sorted(x['guid'] for x in e['unknownEdges'])
assert boundary['edgeClassification']=='AuthoredInactiveTilemapDependencies'
assert boundary['activityEvidenceScope']=='SerializedInitialStateOnly'
assert boundary['sourceCellCount']==14297 and boundary['renderedCellCount']==0
assert not boundary['missingCurrentActiveRenderBytesClaimed'] and not boundary['runtimeCannotActivateLayerClaimed']
boundary['unknownSpriteGuids'].clear();assert len(c.query('client-map',UNITY+':29')['resourceEvidence']['sourceStaticClosureEvidence']['sourceInactiveTilemapBoundaryEvidence']['unknownSpriteGuids'])==10
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':29')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP29_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':29')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71,86,134,93,107,33):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map29 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map29 chunk accepted')
  part.write_bytes(raw)
 part=bundle/'inactive-tile-boundary.json';raw=part.read_bytes();part.unlink()
 try:MapConfiguration(root)
 except ValueError:pass
 else:raise AssertionError('missing mandatory inactive boundary accepted')
 part.write_bytes(raw+b'x')
 try:MapConfiguration(root)
 except ValueError:pass
 else:raise AssertionError('corrupt inactive boundary accepted')
 part.write_bytes(raw)
print(json.dumps({'status':'PASS','declaredRenderingSourceDependenciesByteClosed':False,'authoredInactiveSpriteGuids':10,'sourceCells':14297,'exportedRenderedCells':0,'sourcePayloads':1621,'metaFiles':1619,'originalAndIndependentConvertedTextures':657,'sceneTileArrays':17,'spriteTextureEdges':933,'priorTwelveMapQueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
