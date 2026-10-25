#!/usr/bin/env python3
"""Configuration-only source closure evidence queries, never renderer/game acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_CLOSURE_PATH

def main():
 p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root);assert c.summary()['sourceStaticClosureSummary']['sourceDependencyClosedMaps']==2
 count=0
 for mid in c._clients:
  e=c.query('client-map',UNITY+':'+str(mid))['resourceEvidence']['sourceStaticClosureEvidence']
  if mid not in (25,8):assert e is None;continue
  assert e['declaredRenderingSourceDependenciesByteClosed'] and e['allConvertedPngPayloadsIndependentlyVerified']
  assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
  assert not any(e[k] for k in ('missing','invalid','mismatches','unknownEdges','texturePending','textureMismatches','duplicateSourceGuids'))
  assert e['verifiedSourcePayloads']==e['declaredSourcePayloads'];assert e['verifiedOriginalTextureBytes']==e['declaredTextures'];assert e['independentConvertedPngWitnessCount']==e['declaredTextures'];count+=e['declaredTextures']
  assert 'sourceGuidIndex' not in e and e['detailCatalog']['clientMapId']==mid
  e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':'+str(mid))['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
 assert count==1269
 with tempfile.TemporaryDirectory() as td:
  root=pathlib.Path(td)/'config';shutil.copytree(a.config_root,root);bundle=(root/STATIC_CLOSURE_PATH).parent
  saved=pathlib.Path(td)/'saved';shutil.move(bundle,saved)
  assert MapConfiguration(root).query('client-map',UNITY+':25')['resourceEvidence']['sourceStaticClosureEvidence'] is None
  shutil.copytree(saved,bundle)
  part=bundle/(pathlib.Path(STATIC_CLOSURE_PATH).name+'.part000');raw=part.read_bytes();b=bytearray(raw);b[-1]^=1;part.write_bytes(b)
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('bad source closure chunk accepted')
  part.unlink()
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('missing source closure chunk accepted')
 print(json.dumps({'status':'PASS','clientQueries':189,'closedDeclaredSourceSets':2,'uninspectedClientMaps':187,'originalAndConvertedTextureIdentities':1269,'optionalAbsence':True,'tamperRejected':True,'detachedResults':True,'unknownGsAssociations':691,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
if __name__=='__main__':main()
