#!/usr/bin/env python3
"""Static evidence checks, including honestly shared single-download payload."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP38_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':38')['resourceEvidence']['sourceStaticClosureEvidence']
assert e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==1139 and e['verifiedSourceMetaFiles']==1137
assert e['verifiedOriginalTextureBytes']==482 and e['verifiedConvertedPngWitnessCount']==482 and e['independentConvertedPngWitnessCount']==481 and e['sharedPayloadWitnessCount']==1
assert e['allConvertedPngPayloadsVerified'] and not e['allConvertedPngPayloadsIndependentlyVerified']
assert e['sharedPayloadWitnessGuids']==['b391973748bae7642a187bdaee806aa4']
assert e['verifiedSceneTileArrays']==4 and e['verifiedSpriteTextureEdges']==633
assert e['verifiedDefaultStateAnimations']==6
assert not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
e['sharedPayloadWitnessGuids'].clear();assert c.query('client-map',UNITY+':38')['resourceEvidence']['sourceStaticClosureEvidence']['sharedPayloadWitnessGuids']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP38_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':38')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9,105,67):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map38 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map38 chunk accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','sourcePayloads':1139,'metaFiles':1137,'originalTextureIdentities':482,'independentConvertedWitnesses':481,'sharedSingleDownloadWitnesses':1,'verifiedConvertedWitnesses':482,'sceneTileArrays':4,'spriteTextureEdges':633,'priorFiveMapQueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
