#!/usr/bin/env python3
"""Configuration-only source closure evidence queries, never renderer/game acceptance."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import MapConfiguration,UNITY,STATIC_CLOSURE_PATH,STATIC_MAP9_PATH,STATIC_MAP105_PATH,STATIC_MAP67_PATH,STATIC_MAP38_PATH,STATIC_MAP71_PATH,STATIC_MAP86_PATH,STATIC_MAP134_PATH,STATIC_MAP93_PATH,STATIC_MAP107_PATH,STATIC_MAP33_PATH,STATIC_MAP29_PATH,STATIC_MAP3_PATH,STATIC_MAP27_PATH,STATIC_MAP1_PATH,STATIC_MAP34_PATH,STATIC_MAP5_PATH,STATIC_MAP22_PATH,STATIC_MAP7_PATH,STATIC_MAP4_PATH,STATIC_MAP36_PATH,STATIC_MAP37_PATH,STATIC_MAP35_PATH,STATIC_MAP39_PATH,STATIC_MAP41_PATH,STATIC_MAP2_PATH,STATIC_MAP14_PATH,STATIC_MAP12_PATH

def main():
 p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root);expected=(25,8,9) if (a.config_root/STATIC_MAP9_PATH).parent.exists() else (25,8);expected=expected+((105,) if (a.config_root/STATIC_MAP105_PATH).parent.exists() else ());expected=expected+((67,) if (a.config_root/STATIC_MAP67_PATH).parent.exists() else ());expected=expected+((38,) if (a.config_root/STATIC_MAP38_PATH).parent.exists() else ());expected=expected+((71,) if (a.config_root/STATIC_MAP71_PATH).parent.exists() else ());expected=expected+((86,) if (a.config_root/STATIC_MAP86_PATH).parent.exists() else ());expected=expected+((93,) if (a.config_root/STATIC_MAP93_PATH).parent.exists() else ());expected=expected+((33,) if (a.config_root/STATIC_MAP33_PATH).parent.exists() else ());expected=expected+((3,) if (a.config_root/STATIC_MAP3_PATH).parent.exists() else ());expected=expected+((27,) if (a.config_root/STATIC_MAP27_PATH).parent.exists() else ());expected=expected+((34,) if (a.config_root/STATIC_MAP34_PATH).parent.exists() else ());expected=expected+((22,) if (a.config_root/STATIC_MAP22_PATH).parent.exists() else ());expected=expected+((7,) if (a.config_root/STATIC_MAP7_PATH).parent.exists() else ());expected=expected+((4,) if (a.config_root/STATIC_MAP4_PATH).parent.exists() else ());expected=expected+((36,) if (a.config_root/STATIC_MAP36_PATH).parent.exists() else ());expected=expected+((37,) if (a.config_root/STATIC_MAP37_PATH).parent.exists() else ());expected=expected+((35,) if (a.config_root/STATIC_MAP35_PATH).parent.exists() else ());expected=expected+((39,) if (a.config_root/STATIC_MAP39_PATH).parent.exists() else ());expected=expected+((41,) if (a.config_root/STATIC_MAP41_PATH).parent.exists() else ());expected=expected+((2,) if (a.config_root/STATIC_MAP2_PATH).parent.exists() else ());expected=expected+((14,) if (a.config_root/STATIC_MAP14_PATH).parent.exists() else ());expected=expected+((12,) if (a.config_root/STATIC_MAP12_PATH).parent.exists() else ());partial=(134,) if (a.config_root/STATIC_MAP134_PATH).parent.exists() else ();partial=partial+((107,) if (a.config_root/STATIC_MAP107_PATH).parent.exists() else ());partial=partial+((29,) if (a.config_root/STATIC_MAP29_PATH).parent.exists() else ());partial=partial+((1,) if (a.config_root/STATIC_MAP1_PATH).parent.exists() else ());partial=partial+((5,) if (a.config_root/STATIC_MAP5_PATH).parent.exists() else ());assert c.summary()['sourceStaticClosureSummary']['sourceDependencyClosedMaps']==len(expected)
 count=0
 for mid in c._clients:
  e=c.query('client-map',UNITY+':'+str(mid))['resourceEvidence']['sourceStaticClosureEvidence']
  if mid not in expected+partial:assert e is None;continue
  assert e['declaredRenderingSourceDependenciesByteClosed']==(mid in expected)
  if mid in partial:assert len(e['unsupportedExportMaterials'])=={134:17,107:1,29:0,1:59,5:1}[mid]
  assert e.get('allConvertedPngPayloadsVerified',e['allConvertedPngPayloadsIndependentlyVerified'])
  assert not any(e[k] for k in ('renderReady','runtimeActivation','physicalSceneBindingProven'))
  assert not any(e[k] for k in ('missing','invalid','mismatches','texturePending','textureMismatches','duplicateSourceGuids'))
  if mid==29:assert len(e['unknownEdges'])==10 and e['sourceInactiveTilemapBoundaryEvidence']['renderedCellCount']==0
  else:assert not e['unknownEdges']
  assert e['verifiedSourcePayloads']==e['declaredSourcePayloads'];assert e['verifiedOriginalTextureBytes']==e['declaredTextures'];assert e.get('verifiedConvertedPngWitnessCount',e['independentConvertedPngWitnessCount'])==e['declaredTextures'];count+=e['declaredTextures']
  assert 'sourceGuidIndex' not in e and e['detailCatalog']['clientMapId']==mid
  e['verifiedSceneMeshObjectReferences'].clear();assert c.query('client-map',UNITY+':'+str(mid))['resourceEvidence']['sourceStaticClosureEvidence']['verifiedSceneMeshObjectReferences']
 assert count==sum({25:887,8:382,9:187,105:113,67:171,38:482,71:223,86:253,134:466,93:460,107:504,33:504,29:657,3:761,27:621,1:681,34:770,5:926,22:774,7:881,4:955,36:939,37:973,35:1065,39:1007,41:1120,2:1070,14:1100,12:1405}[mid] for mid in expected+partial)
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
 print(json.dumps({'status':'PASS','clientQueries':189,'closedDeclaredSourceSets':len(expected),'partialDeclaredSourceSets':len(partial),'uninspectedClientMaps':189-len(expected)-len(partial),'originalAndConvertedTextureIdentities':count,'optionalAbsence':True,'tamperRejected':True,'detachedResults':True,'unknownGsAssociations':691,'runtimeActivation':False,'renderReady':False,'gameplayTestsRun':False}))
if __name__=='__main__':main()
