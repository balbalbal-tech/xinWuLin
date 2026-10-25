#!/usr/bin/env python3
"""Configuration and parser-only integrity checks, not original scene execution."""
import argparse,pathlib,json,tempfile,shutil
from query_configuration import MapConfiguration,UNITY,PINS,RESOURCE_PATH,READINESS_PATH,GUID_PATH
from guid_linkage import scene_reference

def main():
 p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
 assert c.summary()['sourceGuidLinkageSummary']=={'clientMaps':189,'navigationMetaGuidVerified':29,'sceneMetaGuidVerified':29,'sceneToNavReferenceVerified':29,'renderReady':0,'newGsClientAssociations':0}
 for mid in c._clients:
  e=c.query('client-map',UNITY+':'+str(mid))['resourceEvidence']['sourceGuidEvidence'];assert e['clientMapId']==mid and not e['physicalSceneBindingProven'] and e['sceneToNavReferenceVerified'] == e['navigationMetaGuidVerified'] and not e['runtimeActivation']
 for mid,expected in [(25,'f2106a57214aa5041b247d0026093a4f'),(8,'1d3f4674f9c4ba642a6d92c5618f0391')]:
  e=c.query('client-map',UNITY+':'+str(mid))['resourceEvidence']['sourceGuidEvidence'];assert e['navigationMetaGuidVerified'] and e['sceneMetaGuidVerified'];assert e['expectedNavigationGuid']==expected;assert e['navigationMainObjectFileId']==23800000;assert e['sceneReference']=={'fileID':23800000,'guid':expected,'type':2};assert e['status']=='ExactSceneNavMeshSettingsReferenceVerified'
 # Synthetic lexical fixtures exercise strict structure only; they are NOT source-scene evidence.
 good=b'%YAML 1.1\n--- !u!196 &4\nNavMeshSettings:\n  m_NavMeshData: {fileID: 23800000, guid: abc, type: 2}\n--- !u!1 &5\nGameObject:\n  name: test\n'
 assert scene_reference(good)=={'fileID':23800000,'guid':'abc','type':2}
 rejected=0
 for bad in [good.replace(b'!u!196',b'!u!1'),good+good,good.replace(b'guid: abc',b'guid: abc, guid: def'),good.replace(b', type: 2',b''),good.replace(b'm_NavMeshData:',b'm_OtherReference:')]:
  try:scene_reference(bad)
  except ValueError:rejected+=1
  else:raise AssertionError('ambiguous parser fixture accepted')
 with tempfile.TemporaryDirectory() as td:
  root=pathlib.Path(td)
  for path in [*PINS,RESOURCE_PATH,READINESS_PATH]:
   dst=root/path;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(a.config_root/path,dst)
  assert MapConfiguration(root).query('client-map',UNITY+':25')['resourceEvidence']['sourceGuidEvidence'] is None
  b=bytearray((a.config_root/GUID_PATH).read_bytes());b[-1]^=1;dst=root/GUID_PATH;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(b)
  try:MapConfiguration(root)
  except ValueError:pass
  else:raise AssertionError('bad linkage snapshot accepted')
 print(json.dumps({'status':'PASS','originalMetaFilesVerified':58,'mapEvidenceRows':189,'sourceSceneNavReferencesActuallyVerified':29,'syntheticParserRejections':rejected,'optionalAbsenceSupported':True,'tamperedSnapshotRejected':True,'runtimeActivation':False,'gameplayTestsRun':False}))
if __name__=='__main__':main()
