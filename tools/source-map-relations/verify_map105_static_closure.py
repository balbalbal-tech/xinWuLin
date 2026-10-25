#!/usr/bin/env python3
"""Static evidence checks, including honestly shared single-download payload."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_MAP105_PATH
p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
e=c.query('client-map',UNITY+':105')['resourceEvidence']['sourceStaticClosureEvidence']
assert e['declaredRenderingSourceDependenciesByteClosed'] and e['verifiedSourcePayloads']==318 and e['verifiedSourceMetaFiles']==316
assert e['verifiedOriginalTextureBytes']==113 and e['verifiedConvertedPngWitnessCount']==113 and e['independentConvertedPngWitnessCount']==112 and e['sharedPayloadWitnessCount']==1
assert e['allConvertedPngPayloadsVerified'] and not e['allConvertedPngPayloadsIndependentlyVerified']
assert e['sharedPayloadWitnessGuids']==['f79c0e20998a95048b8188db16973f66']
assert e['verifiedSceneTileArrays']==7 and e['verifiedSpriteTextureEdges']==197
assert not e.get('sourceSemanticLimitations') and not e['sourceNullTextureSprites']
assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
e['sharedPayloadWitnessGuids'].clear();assert c.query('client-map',UNITY+':105')['resourceEvidence']['sourceStaticClosureEvidence']['sharedPayloadWitnessGuids']
with tempfile.TemporaryDirectory() as td:
 root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_MAP105_PATH).parent;saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved);old=MapConfiguration(root)
 assert old.query('client-map',UNITY+':105')['resourceEvidence']['sourceStaticClosureEvidence'] is None
 for mid in (25,8,9):assert old.query('client-map',UNITY+':'+str(mid))==c.query('client-map',UNITY+':'+str(mid))
 shutil.copytree(saved,bundle)
 for name in ('source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json','closure.v1.json.gz'):
  part=bundle/(name+'.part000');raw=part.read_bytes();part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('partial map105 bundle accepted')
  part.write_bytes(raw+b'x')
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('corrupt map105 chunk accepted')
  part.write_bytes(raw)
print(json.dumps({'status':'PASS','sourcePayloads':318,'metaFiles':316,'originalTextureIdentities':113,'independentConvertedWitnesses':112,'sharedSingleDownloadWitnesses':1,'verifiedConvertedWitnesses':113,'sceneTileArrays':7,'spriteTextureEdges':197,'prior25And8And9QueriesUnchanged':True,'optionalWholeBundleAndMissingCorruptInputsChecked':True,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
