#!/usr/bin/env python3
"""Pure map37 configuration/transport regression checks, not rendering acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP37_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':37')['resourceEvidence']['sourceStaticClosureEvidence']
assert e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==2253 and e['verifiedSourceMetaFiles']==2251
assert e['verifiedOriginalTextureBytes']==973 and e['independentConvertedPngWitnessCount']==972 and e['sharedPayloadWitnessCount']==1
assert e['allConvertedPngPayloadsVerified'] and not e['allConvertedPngPayloadsIndependentlyVerified']
assert e['verifiedDefaultStateAnimations']==12 and e['verifiedSceneTileArrays']==11 and e['verifiedSpriteTextureEdges']==1240
assert e['sourceMeshRendererComponents']==2 and e['enabledSourceMeshRenderers']==0
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
assert e['sourceNullRendererEvidence']['exactNullSpritePointerCount']==179
assert e['sourceSerializedHierarchyBoundaryEvidence']['sourceHierarchyActiveEnabledNonnullSpriteCount']==3623
assert e['sourceNullRecordCoverageEvidence']['allNullSpritePointersRetainedAsNullInMapPayload']
assert not e['sourceNullRecordCoverageEvidence']['sourceSemanticCompletenessClaimed']
e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':37')['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP37_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':37')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67,38,71,86,134,93,107,33,29,3,27,1,34,5,22,7,4,36):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map37 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map37 chunk accepted')
  part.write_bytes(raw)
 for name in ('source-null-sprite-renderers.v1.json.gz','source-hierarchy-evidence.json.gz','source-export-coverage.json.gz'):
  part=bundle/name;raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except (ValueError,FileNotFoundError):pass
  else:raise AssertionError('missing mandatory map37 companion accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt mandatory map37 companion accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','declaredSourceFiles':4504,'convertedPngs':973,'independentPngs':972,'sharedPngs':1,'retainedEnabledHierarchyActiveNullSpriteRecords':179,'priorMapQueriesUnchanged':22,'mandatoryCompanionsAndShardsMissingCorruptRejected':True,'optionalWholeAbsence':True,'runtimeActivation':False,'renderReady':False}))
